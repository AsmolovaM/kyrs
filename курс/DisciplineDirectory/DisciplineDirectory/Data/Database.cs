using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;

namespace DisciplineDirectory.Data
{
    /// <summary>
    /// Точка доступа к базе данных. Инкапсулирует строку подключения,
    /// открытие соединения и выполнение команд/запросов.
    /// </summary>
    public static class Database
    {
        private static string _connectionString;

        /// <summary>Строка подключения из App.config (секция connectionStrings).</summary>
        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["DisciplineDB"];
                    if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    {
                        throw new ConfigurationErrorsException(
                            "В App.config не найдена строка подключения с именем \"DisciplineDB\".");
                    }
                    _connectionString = cs.ConnectionString;
                }
                return _connectionString;
            }
        }

        /// <summary>Создать новое (закрытое) подключение к БД.</summary>
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>Проверить, доступна ли база данных.</summary>
        public static bool TestConnection(out string error)
        {
            error = null;
            try
            {
                using (SqlConnection cn = CreateConnection())
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT DB_NAME();", cn))
                    {
                        object name = cmd.ExecuteScalar();
                        return name != null;
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Выполнить команду без набора результатов.
        /// Возвращает число затронутых строк.
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = CreateConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    Attach(cmd, parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Проверить, что в базе созданы представление и хранимые процедуры
        /// (то есть выполнен скрипт Database\03_ViewsAndProcedures.sql).
        /// Возвращает перечень отсутствующих объектов.
        /// </summary>
        public static string CheckSchemaObjects()
        {
            const string sql =
                "SELECT name FROM sys.objects " +
                "WHERE name IN (N'vw_Disciplines', N'sp_Discipline_Insert', " +
                "N'sp_Discipline_Update', N'sp_Discipline_Delete', N'sp_User_GetByLogin');";

            DataTable table = Query(sql);

            var existing = new System.Collections.Generic.List<string>();
            foreach (DataRow row in table.Rows)
                existing.Add(Convert.ToString(row["name"]));

            string[] required =
            {
                "vw_Disciplines", "sp_User_GetByLogin", "sp_Discipline_Insert",
                "sp_Discipline_Update", "sp_Discipline_Delete"
            };

            var missing = new System.Collections.Generic.List<string>();
            foreach (string name in required)
                if (!existing.Contains(name)) missing.Add(name);

            return missing.Count == 0 ? null : string.Join(", ", missing.ToArray());
        }

        /// <summary>Выполнить запрос и вернуть первый столбец первой строки.</summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = CreateConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    Attach(cmd, parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        /// <summary>Выполнить запрос и вернуть DataTable (удобно для DataGridView).</summary>
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = CreateConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    Attach(cmd, parameters);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }

        /// <summary>
        /// Выполнить хранимую процедуру. Если параметр процедуры помечен как
        /// OUTPUT (@NewId) — возвращает его значение, иначе null.
        /// </summary>
        public static object ExecuteProcedure(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection cn = CreateConnection())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(procedureName, cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    Attach(cmd, parameters);
                    cmd.ExecuteNonQuery();

                    foreach (SqlParameter p in cmd.Parameters)
                    {
                        if (p.Direction == ParameterDirection.Output ||
                            p.Direction == ParameterDirection.InputOutput)
                        {
                            return p.Value == DBNull.Value ? null : p.Value;
                        }
                    }
                    return null;
                }
            }
        }

        private static void Attach(SqlCommand cmd, SqlParameter[] parameters)
        {
            if (parameters == null || parameters.Length == 0) return;
            cmd.Parameters.AddRange(parameters);
        }

        /// <summary>
        /// Аварийное создание схемы БД: если база не была создана вручную,
        /// проигрывает SQL-скрипты из папки Database (Embedded Resource нет —
        /// файлы копируются рядом с exe).
        /// </summary>
        public static void EnsureSchema()
        {
            string baseDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".";
            string[] scripts =
            {
                Path.Combine(baseDir, "Database", "01_CreateDatabase.sql"),
                Path.Combine(baseDir, "Database", "02_SeedData.sql"),
                Path.Combine(baseDir, "Database", "03_ViewsAndProcedures.sql")
            };

            foreach (string script in scripts)
            {
                if (!File.Exists(script))
                {
                    throw new FileNotFoundException(
                        "Не найден скрипт инициализации БД: " + script +
                        ". Запустите скрипты вручную из папки Database.");
                }
            }

            using (SqlConnection cn = CreateConnection())
            {
                cn.Open();
                foreach (string script in scripts)
                {
                    string text = File.ReadAllText(script);
                    foreach (string batch in SplitOnGo(text))
                    {
                        if (string.IsNullOrWhiteSpace(batch)) continue;
                        using (SqlCommand cmd = new SqlCommand(batch, cn))
                        {
                            cmd.CommandTimeout = 120;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        /// <summary>Разбить скрипт на пакеты по ключевому слову GO.</summary>
        private static System.Collections.Generic.List<string> SplitOnGo(string script)
        {
            var result = new System.Collections.Generic.List<string>();
            var current = new System.Text.StringBuilder();

            foreach (string line in script.Replace("\r\n", "\n").Split('\n'))
            {
                if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.AppendLine(line);
                }
            }
            result.Add(current.ToString());
            return result;
        }
    }
}

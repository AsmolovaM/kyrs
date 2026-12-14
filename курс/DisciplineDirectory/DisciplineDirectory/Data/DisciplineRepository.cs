using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DisciplineDirectory.Models;

namespace DisciplineDirectory.Data
{
    /// <summary>
    /// Параметры выборки справочника: поиск, фильтры по столбцам и сортировка.
    /// </summary>
    public class DisciplineQuery
    {
        public DisciplineQuery()
        {
            SearchText = string.Empty;
            CodeGroup = string.Empty;
            TeacherIds = new List<int>();
            SpecialtyIds = new List<int>();
            SortColumn = "Name";
            SortDescending = false;
        }

        /// <summary>Строка общего поиска (Enter в поле «Поиск»).</summary>
        public string SearchText { get; set; }

        /// <summary>Буквенная группа кода: «МДК», «ОП», «ОГСЭ». Пусто — без фильтра.</summary>
        public string CodeGroup { get; set; }

        /// <summary>Выбранные преподаватели (пустой список — все).</summary>
        public List<int> TeacherIds { get; set; }

        /// <summary>Выбранные специальности (пустой список — все).</summary>
        public List<int> SpecialtyIds { get; set; }

        /// <summary>
        /// Поле сортировки. Допустимые значения: Code, Name, TeacherName,
        /// SpecialtyName, Hours, Semester, UpdatedAt.
        /// </summary>
        public string SortColumn { get; set; }

        public bool SortDescending { get; set; }
    }

    /// <summary>
    /// Репозиторий справочника дисциплин: операции CRUD
    /// и выборка связанных справочников (преподаватели, специальности).
    /// </summary>
    public class DisciplineRepository
    {
        private const string SelectView = "SELECT * FROM dbo.vw_Disciplines ";

        /// <summary>Прочитать все дисциплины.</summary>
        public DataTable GetAll()
        {
            return Database.Query(SelectView + "ORDER BY Name;");
        }

        /// <summary>Прочитать дисциплины с учётом поиска, фильтров и сортировки.</summary>
        public DataTable GetAll(DisciplineQuery query)
        {
            if (query == null) query = new DisciplineQuery();

            var sql = new System.Text.StringBuilder(SelectView);
            var where = new List<string>();
            var parameters = new List<SqlParameter>();

            // --- общий поиск ---
            string search = (query.SearchText ?? string.Empty).Trim();
            if (search.Length > 0)
            {
                where.Add("(Name LIKE @Like OR Code LIKE @Like OR TeacherName LIKE @Like " +
                          "OR SpecialtyName LIKE @Like OR SpecialtyCode LIKE @Like)");
                parameters.Add(new SqlParameter("@Like", SqlDbType.NVarChar, 220)
                {
                    Value = "%" + search + "%"
                });
            }

            // --- фильтр по буквенной группе кода (ОП / МДК / ОГСЭ) ---
            // Код может быть записан по-разному: «МДК 01.01», «ОП.06», «ОП 06», «ОП-06»,
            // поэтому сравниваем префикс, а за ним допускаем любой разделитель
            // (пробел, точку, дефис). Так «ОП» не путается с «ОПТ».
            string group = (query.CodeGroup ?? string.Empty).Trim();
            if (group.Length > 0)
            {
                where.Add("(LEFT(Code, LEN(@CodeGroup)) = @CodeGroup " +
                          " AND (LEN(Code) = LEN(@CodeGroup) " +
                          "      OR SUBSTRING(Code, LEN(@CodeGroup) + 1, 1) IN (N' ', N'.', N'-', N' .')))");
                parameters.Add(new SqlParameter("@CodeGroup", SqlDbType.NVarChar, 50) { Value = group });
            }

            // --- фильтры по столбцам: набор выбранных значений ---
            AppendInFilter(where, parameters, "TeacherId", "@Teacher", query.TeacherIds);
            AppendInFilter(where, parameters, "SpecialtyId", "@Specialty", query.SpecialtyIds);

            if (where.Count > 0)
                sql.Append("WHERE ").Append(string.Join(" AND ", where.ToArray())).Append(' ');

            sql.Append("ORDER BY ").Append(BuildOrderBy(query.SortColumn, query.SortDescending)).Append(';');

            return Database.Query(sql.ToString(), parameters.ToArray());
        }

        /// <summary>
        /// Добавить в условие фрагмент «поле IN (@p1, @p2, ...)».
        /// Пустой список означает «без ограничения».
        /// </summary>
        private static void AppendInFilter(List<string> where, List<SqlParameter> parameters,
                                           string column, string parameterPrefix, List<int> values)
        {
            if (values == null || values.Count == 0) return;

            var names = new List<string>();
            for (int i = 0; i < values.Count; i++)
            {
                string name = parameterPrefix + i;
                names.Add(name);
                parameters.Add(new SqlParameter(name, SqlDbType.Int) { Value = values[i] });
            }

            where.Add(column + " IN (" + string.Join(", ", names.ToArray()) + ")");
        }

        /// <summary>
        /// Безопасное построение ORDER BY: имя поля берётся из «белого списка»,
        /// поэтому подстановка произвольной строки в запрос невозможна.
        /// </summary>
        private static string BuildOrderBy(string sortColumn, bool descending)
        {
            string column;
            switch ((sortColumn ?? string.Empty).Trim())
            {
                case "Code": column = "Code"; break;
                case "TeacherName": column = "TeacherName"; break;
                case "SpecialtyName": column = "SpecialtyName"; break;
                case "Hours": column = "Hours"; break;
                case "Semester": column = "Semester"; break;
                case "UpdatedAt": column = "UpdatedAt"; break;
                default: column = "Name"; break;
            }

            return column + (descending ? " DESC" : " ASC") + ", DisciplineId";
        }

        /// <summary>Получить одну дисциплину по идентификатору.</summary>
        public Discipline GetById(int id)
        {
            DataTable table = Database.Query(SelectView + "WHERE DisciplineId = @Id;",
                new SqlParameter("@Id", SqlDbType.Int) { Value = id });

            if (table.Rows.Count == 0) return null;
            return Map(table.Rows[0]);
        }

        /// <summary>Добавить дисциплину (через хранимую процедуру).</summary>
        public int Insert(Discipline d)
        {
            SqlParameter newId =
                new SqlParameter("@NewId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };

            Database.ExecuteProcedure("dbo.sp_Discipline_Insert",
                new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = (object)d.Code ?? DBNull.Value },
                new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = d.Name },
                new SqlParameter("@TeacherId", SqlDbType.Int) { Value = d.TeacherId },
                new SqlParameter("@SpecialtyId", SqlDbType.Int) { Value = d.SpecialtyId },
                new SqlParameter("@Hours", SqlDbType.Int) { Value = d.Hours },
                new SqlParameter("@Semester", SqlDbType.TinyInt) { Value = (object)d.Semester ?? DBNull.Value },
                newId);

            return newId.Value == null ? 0 : Convert.ToInt32(newId.Value);
        }

        /// <summary>Изменить дисциплину.</summary>
        public void Update(Discipline d)
        {
            Database.ExecuteProcedure("dbo.sp_Discipline_Update",
                new SqlParameter("@DisciplineId", SqlDbType.Int) { Value = d.DisciplineId },
                new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = (object)d.Code ?? DBNull.Value },
                new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = d.Name },
                new SqlParameter("@TeacherId", SqlDbType.Int) { Value = d.TeacherId },
                new SqlParameter("@SpecialtyId", SqlDbType.Int) { Value = d.SpecialtyId },
                new SqlParameter("@Hours", SqlDbType.Int) { Value = d.Hours },
                new SqlParameter("@Semester", SqlDbType.TinyInt) { Value = (object)d.Semester ?? DBNull.Value });
        }

        /// <summary>Удалить дисциплину.</summary>
        public void Delete(int id)
        {
            Database.ExecuteProcedure("dbo.sp_Discipline_Delete",
                new SqlParameter("@DisciplineId", SqlDbType.Int) { Value = id });
        }

        /* ------------------------- Справочники ------------------------------- */

        public List<Specialty> GetSpecialties()
        {
            DataTable table = Database.Query("SELECT SpecialtyId, Code, Name FROM dbo.Specialties ORDER BY Code;");
            var list = new List<Specialty>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new Specialty
                {
                    SpecialtyId = Convert.ToInt32(row["SpecialtyId"]),
                    Code = Convert.ToString(row["Code"]),
                    Name = Convert.ToString(row["Name"])
                });
            }
            return list;
        }

        public List<Teacher> GetTeachers()
        {
            DataTable table = Database.Query("SELECT TeacherId, FullName, Position FROM dbo.Teachers ORDER BY FullName;");
            var list = new List<Teacher>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new Teacher
                {
                    TeacherId = Convert.ToInt32(row["TeacherId"]),
                    FullName = Convert.ToString(row["FullName"]),
                    Position = row["Position"] == DBNull.Value ? null : Convert.ToString(row["Position"])
                });
            }
            return list;
        }

        /// <summary>Коды всех дисциплин — для построения списка буквенных групп.</summary>
        public List<string> GetCodes()
        {
            DataTable table = Database.Query("SELECT Code FROM dbo.Disciplines;");
            var list = new List<string>();
            foreach (DataRow row in table.Rows)
                list.Add(Convert.ToString(row["Code"]));
            return list;
        }

        /// <summary>Общая статистика для строки состояния.</summary>
        public void GetSummary(out int disciplineCount, out int totalHours)
        {
            DataTable table = Database.Query(
                "SELECT COUNT(*) AS Cnt, ISNULL(SUM(Hours),0) AS Total FROM dbo.Disciplines;");
            disciplineCount = Convert.ToInt32(table.Rows[0]["Cnt"]);
            totalHours = Convert.ToInt32(table.Rows[0]["Total"]);
        }

        private static Discipline Map(DataRow row)
        {
            return new Discipline
            {
                DisciplineId = Convert.ToInt32(row["DisciplineId"]),
                Code = Convert.ToString(row["Code"]),
                Name = Convert.ToString(row["Name"]),
                Hours = Convert.ToInt32(row["Hours"]),
                Semester = row["Semester"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["Semester"]),
                TeacherId = Convert.ToInt32(row["TeacherId"]),
                TeacherName = Convert.ToString(row["TeacherName"]),
                SpecialtyId = Convert.ToInt32(row["SpecialtyId"]),
                SpecialtyCode = Convert.ToString(row["SpecialtyCode"]),
                SpecialtyName = Convert.ToString(row["SpecialtyName"]),
                UpdatedAt = row["UpdatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["UpdatedAt"])
            };
        }
    }
}

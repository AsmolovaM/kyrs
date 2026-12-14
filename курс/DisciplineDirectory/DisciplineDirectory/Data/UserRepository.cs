using System;
using System.Data;
using System.Data.SqlClient;
using DisciplineDirectory.Models;

namespace DisciplineDirectory.Data
{
    /// <summary>Авторизация пользователей и получение роли.</summary>
    public class UserRepository
    {
        /// <summary>
        /// Проверить логин/пароль. В случае успеха возвращает заполненную сессию,
        /// иначе — null и текст ошибки.
        /// </summary>
        public UserSession Authenticate(string login, string password, out string error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            {
                error = "Введите логин и пароль.";
                return null;
            }

            DataTable table = Database.Query(
                "EXEC dbo.sp_User_GetByLogin @Login = @Login;",
                new SqlParameter("@Login", SqlDbType.NVarChar, 50) { Value = login.Trim() });

            if (table.Rows.Count == 0)
            {
                error = "Пользователь с таким логином не найден.";
                return null;
            }

            DataRow row = table.Rows[0];
            string storedPassword = Convert.ToString(row["Password"]);

            if (!string.Equals(password, storedPassword, StringComparison.Ordinal))
            {
                error = "Неверный пароль.";
                return null;
            }

            return new UserSession
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Login = Convert.ToString(row["Login"]),
                FullName = Convert.ToString(row["FullName"]),
                RoleName = Convert.ToString(row["RoleName"]),
                RoleTitle = Convert.ToString(row["RoleTitle"])
            };
        }
    }
}

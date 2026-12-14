namespace DisciplineDirectory.Models
{
    /// <summary>
    /// Данные авторизованного пользователя. Заполняется после успешного входа
    /// и используется для разделения прав доступа.
    /// </summary>
    public class UserSession
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }

        /// <summary>«Admin» или «User».</summary>
        public string RoleName { get; set; }

        /// <summary>Подпись роли: «Администратор» / «Пользователь».</summary>
        public string RoleTitle { get; set; }

        /// <summary>true — доступны CRUD-операции со справочником.</summary>
        public bool IsAdmin
        {
            get { return RoleName == "Admin"; }
        }

        public static UserSession Current { get; set; }
    }
}

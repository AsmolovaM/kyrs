using System;
using System.Windows.Forms;
using DisciplineDirectory.Data;
using DisciplineDirectory.Forms;

namespace DisciplineDirectory
{
    internal static class Program
    {
        /// <summary>Главная точка входа приложения.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Проверяем доступность БД до показа окна авторизации.
            string error;
            if (!Database.TestConnection(out error))
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\n\n" +
                    "Причина: " + error + "\n\n" +
                    "Проверьте:\n" +
                    "  • установлен ли SQL Server (LocalDB/Express);\n" +
                    "  • создана ли база DisciplineDirectoryDB (скрипт Database\\01_CreateDatabase.sql);\n" +
                    "  • строку подключения «DisciplineDB» в App.config.",
                    "Ошибка подключения к БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Проверяем, что выполнены все скрипты (таблицы, данные, процедуры).
            string missing;
            try
            {
                missing = Database.CheckSchemaObjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось прочитать структуру базы данных.\n\n" +
                    "Причина: " + ex.Message + "\n\n" +
                    "Убедитесь, что скрипты из папки Database выполнены по порядку:\n" +
                    "  01_CreateDatabase.sql\n  02_SeedData.sql\n  03_ViewsAndProcedures.sql",
                    "Ошибка базы данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (missing != null)
            {
                MessageBox.Show(
                    "В базе данных не найдены объекты: " + missing + ".\n\n" +
                    "Скорее всего, не выполнен скрипт Database\\03_ViewsAndProcedures.sql.\n\n" +
                    "Что делать: откройте этот скрипт в SQL Server Management Studio\n" +
                    "(или в Visual Studio: SQL Server Object Explorer) и нажмите F5,\n" +
                    "затем запустите программу снова.",
                    "База данных подготовлена не полностью",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Окно авторизации.
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return; // пользователь отказался от входа
            }

            // 4. Основное окно приложения.
            Application.Run(new MainForm());
        }
    }
}

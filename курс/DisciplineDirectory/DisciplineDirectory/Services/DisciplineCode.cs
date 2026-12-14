using System;
using System.Collections.Generic;

namespace DisciplineDirectory.Services
{
    /// <summary>
    /// Разбор и сборка кода дисциплины.
    /// Код состоит из буквенной группы (ОП, МДК, ОГСЭ) и номера (01.01).
    /// Буквенную группу пользователь выбирает из списка, номер вводит вручную.
    /// </summary>
    public static class DisciplineCode
    {
        /// <summary>Группы кода, которые всегда доступны в списке.</summary>
        public static readonly string[] DefaultGroups = { "ОП", "МДК", "ОГСЭ" };

        /// <summary>Разделитель между группой и номером в хранимом коде.</summary>
        public const char Separator = ' ';

        /// <summary>
        /// Разделить код на группу и номер: «МДК 01.01» → («МДК», «01.01»).
        /// Если код пустой, возвращаются пустые строки.
        /// </summary>
        public static void Split(string code, out string group, out string number)
        {
            group = string.Empty;
            number = string.Empty;

            if (string.IsNullOrWhiteSpace(code)) return;

            string trimmed = code.Trim();

            int space = trimmed.IndexOf(' ');
            if (space > 0)
            {
                group = trimmed.Substring(0, space).Trim();
                number = trimmed.Substring(space + 1).Trim();
                return;
            }

            // Код записан без пробела: «МДК01.01» или «ОП.06».
            int digit = -1;
            for (int i = 0; i < trimmed.Length; i++)
            {
                if (char.IsDigit(trimmed[i])) { digit = i; break; }
            }

            if (digit < 0)
            {
                group = trimmed;    // только буквы
                return;
            }

            if (digit == 0)
            {
                number = trimmed;   // только номер
                return;
            }

            group = trimmed.Substring(0, digit).Trim().TrimEnd('.');
            number = trimmed.Substring(digit).Trim();
        }

        /// <summary>Собрать код из группы и номера: («МДК», «01.01») → «МДК 01.01».</summary>
        public static string Combine(string group, string number)
        {
            string g = (group ?? string.Empty).Trim();
            string n = (number ?? string.Empty).Trim().TrimStart('.');

            if (g.Length == 0) return n;
            if (n.Length == 0) return g;
            return g + Separator + n;
        }

        /// <summary>
        /// Список групп для выпадающего списка: базовые (ОП, МДК, ОГСЭ) плюс те,
        /// что уже встречаются в базе данных. Дубликаты и пустые значения убраны.
        /// </summary>
        public static List<string> BuildGroupList(IEnumerable<string> codesFromDatabase)
        {
            var result = new List<string>(DefaultGroups);

            if (codesFromDatabase != null)
            {
                foreach (string code in codesFromDatabase)
                {
                    string group, number;
                    Split(code, out group, out number);
                    if (group.Length == 0) continue;
                    if (!result.Contains(group)) result.Add(group);
                }
            }

            return result;
        }
    }
}

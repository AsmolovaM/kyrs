using System;

namespace DisciplineDirectory.Models
{
    /// <summary>
    /// Дисциплина — основная сущность справочника.
    /// Обязательные атрибуты по заданию: название, преподаватель,
    /// количество часов, вид специальности.
    /// </summary>
    public class Discipline
    {
        public int DisciplineId { get; set; }

        /// <summary>Код дисциплины, например «МДК 01.01».</summary>
        public string Code { get; set; }

        /// <summary>Название дисциплины.</summary>
        public string Name { get; set; }

        public int TeacherId { get; set; }

        /// <summary>ФИО преподавателя (из JOIN, только для отображения).</summary>
        public string TeacherName { get; set; }

        public int SpecialtyId { get; set; }

        /// <summary>Код специальности, например «09.02.07».</summary>
        public string SpecialtyCode { get; set; }

        /// <summary>Название вида специальности.</summary>
        public string SpecialtyName { get; set; }

        /// <summary>Количество часов.</summary>
        public int Hours { get; set; }

        /// <summary>Семестр (1 или 2). Может быть не указан.</summary>
        public int? Semester { get; set; }

        public DateTime? UpdatedAt { get; set; }

        /// <summary>Строка для поиска/фильтра: код + название + преподаватель.</summary>
        public string SearchText
        {
            get
            {
                return string.Format("{0} {1} {2} {3}",
                    Code ?? string.Empty,
                    Name ?? string.Empty,
                    TeacherName ?? string.Empty,
                    SpecialtyName ?? string.Empty);
            }
        }

        public Discipline Clone()
        {
            return (Discipline)MemberwiseClone();
        }
    }
}

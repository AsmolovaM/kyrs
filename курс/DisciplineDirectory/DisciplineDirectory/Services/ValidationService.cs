using System;
using System.Collections.Generic;
using DisciplineDirectory.Models;

namespace DisciplineDirectory.Services
{
    /// <summary>
    /// Валидация данных формы. Отдельный класс позволяет покрыть
    /// правило проверки модульными тестами и не дублировать код в формах.
    /// </summary>
    public static class ValidationService
    {
        /// <summary>
        /// Проверить дисциплину перед сохранением.
        /// Возвращает список сообщений об ошибках (пустой список — данные корректны).
        /// </summary>
        public static List<string> Validate(Discipline d)
        {
            var errors = new List<string>();

            if (d == null)
            {
                errors.Add("Данные не переданы.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(d.Name))
                errors.Add("Название дисциплины обязательно для заполнения.");
            else if (d.Name.Trim().Length < 2)
                errors.Add("Название дисциплины должно содержать минимум 2 символа.");
            else if (d.Name.Trim().Length > 200)
                errors.Add("Название дисциплины не должно превышать 200 символов.");

            if (d.Code != null && d.Code.Length > 20)
                errors.Add("Код дисциплины не должен превышать 20 символов.");
            else if (string.IsNullOrWhiteSpace(d.Code))
                errors.Add("Код дисциплины обязателен (например, МДК 01.01).");

            if (d.TeacherId <= 0)
                errors.Add("Выберите преподавателя из списка.");

            if (d.SpecialtyId <= 0)
                errors.Add("Выберите вид специальности из списка.");

            if (d.Hours <= 0)
                errors.Add("Количество часов должно быть больше нуля.");
            else if (d.Hours > 2000)
                errors.Add("Количество часов не может превышать 2000.");

            if (d.Semester.HasValue && (d.Semester.Value < 1 || d.Semester.Value > 8))
                errors.Add("Номер семестра должен быть от 1 до 8.");

            return errors;
        }
    }
}

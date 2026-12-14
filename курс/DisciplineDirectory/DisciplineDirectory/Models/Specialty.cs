namespace DisciplineDirectory.Models
{
    /// <summary>Вид специальности (классификатор).</summary>
    public class Specialty
    {
        public int SpecialtyId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        /// <summary>Отображение в ComboBox: «09.02.07 — Информационные системы...».</summary>
        public override string ToString()
        {
            return string.Format("{0} — {1}", Code, Name);
        }
    }
}

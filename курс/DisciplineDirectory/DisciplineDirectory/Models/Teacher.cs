namespace DisciplineDirectory.Models
{
    /// <summary>Преподаватель.</summary>
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }

        public override string ToString()
        {
            return FullName;
        }
    }
}

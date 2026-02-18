namespace ForReferenceADO.Models
{
    public class Student
    {
        public int Id { get; set; }
        public required string StudentName { get; set; }
        public required string Department { get; set; }
        public Student() { }
        public Student(int id, string studentName, string department)
        {
            Id = id;
            StudentName = studentName;
            Department = department;
        }
    }
}

namespace Student_Management_System.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public int Level { get; set; }
        public string Status { get; set; }

        public Student(int studentID, string name,
                       string department, int level, string status)
        {
            StudentID = studentID;
            Name = name;
            Department = department;
            Level = level;
            Status = status;
        }
    }
}
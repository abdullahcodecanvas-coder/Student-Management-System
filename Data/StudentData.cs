using Student_Management_System.Models;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Data;

namespace Student_Management_System.Data
{
    public static class StudentData
    {
        public static Dictionary<int, Student> Students =
         new Dictionary<int, Student>()
         {
            { 225112316, new Student(225112316, "Mohamed Khaled Galal Omara", "Computer Science", 2, "Active") },
            { 225112465, new Student(225112465, "Mohamed Haytham Juma", "Computer Science", 2, "Active") },
             { 225107838 , new Student(225107838 , "ELSAYED MOHAMED MUSTAFA ELSAYED", "Computer Science", 2, "Active") },
            { 1003, new Student(1003, "Omar Khaled", "Cyber Security", 3, "Graduated") }
         };
        public static Queue<Student> WaitingList = new Queue<Student>();// Waiting List
        public static Stack<(string action, DateTime Date)> History =new Stack<(string action, DateTime Date)>();
        public static void AddHistory(string action)
        {
            History.Push((action,DateTime.Now)); 
            SaveHistory();

        }
        public static void SaveStudents()
        {
            List<string> lines= new List<string>();
            foreach (Student student in Students.Values)
            {
                lines.Add($"{student.StudentID}|{student.Name}|{student.Department}|{student.Level}|{student.Status}");
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.txt");
                File.WriteAllLines(filePath, lines);
            }
        }
        public static void LoadStudents()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "students.txt");

            if (File.Exists(filePath))
            {
                Students.Clear();

                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');

                    if (parts.Length == 5 &&
                        int.TryParse(parts[0], out int id) &&
                        int.TryParse(parts[3], out int level))
                    {
                        Student student = new Student(
                            id,
                            parts[1],
                            parts[2],
                            level,
                            parts[4]
                        );

                        Students.Add(id, student);
                    }
                }
            }
        }
        public static void SaveWaitingList()
        {
            List<string> lines = new List<string>();
            foreach(Student student in WaitingList)
            {
                lines.Add(student.StudentID.ToString());
            }
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "waiting.txt");
            File.WriteAllLines(filePath, lines);
        }
        public static void LoadWaitingList()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "waiting.txt");
            
            if(File.Exists(filePath))
            {
                WaitingList.Clear();
                string[] lines= File.ReadAllLines(filePath);
                foreach(string line in lines)
                {
                    if(int.TryParse(line, out int id))
                    {
                        if(Students.ContainsKey(id))
                        {
                            WaitingList.Enqueue(Students[id]);
                        }
                    }
                }
            }

        }
        public static void SaveHistory()
        {
            List<string> lines = new List<string>();

            foreach(var item in History)
            {
                lines.Add($"{item.action}|{item.Date}");

            }
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "history.txt");
            File.WriteAllLines(filePath, lines);
        }
        public static void LoadHistory()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "history.txt");
            if (File.Exists(filePath))
            {
                History.Clear();
                string[] lines = File.ReadAllLines(filePath);
                for(int i=lines.Length-1; i>=0; i--)
                {
                    string[] parts = lines[i].Split("|");
                    if(parts.Length == 2&&
                        DateTime.TryParse(parts[1], out DateTime date))
                    {
                        History.Push((parts[0], date));
                    }

                }
            }
        }
    }
}
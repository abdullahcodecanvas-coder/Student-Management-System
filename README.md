Student Management System
<p align="center">
  <strong>Built by CodeCanvas Abdullah</strong><br>
  <em>A desktop application for managing student records using C# and Windows Forms.</em>
</p>About the Project
Student Management System is a Windows desktop application built with C#, .NET 10, and Windows Forms. It provides a simple interface for managing student records, organizing a waiting list, tracking activities, and exporting student data.

The project also demonstrates the practical use of data structures such as Dictionary, Queue, and Stack, alongside basic file handling for storing information between application runs.
Features
- Dashboard: View the total number of students, active students, students in the waiting list, and graduated students.
- Add Students: Add a student with an ID, name, department, academic level, and status.
- Manage Students: Display student records, search by student ID, name, or department, view student details, and delete records.
- Waiting List: Add students to and remove students from a FIFO waiting list.
- Activity History: Track actions such as adding or deleting students and modifying the waiting list.
- Data Persistence: Save and load student records, waiting-list entries, and activity history using text files.
- CSV Export: Export student records to a CSV file.
Technologies Used
- Language: C#
- Framework: .NET 10 for Windows
- Desktop UI: Windows Forms
- IDE: Visual Studio
- Data Storage: Text files (TXT) and CSV export
- Core Concepts: Object-Oriented Programming, LINQ, File Handling, and Data Structures
Data Structures
Data Structure	Purpose in the Project
Dictionary<int, Student>	Stores students using their student ID as the key.
Queue<Student>	Manages the waiting list using the FIFO principle (First In, First Out).
Stack<(string action, DateTime Date)>	Stores activity history using the LIFO principle (Last In, First Out).
List<string>	Temporarily collects text lines before saving data to files.


Project Structure
Student-Management-System/
│
├── Data/
│   └── StudentData.cs
│
├── Models/
│   └── Student.cs
│
├── Properties/
│   └── Resources.resx
│
├── Resources/
│   └── Application images and icons
│
├── AddStudentForm.cs
├── StudentForm.cs
├── WaitingListForm.cs
├── HistoryForm.cs
├── MainForm.cs
├── Program.cs
└── StudentManagementSystem.csproj
Data Files
The application uses the following text files for local data persistence:
File	Description
students.txt	Stores student records.
waiting.txt	Stores student IDs in the waiting list.
history.txt	Stores activity descriptions and timestamps.


These files are created in the application's runtime directory when the corresponding data is saved.
Getting Started
Requirements
- Windows
- Visual Studio with .NET 10 support
- .NET 10 SDK
Run the Project
1. Clone this repository:
   git clone https://github.com/YOUR-USERNAME/Student-Management-System.git
2. Open Student Management System.slnx in Visual Studio.
3. Allow Visual Studio to restore and load the project.
4. Set the project as the startup project if necessary.
5. Run the application using F5 or Start.
Replace YOUR-USERNAME in the clone URL with your GitHub username.

Learning Goals
This project is intended to practice:
- Building desktop applications with C# and Windows Forms.
- Applying Object-Oriented Programming concepts.
- Choosing suitable data structures for different tasks.
- Using LINQ to filter and count data.
- Reading from and writing to text files.
- Connecting multiple forms in a Windows Forms application.
Author
CodeCanvas Abdullah

A coding space for learning, building, and sharing programming projects.
<p align="center">
  <strong>CodeCanvas Abdullah</strong><br>
  <em>Space for Creativity in Programming</em>
</p>

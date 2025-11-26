// Name: Jawharah Mused
// Course: CIS 199
// Assignment: Program 4
// Due Date: November 25, 2024

using System;

namespace Program4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Create five Student objects with test data
            Student student1 = new Student("John McLane", 3.6, 12, "Junior", "Computer Information Systems", true);
            Student student2 = new Student("Patrick Swayze", 3.8, 14, "Freshman", "Business Administration", true);
            Student student3 = new Student("Marty McFly", 3.3, 15, "Junior", "Chemistry", true);
            Student student4 = new Student("Dolly Parton", 3.6, 12, "Sophomore", "Mechanical Engineering", true);
            Student student5 = new Student("Harvey Specter", 2.8, 18, "Senior", "Criminal Justice", false);

            // Step 2: Store the students in an array
            Student[] students = { student1, student2, student3, student4, student5 };

            // Step 3: Display original student data
            Console.WriteLine("--Current Students--");
            DisplayStudents(students);

            // Step 4: Modify student data
            student1.Name = "John Marston"; // Update name
            student2.GPA = 3.7; // Adjust GPA
            student3.CreditHours = 9; // Adjust credit hours
            student4.Unenroll(); // Change enrollment status to false
            student5.Enroll(); // Change enrollment status to true

            // Step 5: Display updated student data
            Console.WriteLine("--After Changes--");
            DisplayStudents(students);

            // Step 6: Keep the console open until the user presses 'X'
            Console.WriteLine("\nPress 'X' to exit.");
            while (Console.ReadKey().KeyChar != 'X')
            {
                Console.WriteLine("\nPress 'X' to exit."); // Prompt until the user presses X
            }
        }

        // Method to display student information
        // Precondition: Students array must not be null
        // Postcondition: Prints student data to the console
        public static void DisplayStudents(Student[] students)
        {
            foreach (Student student in students)
            {
                Console.WriteLine(student.ToString()); // Calls the ToString method of the Student class
            }
        }
    }
}

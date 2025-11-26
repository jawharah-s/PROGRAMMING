// Name: Jawharah Mused
// Course: CIS 199
// Assignment: Program 4
// Due Date: November 25, 2024

using System;

namespace Program4
{
    internal class Student
    {
        // Constants for default GPA and credit hours
        private const double DEFAULT_GPA = 4.0; // Default GPA if input is invalid
        private const int DEFAULT_CREDITS = 12; // Default credit hours if input is invalid

        // Fields to hold student information
        private string _name; // The student's name
        private double _gpa; // The student's GPA
        private int _creditHours; // The student's credit hours
        private string _classification; // The student's classification (Freshman, etc.)
        private string _major; // The student's major
        private bool _enrollmentStatus; // Whether the student is enrolled or not

        // Constructor: Initializes a new Student object with the given data
        public Student(string name, double gpa, int creditHours, string classification, string major, bool enrollmentStatus)
        {
            Name = name; // Use the Name property to set the name
            GPA = gpa; // Use the GPA property to validate and set the GPA
            CreditHours = creditHours; // Use the CreditHours property to validate and set the credit hours
            Classification = classification; // Set classification directly
            Major = major; // Set major directly
            _enrollmentStatus = enrollmentStatus; // Directly set the enrollment status
        }

        // Property for the student's name
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        // Property for the student's GPA with validation
        public double GPA
        {
            get { return _gpa; }
            set
            {
                // Ensure GPA is between 0.0 and 4.0
                if (value >= 0.0 && value <= 4.0)
                    _gpa = value;
                else
                    _gpa = DEFAULT_GPA; // Use default GPA if invalid
            }
        }

        // Property for the student's credit hours with validation
        public int CreditHours
        {
            get { return _creditHours; }
            set
            {
                // Ensure credit hours are between 0 and 18
                if (value >= 0 && value <= 18)
                    _creditHours = value;
                else
                    _creditHours = DEFAULT_CREDITS; // Use default credit hours if invalid
            }
        }

        // Property for the student's classification (e.g., Freshman, Sophomore)
        public string Classification
        {
            get { return _classification; }
            set { _classification = value; }
        }

        // Property for the student's major
        public string Major
        {
            get { return _major; }
            set { _major = value; }
        }

        // Method to enroll the student
        public void Enroll()
        {
            _enrollmentStatus = true; // Set enrollment status to true
        }

        // Method to unenroll the student
        public void Unenroll()
        {
            _enrollmentStatus = false; // Set enrollment status to false
        }

        // Method to check if the student is enrolled
        public bool IsEnrolled()
        {
            return _enrollmentStatus; // Return the enrollment status
        }

        // Method to return student details as a string
        public override string ToString()
        {
            // Use string interpolation and Environment.NewLine for formatting
            return $"Name: {Name}{Environment.NewLine}" +
                   $"GPA: {GPA:F1}{Environment.NewLine}" +
                   $"Credit Hours: {CreditHours}{Environment.NewLine}" +
                   $"Classification: {Classification}{Environment.NewLine}" +
                   $"Major: {Major}{Environment.NewLine}" +
                   $"Enrolled: {IsEnrolled()}{Environment.NewLine}";
        }
    }
}


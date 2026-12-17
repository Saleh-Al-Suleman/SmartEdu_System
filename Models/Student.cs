using SmartEdu_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.Models
{
    public class Student : Person, IReportable
    {
        public Dictionary <string,double> CourseGrades {  get;} = new Dictionary <string,double>();

        public Student(int id, string fullName, string email)
            : base(id, fullName, email)
        {
        }

        public double CalculateGPA()
        {
            if (CourseGrades.Count == 0)
                return 0.0;

            double sum = 0;
            
            foreach(var Grade in CourseGrades)
            {
                sum += Grade.Value;
            }
            return sum / CourseGrades.Count;
        }

        public bool IsHonorRoll()
        {
            return CalculateGPA() > 85.0;
        }

        public override string GetRoleDescription()
        {
            return "Student - Enrolled Learner";
        }

        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine(" | {0,-10} | Courses: {1,-2} | GPA: {2,6:F2}%",
                "Student", CourseGrades.Count, CalculateGPA());
        }

        public string GenerateSummaryReport()
        {
            string status = IsHonorRoll() ? "Honor Roll" : "Regular";
            return $"{"[Student]",-12} | {ID,-5} | {FullName,-16} | Courses: {CourseGrades.Count,-2} | GPA: {CalculateGPA(),6:F2}% | {status}";
        }

    }
}

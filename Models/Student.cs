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
            Console.WriteLine(" | {0,-28} | Courses: {1,-3} | GPA: {2,6:F2}%", GetRoleDescription(), CourseGrades.Count, CalculateGPA());
        }
        public string GenerateSummaryReport()
        {
            string status = IsHonorRoll() ? "Honor Roll" : "Regular";
            return string.Format("{0,-12} | {1,-6} | {2,-20} | Courses: {3,-3} | GPA: {4,6:F2}% | {5,-10}", "[Student]", ID, FullName, CourseGrades.Count, CalculateGPA(), status);
        }
    }
}

using SmartEdu_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.Models
{
    public class Instructor:Person,IReportable
    {
        private string _specialization = string.Empty;
        private double _baseSalary;

        public string Specialization
        {
            get { return _specialization; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    _specialization = value;
                else
                    Console.WriteLine("Specialization cannot be empty.");
            }
        }

        public double BaseSalary
        {
            get { return _baseSalary; }
            set
            {
                if (value >= 0)
                    _baseSalary = value;
                else
                    Console.WriteLine("Base salary cannot be negative.");
            }
        }

        public List<string> AssignedCourses { get; } = new List<string>();
        public Instructor(int id, string fullName, string email, string specialization, double baseSalary)
            : base(id, fullName, email)
        {
            Specialization = specialization;
            BaseSalary = baseSalary;
        }

        public double CalculateTotalSalary()
        {
            double courseBonus = AssignedCourses.Count * 150;
            return BaseSalary + courseBonus;
        }

        public override string GetRoleDescription()
        {
            return $"Instructor - Specialist in {Specialization}";
        }

        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine(" | {0,-28} | Courses: {1,-3} | Salary: {2,10:C}", GetRoleDescription(), AssignedCourses.Count, CalculateTotalSalary());
        }

        public string GenerateSummaryReport()
        {
            return string.Format("{0,-12} | {1,-6} | {2,-20} | Spec: {3,-12} | Courses: {4,-3} | Salary: {5,10:C}", "[Instructor]", ID, FullName, Specialization, AssignedCourses.Count, CalculateTotalSalary());
        }
    }
}

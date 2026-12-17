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
            Console.WriteLine(" | {0,-10} | Courses: {1,-2} | Salary: {2,8:F2}",
                "Instructor", AssignedCourses.Count, CalculateTotalSalary());
        }

        public string GenerateSummaryReport()
        {
            return $"{"[Instructor]",-12} | {ID,-5} | {FullName,-16} | Spec: {Specialization,-14} | Courses: {AssignedCourses.Count,-2} | Salary: {CalculateTotalSalary(),8:F2}";
        }

    }
}

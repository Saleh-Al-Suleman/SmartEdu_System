using SmartEdu_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.Models
{
    public abstract class Course:IReportable,IDiscountable
    {
        private string _title = string.Empty;
        private double _basePrice;

        public string CourseCode { get; }

        public string Title
        {
            get { return _title; }

            set
            {
                if (!string.IsNullOrEmpty(value))
                    _title = value;
                else
                    Console.WriteLine("Course title cannot be empty.");
            }
        }

        public double BasePrice
        {
            get
            {
                return _basePrice;
            }
            set
            {
                if (value >= 0)
                    _basePrice = value;
                else
                    Console.WriteLine("Base Price Can not be under 0 .... please choose another.");
            }
        }

        public Instructor AssignedInstructor { get; set; }
        public List<Student> EnrolledStudents { get; } = new List<Student>();

        protected Course (string courseCode,string titel,double basePrice, Instructor assignedInstructor)
        {
            if(!string.IsNullOrEmpty(courseCode))
                CourseCode = courseCode;
            else
                Console.WriteLine("Course code cannot be empty.");

            CourseCode = courseCode;
            Title = titel;
            BasePrice = basePrice;
            AssignedInstructor = assignedInstructor;
        }

        public abstract double CalculateFinalPrice();

        public double ApplyDiscount(double percentage)
        {
            if (percentage < 0 && percentage > 100) 
            {
                Console.WriteLine("Discount percentage must be between 0 and 100.");
                return CalculateFinalPrice();
            }
            double currentPrice = CalculateFinalPrice();
            double discountAmount = currentPrice * (percentage / 100);
            BasePrice -= BasePrice * (percentage / 100);
            return currentPrice - discountAmount;
        }

        public virtual string GenerateSummaryReport()
        {
            return $"{"[Course]",-12} | {CourseCode,-8} | {Title,-22} | Instructor: {AssignedInstructor.FullName,-18} | Students: {EnrolledStudents.Count,-3} | Final Price: {CalculateFinalPrice(),9:C}";
        }
    }
}

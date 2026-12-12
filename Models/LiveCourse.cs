using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.Models
{
    public class LiveCourse : Course
    {
        private int _MaxSeats;

        public DateTime Schedule { get; set; }
        public int MaxSeats
        {
            get { return _MaxSeats; }
            set
            {
                if (value > 0)
                    _MaxSeats = value;
                else
                    Console.WriteLine("Max seats must be greater than zero.");
            }
        }

        public LiveCourse(string courseCode, string title, double basePrice, Instructor instructor, DateTime schedule, int maxSeats)
            : base(courseCode, title, basePrice, instructor)
        {
            MaxSeats = maxSeats;
            Schedule = schedule;
        }

        public bool HasAvailableSeats()
        {
            return EnrolledStudents.Count < MaxSeats;
        }

        public override double CalculateFinalPrice()
        {
            return BasePrice * 1.10;
        }

        public override string GenerateSummaryReport()
        {
            return string.Format("{0,-12} | {1,-8} | {2,-22} | Seats: {3,2}/{4,-2} | Date: {5:yyyy-MM-dd} | Price: {6,9:C}",
                "[Live]", CourseCode, Title, EnrolledStudents.Count, MaxSeats, Schedule, CalculateFinalPrice());
        }
    }
}


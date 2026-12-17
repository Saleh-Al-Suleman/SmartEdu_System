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
            return $"{"[LiveCourse]",-12} | {CourseCode,-7} | {Title,-18} | Seats: {EnrolledStudents.Count}/{MaxSeats,-2} | Date: {Schedule:yyyy-MM-dd} | Price: {CalculateFinalPrice(),7:F2}";
        }

    }
}


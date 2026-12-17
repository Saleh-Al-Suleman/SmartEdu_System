using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.Models
{
    public class RecordedCourse : Course
    {
        private int _totalVideosCount;

        public int TotalVideosCount
        {
            get { return _totalVideosCount; }
            set
            {
                if (value > 0)
                    _totalVideosCount = value;
                else
                    Console.WriteLine("Total videos count must be positive.");
            }
        }

        public bool HasLifetimeAccess { get; set; }

        public RecordedCourse(string courseCode, string title, double basePrice, Instructor instructor, int totalVideosCount, bool hasLifetimeAccess)
            : base(courseCode, title, basePrice, instructor)
        {
            TotalVideosCount = totalVideosCount;
            HasLifetimeAccess = hasLifetimeAccess;
        }

        public override double CalculateFinalPrice()
        {
            return HasLifetimeAccess ? BasePrice + 20.0 : BasePrice;
        }

        public override string GenerateSummaryReport()
        {
            string accessText = HasLifetimeAccess ? "Lifetime" : "Limited";
            return $"{"[RecCourse]",-12} | {CourseCode,-7} | {Title,-18} | Videos: {TotalVideosCount,-3} | Access: {accessText,-8} | Price: {CalculateFinalPrice(),7:F2}";
        }

    }
}

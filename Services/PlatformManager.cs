using SmartEdu_System.Interfaces;
using SmartEdu_System.Models;
using System;
using System.Collections.Generic;

namespace SmartEdu_System.Services
{
    public class PlatformManager
    {
        /// <summary>
        /// Stores all registered users (Students and Instructors) indexed by their unique ID.
        /// </summary>
        public Dictionary<int, Person> Users { get; } = new Dictionary<int, Person>();

        /// <summary>
        /// Stores all available courses (Live and Recorded) indexed by their unique CourseCode.
        /// </summary>
        public Dictionary<string, Course> Courses { get; } = new Dictionary<string, Course>();

        /// <summary>
        /// Chronological audit log recording system operations.
        /// </summary>
        public List<string> ActivityLogs { get; } = new List<string>();

        /// <summary>
        /// Registers a new user (Student or Instructor) after validating uniqueness of the ID.
        /// </summary>
        /// <param name="user">The user instance to register.</param>
        public void AddUser(Person user)
        {
            if (user == null || user.ID <= 0)
            {
                Console.WriteLine("Invalid user data.");
                return;
            }

            if (Users.ContainsKey(user.ID))
            {
                Console.WriteLine($"Error: User with ID {user.ID} already exists.");
                return;
            }

            Users.Add(user.ID, user);
            ActivityLogs.Add($"Added {user.GetRoleDescription()} - ID: {user.ID}, Name: {user.FullName}");
            Console.WriteLine($"User '{user.FullName}' added successfully.");
        }

        /// <summary>
        /// Creates a new course and links it to an existing registered instructor.
        /// </summary>
        /// <param name="course">The course instance to create.</param>
        public void CreateCourse(Course course)
        {
            if (course == null || string.IsNullOrWhiteSpace(course.CourseCode))
            {
                Console.WriteLine("Invalid course data.");
                return;
            }

            if (Courses.ContainsKey(course.CourseCode))
            {
                Console.WriteLine($"Error: Course with code '{course.CourseCode}' already exists.");
                return;
            }

            if (course.AssignedInstructor == null || !Users.ContainsKey(course.AssignedInstructor.ID))
            {
                Console.WriteLine("Error: Assigned instructor is not registered in the system.");
                return;
            }

            Courses.Add(course.CourseCode, course);
            course.AssignedInstructor.AssignedCourses.Add(course.CourseCode);
            ActivityLogs.Add($"Created Course '{course.Title}' ({course.CourseCode}) assigned to {course.AssignedInstructor.FullName}");
            Console.WriteLine($"Course '{course.Title}' created successfully.");
        }

        /// <summary>
        /// Enrolls a registered student into a course, checking for duplicates and seat availability.
        /// </summary>
        /// <param name="studentId">The unique ID of the student.</param>
        /// <param name="courseCode">The unique code of the target course.</param>
        public void EnrollStudent(int studentId, string courseCode)
        {
            if (!Users.ContainsKey(studentId))
            {
                Console.WriteLine($"Error: Student with ID {studentId} not found.");
                return;
            }

            if (Users[studentId].GetType() != typeof(Student))
            {
                Console.WriteLine($"Error: ID {studentId} belongs to an Instructor, not a Student.");
                return;
            }

            if (!Courses.ContainsKey(courseCode))
            {
                Console.WriteLine($"Error: Course '{courseCode}' not found.");
                return;
            }

            Student student = (Student)Users[studentId];
            Course course = Courses[courseCode];

            if (student.CourseGrades.ContainsKey(courseCode))
            {
                Console.WriteLine($"Error: Student '{student.FullName}' is already enrolled in '{course.Title}'.");
                return;
            }

            if (course.GetType() == typeof(LiveCourse))
            {
                LiveCourse liveCourse = (LiveCourse)course;
                if (!liveCourse.HasAvailableSeats())
                {
                    Console.WriteLine($"Error: Live course '{liveCourse.Title}' is full ({liveCourse.MaxSeats} seats).");
                    return;
                }
            }

            course.EnrolledStudents.Add(student);
            student.CourseGrades.Add(courseCode, 0.0);
            ActivityLogs.Add($"Enrolled Student {student.FullName} (ID: {studentId}) in Course {courseCode}");
            Console.WriteLine($"Student '{student.FullName}' enrolled in '{course.Title}' successfully.");
        }

        /// <summary>
        /// Assigns or updates a student's grade (0–100) for an enrolled course.
        /// </summary>
        /// <param name="studentId">The unique ID of the student.</param>
        /// <param name="courseCode">The unique code of the course.</param>
        /// <param name="grade">The numeric grade between 0 and 100.</param>
        public void UpdateStudentGrade(int studentId, string courseCode, double grade)
        {
            if (grade < 0 || grade > 100)
            {
                Console.WriteLine("Error: Grade must be between 0 and 100.");
                return;
            }

            if (!Users.ContainsKey(studentId))
            {
                Console.WriteLine($"Error: Student with ID {studentId} not found.");
                return;
            }

            if (Users[studentId].GetType() != typeof(Student))
            {
                Console.WriteLine($"Error: ID {studentId} belongs to an Instructor, not a Student.");
                return;
            }

            Student student = (Student)Users[studentId];

            if (!student.CourseGrades.ContainsKey(courseCode))
            {
                Console.WriteLine($"Error: Student '{student.FullName}' is not enrolled in course '{courseCode}'.");
                return;
            }

            student.CourseGrades[courseCode] = grade;
            ActivityLogs.Add($"Updated grade for Student {student.FullName} (ID: {studentId}) in {courseCode} to {grade}");
            Console.WriteLine($"Grade updated to {grade} for '{student.FullName}' in '{courseCode}'.");
        }

        /// <summary>
        /// Applies a percentage discount to a course via the IDiscountable interface.
        /// </summary>
        /// <param name="courseCode">The unique code of the target course.</param>
        /// <param name="percentage">The discount percentage (0–100).</param>
        public void ApplyCourseDiscount(string courseCode, double percentage)
        {
            if (!Courses.ContainsKey(courseCode))
            {
                Console.WriteLine($"Error: Course '{courseCode}' not found.");
                return;
            }

            Course course = Courses[courseCode];
            double priceBefore = course.CalculateFinalPrice();

            IDiscountable discountableCourse = course;
            double priceAfter = discountableCourse.ApplyDiscount(percentage);

            ActivityLogs.Add($"Applied {percentage}% discount to Course {courseCode} (Price: {priceBefore:F2} -> {priceAfter:F2})");
            Console.WriteLine($"Discount applied to '{course.Title}': {priceBefore:F2} -> {priceAfter:F2}");
        }

        /// <summary>
        /// Displays a unified polymorphic report across all registered users, courses, and honor roll students.
        /// </summary>
        public void DisplayComprehensiveReport()
        {
            Console.WriteLine("\n=== SmartEdu System - Comprehensive Report ===");

            Console.WriteLine("\n--- Users Profiles & Summaries ---");
            foreach (Person person in Users.Values)
            {
                person.DisplayProfile();
                IReportable reportableUser = (IReportable)person;
                Console.WriteLine(reportableUser.GenerateSummaryReport());
            }

            Console.WriteLine("\n--- Courses Summaries ---");
            foreach (Course course in Courses.Values)
            {
                Console.WriteLine(course.GenerateSummaryReport());
            }

            Console.WriteLine("\n--- Honor Roll Students (GPA > 85%) ---");
            bool hasHonorStudents = false;
            foreach (Person person in Users.Values)
            {
                if (person.GetType() == typeof(Student))
                {
                    Student student = (Student)person;
                    if (student.IsHonorRoll())
                    {
                        Console.WriteLine($"* {student.FullName} (ID: {student.ID}) - GPA: {student.CalculateGPA():F2}%");
                        hasHonorStudents = true;
                    }
                }
            }

            if (!hasHonorStudents)
            {
                Console.WriteLine("No students on the Honor Roll yet.");
            }

            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"Recent Activity Logs: {ActivityLogs.Count} operations recorded.\n");
        }
    }
}

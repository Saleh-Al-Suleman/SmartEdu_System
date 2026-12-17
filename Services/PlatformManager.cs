using SmartEdu_System.Interfaces;
using SmartEdu_System.Models;
using SmartEdu_System.UI;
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
            if (user == null || user.ID <= 0 || string.IsNullOrWhiteSpace(user.FullName) || string.IsNullOrWhiteSpace(user.Email))
            {
                ConsoleHelper.PrintError("\nOperation aborted: User was not added due to invalid data.\n");
                return;
            }
            if (user == null || user.ID <= 0)
            {
                ConsoleHelper.PrintError("\nInvalid user data.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (Users.ContainsKey(user.ID))
            {
                ConsoleHelper.PrintError($"\nError: User with ID {user.ID} already exists.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            Users.Add(user.ID, user);
            ActivityLogs.Add($"Added {user.GetRoleDescription()} - ID: {user.ID}, Name: {user.FullName}");
            ConsoleHelper.PrintSuccess($"\nUser '{user.FullName}' added successfully.\n");
        }

        /// <summary>
        /// Creates a new course and links it to an existing registered instructor.
        /// </summary>
        /// <param name="course">The course instance to create.</param>
        public void CreateCourse(Course course)
        {
            if (course == null || string.IsNullOrWhiteSpace(course.CourseCode))
            {
                ConsoleHelper.PrintError("\nInvalid course data.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (Courses.ContainsKey(course.CourseCode))
            {
                ConsoleHelper.PrintError($"\nError: Course with code '{course.CourseCode}' already exists.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (course.AssignedInstructor == null || !Users.ContainsKey(course.AssignedInstructor.ID))
            {
                ConsoleHelper.PrintError("\nError: Assigned instructor is not registered in the system.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            Courses.Add(course.CourseCode, course);
            course.AssignedInstructor.AssignedCourses.Add(course.CourseCode);
            ActivityLogs.Add($"Created Course '{course.Title}' ({course.CourseCode}) assigned to {course.AssignedInstructor.FullName}");
            ConsoleHelper.PrintSuccess($"\nCourse '{course.Title}' created successfully.\n");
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
                ConsoleHelper.PrintError($"\nError: Student with ID {studentId} not found.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (Users[studentId].GetType() != typeof(Student))
            {
                ConsoleHelper.PrintError($"\nError: ID {studentId} belongs to an Instructor, not a Student.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (!Courses.ContainsKey(courseCode))
            {
                ConsoleHelper.PrintError($"\nError: Course '{courseCode}' not found.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            Student student = (Student)Users[studentId];
            Course course = Courses[courseCode];

            if (student.CourseGrades.ContainsKey(courseCode))
            {
                ConsoleHelper.PrintError($"\nError: Student '{student.FullName}' is already enrolled in '{course.Title}'.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (course.GetType() == typeof(LiveCourse))
            {
                LiveCourse liveCourse = (LiveCourse)course;
                if (!liveCourse.HasAvailableSeats())
                {
                    ConsoleHelper.PrintError($"\nError: Live course '{liveCourse.Title}' is full ({liveCourse.MaxSeats} seats).\n");
                    ConsoleHelper.PauseConsole();
                    return;
                }
            }

            course.EnrolledStudents.Add(student);
            student.CourseGrades.Add(courseCode, 0.0);
            ActivityLogs.Add($"Enrolled Student {student.FullName} (ID: {studentId}) in Course {courseCode}");
            ConsoleHelper.PrintSuccess($"\nStudent '{student.FullName}' enrolled in '{course.Title}' successfully.\n");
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
                ConsoleHelper.PrintError("\nError: Grade must be between 0 and 100.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (!Users.ContainsKey(studentId))
            {
                ConsoleHelper.PrintError($"\nError: Student with ID {studentId} not found.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            if (Users[studentId].GetType() != typeof(Student))
            {
                ConsoleHelper.PrintError($"\nError: ID {studentId} belongs to an Instructor, not a Student.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            Student student = (Student)Users[studentId];

            if (!student.CourseGrades.ContainsKey(courseCode))
            {
                ConsoleHelper.PrintError($"\nError: Student '{student.FullName}' is not enrolled in course '{courseCode}'.\n");
                ConsoleHelper.PauseConsole();
                return;
            }

            student.CourseGrades[courseCode] = grade;
            ActivityLogs.Add($"Updated grade for Student {student.FullName} (ID: {studentId}) in {courseCode} to {grade}");
            ConsoleHelper.PrintSuccess($"\nGrade updated to {grade} for '{student.FullName}' in '{courseCode}'.\n");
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
                ConsoleHelper.PrintError($"Error: Course '{courseCode}' not found.");
                ConsoleHelper.PauseConsole();
                return;
            }

            Course course = Courses[courseCode];
            double priceBefore = course.CalculateFinalPrice();

            IDiscountable discountableCourse = course;
            double priceAfter = discountableCourse.ApplyDiscount(percentage);

            ActivityLogs.Add($"Applied {percentage}% discount to Course {courseCode} (Price: {priceBefore:F2} -> {priceAfter:F2})");
            ConsoleHelper.PrintHeader($"Discount applied to '{course.Title}': {priceBefore:F2} -> {priceAfter:F2}");
        }

        /// <summary>
        /// Displays a unified polymorphic report across all registered users, courses, and honor roll students.
        /// </summary>
        public void DisplayComprehensiveReport()
        {
            ConsoleHelper.PrintHeader("\n=========================================================================================================");
            ConsoleHelper.PrintHeader("{0,65}", "SMARTEDU SYSTEM - COMPREHENSIVE REPORT");
            ConsoleHelper.PrintHeader("=========================================================================================================");

            // 1. Users Profiles
            ConsoleHelper.PrintHeader("\n[1] USERS PROFILES");
            ConsoleHelper.PrintInfo("---------------------------------------------------------------------------------------------------------");
            ConsoleHelper.PrintHeader("{0,-5} | {1,-16} | {2,-20} | {3,-10} | {4,-25}",
                "ID", "Full Name", "Email", "Role", "Details");
            ConsoleHelper.PrintInfo("---------------------------------------------------------------------------------------------------------");

            if (Users.Count == 0)
            {
                ConsoleHelper.PrintWarning("{0,-40}", "No users registered in the system.");
            }
            else
            {
                foreach (Person person in Users.Values)
                {
                    person.DisplayProfile();
                }
            }

            // 2. Users Summaries via IReportable
            ConsoleHelper.PrintHeader("\n[2] USERS POLYMORPHIC SUMMARIES");
            ConsoleHelper.PrintInfo("---------------------------------------------------------------------------------------------------------");
            if (Users.Count == 0)
            {
                ConsoleHelper.PrintWarning("{0,-40}", "No user summaries available.");
            }
            else
            {
                foreach (Person person in Users.Values)
                {
                    IReportable reportableUser = (IReportable)person;
                    ConsoleHelper.PrintBodyMenu("{0,-100}", reportableUser.GenerateSummaryReport());
                }
            }

            // 3. Courses Summaries
            ConsoleHelper.PrintHeader("\n[3] COURSES SUMMARIES");
            ConsoleHelper.PrintInfo("---------------------------------------------------------------------------------------------------------");
            if (Courses.Count == 0)
            {
                ConsoleHelper.PrintWarning("{0,-40}", "No courses created in the system.");
            }
            else
            {
                foreach (Course course in Courses.Values)
                {
                    ConsoleHelper.PrintBodyMenu("{0,-100}", course.GenerateSummaryReport());
                }
            }

            // 4. Honor Roll Students
            ConsoleHelper.PrintHeader("\n[4] HONOR ROLL STUDENTS (GPA > 85%)");
            ConsoleHelper.PrintInfo("---------------------------------------------------------------------------------------------------------");
            ConsoleHelper.PrintHeader("{0,-8} | {1,-25} | {2,-25} | {3,-15}",
                "ID", "Student Name", "Email", "Cumulative GPA");
            ConsoleHelper.PrintInfo("---------------------------------------------------------------------------------------------------------");

            bool hasHonorStudents = false;
            foreach (Person person in Users.Values)
            {
                if (person.GetType() == typeof(Student))
                {
                    Student student = (Student)person;
                    if (student.IsHonorRoll())
                    {
                        ConsoleHelper.PrintSuccess("{0,-8} | {1,-25} | {2,-25} | {3,13:F2}%",
                            student.ID, student.FullName, student.Email, student.CalculateGPA());
                        hasHonorStudents = true;
                    }
                }
            }

            if (!hasHonorStudents)
            {
                ConsoleHelper.PrintWarning("{0,-40}", "No students on the Honor Roll yet.");
            }

            // 5. Activity Logs Summary
            ConsoleHelper.PrintInfo("\n=========================================================================================================");
            ConsoleHelper.PrintSuccess("{0,-30} : {1} operations recorded.", "Recent Activity Logs", ActivityLogs.Count);
            ConsoleHelper.PrintInfo("=========================================================================================================\n");
        }

    }
}

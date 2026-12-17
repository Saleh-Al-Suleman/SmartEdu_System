using SmartEdu_System.Models;
using SmartEdu_System.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.UI
{
    public class ConsoleMenu
    {
        public enum TypeUser : short
        {
            student = 1, instructor = 2
        }
        public enum CourseType : short
        {
            Live = 1, Recorded = 2
        }

        public enum MenuOption : short
        {
            Exit = 0, AddUser = 1, CreateCourse = 2, EnrollStudent = 3, UpdateGrade = 4, ApplyDiscount = 5, DisplayReport = 6
        }
        private readonly PlatformManager _manager = new PlatformManager();

        /// <summary>
        /// Starts the main interactive application loop.
        /// </summary>
        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                DisplayMainMenu();

                if (!short.TryParse(Console.ReadLine(), out short choiceNumber))
                {
                    ConsoleHelper.PrintError("\nInvalid input. Please enter a valid number.\n");
                    ConsoleHelper.PauseConsole();
                    continue;
                }

                MenuOption selectedOption = (MenuOption)choiceNumber;

                try
                {
                    switch (selectedOption)
                    {
                        case MenuOption.AddUser:
                            HandleAddUser();
                            ConsoleHelper.PauseConsole();
                            break;
                        case MenuOption.CreateCourse:
                            HandleCreateCourse();
                            ConsoleHelper.PauseConsole();
                            break;
                        case MenuOption.EnrollStudent:
                            HandleEnrollStudent();
                            ConsoleHelper.PauseConsole();
                            break;
                        case MenuOption.UpdateGrade:
                            HandleUpdateGrade();
                            ConsoleHelper.PauseConsole();
                            break;
                        case MenuOption.ApplyDiscount:
                            HandleApplyDiscount();
                            ConsoleHelper.PauseConsole();
                            break;
                        case MenuOption.DisplayReport:
                            Console.Clear();
                            _manager.DisplayComprehensiveReport();
                            ConsoleHelper.PauseConsole();
                            break;
                        case MenuOption.Exit:
                            isRunning = false;
                            ConsoleHelper.PrintWarning("\nExiting SmartEdu System. Goodbye!\n");
                            ConsoleHelper.PauseConsole();
                            break;
                        default:
                            ConsoleHelper.PrintError("\nInvalid option. Please select a number from 0 to 6.\n");
                            ConsoleHelper.PauseConsole();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                }
            }
        }
        private void DisplayMainMenu()
        {
            ConsoleHelper.PrintHeader("==========================================");
            ConsoleHelper.PrintHeader("        SmartEdu System - Main Menu       ");
            ConsoleHelper.PrintHeader("==========================================");
            ConsoleHelper.PrintBodyMenu("1. Add New User [Student or Instructor]");
            ConsoleHelper.PrintBodyMenu("2. Create New Course [Live or Recorded]");
            ConsoleHelper.PrintBodyMenu("3. Enroll Student in a Course");
            ConsoleHelper.PrintBodyMenu("4. Assign or Update Student Grade");
            ConsoleHelper.PrintBodyMenu("5. Apply Discount to a Course");
            ConsoleHelper.PrintBodyMenu("6. Display Comprehensive Report");
            ConsoleHelper.PrintBodyMenu("0. Exit");
            ConsoleHelper.PrintHeader("==========================================");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Select an option: ");
        }

        
        private void HandleAddUser()
        {
            short type = _ReadOption("Select User Type [1] => Student, [2] => Instructor: ");
            TypeUser userType = (TypeUser)type;

            switch (userType)
            {
                case TypeUser.student:
                    if (_TryReadPersonInfo(out int studentId, out string studentName, out string studentEmail))
                    {
                        Student student = new Student(studentId, studentName, studentEmail);
                        _manager.AddUser(student);
                    }
                    break;

                case TypeUser.instructor:
                    if (_TryReadPersonInfo(out int instId, out string instName, out string instEmail))
                    {
                        Console.Write("Enter Specialization: ");
                        string spec = Console.ReadLine() ?? string.Empty;

                        Console.Write("Enter Base Salary: ");
                        if (!double.TryParse(Console.ReadLine(), out double salary) || salary < 0)
                        {
                            ConsoleHelper.PrintError("\nError: Invalid salary amount.\n");
                            ConsoleHelper.PauseConsole();
                            return;
                        }

                        Instructor instructor = new Instructor(instId, instName, instEmail, spec, salary);
                        _manager.AddUser(instructor);
                    }
                    break;

                default:
                    ConsoleHelper.PrintError("\nError: Invalid user type selected.\n");
                    ConsoleHelper.PauseConsole();
                    break;
            }
        }

        private short _ReadOption(string message)
        {
            short option;
            while (true)
            {
                Console.Write(message);
                if (short.TryParse(Console.ReadLine(), out option))
                {
                    return option;
                }
                ConsoleHelper.PrintError("\nInvalid input. Please enter a valid number.\n");
                ConsoleHelper.PauseConsole();
            }
        }

        private bool _TryReadPersonInfo(out int id, out string name, out string email)
        {
            id = 0;
            name = string.Empty;
            email = string.Empty;

            Console.Write("Enter ID: ");
            if (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                ConsoleHelper.PrintError("\nError: Invalid ID format.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            Console.Write("Enter Full Name: ");
            name = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                ConsoleHelper.PrintError("\nError: Full name cannot be empty.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            Console.Write("Enter Email: ");
            email = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            {
                ConsoleHelper.PrintError("\nError: Invalid email address. Must contain '@'.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            return true;
        }



        private void HandleCreateCourse()
        {
            short type = _ReadOption("Select Course Type [1] => Live Course, [2] => Recorded Course: ");
            CourseType courseType = (CourseType)type;

            switch (courseType)
            {
                case CourseType.Live:
                    if (_TryReadCourseInfo(out string liveCode, out string liveTitle, out double livePrice, out Instructor? liveInstructor) && liveInstructor != null)
                    {
                        Console.Write("Enter Max Seats: ");
                        if (!int.TryParse(Console.ReadLine(), out int maxSeats) || maxSeats <= 0)
                        {
                            ConsoleHelper.PrintError("\nError: Invalid seat count.\n");
                            ConsoleHelper.PauseConsole();
                            return;
                        }

                        Console.Write("Enter Schedule Date (yyyy-mm-dd): ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime schedule))
                        {
                            ConsoleHelper.PrintError("\nError: Invalid date format.\n");
                            ConsoleHelper.PauseConsole();
                            return;
                        }

                        LiveCourse liveCourse = new LiveCourse(liveCode, liveTitle, livePrice, liveInstructor, schedule, maxSeats);
                        _manager.CreateCourse(liveCourse);
                    }
                    break;

                case CourseType.Recorded:
                    if (_TryReadCourseInfo(out string recCode, out string recTitle, out double recPrice, out Instructor? recInstructor) && recInstructor != null)
                    {
                        Console.Write("Enter Total Videos Count: ");
                        if (!int.TryParse(Console.ReadLine(), out int videos) || videos <= 0)
                        {
                            ConsoleHelper.PrintError("\nError: Invalid video count.\n");
                            ConsoleHelper.PauseConsole();
                            return;
                        }

                        Console.Write("Include Lifetime Access? (y/n): ");
                        bool hasLifetime = (Console.ReadLine()?.Trim().ToLower() == "y");

                        RecordedCourse recCourse = new RecordedCourse(recCode, recTitle, recPrice, recInstructor, videos, hasLifetime);
                        _manager.CreateCourse(recCourse);
                    }
                    break;

                default:
                    ConsoleHelper.PrintError("\nError: Invalid course type selected.\n");
                    ConsoleHelper.PauseConsole();
                    break;
            }
        }

        private bool _TryReadCourseInfo(out string code, out string title, out double price, out Instructor? instructor)
        {
            code = string.Empty;
            title = string.Empty;
            price = 0;
            instructor = null;

            Console.Write("Enter Course Code [e.g., CS-101]: ");
            code = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(code))
            {
                ConsoleHelper.PrintError("\nError: Course code cannot be empty.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            Console.Write("Enter Course Title: ");
            title = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter Base Price: ");
            if (!double.TryParse(Console.ReadLine(), out price) || price < 0)
            {
                ConsoleHelper.PrintError("\nError: Invalid price.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            Console.Write("Enter Instructor ID: ");
            if (!int.TryParse(Console.ReadLine(), out int instructorId))
            {
                ConsoleHelper.PrintError("\nError: Invalid Instructor ID.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            if (!_manager.Users.ContainsKey(instructorId) || _manager.Users[instructorId].GetType() != typeof(Instructor))
            {
                ConsoleHelper.PrintError("\nError: Instructor not found.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            instructor = (Instructor)_manager.Users[instructorId];
            return true;
        }

        private void HandleEnrollStudent()
        {
            if (_TryReadEnrollmentInfo(out int studentId, out string code))
            {
                _manager.EnrollStudent(studentId, code);
            }
        }

        private bool _TryReadEnrollmentInfo(out int studentId, out string courseCode)
        {
            studentId = 0;
            courseCode = string.Empty;

            Console.Write("Enter Student ID: ");
            if (!int.TryParse(Console.ReadLine(), out studentId) || studentId <= 0)
            {
                ConsoleHelper.PrintError("\nError: Invalid Student ID.\n");
                return false;
            }

            Console.Write("Enter Course Code: ");
            courseCode = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                ConsoleHelper.PrintError("\nError: Course code cannot be empty.\n");
                return false;
            }

            return true;
        }

        private bool _TryReadGradeInfo(out int studentId, out string courseCode, out double grade)
        {
            grade = 0;

            if (!_TryReadEnrollmentInfo(out studentId, out courseCode))
            {
                return false;
            }

            Console.Write("Enter Grade (0 - 100): ");
            if (!double.TryParse(Console.ReadLine(), out grade) || grade < 0 || grade > 100)
            {
                ConsoleHelper.PrintError("Error: Grade must be a valid number between 0 and 100.");
                return false;
            }

            return true;
        }

        private void HandleUpdateGrade()
        {
            if (_TryReadGradeInfo(out int studentId, out string code, out double grade))
            {
                _manager.UpdateStudentGrade(studentId, code, grade);
            }
        }


        private bool _TryReadDiscountInfo(out string courseCode, out double percentage)
        {
            courseCode = string.Empty;
            percentage = 0;

            Console.Write("Enter Course Code: ");
            courseCode = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                ConsoleHelper.PrintError("\nError: Course code cannot be empty.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            Console.Write("Enter Discount Percentage (0 - 100): ");
            if (!double.TryParse(Console.ReadLine(), out percentage) || percentage < 0 || percentage > 100)
            {
                ConsoleHelper.PrintError("\nError: Discount percentage must be between 0 and 100.\n");
                ConsoleHelper.PauseConsole();
                return false;
            }

            return true;
        }

        private void HandleApplyDiscount()
        {
            if (_TryReadDiscountInfo(out string code, out double percentage))
            {
                _manager.ApplyCourseDiscount(code, percentage);
            }
        }

    }
}

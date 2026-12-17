# SmartEdu System — C# OOP & Data Structures (Skill Rize)

A console-based backend simulation for an e-learning management platform built with C# (.NET 8.0), focusing on Object-Oriented Programming (OOP), abstraction, polymorphism, interfaces, and in-memory data structures.

## Overview

This repository contains the modular implementation of the **SmartEdu System** capstone project. The system simulates core e-learning operations—including user management, course creation, seat-bounded enrollments, grading, dynamic pricing, and polymorphic reporting—organized into cleanly separated architectural layers and files.

## Architecture & Development Modules

| Module / Directory | Component Title | Key OOP & C# Concepts | Status |
| :--- | :--- | :--- | :---: |
| [Interfaces](./Interfaces) | Behavioral Contracts | `IReportable`, `IDiscountable`, range validation (`0–100%`) | ✅ Completed |
| [Models (Users)](./Models) | User Domain Hierarchy | `abstract class Person`, `Student`, `Instructor`, `override`, `Dictionary<string, double>` | ✅ Completed |
| [Models (Courses)](./Models) | Course Domain Hierarchy | `abstract class Course`, `LiveCourse`, `RecordedCourse`, dynamic pricing | ✅ Completed |
| [Services](./Services) | Platform Management Engine | `PlatformManager`, `Dictionary<int, Person>`, `Dictionary<string, Course>`, `List<string>` | ✅ Completed |
| [UI & Program](./UI) | Interactive Console & Safety | `ConsoleMenu`, `ConsoleHelper`, `enum`, `TryParse`, `try-catch`, Polymorphic Reporting | ✅ Completed |


## Technical Focus

- **Abstraction & Encapsulation:** Enforcing domain invariants through `abstract` base classes (`Person`, `Course`) and validated properties (non-empty strings, `@` email checks, read-only IDs) while preventing direct field mutation.
- **Polymorphism & Interfaces:** Decoupling reporting (`IReportable`) and financial logic (`IDiscountable`) across distinct entity hierarchies (`Student`, `Instructor`, `LiveCourse`, `RecordedCourse`) using `virtual` and `override`.
- **In-Memory Data Structures:** Leveraging `Dictionary<TKey, TValue>` for O(1) lookups and duplicate prevention alongside `List<string>` for chronological audit logging (`ActivityLogs`).
- **Defensive Input Handling:** Safeguarding console execution against malformed inputs and missing keys using `TryParse`, `TryGetValue`, and structured `try-catch` blocks.

## Project Structure

```text
SmartEdu_System/
├── Interfaces/
│   ├── IReportable.cs
│   └── IDiscountable.cs
├── Models/
│   ├── Person.cs
│   ├── Student.cs
│   ├── Instructor.cs
│   ├── Course.cs
│   ├── LiveCourse.cs
│   └── RecordedCourse.cs
├── Services/
│   └── PlatformManager.cs
├── UI/
│   ├── ConsoleHelper.cs
│   └── ConsoleMenu.cs
├── Program.cs
├── SmartEdu_System.csproj
├── SmartEdu_System.slnx
└── .gitignore
```

## Getting Started

### Prerequisites
- [.NET SDK](https://microsoft.com) (8.0 or later)
- Visual Studio 2022 or VS Code

### Running the Application
1. Clone the repository:
   ```bash
   git clone [https://github.com](https://github.com/Saleh-Al-Suleman/SmartEdu_System.git)
   cd SmartEdu_System
   ```
2. Build and run the project using the .NET CLI:
   ```bash
   dotnet build
   dotnet run
   ```

## Execution & Outputs

> Console screenshots verifying each functional requirement will be documented here as modules are completed.

- **00-Main-Menu:** Interactive color-coded console interface powered by `enum`-based option routing and input validation.

   <img width="497" height="356" alt="MainMenuScreen" src="https://github.com/user-attachments/assets/a0303ca0-cd47-4af0-b5dd-8d71320eb701" />

- **01-User-Management:** Registering new students and instructors with duplicate `Id` prevention and property validation.

   <img width="607" height="593" alt="AddedInstructorScreen" src="https://github.com/user-attachments/assets/ca2e0806-aee8-4f0f-a4a8-21425e27e966" />

   <img width="664" height="565" alt="AddedStudentScreen" src="https://github.com/user-attachments/assets/1865b484-3097-4bf4-830b-f677927fbe22" />

- **02-Course-Creation:** Creating `LiveCourse` and `RecordedCourse` instances linked to existing instructors and updating assigned course lists.

   <img width="722" height="619" alt="AddedLiveCourseScreen" src="https://github.com/user-attachments/assets/c1d57617-7660-485a-a43d-ce50d1097f3d" />

   <img width="733" height="614" alt="AddedRecourdedCourseScreen" src="https://github.com/user-attachments/assets/764ee177-4fae-473f-9c5c-fda7edfcf4cd" />

- **03-Enrollment-Engine:** Validating user/course existence, preventing duplicate enrollments, and enforcing `MaxSeats` capacity on live courses.

   <img width="780" height="510" alt="EnrollmentScreenONe" src="https://github.com/user-attachments/assets/1004dac3-7e99-483e-8061-bd24cf308045" />

   <img width="765" height="505" alt="EnrollmentScreenTwo" src="https://github.com/user-attachments/assets/54f44b0f-9e5c-48ec-b3d7-48dd18aae996" />

- **04-Grading-And-Discounts:** Updating student grades (`0–100`), computing cumulative GPA, and applying `IDiscountable` percentage discounts.

   <img width="621" height="530" alt="UpdateGradeInOneCourse" src="https://github.com/user-attachments/assets/55fd4d7d-b475-47ad-85b2-df032ad3d46f" />

   <img width="667" height="542" alt="UpdateGradeToStdTwo" src="https://github.com/user-attachments/assets/fe3672c6-44f5-4c56-9573-678a65a0f704" />

- **05-Course-Discounts:** Applying percentage discounts via the `IDiscountable` interface and displaying prices before and after the discount.

   <img width="628" height="475" alt="CourseCS" src="https://github.com/user-attachments/assets/ad3f789b-3185-4aeb-b7be-ab7fce25c6d8" />
   
   <img width="616" height="463" alt="CourseDB" src="https://github.com/user-attachments/assets/9a8425d7-58be-44f8-ad70-774f1d354268" />

- **06-Comprehensive-Report:** Polymorphic iteration over `Users` and `Courses` displaying role summaries, final prices, Honor Roll students (`GPA > 85%`), and `ActivityLogs` count.

   <img width="1178" height="884" alt="PrintInformation" src="https://github.com/user-attachments/assets/147ee427-21fa-4d76-9d6c-813693324b91" />

- **07-Application-Exit:** Graceful termination of the main execution loop upon selecting the exit option (`MenuOption.Exit`).

   <img width="571" height="482" alt="EndScreen" src="https://github.com/user-attachments/assets/6bef9a4c-8f4d-481f-94d8-ecb75d550788" />

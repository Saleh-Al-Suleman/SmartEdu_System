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

- **01-User-Management:** Registering new students and instructors with duplicate `Id` prevention and property validation.
  *(Screenshot pending)*

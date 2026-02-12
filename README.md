Student Grade Management System
Project Overview
A C# Windows Forms application for managing student grades and records. This system demonstrates key programming concepts including data structures, exception handling, object-oriented programming, and UI development.

Features
Core Functionality
Add Students: Record student names and grades with validation

View All Students: Display complete list of students and their grades

Search Students: Find specific students by name with error handling

Calculate Average: Compute the class average grade using LINQ

Highest/Lowest Grades: Identify top and bottom performing students using Max() and Min() methods

Technical Implementation
Dictionary Collection: Stores student data with O(1) lookup performance

Struct Data Type: Student records implemented as value types

Enumeration: Grade categories with descriptive labels

Exception Handling: Comprehensive try-catch blocks for all error scenarios

LINQ Queries: Average, Max, and Min operations on collection values

Windows Forms: Tabbed interface with status notifications

Error Handling Scenarios
Empty student names

Invalid grade format (non-numeric input)

Grade values outside 0-100 range

Duplicate student entries

Non-existent student searches

Operations with no students in system

No selection for remove operations

Prerequisites
Windows operating system

.NET 7.0 SDK or later

Visual Studio 2022 (recommended) or VS Code

Installation and Setup
Method 1: Visual Studio
Clone the repository

text
git clone https://github.com/Inema-Leslie/GradeManagementSystem.git
Open the solution file

text
cd GradeManagementSystem
start StudentGradeManagementSystem.sln
Build the solution (Ctrl+Shift+B)

Run the application (F5)
Method 2: Command Line
Clone and navigate to project

text
git clone https://github.com/Inema-Leslie/GradeManagementSystem.git
cd GradeManagementSystem
Build the project

text
dotnet build
Run the application

text
dotnet run
Project Structure
text
StudentGradeManagementSystem/
│
├── Program.cs                 # Application entry point
├── StudentGradeManagementSystem.csproj  # Project configuration
│
├── Models/                    # Data models
│   ├── Student.cs            # Student struct definition
│   └── GradeEnums.cs         # GradeCategory enum
│
├── Services/                  # Business logic
│   ├── GradeManager.cs       # Core dictionary operations
│   └── ValidationService.cs  # Input validation
│
├── UI/                       # Windows Forms
│   ├── MainForm.cs          # Form behavior
│   └── MainForm.Designer.cs # Form layout
│
└── Utils/                    # Helpers
    └── Constants.cs         # Application constants
Usage Guide
Adding a Student
Navigate to the "Add Student" tab

Enter student name

Enter grade (0-100)

Click "Add Student"

Viewing All Students
Go to "View Students" tab

Click "Refresh List"

Double-click any student for detailed view

Searching for a Student
Go to "Search" tab

Enter student name

Click "Search"

Viewing Statistics
Go to "Statistics" tab

View automatically updated statistics

Click "Calculate Average" for manual calculation
Troubleshooting
Build Errors
Ensure .NET 7.0 SDK is installed: dotnet --version

Verify TargetFramework in .csproj is set to net7.0-windows

Clean and rebuild solution

Runtime Issues
Confirm Windows Forms is enabled in your .NET installation

Run as administrator if encountering permission issues

Check that all input values meet validation requirements

License
This project is submitted as part of academic coursework.

Author
Inema Amanda Leslie

Acknowledgements
Intro to C#

.NET Documentation

Windows Forms Documentation
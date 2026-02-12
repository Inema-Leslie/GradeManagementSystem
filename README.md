# Student Grade Management System

A comprehensive C# Windows Forms application for managing student grades and records. This system demonstrates key programming concepts including data structures, exception handling, object-oriented programming, and desktop UI development.

---

## Table of Contents
- [Project Overview](#project-overview)
- [Features](#features)
- [Technical Implementation](#technical-implementation)
- [Prerequisites](#prerequisites)
- [Installation and Setup](#installation-and-setup)
- [Project Structure](#project-structure)
- [Usage Guide](#usage-guide)
- [Code Examples](#code-examples)
- [Requirements Matrix](#requirements-matrix)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)
- [Author](#author)

---

## Project Overview

The Student Grade Management System is a desktop application built with C# and Windows Forms that allows educators to efficiently manage student academic records. The application provides functionality for adding students, recording grades, searching records, and calculating class statistics.

**Purpose**: This project was developed to demonstrate proficiency in:
- C# programming fundamentals
- Data structures (Dictionary, List)
- Object-oriented programming
- Exception handling
- Windows Forms development
- LINQ operations
- Git version control

---

## Features

### Core Functionality

| Feature | Description | User Interaction |
|---------|-------------|------------------|
| **Add Student** | Record student name and grade with validation | Form input with real-time validation |
| **View All Students** | Display complete list of students and grades | ListBox with refresh capability |
| **Search Students** | Find specific students by name | Search box with result dialog |
| **Calculate Average** | Compute class average grade | One-click calculation |
| **Highest Grade** | Identify top performing student | Automatic display |
| **Lowest Grade** | Identify bottom performing student | Automatic display |
| **Remove Student** | Delete student records | Selection-based removal with confirmation |

### Error Handling Scenarios

The application gracefully handles the following error conditions:

1. **Empty student names** - Prevents submission with validation message
2. **Invalid grade format** - Non-numeric input detection
3. **Grade out of range** - Values outside 0-100 are rejected
4. **Duplicate entries** - Cannot add same student twice
5. **Non-existent searches** - User-friendly not found message
6. **Empty system operations** - Prevents calculations with no data
7. **No selection actions** - Validates list selection before removal

---

## Technical Implementation

### Architecture
┌─────────────────┐ ┌─────────────────┐ ┌─────────────────┐
│ UI LAYER │────▶│ BUSINESS LAYER │────▶│ DATA LAYER │
│ (MainForm) │ │ (GradeManager) │ │ (Dictionary) │
└─────────────────┘ └─────────────────┘ └─────────────────┘
│ │ │
▼ ▼ ▼
┌─────────────┐ ┌─────────────┐ ┌─────────────┐
│User Input │ │Validation │ │Student Struct│
│Display │ │Exceptions │ │Grade Enum │
└─────────────┘ └─────────────┘ └─────────────┘

### Key Technologies

- **C# .NET 7.0** - Modern, cross-platform framework
- **Windows Forms** - Desktop user interface
- **LINQ** - Language Integrated Query for data operations
- **Git** - Version control and collaboration

### Design Patterns

- **Three-Tier Architecture** - Separation of UI, business logic, and data
- **Service Layer** - Validation and grade management services
- **Struct for DTOs** - Lightweight data transfer objects
- **Enum for Constants** - Type-safe grade categories

---

## Prerequisites

### Required Software

| Software | Version | Purpose |
|----------|---------|---------|
| Windows OS | 10 or 11 | Application platform |
| .NET SDK | 7.0 or later | Development framework |
| Visual Studio | 2022 (recommended) | IDE for development |
| Git | 2.30 or later | Version control |

### Verification Commands

Run these commands to verify your setup:

```bash
# Check .NET version
dotnet --version

# Check Git version
git --version

# Verify Windows Forms is available
dotnet new winforms --list

Installation and setup

Method 1

1. Clone the repository 

git clone https://github.com/Inema-Leslie/GradeManagementSystem.git

2.Open the project 

cd GradeManagementSystem
start StudentGradeManagementSystem.sln

Restore NuGet packages

Right-click solution in Solution Explorer

Select "Restore NuGet Packages"

Build the solution

Press Ctrl+Shift+B

Or select Build → Build Solution

Run the application

Press F5

Or click the green "Start" button

Method 2 

Open folder in VS Code

bash
git clone https://github.com/Inema-Leslie/GradeManagementSystem.git
cd GradeManagementSystem
code .
Install C# extension

Open Extensions panel (Ctrl+Shift+X)

Search for "C#"

Install Microsoft C# extension

Build and run

bash
dotnet build
dotnet run


Usage Guide
1. Adding a Student
Steps:

Navigate to the "Add Student" tab

Enter the student's full name in the text field

Enter a numeric grade between 0 and 100

Click "Add Student" button

Validation Rules:

Student name cannot be empty

Grade must be a valid integer

Grade must be between 0 and 100

Student name must be unique

Expected Result:

Success message appears in green status bar

Input fields are cleared

Student count updates

2. Viewing All Students
Steps:

Navigate to the "View Students" tab

Click "Refresh List" to load current data

Browse the list of all students and grades

Additional Actions:

Double-click any student to view detailed information

Select a student and click "Remove Selected" to delete

Grade category appears next to each grade

Display Format:

text
John Smith: 85 (Good)
Jane Doe: 92 (Excellent)
Bob Johnson: 67 (Satisfactory)
3. Searching for a Student
Steps:

Navigate to the "Search" tab

Enter the student's name in the search field

Click "Search" button

Results:

Found: Dialog displays student details and grade category

Not Found: Red status message indicates student doesn't exist

4. Viewing Statistics
Steps:

Navigate to the "Statistics" tab

View automatically updated metrics:

Total number of students

Class average grade

Highest grade in class

Lowest grade in class

Click "Calculate Average" for manual refresh

Statistical Methods:

Average: students.Values.Average(s => s.Grade)

Maximum: students.Values.Max(s => s.Grade)

Minimum: students.Values.Min(s => s.Grade)

5. Removing a Student
Steps:

Navigate to the "View Students" tab

Select a student from the list

Click "Remove Selected"

Confirm deletion in the dialog

Safety Features:

Confirmation dialog prevents accidental deletion

Cannot remove without selection
List automatically refreshes after removal
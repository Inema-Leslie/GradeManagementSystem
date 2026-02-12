namespace StudentGradeManagementSystem.Utils
{
    
    public static class AppConstants
    {
        public const string AppTitle = "Student Grade Management System";
        public const string Version = "1.0.0";
        public const int MinGrade = 0;
        public const int MaxGrade = 100;
        
       
        public const string ErrorStudentNotFound = "Student not found in the system.";
        public const string ErrorInvalidGrade = "Invalid grade. Please enter a number between 0 and 100.";
        public const string ErrorEmptyName = "Student name cannot be empty.";
        public const string ErrorDuplicateStudent = "A student with this name already exists.";
        public const string ErrorNoStudents = "No students in the system.";
        
        
        public const string SuccessStudentAdded = "Student added successfully!";
        public const string SuccessStudentRemoved = "Student removed successfully!";
    }
}
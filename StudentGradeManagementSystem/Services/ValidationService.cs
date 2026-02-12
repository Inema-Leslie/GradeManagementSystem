using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services
{
    
    public static class ValidationService
    {
      
        public static bool ValidateGrade(int grade)
        {
            return grade >= 0 && grade <= 100;
        }

     
        public static bool ValidateStudentName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        
        public static bool TryParseGrade(string input, out int grade)
        {
            try
            {
                if (!int.TryParse(input, out grade))
                {
                    throw new FormatException("Grade must be a valid integer.");
                }

                if (!ValidateGrade(grade))
                {
                    throw new ArgumentOutOfRangeException("Grade must be between 0 and 100.");
                }

                return true;
            }
            catch (FormatException)
            {
                grade = 0;
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                grade = 0;
                return false;
            }
        }
    }
}
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services
{
    
    public class GradeManager
    {
      
        private Dictionary<string, Student> students;

        public GradeManager()
        {
            students = new Dictionary<string, Student>();
        }

      
        public bool AddStudent(string name, int grade)
        {
            try
            {
                
                if (!ValidationService.ValidateStudentName(name))
                {
                    throw new ArgumentException("Student name cannot be empty.");
                }

                if (!ValidationService.ValidateGrade(grade))
                {
                    throw new ArgumentOutOfRangeException("Grade must be between 0 and 100.");
                }

           
                if (students.ContainsKey(name))
                {
                    throw new InvalidOperationException($"Student '{name}' already exists.");
                }


                Student student = new Student(name, grade);
                students.Add(name, student);
                return true;
            }
            catch (Exception)
            {
                throw; 
            }
        }

      
        public Dictionary<string, Student> GetAllStudents()
        {
            return new Dictionary<string, Student>(students);
        }

     
        public Student? GetStudent(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("Student name cannot be empty.");
                }

                if (!students.ContainsKey(name))
                {
                    throw new KeyNotFoundException($"Student '{name}' not found.");
                }

                return students[name];
            }
            catch (Exception)
            {
                throw;
            }
        }

        public double CalculateAverageGrade()
        {
            try
            {
                if (students.Count == 0)
                {
                    throw new InvalidOperationException("No students in the system.");
                }

                return students.Values.Average(s => s.Grade);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int GetHighestGrade()
        {
            try
            {
                if (students.Count == 0)
                {
                    throw new InvalidOperationException("No students in the system.");
                }

                return students.Values.Max(s => s.Grade);
            }
            catch (Exception)
            {
                throw;
            }
        }

       
        public int GetLowestGrade()
        {
            try
            {
                if (students.Count == 0)
                {
                    throw new InvalidOperationException("No students in the system.");
                }

                return students.Values.Min(s => s.Grade);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int GetStudentCount()
        {
            return students.Count;
        }

        
        public bool RemoveStudent(string name)
        {
            try
            {
                if (!students.ContainsKey(name))
                {
                    throw new KeyNotFoundException($"Student '{name}' not found.");
                }

                return students.Remove(name);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
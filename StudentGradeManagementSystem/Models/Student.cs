namespace StudentGradeManagementSystem.Models
{
    
    public struct Student
    {
        
        public string Name { get; set; }
        public int Grade { get; set; }
        public GradeCategory Category { get; set; }

        
        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade;
            Category = DetermineGradeCategory(grade);
        }

      
        private static GradeCategory DetermineGradeCategory(int grade)
        {
            if (grade >= 90) return GradeCategory.Excellent;
            if (grade >= 75) return GradeCategory.Good;
            if (grade >= 60) return GradeCategory.Satisfactory;
            if (grade >= 50) return GradeCategory.NeedsImprovement;
            return GradeCategory.Failing;
        }

        
        public override string ToString()
        {
            return $"{Name}: {Grade} ({Category})";
        }
    }
}
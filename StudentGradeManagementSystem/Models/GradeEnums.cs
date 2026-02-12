namespace StudentGradeManagementSystem.Models
{
   
    public enum GradeCategory
    {
        Excellent = 90,
        Good = 75,
        Satisfactory = 60,
        NeedsImprovement = 50,
        Failing = 0
    }

    public static class GradeCategoryExtensions
    {
        public static string GetCategoryDescription(this GradeCategory category)
        {
            switch (category)
            {
                case GradeCategory.Excellent:
                    return "Excellent performance (90-100)";
                case GradeCategory.Good:
                    return "Good performance (75-89)";
                case GradeCategory.Satisfactory:
                    return "Satisfactory performance (60-74)";
                case GradeCategory.NeedsImprovement:
                    return "Needs improvement (50-59)";
                case GradeCategory.Failing:
                    return "Failing (below 50)";
                default:
                    return "Unknown category";
            }
        }
    }
}
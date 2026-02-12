using StudentGradeManagementSystem.UI;

namespace StudentGradeManagementSystem
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
     
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            
            Application.Run(new MainForm());
        }
    }
}
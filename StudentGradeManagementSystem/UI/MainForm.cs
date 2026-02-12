using StudentGradeManagementSystem.Models;
using StudentGradeManagementSystem.Services;
using StudentGradeManagementSystem.Utils;

namespace StudentGradeManagementSystem.UI
{
    public partial class MainForm : Form
    {
        private GradeManager gradeManager;
        private System.Windows.Forms.Timer statusTimer;

        public MainForm()
        {
            InitializeComponent();
            gradeManager = new GradeManager();
            statusTimer = new System.Windows.Forms.Timer();
            statusTimer.Interval = 3000; // 3 seconds
            statusTimer.Tick += StatusTimer_Tick;
            this.Text = AppConstants.AppTitle;
            UpdateStatus("Ready");
        }

      
        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            statusTimer.Stop();
        }

        
        private void UpdateStatus(string message, bool isError = false)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = isError ? Color.Red : Color.Green;
            statusTimer.Start();
        }

      
        private void ClearInputFields()
        {
            txtStudentName.Clear();
            txtGrade.Clear();
            txtStudentName.Focus();
        }

        
        private void RefreshStudentList()
        {
            lstStudents.Items.Clear();
            var allStudents = gradeManager.GetAllStudents();

            foreach (var student in allStudents.Values)
            {
                lstStudents.Items.Add(student.ToString());
            }

           
            UpdateStatistics();
        }

       
        private void UpdateStatistics()
        {
            try
            {
                int studentCount = gradeManager.GetStudentCount();
                lblStudentCount.Text = $"Total Students: {studentCount}";

                if (studentCount > 0)
                {
                    double average = gradeManager.CalculateAverageGrade();
                    int highest = gradeManager.GetHighestGrade();
                    int lowest = gradeManager.GetLowestGrade();

                    lblAverage.Text = $"Average: {average:F2}";
                    lblHighest.Text = $"Highest: {highest}";
                    lblLowest.Text = $"Lowest: {lowest}";
                }
                else
                {
                    lblAverage.Text = "Average: N/A";
                    lblHighest.Text = "Highest: N/A";
                    lblLowest.Text = "Lowest: N/A";
                }
            }
            catch (Exception ex)
            {

                lblAverage.Text = "Average: Error";
                lblHighest.Text = "Highest: Error";
                lblLowest.Text = "Lowest: Error";
            }
        }

      
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtStudentName.Text.Trim();
                string gradeInput = txtGrade.Text.Trim();

              
                if (!ValidationService.ValidateStudentName(name))
                {
                    throw new ArgumentException(AppConstants.ErrorEmptyName);
                }

               
                if (!ValidationService.TryParseGrade(gradeInput, out int grade))
                {
                    throw new ArgumentException(AppConstants.ErrorInvalidGrade);
                }

                
                if (gradeManager.AddStudent(name, grade))
                {
                    UpdateStatus(AppConstants.SuccessStudentAdded);
                    ClearInputFields();
                    RefreshStudentList();
                }
            }
            catch (InvalidOperationException ex)
            {
                UpdateStatus(ex.Message, true);
            }
            catch (ArgumentException ex)
            {
                UpdateStatus(ex.Message, true);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
            }
        }

       
        private void btnDisplayAll_Click(object sender, EventArgs e)
        {
            RefreshStudentList();
            UpdateStatus("Student list refreshed");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchName = txtSearchName.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchName))
                {
                    throw new ArgumentException("Please enter a name to search.");
                }

                var student = gradeManager.GetStudent(searchName);
                
                if (student.HasValue)
                {
                    MessageBox.Show(
                        $"Student Found!\n\n{student.Value.ToString()}\n\nGrade Category: {student.Value.Category.GetCategoryDescription()}",
                        "Search Result",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    UpdateStatus($"Student '{searchName}' found");
                }
            }
            catch (KeyNotFoundException ex)
            {
                UpdateStatus(ex.Message, true);
            }
            catch (ArgumentException ex)
            {
                UpdateStatus(ex.Message, true);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
            }
        }

        
        private void btnCalculateAverage_Click(object sender, EventArgs e)
        {
            try
            {
                double average = gradeManager.CalculateAverageGrade();
                MessageBox.Show(
                    $"Class Average Grade: {average:F2}",
                    "Average Calculation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                UpdateStatistics();
                UpdateStatus($"Average calculated: {average:F2}");
            }
            catch (InvalidOperationException ex)
            {
                UpdateStatus(ex.Message, true);
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
            }
        }

        
        private void btnRemoveStudent_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstStudents.SelectedItem == null)
                {
                    throw new InvalidOperationException("Please select a student to remove.");
                }

                string selectedStudent = lstStudents.SelectedItem.ToString();
                string studentName = selectedStudent.Split(':')[0];

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to remove {studentName}?",
                    "Confirm Removal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    if (gradeManager.RemoveStudent(studentName))
                    {
                        UpdateStatus($"Student '{studentName}' removed successfully!");
                        RefreshStudentList();
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
            }
        }

       
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            txtSearchName.Clear();
            UpdateStatus("Input fields cleared");
        }

        
        private void lstStudents_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (lstStudents.SelectedItem != null)
                {
                    string selectedStudent = lstStudents.SelectedItem.ToString();
                    string studentName = selectedStudent.Split(':')[0];
                    
                    var student = gradeManager.GetStudent(studentName);
                    if (student.HasValue)
                    {
                        MessageBox.Show(
                            $"Student Details:\n\nName: {student.Value.Name}\n" +
                            $"Grade: {student.Value.Grade}\n" +
                            $"Category: {student.Value.Category}\n\n" +
                            $"{student.Value.Category.GetCategoryDescription()}",
                            "Student Details",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
            }
        }
    }
}
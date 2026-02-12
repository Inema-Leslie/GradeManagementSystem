namespace StudentGradeManagementSystem.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

       
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabAdd;
        private System.Windows.Forms.TabPage tabView;
        private System.Windows.Forms.TabPage tabSearch;
        private System.Windows.Forms.TabPage tabStatistics;
       
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.Button btnAddStudent;
        
       
        private System.Windows.Forms.ListBox lstStudents;
        private System.Windows.Forms.Button btnDisplayAll;
        private System.Windows.Forms.Button btnRemoveStudent;
        private System.Windows.Forms.Button btnClear;
        
        
        private System.Windows.Forms.Label lblSearchName;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Button btnSearch;
        
       
        private System.Windows.Forms.Label lblStudentCount;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblHighest;
        private System.Windows.Forms.Label lblLowest;
        private System.Windows.Forms.Button btnCalculateAverage;
        
       
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabAdd = new System.Windows.Forms.TabPage();
            this.tabView = new System.Windows.Forms.TabPage();
            this.tabSearch = new System.Windows.Forms.TabPage();
            this.tabStatistics = new System.Windows.Forms.TabPage();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblGrade = new System.Windows.Forms.Label();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.lstStudents = new System.Windows.Forms.ListBox();
            this.btnDisplayAll = new System.Windows.Forms.Button();
            this.btnRemoveStudent = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSearchName = new System.Windows.Forms.Label();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblStudentCount = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblHighest = new System.Windows.Forms.Label();
            this.lblLowest = new System.Windows.Forms.Label();
            this.btnCalculateAverage = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl.SuspendLayout();
            this.tabAdd.SuspendLayout();
            this.tabView.SuspendLayout();
            this.tabSearch.SuspendLayout();
            this.tabStatistics.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            
            this.ClientSize = new System.Drawing.Size(800, 550);
            this.Text = "Student Grade Management System";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

          
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Size = new System.Drawing.Size(776, 480);
            this.tabControl.TabIndex = 0;
            this.tabControl.Controls.Add(this.tabAdd);
            this.tabControl.Controls.Add(this.tabView);
            this.tabControl.Controls.Add(this.tabSearch);
            this.tabControl.Controls.Add(this.tabStatistics);

            
            this.tabAdd.Text = "Add Student";
            this.tabAdd.UseVisualStyleBackColor = true;
            this.tabAdd.BackColor = System.Drawing.Color.White;
            
           
            this.lblStudentName.Text = "Student Name:";
            this.lblStudentName.Location = new System.Drawing.Point(50, 50);
            this.lblStudentName.Size = new System.Drawing.Size(120, 25);
            
           
            this.txtStudentName.Location = new System.Drawing.Point(180, 47);
            this.txtStudentName.Size = new System.Drawing.Size(250, 30);
            
            
            this.lblGrade.Text = "Grade (0-100):";
            this.lblGrade.Location = new System.Drawing.Point(50, 100);
            this.lblGrade.Size = new System.Drawing.Size(120, 25);
            
            
            this.txtGrade.Location = new System.Drawing.Point(180, 97);
            this.txtGrade.Size = new System.Drawing.Size(250, 30);
            
           
            this.btnAddStudent.Text = "Add Student";
            this.btnAddStudent.Location = new System.Drawing.Point(180, 150);
            this.btnAddStudent.Size = new System.Drawing.Size(150, 40);
            this.btnAddStudent.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnAddStudent.ForeColor = System.Drawing.Color.White;
            this.btnAddStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddStudent.FlatAppearance.BorderSize = 0;
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddStudent_Click);
            
            this.tabAdd.Controls.Add(this.lblStudentName);
            this.tabAdd.Controls.Add(this.txtStudentName);
            this.tabAdd.Controls.Add(this.lblGrade);
            this.tabAdd.Controls.Add(this.txtGrade);
            this.tabAdd.Controls.Add(this.btnAddStudent);

            
            this.tabView.Text = "View Students";
            this.tabView.UseVisualStyleBackColor = true;
            this.tabView.BackColor = System.Drawing.Color.White;
           
            this.lstStudents.Location = new System.Drawing.Point(20, 20);
            this.lstStudents.Size = new System.Drawing.Size(450, 350);
            this.lstStudents.Font = new System.Drawing.Font("Consolas", 10F);
            this.lstStudents.DoubleClick += new System.EventHandler(this.lstStudents_DoubleClick);
            
           
            this.btnDisplayAll.Text = "Refresh List";
            this.btnDisplayAll.Location = new System.Drawing.Point(490, 20);
            this.btnDisplayAll.Size = new System.Drawing.Size(150, 40);
            this.btnDisplayAll.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnDisplayAll.ForeColor = System.Drawing.Color.White;
            this.btnDisplayAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisplayAll.Click += new System.EventHandler(this.btnDisplayAll_Click);
            
            
            this.btnRemoveStudent.Text = "Remove Selected";
            this.btnRemoveStudent.Location = new System.Drawing.Point(490, 70);
            this.btnRemoveStudent.Size = new System.Drawing.Size(150, 40);
            this.btnRemoveStudent.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnRemoveStudent.ForeColor = System.Drawing.Color.White;
            this.btnRemoveStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveStudent.Click += new System.EventHandler(this.btnRemoveStudent_Click);
            
           
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(490, 120);
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(158, 158, 158);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            
            this.tabView.Controls.Add(this.lstStudents);
            this.tabView.Controls.Add(this.btnDisplayAll);
            this.tabView.Controls.Add(this.btnRemoveStudent);
            this.tabView.Controls.Add(this.btnClear);

           
            this.tabSearch.Text = "Search";
            this.tabSearch.UseVisualStyleBackColor = true;
            this.tabSearch.BackColor = System.Drawing.Color.White;
            
          
            this.lblSearchName.Text = "Search Student:";
            this.lblSearchName.Location = new System.Drawing.Point(50, 50);
            this.lblSearchName.Size = new System.Drawing.Size(120, 25);
            
            
            this.txtSearchName.Location = new System.Drawing.Point(180, 47);
            this.txtSearchName.Size = new System.Drawing.Size(250, 30);
            
            
            this.btnSearch.Text = "Search";
            this.btnSearch.Location = new System.Drawing.Point(180, 100);
            this.btnSearch.Size = new System.Drawing.Size(150, 40);
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            
            this.tabSearch.Controls.Add(this.lblSearchName);
            this.tabSearch.Controls.Add(this.txtSearchName);
            this.tabSearch.Controls.Add(this.btnSearch);

           
            this.tabStatistics.Text = "Statistics";
            this.tabStatistics.UseVisualStyleBackColor = true;
            this.tabStatistics.BackColor = System.Drawing.Color.White;
            
            
            this.lblStudentCount.Text = "Total Students: 0";
            this.lblStudentCount.Location = new System.Drawing.Point(50, 50);
            this.lblStudentCount.Size = new System.Drawing.Size(300, 30);
            this.lblStudentCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            
            this.lblAverage.Text = "Average: N/A";
            this.lblAverage.Location = new System.Drawing.Point(50, 100);
            this.lblAverage.Size = new System.Drawing.Size(300, 30);
            this.lblAverage.Font = new System.Drawing.Font("Segoe UI", 12F);
            
            this.lblHighest.Text = "Highest: N/A";
            this.lblHighest.Location = new System.Drawing.Point(50, 150);
            this.lblHighest.Size = new System.Drawing.Size(300, 30);
            this.lblHighest.Font = new System.Drawing.Font("Segoe UI", 12F);
            
            this.lblLowest.Text = "Lowest: N/A";
            this.lblLowest.Location = new System.Drawing.Point(50, 200);
            this.lblLowest.Size = new System.Drawing.Size(300, 30);
            this.lblLowest.Font = new System.Drawing.Font("Segoe UI", 12F);
            
           
            this.btnCalculateAverage.Text = "Calculate Average";
            this.btnCalculateAverage.Location = new System.Drawing.Point(50, 250);
            this.btnCalculateAverage.Size = new System.Drawing.Size(180, 45);
            this.btnCalculateAverage.BackColor = System.Drawing.Color.FromArgb(156, 39, 176);
            this.btnCalculateAverage.ForeColor = System.Drawing.Color.White;
            this.btnCalculateAverage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateAverage.Click += new System.EventHandler(this.btnCalculateAverage_Click);
            
            this.tabStatistics.Controls.Add(this.lblStudentCount);
            this.tabStatistics.Controls.Add(this.lblAverage);
            this.tabStatistics.Controls.Add(this.lblHighest);
            this.tabStatistics.Controls.Add(this.lblLowest);
            this.tabStatistics.Controls.Add(this.btnCalculateAverage);

            
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripStatusLabel
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 528);
            this.statusStrip.Size = new System.Drawing.Size(800, 22);
            
      
            this.lblStatus.Location = new System.Drawing.Point(12, 500);
            this.lblStatus.Size = new System.Drawing.Size(776, 20);
            this.lblStatus.Text = "Ready";
            this.lblStatus.ForeColor = System.Drawing.Color.Green;
            
            
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.statusStrip);
            
            this.tabControl.ResumeLayout(false);
            this.tabAdd.ResumeLayout(false);
            this.tabAdd.PerformLayout();
            this.tabView.ResumeLayout(false);
            this.tabSearch.ResumeLayout(false);
            this.tabSearch.PerformLayout();
            this.tabStatistics.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
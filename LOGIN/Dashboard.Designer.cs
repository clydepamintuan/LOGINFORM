namespace LOGIN
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRegisterstudent = new Button();
            btnStudentlist = new Button();
            SuspendLayout();
            // 
            // btnRegisterstudent
            // 
            btnRegisterstudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegisterstudent.Location = new Point(124, 158);
            btnRegisterstudent.Name = "btnRegisterstudent";
            btnRegisterstudent.Size = new Size(261, 67);
            btnRegisterstudent.TabIndex = 0;
            btnRegisterstudent.Text = "REGISTER STUDENT";
            btnRegisterstudent.UseVisualStyleBackColor = true;
            // 
            // btnStudentlist
            // 
            btnStudentlist.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStudentlist.Location = new Point(407, 158);
            btnStudentlist.Name = "btnStudentlist";
            btnStudentlist.Size = new Size(261, 67);
            btnStudentlist.TabIndex = 1;
            btnStudentlist.Text = "STUDENT LIST";
            btnStudentlist.UseVisualStyleBackColor = true;
            btnStudentlist.Click += button2_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStudentlist);
            Controls.Add(btnRegisterstudent);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegisterstudent;
        private Button btnStudentlist;
    }
}
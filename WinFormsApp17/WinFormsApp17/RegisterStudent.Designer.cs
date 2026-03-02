namespace WinFormsApp17
{
    partial class RegisterStudent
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
            label1 = new Label();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            txtAge = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnSaverecord = new Button();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(253, 95);
            label1.Name = "label1";
            label1.Size = new Size(275, 21);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstname.Location = new Point(308, 147);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(298, 29);
            txtFirstname.TabIndex = 1;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastname.Location = new Point(308, 182);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(298, 29);
            txtLastname.TabIndex = 2;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(308, 304);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(298, 29);
            txtAge.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(215, 156);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 6;
            label2.Text = "First name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(215, 191);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 7;
            label3.Text = "Last name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(239, 230);
            label4.Name = "label4";
            label4.Size = new Size(61, 20);
            label4.TabIndex = 8;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(238, 269);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 9;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(259, 313);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 10;
            label6.Text = "Age:";
            // 
            // btnSaverecord
            // 
            btnSaverecord.BackColor = SystemColors.AppWorkspace;
            btnSaverecord.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaverecord.Location = new Point(308, 350);
            btnSaverecord.Name = "btnSaverecord";
            btnSaverecord.Size = new Size(298, 47);
            btnSaverecord.TabIndex = 11;
            btnSaverecord.Text = "SAVE RECORD";
            btnSaverecord.UseVisualStyleBackColor = false;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCourse.ForeColor = Color.Linen;
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(308, 227);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(298, 29);
            cmbCourse.TabIndex = 12;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSection.ForeColor = Color.Linen;
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(308, 266);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(298, 29);
            cmbSection.TabIndex = 13;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(btnSaverecord);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtAge);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(label1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private TextBox txtAge;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnSaverecord;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
    }
}
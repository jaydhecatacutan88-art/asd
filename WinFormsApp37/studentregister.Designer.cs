namespace WinFormsApp37
{
    partial class studentregister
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textFirstname = new TextBox();
            textLastname = new TextBox();
            btnSave = new Button();
            comboSection = new ComboBox();
            textAge = new TextBox();
            comboCourse1 = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.Location = new Point(309, 46);
            label1.Name = "label1";
            label1.Size = new Size(224, 17);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(234, 78);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(234, 109);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(254, 138);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 3;
            label4.Text = "Course:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(250, 167);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 4;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(272, 198);
            label6.Name = "label6";
            label6.Size = new Size(32, 15);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // textFirstname
            // 
            textFirstname.Location = new Point(310, 75);
            textFirstname.Name = "textFirstname";
            textFirstname.Size = new Size(223, 23);
            textFirstname.TabIndex = 6;
            // 
            // textLastname
            // 
            textLastname.Location = new Point(310, 106);
            textLastname.Name = "textLastname";
            textLastname.Size = new Size(223, 23);
            textLastname.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.Location = new Point(310, 224);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(223, 36);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // comboSection
            // 
            comboSection.FormattingEnabled = true;
            comboSection.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            comboSection.Location = new Point(310, 164);
            comboSection.Name = "comboSection";
            comboSection.Size = new Size(223, 23);
            comboSection.TabIndex = 12;
            // 
            // textAge
            // 
            textAge.Location = new Point(310, 195);
            textAge.Name = "textAge";
            textAge.Size = new Size(223, 23);
            textAge.TabIndex = 14;
            // 
            // comboCourse1
            // 
            comboCourse1.FormattingEnabled = true;
            comboCourse1.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            comboCourse1.Location = new Point(310, 135);
            comboCourse1.Name = "comboCourse1";
            comboCourse1.Size = new Size(223, 23);
            comboCourse1.TabIndex = 15;
            // 
            // studentregister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboCourse1);
            Controls.Add(textAge);
            Controls.Add(comboSection);
            Controls.Add(btnSave);
            Controls.Add(textLastname);
            Controls.Add(textFirstname);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "studentregister";
            Text = "studentregister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textFirstname;
        private TextBox textLastname;
        private TextBox comboCourse;
        private Button btnSave;
        private ComboBox comboSection;
       
        private TextBox textAge;
        private ComboBox comboCourse1;
    }
}
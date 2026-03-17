namespace WinFormsApp37
{
    partial class studentlist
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
            textSearch = new TextBox();
            btnSearch = new Button();
            dgvStudents = new DataGridView();
            btnRefresh = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textID = new TextBox();
            textFname = new TextBox();
            text_Age = new TextBox();
            textLname = new TextBox();
            btnSaverecord = new Button();
            btnDeleterecord = new Button();
            combo_Course = new ComboBox();
            combo_Section = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(51, 32);
            label1.Name = "label1";
            label1.Size = new Size(138, 15);
            label1.TabIndex = 0;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // textSearch
            // 
            textSearch.Location = new Point(53, 66);
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(136, 23);
            textSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.Location = new Point(195, 66);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(53, 95);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(432, 289);
            dgvStudents.TabIndex = 3;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.Location = new Point(410, 32);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label2.Location = new Point(593, 42);
            label2.Name = "label2";
            label2.Size = new Size(181, 13);
            label2.TabIndex = 5;
            label2.Text = "UPDATE STUDENT INFORMATION";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(564, 66);
            label3.Name = "label3";
            label3.Size = new Size(23, 15);
            label3.TabIndex = 6;
            label3.Text = "ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(517, 95);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 7;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(519, 126);
            label5.Name = "label5";
            label5.Size = new Size(68, 15);
            label5.TabIndex = 8;
            label5.Text = "Last Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(539, 155);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 9;
            label6.Text = "Course:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(535, 183);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 10;
            label7.Text = "Section:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(555, 212);
            label8.Name = "label8";
            label8.Size = new Size(32, 15);
            label8.TabIndex = 11;
            label8.Text = "Age:";
            // 
            // textID
            // 
            textID.Location = new Point(593, 63);
            textID.Name = "textID";
            textID.Size = new Size(186, 23);
            textID.TabIndex = 12;
            // 
            // textFname
            // 
            textFname.Location = new Point(593, 92);
            textFname.Name = "textFname";
            textFname.Size = new Size(186, 23);
            textFname.TabIndex = 13;
            // 
            // text_Age
            // 
            text_Age.Location = new Point(593, 209);
            text_Age.Name = "text_Age";
            text_Age.Size = new Size(186, 23);
            text_Age.TabIndex = 14;
            // 
            // textLname
            // 
            textLname.Location = new Point(593, 123);
            textLname.Name = "textLname";
            textLname.Size = new Size(186, 23);
            textLname.TabIndex = 15;
            // 
            // btnSaverecord
            // 
            btnSaverecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaverecord.Location = new Point(593, 238);
            btnSaverecord.Name = "btnSaverecord";
            btnSaverecord.Size = new Size(186, 32);
            btnSaverecord.TabIndex = 16;
            btnSaverecord.Text = "SAVE RECORD";
            btnSaverecord.UseVisualStyleBackColor = true;
            btnSaverecord.Click += btnSaverecord_Click;
            // 
            // btnDeleterecord
            // 
            btnDeleterecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleterecord.Location = new Point(593, 274);
            btnDeleterecord.Name = "btnDeleterecord";
            btnDeleterecord.Size = new Size(186, 32);
            btnDeleterecord.TabIndex = 17;
            btnDeleterecord.Text = "DELETE RECORD";
            btnDeleterecord.UseVisualStyleBackColor = true;
            btnDeleterecord.Click += btnDeleterecord_Click;
            // 
            // combo_Course
            // 
            combo_Course.FormattingEnabled = true;
            combo_Course.Location = new Point(593, 152);
            combo_Course.Name = "combo_Course";
            combo_Course.Size = new Size(186, 23);
            combo_Course.TabIndex = 18;
            // 
            // combo_Section
            // 
            combo_Section.FormattingEnabled = true;
            combo_Section.Location = new Point(593, 180);
            combo_Section.Name = "combo_Section";
            combo_Section.Size = new Size(186, 23);
            combo_Section.TabIndex = 19;
            // 
            // studentlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 432);
            Controls.Add(combo_Section);
            Controls.Add(combo_Course);
            Controls.Add(btnDeleterecord);
            Controls.Add(btnSaverecord);
            Controls.Add(textLname);
            Controls.Add(text_Age);
            Controls.Add(textFname);
            Controls.Add(textID);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnRefresh);
            Controls.Add(dgvStudents);
            Controls.Add(btnSearch);
            Controls.Add(textSearch);
            Controls.Add(label1);
            Name = "studentlist";
            Text = "studentlist";
            Load += studentlist_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textSearch;
        private Button btnSearch;
        private DataGridView dgvStudents;
        private Button btnRefresh;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textID;
        private TextBox textFname;
        private TextBox text_Age;
        private TextBox textLname;
        private Button btnSaverecord;
        private Button btnDeleterecord;
        private ComboBox combo_Course;
        private ComboBox combo_Section;
    }
}
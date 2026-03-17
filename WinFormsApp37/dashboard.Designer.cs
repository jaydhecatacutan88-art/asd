namespace WinFormsApp37
{
    partial class dashboard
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
            btnrstudent = new Button();
            btnstudentlist = new Button();
            SuspendLayout();
            // 
            // btnrstudent
            // 
            btnrstudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnrstudent.Location = new Point(129, 168);
            btnrstudent.Name = "btnrstudent";
            btnrstudent.Size = new Size(271, 69);
            btnrstudent.TabIndex = 0;
            btnrstudent.Text = "REGISTER STUDENT";
            btnrstudent.UseVisualStyleBackColor = true;
            btnrstudent.Click += btnrstudent_Click;
            // 
            // btnstudentlist
            // 
            btnstudentlist.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnstudentlist.Location = new Point(406, 168);
            btnstudentlist.Name = "btnstudentlist";
            btnstudentlist.Size = new Size(271, 69);
            btnstudentlist.TabIndex = 1;
            btnstudentlist.Text = "STUDENT LIST";
            btnstudentlist.UseVisualStyleBackColor = true;
            btnstudentlist.Click += btnstudentlist_Click;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnstudentlist);
            Controls.Add(btnrstudent);
            Name = "dashboard";
            Text = "dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnrstudent;
        private Button btnstudentlist;
    }
}
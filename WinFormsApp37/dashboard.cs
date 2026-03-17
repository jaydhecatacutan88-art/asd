using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp37
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void btnrstudent_Click(object sender, EventArgs e)
        {
            studentregister registerStudent = new studentregister();
            registerStudent.ShowDialog();
        }

        private void btnstudentlist_Click(object sender, EventArgs e)
        {
            studentlist studentlist = new studentlist();
            studentlist.ShowDialog();
        }
    }
}

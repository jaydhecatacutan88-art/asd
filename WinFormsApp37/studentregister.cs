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
    public partial class studentregister : Form
    {
        public studentregister()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string firstname = textFirstname.Text;
            string lastname = textLastname.Text;
            string course = comboCourse1.SelectedItem.ToString();
            string section = comboSection.SelectedItem.ToString();
            int age;

            //Validate inputs if empty
            if (string.IsNullOrEmpty(firstname)
                || string.IsNullOrEmpty(lastname)
                || string.IsNullOrEmpty(course)
                || string.IsNullOrEmpty(section))

            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            //Validate input for age
            if (!int.TryParse(textAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter valid age");
                return;
            }
            //Call Database Connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO students (firstname, lastname, course, section, age) VALUES (@firstname ,@lastname ,@course ,@section ,@age)";
                MySql.Data.MySqlClient.MySqlCommand cmd = 
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lasname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Added Succesfully");
                textFirstname.Clear();
                textLastname.Clear();
                textAge.Clear();
                comboCourse1.SelectedIndex = -1;
                comboSection.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                //Handles Error
                MessageBox.Show(ex.Message);
            }
            finally
            {
                //Close Database
                db.Close();
            }
        }
    }
}

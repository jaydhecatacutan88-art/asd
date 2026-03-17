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
    public partial class studentlist : Form
    {
        public studentlist()
        {
            InitializeComponent();
        }

        private void studentlist_Load(object sender, EventArgs e)
        {
            combo_Course.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            combo_Section.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });
            LoadStudents();
        }
        private void LoadStudents()
        {
            string search = textSearch.Text.Trim();
            //Create database
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "SELECT * FROM students WHERE firstname LIKE @search OR lastname LIKE @search OR course LIKE @search OR section LIKE @search";

                //Create MySQL command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add Parameters
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //Declare DataAdapter for Data Table with the query results
                MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                    new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                //Create a DATA Table
                System.Data.DataTable table = new System.Data.DataTable();
                //Fill Table
                adapter.Fill(table);
                dgvStudents.DataSource = table;

                //Change colum headers
                dgvStudents.Columns["id"].HeaderText = "Student ID";
                dgvStudents.Columns["firstname"].HeaderText = "First Name";
                dgvStudents.Columns["lastname"].HeaderText = "Last Name";
                dgvStudents.Columns["course"].HeaderText = "Course";
                dgvStudents.Columns["section"].HeaderText = "Section";
                dgvStudents.Columns["age"].HeaderText = "Age";
                adapter.Dispose(); //reset value after used
                cmd.Dispose(); //reset value after used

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                //Transfer data from table to textboxes
                textID.Text = row.Cells["id"].Value.ToString();
                textFname.Text = row.Cells["firstname"].Value.ToString();
                textLname.Text = row.Cells["lastname"].Value.ToString();
                combo_Course.Text = row.Cells["course"].Value.ToString();
                combo_Section.Text = row.Cells["section"].Value.ToString();
                text_Age.Text = row.Cells["age"].Value.ToString();
            }
        }

        private void btnSaverecord_Click(object sender, EventArgs e)
        {
            string firstname = textFname.Text;
            string lastname = textLname.Text;
            string course = combo_Course.SelectedItem.ToString();
            string section = combo_Section.SelectedItem.ToString();
            int age;
            int ID;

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
            if (!int.TryParse(text_Age.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter valid age");
                return;
            }
            if (!int.TryParse(textID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Select Record");
                return;
            }
            //Call Database Connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"UPDATE students
                SET firstname=@firstname, 
                    lastname=@lastname,
                    course=@course,
                    section=@section,
                    age=@age
                WHERE id=@id";

                //Create Command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", textID.Text);
                cmd.Parameters.AddWithValue("@firstname", textFname.Text);
                cmd.Parameters.AddWithValue("@lasname", textLname.Text);
                cmd.Parameters.AddWithValue("@course", combo_Course.Text);
                cmd.Parameters.AddWithValue("@section", combo_Section.Text);
                cmd.Parameters.AddWithValue("@age", text_Age.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Succesfully");
                textID.Clear();
                textFname.Clear();
                textLname.Clear();
                text_Age.Clear();
                combo_Course.SelectedIndex = -1;
                combo_Section.SelectedIndex = -1;
                LoadStudents();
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

        private void btnDeleterecord_Click(object sender, EventArgs e)
        {
            //DELETE
            int ID;
            if (!int.TryParse(textID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Click Record to Delete");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this student???????", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "DELETE FROM students WHERE id=@id";
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", ID);
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                MessageBox.Show("Record Deleted Succesfully");
                textID.Clear();
                textFname.Clear();
                textLname.Clear();
                text_Age.Clear();
                combo_Course.SelectedIndex = -1;
                combo_Section.SelectedIndex = -1;
                LoadStudents();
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

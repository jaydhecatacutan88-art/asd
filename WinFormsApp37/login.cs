using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace WinFormsApp37
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textUsername.Text.Trim();
            string password = textPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; //Stop Login Process
            }
            //Create Database Connection
            DBConnect db = new DBConnect();

            try
            {
                //Open Database
                //main function
                db.Open();
                string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";
                //Create MYSQL Query
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add Parameters to prevent SQL Injections
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //Execute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); //Release command resources

                if (count == 1)
                {
                    MessageBox.Show("Log in Succesfull!");
                    //Open dashboard
                    dashboard dashboard = new dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect Password Please Try Again!");
                }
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

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}

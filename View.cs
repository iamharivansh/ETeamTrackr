using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ETeamTrackr
{
    public partial class View : Form
    {
        public View()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
         
            string empId = textBox1.Text.Trim(); // EmployeeID from textbox

            if (string.IsNullOrEmpty(empId))
            {
                MessageBox.Show("Please enter EmployeeID.");
                return;
            }


            string connStr = @"Data Source = HARIVANSH\SQLEXPRESS; Initial Catalog = Employee; Integrated Security = True; Encrypt = False";
            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();
                    string query = "SELECT EmployeeName, EmployeeGender, EmployeeAddress, EmployeePosition, EmployeeDOB, EmployeePhone, EmployeeEducation " +
                                   "FROM TEmployee WHERE EmployeeID = @EmployeeID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@EmployeeID", empId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        label12.Text = reader["EmployeeName"].ToString();
                        label11.Text = reader["EmployeeGender"].ToString();
                        label10.Text = reader["EmployeeAddress"].ToString();
                        label16.Text = reader["EmployeePosition"].ToString();
                        label15.Text = Convert.ToDateTime(reader["EmployeeDOB"]).ToString("dd-MMM-yyyy");
                        label14.Text = reader["EmployeePhone"].ToString();
                        label13.Text = reader["EmployeeEducation"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No record found for this EmployeeID.");
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

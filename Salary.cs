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
    public partial class Salary : Form
    {
        public Salary()
        {
            InitializeComponent();
        }



        private void Salary_Load(object sender, EventArgs e)
        {

        }

        private void AddBtn_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(textBox1.Text.Trim(), out int empId))
            {
                MessageBox.Show("Please enter a valid numeric EmployeeID.");
                return;
            }

            string connStr = @"Data Source=HARIVANSH\SQLEXPRESS; Initial Catalog=Employee; Integrated Security=True; Encrypt=False";

            string query = @"SELECT EmployeeName, EmployeePosition 
                     FROM TEmployee
                     WHERE EmployeeID = @EmployeeID";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = empId;

                try
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // ✅ now always correct because we select by column name
                            label4.Text = reader["EmployeeName"].ToString();
                            label5.Text = reader["EmployeePosition"].ToString();
                        }
                        else
                        {
                            label4.Text = "";
                            label5.Text = "";
                            MessageBox.Show("No employee found for this ID.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {


       
            if (string.IsNullOrEmpty(label4.Text) || string.IsNullOrEmpty(label5.Text))
            {
                MessageBox.Show("Please fetch employee details first.");
                return;
            }

            if (!int.TryParse(textBox2.Text, out int workingDays) || workingDays <= 0)
            {
                MessageBox.Show("Enter valid working days.");
                return;
            }

            string position = label5.Text;
            int dailySalary = 0;


            switch (position)
            {
                case "Jr Developer":
                    dailySalary = 1000;
                    break;
                case "Sr Developer":
                    dailySalary = 2000;
                    break;
                case "Manager":
                    dailySalary = 3000;
                    break;
                case "CEO":
                    dailySalary = 5000;
                    break;
                case "Marketing Head":
                    dailySalary = 2500;
                    break;
                default:
                    MessageBox.Show("Unknown position. Cannot calculate salary.");
                    return;
            }

            int totalSalary = dailySalary * workingDays;

            displaysalary.Clear();
            displaysalary.AppendText("------ Salary Slip ------\n");
            displaysalary.AppendText($"Employee ID: {textBox1.Text}\n");
            displaysalary.AppendText($"Employee Name: {label4.Text}\n");
            displaysalary.AppendText($"Position: {position}\n");
            displaysalary.AppendText($"Working Days: {workingDays}\n");
            displaysalary.AppendText($"Daily Salary: {dailySalary}\n");
            displaysalary.AppendText($"Total Salary: {totalSalary}\n");
            displaysalary.AppendText("-------------------------\n");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.Show();
            this.Hide();
        }
    }
}



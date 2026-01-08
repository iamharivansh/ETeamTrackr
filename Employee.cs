using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ETeamTrackr
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
            Display();
        }
        readonly SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;
      Initial Catalog=EMS;
      Integrated Security=True;
      Connect Timeout=30;
      Encrypt=False;
      TrustServerCertificate=False;
      ApplicationIntent=ReadWrite;
      MultiSubnetFailover=False");

        private void Display()
        {
            using (SqlConnection con = new SqlConnection(@"Data Source = HARIVANSH\SQLEXPRESS; Initial Catalog = Employee; Integrated Security = True; Encrypt = False"))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM TEmployee", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.AutoGenerateColumns = true;
            }
        }



        private void Homebtn_Click(object sender, EventArgs e)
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

        private void AddBtn_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source = HARIVANSH\SQLEXPRESS; Initial Catalog = Employee; Integrated Security = True; Encrypt = False"))
                {
                    con.Open();
                    string query = @"INSERT INTO TEmployee
        (EmployeeID, EmployeeName, EmployeeGender, EmployeeAddress, EmployeePosition, 
         EmployeeDOB, EmployeePhone, EmployeeEducation) 
        VALUES (@EmployeeID, @EmployeeName, @EmployeeGender, @EmployeeAddress, @EmployeePosition, 
                @EmployeeDOB, @EmployeePhone, @EmployeeEducation)";


                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@EmployeeName", textBox2.Text);
                        cmd.Parameters.AddWithValue("@EmployeeGender", gender.SelectedItem?.ToString());
                        cmd.Parameters.AddWithValue("@EmployeeAddress", textBox3.Text);
                        cmd.Parameters.AddWithValue("@EmployeePosition", comboBox2.SelectedItem?.ToString());
                        cmd.Parameters.AddWithValue("@EmployeeDOB", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@EmployeePhone", textBox4.Text);
                        cmd.Parameters.AddWithValue("@EmployeeEducation", comboBox4.SelectedItem?.ToString());


                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Display();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void Employee_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {




            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["EmployeeID"].Value.ToString();
                textBox2.Text = row.Cells["EmployeeName"].Value.ToString();
                comboBox2.Text = row.Cells["EmployeeGender"].Value.ToString();
                textBox3.Text = row.Cells["EmployeeAddress"].Value.ToString();
                gender.Text = row.Cells["EmployeePosition"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["EmployeeDOB"].Value);
                textBox4.Text = row.Cells["EmployeePhone"].Value.ToString();
                comboBox4.Text = row.Cells["EmployeeEducation"].Value.ToString();
            }
        }






        private void Updatebtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Select an Employee to Update");
                    return;
                }

                using (SqlConnection con = new SqlConnection(
                                    @"Data Source = HARIVANSH\SQLEXPRESS; Initial Catalog = Employee; Integrated Security = True; Encrypt = False"))
                {
                    con.Open();

                    string query = @"UPDATE TEmployee SET 
                                     EmployeeName=@EmployeeName, 
                                     EmployeeAddress=@EmployeeAddress,
                                        EmployeeGender=@EmployeeGender, 
                                     
                                     EmployeeDOB=@EmployeeDOB, 
                                     EmployeePhone=@EmployeePhone, 
                                        EmployeePosition=@EmployeePosition, 
                                     EmployeeEducation=@EmployeeEducation
                                     WHERE EmployeeID=@EmployeeID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@EmployeeID", textBox1.Text);
                    cmd.Parameters.AddWithValue("@EmployeeName", textBox2.Text);
                    cmd.Parameters.AddWithValue("@EmployeeAddress", textBox3.Text);
                    cmd.Parameters.AddWithValue("@EmployeeGender", gender.Text);
                    cmd.Parameters.AddWithValue("@EmployeeDOB", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@EmployeePhone", textBox4.Text);
                    cmd.Parameters.AddWithValue("@EmployeePosition", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@EmployeeEducation", comboBox4.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Updated Successfully!");
                }
                Display(); // refresh grid
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



 




        

        private void deletebtn_Click(object sender, EventArgs e)
        {



            try
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Select an Employee to Delete");
                    return;
                }


                using (SqlConnection con = new SqlConnection(
                                    @"Data Source = HARIVANSH\SQLEXPRESS; Initial Catalog = Employee; Integrated Security = True; Encrypt = False"))
                {
                    con.Open();

                    string query = "DELETE FROM TEmployee WHERE EmployeeID=@EmployeeID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@EmployeeID", textBox1.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Deleted Successfully!");
                }

                Display(); // refresh grid
                ResetForm();        // clear fields
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }





        private void resetbtn_Click(object sender, EventArgs e)
        {



            {
                ResetForm();
            }
        }

        private void ResetForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            gender.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }
    }
}
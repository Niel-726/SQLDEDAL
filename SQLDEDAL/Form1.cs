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

namespace SQLDEDAL
{

    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\dedal.375654\source\repos\SQLDEDAL\SQLDEDAL\ClubDB.mdf;Integrated Security=True";
        private ClubRegistrationQuery clubQuery;
        private SqlConnection sqlConnection;
        private DataTable dataTable;

        public Form1()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
            sqlConnection = new SqlConnection(connectionString);
            LoadMembers();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    clubQuery.RegisterMember(
                        long.Parse(txtStudentID.Text),
                        txtFirstName.Text,
                        txtMiddleName.Text,
                        txtLastName.Text,
                        int.Parse(txtAge.Text),
                        cmbGender.Text,
                        cmbProgram.Text
                    );
                    MessageBox.Show("Member registered successfully!");
                    LoadMembers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
         Form2 club = new Form2();
            club.ShowDialog();
            LoadMembers();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadMembers();
            MessageBox.Show("List refreshed!");
        }
        private void LoadMembers()
        {
            dataTable = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM [Table]", sqlConnection);
            adapter.Fill(dataTable);
            dgvMembers.DataSource = dataTable;
        }

        private void ClearFields()
        {
            txtStudentID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cmbGender.SelectedIndex = -1;
            cmbProgram.SelectedIndex = -1;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please enter Student ID");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter First Name");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Last Name");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAge.Text))
            {
                MessageBox.Show("Please enter Age");
                return false;
            }
            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender");
                return false;
            }
            if (string.IsNullOrWhiteSpace(cmbProgram.Text))
            {
                MessageBox.Show("Please enter Program");
                return false;
            }
            return true;
        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMembers.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells["StudentID"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtMiddleName.Text = row.Cells["MiddleName"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                cmbGender.Text = row.Cells["Gender"].Value.ToString();
                cmbProgram.Text = row.Cells["Program"].Value.ToString();
            }

        }
    }
}

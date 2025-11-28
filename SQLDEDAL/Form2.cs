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
    public partial class Form2 : Form
    {
        private ClubRegistrationQuery clubQuery;
        public Form2()
        {
            InitializeComponent();
            clubQuery = new ClubRegistrationQuery();
            LoadStudentIDs();
            PopulateGenderComboBox();
            PopulateProgramComboBox();
        }
        private void LoadStudentIDs()
        {
            DataTable dt = clubQuery.DisplayList();
            comboBox3.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                comboBox3.Items.Add(row["StudentID"].ToString());
            }
        }
        private void PopulateGenderComboBox()
        {
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");
        }

        private void PopulateProgramComboBox()
        {
            comboBox2.Items.Add("BSIT");
            comboBox2.Items.Add("BSCS");
            comboBox2.Items.Add("BS in Computer Science");
            comboBox2.Items.Add("BS in Hospitality Management");
            comboBox2.Items.Add("BS in Cons");
            comboBox2.Items.Add("ACT");
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex != -1)
            {
                LoadMemberData(comboBox3.Text);
            }
        }
        private void LoadMemberData(string studentID)
        {
            DataTable dt = clubQuery.DisplayList();
            DataRow[] rows = dt.Select($"StudentID = '{studentID}'");

            if (rows.Length > 0)
            {
                DataRow row = rows[0];
                textBox2.Text = row["LastName"].ToString().Trim();
                textBox3.Text = row["FirstName"].ToString().Trim();
                textBox4.Text = row["MiddleName"].ToString().Trim();
                textBox5.Text = row["Age"].ToString();
                comboBox1.Text = row["Gender"].ToString().Trim();
                comboBox2.Text = row["Program"].ToString().Trim();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    clubQuery.UpdateMember(
                        long.Parse(comboBox3.Text),
                        textBox2.Text,
                        textBox3.Text,
                        textBox4.Text,
                        int.Parse(textBox5.Text),
                        comboBox1.Text,
                        comboBox2.Text
                    );
                    MessageBox.Show("Member updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadStudentIDs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            private bool ValidateInput()
        {
            if (comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Student ID", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox3.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter Last Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter First Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please enter Middle Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please enter Age", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Program", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.Focus();
                return false;
            }
            return true;
        }
    
            private void ClearFields()
        {
            comboBox3.SelectedIndex = -1;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.Focus();
        }
    }
}

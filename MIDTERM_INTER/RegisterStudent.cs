using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MIDTERM_INTER
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }


        private void RegisterStudent_Load(object sender, EventArgs e)
        {
        

            //cbCOURSE.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            //cbCOURSE.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            cbCOURSE.SelectedIndex = -1;
            cbSECTION.SelectedIndex = -1;
        }
        private void btnSAVERECORD_Click(object sender, EventArgs e)
        {
            string firstName = txtFIRSTNAME.Text.Trim();
            string lastName = txtLASTNAME.Text.Trim();
            string course = cbCOURSE.SelectedItem?.ToString();
            string section = cbSECTION.SelectedItem?.ToString();
            int age;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section)) 
            {
                MessageBox.Show("Please enter a valid fields.");
                return;
            }
            if (!int.TryParse(txtAGE.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                string query = "INSERT INTO students (FirstName, LastName,COURSE,SECTION,AGE)" + "VALUES (@firstName, @lastName, @course, @age)";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@firstname", firstName);
                cmd.Parameters.AddWithValue("@lastname", lastName);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student added successfully!");

                txtFIRSTNAME.Clear();
                txtLASTNAME.Clear();
                cbCOURSE.SelectedIndex = -1;
                cbSECTION.SelectedIndex = -1;
                txtAGE.Clear();
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Error: "+ ex.Message);
            }
            finally
            {
                db.Close();
            }
           

            
        }

        
    }
}

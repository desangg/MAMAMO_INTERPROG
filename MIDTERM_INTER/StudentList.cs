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
    public partial class StudentList : Form
    {
        private object ID;

        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            LoadStudents();

            cbCOURSE.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cbSECTION.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            cbCOURSE.SelectedIndex = -1;
            cbSECTION.SelectedIndex = -1;

        }
        private void LoadStudents()
        {
            string search = txtSEARCH.Text.Trim();

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"SELECT id, FirstName, LastName,COURSE,SECTION,AGE FROM students WHERE FirstName LIKE @search OR LastName LIKE @search OR COURSE LIKE @search OR SECTION LIKE @search";


                MySql.Data.MySqlClient.MySqlCommand cmd = new
                  MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new
                    MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                System.Data.DataTable table = new System.Data.DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;

                dataGridView1.Columns["ID"].HeaderText = "Student ID";
                dataGridView1.Columns["FirstName"].HeaderText = "First Name";
                dataGridView1.Columns["LastName"].HeaderText = "Last Name";
                dataGridView1.Columns["COURSE"].HeaderText = "Course";
                dataGridView1.Columns["SECTION"].HeaderText = "Section";
                dataGridView1.Columns["AGE"].HeaderText = "Age";

                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtID.Text = row.Cells["ID"].Value.ToString();
                txtFIRSTNAME.Text = row.Cells["FirstName"].Value.ToString();
                txtLASTNAME.Text = row.Cells["LastName"].Value.ToString();
                cbCOURSE.Text = row.Cells["COURSE"].Value.ToString();
                cbSECTION.Text = row.Cells["SECTION"].Value.ToString();
                txtAGE.Text = row.Cells["AGE"].Value.ToString();
            }
            {
                string firstName = txtFIRSTNAME.Text.Trim();
                string lastName = txtLASTNAME.Text.Trim();
                string course = cbCOURSE.SelectedItem.ToString();
                string section = cbSECTION.SelectedItem.ToString();
                int age;
                int ID;

                if (int.TryParse(txtID.Text.Trim(), out ID))
                {
                    MessageBox.Show("Please Click Record to Update");
                    return;
                }
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
                {
                    MessageBox.Show("Please fill all fields.");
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

                    string query = @"UPDATE students SET FirstName = @firstname, LastName = @lastname, COURSE = @course, SECTION = @section, AGE = @age WHERE ID = @id";

                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection))
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text);
                        cmd.Parameters.AddWithValue("@firstname", txtFIRSTNAME.Text);
                        cmd.Parameters.AddWithValue("@lastname", txtLASTNAME.Text);
                        cmd.Parameters.AddWithValue("@course", cbCOURSE.Text);
                        cmd.Parameters.AddWithValue("@section", cbSECTION.Text);
                        cmd.Parameters.AddWithValue("@age", txtAGE.Text);
                    }
                    MessageBox.Show("Record Updated Successfully!!");

                    txtID.Clear();
                    txtFIRSTNAME.Clear();
                    txtLASTNAME.Clear();
                    cbCOURSE.SelectedIndex = -1;
                    cbSECTION.SelectedIndex = -1;
                    txtAGE.Clear();

                    LoadStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    db.Close();
                }
            }

        }

        private void btnDELETERECORD_Click(object sender, EventArgs e)
        {
            int ID;

            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Select a Student First.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = "DELETE FROM students WHERE ID=@id";

                MySql.Data.MySqlClient.MySqlCommand cmd = new
                    MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@id", ID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student deleted successfully!!");

                txtID.Clear();
                txtFIRSTNAME.Clear();
                txtLASTNAME.Clear();
                cbCOURSE.SelectedIndex = -1;
                cbSECTION.SelectedIndex = -1;
                txtAGE.Clear();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnSEARCH_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }
    }

}

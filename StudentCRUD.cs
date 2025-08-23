using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SampleCrud
{
    public partial class StudentCRUD : Form
    {
        public StudentCRUD()
        {
            InitializeComponent();
        }

        string ConnString = "Data Source=ABRAR;Initial Catalog=StudentCrud;Integrated Security=True;TrustServerCertificate=True";

        private void BTNINSERT_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDTB.Text) ||
                string.IsNullOrWhiteSpace(NAMETB.Text) ||
                string.IsNullOrWhiteSpace(AGETB.Text))
            {
                MessageBox.Show("Please fill all fields (ID, Name, Age) before inserting.");
                return;
            }

            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO STUDENT_CRUD_TABLE(ID,NAME,AGE) VALUES(@ID,@NAME,@AGE)", conn);
            cmd.Parameters.AddWithValue("@ID", int.Parse(IDTB.Text));
            cmd.Parameters.AddWithValue("@NAME", NAMETB.Text);
            cmd.Parameters.AddWithValue("@AGE", int.Parse(AGETB.Text));
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Successfully Inserted");
        }

        private void BTNUPDATE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDTB.Text) ||
                string.IsNullOrWhiteSpace(NAMETB.Text) ||
                string.IsNullOrWhiteSpace(AGETB.Text))
            {
                MessageBox.Show("Please fill all fields (ID, Name, Age) before updating.");
                return;
            }

            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE STUDENT_CRUD_TABLE SET NAME=@NAME , AGE=@AGE WHERE ID=@ID", conn);
            cmd.Parameters.AddWithValue("@ID", int.Parse(IDTB.Text));
            cmd.Parameters.AddWithValue("@NAME", NAMETB.Text);
            cmd.Parameters.AddWithValue("@AGE", int.Parse(AGETB.Text));
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Successfully Updated");
        }

        private void BTNDELETE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDTB.Text))
            {
                MessageBox.Show("Please enter an ID to delete.");
                return;
            }

            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE STUDENT_CRUD_TABLE WHERE ID=@ID", conn);
            cmd.Parameters.AddWithValue("@ID", int.Parse(IDTB.Text));
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Successfully Deleted");
        }

        private void BTNSEARCH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDTB.Text))
            {
                MessageBox.Show("Please enter an ID to search.");
                return;
            }

            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM STUDENT_CRUD_TABLE WHERE ID=@ID", conn);
            cmd.Parameters.AddWithValue("@ID", int.Parse(IDTB.Text));
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            GRID1.DataSource = dt;
            conn.Close();
        }

        private void BTNSHOWALL_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM STUDENT_CRUD_TABLE", conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            GRID1.DataSource = dt;
            conn.Close();
        }

        private void StudentCRUD_Load(object sender, EventArgs e)
        {

        }

        private void GRID1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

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

namespace Windows
{
    public partial class salary : Form
    {
        public salary()
        {
            InitializeComponent();
        }

        private void salary_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database_ProjectDataSet.Table_Salary' table. You can move, or remove it, as needed.
            this.table_SalaryTableAdapter.Fill(this.database_ProjectDataSet.Table_Salary);

        }

        void GetData()
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("select * from Table_Salary", cn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("ARE YOU SURE", "Hubine", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("Delete from Table_Customer where ID=@ID", cn);
            cmd.Parameters.AddWithValue("@ID", txtId.Text);
            cn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted");
            GetData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
             SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("insert into Table_Salary Values(@Id, @Name, @Gender, @Date, @Phone, @Salary)", cn);

            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Salary", txtSalary.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("secessful");
            GetData();

        }
         
        void ClearData()
        {
            txtId.Clear();
            txtName.Text = "";
            txtGender.Clear();
            txtPhone.Clear();
            txtSalary.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
    }
}

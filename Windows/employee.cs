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
    public partial class employee : Form
    {
        public employee()
        {
            InitializeComponent();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void employee_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database_ProjectDataSet2.Table_Employee' table. You can move, or remove it, as needed.
            this.table_EmployeeTableAdapter.Fill(this.database_ProjectDataSet2.Table_Employee);
            // TODO: This line of code loads data into the  'database_ProjectDataSet2.Table_Employee' table. You can move, or remove it, as needed.
            this.table_EmployeeTableAdapter.Fill(this.database_ProjectDataSet2.Table_Employee);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtname.Clear();
            txtgender.Clear();
            txtsalary.Clear();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE", "Hubine", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            SqlConnection cn = new SqlConnection("data source=LAPTOP - KAOC626B\\SQLEXPRESS; Initial catalog = pindheDataSet;integrated security=true");
            SqlCommand cmd = new SqlCommand("delete from Table_2 where Id@Id", cn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("insert into Table_Employee values(@Id, @name, @Gender, @Date, @Payment)", cnn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("@name", txtname.Text);
            cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Payment", txtsalary.Text);
            cnn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved");
            GetData();
        }

        void ClearData()
        {
            txtId.Clear();
            txtname.Text = " ";
            txtgender.Clear();
            txtsalary.Clear();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            ClearData();
        }
        void GetData()
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True;");
            SqlDataAdapter da = new SqlDataAdapter("select * from Table_Customer", cn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE", "Hubine", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("Delete from Table_Customer where Id=@Id", cn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted");
            GetData();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("update Table_Customer set ID@ID, name@name, Gender@Gender, Date@Date,  phone@phone, Payment@Payment", cn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("name", txtname.Text);
            cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Payment", txtsalary.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Updated");
            GetData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            cn.Open();
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adapter = new SqlDataAdapter("select * from Table_Customer where name like '" + txtSearch.Text + "%'", cn);
        }
    }
}

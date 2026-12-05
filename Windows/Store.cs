using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Controls;

namespace Windows
{
    public partial class Store : Form
    {
        public Store()
        {
            InitializeComponent();
        }

        private void Store_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database_ProjectDataSet7.Table_Store' table. You can move, or remove it, as needed.
            this.table_StoreTableAdapter.Fill(this.database_ProjectDataSet7.Table_Store);
        }

        void GetData()
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select * Table_Store", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtmaterial.Clear();
            txtleftover.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE", "Hubin", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("delete from Table_2 where Id@Id", cn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("update Table_Customer set Id=@Id, material=@material, Date=@Date, Leftover=@Leftover", cn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("@material", txtmaterial.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Leftover", txtleftover.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Update");
            GetData();

            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("insert into Table_Customer values(@Id, @Material, @Date, @Leftover)", cnn);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("@Material", txtmaterial.Text);
            cmd.Parameters.AddWithValue("Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@leftover", txtleftover.Text);
           
            cnn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved");
            GetData();
        }

        private void textbox_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            cn.Open();
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adapter = new SqlDataAdapter("select * from Table_Customer where name like '" + txtsearch1.Text + "%'", cn);
        }
    }
}

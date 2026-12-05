using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Windows
{
    public partial class Order : Form
    {
        public Order()
        {
            InitializeComponent();
        }

        private void Order_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database_ProjectDataSet8.Table_order' table. You can move, or remove it, as needed.
            this.table_orderTableAdapter.Fill(this.database_ProjectDataSet8.Table_order);

        }
        void ClearData()
        {
            txtNo.Clear();
            txtName.Text = " ";
            txtOrder.Clear();
            txtPhone.Clear();
            txtPayment.Clear();
        }

        void GetData()
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True;");
            SqlDataAdapter da = new SqlDataAdapter("select * from Table_Customer", cn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("insert into Table_Customer values(@No, @Name, @Phone, @Date, @Order, @Payment)", cn);
            cmd.Parameters.AddWithValue("@No", txtNo.Text);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Order", txtOrder.Text);
            cmd.Parameters.AddWithValue("@Payment", txtPayment.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved");
            GetData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("update Table_Customer set ID=@ID, FirstName=@FirstName, LastName=@LastName, Gender=@Gender, Date=@Date,  phone=@phone, Payment=@Payment where ID=@ID", cn);
            cmd.Parameters.AddWithValue("@ID", txtNo.Text);
            cmd.Parameters.AddWithValue("FirstName", txtName.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Order", txtOrder.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Payment", txtPayment.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Updated");
            GetData();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE", "Hubine", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("Delete from Table_Customer where No=@No", cn);
            cmd.Parameters.AddWithValue("@ID", txtNo.Text);
            cn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted");
            GetData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            cn.Open();
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adapter = new SqlDataAdapter("select * from Table_Customer where name like '" + txtsearch.Text + "%'", cn);
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
    }
}


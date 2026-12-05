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
using FontAwesome.Sharp;

namespace Windows
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            
            // TODO: This line of code loads data into the 'database_ProjectDataSet3.Table_Customer' table. You can move, or remove it, as needed.
            this.table_CustomerTableAdapter.Fill(this.database_ProjectDataSet6.Table_Customer);


        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
        void GetData()
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True;");
            SqlDataAdapter da = new SqlDataAdapter("select * from Table_Customer", cn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            DGV1.DataSource = dt;
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
                 
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("insert into Table_Customer values(@ID, @FirstName, @LastName, @Gender, @phone, @Date, @Payment)", cnn);
            cmd.Parameters.AddWithValue("@ID", txtID.Text);
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
            cmd.Parameters.AddWithValue("@phone", txtphone.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@Payment", txtpayment.Text);
            cnn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved");
            GetData();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("update Table_Customer set ID=@ID, FirstName=@FirstName, LastName=@LastName, Gender=@Gender, Date=@Date,  phone=@phone, Payment=@Payment where ID=@ID", cn);
            cmd.Parameters.AddWithValue("@ID", txtID.Text);
            cmd.Parameters.AddWithValue("FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
            cmd.Parameters.AddWithValue("@Date", dtp1.Value);
            cmd.Parameters.AddWithValue("@phone", txtphone.Text);
            cmd.Parameters.AddWithValue("@Payment", txtpayment.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Updated");
            GetData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ARE YOU SURE",  "Hubine", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("Delete from Table_Customer where ID=@ID", cn);
            cmd.Parameters.AddWithValue("@ID", txtID.Text);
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
            adapter = new SqlDataAdapter("select * from Table_Customer where name like '" + txtSearch.Text + "%'", cn);
        }
        void ClearData()
        {
            txtID.Clear();
            txtFirstName.Text = " ";
            txtLastName.Text = " ";
            txtgender.Clear();
            txtphone.Clear();
            txtpayment.Text = ""; 
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void txtprint_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                printDocument1.Print();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(DGV1.Text,new Font("Times new Roam", 14, FontStyle.Bold), Brushes.Black, new PointF(100, 100));
        }
    }
}


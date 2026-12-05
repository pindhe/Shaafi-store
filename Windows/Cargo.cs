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
    public partial class Cargo : Form
    {
        public Cargo()
        {
            InitializeComponent();
        }

        private void Cargo_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'pindheDataSet6.Table_cargo' table. You can move, or remove it, as needed.
            this.table_cargoTableAdapter.Fill(this.pindheDataSet6.Table_cargo);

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
            SqlConnection cn = new SqlConnection("data source=LAPTOP - KAOC626B\\SQLEXPRESS; Initial catalog = pindheDataSet;integrated security=true");
            SqlCommand cmd = new SqlCommand("delete from Table_2 where Id@Id", cn);
            cmd.Parameters.AddWithValue("@Id", txtno.Text);
            cn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Deleted");
            GetData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtno.Clear();
            txtmaterial.Clear();
            txtComing.Clear();
            txttaxt.Clear();
            txtPayment.Clear();
           
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("insert into Table_Customer values(@no, @material, @Coming, @taxt, @Payment)", cnn);
            cmd.Parameters.AddWithValue("@no", txtno.Text);
            cmd.Parameters.AddWithValue("@material", txtmaterial.Text);
            cmd.Parameters.AddWithValue("@coming", txtComing.Text);
            cmd.Parameters.AddWithValue("@taxt", txttaxt.Text);
            cmd.Parameters.AddWithValue("@Payment", txtPayment.Text);
            cnn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved");
            GetData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("Data Source=LAPTOP-KAOC626B\\SQLEXPRESS;Initial Catalog=Database_Project;Integrated Security=true");
            SqlCommand cmd = new SqlCommand("update Table_Customer set no@no, materials@materials, coming@coming, taxt@taxt,  Payment@Payment", cn);
            cmd.Parameters.AddWithValue("@no", txtno.Text);
            cmd.Parameters.AddWithValue("@material", txtmaterial.Text);
            cmd.Parameters.AddWithValue("@Coming", txtComing.Text);
            cmd.Parameters.AddWithValue("@taxt", txttaxt.Text);
            cmd.Parameters.AddWithValue("@Payment", txtPayment.Text);
            cn.Open();

            cmd.ExecuteNonQuery();
            MessageBox.Show("Updated");
            GetData();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

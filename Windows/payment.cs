using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Windows
{
    public partial class payment : Form
    {
        public payment()
        {
            InitializeComponent();
        }

        private void payment_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database_ProjectDataSet1.Table_Payment' table. You can move, or remove it, as needed.
            this.table_PaymentTableAdapter.Fill(this.database_ProjectDataSet1.Table_Payment);
            // TODO: This line of code loads data into the 'Database_Project.Table_payment' table. You can move, or remove it, as needed.
            this.table_PaymentTableAdapter.Fill(this.database_ProjectDataSet1.Table_Payment);

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection cn = new SqlConnection("data source=LAPTOP - KAOC626B\\SQLEXPRESS; Initial catalog = pindheDataSet;integrated security=true");
            SqlCommand cmd = new SqlCommand("delete from Table_2 where Id@Id", cn);
            cmd.Parameters.AddWithValue("@Id", txtCargo.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtCargo.Clear();
            txttaxt.Clear();
            txtCar.Clear();
            txtemployee.Clear();
            txtmaterial.Clear();
            txtprofite.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

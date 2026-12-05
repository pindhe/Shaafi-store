using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Navigation;

namespace Windows
{
    public partial class Dhashboard : Form
    {

        //Fields
        

        public Dhashboard()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
           
        }

        private void button10_Click(object sender, EventArgs e)
        {
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
           
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
           
        }
         public void LoadForm(object Form)
         {
            if (this.mainpanel1.Controls.Count > 1)
            this.mainpanel1.Controls.RemoveAt(1);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel1.Controls.Add(f);
            this.mainpanel1.Tag = f;
            f.Show();
         }

        private void button3_Click_2(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            MessageBox.Show("What Do you Need, US help you");
        }

        private void btnCargo_Click(object sender, EventArgs e)
        {
            LoadForm(new Cargo());
        }

        private void btnDhashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new Profile());
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            LoadForm(new Customer());
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            LoadForm(new Store());
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            LoadForm(new employee());
        }

        private void btnSalary_Click(object sender, EventArgs e)
        {
            LoadForm(new salary());
        }

        private void btnemployee_Click_1(object sender, EventArgs e)
        {
            LoadForm(new employee());
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            LoadForm(new Report());
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            LoadForm(new Order());
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            LoadForm(new Print());
        }
    }
}

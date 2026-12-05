using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Windows
{
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog rishav = new OpenFileDialog();
            rishav.Title = "open";
            rishav.Filter = "Text Document(.text)|.txt|All files(.)|.";
            if (rishav.ShowDialog() == DialogResult.OK)
                richTextBox1.LoadFile(rishav.FileName, RichTextBoxStreamType.PlainText);
            this.Text = rishav.FileName;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog rishav = new SaveFileDialog();
            rishav.Title = "save";
            rishav.Filter = "Text Document(.text)|.txt|All files(.)|.";
            if (rishav.ShowDialog() == DialogResult.OK)
                richTextBox1.SaveFile(rishav.FileName, RichTextBoxStreamType.PlainText);
            this.Text = rishav.FileName;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();
            if (fnt.ShowDialog() == DialogResult.OK)
                richTextBox1.Font = fnt.Font;
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog fnt = new ColorDialog();
            if (fnt.ShowDialog() == DialogResult.OK)
                richTextBox1.ForeColor = fnt.Color;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

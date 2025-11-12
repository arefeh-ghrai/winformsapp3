using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtcontect.Clear();
            MessageBox.Show("ایتم جدید اضافه شد!");
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog()) ;
            MessageBox.Show("ذخیره انجام شد!");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Filter = "text file(*.txt)|*.txt|All Files(*.*)|*.*";
                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    string contect = File.ReadAllText(openFile.FileName);
                    txtcontect.Text = contect;
                    this.Text = Path.GetFileName(openFile.FileName);
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (txtcontect.SelectedText != "")
                txtcontect.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (txtcontect.SelectedText != "")
                txtcontect.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtcontect.Paste();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtcontect.SelectAll();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtcontect.Clear();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            SaveData();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            timer1.Interval = 30000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }
        private void SaveData()
        {
            try
            {
                string path = @"C:\Temp\data.txt";
                string dataToSave = "Data saved at " + DateTime.Now.ToString();
                File.WriteAllText(path, dataToSave);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }
    }
}

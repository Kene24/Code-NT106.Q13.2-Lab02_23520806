using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }




        private void BTbai01_Click(object sender, EventArgs e)
        {
            Lab02_Bai01 bai01 = new Lab02_Bai01();
            bai01.Show();
        }

        private void BTbai02_Click(object sender, EventArgs e)
        {
            Lab02_Bai02 bai02 = new Lab02_Bai02();
            bai02.Show();
        }        
        private void BTbai03_Click(object sender, EventArgs e)
        {
            Lab02_Bai03 bai03 = new Lab02_Bai03();
            bai03.Show();
        }

        private void BTbai04_Click(object sender, EventArgs e)
        {
            Lab02_Bai04 bai04 = new Lab02_Bai04();
            bai04.Show();
        }

        private void BTbai05_Click(object sender, EventArgs e)
        {
            Lab02_Bai05 bai05 = new Lab02_Bai05();
            bai05.Show();
        }
        private void BTbai06_Click(object sender, EventArgs e)
        {
            Lab02_Bai06 bai06 = new Lab02_Bai06();
            bai06.Show();
        }

        private void BTbai07_Click(object sender, EventArgs e)
        {
            Lab02_Bai07 bai07 = new Lab02_Bai07();
            bai07.Show();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OtoPark_Otomasyon_Sistemi
{
    public partial class Ana_Menü : Form
    {
        public Ana_Menü()
        {
            InitializeComponent();
        }

        

        

        

        

        

        private void Ana_Menü_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ekle ekle = new ekle();
            ekle.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            araccikis ac = new araccikis();
            ac.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            gecmis gc = new gecmis();
            gc.Show();
        }
    }
}

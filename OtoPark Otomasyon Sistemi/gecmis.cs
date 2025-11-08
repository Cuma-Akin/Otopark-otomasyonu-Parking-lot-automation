using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace OtoPark_Otomasyon_Sistemi
{
    public partial class gecmis : Form
    {
        public gecmis()
        {
            InitializeComponent();
        }
        public static SqlConnection baglanti = new SqlConnection("DATA SOURCE=.;INITIAL Catalog=arackayit;Integrated Security=true");
        DataTable tablo = new DataTable();
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            tablo.Clear();
            SqlDataAdapter adap = new SqlDataAdapter("select * from gecmis where plaka='" + textBox1.Text + "'", baglanti);
            adap.Fill(tablo);
            dataGridView1.DataSource = tablo;
            baglanti.Close();
        }

        private void gecmis_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            tablo.Clear();
            SqlDataAdapter adap = new SqlDataAdapter("select * from gecmis", baglanti);
            adap.Fill(tablo);
            dataGridView1.DataSource = tablo;
            baglanti.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();

        }
    }
}

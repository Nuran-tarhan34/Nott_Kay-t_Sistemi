using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Nott_Kayıt_Sistemi
{
    public partial class FrmÖğretmenDetay : Form
    {
        public FrmÖğretmenDetay()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(
    @"Data Source=LAPTOP-AFJ3B4BE\SQLEXPRESS02;Initial Catalog=DbNotKayit;Integrated Security=True;TrustServerCertificate=True"
);


        private void FrmÖğretmenDetay_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dbNotKayıtDataSet.TBLDERS' table. You can move, or remove it, as needed.
            this.tBLDERSTableAdapter.Fill(this.dbNotKayıtDataSet.TBLDERS);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("inser into TBLDERS(OGRNUMARA,OGRAD,OGRSOYAD) values (@P1,@P2,@P3)", baglanti);
            komut.Parameters.AddWithValue("@P1", mskNumara.Text);
            komut.Parameters.AddWithValue("@P2", TxtAd.Text);
            komut.Parameters.AddWithValue("@P3", TxtSoyad.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrenci sisteme eklendi");
            this.tBLDERSTableAdapter.Fill(this.dbNotKayıtDataSet.TBLDERS);


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            mskNumara.Text=dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            TxtAd.Text=dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            TxtSoyad.Text=dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            TxtSınav1.Text=dataGridView1.Rows[secilen].Cells[4].Value.ToString();

            TxtSınav2.Text=dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            TxtSınav3.Text=dataGridView1.Rows[secilen].Cells[6].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double ortalama, s1, s2, s3;
            
            s1=Convert.ToDouble(TxtSınav1.Text);
            s2=Convert.ToDouble(TxtSınav2.Text);
            s3=Convert.ToDouble(TxtSınav3.Text);
            ortalama=(s1+s2+s3)/3;
            LblOrtalama.Text=ortalama.ToString();

            if (ortalama >= 50)
            {
                durum = "True";
            }
            else
            {
                durum = "false";
            }
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update TBLDERS set OGRS1=@P1,OGRS2=@P2,OGRS3=@P3,ORTALAMA=@P4,DURUM=@P5,OGRNUMARA=@S6",baglanti);
            komut.Parameters.AddWithValue("@P1", TxtSınav1,Text);
            komut.Parameters.AddWithValue("@P2", TxtSınav2,Text);
            komut.Parameters.AddWithValue("@P3", TxtSınav3,Text);
            komut.Parameters.AddWithValue("@P4", decimal.Parse(LblOrtalama.Text));
            komut.Parameters.AddWithValue("@P5", TxtSınav1,Text);
            komut.Parameters.AddWithValue("@P6", mskNumara.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrenci Notları Günvellendi");
            this.tBLDERSTableAdapter.Fill(this.dbNotKayıtDataSet.TBLDERS);
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Nott_Kayıt_Sistemi
{
    public partial class FrmGiriş : Form
    {
        public FrmGiriş()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        { 
          FrmOgrenciDetay  frm = new FrmOgrenciDetay();
            frm.numara = maskedTextBox1.Text;

            frm.Show();

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            if(maskedTextBox1.Text == "1111") 
            {
            FrmÖğretmenDetay fr =new FrmÖğretmenDetay();
                fr.Show();
            }
        }
    }
}

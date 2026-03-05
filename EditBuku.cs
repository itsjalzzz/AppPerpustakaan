using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppPerpustakaan
{
    public partial class EditBuku : Form
    {
        public EditBuku(int IdBuku, string ISBN,string JudulBuku,string Penulis,int TahunTerbit,int Stok,decimal Harga, int IdPenerbit)
        {
            InitializeComponent();
            txtISBN.Text = ISBN;
            txtJudul.Text = JudulBuku;
            txtPenulis.Text = Penulis;
            txtTahun.Text = TahunTerbit.ToString();
            txtStok.Text = Stok.ToString();
            txtHarga.Text = Harga.ToString();
            cbPenerbit.SelectedValue = IdPenerbit;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {

        }

        private void EditBuku_Load(object sender, EventArgs e)
        {

        }
    }
}

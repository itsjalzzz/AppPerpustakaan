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

namespace AppPerpustakaan
{
    public partial class EditPenerbit : Form
    {
        public EditPenerbit(int IdPenerbit,string NamaPenerbit,string Alamat,string Telepon)
        {
            InitializeComponent();

            selectedId = IdPenerbit;
            txtAlamat.Text = Alamat;
            txtNama.Text = NamaPenerbit;
            txtTelp.Text = Telepon;
        }

        private int selectedId;
        private void EditPenerbit_Load(object sender, EventArgs e)
        {

        }

        private void clear()
        {
            txtNama.Text = "";
            txtAlamat.Text = "";
            txtTelp.Text = "";
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = " UPDATE Penerbit " +
                    " SET NamaPenerbit = @NamaPenerbit, Alamat = @Alamat, Telepon = @Telepon WHERE IdPenerbit = @IdPenerbit";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@NamaPenerbit", txtNama.Text);
                cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@Telepon", txtTelp.Text);
                cmd.Parameters.AddWithValue("@IdPenerbit", selectedId);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil Menyimpan Data");

                clear();
            }
            this.Close();
        }
    }
}

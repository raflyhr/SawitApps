using System.Collections.Generic;
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormListPanen : Form
    {
        public FormListPanen()
        {
            InitializeComponent();
            AcceptButton = btnCari;
            btnTambah.Visible = btnUbah.Visible = Akses.BisaInput;
            btnHapus.Visible = Akses.BisaHapus;
            LoadData();
        }

        public void LoadData(string keyword = "")
        {
            dgv.Columns.Clear();
            DataTable dt = Koneksi.GetData(@"SELECT id_panen AS [ID Panen], 
                                 id_kebun AS [ID Kebun], 
                                 id_pengguna AS [ID Pengguna], 
                                 id_tarif AS [ID Tarif], 
                                 FORMAT(tanggal_panen, 'dd/MM/yyyy') AS [Tanggal Panen], 
                                 tonase AS [Tonase]
                          FROM tb_panen 
                          ORDER BY id_panen ASC");

            // Tabel menampilkan ID; nama hanya dipakai agar bisa dicari
            dt = Bantuan.Saring(dt, keyword, new Dictionary<string, Dictionary<string, string>>
            {
                { "ID Kebun", Bantuan.Kamus("tb_kebun", "id_kebun", "nama_kebun") },
                { "ID Pengguna", Bantuan.Kamus("tb_pengguna", "id_pengguna", "nama_pengguna") },
                { "ID Tarif", Bantuan.Kamus("tb_tarif", "id_tarif", "nama_tarif") },
            });

            dgv.DataSource = dt;
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var f = new FormEntriPanen())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data panen yang ingin diubah terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID Panen"].Value.ToString();
            using (var f = new FormEntriPanen(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data panen yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID Panen"].Value.ToString();
            string kebun = dgv.CurrentRow.Cells["ID Kebun"].Value.ToString();
            string tgl = dgv.CurrentRow.Cells["Tanggal Panen"].Value.ToString();

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus data panen '{id}' (Kebun: {kebun}, Tanggal: {tgl})?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                bool berhasil = Koneksi.ExecuteQuery("DELETE FROM tb_panen WHERE id_panen = ?", new OleDbParameter("@id", id));
                if (berhasil)
                {
                    MessageBox.Show("Data panen berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
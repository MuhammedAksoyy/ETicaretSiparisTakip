using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ETicaretSiparisTakip.Helpers;

namespace ETicaretSiparisTakip.Forms
{
    public partial class KategoriForm : Form
    {
        private static readonly Dictionary<string, string> KolonBasliklari = new Dictionary<string, string>
        {
            { "kategoriID", "Kategori ID" },
            { "kategoriadi", "Kategori Adı" }
        };

        private int secilenKategoriID = 0;

        public KategoriForm()
        {
            InitializeComponent();

            this.Load += KategoriForm_Load;
            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnListele.Click += btnListele_Click;
            dgvKategoriler.CellClick += dgvKategoriler_CellClick;
        }

        private void KategoriForm_Load(object sender, EventArgs e)
        {
            KategorileriListele();
        }

        private void KategorileriListele()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_KategoriListesiGetir");
                dgvKategoriler.DataSource = dataTable;
                GridViewHelper.ApplyHeaders(dgvKategoriler, KolonBasliklari);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Listeleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_KategoriEkle", parameters);

                MessageBox.Show(
                    "Kategori başarıyla eklendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                KategorileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ekleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@KategoriID", secilenKategoriID),
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_KategoriGuncelle", parameters);

                MessageBox.Show(
                    "Kategori başarıyla güncellendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                KategorileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Güncelleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@KategoriID", secilenKategoriID)
                };

                DatabaseHelper.ExecuteProcedure("sp_KategoriSil", parameters);

                MessageBox.Show(
                    "Kategori başarıyla silindi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                KategorileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Silme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            KategorileriListele();
        }

        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvKategoriler.Rows[e.RowIndex];

            secilenKategoriID = Convert.ToInt32(row.Cells["kategoriID"].Value);
            txtKategoriAdi.Text = row.Cells["kategoriadi"].Value.ToString();
        }

        private void Temizle()
        {
            secilenKategoriID = 0;
            txtKategoriAdi.Clear();
            dgvKategoriler.ClearSelection();
        }
    }
}

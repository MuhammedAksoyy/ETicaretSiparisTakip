using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ETicaretSiparisTakip.Helpers;

namespace ETicaretSiparisTakip.Forms
{
    public partial class UrunForm : Form
    {
        private static readonly Dictionary<string, string> KolonBasliklari = new Dictionary<string, string>
        {
            { "urunID", "Ürün ID" },
            { "kategoriID", "Kategori ID" },
            { "urunadi", "Ürün Adı" },
            { "fiyat", "Fiyat" },
            { "stokmiktari", "Stok Miktarı" },
            { "kategoriadi", "Kategori Adı" }
        };

        private int secilenUrunID = 0;

        public UrunForm()
        {
            InitializeComponent();

            this.Load += UrunForm_Load;
            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnListele.Click += btnListele_Click;
            dgvUrunler.CellClick += dgvUrunler_CellClick;
        }

        private void UrunForm_Load(object sender, EventArgs e)
        {
            KategorileriComboBoxaYukle();
            UrunleriListele();
        }

        private void KategorileriComboBoxaYukle()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_KategoriListesiGetir");

                cmbKategori.DataSource = dataTable;
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Kategori Yükleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UrunleriListele()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_UrunListesiGetir");
                dgvUrunler.DataSource = dataTable;
                GridViewHelper.ApplyHeaders(dgvUrunler, KolonBasliklari);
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
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text),
                    new SqlParameter("@Fiyat", txtFiyat.Text),
                    new SqlParameter("@KategoriID", cmbKategori.SelectedValue),
                    new SqlParameter("@StokMiktari", txtStokMiktari.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_UrunEkle", parameters);

                MessageBox.Show(
                    "Ürün başarıyla eklendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                UrunleriListele();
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
                    new SqlParameter("@UrunID", secilenUrunID),
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text),
                    new SqlParameter("@Fiyat", txtFiyat.Text),
                    new SqlParameter("@KategoriID", cmbKategori.SelectedValue),
                    new SqlParameter("@StokMiktari", txtStokMiktari.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_UrunGuncelle", parameters);

                MessageBox.Show(
                    "Ürün başarıyla güncellendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                UrunleriListele();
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
                    new SqlParameter("@UrunID", secilenUrunID)
                };

                DatabaseHelper.ExecuteProcedure("sp_UrunSil", parameters);

                MessageBox.Show(
                    "Ürün başarıyla silindi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                UrunleriListele();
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
            UrunleriListele();
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvUrunler.Rows[e.RowIndex];

            secilenUrunID = Convert.ToInt32(row.Cells["urunID"].Value);
            txtUrunAdi.Text = row.Cells["urunadi"].Value.ToString();
            txtFiyat.Text = row.Cells["fiyat"].Value.ToString();
            txtStokMiktari.Text = row.Cells["stokmiktari"].Value.ToString();

            if (row.Cells["kategoriID"].Value != null)
            {
                cmbKategori.SelectedValue = Convert.ToInt32(row.Cells["kategoriID"].Value);
            }
        }

        private void Temizle()
        {
            secilenUrunID = 0;
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            txtStokMiktari.Clear();

            cmbKategori.SelectedIndex = -1;
            dgvUrunler.ClearSelection();
        }
    }
}

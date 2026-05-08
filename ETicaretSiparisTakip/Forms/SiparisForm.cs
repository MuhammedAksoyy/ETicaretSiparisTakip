using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ETicaretSiparisTakip.Helpers;

namespace ETicaretSiparisTakip.Forms
{
    public partial class SiparisForm : Form
    {
        private static readonly Dictionary<string, string> KolonBasliklari = new Dictionary<string, string>
        {
            { "siparisID", "Sipariş ID" },
            { "musteriID", "Müşteri ID" },
            { "MusteriAdi", "Müşteri Adı" },
            { "siparistarihi", "Sipariş Tarihi" },
            { "toplamtutar", "Toplam Tutar" },
            { "siparisdurumu", "Sipariş Durumu" },
            { "kargodurumu", "Kargo Durumu" }
        };

        private int secilenSiparisID = 0;

        public SiparisForm()
        {
            InitializeComponent();

            this.Load += SiparisForm_Load;

            btnSiparisOlustur.Click += btnSiparisOlustur_Click;
            btnUrunEkle.Click += btnUrunEkle_Click;
            btnSiparisDurumuGuncelle.Click += btnSiparisDurumuGuncelle_Click;
            btnKargoDurumuGuncelle.Click += btnKargoDurumuGuncelle_Click;
            btnListele.Click += btnListele_Click;

            dgvSiparisler.CellClick += dgvSiparisler_CellClick;
        }

        private void SiparisForm_Load(object sender, EventArgs e)
        {
            MusterileriComboBoxaYukle();
            UrunleriComboBoxaYukle();
            SiparisleriListele();
        }

        private void MusterileriComboBoxaYukle()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_MusteriListesiGetir");

                cmbMusteri.DataSource = dataTable;
                cmbMusteri.DisplayMember = "MusteriAdi";
                cmbMusteri.ValueMember = "musteriID";
                cmbMusteri.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Müşteri Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UrunleriComboBoxaYukle()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_UrunListesiGetir");

                cmbUrun.DataSource = dataTable;
                cmbUrun.DisplayMember = "UrunAdi";
                cmbUrun.ValueMember = "UrunID";
                cmbUrun.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ürün Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SiparisleriListele()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_SiparisListesiGetir");
                dgvSiparisler.DataSource = dataTable;
                GridViewHelper.ApplyHeaders(dgvSiparisler, KolonBasliklari);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sipariş Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSiparisOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@MusteriID", cmbMusteri.SelectedValue),
                    new SqlParameter("@SiparisDurumu", txtSiparisDurumu.Text),
                    new SqlParameter("@KargoDurumu", txtKargoDurumu.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_SiparisOlustur", parameters);

                MessageBox.Show("Sipariş başarıyla oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sipariş Oluşturma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@SiparisID", secilenSiparisID),
                    new SqlParameter("@UrunID", cmbUrun.SelectedValue),
                    new SqlParameter("@Adet", txtAdet.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_SiparisDetayEkle", parameters);

                MessageBox.Show("Ürün siparişe başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Siparişe Ürün Ekleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSiparisDurumuGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@SiparisID", secilenSiparisID),
                    new SqlParameter("@SiparisDurumu", txtSiparisDurumu.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_SiparisDurumuGuncelle", parameters);

                MessageBox.Show("Sipariş durumu başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sipariş Durumu Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKargoDurumuGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@SiparisID", secilenSiparisID),
                    new SqlParameter("@KargoDurumu", txtKargoDurumu.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_KargoDurumuGuncelle", parameters);

                MessageBox.Show("Kargo durumu başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                SiparisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kargo Durumu Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            SiparisleriListele();
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvSiparisler.Rows[e.RowIndex];

            secilenSiparisID = Convert.ToInt32(row.Cells["siparisID"].Value);

            if (row.Cells["musteriID"].Value != null)
            {
                cmbMusteri.SelectedValue = Convert.ToInt32(row.Cells["musteriID"].Value);
            }

            if (row.Cells["siparisdurumu"].Value != null)
            {
                txtSiparisDurumu.Text = row.Cells["siparisdurumu"].Value.ToString();
            }

            if (row.Cells["kargodurumu"].Value != null)
            {
                txtKargoDurumu.Text = row.Cells["kargodurumu"].Value.ToString();
            }
        }

        private void Temizle()
        {
            secilenSiparisID = 0;

            cmbMusteri.SelectedIndex = -1;
            cmbUrun.SelectedIndex = -1;

            txtAdet.Clear();
            txtSiparisDurumu.Clear();
            txtKargoDurumu.Clear();

            dgvSiparisler.ClearSelection();
        }
    }
}

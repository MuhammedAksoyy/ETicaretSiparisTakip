using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ETicaretSiparisTakip.Helpers;

namespace ETicaretSiparisTakip.Forms
{
    public partial class OdemeForm : Form
    {
        private static readonly Dictionary<string, string> KolonBasliklari = new Dictionary<string, string>
        {
            { "odemeID", "Ödeme ID" },
            { "siparisID", "Sipariş ID" },
            { "odemetarihi", "Ödeme Tarihi" },
            { "OdemeTutari", "Ödeme Tutarı" }
        };

        private int secilenOdemeID = 0;

        public OdemeForm()
        {
            InitializeComponent();

            this.Load += OdemeForm_Load;

            btnOdemeEkle.Click += btnOdemeEkle_Click;
            btnOdemeGuncelle.Click += btnOdemeGuncelle_Click;
            btnListele.Click += btnListele_Click;

            dgvOdemeler.CellClick += dgvOdemeler_CellClick;
        }

        private void OdemeForm_Load(object sender, EventArgs e)
        {
            SiparisleriComboBoxaYukle();
            OdemeleriListele();
        }

        private void SiparisleriComboBoxaYukle()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_SiparisListesiGetir");

                cmbSiparis.DataSource = dataTable;
                cmbSiparis.DisplayMember = "siparisID";
                cmbSiparis.ValueMember = "siparisID";
                cmbSiparis.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Sipariş Yükleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void OdemeleriListele()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_OdemeListesiGetir");
                dgvOdemeler.DataSource = dataTable;
                GridViewHelper.ApplyHeaders(dgvOdemeler, KolonBasliklari);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ödeme Listeleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnOdemeEkle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@SiparisID", cmbSiparis.SelectedValue),
                    new SqlParameter("@OdemeTarihi", dtpOdemeTarihi.Value),
                    new SqlParameter("@OdemeTutari", txtOdemeTutari.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_OdemeEkle", parameters);

                MessageBox.Show(
                    "Ödeme başarıyla eklendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                OdemeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ödeme Ekleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnOdemeGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@OdemeID", secilenOdemeID),
                    new SqlParameter("@SiparisID", cmbSiparis.SelectedValue),
                    new SqlParameter("@OdemeTutari", txtOdemeTutari.Text),
                    new SqlParameter("@OdemeTarihi", dtpOdemeTarihi.Value)
                };

                DatabaseHelper.ExecuteProcedure("sp_OdemeGuncelle", parameters);

                MessageBox.Show(
                    "Ödeme başarıyla güncellendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Temizle();
                OdemeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ödeme Güncelleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            OdemeleriListele();
        }

        private void dgvOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvOdemeler.Rows[e.RowIndex];

            secilenOdemeID = Convert.ToInt32(row.Cells["odemeID"].Value);

            if (row.Cells["siparisID"].Value != null)
            {
                cmbSiparis.SelectedValue = Convert.ToInt32(row.Cells["siparisID"].Value);
            }

            if (row.Cells["OdemeTutari"].Value != null)
            {
                txtOdemeTutari.Text = row.Cells["OdemeTutari"].Value.ToString();
            }

            if (row.Cells["odemetarihi"].Value != null)
            {
                dtpOdemeTarihi.Value = Convert.ToDateTime(row.Cells["odemetarihi"].Value);
            }
        }

        private void Temizle()
        {
            secilenOdemeID = 0;

            cmbSiparis.SelectedIndex = -1;
            txtOdemeTutari.Clear();
            dtpOdemeTarihi.Value = DateTime.Now;

            dgvOdemeler.ClearSelection();
        }
    }
}

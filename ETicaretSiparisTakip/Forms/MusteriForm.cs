using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using ETicaretSiparisTakip.Helpers;

namespace ETicaretSiparisTakip.Forms
{
    public partial class MusteriForm : Form
    {
        private static readonly Dictionary<string, string> KolonBasliklari = new Dictionary<string, string>
        {
            { "musteriID", "Müşteri ID" },
            { "Ad", "Ad" },
            { "soyad", "Soyad" },
            { "MusteriAdi", "Müşteri Adı" },
            { "eposta", "E-posta" },
            { "telefon", "Telefon" },
            { "adres", "Adres" }
        };

        private int secilenMusteriID = 0;

        public MusteriForm()
        {
            InitializeComponent();

            Load += MusteriForm_Load;
            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnListele.Click += btnListele_Click;
            dgvMusteriler.CellClick += dgvMusteriler_CellClick;
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@Ad", txtAd.Text),
                    new SqlParameter("@Soyad", txtSoyad.Text),
                    new SqlParameter("@Eposta", txtEposta.Text),
                    new SqlParameter("@Telefon", txtTelefon.Text),
                    new SqlParameter("@Adres", txtAdres.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_MusteriEkle", parameters);
                MusterileriListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@MusteriID", secilenMusteriID),
                    new SqlParameter("@Ad", txtAd.Text),
                    new SqlParameter("@Soyad", txtSoyad.Text),
                    new SqlParameter("@Eposta", txtEposta.Text),
                    new SqlParameter("@Telefon", txtTelefon.Text),
                    new SqlParameter("@Adres", txtAdres.Text)
                };

                DatabaseHelper.ExecuteProcedure("sp_MusteriGuncelle", parameters);
                MusterileriListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@MusteriID", secilenMusteriID)
                };

                DatabaseHelper.ExecuteProcedure("sp_MusteriSil", parameters);
                MusterileriListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataGridViewRow row = dgvMusteriler.Rows[e.RowIndex];

                secilenMusteriID = Convert.ToInt32(row.Cells["musteriID"].Value);
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["soyad"].Value.ToString();
                txtEposta.Text = row.Cells["eposta"].Value.ToString();
                txtTelefon.Text = row.Cells["telefon"].Value.ToString();
                txtAdres.Text = row.Cells["adres"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MusterileriListele()
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable("sp_MusteriListesiGetir");
                dgvMusteriler.DataSource = dataTable;
                GridViewHelper.ApplyHeaders(dgvMusteriler, KolonBasliklari);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Temizle()
        {
            secilenMusteriID = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtEposta.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
            txtAd.Focus();
        }
    }
}

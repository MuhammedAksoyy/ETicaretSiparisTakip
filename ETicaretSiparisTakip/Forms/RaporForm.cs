using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ETicaretSiparisTakip.Helpers;

namespace ETicaretSiparisTakip.Forms
{
    public partial class RaporForm : Form
    {
        private static readonly Dictionary<string, string> KolonBasliklari = new Dictionary<string, string>
        {
            { "siparisID", "Sipariş ID" },
            { "musteriID", "Müşteri ID" },
            { "MusteriAdi", "Müşteri Adı" },
            { "siparistarihi", "Sipariş Tarihi" },
            { "siparisdurumu", "Sipariş Durumu" },
            { "kargodurumu", "Kargo Durumu" },
            { "toplamtutar", "Toplam Tutar" },
            { "ToplamUrunAdedi", "Toplam Ürün Adedi" },
            { "urunID", "Ürün ID" },
            { "urunadi", "Ürün Adı" },
            { "kategoriadi", "Kategori Adı" },
            { "fiyat", "Fiyat" },
            { "stokmiktari", "Stok Miktarı" },
            { "odemeID", "Ödeme ID" },
            { "odemetarihi", "Ödeme Tarihi" },
            { "OdemeTutari", "Ödeme Tutarı" },
            { "SiparisToplamTutari", "Sipariş Toplam Tutarı" }
        };

        public RaporForm()
        {
            InitializeComponent();

            btnSiparisRaporu.Click += btnSiparisRaporu_Click;
            btnStokRaporu.Click += btnStokRaporu_Click;
            btnOdemeRaporu.Click += btnOdemeRaporu_Click;
        }

        private void btnSiparisRaporu_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_SiparisRaporuGetir", "Sipariş Raporu");
        }

        private void btnStokRaporu_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_StokRaporuGetir", "Stok Raporu");
        }

        private void btnOdemeRaporu_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_OdemeRaporuGetir", "Ödeme Raporu");
        }

        private void RaporGetir(string procedureName, string raporAdi)
        {
            try
            {
                DataTable dataTable = DatabaseHelper.GetDataTable(procedureName);
                dgvRaporlar.DataSource = dataTable;
                GridViewHelper.ApplyHeaders(dgvRaporlar, KolonBasliklari);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    raporAdi + " Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSiparisRporu_Click(object sender, EventArgs e)
        {

        }

        private void btnStokRaporu_Click_1(object sender, EventArgs e)
        {

        }

        private void btnOdemeRaporu_Click_1(object sender, EventArgs e)
        {

        }
    }
}

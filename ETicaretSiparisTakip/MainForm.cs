using System;
using System.Windows.Forms;
using ETicaretSiparisTakip.Forms;

namespace ETicaretSiparisTakip
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            btnMusteri.Click += btnMusteri_Click;
            btnKategori.Click += btnKategori_Click;
            btnUrun.Click += btnUrun_Click;
            btnSiparis.Click += btnSiparis_Click;
            btnOdeme.Click += btnOdeme_Click;
            btnRapor.Click += btnRapor_Click;
            btnCikis.Click += btnCikis_Click;
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            using (MusteriForm form = new MusteriForm())
            {
                form.ShowDialog();
            }
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            using (KategoriForm form = new KategoriForm())
            {
                form.ShowDialog();
            }
        }

        private void btnUrun_Click(object sender, EventArgs e)
        {
            using (UrunForm form = new UrunForm())
            {
                form.ShowDialog();
            }
        }

        private void btnSiparis_Click(object sender, EventArgs e)
        {
            using (SiparisForm form = new SiparisForm())
            {
                form.ShowDialog();
            }
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            using (OdemeForm form = new OdemeForm())
            {
                form.ShowDialog();
            }
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            using (RaporForm form = new RaporForm())
            {
                form.ShowDialog();
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

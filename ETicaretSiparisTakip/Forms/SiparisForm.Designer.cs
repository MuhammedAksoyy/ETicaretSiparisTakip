namespace ETicaretSiparisTakip.Forms
{
    partial class SiparisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMusteri = new System.Windows.Forms.Label();
            this.lblUrun = new System.Windows.Forms.Label();
            this.lblAdet = new System.Windows.Forms.Label();
            this.lblSiparisDurumu = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.txtSiparisDurumu = new System.Windows.Forms.TextBox();
            this.btnSiparisOlustur = new System.Windows.Forms.Button();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.btnSiparisDurumuGuncelle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.dgvSiparisler = new System.Windows.Forms.DataGridView();
            this.lblKargoDurumu = new System.Windows.Forms.Label();
            this.txtKargoDurumu = new System.Windows.Forms.TextBox();
            this.btnKargoDurumuGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Location = new System.Drawing.Point(60, 52);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(50, 16);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri";
            // 
            // lblUrun
            // 
            this.lblUrun.AutoSize = true;
            this.lblUrun.Location = new System.Drawing.Point(63, 92);
            this.lblUrun.Name = "lblUrun";
            this.lblUrun.Size = new System.Drawing.Size(35, 16);
            this.lblUrun.TabIndex = 1;
            this.lblUrun.Text = "Ürün";
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.Location = new System.Drawing.Point(63, 134);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(35, 16);
            this.lblAdet.TabIndex = 2;
            this.lblAdet.Text = "Adet";
            // 
            // lblSiparisDurumu
            // 
            this.lblSiparisDurumu.AutoSize = true;
            this.lblSiparisDurumu.Location = new System.Drawing.Point(60, 172);
            this.lblSiparisDurumu.Name = "lblSiparisDurumu";
            this.lblSiparisDurumu.Size = new System.Drawing.Size(98, 16);
            this.lblSiparisDurumu.TabIndex = 3;
            this.lblSiparisDurumu.Text = "Sipariş Durumu";
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(191, 52);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(240, 24);
            this.cmbMusteri.TabIndex = 4;
            // 
            // cmbUrun
            // 
            this.cmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrun.FormattingEnabled = true;
            this.cmbUrun.Location = new System.Drawing.Point(191, 92);
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.Size = new System.Drawing.Size(240, 24);
            this.cmbUrun.TabIndex = 5;
            // 
            // txtAdet
            // 
            this.txtAdet.Location = new System.Drawing.Point(191, 127);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(240, 22);
            this.txtAdet.TabIndex = 6;
            // 
            // txtSiparisDurumu
            // 
            this.txtSiparisDurumu.Location = new System.Drawing.Point(191, 165);
            this.txtSiparisDurumu.Name = "txtSiparisDurumu";
            this.txtSiparisDurumu.Size = new System.Drawing.Size(240, 22);
            this.txtSiparisDurumu.TabIndex = 7;
            // 
            // btnSiparisOlustur
            // 
            this.btnSiparisOlustur.Location = new System.Drawing.Point(40, 267);
            this.btnSiparisOlustur.Name = "btnSiparisOlustur";
            this.btnSiparisOlustur.Size = new System.Drawing.Size(147, 45);
            this.btnSiparisOlustur.TabIndex = 8;
            this.btnSiparisOlustur.Text = "Sipariş Oluştur";
            this.btnSiparisOlustur.UseVisualStyleBackColor = true;
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.Location = new System.Drawing.Point(210, 267);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(122, 45);
            this.btnUrunEkle.TabIndex = 9;
            this.btnUrunEkle.Text = "Ürün Ekle";
            this.btnUrunEkle.UseVisualStyleBackColor = true;
            // 
            // btnSiparisDurumuGuncelle
            // 
            this.btnSiparisDurumuGuncelle.Location = new System.Drawing.Point(350, 267);
            this.btnSiparisDurumuGuncelle.Name = "btnSiparisDurumuGuncelle";
            this.btnSiparisDurumuGuncelle.Size = new System.Drawing.Size(210, 45);
            this.btnSiparisDurumuGuncelle.TabIndex = 10;
            this.btnSiparisDurumuGuncelle.Text = "Sipariş Durumu Güncelle";
            this.btnSiparisDurumuGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(800, 267);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(96, 45);
            this.btnListele.TabIndex = 11;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            // 
            // dgvSiparisler
            // 
            this.dgvSiparisler.AllowUserToAddRows = false;
            this.dgvSiparisler.AllowUserToDeleteRows = false;
            this.dgvSiparisler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSiparisler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSiparisler.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvSiparisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparisler.Location = new System.Drawing.Point(40, 340);
            this.dgvSiparisler.MultiSelect = false;
            this.dgvSiparisler.Name = "dgvSiparisler";
            this.dgvSiparisler.ReadOnly = true;
            this.dgvSiparisler.RowHeadersVisible = false;
            this.dgvSiparisler.RowHeadersWidth = 51;
            this.dgvSiparisler.RowTemplate.Height = 24;
            this.dgvSiparisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiparisler.Size = new System.Drawing.Size(1020, 260);
            this.dgvSiparisler.TabIndex = 12;
            // 
            // lblKargoDurumu
            // 
            this.lblKargoDurumu.AutoSize = true;
            this.lblKargoDurumu.Location = new System.Drawing.Point(63, 211);
            this.lblKargoDurumu.Name = "lblKargoDurumu";
            this.lblKargoDurumu.Size = new System.Drawing.Size(92, 16);
            this.lblKargoDurumu.TabIndex = 13;
            this.lblKargoDurumu.Text = "Kargo Durumu";
            // 
            // txtKargoDurumu
            // 
            this.txtKargoDurumu.Location = new System.Drawing.Point(193, 211);
            this.txtKargoDurumu.Name = "txtKargoDurumu";
            this.txtKargoDurumu.Size = new System.Drawing.Size(240, 22);
            this.txtKargoDurumu.TabIndex = 14;
            // 
            // btnKargoDurumuGuncelle
            // 
            this.btnKargoDurumuGuncelle.Location = new System.Drawing.Point(580, 267);
            this.btnKargoDurumuGuncelle.Name = "btnKargoDurumuGuncelle";
            this.btnKargoDurumuGuncelle.Size = new System.Drawing.Size(190, 45);
            this.btnKargoDurumuGuncelle.TabIndex = 15;
            this.btnKargoDurumuGuncelle.Text = "Kargo Durumu Güncelle";
            this.btnKargoDurumuGuncelle.UseVisualStyleBackColor = true;
            // 
            // SiparisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.btnKargoDurumuGuncelle);
            this.Controls.Add(this.txtKargoDurumu);
            this.Controls.Add(this.lblKargoDurumu);
            this.Controls.Add(this.dgvSiparisler);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnSiparisDurumuGuncelle);
            this.Controls.Add(this.btnUrunEkle);
            this.Controls.Add(this.btnSiparisOlustur);
            this.Controls.Add(this.txtSiparisDurumu);
            this.Controls.Add(this.txtAdet);
            this.Controls.Add(this.cmbUrun);
            this.Controls.Add(this.cmbMusteri);
            this.Controls.Add(this.lblSiparisDurumu);
            this.Controls.Add(this.lblAdet);
            this.Controls.Add(this.lblUrun);
            this.Controls.Add(this.lblMusteri);
            this.Name = "SiparisForm";
            this.MinimumSize = new System.Drawing.Size(960, 580);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sipariş Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.Label lblUrun;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.Label lblSiparisDurumu;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.ComboBox cmbUrun;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.TextBox txtSiparisDurumu;
        private System.Windows.Forms.Button btnSiparisOlustur;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.Button btnSiparisDurumuGuncelle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.DataGridView dgvSiparisler;
        private System.Windows.Forms.Label lblKargoDurumu;
        private System.Windows.Forms.TextBox txtKargoDurumu;
        private System.Windows.Forms.Button btnKargoDurumuGuncelle;
    }
}

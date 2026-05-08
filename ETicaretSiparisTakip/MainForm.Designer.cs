namespace ETicaretSiparisTakip
{
    partial class MainForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan kaynakları temizle.
        /// </summary>
        /// <param name="disposing">Yönetilen kaynaklar silinecekse true.</param>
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
        /// Tasarımcı desteği için gerekli metot.
        /// Bu metodun içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnMusteri = new System.Windows.Forms.Button();
            this.btnKategori = new System.Windows.Forms.Button();
            this.btnUrun = new System.Windows.Forms.Button();
            this.btnSiparis = new System.Windows.Forms.Button();
            this.btnOdeme = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(250, 40);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(366, 31);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "E-Ticaret Sipariş Takip Sistemi";
            // 
            // btnMusteri
            // 
            this.btnMusteri.Location = new System.Drawing.Point(180, 120);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(180, 45);
            this.btnMusteri.TabIndex = 1;
            this.btnMusteri.Text = "Müşteri Yönetimi";
            this.btnMusteri.UseVisualStyleBackColor = true;
            // 
            // btnKategori
            // 
            this.btnKategori.Location = new System.Drawing.Point(180, 185);
            this.btnKategori.Name = "btnKategori";
            this.btnKategori.Size = new System.Drawing.Size(180, 45);
            this.btnKategori.TabIndex = 2;
            this.btnKategori.Text = "Kategori Yönetimi";
            this.btnKategori.UseVisualStyleBackColor = true;
            // 
            // btnUrun
            // 
            this.btnUrun.Location = new System.Drawing.Point(180, 250);
            this.btnUrun.Name = "btnUrun";
            this.btnUrun.Size = new System.Drawing.Size(180, 45);
            this.btnUrun.TabIndex = 3;
            this.btnUrun.Text = "Ürün Yönetimi";
            this.btnUrun.UseVisualStyleBackColor = true;
            // 
            // btnSiparis
            // 
            this.btnSiparis.Location = new System.Drawing.Point(180, 315);
            this.btnSiparis.Name = "btnSiparis";
            this.btnSiparis.Size = new System.Drawing.Size(180, 45);
            this.btnSiparis.TabIndex = 4;
            this.btnSiparis.Text = "Sipariş Yönetimi";
            this.btnSiparis.UseVisualStyleBackColor = true;
            // 
            // btnOdeme
            // 
            this.btnOdeme.Location = new System.Drawing.Point(180, 380);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(180, 45);
            this.btnOdeme.TabIndex = 5;
            this.btnOdeme.Text = "Ödeme Yönetimi";
            this.btnOdeme.UseVisualStyleBackColor = true;
            // 
            // btnRapor
            // 
            this.btnRapor.Location = new System.Drawing.Point(500, 185);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(180, 45);
            this.btnRapor.TabIndex = 6;
            this.btnRapor.Text = "Raporlar";
            this.btnRapor.UseVisualStyleBackColor = true;
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(500, 120);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(180, 45);
            this.btnCikis.TabIndex = 7;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnRapor);
            this.Controls.Add(this.btnOdeme);
            this.Controls.Add(this.btnSiparis);
            this.Controls.Add(this.btnUrun);
            this.Controls.Add(this.btnKategori);
            this.Controls.Add(this.btnMusteri);
            this.Controls.Add(this.lblBaslik);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "E-Ticaret Sipariş Takip Sistemi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Button btnKategori;
        private System.Windows.Forms.Button btnUrun;
        private System.Windows.Forms.Button btnSiparis;
        private System.Windows.Forms.Button btnOdeme;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Button btnCikis;
    }
}
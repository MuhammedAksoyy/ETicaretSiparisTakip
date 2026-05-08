namespace ETicaretSiparisTakip.Forms
{
    partial class OdemeForm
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
            this.lblSiparis = new System.Windows.Forms.Label();
            this.lblOdemeTutari = new System.Windows.Forms.Label();
            this.lblOdemeTarihi = new System.Windows.Forms.Label();
            this.cmbSiparis = new System.Windows.Forms.ComboBox();
            this.txtOdemeTutari = new System.Windows.Forms.TextBox();
            this.dtpOdemeTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnOdemeEkle = new System.Windows.Forms.Button();
            this.btnOdemeGuncelle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSiparis
            // 
            this.lblSiparis.AutoSize = true;
            this.lblSiparis.Location = new System.Drawing.Point(59, 39);
            this.lblSiparis.Name = "lblSiparis";
            this.lblSiparis.Size = new System.Drawing.Size(49, 16);
            this.lblSiparis.TabIndex = 0;
            this.lblSiparis.Text = "Sipariş";
          
            // 
            // lblOdemeTutari
            // 
            this.lblOdemeTutari.AutoSize = true;
            this.lblOdemeTutari.Location = new System.Drawing.Point(56, 80);
            this.lblOdemeTutari.Name = "lblOdemeTutari";
            this.lblOdemeTutari.Size = new System.Drawing.Size(89, 16);
            this.lblOdemeTutari.TabIndex = 1;
            this.lblOdemeTutari.Text = "Ödeme Tutarı";
            // 
            // lblOdemeTarihi
            // 
            this.lblOdemeTarihi.AutoSize = true;
            this.lblOdemeTarihi.Location = new System.Drawing.Point(59, 128);
            this.lblOdemeTarihi.Name = "lblOdemeTarihi";
            this.lblOdemeTarihi.Size = new System.Drawing.Size(89, 16);
            this.lblOdemeTarihi.TabIndex = 2;
            this.lblOdemeTarihi.Text = "Ödeme Tarihi";
            // 
            // cmbSipariş
            // 
            this.cmbSiparis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSiparis.FormattingEnabled = true;
            this.cmbSiparis.Location = new System.Drawing.Point(198, 39);
            this.cmbSiparis.Name = "cmbSipariş";
            this.cmbSiparis.Size = new System.Drawing.Size(240, 24);
            this.cmbSiparis.TabIndex = 3;
            // 
            // txtOdemeTutari
            // 
            this.txtOdemeTutari.Location = new System.Drawing.Point(198, 80);
            this.txtOdemeTutari.Name = "txtOdemeTutari";
            this.txtOdemeTutari.Size = new System.Drawing.Size(240, 22);
            this.txtOdemeTutari.TabIndex = 4;
            // 
            // dtpOdemeTarihi
            // 
            this.dtpOdemeTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOdemeTarihi.Location = new System.Drawing.Point(198, 128);
            this.dtpOdemeTarihi.Name = "dtpOdemeTarihi";
            this.dtpOdemeTarihi.Size = new System.Drawing.Size(240, 22);
            this.dtpOdemeTarihi.TabIndex = 5;
            // 
            // btnOdemeEkle
            // 
            this.btnOdemeEkle.Location = new System.Drawing.Point(260, 198);
            this.btnOdemeEkle.Name = "btnOdemeEkle";
            this.btnOdemeEkle.Size = new System.Drawing.Size(103, 35);
            this.btnOdemeEkle.TabIndex = 6;
            this.btnOdemeEkle.Text = "Ödeme Ekle";
            this.btnOdemeEkle.UseVisualStyleBackColor = true;
            
            // 
            // btnOdemeGuncelle
            // 
            this.btnOdemeGuncelle.Location = new System.Drawing.Point(400, 198);
            this.btnOdemeGuncelle.Name = "btnOdemeGuncelle";
            this.btnOdemeGuncelle.Size = new System.Drawing.Size(124, 36);
            this.btnOdemeGuncelle.TabIndex = 7;
            this.btnOdemeGuncelle.Text = "Ödeme Güncelle";
            this.btnOdemeGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(560, 198);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(94, 36);
            this.btnListele.TabIndex = 8;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.AllowUserToAddRows = false;
            this.dgvOdemeler.AllowUserToDeleteRows = false;
            this.dgvOdemeler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOdemeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdemeler.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvOdemeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOdemeler.Location = new System.Drawing.Point(40, 270);
            this.dgvOdemeler.MultiSelect = false;
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.ReadOnly = true;
            this.dgvOdemeler.RowHeadersVisible = false;
            this.dgvOdemeler.RowHeadersWidth = 51;
            this.dgvOdemeler.RowTemplate.Height = 24;
            this.dgvOdemeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdemeler.Size = new System.Drawing.Size(920, 280);
            this.dgvOdemeler.TabIndex = 9;
            // 
            // OdemeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dgvOdemeler);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnOdemeGuncelle);
            this.Controls.Add(this.btnOdemeEkle);
            this.Controls.Add(this.dtpOdemeTarihi);
            this.Controls.Add(this.txtOdemeTutari);
            this.Controls.Add(this.cmbSiparis);
            this.Controls.Add(this.lblOdemeTarihi);
            this.Controls.Add(this.lblOdemeTutari);
            this.Controls.Add(this.lblSiparis);
            this.Name = "OdemeForm";
            this.MinimumSize = new System.Drawing.Size(900, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödeme Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSiparis;
        private System.Windows.Forms.Label lblOdemeTutari;
        private System.Windows.Forms.Label lblOdemeTarihi;
        private System.Windows.Forms.ComboBox cmbSiparis;
        private System.Windows.Forms.TextBox txtOdemeTutari;
        private System.Windows.Forms.DateTimePicker dtpOdemeTarihi;
        private System.Windows.Forms.Button btnOdemeEkle;
        private System.Windows.Forms.Button btnOdemeGuncelle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.DataGridView dgvOdemeler;
    }
}

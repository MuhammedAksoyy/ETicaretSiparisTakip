namespace ETicaretSiparisTakip.Forms
{
    partial class RaporForm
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
            this.btnSiparisRaporu = new System.Windows.Forms.Button();
            this.btnStokRaporu = new System.Windows.Forms.Button();
            this.btnOdemeRaporu = new System.Windows.Forms.Button();
            this.dgvRaporlar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRaporlar)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSiparisRaporu
            // 
            this.btnSiparisRaporu.Location = new System.Drawing.Point(250, 59);
            this.btnSiparisRaporu.Name = "btnSiparisRaporu";
            this.btnSiparisRaporu.Size = new System.Drawing.Size(130, 34);
            this.btnSiparisRaporu.TabIndex = 0;
            this.btnSiparisRaporu.Text = "Sipariş Raporu";
            this.btnSiparisRaporu.UseVisualStyleBackColor = true;
            this.btnSiparisRaporu.Click += new System.EventHandler(this.btnSiparisRporu_Click);
            // 
            // btnStokRaporu
            // 
            this.btnStokRaporu.Location = new System.Drawing.Point(430, 59);
            this.btnStokRaporu.Name = "btnStokRaporu";
            this.btnStokRaporu.Size = new System.Drawing.Size(130, 34);
            this.btnStokRaporu.TabIndex = 1;
            this.btnStokRaporu.Text = "Stok Raporu";
            this.btnStokRaporu.UseVisualStyleBackColor = true;
            this.btnStokRaporu.Click += new System.EventHandler(this.btnStokRaporu_Click_1);
            // 
            // btnOdemeRaporu
            // 
            this.btnOdemeRaporu.Location = new System.Drawing.Point(610, 59);
            this.btnOdemeRaporu.Name = "btnOdemeRaporu";
            this.btnOdemeRaporu.Size = new System.Drawing.Size(130, 34);
            this.btnOdemeRaporu.TabIndex = 2;
            this.btnOdemeRaporu.Text = "Ödeme Raporu";
            this.btnOdemeRaporu.UseVisualStyleBackColor = true;
            this.btnOdemeRaporu.Click += new System.EventHandler(this.btnOdemeRaporu_Click_1);
            // 
            // dgvRaporlar
            // 
            this.dgvRaporlar.AllowUserToAddRows = false;
            this.dgvRaporlar.AllowUserToDeleteRows = false;
            this.dgvRaporlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRaporlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRaporlar.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRaporlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRaporlar.Location = new System.Drawing.Point(40, 125);
            this.dgvRaporlar.MultiSelect = false;
            this.dgvRaporlar.Name = "dgvRaporlar";
            this.dgvRaporlar.ReadOnly = true;
            this.dgvRaporlar.RowHeadersVisible = false;
            this.dgvRaporlar.RowHeadersWidth = 51;
            this.dgvRaporlar.RowTemplate.Height = 24;
            this.dgvRaporlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRaporlar.Size = new System.Drawing.Size(920, 425);
            this.dgvRaporlar.TabIndex = 3;
            // 
            // RaporForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dgvRaporlar);
            this.Controls.Add(this.btnOdemeRaporu);
            this.Controls.Add(this.btnStokRaporu);
            this.Controls.Add(this.btnSiparisRaporu);
            this.Name = "RaporForm";
            this.MinimumSize = new System.Drawing.Size(900, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Raporlar";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRaporlar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSiparisRaporu;
        private System.Windows.Forms.Button btnStokRaporu;
        private System.Windows.Forms.Button btnOdemeRaporu;
        private System.Windows.Forms.DataGridView dgvRaporlar;
    }
}

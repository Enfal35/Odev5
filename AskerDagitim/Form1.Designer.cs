namespace AskerDagitim
{
    partial class frmAsker
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbxAsker = new System.Windows.Forms.ListBox();
            this.txbAsker = new System.Windows.Forms.TextBox();
            this.AskerEkle = new System.Windows.Forms.Button();
            this.btnBolgeEkle = new System.Windows.Forms.Button();
            this.txbBolge = new System.Windows.Forms.TextBox();
            this.lbxBolge = new System.Windows.Forms.ListBox();
            this.btnDagit = new System.Windows.Forms.Button();
            this.lbxEslesme = new System.Windows.Forms.ListBox();
            this.lblKisi = new System.Windows.Forms.Label();
            this.lblBolge = new System.Windows.Forms.Label();
            this.lblEslesme = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbxAsker
            // 
            this.lbxAsker.FormattingEnabled = true;
            this.lbxAsker.ItemHeight = 16;
            this.lbxAsker.Location = new System.Drawing.Point(16, 39);
            this.lbxAsker.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbxAsker.Name = "lbxAsker";
            this.lbxAsker.Size = new System.Drawing.Size(193, 212);
            this.lbxAsker.TabIndex = 0;
            // 
            // txbAsker
            // 
            this.txbAsker.Location = new System.Drawing.Point(16, 260);
            this.txbAsker.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txbAsker.Name = "txbAsker";
            this.txbAsker.Size = new System.Drawing.Size(193, 22);
            this.txbAsker.TabIndex = 1;
            // 
            // AskerEkle
            // 
            this.AskerEkle.Location = new System.Drawing.Point(16, 305);
            this.AskerEkle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AskerEkle.Name = "AskerEkle";
            this.AskerEkle.Size = new System.Drawing.Size(195, 28);
            this.AskerEkle.TabIndex = 2;
            this.AskerEkle.Text = "Kişi Ekle";
            this.AskerEkle.UseVisualStyleBackColor = true;
            this.AskerEkle.Click += new System.EventHandler(this.btnAskerEkle_Click);
            // 
            // btnBolgeEkle
            // 
            this.btnBolgeEkle.Location = new System.Drawing.Point(243, 305);
            this.btnBolgeEkle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBolgeEkle.Name = "btnBolgeEkle";
            this.btnBolgeEkle.Size = new System.Drawing.Size(195, 28);
            this.btnBolgeEkle.TabIndex = 5;
            this.btnBolgeEkle.Text = "Bölge Ekle";
            this.btnBolgeEkle.UseVisualStyleBackColor = true;
            this.btnBolgeEkle.Click += new System.EventHandler(this.btnBolgeEkle_Click);
            // 
            // txbBolge
            // 
            this.txbBolge.Location = new System.Drawing.Point(243, 260);
            this.txbBolge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txbBolge.Name = "txbBolge";
            this.txbBolge.Size = new System.Drawing.Size(193, 22);
            this.txbBolge.TabIndex = 4;
            // 
            // lbxBolge
            // 
            this.lbxBolge.FormattingEnabled = true;
            this.lbxBolge.ItemHeight = 16;
            this.lbxBolge.Location = new System.Drawing.Point(243, 39);
            this.lbxBolge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbxBolge.Name = "lbxBolge";
            this.lbxBolge.Size = new System.Drawing.Size(193, 212);
            this.lbxBolge.TabIndex = 3;
            // 
            // btnDagit
            // 
            this.btnDagit.Location = new System.Drawing.Point(16, 341);
            this.btnDagit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDagit.Name = "btnDagit";
            this.btnDagit.Size = new System.Drawing.Size(421, 28);
            this.btnDagit.TabIndex = 8;
            this.btnDagit.Text = "Dağıtım Yap";
            this.btnDagit.UseVisualStyleBackColor = true;
            this.btnDagit.Click += new System.EventHandler(this.btnDagit_Click);
            // 
            // lbxEslesme
            // 
            this.lbxEslesme.FormattingEnabled = true;
            this.lbxEslesme.ItemHeight = 16;
            this.lbxEslesme.Location = new System.Drawing.Point(465, 39);
            this.lbxEslesme.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbxEslesme.Name = "lbxEslesme";
            this.lbxEslesme.Size = new System.Drawing.Size(193, 212);
            this.lbxEslesme.TabIndex = 6;
            // 
            // lblKisi
            // 
            this.lblKisi.AutoSize = true;
            this.lblKisi.Location = new System.Drawing.Point(16, 11);
            this.lblKisi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKisi.Name = "lblKisi";
            this.lblKisi.Size = new System.Drawing.Size(46, 17);
            this.lblKisi.TabIndex = 9;
            this.lblKisi.Text = "Kişiler";
            // 
            // lblBolge
            // 
            this.lblBolge.AutoSize = true;
            this.lblBolge.Location = new System.Drawing.Point(239, 11);
            this.lblBolge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBolge.Name = "lblBolge";
            this.lblBolge.Size = new System.Drawing.Size(60, 17);
            this.lblBolge.TabIndex = 10;
            this.lblBolge.Text = "Bölgeler";
            // 
            // lblEslesme
            // 
            this.lblEslesme.AutoSize = true;
            this.lblEslesme.Location = new System.Drawing.Point(461, 11);
            this.lblEslesme.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEslesme.Name = "lblEslesme";
            this.lblEslesme.Size = new System.Drawing.Size(77, 17);
            this.lblEslesme.TabIndex = 11;
            this.lblEslesme.Text = "Eşleşmeler";
            // 
            // frmAsker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(801, 384);
            this.Controls.Add(this.lblEslesme);
            this.Controls.Add(this.lblBolge);
            this.Controls.Add(this.lblKisi);
            this.Controls.Add(this.btnDagit);
            this.Controls.Add(this.lbxEslesme);
            this.Controls.Add(this.btnBolgeEkle);
            this.Controls.Add(this.txbBolge);
            this.Controls.Add(this.lbxBolge);
            this.Controls.Add(this.AskerEkle);
            this.Controls.Add(this.txbAsker);
            this.Controls.Add(this.lbxAsker);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmAsker";
            this.Text = "ASKER DAĞITIM";
            this.Load += new System.EventHandler(this.frmAsker_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbxAsker;
        private System.Windows.Forms.TextBox txbAsker;
        private System.Windows.Forms.Button AskerEkle;
        private System.Windows.Forms.Button btnBolgeEkle;
        private System.Windows.Forms.TextBox txbBolge;
        private System.Windows.Forms.ListBox lbxBolge;
        private System.Windows.Forms.Button btnDagit;
        private System.Windows.Forms.ListBox lbxEslesme;
        private System.Windows.Forms.Label lblKisi;
        private System.Windows.Forms.Label lblBolge;
        private System.Windows.Forms.Label lblEslesme;
    }
}

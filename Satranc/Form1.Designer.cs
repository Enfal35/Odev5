namespace Satranc
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            pnlAlt = new Panel();
            pnlSol = new Panel();
            pnlTahta = new Panel();
            tmrZaman = new System.Windows.Forms.Timer(components);
            rbtnKale = new RadioButton();
            rbtnFil = new RadioButton();
            rbtnAt = new RadioButton();
            SuspendLayout();
            // 
            // pnlAlt
            // 
            pnlAlt.Location = new Point(100, 849);
            pnlAlt.Margin = new Padding(6, 8, 6, 8);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(850, 100);
            pnlAlt.TabIndex = 9;
            // 
            // pnlSol
            // 
            pnlSol.Location = new Point(0, 0);
            pnlSol.Margin = new Padding(6, 8, 6, 8);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(100, 850);
            pnlSol.TabIndex = 10;
            // 
            // pnlTahta
            // 
            pnlTahta.Location = new Point(100, 0);
            pnlTahta.Margin = new Padding(6, 8, 6, 8);
            pnlTahta.Name = "pnlTahta";
            pnlTahta.Size = new Size(850, 850);
            pnlTahta.TabIndex = 0;
            // 
            // tmrZaman
            // 
            tmrZaman.Tick += tmrZaman_Tick;
            // 
            // rbtnKale
            // 
            rbtnKale.AutoSize = true;
            rbtnKale.Image = Properties.Resources.kale;
            rbtnKale.Location = new Point(576, 974);
            rbtnKale.Margin = new Padding(6, 8, 6, 8);
            rbtnKale.Name = "rbtnKale";
            rbtnKale.Size = new Size(77, 50);
            rbtnKale.TabIndex = 14;
            rbtnKale.UseVisualStyleBackColor = true;
            // 
            // rbtnFil
            // 
            rbtnFil.AutoSize = true;
            rbtnFil.Image = Properties.Resources.fil;
            rbtnFil.Location = new Point(363, 974);
            rbtnFil.Margin = new Padding(6, 8, 6, 8);
            rbtnFil.Name = "rbtnFil";
            rbtnFil.Size = new Size(77, 50);
            rbtnFil.TabIndex = 13;
            rbtnFil.UseVisualStyleBackColor = true;
            // 
            // rbtnAt
            // 
            rbtnAt.AutoSize = true;
            rbtnAt.Checked = true;
            rbtnAt.Image = Properties.Resources.at1;
            rbtnAt.Location = new Point(149, 974);
            rbtnAt.Margin = new Padding(6, 8, 6, 8);
            rbtnAt.Name = "rbtnAt";
            rbtnAt.Size = new Size(77, 50);
            rbtnAt.TabIndex = 12;
            rbtnAt.TabStop = true;
            rbtnAt.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 1129);
            Controls.Add(rbtnKale);
            Controls.Add(rbtnFil);
            Controls.Add(rbtnAt);
            Controls.Add(pnlTahta);
            Controls.Add(pnlSol);
            Controls.Add(pnlAlt);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(6, 8, 6, 8);
            Name = "Form1";
            Text = "SATRANÇ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Panel pnlTahta;
        private System.Windows.Forms.Timer tmrZaman;
        private System.Windows.Forms.RadioButton rbtnAt;
        private System.Windows.Forms.RadioButton rbtnFil;
        private System.Windows.Forms.RadioButton rbtnKale;
    }
}

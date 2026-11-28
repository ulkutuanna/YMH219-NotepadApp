namespace NotepadApp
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstNotlar = new ListBox();
            label1 = new Label();
            txtBaslik = new TextBox();
            İçerik = new Label();
            rtbIcerik = new RichTextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(3, 9);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(470, 484);
            lstNotlar.TabIndex = 0;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(489, 9);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 1;
            label1.Text = "Başlık";
            label1.Click += label1_Click;
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(479, 41);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(525, 27);
            txtBaslik.TabIndex = 2;
            // 
            // İçerik
            // 
            İçerik.AutoSize = true;
            İçerik.Location = new Point(489, 92);
            İçerik.Name = "İçerik";
            İçerik.Size = new Size(44, 20);
            İçerik.TabIndex = 3;
            İçerik.Text = "İçerik";
            İçerik.Click += İçerik_Click_1;
            // 
            // rtbIcerik
            // 
            rtbIcerik.Location = new Point(489, 127);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(515, 120);
            rtbIcerik.TabIndex = 4;
            rtbIcerik.Text = "rtbIcerik";
            rtbIcerik.TextChanged += richTextBox1_TextChanged;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(502, 253);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 29);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(602, 253);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(94, 29);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(702, 253);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 29);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(811, 253);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(181, 29);
            btnDisaAktar.TabIndex = 8;
            btnDisaAktar.Text = ".txt Olarak Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(3, 508);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.TabIndex = 9;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 537);
            Controls.Add(lblDurum);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(rtbIcerik);
            Controls.Add(İçerik);
            Controls.Add(txtBaslik);
            Controls.Add(label1);
            Controls.Add(lstNotlar);
            Name = "Form1";
            Text = "Not Defteri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstNotlar;
        private Label label1;
        private TextBox txtBaslik;
        private Label İçerik;
        private RichTextBox rtbIcerik;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnDisaAktar;
        private Label lblDurum;
    }
}

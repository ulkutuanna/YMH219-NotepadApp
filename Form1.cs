namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();
        public Form1()
        {
            InitializeComponent();
        }

        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not n in notlar)
            {
                lstNotlar.Items.Add(n);
            }
        }

        private void rtbIcerik_Click(object sender, EventArgs e)
        {

        }

        private void İçerik_Click(object sender, EventArgs e)
        {

        }

        private void İçerik_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();


            if (baslik == "")
            {
                lblDurum.Text = "Başlık boş olamaz!";
                return;
            }

            Not yeniNot = new Not();
            yeniNot.Baslik = baslik;
            yeniNot.Icerik = rtbIcerik.Text;
            yeniNot.OlusturmaTarihi = DateTime.Now;
            yeniNot.DuzenlemeTarihi = DateTime.Now;

            notlar.Add(yeniNot);
            ListeyiYenile();

            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblDurum.Text = "Not eklendi.";
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                txtBaslik.Text = secili.Baslik;
                rtbIcerik.Text = secili.Icerik;
                lblDurum.Text = "Oluşturma: " + secili.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm")
                              + " | Düzenleme: " + secili.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

            if (lstNotlar.SelectedItem is not Not secili)
            {
                lblDurum.Text = "Önce listeden bir not seçmelisin!";
                return;
            }

            string baslik = txtBaslik.Text.Trim();

            if (baslik == "")
            {
                lblDurum.Text = "Başlık boş olamaz!";
                return;
            }

            int sira = lstNotlar.SelectedIndex;

            secili.Baslik = baslik;
            secili.Icerik = rtbIcerik.Text;
            secili.DuzenlemeTarihi = DateTime.Now;

            ListeyiYenile();
            lstNotlar.SelectedIndex = sira;
            lblDurum.Text = "Not güncellendi.";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not secili)
            {
                lblDurum.Text = "Önce listeden bir not seçmelisin!";
                return;
            }

            
            DialogResult cevap = MessageBox.Show(
                "\"" + secili.Baslik + "\" notu silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                notlar.Remove(secili);
                ListeyiYenile();
                txtBaslik.Clear();
                rtbIcerik.Clear();
                lblDurum.Text = "Not silindi.";
            }
        }
    }
}

using System.Text.Json;
using System.IO;
namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();

        private readonly string dosyaYolu = Path.Combine(AppContext.BaseDirectory, "notlar.json");
        public Form1()
        {
            InitializeComponent();
            NotlariYukle();
        }

        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not n in notlar)
            {
                lstNotlar.Items.Add(n);
            }
        }

        private void NotlariKaydet()
        {
            try
            {
                var ayar = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(notlar, ayar);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Kaydetme hatası: " + ex.Message;
            }
        }


        private void NotlariYukle()
        {
            if (!File.Exists(dosyaYolu))
            {
                lblDurum.Text = "Kayıtlı not dosyası bulunamadı, yeni dosya oluşturulacak.";
                return;
            }

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                List<Not>? yuklenen = JsonSerializer.Deserialize<List<Not>>(json);

                if (yuklenen != null)
                {
                    notlar = yuklenen;
                }

                ListeyiYenile();
                lblDurum.Text = notlar.Count + " not yüklendi.";
            }
            catch (JsonException)
            {
                lblDurum.Text = "Not dosyası bozuk! Boş listeyle başlanıyor.";
                notlar = new List<Not>();
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Yükleme hatası: " + ex.Message;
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
            NotlariKaydet();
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
            NotlariKaydet();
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
                NotlariKaydet();
                lblDurum.Text = "Not silindi.";
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
           
            if (lstNotlar.SelectedItem is not Not secili)
            {
                lblDurum.Text = "Önce listeden bir not seçmelisin!";
                return;
            }

            SaveFileDialog pencere = new SaveFileDialog();
            pencere.Filter = "Metin Dosyası (*.txt)|*.txt";
            pencere.Title = "Notu Dışa Aktar";
            pencere.FileName = secili.Baslik;

            if (pencere.ShowDialog() != DialogResult.OK)
            {
                return;   
            }

            try
            {
                string metin = secili.Baslik + Environment.NewLine
                             + "Oluşturma: " + secili.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm") + Environment.NewLine
                             + "Düzenleme: " + secili.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") + Environment.NewLine
                             + Environment.NewLine
                             + secili.Icerik;

                File.WriteAllText(pencere.FileName, metin);
                lblDurum.Text = "Not dışa aktarıldı: " + pencere.FileName;
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Dışa aktarma hatası: " + ex.Message;
            }
        }
    }
}

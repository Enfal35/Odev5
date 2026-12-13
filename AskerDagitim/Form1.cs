namespace AskerDagitim
{
    public partial class frmAsker : Form
    {
        public frmAsker()
        {
            InitializeComponent();
        }
        string[] kisi;
        string[] bolge;
        Random rnd = new Random();

        private void frmAsker_Load(object sender, EventArgs e)
        {
            listeDoldur();
        }

        private void listeDoldur()
        {
            kisi = new string[5] { "Hakan Ulagan", "Murat Haksal", "Tamer Þahiner", "Engin Ören", "Yalçýn Uzun" };
            lbxAsker.Items.AddRange(kisi);
            bolge = new string[3] { "Ankara", "Denizli", "Gaziantep" };
            lbxBolge.Items.AddRange(bolge);
        }

        private void btnAskerEkle_Click(object sender, EventArgs e)
        {
            listeyeEkle(kisi, txbAsker.Text);
            lbxAsker.Items.Add(txbAsker.Text);
            Array.Resize(ref kisi, kisi.Length + 1);
            kisi[kisi.Length - 1] = txbAsker.Text;
            txbAsker.Text = "";
        }

        private void btnBolgeEkle_Click(object sender, EventArgs e)
        {
            listeyeEkle(bolge, txbBolge.Text);
            lbxBolge.Items.Add(txbBolge.Text);
            Array.Resize(ref bolge, bolge.Length + 1);
            bolge[bolge.Length - 1] = txbBolge.Text;
            txbBolge.Text = "";
        }

        private void listeyeEkle(string[] gelen, string text)
        {
            gelen = new string[lbxAsker.Items.Count];
            for (int i = 0; i < lbxAsker.Items.Count; i++)
            {
                gelen[i] = lbxAsker.Items[i].ToString();
            }
        }

        private void btnDagit_Click(object sender, EventArgs e)
        {
            lbxEslesme.Items.Clear();
            string[] dagitilanKisi = new string[lbxAsker.Items.Count];
            string[] dagitilanBolge = new string[lbxBolge.Items.Count];
            Asker yeni;

            for (int i = 0; i < lbxAsker.Items.Count; i++)
            {
                dagitilanKisi[i] = lbxAsker.Items[i].ToString();
            }
            for (int i = 0; i < lbxBolge.Items.Count; i++)
            {
                dagitilanBolge[i] = lbxBolge.Items[i].ToString();
            }
            for (int i = 0; i < lbxAsker.Items.Count; i++)
            {
                yeni = new Asker();
                yeni.Ad = dagitilanKisi[rnd.Next(dagitilanKisi.Length)];
                yeni.Bolge = dagitilanBolge[rnd.Next(dagitilanBolge.Length)];
                lbxEslesme.Items.Add(yeni.ToString());
                dagitilanKisi = elemanSil(dagitilanKisi, yeni.Ad);
                dagitilanBolge = elemanSil(dagitilanBolge, yeni.Bolge);
                if (dagitilanBolge.Length == 0)
                {
                    dagitilanBolge = new string[lbxBolge.Items.Count];
                    for (int j = 0; j < lbxBolge.Items.Count; j++)
                    {
                        dagitilanBolge[j] = lbxBolge.Items[j].ToString();
                    }
                }
            }
        }

        private string[] elemanSil(string[] gelen, string deger)
        {
            for (int i = 0; i < gelen.Length; i++)
            {
                if (gelen[i].Equals(deger))
                {
                    gelen[i] = gelen[gelen.Length - 1];
                    Array.Resize(ref gelen, gelen.Length - 1); break;
                }
            }
            return gelen;
        }
    }
}

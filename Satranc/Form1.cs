namespace Satranc
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = new Size(500, 600);
            tahtaDoldur();
        }

        private void tahtaDoldur()
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Button yeni = new Button();
                    yeni.Name = (7 - i).ToString() + (j).ToString();
                    yeni.Size = new Size(50, 50);
                    yeni.Location = new Point(j * 50, i * 50);
                    if ((i % 2 == 0 && j % 2 == 1) || (i % 2 == 1 && j % 2 == 0)) yeni.BackColor = Color.Black;
                    else yeni.BackColor = Color.Gray;
                    yeni.Click += Yeni_Click;
                    pnlTahta.Controls.Add(yeni);
                }
            }
            for (int i = 0; i < 8; i++)
            {
                Button yeni = new Button();
                yeni.Size = new Size(50, 50);
                yeni.Location = new Point(0, i * 50);
                yeni.BackColor = Color.Red;
                yeni.Font = new Font("Microsoft Sans Serif", 16);
                yeni.ForeColor = Color.White;
                yeni.Text = (8 - i).ToString();
                pnlSol.Controls.Add(yeni);
            }
            int k = 0;
            for (char i = 'A'; i < 'I'; i++)
            {
                Button yeni = new Button();
                yeni.Size = new Size(50, 50);
                yeni.Location = new Point(k * 50, 0); k++;
                yeni.BackColor = Color.Red;
                yeni.Font = new Font("Microsoft Sans Serif", 16);
                yeni.ForeColor = Color.White;
                yeni.Text = (i).ToString();
                pnlAlt.Controls.Add(yeni);
            }
        }
        int say; Button tiklanan;
        private void Yeni_Click(object sender, EventArgs e)
        {
            tiklanan = sender as Button;

            if (rbtnAt.Checked) yerBul(tiklanan.Name, 0);
            else if (rbtnFil.Checked) yerBul(tiklanan.Name, 1);
            else yerBul(tiklanan.Name, 2);
            tmrZaman.Start(); say = 0;

        }
        Button[] goster;
        private void yerBul(string xy, int secim)
        {
            int x = int.Parse(xy.Substring(0, 1));
            int y = int.Parse(xy.Substring(1));
            goster = new Button[2]; int k, i = 0;
            if (secim == 0)
            {
                tiklanan.BackgroundImage = Image.FromFile("at1.jpg");
                foreach (Button item in pnlTahta.Controls)
                {
                    k = 0;
                    if (item.Name == (x - 2).ToString() + (y + 1).ToString()) k = 1;
                    if (item.Name == (x - 2).ToString() + (y - 1).ToString()) k = 1;
                    if (item.Name == (x - 1).ToString() + (y - 2).ToString()) k = 1;
                    if (item.Name == (x - 1).ToString() + (y + 2).ToString()) k = 1;
                    if (item.Name == (x + 1).ToString() + (y - 2).ToString()) k = 1;
                    if (item.Name == (x + 1).ToString() + (y + 2).ToString()) k = 1;
                    if (item.Name == (x + 2).ToString() + (y - 1).ToString()) k = 1;
                    if (item.Name == (x + 2).ToString() + (y + 1).ToString()) k = 1;
                    if (k == 1) { Array.Resize(ref goster, i + 1); goster[i] = item; i++; }
                }
            }
            else if (secim == 1)
            {
                tiklanan.BackgroundImage = Image.FromFile("fil.jpg");
                for (int t = 1; t < 8; t++)
                {
                    foreach (Button item in pnlTahta.Controls)
                    {
                        k = 0;
                        if (item.Name == (x - t).ToString() + (y - t).ToString()) k = 1;
                        if (item.Name == (x - t).ToString() + (y + t).ToString()) k = 1;
                        if (item.Name == (x + t).ToString() + (y - t).ToString()) k = 1;
                        if (item.Name == (x + t).ToString() + (y + t).ToString()) k = 1;
                        if (k == 1) { Array.Resize(ref goster, i + 1); goster[i] = item; i++; }
                    }
                }
            }
            else
            {
                tiklanan.BackgroundImage = Image.FromFile("kale.jpg");
                for (int t = 1; t < 8; t++)
                {
                    foreach (Button item in pnlTahta.Controls)
                    {
                        k = 0;
                        if (item.Name == (x).ToString() + (y - t).ToString()) k = 1;
                        if (item.Name == (x).ToString() + (y + t).ToString()) k = 1;
                        if (item.Name == (x - t).ToString() + (y).ToString()) k = 1;
                        if (item.Name == (x + t).ToString() + (y).ToString()) k = 1;
                        if (k == 1) { Array.Resize(ref goster, i + 1); goster[i] = item; i++; }
                    }
                }
            }
        }

        private void tmrZaman_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < goster.Length; i++)
            {
                goster[i].Visible = !goster[i].Visible;
            }
            say++;
            if (say == 10) { tmrZaman.Stop(); tiklanan.BackgroundImage = null; }
        }
    }

}

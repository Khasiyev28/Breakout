namespace Breakout
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            timer1.Interval = 10;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.DoubleBuffer, true);
        }

        private int OyunSahəsiEni;
        private int OyunSahəsiHündürlüyü;

        Random r = new Random();

        int speedY = 10, speedX = 6, score = 0;

        // DÜZƏLİŞ: Platforma sürəti 40-dan 50-yə qaldırıldı
        const int PLATFORM_SPEED = 50;


        private void Form1_Load(object sender, EventArgs e)
        {
            OyunSahəsiEni = this.ClientSize.Width;
            OyunSahəsiHündürlüyü = this.ClientSize.Height;

            ball.Location = new Point(r.Next(0, OyunSahəsiEni - ball.Width), 0);
            panel1.Location = new Point((OyunSahəsiEni / 2) - (panel1.Width / 2), OyunSahəsiHündürlüyü - 50);

            MessageBox.Show("Hazır olun! Oyun başlayır...", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ball.Top += speedY;
            ball.Left += speedX;

            // --- OYUN BİTDİ ---
            if (ball.Location.Y >= OyunSahəsiHündürlüyü)
            {
                timer1.Stop();

                MessageBox.Show($"Oyun bitdi! Yığdığınız xal: {score}", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult dr = MessageBox.Show("Yenidən oynamaq istəyirsiniz?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    score = 0;
                    speedY = 10;
                    speedX = 6;
                    ball.Location = new Point(r.Next(0, OyunSahəsiEni - ball.Width), 0);
                    panel1.Location = new Point((OyunSahəsiEni / 2) - (panel1.Width / 2), OyunSahəsiHündürlüyü - 50);
                    timer1.Start();
                }
                else
                {
                    this.Close();
                }
            }
            // --- TOPUN SƏRHƏD VƏ PLATFORMA YOXLANMASI ---
            else
            {
                // Platforma (panel1) ilə toqquşma
                if (ball.Bottom >= panel1.Top && ball.Left <= panel1.Right && ball.Right >= panel1.Left)
                {
                    ball.Top = panel1.Top - ball.Height;
                    speedY = -speedY;

                    speedY += (speedY > 0) ? 1 : -1;

                    score += 10;
                }

                // Yuxarı sərhədlə toqquşma
                if (ball.Top + speedY <= 0)
                {
                    ball.Top = 0;
                    speedY = -speedY;
                }

                // Sol və Sağ sərhədlə toqquşma (Dinamik En)
                if (ball.Left <= 0 || ball.Right >= OyunSahəsiEni)
                {
                    if (ball.Left <= 0)
                    {
                        ball.Left = 0;
                    }
                    else if (ball.Right >= OyunSahəsiEni)
                    {
                        ball.Left = OyunSahəsiEni - ball.Width;
                    }

                    speedX = -speedX;
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int platformSpeed = PLATFORM_SPEED; // İndi 50

            if (e.KeyCode == Keys.Left)
            {
                if (panel1.Location.X - platformSpeed < 0)
                {
                    panel1.Location = new Point(0, panel1.Location.Y);
                }
                else
                {
                    panel1.Left -= platformSpeed;
                }
            }
            else if (e.KeyCode == Keys.Right)
            {
                int maxRight = OyunSahəsiEni - panel1.Width;

                if (panel1.Location.X + platformSpeed > maxRight)
                {
                    panel1.Location = new Point(maxRight, panel1.Location.Y);
                }
                else
                {
                    panel1.Left += platformSpeed;
                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
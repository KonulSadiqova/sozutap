using System;
using System.Linq;
using System.Windows.Forms;

namespace sozutap
{
    public partial class Form1 : Form
    {
        private readonly string[] sozler = { "kitab", "alma", "masa", "qelem", "baki", "deniz" };
        private readonly Random rnd = new Random();

        private string gizliSoz = "";
        private char[] gorunenSoz = Array.Empty<char>();
        private int can = 3;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            button1.Click += button1_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            YeniOyunuBaslat();
        }

        private void YeniOyunuBaslat()
        {
            gizliSoz = sozler[rnd.Next(sozler.Length)].ToLower();
            gorunenSoz = Enumerable.Repeat('_', gizliSoz.Length).ToArray();
            can = 3;

            label3.Text = string.Join(" ", gorunenSoz);
            label2.Text = can.ToString();
            textBox1.Clear();
            textBox1.Enabled = true;
            button1.Enabled = true;
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string daxilEdilen = textBox1.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(daxilEdilen))
            {
                MessageBox.Show("Zəhmət olmasa bir hərf daxil edin.", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            char herf = daxilEdilen[0];
            bool tapildi = false;

            for (int i = 0; i < gizliSoz.Length; i++)
            {
                if (gizliSoz[i] == herf)
                {
                    gorunenSoz[i] = herf;
                    tapildi = true;
                }
            }

            if (tapildi)
            {
                label3.Text = string.Join(" ", gorunenSoz);

                if (!gorunenSoz.Contains('_'))
                {
                    MessageBox.Show($"Təbriklər! Sözü tapdınız: {gizliSoz}", "Qalibiyyət",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    YeniOyunuBaslat();
                    return;
                }
            }
            else
            {
                can--;
                label2.Text = can.ToString();

                if (can <= 0)
                {
                    label3.Text = string.Join(" ", gizliSoz.ToCharArray());
                    MessageBox.Show($"3 səhv etdiniz, uduzdunuz! Gizli söz: {gizliSoz}", "Oyun bitdi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    YeniOyunuBaslat();
                    return;
                }
            }

            textBox1.Clear();
            textBox1.Focus();
        }
    }
}
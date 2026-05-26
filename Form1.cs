using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace sudokuuOyunn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int gecenSaniye = 0;
        TextBox[,] kutular = new TextBox[9, 9];
        int[,] cozumDizisi = new int[9, 9];
        Random rnd = new Random();
        TextBox sonTiklananKutu = null;


        private void Form1_Load(object sender, EventArgs e)
        {
            int boyut = 45;
            for (int satir = 0; satir < 9; satir++)
            {
                for (int sutun = 0; sutun < 9; sutun++)
                {
                    TextBox txt = new TextBox();
                    txt.Width = boyut;
                    txt.Height = boyut;
                    txt.Multiline = true;        //görsel olarak bozulacak ve kutular yassılaşacaktır.
                    txt.TextAlign = HorizontalAlignment.Center;
                    txt.Font = new Font("Arial", 18, FontStyle.Bold);
                    txt.MaxLength = 1;
                    txt.Tag = "";

                    
                    txt.KeyPress += Txt_KeyPress;
                    txt.Enter += (s, ev) => { sonTiklananKutu = (TextBox)s; };// "En son hangi kutuya tıkladım?"
                    txt.TextChanged += Txt_TextChanged; 
                    
                    txt.Left = sutun * boyut;
                    txt.Top = satir * boyut;

                    if ((satir / 3 + sutun / 3) % 2 == 0)
                    txt.BackColor = Color.LightGray;

                    panel1.Controls.Add(txt);
                    kutular[satir, sutun] = txt;
                }
            }

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Çok Kolay", "Kolay", "Orta", "Zor", "Çok Zor" });
            comboBox1.SelectedIndex = 1;
        }
        private void Txt_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.ReadOnly || txt.Tag == null) return;//not sistemi için gerekli

            if (checkBox1.Checked)
            {
                //"Kutunun son karakterine bak, eğer bu bir rakamsa işleme devam et."
                if (txt.Text.Length > 0 && char.IsDigit(txt.Text[txt.Text.Length - 1]))  
                {
                    string sonGirilen = txt.Text[txt.Text.Length - 1].ToString();//en son rakamı yakalayıp metne çeviriyo.

                    if (!txt.Tag.ToString().Contains(sonGirilen))   //Her rakamın not listesinde sadece bir kez görünmesi
                    {
                        txt.Tag += sonGirilen + " ";
                    }
                                       
                    txt.TextChanged -= Txt_TextChanged;
                    txt.MaxLength = 9; 
                    txt.Text = txt.Tag.ToString(); 
                    txt.SelectionStart = txt.Text.Length; 
                    txt.TextChanged += Txt_TextChanged;
                }

                txt.Font = new Font("Arial", 8, FontStyle.Italic);
                txt.TextAlign = HorizontalAlignment.Left;
                txt.ForeColor = Color.Gray;
                return;
            }

           
            txt.Font = new Font("Arial", 18, FontStyle.Bold);
            txt.TextAlign = HorizontalAlignment.Center;
            txt.ForeColor = Color.Blue;


            int satir = -1, sutun = -1;
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    if (kutular[i, j] == txt) { satir = i; sutun = j; }

            string girilenSayi = txt.Text;
            bool cakismaVar = false;

           
            for (int j = 0; j < 9; j++)
            {
                if (j != sutun && kutular[satir, j].Text == girilenSayi)
                {
                    cakismaVar = true;
                    break;
                }
            }

           
            if (!cakismaVar)
            {
                for (int i = 0; i < 9; i++)
                {
                    if (i != satir && kutular[i, sutun].Text == girilenSayi)
                    {
                        cakismaVar = true;
                        break;
                    }
                }
            }

            
            if (!cakismaVar)
            {
                int blokSatir = (satir / 3) * 3;
                int blokSutun = (sutun / 3) * 3;
                for (int i = blokSatir; i < blokSatir + 3; i++)
                {
                    for (int j = blokSutun; j < blokSutun + 3; j++)
                    {
                        if ((i != satir || j != sutun) && kutular[i, j].Text == girilenSayi)
                        {
                            cakismaVar = true;
                            break;
                        }
                    }
                }
            }

            
            if (cakismaVar)
            {
                txt.BackColor = Color.LightPink; 
            }
            else
            {
                txt.BackColor = Color.LightGreen; 
            }
            
            bool oyunBittiMi = true;
            foreach (var kutu in kutular)
            {
              
                if (string.IsNullOrEmpty(kutu.Text) || kutu.BackColor != Color.LightGreen)
                {
                    oyunBittiMi = false;
                    break;
                }
            }

            if (oyunBittiMi)
            {
                timer1.Stop();
                MessageBox.Show("Tebrikler! Bulmacayı " + sure.Text + " sürede bitirdiniz!", "Oyun Tamamlandı");
            }
        }

    
        private void ResetKutuRengi(TextBox txt)
        {
            int r = -1, c = -1;
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    if (kutular[i, j] == txt) { r = i; c = j; }

            if ((r / 3 + c / 3) % 2 == 0) txt.BackColor = Color.LightGray;
            else txt.BackColor = Color.White;
        }
        private void Txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;

          
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true; //tuşa basılmamış gibi davran
                return;
            }

            if (checkBox1.Checked)
            {
                txt.MaxLength = 9;
            }
            else
            {
                txt.MaxLength = 1;
            }

        }
        private void SudokuMatrisiOlustur()
        {
            
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    cozumDizisi[i, j] = (i * 3 + i / 3 + j) % 9 + 1;
                }
            }
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {           
            SudokuMatrisiOlustur();

            int silinecekSayi = 0;
            switch (comboBox1.Text)
            {
                case "Çok Kolay": silinecekSayi = 20; break;
                case "Kolay": silinecekSayi = 35; break;
                case "Orta": silinecekSayi = 50; break;
                case "Zor": silinecekSayi = 60; break;
                case "Çok Zor": silinecekSayi = 75; break;
                default: silinecekSayi = 35; break;
            }

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    kutular[i, j].Text = cozumDizisi[i, j].ToString();
                    kutular[i, j].ReadOnly = true;
                    kutular[i, j].ForeColor = Color.Black;

                   
                    ResetKutuRengi(kutular[i, j]);
                }
            }

            int sayac = 0;
            while (sayac < silinecekSayi)
            {
                int r = rnd.Next(9);
                int c = rnd.Next(9);
                if (kutular[r, c].Text != "")
                {
                    kutular[r, c].Text = "";
                    kutular[r, c].ReadOnly = false; //yazı yazabilsin
                    kutular[r, c].ForeColor = Color.Blue;
                    sayac++;
                }
            }

            button2.Enabled = true;  //butonunu geri ve tıklanabilir hale getirir.
            SudokuMatrisiOlustur();                     
            timer1.Stop();   
            gecenSaniye = 0;
            sure.Text = "Süre: 00:00";
        }
        //private void button2_Click(object sender, EventArgs e)
        //{
        //  button2.Enabled = false; //butonu tıklanamaz hale getirir
        //  timer1.Start();

        // MessageBox.Show(comboBox1.Text + " seviyesinde oyun başladı. Başarılar!");

       // }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            gecenSaniye = 0;
            sure.Text = "Süre: 00:00";

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (kutular[i, j].ReadOnly == false)
                    {
                        kutular[i, j].Text = "";
                        
                        kutular[i, j].Tag = ""; 
                        ResetKutuRengi(kutular[i, j]);
                    }
                }
            }

             timer1.Start();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            if (sonTiklananKutu != null || sonTiklananKutu.BackColor == Color.LightGreen) 
            {
                int satir = -1, sutun = -1;
                
                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 9; j++)
                    {
                        if (kutular[i, j] == sonTiklananKutu)
                        {
                            satir = i;
                            sutun = j;
                            break;
                        }
                    }
                }

                
                if (satir != -1 && sutun != -1) //Bulduk
                {
                    sonTiklananKutu.Text = cozumDizisi[satir, sutun].ToString();
                   // sonTiklananKutu.Focus();
                }
            }
            else
            {
                MessageBox.Show("Lütfen ipucu almak istediğiniz boş bir kutuya tıklayın!", "İpucu");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (sonTiklananKutu != null) 
            {
                sonTiklananKutu.Text = "";                
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string yardimMetni =
        "1. TEMEL SUDOKU KURALLARI\n" +
        "Sudoku'da başarılı olmak için şu üç kuralı asla bozmamalısın:\n\n" +
        "• Satır Kuralı: Her yatay satırda, 1'den 9'a kadar olan rakamlar sadece bir kez kullanılmalıdır.\n" +
        "• Sütun Kuralı: Her dikey sütunda, 1'den 9'a kadar olan rakamlar sadece bir kez kullanılmalıdır.\n" +
        "• Blok (Kutu) Kuralı: Kalın çizgilerle ayrılmış 3x3'lük küçük karelerin her birinde, rakamlar sadece bir kez bulunmalıdır.\n\n" +
        "2. OYUNUN İŞLEYİŞİ\n" +
        "• Sabit Sayılar: Oyun başında gelen siyah rakamlar değiştirilemez, bulmacanın anahtarıdır.\n" +
        "• Mantık Yürütme: Tahmin yerine, 'Bu satırda hangi sayılar eksik?' gibi sorularla ilerlemelisin.\n\n" +
        "3. ÖZEL YARDIMCILAR\n" +
        "• Renk Bildirimleri: Çakışma varsa kutu PEMBE, kurala uygunsa YEŞİL olur.\n" +
        "• Not Modu: Emin değilsen bu modu açıp küçük notlar alabilirsin. Modu kapatınca notlar gizlenir ama silinmez.\n" +
        "• İpucu Butonu: Çok takıldığında bir hücrenin doğru cevabını görmek için kullanabilirsin.\n" +
        "• Süre: Ne kadar hızlı olduğunu ölçmek için harikadır!\n\n" +
        "Kısacası: Hiçbir rakam aynı satırda, sütunda veya blokta tekrar etmemeli. İyi eğlenceler!";
        MessageBox.Show(yardimMetni, "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false; //butonu tıklanamaz hale getirir
            timer1.Start();  

            MessageBox.Show(comboBox1.Text + " seviyesinde oyun başladı. Başarılar!");

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            gecenSaniye++;
            TimeSpan zaman = TimeSpan.FromSeconds(gecenSaniye);
            sure.Text = "Süre: " + zaman.ToString(@"mm\:ss");
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            foreach (var kutu in kutular)
            {
               
                if (kutu == null || kutu.ReadOnly || kutu.BackColor == Color.LightGreen) continue;

                kutu.TextChanged -= Txt_TextChanged; // Event'i geçici olarak durdur

                if (checkBox1.Checked)
                {            
                    kutu.MaxLength = 9;
                    // Eğer kutuda hali hazırda bir sayı varsa ve not değilse, onu temizlemeden notları göster
                    kutu.Text = kutu.Tag.ToString();

                    kutu.Font = new Font("Arial", 8, FontStyle.Italic);
                    kutu.TextAlign = HorizontalAlignment.Left;
                    kutu.ForeColor = Color.Gray;
                }
                else
                {
                    
                    kutu.MaxLength = 1;
                    kutu.Text = ""; 
                    kutu.Font = new Font("Arial", 18, FontStyle.Bold);
                    kutu.TextAlign = HorizontalAlignment.Center;
                    kutu.ForeColor = Color.Blue;
                    ResetKutuRengi(kutu);
                }

                kutu.TextChanged += Txt_TextChanged; 
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            
            DialogResult secim = MessageBox.Show("Tüm çözümü görmek istediğinize emin misiniz? Oyun sonlanacaktır.", "Çözümü Göster", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)
            {
                timer1.Stop(); 

                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 9; j++)
                    {
                        
                        kutular[i, j].Text = cozumDizisi[i, j].ToString();

                        
                        if (kutular[i, j].ReadOnly == false) 
                        {
                            kutular[i, j].ForeColor = Color.DarkGreen; 
                            kutular[i, j].BackColor = Color.LightYellow; 
                        }
                    }
                }

                MessageBox.Show("Bulmaca çözüldü! Yeni bir oyun için 'Yeni Oyun' butonuna basabilirsiniz.", "Bilgi");
            }
        }
    }
}

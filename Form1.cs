using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
//using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.VisualBasic;

namespace satış_uygulaması
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void toplamHesapla()
        {
            double toplam = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[4].Value != null)
                {
                    toplam += Convert.ToDouble(row.Cells[4].Value);
                }
            }
            label3.Text = "Toplam: " + toplam.ToString("0.00" + " TL");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Application.StartupPath + @"\Kitap.xlsx";
            string arananBarkod = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(arananBarkod))
            {
                MessageBox.Show("Barkod giriniz!");
                return;
            }

            double girilenAdet = 1;

            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                if (!double.TryParse(textBox2.Text, out girilenAdet) || girilenAdet <= 0)
                {
                    MessageBox.Show("Geçerli bir adet giriniz!");
                    return;
                }
            }

            // 🔎 Önce DataGridView içinde var mı kontrol et
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == arananBarkod)
                {
                    double mevcutAdet = Convert.ToInt32(row.Cells[2].Value);
                    double fiyat = Convert.ToDouble(row.Cells[3].Value);

                    double yeniAdet = mevcutAdet + girilenAdet;
                    double yeniTutar = yeniAdet * fiyat;

                    row.Cells[2].Value = yeniAdet;
                    row.Cells[4].Value = yeniTutar;

                    toplamHesapla();

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();

                    return; // bulundu, işlem tamam
                }
            }

            // ❗ Eğer DataGridView'de yoksa Excel'den bul
            using (var workbook = new XLWorkbook(dosyaYolu))
            {
                var sheet = workbook.Worksheet(1);
                var satirSayisi = sheet.LastRowUsed().RowNumber();

                for (int i = 2; i <= satirSayisi; i++)
                {
                    string barkod = sheet.Cell(i, 1).GetValue<string>();

                    if (barkod == arananBarkod)
                    {
                        string ad = sheet.Cell(i, 2).GetValue<string>();
                        double fiyat = sheet.Cell(i, 3).GetValue<double>();
                        double tutar = fiyat * girilenAdet;

                        dataGridView1.Rows.Add(barkod, ad, girilenAdet, fiyat, tutar);
                        toplamHesapla();

                        textBox1.Clear();
                        textBox2.Clear();
                        textBox1.Focus();

                        return;
                    }
                }
            }

            MessageBox.Show("Ürün bulunamadı!");
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz!");
                return;
            }
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            double mevcutAdet = Convert.ToDouble(selectedRow.Cells[2].Value);

            string giris = Interaction.InputBox("Kaç adet silinecek?", "adet sil", "1");
            if (string.IsNullOrWhiteSpace(giris))
                return;
            if (!double.TryParse(giris, out double silinecekAdet) || silinecekAdet <= 0)
            {
                MessageBox.Show("Geçerli bir adet giriniz!");
                return;
            }
            if (silinecekAdet >= mevcutAdet)
            {
                dataGridView1.Rows.Remove(selectedRow);
            }
            else
            {
                double yeniAdet = mevcutAdet - silinecekAdet;
                double fiyat = Convert.ToDouble(selectedRow.Cells[3].Value);
                double yeniTutar = yeniAdet * fiyat;
                selectedRow.Cells[2].Value = yeniAdet;
                selectedRow.Cells[4].Value = yeniTutar;

                toplamHesapla();

            }
            toplamHesapla();
        }

        private void satisButon_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0 || dataGridView1.Rows[0].Cells[0].Value == null)
            {
                MessageBox.Show("Satılacak ürün yok!");
                return;
            }
            DialogResult sonuc = MessageBox.Show("Satışı onaylıyormusnuz?", "Satış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                dataGridView1.Rows.Clear();

                label3.Text = "Toplam: 0.00 TL";
                MessageBox.Show("Satış tamamlandı!");
                textBox1.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 ekleCikarForm = new Form2();
            ekleCikarForm.ShowDialog();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 guncelleForm = new Form3();
            guncelleForm.ShowDialog();
        }
    }
}

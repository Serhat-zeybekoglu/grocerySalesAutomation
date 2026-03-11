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
using System.IO;

namespace satış_uygulaması
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            textBox1.KeyPress += textBox1_KeyPress;// barkod
            textBox3.KeyPress += textBox3_KeyPress;// fiyat
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
                return;

            if(e.KeyChar == ',')
            {
                if(textBox3.Text.Contains(","))
                {
                    e.Handled = true;
                }
                return;
            }
            e.Handled = true;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            String dosyaYolu = Application.StartupPath + @"\Kitap.xlsx";

            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show("Excel dosyası bulunamadı!");
                return;
            }
            if(string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }
            else{
                using (var workbook = new XLWorkbook(dosyaYolu))
                {
                    var worksheet = workbook.Worksheet(1);
                    int sonSatir = worksheet.LastRowUsed().RowNumber() + 1;

                    var rows = worksheet.RowsUsed().Skip(1); // başlık satırını geç
                    foreach (var row in rows)
                    {
                        if (row.Cell(1).GetString().Trim() == textBox1.Text.Trim())
                        {
                            MessageBox.Show("Bu barkod zaten mevcut!");
                            return;
                        }
                    }

                    worksheet.Cell(sonSatir, 1).Value = textBox1.Text;
                    worksheet.Cell(sonSatir, 2).Value = textBox2.Text;
                    worksheet.Cell(sonSatir, 3).Value = textBox3.Text;

                    workbook.Save();
                }
                MessageBox.Show("Ürün başarıyla eklendi!");

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            
                textBox1.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string barkod = textBox1.Text.Trim();
            string dosyaYolu = Application.StartupPath + @"\Kitap.xlsx";

            if (string.IsNullOrEmpty(barkod))
            {
                MessageBox.Show("Lütfen barkod girin.");
                return;
            }

            using (var workbook = new XLWorkbook(dosyaYolu))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RowsUsed().Skip(1); // başlık satırını geç

                bool bulundu = false;

                foreach (var row in rows)
                {
                    if (row.Cell(1).Value.ToString() == barkod) // 1. sütun barkod
                    {
                        row.Delete();
                        bulundu = true;
                        break;
                    }
                }

                if (bulundu)
                {
                    workbook.Save();
                    MessageBox.Show("Ürün silindi.");
                }
                else
                {
                    MessageBox.Show("Barkod bulunamadı.");
                }
            }

            textBox1.Clear();

            textBox1.Focus();
        }
    }
}

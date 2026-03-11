using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace satış_uygulaması
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Application.StartupPath + @"\Kitap.xlsx";

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Alanları doldurun.");
                return;
            }

            using (var workbook = new XLWorkbook(dosyaYolu))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RowsUsed().Skip(1);

                bool bulundu = false;

                foreach (var row in rows)
                {
                    if (row.Cell(1).GetString().Trim() == textBox1.Text.Trim())
                    {
                        row.Cell(3).Value = textBox2.Text;
                        bulundu = true;
                        break;
                    }
                }

                if (bulundu)
                {
                    workbook.Save();
                    MessageBox.Show("Fiyat güncellendi.");
                }
                else
                {
                    MessageBox.Show("Barkod bulunamadı.");
                }
            }

            textBox1.Clear();
            textBox2.Clear();

            textBox1.Focus();
        }
    }
}

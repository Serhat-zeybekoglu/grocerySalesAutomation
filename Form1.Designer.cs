namespace satış_uygulaması
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            label3 = new Label();
            button2 = new Button();
            satisButon = new Button();
            button3 = new Button();
            button4 = new Button();
            barkod = new DataGridViewTextBoxColumn();
            UrunAd = new DataGridViewTextBoxColumn();
            satısAd = new DataGridViewTextBoxColumn();
            satısFiyat = new DataGridViewTextBoxColumn();
            tutar = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(36, 20);
            label1.Name = "label1";
            label1.Size = new Size(137, 30);
            label1.TabIndex = 0;
            label1.Text = "ürün barkodu:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 15F);
            textBox1.Location = new Point(179, 20);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 34);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(55, 68);
            label2.Name = "label2";
            label2.Size = new Size(118, 30);
            label2.TabIndex = 2;
            label2.Text = "Ürün Adedi:";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 15F);
            textBox2.Location = new Point(179, 65);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(155, 34);
            textBox2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15F);
            button1.Location = new Point(36, 122);
            button1.Name = "button1";
            button1.Size = new Size(298, 37);
            button1.TabIndex = 4;
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 15F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 50;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { barkod, UrunAd, satısAd, satısFiyat, tutar });
            dataGridView1.Location = new Point(388, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(793, 416);
            dataGridView1.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(1049, 493);
            label3.Name = "label3";
            label3.Size = new Size(128, 30);
            label3.TabIndex = 6;
            label3.Text = "Toplam Tutar";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 15F);
            button2.Location = new Point(36, 165);
            button2.Name = "button2";
            button2.Size = new Size(298, 37);
            button2.TabIndex = 7;
            button2.Text = "Seçili Ürünü Sil";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // satisButon
            // 
            satisButon.Font = new Font("Segoe UI", 15F);
            satisButon.Location = new Point(36, 208);
            satisButon.Name = "satisButon";
            satisButon.Size = new Size(298, 35);
            satisButon.TabIndex = 9;
            satisButon.Text = "Satış";
            satisButon.UseVisualStyleBackColor = true;
            satisButon.Click += satisButon_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 15F);
            button3.Location = new Point(36, 393);
            button3.Name = "button3";
            button3.Size = new Size(298, 35);
            button3.TabIndex = 10;
            button3.Text = "Ürün ekle çıkar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 15F);
            button4.Location = new Point(36, 434);
            button4.Name = "button4";
            button4.Size = new Size(298, 35);
            button4.TabIndex = 11;
            button4.Text = "Ürün Güncelle";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // barkod
            // 
            barkod.HeaderText = "Barkod";
            barkod.Name = "barkod";
            barkod.ReadOnly = true;
            barkod.Width = 150;
            // 
            // UrunAd
            // 
            UrunAd.HeaderText = "Ürün adı";
            UrunAd.Name = "UrunAd";
            UrunAd.ReadOnly = true;
            UrunAd.Width = 150;
            // 
            // satısAd
            // 
            satısAd.HeaderText = "Satış Adedi";
            satısAd.Name = "satısAd";
            satısAd.ReadOnly = true;
            satısAd.Width = 150;
            // 
            // satısFiyat
            // 
            satısFiyat.HeaderText = "Satış fiyatı";
            satısFiyat.Name = "satısFiyat";
            satısFiyat.ReadOnly = true;
            satısFiyat.Width = 150;
            // 
            // tutar
            // 
            tutar.HeaderText = "Turar";
            tutar.Name = "tutar";
            tutar.ReadOnly = true;
            tutar.Width = 150;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 613);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(satisButon);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private Button button1;
        private DataGridView dataGridView1;
        private Label label3;
        private Button button2;
        private Button satisButon;
        private Button button3;
        private Button button4;
        private DataGridViewTextBoxColumn barkod;
        private DataGridViewTextBoxColumn UrunAd;
        private DataGridViewTextBoxColumn satısAd;
        private DataGridViewTextBoxColumn satısFiyat;
        private DataGridViewTextBoxColumn tutar;
    }
}

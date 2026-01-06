using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ürün_Stok_Takip_Sistemi
{
    public partial class Form1 : Form
    {
        List<Urun> urunListesi = new List<Urun>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            // Kutular boş mu kontrol eder
            if (txtUrunAd.Text == "" || txtAdet.Text == "" || txtFiyat.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            // Yeni ürün oluşturur
            Urun yeniUrun = new Urun();
            yeniUrun.Ad = txtUrunAd.Text;

            // Sayısal değerleri çevirerek alır
            yeniUrun.Adet = int.Parse(txtAdet.Text);
            yeniUrun.Fiyat = double.Parse(txtFiyat.Text);

            // Listeye ekler
            urunListesi.Add(yeniUrun);

            // Listeyi yeniler (Aşağıdaki metodu çağırıyoruz)
            Listele();

            // Kutuları temizler
            txtUrunAd.Clear();
            txtAdet.Clear();
            txtFiyat.Clear();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow != null)
            {
                // Seçili satırdaki ürünü bulup siler
                Urun secilen = (Urun)dgvUrunler.CurrentRow.DataBoundItem;
                urunListesi.Remove(secilen);
                Listele(); // Listeyi günceller
            }
            else
            {
                MessageBox.Show("Silinecek satırı seçiniz.");
            }
        }
        void Listele()
        {
            dgvUrunler.DataSource = null;
            dgvUrunler.DataSource = urunListesi;
        }
    }
    public class Urun
    {
        public string Ad { get; set; }
        public int Adet { get; set; }
        public double Fiyat { get; set; }
    }
    }

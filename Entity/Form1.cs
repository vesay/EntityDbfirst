using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.ComponentModel.Design.Serialization;

namespace Entity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DbOgrenciSinavEntities db = new DbOgrenciSinavEntities();
        private void BtnDersListesi_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-VRGQ55K\SQLEXPRESS;Initial Catalog=DbOgrenciSinav;Integrated Security=True");
            SqlCommand komut = new SqlCommand("Select * From TBLDERS", baglanti);
            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

      

        private void BtnOgrenciListele_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI.ToList();
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].Visible = false;
            dataGridView1.DataSource = db.TBLOGRENCI.ToList();
        }

        private void BtnNotListesi_Click(object sender, EventArgs e)
        {
            var query = from item in db.TBLNOTLAR
                        select new { item.NOTID, item.OGR, item.DERS, item.SINAV1, item.SINAV2, item.SINAV3, item.ORTALAMA, item.DURUM };
            dataGridView1.DataSource = query.ToList();

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TBLOGRENCI t = new TBLOGRENCI();
            t.OGRENCI = TxtAD.Text;
            t.SOYAD = TxtSoyad.Text;
            db.TBLOGRENCI.Add(t);
            db.SaveChanges();
            MessageBox.Show("Öğrenci Listeye Eklenmiştir. ");
        
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtOgrenciID.Text);
            var x = db.TBLOGRENCI.Find(id);
            db.TBLOGRENCI.Remove(x);
            db.SaveChanges();
            MessageBox.Show("Öğrenci Silinmiştir");
        }

        private void BtnGüncelle_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtOgrenciID.Text);
            var x = db.TBLOGRENCI.Find(id);
            x.OGRENCI = TxtAD.Text;
            x.SOYAD = TxtSoyad.Text;
            x.FOTOGRAF = txtFotoğraf.Text;
            db.SaveChanges();
            MessageBox.Show("Bilgiler Başarıyla Güncellendi");

        }

        private void BTNProsedür_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.NOTLISTELERI2();
        }

        private void BtnBul_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.TBLOGRENCI.Where(x => x.OGRENCI == TxtAD.Text | x.SOYAD == TxtSoyad.Text).ToList();
        }

      

        private void TxtAD_TextChanged(object sender, EventArgs e)
        {
            string aranan = TxtAD.Text;
            var degerler = from item in db.TBLOGRENCI
                           where item.OGRENCI.Contains(aranan)
                           select item;
            dataGridView1.DataSource = degerler.ToList();

        }

        private void BtnLinqEntity_Click(object sender, EventArgs e)
        {
            
            if (radioButton1.Checked == true)
            {
                // Asc - Ascending
                List<TBLOGRENCI> liste1 = db.TBLOGRENCI.OrderBy(p => p.OGRENCI).ToList();
                dataGridView1.DataSource = liste1;
            }
            if (radioButton2.Checked == true)
            {
                // DESC - Descending
                List<TBLOGRENCI> liste2 = db.TBLOGRENCI.OrderByDescending(p => p.OGRENCI).ToList();
                dataGridView1.DataSource = liste2;
            }
            if (radioButton3.Checked == true)
            {
                List<TBLOGRENCI> liste3 = db.TBLOGRENCI.OrderBy(p => p.OGRENCI).Take(3).ToList();
                dataGridView1.DataSource = liste3;
            }
            if (radioButton4.Checked == true)
            {
                List<TBLOGRENCI> liste4 = db.TBLOGRENCI.Where(p => p.ID == 5).ToList();
                dataGridView1.DataSource = liste4;
            }
            if (radioButton5.Checked == true)
            {
                List<TBLOGRENCI> liste5 = db.TBLOGRENCI.Where(p => p.OGRENCI.StartsWith("a")).ToList();
                dataGridView1.DataSource = liste5;
            }
            if (radioButton6.Checked == true)
            {
                List<TBLOGRENCI> liste6 = db.TBLOGRENCI.Where(p => p.OGRENCI.EndsWith("a")).ToList();
                dataGridView1.DataSource = liste6;
            }
            if (radioButton7.Checked == true)
            {
                bool deger = db.TBL_KULUPLER.Any();
                MessageBox.Show(deger.ToString(), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (radioButton8.Checked == true)
            {
                int toplam = db.TBLOGRENCI.Count();
                MessageBox.Show(toplam.ToString(), "Toplam Öğrenci Sayısı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (radioButton9.Checked == true)
            {
                var toplam = db.TBLNOTLAR.Sum(p => p.SINAV1);
                MessageBox.Show("1.Sınavların Toplamı: " + toplam.ToString());
            }
            if (radioButton10.Checked == true)
            {
                var ortalama = db.TBLNOTLAR.Average(p => p.SINAV1);
                MessageBox.Show("1.Sınavların Ortalaması: " + ortalama.ToString());
            }
            if (radioButton11.Checked == true)
            {
                var enyuksek = db.TBLNOTLAR.Max(p => p.SINAV1);
                MessageBox.Show("1.Sınavın En Yüksek Notu: " + enyuksek);
            }
            if (radioButton12.Checked == true)
            {
                var endusuk = db.TBLNOTLAR.Min(p => p.SINAV1);
                MessageBox.Show("1.Sınavın En Düşük Notu: " + endusuk);
            }
            if (radioButton13.Checked == true)
            {
                var enyuksekisim = db.TBLNOTLAR.Max(p => p.SINAV1);
                dataGridView1.DataSource = db.NOTLISTELERI2().Where(p => p.SINAV1 == enyuksekisim).ToList();
               
            }




        }

        private void BTNjoin_Click(object sender, EventArgs e)
        {
            var sorgu = from s1 in db.TBLNOTLAR
                        join s2 in db.TBLOGRENCI
                        on s1.OGR equals s2.ID
                        join s3 in db.TBLDERS
                        on s1.DERS equals s3.DERSID

                        select new
                        {
                            OGRENCI = s2.OGRENCI + " " + s2.SOYAD,
                            DERS = s3.DERSAD,
                            SINAV1 = s1.SINAV1,
                            SINAV2 = s1.SINAV2,
                            SINAV3 = s1.SINAV3,
                            ORTALAMA = s1.ORTALAMA


                        };
            dataGridView1.DataSource = sorgu.ToList();

        }
    }
}

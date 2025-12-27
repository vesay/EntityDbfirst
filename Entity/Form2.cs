using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Entity
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }



        DbOgrenciSinavEntities db = new DbOgrenciSinavEntities();
        private void BTNlinq_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                var degerler = db.TBLNOTLAR.Where(x => x.SINAV1 < 50);
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton2.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Where(x => x.OGRENCI == "ali");
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton3.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Where(x => x.OGRENCI == textBox1.Text || x.SOYAD == textBox1.Text);
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton4.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Select(x => new { soyadı = x.SOYAD });
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton5.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Select(x =>
                new
                {
                    Ad = x.OGRENCI.ToUpper(),
                    Soyadı = x.SOYAD.ToLower()
                });
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton6.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Select(x =>
                new
                {
                    Ad = x.OGRENCI.ToUpper(),
                    Soyadı = x.SOYAD.ToLower()
                }).Where(x => x.Ad != "Ali");
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton7.Checked == true)
            {
                var degerler = db.TBLNOTLAR.Select(x =>
                new
                {
                    Ad = x.OGR,
                    Ortalama = x.ORTALAMA,
                    Durumu = x.DURUM == true ? "Geçti" : "Kaldı"
                });
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton8.Checked == true)
            {
                var degerler = db.TBLNOTLAR.SelectMany(x => db.TBLOGRENCI.Where(y => y.ID == x.OGR), (x, y) => new
                {
                    y.OGRENCI,
                    x.ORTALAMA
                });
                dataGridView1.DataSource = degerler.ToList();
            }
            if (radioButton9.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.ID).Take(3);
                dataGridView1.DataSource = degerler.ToList();
                    
            }
            if (radioButton10.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderByDescending(x => x.ID).Take(3);
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton11.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.OGRENCI);
                dataGridView1.DataSource = degerler.ToList();

            }
            if (radioButton12.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.ID).Skip(5);
                dataGridView1.DataSource = degerler.ToList();

            }

        }
    }
}

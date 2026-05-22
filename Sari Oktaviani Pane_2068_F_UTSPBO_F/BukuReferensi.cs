using SariOktavianiPane_2068_F_UTSPBO_F;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sari_Oktaviani_Pane_2068_F_UTSPBO_F
{
    class BukuReferensi : PinjamBuku
    {
        public double biayaPerHari { get; set; }
        public int JumlahBuku { get; set; }
        public int lamaHari { get; set; }
        public double biayaAsuransi { get; set; }
        public BukuReferensi(string namaAnggota, int idAnggota, string judulBuku, double harga, int jumlah, int lamahari,
            double Asuransi) : base(namaAnggota, idAnggota, judulBuku)
        {
            biayaPerHari = harga;
            JumlahBuku = jumlah;
            lamaHari = lamahari;
            biayaAsuransi = Asuransi;
        }
        public override double hitungBiayaPinjam()
        {
            return (lamaHari * biayaPerHari) + biayaAsuransi;
        }
    }

}

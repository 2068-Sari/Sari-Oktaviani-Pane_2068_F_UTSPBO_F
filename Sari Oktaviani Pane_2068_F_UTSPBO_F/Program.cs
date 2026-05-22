using Sari_Oktaviani_Pane_2068_F_UTSPBO_F;
using SariOktavianiPane_2068_F_UTSPBO_F;
using System;

namespace SariOktavianiPane_2068_F_UTSPBO_F
{
    class Program
    {
        static void Main(string[] args)
        {
            BukuReferensi buku = new BukuReferensi("Joko", 102, "Ensiklopedia", 8000.0, 3, 5, 10000);

            buku.tampilkanInfo();

            RiwayatPinjam riwayat = new RiwayatPinjam();

            riwayat.TambahRiwayat(new RiwayatPinjam
            {
                JenisBuku = "Referensi",
                lamaHari = 3,
                TanggalPinjam = new DateTime(2025, 10, 15)

            });
            riwayat.CetakRiwayat();

            Console.ReadKey();
        }
    }
    
}


//class Program
//{
//    static void Main(string[] args)
//    {
//        PinjamBuku pinjamanJoko = new BukuReferensi("Joko", "A102", "Ensiklopedia", 8000, 10000);
//        RiwayatPinjam riwayat1 = new RiwayatPinjam("Referensi", 5, "15-10-2025", pinjamanJoko);

//        RiwayatPinjam.TambahPinjam(riwayat1);
//        RiwayatPinjam.CetakRiwayat();

//        Console.ReadLine();
//    }
//}
//}

        


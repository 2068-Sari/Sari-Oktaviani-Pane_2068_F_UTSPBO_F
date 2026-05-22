namespace SariOktavianiPane_2068_F_UTSPBO_F
{
    abstract class PinjamBuku
    {
        private string namaAnggota;
        private int idAnggota;
        private string judulBuku;

        public string NamaAnggota
        {
            get { return NamaAnggota; }
            set { NamaAnggota = value; }
        }

        public string IdAnggota
        {
            get { return IdAnggota; }
            set { IdAnggota = value; }
        }
        public string JudulBuku
        {
            get { return JudulBuku; }
            set { JudulBuku = value; }
        }


        public PinjamBuku(string namaAnggota, int idAnggota, string judulBuku)
        {
            string NamaAnggota = namaAnggota;
            int IdAnggota = idAnggota;
            string JudulBuku = judulBuku;

        }

        public abstract double hitungBiayaPinjam();

        public virtual void tampilkanInfo()
        {
            Console.WriteLine("Anggota: " + namaAnggota + " | ID: " + idAnggota +
                " | Buku: " + judulBuku);
        }
        public void totalBiayaPinjam()
        {
            Console.WriteLine("Total: Rp " + hitungBiayaPinjam());
        }
    }
}
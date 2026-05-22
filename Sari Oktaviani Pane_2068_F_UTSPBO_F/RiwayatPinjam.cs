using System;
using System.Collections.Generic;
using System.Text;

namespace Sari_Oktaviani_Pane_2068_F_UTSPBO_F
{
      class RiwayatPinjam
        {
            public string JenisBuku { get; set; } = "";
            public int lamaHari { get; set; }
            public DateTime TanggalPinjam { get; set; }

            private List<RiwayatPinjam> daftar =
                new List<RiwayatPinjam>();

            public void TambahRiwayat(RiwayatPinjam data)
            {
                daftar.Add(data);
            }

            public void CetakRiwayat()
            {
                int no = 1;

                foreach (var item in daftar)
                {
                    Console.WriteLine(no + ". " + item.JenisBuku + " | " + item.JenisBuku + " buku | " +
                        item.TanggalPinjam.ToString("dd-MM-yyyy")); no++;
                }
            }
        }
    }

    
//REMEDI PBO TIPE SOAL C
//REEVALINA ASIYAH NABILLA
//252410101047
//KELAS B

using System;
using System.Collections.Generic;

namespace OOPCinema
{
    abstract class TiketBioskop
    {
        private string namaPenonton;
        private string idBooking;
        private string judulFilm;

        public TiketBioskop(string namaPenonton, string idBooking, string judulFilm)
        {
            this.namaPenonton = namaPenonton;
            this.idBooking = idBooking;
            this.judulFilm = judulFilm;
        }

        public string NamaPenonton
        {
            get { return namaPenonton; }
            set { namaPenonton = value; }
        }

        public string IdBooking
        {
            get { return idBooking; }
            set { idBooking = value; }
        }

        public string JudulFilm
        {
            get { return judulFilm; }
            set { judulFilm = value; }
        }

        public void TampilInfo()
        {
            Console.WriteLine($"Nama: {namaPenonton} | ID: {idBooking} | Film: {judulFilm}");
        }

        public abstract int HitungTotalHarga(int jumlahTiket);
    }

    class TiketReguler : TiketBioskop
    {
        private int hargaTiket;

        public TiketReguler(string namaPenonton, string idBooking, string judulFilm, int hargaTiket)
            : base(namaPenonton, idBooking, judulFilm)
        {
            this.hargaTiket = hargaTiket;
        }

        public int HargaTiket
        {
            get { return hargaTiket; }
            set { hargaTiket = value; }
        }

        
        public override int HitungTotalHarga(int jumlahTiket)
        {
            return jumlahTiket * hargaTiket;
        }
    }

    class TiketPremiere : TiketBioskop
    {
        private int hargaTiket;
        private int biayaLounge;

        public TiketPremiere(string namaPenonton, string idBooking, string judulFilm, int hargaTiket, int biayaLounge)
            : base(namaPenonton, idBooking, judulFilm)
        {
            this.hargaTiket = hargaTiket;
            this.biayaLounge = biayaLounge;
        }

        public int HargaTiket
        {
            get { return hargaTiket; }
            set { hargaTiket = value; }
        }

        public int BiayaLounge
        {
            get { return biayaLounge; }
            set { biayaLounge = value; }
        }

        public override int HitungTotalHarga(int jumlahTiket)
        {
            return (jumlahTiket * hargaTiket) + biayaLounge;
        }
    }

    class RiwayatNonton
    {
        private class Entri
        {
            public TiketBioskop Tiket;
            public string JenisStudio;
            public int JumlahTiket;
            public string TanggalNonton;
        }

        private List<Entri> daftar = new List<Entri>();

        public void TambahRiwayat(TiketBioskop tiket, string jenisStudio, int jumlahTiket, string tanggalNonton)
        {
            daftar.Add(new Entri
            {
                Tiket = tiket,
                JenisStudio = jenisStudio,
                JumlahTiket = jumlahTiket,
                TanggalNonton = tanggalNonton
            });
        }

        public void CetakRiwayat()
        {
            int nomor = 1;
            foreach (var e in daftar)
            {
                Console.WriteLine($"{nomor}. {e.JenisStudio} | {e.JumlahTiket} tiket | {e.TanggalNonton}");
                nomor++;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TiketBioskop tiket = new TiketPremiere("Andi", "BKS02", "Spider-Man", 75000, 25000);
            int jumlahTiket = 3;

            tiket.TampilInfo();
            Console.WriteLine($"Total: Rp {tiket.HitungTotalHarga(jumlahTiket)}");

            RiwayatNonton riwayat = new RiwayatNonton();
            riwayat.TambahRiwayat(tiket, "Premiere", jumlahTiket, "12-10-2025");
            riwayat.CetakRiwayat();
        }
    }
}
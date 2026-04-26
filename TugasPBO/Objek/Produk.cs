using System;

namespace TugasPBO.Objek
{
    //PRODUK(MAIN)
    public class Produk
    {
        public string Nama { get; set; }
        public double Harga { get; set; }

        public Produk(string nama, double harga)
        {
            Nama = nama;
            Harga = harga;
        }

        public virtual string InfoProduk()
        {
            return $"Nama: {Nama}\nHarga: {Harga}";
        }

        public virtual void Kategori()
        {
            Console.WriteLine("Kategori: Produk Umum");
        }
    }

    //ELEKTRONIK
    public class Elektronik : Produk
    {
        public int Garansi { get; set; }

        public Elektronik(string nama, double harga, int garansi)
            : base(nama, harga)
        {
            Garansi = garansi;
        }

        public void CekGaransi()
        {
            Console.WriteLine($"Garansi: {Garansi} tahun");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Elektronik");
        }
    }

    public class Laptop : Elektronik
    {
        public Laptop(string nama, double harga, int garansi)
            : base(nama, harga, garansi) { }

        public void InstallSoftware()
        {
            Console.WriteLine("Install software di Laptop");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Elektronik - Laptop");
        }
    }

    public class HP : Elektronik
    {
        public HP(string nama, double harga, int garansi)
            : base(nama, harga, garansi) { }

        public void Telepon()
        {
            Console.WriteLine("Melakukan panggilan...");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Elektronik - HP");
        }
    }

    //MAKANAN
    public class Makanan : Produk
    {
        public DateTime TanggalKadaluarsa { get; set; }

        public Makanan(string nama, double harga, DateTime tanggal)
            : base(nama, harga)
        {
            TanggalKadaluarsa = tanggal;
        }

        public void CekKadaluarsa()
        {
            if (DateTime.Now > TanggalKadaluarsa)
                Console.WriteLine("Produk sudah kadaluarsa");
            else
                Console.WriteLine("Produk masih layak");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Makanan");
        }
    }

    public class Snack : Makanan
    {
        public Snack(string nama, double harga, DateTime tanggal)
            : base(nama, harga, tanggal) { }

        public void Makan()
        {
            Console.WriteLine("Snack dimakan");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Makanan - Snack");
        }
    }

    public class Minuman : Makanan
    {
        public Minuman(string nama, double harga, DateTime tanggal)
            : base(nama, harga, tanggal) { }

        public void Dinginkan()
        {
            Console.WriteLine("Minuman didinginkan");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori: Makanan - Minuman");
        }
    }
}
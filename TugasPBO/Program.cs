using System;
using System.Collections;
using TugasPBO.Objek;
using TugasPBO.Subjek;

namespace TugasPBO
{
    internal class MainProgram
    {
        static void Main(string[] args)
        {
            //CREATE TOKO 
            Toko toko = new Toko();
            //CREATE OBJEK 
            Laptop laptop = new Laptop("Asus ROG", 15000000, 2);
            HP hp = new HP("Samsung", 5000000, 1);
            Snack snack = new Snack("Chitato", 10000, DateTime.Now.AddDays(5));
            Minuman minuman = new Minuman("Teh Botol", 8000, DateTime.Now.AddDays(3));
            //UPDATE TO TOKO 
            toko.TambahProduk(laptop);
            toko.TambahProduk(hp);
            toko.TambahProduk(snack);
            toko.TambahProduk(minuman);
            //READ PRODUK 
            Console.WriteLine("-> DAFTAR PRODUK");
            toko.DaftarProduk();

            //POLYMORPHISM 
            Console.WriteLine("-> POLYMORPHISM");
            Produk p = new HP("iPhone", 12000000, 1);
            p.Kategori();
            //METHOD KHUSUS 
            Console.WriteLine("\n-> METHOD KHUSUS");
            laptop.InstallSoftware();
            hp.Telepon();
            snack.Makan();
            minuman.Dinginkan();

            Console.WriteLine("\n-> JAWABAN SOAL 1–6");
            //SOAL 1
            Console.WriteLine("\n1. Method Kategori() pada Laptop dan Snack:");
            laptop.Kategori();
            snack.Kategori();
            Console.WriteLine("Penjelasan: Method di-override sehingga yang dipanggil adalah versi subclass.");
            //SOAL 2
            Console.WriteLine("\n2. Method InstallSoftware() pada Laptop:");
            laptop.InstallSoftware();
            Console.WriteLine("Penjelasan: Method ini hanya dimiliki oleh class Laptop.");
            //SOAL 3
            Console.WriteLine("\n3. Menampilkan informasi lengkap Laptop:");
            Console.WriteLine(laptop.InfoProduk());
            Console.WriteLine("Garansi: " + laptop.Garansi + " tahun");
            Console.WriteLine("Penjelasan: InfoProduk() + properti Garansi.");
            //SOAL 4
            Console.WriteLine("\n4. Method Dinginkan() pada Minuman:");
            minuman.Dinginkan();
            Console.WriteLine("Penjelasan: Method khusus milik class Minuman.");
            //SOAL 5
            Console.WriteLine("\n5. Polymorphism dengan tipe Produk:");
            Produk produkTest = new HP("iPhone", 12000000, 1);
            produkTest.Kategori();
            Console.WriteLine("Penjelasan: Walaupun bertipe Produk, object-nya HP.");
            //SOAL 6
            Console.WriteLine("\n6. Kesimpulan:");
            Console.WriteLine("Program menggunakan Inheritance, Encapsulation, Polymorphism, dan Overriding.");
            Console.ReadLine();
        }
    }
}
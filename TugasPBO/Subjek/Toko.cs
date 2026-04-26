using System;
using System.Collections.Generic;
using TugasPBO.Objek;

namespace TugasPBO.Subjek
{
    public class Toko
    {
        private List<Produk> daftarProduk = new List<Produk>();

        public void TambahProduk(Produk produk)
        {
            daftarProduk.Add(produk);
        }

        public void DaftarProduk()
        { 
            foreach (var p in daftarProduk)
            {
                Console.WriteLine(p.InfoProduk());
                p.Kategori();
                Console.WriteLine();
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace Projek_Pbo_Semester2.Projek_PboSql_Sem2
{
    internal class Produk
    { 
        public int id_produk { get; set; } 
        public string nama_produk { get; set; }
        public int harga { get; set; }
        
        public Produk(int id_produk, string nama_produk, int harga)
        {
            this.id_produk = id_produk;
            this.nama_produk = nama_produk;
            this.harga = harga;
        }

        public void TampilkanProduk()
        {
            
        }

    }
}

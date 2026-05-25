using System;
using System.Collections.Generic;
using System.Text;

namespace Projek_Pbo_Semester2.Projek_PboSql_Sem2
{
    class Kategori
    {
        public int id_kategori { get; set; }
        public string namaKategori { get; set; }

        public Kategori(int id_kategori, string namakategori) 
        {
            this.id_kategori = id_kategori;
            this.namaKategori = namakategori;
        }

        public void TampilKankategori()
        {
            Console.WriteLine($"ID Kategori: {id_kategori}, Kategori: {namaKategori}");
        }

        public virtual void Infokategori()
        {
            TampilKankategori();
        }
        public virtual string GetNamaKategori()
        {
            return "Kategori Umum";
        }
    }
}

using System;

namespace LatihanClassDanObject_25._11._6493
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Membuat objek mahasiswa dengan data asli kamu
            Mahasiswa saya = new Mahasiswa();
            saya.Nim = "25.11.6493";
            saya.Nama = "Sasmita Cinta Dj Gou";
            saya.Ipk = 3.95f;

            // Menampilkan hasil
            Console.WriteLine("--- Data Mahasiswa ---");
            saya.Registrasi();
            saya.IsiKrs();

            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}

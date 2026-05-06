using System;
using System.Collections.Generic;

// Kelas induk
class Kendaraan
{
    protected string nama;
    protected int kecepatan;

    public Kendaraan(string nama, int kecepatan)
    {
        this.nama = nama;
        this.kecepatan = kecepatan;
    }

    public virtual void Bergerak()
    {
        Console.WriteLine(nama + " sedang bergerak.");
    }

    public void InfoKendaraan()
    {
        Console.WriteLine("Nama: " + nama + ", Kecepatan: " + kecepatan);
    }
}

// Darat
class Darat : Kendaraan
{
    protected int jumlahRoda;

    public Darat(string nama, int kecepatan, int roda)
        : base(nama, kecepatan)
    {
        jumlahRoda = roda;
    }

    public void HitungRoda()
    {
        Console.WriteLine("Jumlah roda: " + jumlahRoda);
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " bergerak di jalan.");
    }
}

// Air
class Air : Kendaraan
{
    protected string jenisAir;

    public Air(string nama, int kecepatan, string jenis)
        : base(nama, kecepatan)
    {
        jenisAir = jenis;
    }

    public void CekKondisiAir()
    {
        Console.WriteLine("Jenis air: " + jenisAir);
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " bergerak di air.");
    }
}

// Mobil
class Mobil : Darat
{
    public Mobil(string nama, int kecepatan, int roda)
        : base(nama, kecepatan, roda) { }

    public void Klakson()
    {
        Console.WriteLine("Tin tin!");
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " melaju di jalan raya.");
    }
}

// Motor
class Motor : Darat
{
    public Motor(string nama, int kecepatan, int roda)
        : base(nama, kecepatan, roda) { }

    public void GasPol()
    {
        Console.WriteLine("Gas pol!");
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " melaju cepat.");
    }
}

// Kapal
class Kapal : Air
{
    public Kapal(string nama, int kecepatan, string jenis)
        : base(nama, kecepatan, jenis) { }

    public void Berlayar()
    {
        Console.WriteLine("Kapal sedang berlayar.");
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " berlayar di laut.");
    }
}

// Perahu
class Perahu : Air
{
    public Perahu(string nama, int kecepatan, string jenis)
        : base(nama, kecepatan, jenis) { }

    public void Dayung()
    {
        Console.WriteLine("Perahu didayung.");
    }

    public override void Bergerak()
    {
        Console.WriteLine(nama + " bergerak pelan di air.");
    }
}

// Garasi
class Garasi
{
    private List<Kendaraan> list = new List<Kendaraan>();

    public void TambahKendaraan(Kendaraan k)
    {
        list.Add(k);
    }

    public void DaftarKendaraan()
    {
        foreach (var k in list)
        {
            k.InfoKendaraan();
            k.Bergerak();
            Console.WriteLine();
        }
    }
}

// Main
class Program
{
    static void Main()
    {
        Garasi g = new Garasi();

        Kendaraan k1 = new Mobil("Civic", 130, 4);
        Kendaraan k2 = new Motor("Beat", 100, 2);
        Kendaraan k3 = new Kapal("Ferry", 60, "Laut");
        Kendaraan k4 = new Perahu("Sampan", 20, "Sungai");

        g.TambahKendaraan(k1);
        g.TambahKendaraan(k2);
        g.TambahKendaraan(k3);
        g.TambahKendaraan(k4);

        Console.WriteLine("== DATA ==");
        g.DaftarKendaraan();

        Console.WriteLine("== POLYMORPHISM ==");
        k1.Bergerak();
        k2.Bergerak();
        k3.Bergerak();
        k4.Bergerak();

        Console.WriteLine("== METHOD KHUSUS ==");
        ((Mobil)k1).Klakson();
        ((Motor)k2).GasPol();
        ((Kapal)k3).Berlayar();
        ((Perahu)k4).Dayung();

        ((Mobil)k1).HitungRoda();
        ((Kapal)k3).CekKondisiAir();
    }
}

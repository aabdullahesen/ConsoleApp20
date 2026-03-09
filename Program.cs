using System;
using System.Collections.Generic;

namespace AracKiralamaSistemi
{
    public interface IElektrikliArac
    {
        double BataryaKapasitesi { get; set; }
        double MaksimumMenzil { get; set; }

        void BataryaDurumunuGoster();
        double SarjSuresiHesapla();
    }
    public abstract class Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Yil { get; set; }
        public string Plaka { get; set; }
        public double GunlukKiraBedeli { get; set; }

        public Arac(string marka, string model, int yil, string plaka, double gunlukKiraBedeli)
        {
            Marka = marka;
            Model = model;
            Yil = yil;
            Plaka = plaka;
            GunlukKiraBedeli = gunlukKiraBedeli;
        }

        public abstract double KiraUcretiHesapla(int gun);
        public abstract void AracBilgileriniGoster();
        public abstract string AracTipiGetir();

        public virtual void GenelBilgi()
        {
            Console.WriteLine($"Marka: {Marka}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Yıl: {Yil}");
            Console.WriteLine($"Plaka: {Plaka}");
            Console.WriteLine($"Günlük Kira Bedeli: {GunlukKiraBedeli}");
        }
    }
    public class Araba : Arac
    {
        public int KapiSayisi { get; set; }
        public string VitesTipi { get; set; }

        public Araba(string marka, string model, int yil, string plaka, double gunlukKiraBedeli, int kapiSayisi, string vitesTipi)
            : base(marka, model, yil, plaka, gunlukKiraBedeli)
        {
            KapiSayisi = kapiSayisi;
            VitesTipi = vitesTipi;
        }

        public override double KiraUcretiHesapla(int gun)
        {
            return GunlukKiraBedeli * gun * 1.10;
        }

        public override void AracBilgileriniGoster()
        {
            Console.WriteLine("--CARSSS--");
            GenelBilgi();
            Console.WriteLine($"Kapı Sayısı: {KapiSayisi}");
            Console.WriteLine($"Vites Tipi: {VitesTipi}");
        }

        public override string AracTipiGetir()
        {
            return "Araba";
        }
    }
    public class ElektrikliAraba : Araba, IElektrikliArac
    {
        public double BataryaKapasitesi { get; set; }
        public double MaksimumMenzil { get; set; }

        public ElektrikliAraba(string marka, string model, int yil, string plaka, double gunlukKiraBedeli,
            int kapiSayisi, string vitesTipi, double bataryaKapasitesi, double maksimumMenzil)
            : base(marka, model, yil, plaka, gunlukKiraBedeli, kapiSayisi, vitesTipi)
        {
            BataryaKapasitesi = bataryaKapasitesi;
            MaksimumMenzil = maksimumMenzil;
        }

        public void BataryaDurumunuGoster()
        {
            Console.WriteLine($"Batarya Kapasitesi: {BataryaKapasitesi} kWh");
            Console.WriteLine($"Maksimum Menzil: {MaksimumMenzil} km");
        }

        public double SarjSuresiHesapla()
        {
            return BataryaKapasitesi / 10;
        }

        public override double KiraUcretiHesapla(int gun)
        {
            return GunlukKiraBedeli * gun * 0.95;
        }

        public override void AracBilgileriniGoster()
        {
            Console.WriteLine("ELEKTRİKLİ ARABA");
            GenelBilgi();
            Console.WriteLine($"Kapı Sayısı: {KapiSayisi}");
            Console.WriteLine($"Vites Tipi: {VitesTipi}");
            BataryaDurumunuGoster();
            Console.WriteLine($"Şarj Süresi: {SarjSuresiHesapla()} saat");
        }

        public override string AracTipiGetir()
        {
            return "Elektrikli Araba";
        }
    }
    public class Motosiklet : Arac
    {
        public int MotorHacmi { get; set; }
        public bool YanCantaVarMi { get; set; }

        public Motosiklet(string marka, string model, int yil, string plaka, double gunlukKiraBedeli,
            int motorHacmi, bool yanCantaVarMi)
            : base(marka, model, yil, plaka, gunlukKiraBedeli)
        {
            MotorHacmi = motorHacmi;
            YanCantaVarMi = yanCantaVarMi;
        }

        public override double KiraUcretiHesapla(int gun)
        {
            double ekstra = YanCantaVarMi ? 50 * gun : 0;
            return GunlukKiraBedeli * gun + ekstra;
        }

        public override void AracBilgileriniGoster()
        {
            Console.WriteLine("BİKE");
            GenelBilgi();
            Console.WriteLine($"Motor Hacmi: {MotorHacmi} cc");
            Console.WriteLine($"Yan Çanta Var mı: {(YanCantaVarMi ? "Evet" : "Hayır")}");
        }

        public override string AracTipiGetir()
        {
            return "Motosiklet";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Araba araba = new Araba("Toyota", "Corolla", 2022, "34ABDULLAH34340", 1000, 4, "Otomatik");

            ElektrikliAraba eAraba = new ElektrikliAraba(
                "Tesla", "Model 3", 2023, "34ABDULLAH3434", 1500, 4, "Otomatik", 75, 500);

            Motosiklet moto = new Motosiklet(
                "Yamaha", "R25", 2021, "34ABDULLAH34", 400, 250, true);

            List<Arac> araclar = new List<Arac>();
            araclar.Add(araba);
            araclar.Add(eAraba);
            araclar.Add(moto);

            foreach (Arac arac in araclar)
            {
                arac.AracBilgileriniGoster();
                Console.WriteLine($"Araç Tipi: {arac.AracTipiGetir()}");
                Console.WriteLine($"7 Günlük Kira Ücreti: {arac.KiraUcretiHesapla(7)} TL");
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
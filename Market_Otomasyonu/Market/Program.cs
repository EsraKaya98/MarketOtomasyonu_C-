using System;
using System.Collections.Generic;

namespace MarketSistemi
{
    class Urun
    {
        
       private double birimFiyat;
        private int stok;
        public string Ad { get; set; }
        public string Kategori { get; set; }

        public double BirimFiyat
        {
            get { return birimFiyat; }
            set
            {
                if (value < 0)
                    Console.WriteLine("Fiyat negatif olamaz!");
                else
                    birimFiyat = value;
            }
        }

        public int Stok
        {
            get { return stok; }
            set
            {
                if (value < 0)
                    stok = 0;
                else
                    stok = value;
            }
        }

        // Yapıcı metot
        public Urun(string ad, string kategori, double fiyat, int stok)
        {
            Ad = ad;
            Kategori = kategori;
            BirimFiyat = fiyat;
            Stok = stok;
        }

        // Ürün bilgisi görüntüleme
        public void BilgiYazdir()
        {
            Console.WriteLine($"Ad: {Ad}, Kategori: {Kategori}, Fiyat: {BirimFiyat} ₺, Stok: {Stok}");
        }
    }

    class Market
    {
        private List<Urun> urunler = new List<Urun>();
        private double toplamCiro = 0;

  
        public void UrunEkle(Urun u)
        {
            urunler.Add(u);
            Console.WriteLine($"{u.Ad} ürünü eklendi.\n");
        }

        // Ürün satışı (ref kullanımı)
        public void UrunSat(ref Urun u, int adet)
        {
            if (adet <= 0)
            {
                Console.WriteLine("Satış adedi 0 veya negatif olamaz!\n");
                return;
            }

            if (u.Stok >= adet)
            {
                u.Stok -= adet;
                double satisTutari = adet * u.BirimFiyat;
                toplamCiro += satisTutari;
                Console.WriteLine($"{adet} adet {u.Ad} satıldı. Satış tutarı: {satisTutari} ₺\n");
            }
            else
            {
                Console.WriteLine($"Yetersiz stok! {u.Ad} için mevcut stok: {u.Stok}\n");
            }
        }

        //  ciro hesaplama (out kullanımı)
        public void ToplamCiroHesapla(out double ciro)
        {
            ciro = toplamCiro;
        }

        // Ürün listeleme
        public void UrunleriListele()
        {
            Console.WriteLine("\n📦 Ürün Listesi:");
            foreach (var u in urunler)
            {
                u.BilgiYazdir();
            }
            Console.WriteLine();
        }

        // Ürün bulma (kolaylık için)
        public Urun UrunBul(string ad)
        {
            return urunler.Find(u => u.Ad.ToLower() == ad.ToLower());
        }
    }

    //PROGRAM SINIFI
    class Program
    {
        static void Main(string[] args)
        {
            Market market = new Market();

            // Örnek ürünler ekleniyor
            market.UrunEkle(new Urun("Elma", "Meyve", 10, 50));
            market.UrunEkle(new Urun("Süt", "İçecek", 25, 30));
            market.UrunEkle(new Urun("Ekmek", "Fırın", 5, 100));

            while (true)
            {
                Console.WriteLine("==== MARKET MENÜ ====");
                Console.WriteLine("1. Ürünleri Listele");
                Console.WriteLine("2. Ürün Sat");
                Console.WriteLine("3. Toplam Ciroyu Görüntüle");
                Console.WriteLine("4. Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();
                Console.WriteLine();

                if (secim == "1")
                {
                    market.UrunleriListele();
                }
                else if (secim == "2")
                {
                    Console.Write("Satılacak ürün adını giriniz: ");
                    string ad = Console.ReadLine();
                    Urun u = market.UrunBul(ad);

                    if (u != null)
                    {
                        Console.Write("Satılacak adet: ");
                        int adet;
                        if (int.TryParse(Console.ReadLine(), out adet))
                        {
                            market.UrunSat(ref u, adet);
                        }
                        else
                        {
                            Console.WriteLine("Hatalı giriş!\n");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ürün bulunamadı!\n");
                    }
                }
                else if (secim == "3")
                {
                    double ciro;
                    market.ToplamCiroHesapla(out ciro);
                    Console.WriteLine($"💰 Toplam Ciro: {ciro} ₺\n");
                }
                else if (secim == "4")
                {
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim!\n");
                }
            }
        }
    }
}

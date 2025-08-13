using System;

class Program
{
    static void Main()
    {
        int mevcutKat = 0;       // Asansörün bulunduğu kat
        int yolcuSayisi = 0;     // Asansördeki yolcu sayısı

        while (true)
        {
            Console.WriteLine($"\n📍 Mevcut kat: {mevcutKat} | 🚹 Yolcu sayısı: {yolcuSayisi}");
            Console.WriteLine("1- Kat değiştir");
            Console.WriteLine("2- Yolcu ekle");
            Console.WriteLine("3- Yolcu çıkar");
            Console.WriteLine("4- Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine() ?? ""; // null kontrolü

            switch (secim)
            {
                case "1":
                    KatDegistir(ref mevcutKat);
                    break;
                case "2":
                    YolcuEkle(ref yolcuSayisi);
                    break;
                case "3":
                    YolcuCikar(ref yolcuSayisi);
                    break;
                case "4":
                    Console.WriteLine("🚪 Programdan çıkılıyor...");
                    return; // programdan çıkar
                default:
                    Console.WriteLine("❌ Geçersiz seçim, tekrar deneyin.");
                    break;
            }
        }
    }

    static void KatDegistir(ref int mevcutKat)
    {
        Console.Write("Yeni kat numarasını girin: ");
        if (int.TryParse(Console.ReadLine(), out int yeniKat))
        {
            mevcutKat = yeniKat;
            Console.WriteLine($"✅ Asansör {mevcutKat}. kata taşındı.");
        }
        else
        {
            Console.WriteLine("❌ Geçersiz giriş! Lütfen sayı girin.");
        }
    }

    static void YolcuEkle(ref int yolcuSayisi)
    {
        yolcuSayisi++;
        Console.WriteLine($"✅ Yolcu eklendi. Şu anki yolcu sayısı: {yolcuSayisi}");
    }

    static void YolcuCikar(ref int yolcuSayisi)
    {
        if (yolcuSayisi > 0)
        {
            yolcuSayisi--;
            Console.WriteLine($"✅ Yolcu çıkarıldı. Kalan yolcu sayısı: {yolcuSayisi}");
        }
        else
        {
            Console.WriteLine("❌ Asansörde çıkarılacak yolcu yok.");
        }
    }
}

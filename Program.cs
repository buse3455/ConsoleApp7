using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Lütfen rastgele sayı üretmek için minimum değeri girin:");
            int min = int.Parse(Console.ReadLine());

            Console.WriteLine("Lütfen maksimum değeri girin:");
            int max = int.Parse(Console.ReadLine());

       
            int[] sayilar = SayiUret(min, max);

    
            Console.WriteLine("\nDizinin elemanları:");
            DiziYazdir(sayilar);


            int enBuyuk = EnBuyukDeger(sayilar);
            int enKucuk = EnKucukDeger(sayilar);

            Console.WriteLine($"\nEn büyük değer: {enBuyuk}");
            Console.WriteLine($"En küçük değer: {enKucuk}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Hata: Lütfen sadece sayı giriniz!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Bir hata oluştu: " + ex.Message);
        }
    }

    static int[] SayiUret(int min, int max)
    {
        Random rastgele = new Random();
        int[] dizi = new int[10];

        for (int i = 0; i < dizi.Length; i++)
        {
            dizi[i] = rastgele.Next(min, max + 1);
        }

        return dizi;
    }

    static void DiziYazdir(int[] dizi)
    {
        foreach (int sayi in dizi)
        {
            Console.Write(sayi + " ");
        }
        Console.WriteLine();
    }

    static int EnBuyukDeger(int[] dizi)
    {
        int enBuyuk = dizi[0];
        foreach (int sayi in dizi)
        {
            if (sayi > enBuyuk)
                enBuyuk = sayi;
        }
        return enBuyuk;
    }

    static int EnKucukDeger(int[] dizi)
    {
        int enKucuk = dizi[0];
        foreach (int sayi in dizi)
        {
            if (sayi < enKucuk)
                enKucuk = sayi;
        }
        return enKucuk;
    }
}
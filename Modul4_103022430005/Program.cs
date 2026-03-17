using System;
using System.Collections.Generic;

class program
{
    static void Main(string[] args)
    {
        KodePaket kp = new KodePaket();

        Console.Write("Masukkan nama paket: ");
        string nama = Console.ReadLine();

        Console.WriteLine("Kode Paket: " + kp.GetKodePaket(nama));
    
    }
}

class KodePaket
{
    private Dictionary<string, string> kodePaket = new Dictionary<string, string>()
    {
        {"Basic","P201"},
        {"Standard","P202"},
        {"Premium","P203"},
        {"Unlimited","P204"},
        {"Gaming","P205"},
        {"Streaming","P206"},
        {"Family","P207"},
        {"Business","P208"},
        {"Student","P209"},
        {"Traveler","P210"},
    };

    public string GetKodePaket(string nama)
    {
        if (kodePaket.ContainsKey(nama))
        {
            return kodePaket[nama];
        }
        else
        {
            return "Kode paket tidak ditemukan";
        }
    }
}

    
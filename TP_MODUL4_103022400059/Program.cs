using System;

public class KodePos
{
    public string GetKodePos(string kelurahan)
    {
        switch (kelurahan)
        {
            case "Batununggal": return "40266";
            case "Kujangsari": return "40287";
            case "Mengger": return "40267";
            case "Wates": return "40256";
            case "Cijaura": return "40287";
            case "Jatisari": return "40286";
            case "Margasari": return "40286";
            case "Sekejati": return "40286";
            case "Kebonwaru": return "40272";
            case "Maleer": return "40274";
            default: return "Kode pos tidak ditemukan";
        }
    }
}

class Program
{
    static void Main()
    {
        KodePos kodePos = new KodePos();

        Console.WriteLine(kodePos.GetKodePos("Wates"));

        DoorMachine pintu = new DoorMachine();

        pintu.BukaPintu();
        pintu.KunciPintu();

    }
}

public class DoorMachine
{
    private string state;

    public DoorMachine()
    {
        state = "Terkunci";
        Console.WriteLine("Pintu terkunci");
    }

    public void BukaPintu()
    {
        if (state == "Terkunci")
        {
            state = "Terbuka";
            Console.WriteLine("Pintu tidak terkunci");
        }
    }

    public void KunciPintu()
    {
        if (state == "Terbuka")
        {
            state = "Terkunci";
            Console.WriteLine("Pintu terkunci");
        }
    }
}
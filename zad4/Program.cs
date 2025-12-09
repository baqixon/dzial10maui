namespace zad4gibi;

using System;
class Pojazd
{
    public string Marka;
    public string model;
    public int RokProdukcji;
    public decimal CenaDobowa;

    public Pojazd(string mareczek, string modelka, int roczek, decimal doba)
    {
        Marka = mareczek;
        model = modelka;
        RokProdukcji = roczek;
        CenaDobowa = doba;
    }
    public void Wyswietlinformacje()
    {
        Console.WriteLine($"Marka: {Marka}");
        Console.WriteLine($"Model: {model} ");
        Console.WriteLine($"Rok produkcji: {RokProdukcji}");
        Console.WriteLine($"Cena za dobę:: {CenaDobowa}");
    }
    virtual public decimal ObliczKosztWypozyczenia(int liczbaDni)
    {
        return (decimal)CenaDobowa * liczbaDni;
    }
    public virtual void WyswietlInformacje()
    {
        Console.WriteLine($"Marka:{Marka} \nmodel:{model} \nrok produkcji:{RokProdukcji} \nCena za dobę:{CenaDobowa}");
    }


}
class Samochod : Pojazd
{
    public int LiczbaMiejsc;
    public Samochod(string mareczek, string modelka, int roczek, decimal doba, int liczbaM) : base(mareczek, modelka, roczek, doba)
    {
        LiczbaMiejsc = liczbaM;
    }
    override public decimal ObliczKosztWypozyczenia(int liczbaDni)
    {
        if (LiczbaMiejsc > 5)
        {
            return (decimal)CenaDobowa * liczbaDni + liczbaDni * 50;
        }
        else
        {
            return (decimal)CenaDobowa * (decimal)CenaDobowa;
        }
    }
    override public void WyswietlInformacje()
    {
        Console.WriteLine($"Marka:{Marka} \nmodel:{model} \nrok produkcji:{RokProdukcji} \nCena za dobę:{CenaDobowa} \nLiczba miejsc:{LiczbaMiejsc}");
    }

}
class Motocykl : Pojazd
{
    private int PojemnoscSilnika;
    public Motocykl(string mareczek, string modelka, int roczek, decimal doba, int Pojemnosc) : base(mareczek, modelka, roczek, doba)
    {
        PojemnoscSilnika = Pojemnosc;
    }
    override public void WyswietlInformacje()
    {
        Console.WriteLine($"Marka:{Marka} \nmodel:{model} \nrok produkcji:{RokProdukcji} \nCena za dobę:{CenaDobowa} \nPojemność silnika: {PojemnoscSilnika}");
    }
    override public decimal ObliczKosztWypozyczenia(int liczbaDni)
    {
        if (PojemnoscSilnika > 600)
        {
            return (decimal)CenaDobowa * liczbaDni + liczbaDni * 30;
        }
        else
        {
            return (decimal)CenaDobowa * liczbaDni;
        }
    }
}
class Rower : Pojazd
{
    string TypRoweru;
    public Rower(string mareczek, string modelka, int roczek, string rower) : base(mareczek, modelka, roczek, 20)
    {
        if (rower == "miejski" || rower == "gorski" || rower == "szosowy")
        {
            TypRoweru = rower;
        }
        else { throw new ArgumentException("nie ma takiego typu bo nie istnieje albo nie ma go w naszej bazie danych"); }

    }
    override public decimal ObliczKosztWypozyczenia(int liczbaDni)
    {

        return (decimal)CenaDobowa * liczbaDni;
    }
}
class Program
{
    static void Main(string[] args)
    {
        List<Pojazd> list = new List<Pojazd> {
            new Samochod("gruby","samochod",2000,5,7),
            new Samochod("chowaty","autko",2004,5,6),
            new Motocykl("szybki","gibi",2007,4.5m,600),
            new Motocykl("lider","papaj",2008,5.45m,670),
        };
        foreach (Pojazd i in list)
        {
            i.Wyswietlinformacje();
            Console.WriteLine("-----------------");
        }
        foreach (Pojazd i in list)
        {
            Console.WriteLine("wypożyczenie: " + i.Marka + " " + i.model + " będzie kosztować: " + i.ObliczKosztWypozyczenia(7) + " zł");
            Console.WriteLine(
                "     __________________ \n" +
                "    /|               /| \n" +
                "   / |              / |\n" +
                "  /  |             /  |\n" +
                " /   |            /   |\n" +
                "/____|___________/    |\n" +
                "|    |___________|____|\n" +
                "|   /            |   /\n" +
                "|  /             |  /\n" +
                "| /              | /\n" +
                "|/_______________|/\n");

        }
        decimal rachunek = 0;
        foreach (Pojazd i in list)
        {
            rachunek += i.ObliczKosztWypozyczenia(7);

        }
        Console.WriteLine("całkowity koszt wypożyczenia pojazdów wynosi: " + rachunek + " zł\n ________________________________");
        Rower rowerek = new Rower("szybki", "rower", 2025, "miejski");
        rowerek.Wyswietlinformacje();
        Console.WriteLine("wypożyczenie na 4 dni będzie kosztować " + rowerek.ObliczKosztWypozyczenia(4) + "zł");
    }
}//eco
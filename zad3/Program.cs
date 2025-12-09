namespace zad3gibi;
//cweter
using System;

class Product
{
    private string Nazwa { get; set; }
    private decimal cena { get; set; }
    private int ilosc { get; set; }
    public int ObliczCenePoRabacie(decimal rabatProcent)
    {
        if (rabatProcent < 0 || rabatProcent > 100)
        {
            throw new ArgumentException("Rabat procentowy musi byc w zakresie od 0 do 100");
        }
        decimal rabat = (cena * rabatProcent) / 100;
        decimal cenaPoRabacie = cena - rabat;
        return (int)cenaPoRabacie;
    }
    public bool CzyDostepny()
    {
        return ilosc > 0;
    }
    public void SprzedajSztuki(int sztuki)
    {
        if (sztuki <= 0)
        {
            throw new ArgumentException("Liczba sprzedawanych sztuk musi byc wieksza od zera");
        }
        if (sztuki > ilosc)
        {
            throw new InvalidOperationException("Brak wystarczajacej ilosci produktu na magazynie dostępnych na magazynie jest: " + ilosc);
        }
        ilosc -= sztuki;
    }
    public Product(string name, decimal price, int quantity)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Nazwa nie moze byc pusta");
        }
        if (price < 0)
        {
            throw new ArgumentException("Cena nie moze byc ujemna");
        }
        if (quantity < 0)
        {
            throw new ArgumentException("Ilosc nie moze byc ujemna");
        }
        else
        {
            throw new ArgumentException("coś nie tak bardzo, proszę to poprawić");
        }
        ilosc = quantity;
        Nazwa = name;
        cena = price;
    }
    public override string ToString()
    {
        return $"Nazwa: {Nazwa} \nCena: {cena}\nIlosc: {ilosc}";
    }

}
class Program
{

    static void Main(string[] args)
    {
        Product produkt = new Product("Chleb", 3.5m, 10);
        Console.WriteLine(produkt);
        if (produkt.CzyDostepny())
        {
            Console.WriteLine("produkt jest dostępny ");
        }
        else
        {
            Console.WriteLine("produkt nie jest dostępny ");
        }
        produkt.SprzedajSztuki(3);
        produkt.ObliczCenePoRabacie(8);
    }
}
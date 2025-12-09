namespace zad2;

using System;

class Product
{
    private string Nazwa { get; set; }
    private decimal cena { get; set; }
    private int ilosc { get; set; }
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

    }
}
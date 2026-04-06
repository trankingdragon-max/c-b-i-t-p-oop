using System;

class restaurant
{
    public string name_food;
    public int quantity;
    public int price;
    public DateTime date;
    public restaurant(string name_food, int quantity, int price, DateTime date)
    {
        this.name_food = name_food;
        this.quantity = quantity;
        this.date = date;
        this.price = price;
    }
}
class orders : restauran
{
    public string name_food_customer;
    public orders(string name_food, int quantity, int price, DateTime date, string name_food_customer) : base(name_food, quantity, price, date)
    {
        this.name_food_customer = name_food_customer;
    }
}
class programm
{
    static void Main()
    {
        restaurant r = new restaurant("pizza", 2, 150, DateTime.Now);
        orders o = new orders("hamberger", 2, 150, DateTime.Now, "jonh");
        Console.WriteLine($"Khách {o.name_food_customer} đã đặt món {o.name_food}");
    }

}
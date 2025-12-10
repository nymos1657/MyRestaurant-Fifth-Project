using MyRes.Enums;

public abstract class Order : MenuItem
{
    public int Quantity { get; protected set; }

    public Order(string name, int quantity)
    {
        Name = name;
        Quantity = quantity;
    }
    public abstract void Cook();
}

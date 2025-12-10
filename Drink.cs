using MyRes.Enums;

public class Drink : MenuItem, IMenuItem
{
    public Drink() { Name = "NoDrink"; }

    public Drink(string name) { Name = name; }

    public override void Serve() { }
}

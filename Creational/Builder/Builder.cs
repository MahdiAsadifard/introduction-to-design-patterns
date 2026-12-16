// ============================================================
//  Builder  ·  Creational · 3 of 3
//
//  PROBLEM : Huge constructors, many parameters
//  BENEFIT : Build complex objects step by step
//
//    [1 Size] ──▶ [2 Cheese] ──▶ [3 Toppings] ──Build()──▶ (Pizza)
// ============================================================
namespace DesignPatterns.Creational;


// Product: the complex object we want to create
public record Pizza(int Size, bool Cheese, IReadOnlyList<string> Toppings)
{
    public override string ToString() =>
        $"{Size}\" pizza | Cheese: {(Cheese ? "Yes" : "No")} | Toppings: {string.Join(", ", Toppings)}";
}


// ❌ Without Builder: one huge constructor, easy to mix up arguments
// new Pizza(12, true, ["Mushroom", "Olives"]);   // what does "true" mean?


// Builder: sets each part step by step, then builds the Pizza
public class PizzaBuilder
{
    private int _size = 10;
    private bool _cheese;
    private readonly List<string> _toppings = [];


    public PizzaBuilder Size(int inches)          { _size = inches;      return this; }  // 1
    public PizzaBuilder AddCheese()               { _cheese = true;      return this; }  // 2
    public PizzaBuilder AddTopping(string topping){ _toppings.Add(topping); return this; } // 3


    public Pizza Build() => new(_size, _cheese, _toppings.ToList());
}


public static class BuilderDemo
{
    public static void Run()
    {
        var pizza = new PizzaBuilder()
            .Size(12)                 // 1 Size
            .AddCheese()              // 2 Cheese
            .AddTopping("Mushroom")   // 3 Toppings
            .AddTopping("Olives")
            .Build();                 // → Pizza


        Console.WriteLine(pizza);
        // 12" pizza | Cheese: Yes | Toppings: Mushroom, Olives
    }
}
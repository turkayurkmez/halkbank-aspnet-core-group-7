using System;

namespace SolidDemo;

public enum CardType
{
    Standard,
    Silver,
    Gold
}

public abstract class CardTypeAfter
{
    public abstract decimal GetDiscountedPrice(decimal price);
   
}

public class Standard : CardTypeAfter
{
    public override decimal GetDiscountedPrice(decimal price) => price * .95m;
    
}

public class Silver : CardTypeAfter
{
    public override decimal GetDiscountedPrice(decimal price) => price * .9m;
    
}

public class Gold : CardTypeAfter
{
    public override decimal GetDiscountedPrice(decimal price) => price * .85m;
    
}

public class Premium : CardTypeAfter
{
    public override decimal GetDiscountedPrice(decimal price) => price * .8m;
   
}

public class CustomerAfter
{
    public CardTypeAfter Card { get; set; }
}

public class Customer
{
    public CardType Card { get; set; }
}
public class OrderManagerBefore
{
    public Customer Customer { get; set; }
    public decimal GetDiscountedPrice(decimal price)
    {
        switch (Customer.Card)
        {
            case CardType.Standard:
                return price * .95m;
            case CardType.Silver:
                return price * .9m;
            case CardType.Gold:
                return price * .85m;
            default:
                return price;
        }
    }
}

public class OrderManagerAfter
{
    public CustomerAfter Customer { get; set; }
    public decimal GetDiscountedPrice(decimal price)
    {
        return Customer.Card.GetDiscountedPrice(price);
    }
}

namespace Lab8;

//  Базовый абстрактный класс напитка
public abstract class Beverage
{
    public abstract string GetDescription();
    public abstract double Cost();
}

public class Espresso : Beverage
{
    public override string GetDescription() => "Эспрессо";
    public override double Cost() => 1.50;
}

public class Tea : Beverage
{
    public override string GetDescription() => "Чай";
    public override double Cost() => 1.00;
}

public class Latte : Beverage
{
    public override string GetDescription() => "Латте";
    public override double Cost() => 2.00;
}

public class Mocha : Beverage
{
    public override string GetDescription() => "Мокка";
    public override double Cost() => 2.20;
}

//  Абстрактный декоратор
public abstract class BeverageDecorator : Beverage
{
    protected Beverage _beverage;

    public BeverageDecorator(Beverage beverage)
    {
        _beverage = beverage;
    }
}

public class Milk : BeverageDecorator
{
    public Milk(Beverage beverage) : base(beverage) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Молоко";
    public override double Cost() => _beverage.Cost() + 0.30;
}

public class Sugar : BeverageDecorator
{
    public Sugar(Beverage beverage) : base(beverage) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Сахар";
    public override double Cost() => _beverage.Cost() + 0.10;
}

public class WhippedCream : BeverageDecorator
{
    public WhippedCream(Beverage beverage) : base(beverage) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Взбитые сливки";
    public override double Cost() => _beverage.Cost() + 0.50;
}

public class Vanilla : BeverageDecorator
{
    public Vanilla(Beverage beverage) : base(beverage) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Ваниль";
    public override double Cost() => _beverage.Cost() + 0.25;
}

public class Caramel : BeverageDecorator
{
    public Caramel(Beverage beverage) : base(beverage) { }
    public override string GetDescription() => _beverage.GetDescription() + " + Карамель";
    public override double Cost() => _beverage.Cost() + 0.40;
}

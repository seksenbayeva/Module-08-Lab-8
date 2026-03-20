using Lab8;

Console.WriteLine("    ПАТТЕРН «ДЕКОРАТОР» — Кафе        ");
Console.WriteLine("══════════════════════════════════════\n");

// Эспрессо + Молоко + Сахар
Beverage order1 = new Espresso();
order1 = new Milk(order1);
order1 = new Sugar(order1);
Console.WriteLine($"Заказ: {order1.GetDescription()}");
Console.WriteLine($"Итого: ${order1.Cost():F2}\n");

// Чай + Ваниль + Взбитые сливки
Beverage order2 = new Tea();
order2 = new Vanilla(order2);
order2 = new WhippedCream(order2);
Console.WriteLine($"Заказ: {order2.GetDescription()}");
Console.WriteLine($"Итого: ${order2.Cost():F2}\n");

// Латте + Карамель + Молоко + Сахар
Beverage order3 = new Latte();
order3 = new Caramel(order3);
order3 = new Milk(order3);
order3 = new Sugar(order3);
Console.WriteLine($"Заказ: {order3.GetDescription()}");
Console.WriteLine($"Итого: ${order3.Cost():F2}\n");

// Мокка без добавок
Beverage order4 = new Mocha();
Console.WriteLine($"Заказ: {order4.GetDescription()}");
Console.WriteLine($"Итого: ${order4.Cost():F2}\n");


Console.WriteLine("   ПАТТЕРН «АДАПТЕР» — Платежи        ");
Console.WriteLine("══════════════════════════════════════\n");

List<IPaymentProcessor> processors = new List<IPaymentProcessor>
{
    new PayPalPaymentProcessor(),
    new StripePaymentAdapter(new StripePaymentService()),
    new CryptoPayAdapter(new CryptoPayService(), "USDT")
};

double orderAmount = 99.99;
Console.WriteLine($"Оплата заказа на сумму ${orderAmount:F2}:\n");

foreach (var processor in processors)
{
    processor.ProcessPayment(orderAmount);
}

Console.WriteLine("\nГотово!");
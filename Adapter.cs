namespace Lab8;

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"[PayPal] Оплата на сумму ${amount:F2} выполнена успешно.");
    }
}

public class StripePaymentService
{
    public void MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"[Stripe] Транзакция на сумму ${totalAmount:F2} проведена.");
    }
}

// Адаптер для Stripe
public class StripePaymentAdapter : IPaymentProcessor
{
    private readonly StripePaymentService _stripe;

    public StripePaymentAdapter(StripePaymentService stripe)
    {
        _stripe = stripe;
    }

    public void ProcessPayment(double amount)
    {
        _stripe.MakeTransaction(amount);
    }
}

public class CryptoPayService
{
    public void SendCrypto(string currency, double amount)
    {
        Console.WriteLine($"[CryptoPay] Отправлено {amount:F2} {currency}.");
    }
}

// Адаптер для CryptoPay
public class CryptoPayAdapter : IPaymentProcessor
{
    private readonly CryptoPayService _crypto;
    private readonly string _currency;

    public CryptoPayAdapter(CryptoPayService crypto, string currency = "USDT")
    {
        _crypto = crypto;
        _currency = currency;
    }

    public void ProcessPayment(double amount)
    {
        _crypto.SendCrypto(_currency, amount);
    }
}


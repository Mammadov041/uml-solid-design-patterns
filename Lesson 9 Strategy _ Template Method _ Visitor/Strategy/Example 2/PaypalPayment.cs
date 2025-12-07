namespace Strategy;

// UML diaqramındakı ConcreteStrategy sinfinə uyğundur.
// UML diaqramında Strategiya interfeysinə uyğun gələn interfeysi həyata keçirir.
class PaypalPayment : IPayment
{
    private string _email;
    private string _password;

    public PaypalPayment(string email, string password)
    {
        _email = email;
        _password = password;
    }

    public void Pay(int amount)
    {
        // Kredit kartı ilə ödəniş əməliyyatlarının aparıldığı yer.
        Console.WriteLine("Paid by Paypal.");
    }
}
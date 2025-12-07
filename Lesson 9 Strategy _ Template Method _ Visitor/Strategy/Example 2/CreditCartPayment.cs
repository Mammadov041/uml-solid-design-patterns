namespace Strategy;

// UML diaqramındakı ConcreteStrategy sinfinə uyğundur.
// UML diaqramında Strategiya interfeysinə uyğun gələn interfeysi həyata keçirir.
class CreditCartPayment : IPayment
{
    private string _name;
    private string _cardNumber;
    private string _cvv;
    private string _dateOfExpiry;

    public CreditCartPayment(string name, string ccNum, string cvv, string expiryDate)
    {
        _name = name;
        _cardNumber = ccNum;
        _cvv = cvv;
        _dateOfExpiry = expiryDate;
    }

    public void Pay(int amount)
    {
        // Kredit kartı ilə ödəniş əməliyyatlarının aparıldığı yer.
        Console.WriteLine("Paid by credit cart.");
    }
}
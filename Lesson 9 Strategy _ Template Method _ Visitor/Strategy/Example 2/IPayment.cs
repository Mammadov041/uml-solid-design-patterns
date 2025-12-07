namespace Strategy;

// UML diaqramındakı Strategiya interfeysinə uyğundur.
// Oxşar əməliyyatları yerinə yetirən siniflər bu interfeysdən yaranacaq.
interface IPayment
{
    void Pay(int amount);
}
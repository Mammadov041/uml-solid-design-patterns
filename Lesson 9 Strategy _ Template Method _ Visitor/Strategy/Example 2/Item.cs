namespace Strategy;

// Səbətdəki məhsulları təmsil edən sinif.
// Məhsul kodu və qiymət məlumatları əsasən kifayətdir.
class Item
{
    private string _upcCode;
    private int _price;

    public Item(string upcCode, int price)
    {
        _upcCode = upcCode;
        _price = price;
    }

    public int GetPrice()
    {
        return _price;
    }
}
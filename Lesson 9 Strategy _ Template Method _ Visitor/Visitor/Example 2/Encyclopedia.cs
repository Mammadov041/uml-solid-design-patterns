namespace Visitor;

// UML diaqramındakı Element-dən törənir.
// Obyekt nümunəsi Accept metoduna göndərilir.
// UML diaqramındakı ConcreteElement strukturuna uyğundur.
class Encyclopedia : Book
{
    public override void Accept(IBookExportVisitor visitor)
    {
        visitor.ExportVisit(this);
    }
}
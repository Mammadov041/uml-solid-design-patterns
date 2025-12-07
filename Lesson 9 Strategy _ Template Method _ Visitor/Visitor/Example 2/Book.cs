namespace Visitor;


// Təməl sinifdir.
// Accept metodu ilə yeni davranışları əldə edir.
// UML diaqramındakı Element strukturuna uyğundur.
abstract class Book
{
    public string name;
    public string author;
    public string categoryName;

    public abstract void Accept(IBookExportVisitor visitor);
}
namespace Visitor;

// Visitor interfeysini və burada müəyyən edilmiş metodları həyata keçirir.
// Daha sonra əlavə ediləcək əməliyyatlar burada qeyd olunur.
// UML diaqramında ConcreteVisitor strukturuna uyğundur.
class JsonExportVisitor : IBookExportVisitor
{
    public void ExportVisit(Magazine magazine)
    {
        // Parametr kimi gələn nümunənin JSON-a çevrilməsi baş verəcək.
        Console.WriteLine($"{magazine.name} exported by JsonExportVisitor");
    }

    public void ExportVisit(Encyclopedia encyclopedia)
    {
        // Parametr kimi gələn nümunənin JSON-a çevrilməsi baş verəcək.
        Console.WriteLine($"{encyclopedia.name} exported by JsonExportVisitor");
    }
}
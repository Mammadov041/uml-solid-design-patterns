namespace Visitor;

// Hər bir ConcreteVisitor nümunəsi üçün metod təmsil edir.
// Parametr kimi Element sinifindən törəyən siniflərin nümunəsini götürür.
// UML diaqramında Visitor strukturuna uyğundur.
interface IBookExportVisitor
{
    void ExportVisit(Magazine magazine);
    void ExportVisit(Encyclopedia encyclopedia);
}
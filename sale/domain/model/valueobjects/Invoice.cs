namespace Practica2.sale.domain.model.valueobjects;

public record Invoice(string SerialNumber, string SequentialNumber)
{
    public Invoice() : 
        this(string.Empty, string.Empty) { }
    public override string ToString() => 
        $"{SerialNumber}-{SequentialNumber}";
}
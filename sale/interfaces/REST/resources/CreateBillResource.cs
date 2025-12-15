namespace Practica2.sale.interfaces.REST.resources;

public record CreateBillResource(
    string Customer,
    int ServiceId,
    string Plate,
    DateTime Emission,
    string SerialNumber,
    string SequentialNumber,
    double Amount,
    string Adviser
);
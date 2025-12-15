namespace Practica2.sale.interfaces.REST.resources;

public record BillResource(
    int BillNumber,
    string Customer,
    string ServiceId, 
    DateTime Emission,
    string Invoice,
    double Amount
);
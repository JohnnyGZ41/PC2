namespace Practica2.sale.domain.model.commands;

public record CreateBillCommand(
    string Customer, 
    int ServiceId, 
    string Plate, 
    DateTime Emission, 
    string SerialNumber, 
    string SequentialNumber, 
    double Amount, 
    string Adviser
);
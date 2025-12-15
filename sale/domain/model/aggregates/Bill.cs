using Practica2.sale.domain.model.commands;
using Practica2.sale.domain.model.valueobjects;

namespace Practica2.sale.domain.model.aggregates;

public partial class Bill
{
    public int Id { get; }
    public string Customer { get; private set; }
    public EService ServiceId { get; private set; }
    public string Plate { get; private set; }
    public DateTime Emission { get; private set; }
    public Invoice Invoice { get; private set; }
    public double Amount { get; private set; }
    public string Adviser { get; private set; }
    
    public Bill()
    {
        Customer = string.Empty;
        Plate = string.Empty;
        Invoice = new Invoice();
        Adviser = string.Empty;
    }
    public Bill(CreateBillCommand command)
    {
        //amount >0
        if (command.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");
        //no - than system
        if (command.Emission.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("Emission date cannot be in the past.");
        if (!Enum.IsDefined(typeof(EService), command.ServiceId))
            throw new ArgumentException("Invalid Service ID.");

        Customer = command.Customer;
        ServiceId = (EService)command.ServiceId;
        Plate = command.Plate;
        Emission = command.Emission;
        Invoice = new Invoice(command.SerialNumber, command.SequentialNumber);
        Amount = command.Amount;
        Adviser = command.Adviser;
    }
}
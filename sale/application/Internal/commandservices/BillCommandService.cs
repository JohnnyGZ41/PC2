using Practica2.sale.domain.model.aggregates;
using Practica2.sale.domain.model.commands;
using Practica2.sale.domain.model.valueobjects;
using Practica2.sale.domain.repositories;
using Practica2.sale.domain.services;
using Practica2.Shared.Domain.Repositories;

namespace Practica2.sale.application.Internal.commandservices;

public class BillCommandService
    (IBillRepository billRepository, IUnitOfWork unitOfWork) : IBillCommandService
{
    public async Task<Bill?> Handle(CreateBillCommand command)
    {
        var invoice = new Invoice(command.SerialNumber, command.SequentialNumber);

        if (await billRepository.ExistsByInvoiceAsync(invoice))
            throw new InvalidOperationException($"A bill with invoice {invoice} already exists.");
        
        var bill = new Bill(command);
        
        await billRepository.AddAsync(bill);
        await unitOfWork.CompleteAsync();
        return bill;
    }
}
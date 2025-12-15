using Practica2.sale.domain.model.commands;
using Practica2.sale.interfaces.REST.resources;

namespace Practica2.sale.interfaces.REST.transform;

public static class CreateBillCommandFromResourceAssembler
{
    public static CreateBillCommand ToCommandFromResource(CreateBillResource resource)
    {
        return new CreateBillCommand(
            resource.Customer,
            resource.ServiceId,
            resource.Plate,
            resource.Emission,
            resource.SerialNumber,
            resource.SequentialNumber,
            resource.Amount,
            resource.Adviser
        );
    }
}
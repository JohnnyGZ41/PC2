using Practica2.sale.domain.model.aggregates;
using Practica2.sale.interfaces.REST.resources;

namespace Practica2.sale.interfaces.REST.transform;

public static class BillResourceFromEntityAssembler
{
    public static BillResource ToResourceFromEntity(Bill entity)
    {
        return new BillResource(
            entity.Id,
            entity.Customer,
            entity.ServiceId.ToString(),
            entity.Emission,
            entity.Invoice.ToString(),
            entity.Amount
        );
    }
}
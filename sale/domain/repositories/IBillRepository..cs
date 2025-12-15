using Practica2.sale.domain.model.aggregates;
using Practica2.sale.domain.model.valueobjects;
using Practica2.Shared.Domain.Repositories;

namespace Practica2.sale.domain.repositories;

public interface IBillRepository : IBaseRepository<Bill>
{
    Task<bool> ExistsByInvoiceAsync(Invoice invoice);
}
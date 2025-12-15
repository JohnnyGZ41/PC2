using Microsoft.EntityFrameworkCore;
using Practica2.sale.domain.model.aggregates;
using Practica2.sale.domain.model.valueobjects;
using Practica2.sale.domain.repositories;
using Practica2.Shared.Infrastructure.Persistence.EFC.Configuration;
using Practica2.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Practica2.sale.infrastructure.persistence.EFC.repositories;

public class BillRepository(AppDbContext context) : BaseRepository<Bill>(context), IBillRepository
{
    public async Task<bool> ExistsByInvoiceAsync(Invoice invoice)
    {
        return await Context.Set<Bill>().AnyAsync(b => 
            b.Invoice.SerialNumber == invoice.SerialNumber && 
            b.Invoice.SequentialNumber == invoice.SequentialNumber);
    }
}
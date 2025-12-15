using Practica2.sale.domain.model.aggregates;
using Practica2.sale.domain.model.commands;

namespace Practica2.sale.domain.services;

public interface IBillCommandService
{
    Task<Bill?> Handle(CreateBillCommand command);
}
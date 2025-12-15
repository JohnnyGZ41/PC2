using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Practica2.sale.domain.services;
using Practica2.sale.interfaces.REST.resources;
using Practica2.sale.interfaces.REST.transform;
using Swashbuckle.AspNetCore.Annotations;

namespace Practica2.sale.interfaces.REST;


/// <summary>
/// Creates a new Bill.
/// </summary>
/// <remarks>
/// Developed by Ojanama Abanto Johnny Alexander
/// </remarks>
/// 
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Endpoints for managing Bills")]
public class BillsController(IBillCommandService billCommandService) : ControllerBase
{
    [HttpPost]
    [SwaggerOperation(Summary = "Creates a Bill", OperationId = "CreateBill")]
    [SwaggerResponse(201, "The Bill was created", typeof(BillResource))]
    [SwaggerResponse(400, "The Bill could not be created")]
    public async Task<IActionResult> CreateBill([FromBody] CreateBillResource resource)
    {
        try
        {
            var command = CreateBillCommandFromResourceAssembler.ToCommandFromResource(resource);
            var bill = await billCommandService.Handle(command);
            
            if (bill is null) return BadRequest("Could not create bill.");

            var billResource = BillResourceFromEntityAssembler.ToResourceFromEntity(bill);
            
            return Created(string.Empty, billResource);
        }
        catch (Exception ex)
        {return BadRequest(new { message = ex.Message }); }
    }
}
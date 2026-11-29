using HelpDesk.API.Contracts.Tickets;
using HelpDesk.Core.Entities;
using HelpDesk.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly HelpDeskDbContext _context;

    //CONSTRUCTOR
    public TicketsController(HelpDeskDbContext context)
    {
        _context = context;
    }

    [HttpPost]              //Make this method respond to HTTP POST requests
    public async Task<ActionResult<Ticket>> CreateTicket(CreateTicketRequest request)     //Recieves the ticket info sent by the client
    {
        var ticket = new Ticket(
            request.Title,
            request.Description,
            request.SubmittedByUserId
        );

        _context.Tickets.Add(ticket);                       //Add the new ticket to the database context
        await _context.SaveChangesAsync();                  //Executes the database insertion asynchronously

        return Created($"/api/tickets/{ticket.Id}", ticket);    //Returns a 201 Created when successful
    }
}
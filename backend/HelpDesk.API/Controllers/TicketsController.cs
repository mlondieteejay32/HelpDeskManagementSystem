using HelpDesk.API.Contracts.Tickets;
using HelpDesk.Core.Entities;
using HelpDesk.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HelpDesk.Core.Enums;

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

    [HttpGet]                   //Makes method repond to HTTP GET requests
    public async Task<ActionResult<IEnumerable<Ticket>>> GetTickets(
        TicketStatus? status, TicketPriority? priority, string? assignedToUserId, string? searchTerm)      //Retrieves tickets
    {
        // Validate status if provided
        if (status.HasValue &&
            !Enum.IsDefined(typeof(TicketStatus), status.Value))
        {
            return BadRequest("Invalid ticket status.");
        }

        // Validate priority if provided
        if (priority.HasValue &&
            !Enum.IsDefined(typeof(TicketPriority), priority.Value))
        {
            return BadRequest("Invalid ticket priority.");
        }

        var query = _context.Tickets                    //Accesses the Ticket table through Entity Framework
            .AsNoTracking()                             //Avoids tracking retirieved records when i only need to read them
            //.ToListAsync();                             //Retrieves all tickets and converts them into a list
            .AsQueryable();                              //Allows for further filtering of the tickets

        //Filter tickets by status if provided
        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        //Filter tickets by priority if provided
        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        //Filter tickets by assigned staff ID if provided
        if (!string.IsNullOrWhiteSpace(assignedToUserId))
        {
            query = query.Where(t => t.AssignedToUserId == assignedToUserId);
        }

        //Filter tickets by title if a search term is provided
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(t => t.Title.Contains(searchTerm));
        }

        //Retrieve the filtered tickets
        var tickets = await query.ToListAsync();

        return Ok(tickets);
    }

    [HttpGet("{id:int}")]                   //Makes method repond to HTTP GET requests //Maps GET requests with an int ID
    public async Task<ActionResult<Ticket>> GetTicketById(int id)      //Retrieves tickets
    {
        var ticket = await _context.Tickets            //Accesses the Ticket table through Entity Framework
            .AsNoTracking()                             //Avoids tracking retirieved records when i only need to read them
            .FirstOrDefaultAsync(t => t.Id == id);      //Finds the 1st matching ticket, or returns null
        if (ticket == null)
        {
            return NotFound();                          //Returns HTTP 404 if the tickets doesn't exist
        }

        return Ok(ticket);                              //Returns HTTP 200 with the ticket data if found
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateTicketStatus(int id, UpdateTicketStatusRequest request)
    {
        //Find the ticket
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        //Check if Ticket is null
        if (ticket == null)
        {
            return NotFound();                          //Returns HTTP 404 if the tickets doesn't exist
        }

        //Validate the requested status
        if (request.Status == null || !Enum.IsDefined(typeof(TicketStatus), request.Status.Value))
        {
            return BadRequest("Invalid ticket status.");          
        }   

        //Update the ticket status
        ticket.Status = request.Status.Value;

        //Save changes to the Database
        await _context.SaveChangesAsync();

        return NoContent();                             //Returns HTTP 204 No Content to indicate successful update
    }

    [HttpPut("{id:int}/priority")]                      //Defines the endpoint
    public async Task<IActionResult> UpdateTicketPriority(int id, UpdateTicketPriorityRequest request)
    {
        //Find the ticket
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        //Check if Ticket exists
        if (ticket == null)
        {
            return NotFound();                          //Returns HTTP 404 if the tickets doesn't exist
        }

        //Validate the requested priority
        //Enum.IsDefined - checks that the provided priority is valid
        if (request.Priority == null || !Enum.IsDefined(typeof(TicketPriority), request.Priority.Value))
        {
            return BadRequest("Invalid ticket priority.");          
        }   

        //Update the ticket priority
        ticket.Priority = request.Priority.Value;

        //Save changes to the Database
        await _context.SaveChangesAsync();

        return NoContent();                             //Returns HTTP 204 No Content to indicate successful update
    }

    [HttpPut("{id:int}/assign")]
    public async Task<IActionResult> AssignTicket(int id, AssignTicketRequest request)
    {
        //Finf the ticket
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        //Check if Ticket exists
        if (ticket == null)
        {
            return NotFound();                          //Returns HTTP 404 if the tickets doesn't exist 
        }

        //Validate the assigned staff ID
        if (string.IsNullOrWhiteSpace(request.AssignedToUserId))        //Rejects an empty staff ID
        {
            return BadRequest("Assigned staff ID is required.");          
        }

        //Assign the ticket
        ticket.AssignedToUserId = request.AssignedToUserId;

        //Save changes to the Database
        await _context.SaveChangesAsync();

        return NoContent();                             //Returns HTTP 204 No Content to indicate successful update
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTicket(int id, UpdateTicketRequest request)
    {
        //Find the ticket
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        //Check if Ticket exists
        if (ticket == null)
        {
            return NotFound();                          //Returns HTTP 404 if the tickets doesn't exist 
        }

        //Update the ticket
        ticket.Title = request.Title;
        ticket.Description = request.Description;

        //Save changes to the Database
        await _context.SaveChangesAsync();

        return NoContent();                             //Returns HTTP 204 No Content to indicate successful update
    }
}
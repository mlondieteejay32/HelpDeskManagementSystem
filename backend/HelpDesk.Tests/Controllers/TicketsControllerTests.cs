using HelpDesk.API.Controllers;
using HelpDesk.Core.Entities;
using HelpDesk.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Tests.Controllers;

public class TicketControllerTests
{
    private static HelpDeskDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new HelpDeskDbContext(options);
    }

    [Fact]

    public async Task GetTickets_ShouldReturnAllTickets()           //Checks that controller returns all stored tickets
    {
        //Arrange
        using var context = CreateContext();

        context.Tickets.AddRange(
            new Ticket("Email problem", "Can't access email.", "USER001"),
            new Ticket("Computer problem","Computer won't start.","USER002")
        );

        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        //Act
        var result = await controller.GetTickets();

        //Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var tickets = Assert.IsAssignableFrom<IEnumerable<Ticket>>(
            okResult.Value
        );

        Assert.Equal(2, tickets.Count());
    }

    [Fact]
    public async Task GetTicketById_ShouldReturnTicket_WhenTicketExists()           //Checks that an existing ticket is returned
    {
        //Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Email problem",
            "Can't access email.",
            "USER001"
        );

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        //Act
        var result = await controller.GetTicketById(ticket.Id);

        //Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTicket = Assert.IsType<Ticket>(okResult.Value);

        Assert.Equal(ticket.Id, returnedTicket.Id);
    }

    [Fact]
    public async Task GetTicketById_ShouldReturnNotFound_WhenTicketDoesNotExist()           //Checks that a missing ticket produces a 404 result
    {
        //Arrange
        using var context = CreateContext();

        var controller = new TicketsController(context);

        //Act
        var result = await controller.GetTicketById(999); // Assuming 999 is a non-existent ticket ID

        //Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }
}
using HelpDesk.API.Controllers;
using HelpDesk.Core.Entities;
using HelpDesk.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HelpDesk.API.Contracts.Tickets;
using HelpDesk.Core.Enums;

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
        var result = await controller.GetTickets(null, null, null, null); // No filters applied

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

    [Fact]
    public async Task GetTickets_ShouldReturnOnlyTicketsWithMatchingStatus()
    {
        // Arrange
        using var context = CreateContext();

        context.Tickets.AddRange(
            new Ticket("Open ticket", "Description 1", "USER001")
            {
                Status = TicketStatus.Open
            },
            new Ticket("In progress ticket", "Description 2", "USER002")
            {
                Status = TicketStatus.InProgress
            }
        );

        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        // Act
        var result = await controller.GetTickets(
            TicketStatus.Open,
            null,
            null,
            null
        );

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var tickets = Assert.IsAssignableFrom<IEnumerable<Ticket>>(
            okResult.Value
        );

        Assert.Single(tickets);
        Assert.Equal(TicketStatus.Open, tickets.First().Status);
    }

    [Fact]
    public async Task GetTickets_ShouldReturnOnlyTicketsWithMatchingPriority()
    {
        // Arrange
        using var context = CreateContext();

        context.Tickets.AddRange(
            new Ticket("Low priority", "Description 1", "USER001")
            {
                Priority = TicketPriority.Low
            },
            new Ticket("Critical priority", "Description 2", "USER002")
            {
                Priority = TicketPriority.Critical
            }
        );

        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        // Act
        var result = await controller.GetTickets(
            null,
            TicketPriority.Critical,
            null,
            null
        );

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var tickets = Assert.IsAssignableFrom<IEnumerable<Ticket>>(
            okResult.Value
        );

        Assert.Single(tickets);
        Assert.Equal(TicketPriority.Critical, tickets.First().Priority);
    }

    [Fact]
    public async Task GetTickets_ShouldReturnOnlyTicketsWithMatchingTitle()
    {
        // Arrange
        using var context = CreateContext();

        context.Tickets.AddRange(
            new Ticket("Computer will not start", "Description 1", "USER001"),
            new Ticket("Printer is offline", "Description 2", "USER002")
        );

        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        // Act
        var result = await controller.GetTickets(null, null, null, "Computer");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var tickets = Assert.IsAssignableFrom<IEnumerable<Ticket>>(
            okResult.Value
        );

        Assert.Single(tickets);
        Assert.Contains("Computer", tickets.First().Title);
    }

    [Fact]
    public async Task GetTickets_ShouldReturnOnlyTicketsAssignedToMatchingStaffMember()
    {
        // Arrange
        using var context = CreateContext();

        context.Tickets.AddRange(
            new Ticket("Ticket 1", "Description 1", "USER001")
            {
                AssignedToUserId = "STAFF001"
            },
            new Ticket("Ticket 2", "Description 2", "USER002")
            {
                AssignedToUserId = "STAFF002"
            }
        );

        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        // Act
        var result = await controller.GetTickets(
            null,
            null,
            "STAFF001",
            null
        );

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        var tickets = Assert.IsAssignableFrom<IEnumerable<Ticket>>(
            okResult.Value
        );

        Assert.Single(tickets);
        Assert.Equal("STAFF001", tickets.First().AssignedToUserId);
    }

    [Fact]
    public async Task GetTickets_ShouldReturnBadRequest_WhenStatusIsInvalid()
    {
        // Arrange
        using var context = CreateContext();
        var controller = new TicketsController(context);

        // Act
        var result = await controller.GetTickets(
            (TicketStatus)999,
            null,
            null,
            null
        );

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetTickets_ShouldReturnBadRequest_WhenPriorityIsInvalid()
    {
        // Arrange
        using var context = CreateContext();
        var controller = new TicketsController(context);

        // Act
        var result = await controller.GetTickets(
            null,
            (TicketPriority)999,
            null,
            null
        );

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    //The API returns 204 and the ticket's status is actually updated in the database
    [Fact]
    public async Task UpdateTicketStatus_ShouldUpdateStatus_WhenTicketExists()           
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

        var request = new UpdateTicketStatusRequest
        {
            Status = TicketStatus.Resolved
        };

        //Act
        var result = await controller.UpdateTicketStatus(ticket.Id, request);

        //Assert
        Assert.IsType<NoContentResult>(result);

        context.ChangeTracker.Clear(); // Clear the change tracker to ensure we get a fresh copy from the database

        var updateTicket = await context.Tickets.FirstAsync(t => t.Id == ticket.Id);

        Assert.Equal(TicketStatus.Resolved, updateTicket.Status);
    }

    //The API must no update a ticket that cannot be found.
    [Fact]
    public async Task UpdateTicketStatus_ShouldReturnNotFound_WhenTicketDoesNotExist()
    {
        //Arrange
        using var context = CreateContext();

        var controller = new TicketsController(context);

        var request = new UpdateTicketStatusRequest
        {
            Status = TicketStatus.Resolved
        };

        //Act
        var result = await controller.UpdateTicketStatus(999, request);

        //Assert
        Assert.IsType<NotFoundResult>(result);
    }

    //A numeric value that is not defined in my TicketStatus enum must be rejected with HTTP 400.
    [Fact]
    public async Task UpdateTicketStatus_ShouldReturnBadRequest_WhenStatusIsNotProvided()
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

        var request = new UpdateTicketStatusRequest
        {
            Status = (TicketStatus)999 // Invalid status value
        };

        //Act
        var result = await controller.UpdateTicketStatus(ticket.Id, request);

        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTicketPriority_ShouldUpdatePriority_WhenTicketExists()
    {
        // Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Computer will not start",
            "The computer does not turn on.",
            "user123"
        );

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        var request = new UpdateTicketPriorityRequest
        {
            Priority = TicketPriority.Critical
        };

        // Act
        var result = await controller.UpdateTicketPriority(ticket.Id, request);

        // Assert
        Assert.IsType<NoContentResult>(result);

        context.ChangeTracker.Clear();

        var updatedTicket = await context.Tickets.FindAsync(ticket.Id);

        Assert.Equal(TicketPriority.Critical, updatedTicket!.Priority);
    }

    [Fact]
    public async Task UpdateTicketPriority_ShouldReturnNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        using var context = CreateContext();
        var controller = new TicketsController(context);

        var request = new UpdateTicketPriorityRequest
        {
            Priority = TicketPriority.High
        };

        // Act
        var result = await controller.UpdateTicketPriority(999, request);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateTicketPriority_ShouldReturnBadRequest_WhenPriorityIsInvalid()
    {
        // Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Computer will not start",
            "The computer does not turn on.",
            "user123"
        );

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        var request = new UpdateTicketPriorityRequest
        {
            Priority = (TicketPriority)999
        };

        // Act
        var result = await controller.UpdateTicketPriority(ticket.Id, request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AssignTicket_ShouldAssignStaff_WhenTicketExists()
    {
        // Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Computer will not start",
            "The computer does not turn on.",
            "user123"
        );

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        var request = new AssignTicketRequest
        {
            AssignedToUserId = "STAFF001"
        };

        // Act
        var result = await controller.AssignTicket(ticket.Id, request);

        // Assert
        Assert.IsType<NoContentResult>(result);

        context.ChangeTracker.Clear();

        var updatedTicket = await context.Tickets.FindAsync(ticket.Id);

        Assert.Equal("STAFF001", updatedTicket!.AssignedToUserId);
    }

    [Fact]
    public async Task AssignTicket_ShouldReturnNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        using var context = CreateContext();
        var controller = new TicketsController(context);

        var request = new AssignTicketRequest
        {
            AssignedToUserId = "STAFF001"
        };

        // Act
        var result = await controller.AssignTicket(999, request);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AssignTicket_ShouldReturnBadRequest_WhenStaffIdIsEmpty()
    {
        // Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Computer will not start",
            "The computer does not turn on.",
            "user123"
        );

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        var request = new AssignTicketRequest
        {
            AssignedToUserId = " "
        };

        // Act
        var result = await controller.AssignTicket(ticket.Id, request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTicket_ShouldUpdateDetails_WhenTicketExists()
    {
        // Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Old title",
            "Old description",
            "USER001"
        );

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        var request = new UpdateTicketRequest
        {
            Title = "Updated title",
            Description = "Updated description"
        };

        // Act
        var result = await controller.UpdateTicket(ticket.Id, request);

        // Assert
        Assert.IsType<NoContentResult>(result);

        context.ChangeTracker.Clear();

        var updatedTicket = await context.Tickets.FindAsync(ticket.Id);

        Assert.NotNull(updatedTicket);
        Assert.Equal("Updated title", updatedTicket.Title);
        Assert.Equal("Updated description", updatedTicket.Description);
    }

    [Fact]
    public async Task UpdateTicket_ShouldReturnNotFound_WhenTicketDoesNotExist()
    {
        // Arrange
        using var context = CreateContext();
        var controller = new TicketsController(context);

        var request = new UpdateTicketRequest
        {
            Title = "Updated title",
            Description = "Updated description"
        };

        // Act
        var result = await controller.UpdateTicket(999, request);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateTicket_ShouldPreserveOtherProperties_WhenUpdatingDetails()
    {
        // Arrange
        using var context = CreateContext();

        var ticket = new Ticket(
            "Old title",
            "Old description",
            "USER001"
        )
        {
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Critical,
            AssignedToUserId = "STAFF001"
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new TicketsController(context);

        var request = new UpdateTicketRequest
        {
            Title = "New title",
            Description = "New description"
        };

        // Act
        var result = await controller.UpdateTicket(ticket.Id, request);

        // Assert
        Assert.IsType<NoContentResult>(result);

        context.ChangeTracker.Clear();

        var updatedTicket = await context.Tickets.FindAsync(ticket.Id);

        Assert.NotNull(updatedTicket);
        Assert.Equal(TicketStatus.InProgress, updatedTicket.Status);
        Assert.Equal(TicketPriority.Critical, updatedTicket.Priority);
        Assert.Equal("STAFF001", updatedTicket.AssignedToUserId);
    }
}

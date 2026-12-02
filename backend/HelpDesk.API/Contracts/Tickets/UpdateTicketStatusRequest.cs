using System.ComponentModel.DataAnnotations;
using HelpDesk.Core.Enums;

namespace HelpDesk.API.Contracts.Tickets;

public class UpdateTicketStatusRequest
{
    [Required]                                                      //Tells ASP.NET Core that the status must be provided
    public TicketStatus? Status { get; set; }                       //TicketStatus?-Allow me to detect when the client does not provide a status 
}
using System.ComponentModel.DataAnnotations;
using HelpDesk.Core.Enums;

namespace HelpDesk.API.Contracts.Tickets;

public class UpdateTicketPriorityRequest
{
    [Required]                                                      //Tells ASP.NET Core that the priority must be provided
    public TicketPriority? Priority { get; set; }                   //TicketPriority?-Allow me to detect when the priority is missing 
}
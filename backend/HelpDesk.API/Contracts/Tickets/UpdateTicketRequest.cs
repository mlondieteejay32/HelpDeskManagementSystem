using System.ComponentModel.DataAnnotations;

namespace HelpDesk.API.Contracts.Tickets;

public class UpdateTicketRequest
{
    [Required]
    [StringLength(100)]     
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;                                  
}
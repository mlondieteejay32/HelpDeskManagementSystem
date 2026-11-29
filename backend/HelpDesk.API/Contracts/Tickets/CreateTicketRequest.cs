using System.ComponentModel.DataAnnotations;

namespace HelpDesk.API.Contracts.Tickets;

public class CreateTicketRequest
{
    [Required]                              //Prevents missing values from being sent to the API
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;               //string.Empty, avoids nullable-property warnings

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string SubmittedByUserId { get; set; } = string.Empty;
}
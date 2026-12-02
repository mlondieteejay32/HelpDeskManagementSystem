using System.ComponentModel.DataAnnotations;

namespace HelpDesk.API.Contracts.Tickets;

public class AssignTicketRequest
{
    [Required]
    [StringLength(225)]                                         //Matches the database column's maximun length
    //AssignedToUserId - identifies the support staff member recieving the ticket
    //string.Empty - provides a default value while allowing validation to reject an emtpty submission
    public string AssignedToUserId { get; set; } = string.Empty; 
}
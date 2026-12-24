
using MOVIETICKETBOOKINGSYSTEM.Models;

namespace MOVIETICKETBOOKINGSYSTEM.Services;

public class CancelTicketService
{
    public void CancelTicket(int bookingId)
    {
        Console.WriteLine(
            $"Booking ID {bookingId} cancellation requested.");

        Console.WriteLine("Ticket cancellation completed.");
    }
}

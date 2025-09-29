using System.ComponentModel.DataAnnotations;

namespace OnlineBookingMahesh.Models.Entites
{
    public class Booking
    {
        [Key]
        public Guid Booking_Num { get; set; }

        public string? GuestName { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Amount { get; set; }

        public bool Subscribe { get; set; }

    }
}

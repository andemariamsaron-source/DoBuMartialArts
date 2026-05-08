namespace DoBuMartialArts.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public int MartialClassId { get; set; }
        public DateTime BookingDate { get; set; }
        public MartialClass? MartialClass { get; set; }
    }
}

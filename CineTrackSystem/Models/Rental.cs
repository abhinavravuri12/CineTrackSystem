namespace RentalManagement.Models
{
    public class Rental
    {
        public int RentalID { get; set; }
        public int MovieID { get; set; }
        public int UserID { get; set; }
        public DateTime RentedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string Status { get; set; }
    }
}

namespace DoBuMartialArts.Models
{
    public class MembershipPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Sessions { get; set; } = ""; 

    }
}

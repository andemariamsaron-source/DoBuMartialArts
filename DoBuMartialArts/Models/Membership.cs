namespace DoBuMartialArts.Models
{
    public class Membership
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public int MembershipPlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "";
        public MembershipPlan? MembershipPlan { get; set; }

    }
}

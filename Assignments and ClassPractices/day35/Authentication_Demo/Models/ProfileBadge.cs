namespace Authentication_Demo.Models
{
    public class ProfileBadge
    {
        public int ProfileId { get; set; }
        public int BadgeId { get; set; }

        // Navigation properties
        public Profile Profile { get; set; }
        public Badge Badge { get; set; }
    }
}

using System.Collections.Generic;

namespace Authentication_Demo.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property (optional if you want many-to-many with Profile)
        public ICollection<ProfileBadge> ProfileBadges { get; set; }
    }
}

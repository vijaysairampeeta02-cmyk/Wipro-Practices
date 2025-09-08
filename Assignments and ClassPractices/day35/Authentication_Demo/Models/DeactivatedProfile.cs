using System;

namespace Authentication_Demo.Models
{
    public class DeactivatedProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime DeactivatedOn { get; set; }

        // Navigation property to the user
        public AppUser User { get; set; }
    }
}

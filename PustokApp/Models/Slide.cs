using PustokApp.Models.Common;

namespace PustokApp.Models
{
    public class Slide:AuditEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string ButtonText { get; set; }
        public string ButtonLink { get; set; }
        public int Order { get; set; }
    }
}

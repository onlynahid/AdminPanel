namespace PustokApp.Models.Common
{
    public class AuditEntity:BaseEntity
    {
        public  DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}

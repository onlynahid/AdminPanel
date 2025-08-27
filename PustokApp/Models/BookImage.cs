using PustokApp.Models.Common;

namespace PustokApp.Models
{
    public class BookImage:BaseEntity
    {
        public string ImageUrl { get; set; }
        public Book books { get; set; }
        public int BookId { get; set; }
    }
}

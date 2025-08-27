using PustokApp.Models.Common;

namespace PustokApp.Models
{
    public class Book:AuditEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercentage { get; set; }
        public bool ISFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool InStock{ get; set; }
        public string ProductCode{ get; set; }
        public int AuthorId { get; set; }
        public Author author { get; set; }
        public Genre genre { get; set; }
        public int GenreId { get; set; }
        public List<BookImage> bookImages { get; set; }
        public string MainImage{ get; set; }
        public string HoverImage{ get; set; }
      
    }
}

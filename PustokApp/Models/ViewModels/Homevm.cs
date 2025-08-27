namespace PustokApp.Models.ViewModels
{
    public class Homevm
    {
        public List<Slide> slides { get; set; }
        public List<Book> books { get; set; } = new List<Book>();
        public List<Author> authors { get; set; }
        public List<Genre> genres { get; set; }
        public List<BookImage> bookImages { get; set; }


    }
}

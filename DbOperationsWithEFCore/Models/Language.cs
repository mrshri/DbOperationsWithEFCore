namespace DbOperationsWithEFCore.Models
{
    public class Language
    {
        public int Id { get; set; }
        public String Title { get; set; }
        public String Description { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}

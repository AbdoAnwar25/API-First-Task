namespace APIFirstTask.Models
{
    public class BookSubImage
    {
        public int Id { get; set; }
        public string Image { get; set; }

        // Foreign Key للفيلم
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
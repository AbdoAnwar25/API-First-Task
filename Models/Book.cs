namespace APIFirstTask.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
        public decimal Price { get; set; }
        public double Rate { get; set; }
        public int Quantity { get; set; } = 50;
        public DateTime DateTime { get; set; }
        public string MainImg { get; set; }


        public List<String> SubImages { get; set; } = new List<string>();
        public List<Author> Authors { get; set; } = new List<Author>();



        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; }
    }
}

namespace LibraryManagement.Dtos
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Author { get; set; }

        public string Category { get; set; }

        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }
    }
}
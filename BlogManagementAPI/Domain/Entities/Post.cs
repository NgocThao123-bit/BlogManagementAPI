namespace BlogManagementAPI.Domain.Entities
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Status { get; set; } // Draft, published
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public int AuthorId { get; set; }   
        public User Author { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}

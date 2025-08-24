namespace Blog.Models.Entities
{
    public class BatchEntity
    {
        public required string Id { get; set; }
        public required string Status { get; set; }
        public DateTime CreationDate { get; set; }
    }
}

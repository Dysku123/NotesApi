namespace NotesApi.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public virtual User? User { get; set; }
    }
}

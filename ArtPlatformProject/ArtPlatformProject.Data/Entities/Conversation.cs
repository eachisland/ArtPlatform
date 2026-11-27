namespace ArtPlatformProject.Data.Entities;

public class Conversation
{
    public int Id { get; set; }
    public string FirstParticipantId { get; set; } = "";
    public ApplicationUser FirstParticipant { get; set; } = null!;
    public string SecondParticipantId { get; set; } = "";
    public ApplicationUser SecondParticipant { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}

using Domain.Enums;

namespace Domain.Entities;

public class ConsultationRequest
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
    public ConsultationRequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

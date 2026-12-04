namespace PropertyRentalManagementSystem.Domain.Entities
{
    public class PropertyAssignment
    {
        public int PropertyAssignmentId {  get; set; }
        public int UserId {  get; set; }
        public int PropertyId { get; set; }
        public DateTime AssignedAt {  get; set; }
        public DateTime? EndedAt { get; set; }
        public Property Property { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}

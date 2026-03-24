namespace Inventory.Domain.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; }
        
        public DateTime CreatedAt { get; private set; } 
        public DateTime? UpdatedAt { get; protected set; }

        
        public override bool Equals(object? obj)
        {
            if (obj is not BaseEntity other) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id == other.Id;
        }
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}

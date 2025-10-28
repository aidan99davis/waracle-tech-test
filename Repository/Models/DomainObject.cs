namespace Repository.Models
{
    public abstract class DomainObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}

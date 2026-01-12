namespace CompanyName.SolutionName.Domain.Entities
{
    public abstract class BaseEntity<TId>
        where TId : IComparable<TId>
    {
        public required TId Id { get; set; }
    }
}

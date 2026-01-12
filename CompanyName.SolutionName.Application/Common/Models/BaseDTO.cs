namespace CompanyName.SolutionName.Application.Common.Models
{
    public abstract class BaseDTO<Tid>
        where Tid : IComparable<Tid>
    { 
        public required Tid Id { get; set; }
    }
}

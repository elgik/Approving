using Approving;

namespace Concrete
{
    public class ConcreteApprover : IApprover
    {
        public enum Type
        {
            Employee,
            Group,
        }

        public int ApproverId
        {
            get
            {
                var id = TypeId switch
                {
                    Type.Employee => Employee?.Id,
                    Type.Group => Group?.Id,
                    _ => throw new NotImplementedException(),
                };

                if (!id.HasValue)
                {
                    throw new InvalidOperationException();
                }

                return id.Value;
            }
        }

        public Type TypeId { get; set; }

        public ConcreteEmployee? Employee { get; set; }

        public ConcreteApprovingGroup? Group { get; set; }
    }
}

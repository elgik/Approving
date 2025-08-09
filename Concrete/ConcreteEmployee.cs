using Approving;

namespace Concrete
{
    public class ConcreteEmployee : IEntity
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

#nullable disable
        private ConcreteEmployee() { }
#nullable enable
    }
}

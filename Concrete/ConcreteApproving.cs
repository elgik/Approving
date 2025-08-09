using Approving;

namespace Concrete
{
    public class ConcreteApproving : AbstractApproving<ConcreteApprover>
    {
        protected override AbstractApprovingStage<ConcreteApprover> CreateStageInstance(ConcreteApprover approver, string? name, bool needAttachment)
            => new ConcreteApprovingStage(this, approver, name, needAttachment);
    }
}

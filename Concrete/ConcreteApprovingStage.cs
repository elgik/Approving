using Approving;

namespace Concrete
{
    public class ConcreteApprovingStage : AbstractApprovingStage<ConcreteApprover>
    {
        private ConcreteApprovingStage() { }

        internal ConcreteApprovingStage(AbstractApproving<ConcreteApprover> approving, ConcreteApprover approver, string? name, bool needAttachment) 
            : base(approving, approver, name, needAttachment)
        {

        }
    }
}

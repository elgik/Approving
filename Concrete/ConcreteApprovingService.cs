using Approving;
using System.Collections.Immutable;

namespace Concrete
{
    public class ConcreteApprovingService(IConcreteApprovingRepository approvingRepository) : ApprovingDomainService<ConcreteApprover>(approvingRepository), ICurrentApprovingDomainService
    {
        protected override Task<IEnumerable<(ChangeApprovingStageCommandDto Dto, ConcreteApprover Approver)>> GetDtosWithApprovers(IImmutableList<ChangeApprovingStageCommandDto> dtos)
        {
            IEnumerable<(ChangeApprovingStageCommandDto Dto, ConcreteApprover Approver)> list = [];
            return Task.FromResult(list);
        }
    }
}

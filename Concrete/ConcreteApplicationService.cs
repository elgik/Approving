using Approving;
using System.Collections.Immutable;

namespace Concrete
{
    public class ConcreteApplicationService(ICurrentApprovingDomainService approvingService)
    {
        public async Task<ConcreteApproving> CreateApprovingAsync(IImmutableList<ChangeApprovingStageCommandDto> dtos)
        {
            var approving = await approvingService.CreateApproving<ConcreteApproving>(dtos);

            return approving;
        }
    }
}

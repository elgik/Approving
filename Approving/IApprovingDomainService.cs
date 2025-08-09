using System.Collections.Immutable;

namespace Approving
{
    public interface IApprovingDomainService<TApprover> where TApprover : IApprover
    {
        Task<TApproving> CreateApproving<TApproving>(IImmutableList<ChangeApprovingStageCommandDto> dtos) where TApproving : AbstractApproving<TApprover>, new();
        Task UpdateStructureAsync(AbstractApproving<TApprover> approving, IImmutableList<ChangeApprovingStageCommandDto> dtos);
    }
}
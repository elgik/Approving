using System.Collections.Immutable;

namespace Approving
{
    public abstract class ApprovingDomainService<TApprover>(IApprovingRepository approvingRepository) : IApprovingDomainService<TApprover>
        where TApprover : IApprover
    {
        public async Task<TApproving> CreateApproving<TApproving>(IImmutableList<ChangeApprovingStageCommandDto> dtos)
            where TApproving : AbstractApproving<TApprover>, new()
        {
            var approving = new TApproving();

            var dtoWithApproverList = await GetDtosWithApprovers(dtos);

            var stageList = new List<AbstractApprovingStage<TApprover>>();
            foreach (var (dto, approver) in dtoWithApproverList)
            {
                var stage = approving.AddNewStage(approver, dto.Name, dto.NeedAttachment);
                stageList.Add(stage);
            }

            await approvingRepository.CreateAsync(approving);

            return approving;
        }

        public async Task UpdateStructureAsync(AbstractApproving<TApprover> approving, IImmutableList<ChangeApprovingStageCommandDto> dtos)
        {
            var dtoWithApproverList = await GetDtosWithApprovers(dtos);

            var stages = approving.Stages.ToList();
            stages.UpdateBy(
                dtoWithApproverList,
                inner => inner.Id,
                outer => outer.Dto.Id,
                (inner, outer) =>
                {
                    inner.NeedAttachment = outer.Dto.NeedAttachment;
                    inner.Approver = outer.Approver;
                },
                outer => approving.AddNewStage(outer.Approver, outer.Dto.Name, outer.Dto.NeedAttachment));
        }

        protected abstract Task<IEnumerable<(ChangeApprovingStageCommandDto Dto, TApprover Approver)>> GetDtosWithApprovers(IImmutableList<ChangeApprovingStageCommandDto> dtos);
    }
}

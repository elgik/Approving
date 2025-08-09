namespace Approving
{
    public abstract class AbstractApproving<TApprover> : IEntity
        where TApprover : IApprover
    {
        public int Id { get; private set; }

        public enum State
        {
            OnApproving,
            Approved,
            Rejected,
        }

        public State StateId { get; protected set; }

        protected List<AbstractApprovingStage<TApprover>> _stages = new();

        public IReadOnlyList<AbstractApprovingStage<TApprover>> Stages => _stages;

        public virtual AbstractApprovingStage<TApprover>? CurrentStage => Stages.SingleOrDefault(s => s.StateId == AbstractApprovingStage<TApprover>.State.OnApproving);

        protected abstract AbstractApprovingStage<TApprover> CreateStageInstance(TApprover approver, string? name, bool needAttachment);

        public AbstractApprovingStage<TApprover> AddNewStage(TApprover approver, string? name, bool needAttachment)
        {
            if (StateId != State.OnApproving)
            {
                throw new InvalidOperationException("Некорректное состояние");
            }

            var stage = CreateStageInstance(approver, name, needAttachment);
            stage.Order = Stages.Max(s => s.Order) + 1;

            _stages.Add(stage);

            return stage;
        }

        public void RemoveStage(AbstractApprovingStage<TApprover> stage)
        {
            var order = Stages.FirstOrDefault(s => s.Id == stage.Id)?.Order;
            if (!order.HasValue)
            {
                return;
            }

            _stages.Remove(stage);

            foreach(var otherStage in Stages
                .Where(s => s.Order > order)
                .OrderBy(s => s.Order))
            {
                otherStage.Order = order.Value;
                order++;
            }
        }

        protected internal void ApproveCurrentStage()
        {
            var current = CurrentStage;
            if (current == null)
            {
                return;
            }

            current.StateId = AbstractApprovingStage<TApprover>.State.Approved;

            Recalc();
        }

        protected internal virtual void Recalc()
        {
            if (StateId != State.OnApproving)
            {
                return;
            }

            StateId = GetNewStateId();

            var orderedStages = Stages
                .OrderBy(s => s.Order)
                .ToList();

            if (StateId != State.OnApproving)
            {
                return;
            }

            var onApprovingStage = orderedStages.FirstOrDefault(s => s.StateId == AbstractApprovingStage<TApprover>.State.OnApproving);

            if (onApprovingStage == null)
            {
                var queuedStage = orderedStages.FirstOrDefault(s => s.StateId == AbstractApprovingStage<TApprover>.State.InQueue);
                if (queuedStage != null)
                {
                    queuedStage.StateId = AbstractApprovingStage<TApprover>.State.OnApproving;
                }
            }
        }

        protected virtual State GetNewStateId()
        {
            if (Stages.Any(s => s.StateId == AbstractApprovingStage<TApprover>.State.Rejected))
            {
                return State.Rejected;
            }

            if (Stages.All(s => s.StateId == AbstractApprovingStage<TApprover>.State.Approved))
            {
                return State.Approved;
            }

            return State.OnApproving;
        }
    }
}

namespace Approving
{
    public abstract class AbstractApprovingStage<TApprover>
        where TApprover : IApprover
    {
        public enum State
        {
            OnApproving,
            InQueue,
            Approved,
            Rejected,
        }
        
        public int Id { get; private set; }

        public State StateId { get; protected internal set; }

        public TApprover Approver { get; protected internal set; }

        public AbstractApproving<TApprover> Approving { get; private set; }

        // TODO:
        public virtual bool IsCurrent { get; }

        public string Name { get; protected set; }

        protected bool _needAttachment;
        public bool NeedAttachment
        {
            get => _needAttachment;
            set
            {
                _needAttachment = value;
                Approving.Recalc();
            }
        }

        internal int Order { get; set; }

        protected virtual string DefaultName => "Согласующий";

#nullable disable
        protected AbstractApprovingStage() { }
#nullable enable

        protected internal AbstractApprovingStage(AbstractApproving<TApprover> approving, TApprover approver, string? name, bool needAttachment)
        {
            Approver = approver;
            Approving = approving;
            Name = name ?? DefaultName;
            NeedAttachment = needAttachment;
        }
    }
}

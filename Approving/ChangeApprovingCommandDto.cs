namespace Approving
{

    public class ChangeApprovingStageCommandDto
    {
        public class ApproverDto
        {
            public required int ApproverId { get; set; }

            public int? TypeId { get; set; }
        }

        public int Id { get; set; }

        public required ApproverDto Approver { get; set; }

        public string? Name { get; set; }

        public bool NeedAttachment { get; set; }
    }
}

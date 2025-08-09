using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Approving
{
    public interface IApprovingRepository
    {
        public Task CreateAsync<TApprover>(AbstractApproving<TApprover> approving)
            where TApprover : IApprover;
    }
}

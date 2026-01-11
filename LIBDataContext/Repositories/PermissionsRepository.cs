using LIBDataCore;
using LIBDomainEntities;

namespace LIBDataContext.Repositories
{
    public class PermissionsRepository : Repository<Permissions>
    {
        public PermissionsRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.UnitOfWork = unitOfWork;
        }
    }
}
using LIBDataCore;
using LIBDomainEntities;

namespace LIBDataContext.Repositories
{
    public class PermissionTypesRepository : Repository<PermissionTypes>
    {
        public PermissionTypesRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.UnitOfWork = unitOfWork;
        }
    }
}
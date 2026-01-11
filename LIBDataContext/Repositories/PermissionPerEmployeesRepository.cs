using LIBDataCore;
using LIBDomainEntities;

namespace LIBDataContext.Repositories
{
    public class PermissionPerEmployeesRepository : Repository<PermissionPerEmployees>
    {
        public PermissionPerEmployeesRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.UnitOfWork = unitOfWork;
        }
    }
}
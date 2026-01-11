using LIBDataCore;
using LIBDomainEntities;

namespace LIBDataContext.Repositories
{
    public class EmployeesRepository : Repository<Employees>
    {
        public EmployeesRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.UnitOfWork = unitOfWork;
        }
    }
}
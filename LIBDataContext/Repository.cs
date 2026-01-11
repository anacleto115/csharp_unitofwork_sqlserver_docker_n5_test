using LIBDataCore;
using LIBDomainContext;
using System;
using System.Data.Entity;
using System.Linq;

namespace LIBDataContext
{
    public class Repository<T> : IRepository<T> where T : class
    {
        public Repository(IUnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
                throw new ArgumentNullException("unitOfWork");

            UnitOfWork = unitOfWork;
        }

        private IDbSet<T> _objectset;

        public IDbSet<T> ObjectSet
        {
            get
            {
                if (_objectset == null)
                    _objectset = ((DbContext)UnitOfWork.Context).Set<T>();
                return _objectset;
            }
        }

        public IUnitOfWork UnitOfWork { get; set; }

        public IQueryable<T> All()
        {
            return ObjectSet.AsQueryable();
        }

        public IQueryable<T> Where(Func<T, bool> expression)
        {
            return ObjectSet.Where(expression).AsQueryable();
        }

        public void Add(T entity)
        {
            ObjectSet.Add(entity);
        }

        public void Delete(T entity)
        {
            ObjectSet.Attach(entity);
            ObjectSet.Remove(entity);
        }

        public void Update(T entity)
        {
            ObjectSet.Attach(entity);
            ((DbContext)UnitOfWork.Context).Entry(entity).State = EntityState.Modified;
        }

        public T FindById(Func<T, bool> expression)
        {
            return ObjectSet.Single(expression);
        }

        public void Detached(T entity)
        {
            ((DbContext)UnitOfWork.Context).Entry(entity).State = EntityState.Detached;
        }

        public void SaveChanges()
        {
            ((DbContext)UnitOfWork.Context).SaveChanges();
        }
    }
}

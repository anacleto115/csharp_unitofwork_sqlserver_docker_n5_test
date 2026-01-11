using System;
using System.Linq;

namespace LIBDomainContext
{
    public interface IRepository<T>
    {
        IQueryable<T> All();
        IQueryable<T> Where(Func<T, bool> expression);
        void Add(T entity);
        void Delete(T entity);
        void Update(T entity);
        T FindById(Func<T, bool> expression);
        void SaveChanges();
        void Detached(T entity);
    }
}
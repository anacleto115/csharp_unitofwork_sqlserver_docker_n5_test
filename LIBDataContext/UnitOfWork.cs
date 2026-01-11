using LIBDataContext.Core;
using LIBDataCore;
using LIBUtilities;
using System.Data.Entity;

namespace LIBDataContext
{
    public class UnitOfWork : IUnitOfWork
    {
        public UnitOfWork(IConfigurationManager iConfigurationManager)
        {
            Context = new DBUsersModel(iConfigurationManager.AppSetting("ModelEntities"));
        }

        public object Context { get; set; }

        public void BDConnection(string connection)
        {
            Context = new DBUsersModel(connection);
        }

        public bool LazyLoadingEnabled
        {
            get { return ((DbContext)Context).Configuration.LazyLoadingEnabled; }
            set { ((DbContext)Context).Configuration.LazyLoadingEnabled = value; }
        }

        public bool ProxyCreationEnabled
        {
            get { return ((DbContext)Context).Configuration.ProxyCreationEnabled; }
            set { ((DbContext)Context).Configuration.ProxyCreationEnabled = value; }
        }

        public void Commit()
        {
            ((DbContext)Context).SaveChanges();
        }

        public void Disconnect()
        {
            if (Context != null)
                ((DbContext)Context).Dispose();
            Context = null;
        }
    }
}

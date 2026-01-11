using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LIBDomainEntities
{
    public partial class PermissionPerEmployees
    {
        [Key] public virtual int Id { get; set; }
        public virtual int Permission { get; set; }
        public virtual int Employee { get; set; }
        public virtual DateTime CreateDate { get; set; }

        [ForeignKey("Permission")] 
        public virtual Permissions Permissions { get; set; }
        [ForeignKey("Employee")] 
        public virtual Employees Employees { get; set; }
    }
}

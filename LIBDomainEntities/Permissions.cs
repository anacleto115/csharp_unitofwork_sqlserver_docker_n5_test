using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LIBDomainEntities
{
    public partial class Permissions
    {
        [Key] public virtual int Id { get; set; }
        public virtual string Name { get; set; }
        public virtual string Description { get; set; }
        public virtual int PermissionType { get; set; }
        public virtual string Item { get; set; }
        public virtual string Value { get; set; }
        public virtual DateTime CreateDate { get; set; }

        [ForeignKey("PermissionType")] 
        public virtual PermissionTypes PermissionTypes { get; set; }
        [NotMapped]
        public virtual ICollection<PermissionPerEmployees> PermissionPerEmployees { get; set; }
    }
}

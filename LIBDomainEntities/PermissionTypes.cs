using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LIBDomainEntities
{
    public partial class PermissionTypes
    {
        [Key] public virtual int Id { get; set; }
        public virtual string Name { get; set; }
        public virtual string Value { get; set; }
        public virtual DateTime CreateDate { get; set; }

        [NotMapped]
        public virtual ICollection<Permissions> Permissions { get; set; }
    }
}

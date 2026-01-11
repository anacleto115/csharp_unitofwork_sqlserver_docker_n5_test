using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LIBDomainEntities
{
    public partial class Employees
    {
        [Key] public virtual int Id { get; set; }
        public virtual string SSN { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string MiddleName { get; set; }
        public virtual string LastName { get; set; }
        public virtual string FamilyName { get; set; }
        public virtual string Email { get; set; }
        public virtual string Password { get; set; }
        public virtual DateTime CreateDate { get; set; }

        [NotMapped] 
        public virtual ICollection<PermissionPerEmployees> PermissionPerEmployees { get; set; }
    }
}

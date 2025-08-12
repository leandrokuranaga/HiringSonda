using HiringSonda.Domain.UserAggregate.Entity;
using HiringSonda.Domain.UserAggregate.ValueObjects;

namespace HiringSonda.Domain.UserAggregate
{
    public class User : Abp.Domain.Entities.Entity
    {
        public string FullName { get; set; }
        public UTCDate BirthDate { get; set; }
        public CPF CPF { get; set; }
        public Email Email { get; set; }
        public virtual Address AddressUser { get; set; }
    }
}

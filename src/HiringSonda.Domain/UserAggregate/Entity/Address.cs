using HiringSonda.Domain.UserAggregate.ValueObjects;

namespace HiringSonda.Domain.UserAggregate.Entity
{
    public class Address : Abp.Domain.Entities.Entity
    {
        public int UserID { get; set; }
        public CEP CEP { get; set; }
        public string Street { get; set; }
        public string Complement { get; set; }
        public string Neighborhood { get; set; }
        public string City { get; set; }
        public string State { get; set; }

        public virtual User User { get; set; }
    }
}

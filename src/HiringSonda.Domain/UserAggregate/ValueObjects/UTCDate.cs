using Abp.Domain.Values;
using System.Collections.Generic;

namespace HiringSonda.Domain.UserAggregate.ValueObjects
{
    public class UTCDate : ValueObject
    {
        protected override IEnumerable<object> GetAtomicValues()
        {
            throw new System.NotImplementedException();
        }
    }
}

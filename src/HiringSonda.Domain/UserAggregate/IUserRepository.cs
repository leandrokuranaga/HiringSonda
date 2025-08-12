using HiringSonda.Infra.Repository;
using System.Threading.Tasks;

namespace HiringSonda.Domain.UserAggregate
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User> GetAddressById(int id);
    }
}

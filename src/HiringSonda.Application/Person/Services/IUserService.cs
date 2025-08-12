using HiringSonda.Application.Person.Models.Response;
using HiringSonda.Domain.UserAggregate;

namespace HiringSonda.Application.Person.Services
{
    public interface IUserService
    {
        public Task<IEnumerable<UserResponse>> GetAllUsers();
        public Task<User> GetUser(int id);
        public Task RegisterAddress(User user);
        public Task<User> GetAddressById(int id);

    }
}

using HiringSonda.Application.Person.Models.Response;
using HiringSonda.Domain.UserAggregate;

namespace HiringSonda.Application.Person.Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        public Task<User> GetAddressById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<UserResponse>> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public Task<User> GetUser(int id)
        {
            throw new NotImplementedException();
        }

        public Task RegisterAddress(User user)
        {
            throw new NotImplementedException();
        }
    }
}

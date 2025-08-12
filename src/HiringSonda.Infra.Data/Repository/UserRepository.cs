using HiringSonda.Domain.UserAggregate;

namespace HiringSonda.Infra.Repository
{
    public class UserRepository(Context context) : BaseRepository<User>(context), IUserRepository
    {
    }
}

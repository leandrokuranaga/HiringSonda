using System.Threading.Tasks;

namespace HiringSonda.Infra.Data
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}

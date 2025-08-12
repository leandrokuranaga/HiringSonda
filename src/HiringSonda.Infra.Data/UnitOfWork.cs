using System.Threading.Tasks;

namespace HiringSonda.Infra.Data
{
    public class UnitOfWork(Context context) : IUnitOfWork
    {
        public async Task CommitAsync()
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}

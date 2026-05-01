using PayTableCrudMvcApp.Models;

namespace PayTableCrudMvcApp.Repositories;

public interface IPayTableRepository
{
    Task<IReadOnlyList<PayTable>> GetAllAsync();
    Task<PayTable?> GetByIdAsync(int id);
    Task<int> CreateAsync(PayTable payTable);
    Task<bool> UpdateAsync(PayTable payTable);
    Task<bool> DeleteAsync(int id);
}

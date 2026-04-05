using SV22T1020606.Models.Common;
using SV22T1020606.Models.Partner;

namespace SV22T1020606.DataLayers.Interfaces
{
    public interface ICustomerRepository: IGenericRepository<Customer>
    {
        Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input);
        Task<Customer?> GetAsync(int id);
        Task<int> AddAsync(Customer data);
        Task<bool> UpdateAsync(Customer data);
        Task<bool> DeleteAsync(int id);
        Task<bool> IsUsedAsync(int id);
        Task<bool> ValidateEmailAsync(string email, int id = 0);
    }
}
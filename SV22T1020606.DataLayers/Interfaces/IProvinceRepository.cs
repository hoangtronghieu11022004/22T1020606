using SV22T1020606.Models.Common;
using SV22T1020606.Models.DataDictionary;

namespace SV22T1020606.DataLayers.Interfaces
{
    public interface IProvinceRepository : IDataDictionaryRepository<Province>
    {
        Task<List<Province>> ListAsync(); // Khai báo ListAsync ở đây
    }
}
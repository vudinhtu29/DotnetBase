using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MISA.WEB26.Common.Base;
using MISA.WEB26.Common.Model;

namespace MISA.WEB26.BL.Interfaces
{
    public interface IBaseBL<BaseModel>
    {
        public Task<IEnumerable<BaseModel>> GetAll();
        public Task<BaseModel> GetById(Guid modelId);
        public Task<int> Insert(BaseModel baseModel);
        public Task<int> Update(BaseModel baseModel);
        public Task<int> Delete(Guid id);
        public Task<int> DeleteMultiple(List<Guid> ids);
        public Task<IEnumerable<BaseModel>> SearchByEmployeeCode(string? keyword);
        public Task<List<BaseEntity>> SaveData(List<BaseEntity> baseModels);
        public Task<PagingResult<BaseModel>> GetPaging(PagingRequest request);
        public Task<PagingResult<BaseModel>> GetFilterPaging(FilterPagingRequest request);
    }
}

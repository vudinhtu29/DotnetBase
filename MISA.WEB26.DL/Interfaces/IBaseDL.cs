using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MISA.WEB26.Common.Model;

namespace MISA.WEB26.DL.Interfaces
{
    public interface IBaseDL<BaseModel>
    {
        public Task<IEnumerable<BaseModel>> GetAll();
        public Task<BaseModel> GetByID(Guid Id);
        public Task<int> Insert(BaseModel baseModel);
        public Task<int> Update(BaseModel baseModel);
        public Task<int> Delete(Guid id);
        public Task<int> DeleteMultiple(List<Guid> ids);
        public Task<bool> CheckDuplicate(string propName, object value,BaseModel model);

        public Task<IEnumerable<BaseModel>> SearchByEmployeeCode(string? keyword);
        public Task<object> ExecuteCommandText(string commandText, DynamicParameters param);
        public Task<PagingResult<BaseModel>> GetPaging(PagingRequest request);
        public Task<PagingResult<BaseModel>> GetFilterPaging(FilterPagingRequest request);
    }
}

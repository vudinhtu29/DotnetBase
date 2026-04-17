using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MISA.WEB26.BL.Interfaces;
using MISA.WEB26.Common.Attributes;
using MISA.WEB26.Common.Base;
using MISA.WEB26.Common.Extension;
using MISA.WEB26.Common.Model;
using MISA.WEB26.DL.Interfaces;

namespace MISA.WEB26.BL.Base
{
    public class BaseBL<BaseModel> : IBaseBL<BaseModel>
    {

        #region Contructor
        private IBaseDL<BaseModel> _baseDL;
        public BaseBL(IBaseDL<BaseModel> baseDL)
        {
            _baseDL = baseDL;
        }
        #endregion

        #region Save data
        /// <summary>
        /// hamf save 
        /// </summary>
        /// <returns></returns>
        public async Task<List<BaseEntity>> SaveData(List<BaseEntity> baseModels)
        {
            //cần biết bản ghi nào làm gì để gọi hàm tương ứng trong DL
            if (baseModels?.Count > 0)
            {
                await BeforeSave(baseModels);
                var rowInserts = baseModels.Where(x => x.State == Common.Enums.ModelState.Insert || x.State == Common.Enums.ModelState.Update).ToList();
                var rowDeleteds = baseModels.Where(x => x.State == Common.Enums.ModelState.Delete).ToList();
                var param = new DynamicParameters();
                //var command = BuildQueryStringInsertUpdate(rowInserts, ref param);
                if (rowInserts.Count() > 0)
                {
                    var command = BuildQueryStringInsertUpdate(rowInserts, ref param);
                    await _baseDL.ExecuteCommandText(command, param);
                }
                if (rowDeleteds.Count() > 0)
                {
                    var commandDelete = BuildQueryStringDelete(rowDeleteds, ref param);
                    await _baseDL.ExecuteCommandText(commandDelete, param);
                }

            }
            return new List<BaseEntity>();
        }
        #endregion

        #region Build query Thêm mới và sửa
        /// <summary>
        /// hàm build query logic thêm sửa xoá
        /// </summary>
        /// <returns></returns>
        public string BuildQueryStringInsertUpdate(List<BaseEntity> baseModels, ref DynamicParameters param)
        {
            StringBuilder sql = new StringBuilder();
            var tableName = baseModels[0].GetType().GetTableNameOnly();
            var columnKey = baseModels[0].GetType().GetPrimaryKeyType();
            var columns = baseModels[0].GetType().GetAllColumns();

            sql.Append($"INSERT INTO `{tableName}` ({string.Join(",", columns)}) VALUES");
            bool isFirst = true;
            int count = 0;
            foreach (var baseModel in baseModels)
            {
                Guid.TryParse(baseModel.GetValue(columnKey) + "", out Guid keyValue);
                if (keyValue == null || keyValue == Guid.Empty)
                {
                    keyValue = Guid.NewGuid();
                }
                count++;
                if (isFirst)
                {
                    sql.AppendLine($"({"@" + string.Join($"_{count},@", columns)}_{count})");
                }
                else
                {
                    sql.AppendLine($",({"@" + string.Join($"_{count},@", columns)}_{count})");
                }
                //add param
                foreach (var column in columns)
                {
                    if (columnKey == column)
                    {
                        param.Add($"@{column}_{count}", (Guid)baseModel.GetValue(column));
                    }
                    else
                    {
                        param.Add($"@{column}_{count}", baseModel.GetValue(column));
                    }
                }
            }
            var columnsUpdate = columns.FindAll(x => x != columnKey).Select(x => { return $"{x} = VALUES(`{x}`)"; });
            sql.Append($"ON DUPLICATE KEY UPDATE {string.Join(", ", columnsUpdate)}");
            return sql.ToString();
        }
        #endregion

        #region Build query xoá
        public string BuildQueryStringDelete(List<BaseEntity> baseModel, ref DynamicParameters param)
        {
            StringBuilder sql = new StringBuilder();
            var tableName = baseModel[0].GetType().GetTableNameOnly();
            var columnKey = baseModel[0].GetType().GetPrimaryKeyType();
            sql.Append($"DELETE FROM `{tableName}` WHERE `{columnKey}` IN(");
            int count = 0;
            foreach (var item in baseModel)
            {
                count++;
                var paramName = $"@Id_{count}";
                sql.Append(count == 1 ? paramName : $", {paramName}");
                param.Add(paramName, item.GetValue(columnKey));
            }
            sql.Append(")");
            return sql.ToString();
        }
        #endregion

        #region Xử lí dữ liệu trước khi lưu vào db
        /// <summary>
        /// xử lí trước khi lưu dữ liệu vào database
        /// </summary>
        /// <returns></returns>
        public virtual async Task BeforeSave(List<BaseEntity> baseEntities)
        {
            foreach (var baseEntity in baseEntities)
            {
                baseEntity.ModifiedBy = "Admin";
                baseEntity.ModifiedDate = DateTime.Now;
                baseEntity.CreatedBy = "Admin";
                baseEntity.CreatedDate = DateTime.Now;
            }
        }
        #endregion

        #region Lấy tất cả bản ghi
        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns></returns>
        public Task<IEnumerable<BaseModel>> GetAll()
        {
            var res = _baseDL.GetAll();
            return res;
        }
        #endregion

        #region Lấy bản ghi theo id
        /// <summary>
        /// Lấy bản ghi theo id
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public Task<BaseModel> GetById(Guid modelId)
        {
            var res = _baseDL.GetByID(modelId);
            return res;
        }
        #endregion

        #region Thêm bản ghi mới
        /// <summary>
        /// Thêm mới bản ghi
        /// </summary>
        /// <param name="baseModel"></param>
        /// <returns></returns>
        public async Task<int> Insert(BaseModel baseModel)
        {
            var isValid = await ValidateBusiness(baseModel);
            if (!isValid)
            {
                throw new Exception();
            }
            var res = await _baseDL.Insert(baseModel);
            return res;
        }
        #endregion

        #region Sửa bản ghi
        /// <summary>
        /// Cập nhật bản ghi
        /// </summary>
        /// <param name="baseModel"></param>
        /// <returns></returns>
        public async Task<int> Update(BaseModel baseModel)
        {
            var isValid = await ValidateBusiness(baseModel);
            if (!isValid)
            {
                throw new Exception();
            }
            var res = await _baseDL.Update(baseModel);
            return res;
        } 
        #endregion

        #region Xoá 1 bản ghi theo proc
        /// <summary>
        ///     Xóa bản ghi
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<int> Delete(Guid id)
        {
            return await _baseDL.Delete(id);
        } 
        #endregion

        #region Xoá nhiều truyền proc
        /// <summary>
        /// Xóa nhiều bản ghi
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<int> DeleteMultiple(List<Guid> ids)
        {
            return await _baseDL.DeleteMultiple(ids);
        } 
        #endregion

        #region Validate dữ liệu đầu vào
        /// <summary>
        /// Hàm validate nghiệp vụ khi thêm mới
        /// </summary>
        /// <param name="baseModel"></param>
        /// <returns></returns>
        public async Task<bool> ValidateBusiness(BaseModel baseModel)
        {
            var result = true;
            //validate check trùng
            result = await ValidateCheckDuplicate(baseModel);

            //validate các nghiệp vụ khác
            return result;
        }

        /// <summary>
        /// validate trùng lặp các trường
        /// </summary>
        /// <param name="baseModel"></param>
        /// <returns></returns>
        public async Task<bool> ValidateCheckDuplicate(BaseModel baseModel)
        {
            var listProperties = typeof(BaseModel).GetProperties();
            foreach (var property in listProperties)
            {
                var attr = Attribute.GetCustomAttribute(property, typeof(CheckDuplicateAttribute)) as CheckDuplicateAttribute;
                if (attr == null)
                {
                    continue;
                }
                //lấy ra giá trị để check trùng
                var value = property.GetValue(baseModel);

                //thực hiện check trùng trong database
                var res = await _baseDL.CheckDuplicate(property.Name, value, baseModel);

                if (res == true)
                {
                    throw new Exception(attr.ErrorMessage);
                }
            }
            return true;
        }
        #endregion

        #region Tìm kiếm chưa có phân trang
        public async Task<IEnumerable<BaseModel>> SearchByEmployeeCode(string? keyword)
        {
            var res = await _baseDL.SearchByEmployeeCode(keyword);
            return res;
        }
        #endregion

        #region Phân trang tìm kiếm
        /// <summary>
        /// Tìm kiếm có phân trang
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<PagingResult<BaseModel>> GetPaging(PagingRequest request)
        {
            var res = await _baseDL.GetPaging(request);
            return res;
        }
        #endregion


        #region Filter
        public async Task<PagingResult<BaseModel>> GetFilterPaging(FilterPagingRequest request)
        {
            return await _baseDL.GetFilterPaging(request);
        } 
        #endregion
    }
}

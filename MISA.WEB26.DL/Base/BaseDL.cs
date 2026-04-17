using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MISA.WEB26.Common.Extension;
using MISA.WEB26.Common.Model;
using MISA.WEB26.Common.ProcedureName;
using MISA.WEB26.Common.QueryBuilder;
using MISA.WEB26.Common.Resources;
using MISA.WEB26.DL.Interfaces;
using MySqlConnector;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MISA.WEB26.DL.Base
{
    public class BaseDL<BaseModel> : IBaseDL<BaseModel>
    {
        private string connectionString = "server=localhost;port=3306;database=mf2135;user=root;password=123456;";

        #region Lấy tất cả bản ghi
        public async Task<IEnumerable<BaseModel>> GetAll()
        {
            string storeProcedure = string.Format(ProcedureName.GetAll, typeof(BaseModel).Name);
            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.QueryAsync<BaseModel>(storeProcedure, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Lấy theo id
        public async Task<BaseModel> GetByID(Guid Id)
        {
            string className = typeof(BaseModel).Name;
            string storeProcedure = string.Format(ProcedureName.GetByID, typeof(BaseModel).Name);
            var param = new DynamicParameters();
            param.Add($"p_{className}Id", Id);
            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.QueryFirstOrDefaultAsync<BaseModel>(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Thêm bản ghi mới
        public async Task<int> Insert(BaseModel baseModel)
        {
            string className = typeof(BaseModel).Name;
            string storeProcedure = string.Format(ProcedureName.Insert, typeof(BaseModel).Name);
            var param = new DynamicParameters();
            var listProperties = typeof(BaseModel).GetProperties();
            foreach (var property in listProperties)
            {
                param.Add($"p_{property.Name}", property.GetValue(baseModel));
            }
            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.ExecuteAsync(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Cập nhật bản ghi
        public async Task<int> Update(BaseModel baseModel)
        {
            string className = typeof(BaseModel).Name;
            string storeProcedure = string.Format(ProcedureName.Update, className);
            var param = new DynamicParameters();
            var listProperties = typeof(BaseModel).GetProperties();

            foreach (var property in listProperties)
            {
                param.Add($"p_{property.Name}", property.GetValue(baseModel));
            }

            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.ExecuteAsync(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Xoá 1 bản ghi
        public async Task<int> Delete(Guid id)
        {
            string className = typeof(BaseModel).Name;
            string storeProcedure = string.Format(ProcedureName.Delete, className);

            var param = new DynamicParameters();
            param.Add($"p_{className}ID", id);

            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.ExecuteAsync(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Xoá nhiều bản ghi
        public async Task<int> DeleteMultiple(List<Guid> ids)
        {
            string className = typeof(BaseModel).Name;
            string storeProcedure = string.Format(ProcedureName.DeleteMultiple, className);
            var param = new DynamicParameters();
            var idsString = string.Join(",", ids);
            param.Add($"p_{className}Ids", idsString);
            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.ExecuteAsync(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Validate dữ liệu đầu vào
        /// <summary>
        /// check trùng dữ liệu trong database
        /// </summary>
        /// <param name="propName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task<bool> CheckDuplicate(string propName, object value, BaseModel model)
        {
            string className = typeof(BaseModel).Name;
            string storeProcedure = string.Format(ProcedureName.CheckDuplicate, className, propName);
            var param = new DynamicParameters();

            //lấy ra thuộc tính là khoá chính của BaseModel
            var primaryKeyName = "";
            object primaryKeyValue = null;
            var listProperties = typeof(BaseModel).GetProperties();
            foreach (var property in listProperties)
            {
                var isPrimaryKey = Attribute.IsDefined(property, typeof(KeyAttribute));//check xem prop trong base model có được khai báo key không
                if (isPrimaryKey)
                {
                    primaryKeyName = property.Name;
                    primaryKeyValue = property.GetValue(model);
                }
            }
            param.Add($"p_{propName}", value);

            //gán thêm khoá chính vào param nếu có
            if (string.IsNullOrEmpty(primaryKeyName))
            {
                throw new Exception(ResourceVN.NotFoundPrimaryKey);
            }
            param.Add($"p_{primaryKeyName}", primaryKeyValue);

            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.QueryFirstOrDefaultAsync<int>(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res > 0;
            }
        }
        #endregion

        #region Tìm kiếm
        public async Task<IEnumerable<BaseModel>> SearchByEmployeeCode(string? keyword)
        {
            string className = typeof(BaseModel).Name;
            string fieldName = "EmployeeCode";
            //string fieldName1 = typeof(BaseModel).GetProperties().GetType().Name;
            string storeProcedure = string.Format(ProcedureName.SearchByEmployeeCode,className,fieldName);
            var param = new DynamicParameters();
            param.Add($"p_{className}Code", keyword);
            using(var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.QueryAsync<BaseModel>(storeProcedure, param, commandType: CommandType.StoredProcedure);
                return res;
            }
        }
        #endregion

        #region Run query
        /// <summary>
        /// 
        /// hàm thực hiện 
        /// </summary>
        /// <returns></returns>
        public async Task<object> ExecuteCommandText(string commandText, DynamicParameters param)
        {
            using (var cnn = new MySqlConnection(connectionString))
            {
                var res = await cnn.QueryAsync(commandText, param, commandType: CommandType.Text);
                return res;
            }
        }
        #endregion

        #region Phân trang tìm kiếm
        public async Task<PagingResult<BaseModel>> GetPaging(PagingRequest request)
        {
            var tableName = typeof(BaseModel).GetTableNameOnly();
            var allColumns = typeof(BaseModel).GetAllColumns();
            var stringColumns = typeof(BaseModel).GetStringColumns();
            var sqlWhere = new StringBuilder(" WHERE 1 = 1 ");
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(request.Keyword) && stringColumns.Any())
            {
                sqlWhere.Append(" AND (");

                for (int i = 0; i < stringColumns.Count; i++)
                {
                    var column = stringColumns[i];
                    sqlWhere.Append($"`{column}` LIKE @Keyword");

                    if (i < stringColumns.Count - 1)
                    {
                        sqlWhere.Append(" OR ");
                    }
                }
                sqlWhere.Append(")");
                parameters.Add("@Keyword", $"%{request.Keyword.Trim()}%");
            }

            if (request.PageNumber <= 0)
            {
                request.PageNumber = 1;
            }

            if (request.PageSize <= 0)
            {
                request.PageSize = 20;
            }

            var offset = (request.PageNumber - 1) * request.PageSize;
            parameters.Add("@Offset", offset);
            parameters.Add("@PageSize", request.PageSize);
            var sqlCount = $@"SELECT COUNT(*) FROM `{tableName}` {sqlWhere}";
            var sqlData = $@"SELECT {string.Join(",", allColumns.Select(c => $"`{c}`"))} FROM `{tableName}` {sqlWhere} LIMIT @OFFSET,@PageSize";
            using (var cnn = new MySqlConnection(connectionString))
            {
                var totalRecord = await cnn.ExecuteScalarAsync<int>(sqlCount, parameters);
                var data = (await cnn.QueryAsync<BaseModel>(sqlData, parameters)).ToList();

                return new PagingResult<BaseModel>
                {
                    TotalRecord = totalRecord,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalPage = (int)Math.Ceiling((double)totalRecord / request.PageSize),
                    Data = data
                };
            };
         
        }
        #endregion

        #region Filter theo cột
        public async Task<PagingResult<BaseModel>> GetFilterPaging(FilterPagingRequest request)
        {
            var tableName = typeof(BaseModel).GetTableNameOnly();
            var allColumns = typeof(BaseModel).GetAllColumns();

            var parametersForCount = new DynamicParameters();
            var parametersForData = new DynamicParameters();

            var sqlWhereCount = SqlFilterBuilder.BuildWhereClause<BaseModel>(request, ref parametersForCount);
            var sqlWhereData = SqlFilterBuilder.BuildWhereClause<BaseModel>(request, ref parametersForData);
            var sqlOrder = SqlFilterBuilder.BuildOrderByClause<BaseModel>(request);
            var sqlPaging = SqlFilterBuilder.BuildPagingClause(request, ref parametersForData);

            var sqlCount = $@"SELECT COUNT(*) FROM `{tableName}`{sqlWhereCount};";
            var sqlData = $@"SELECT {string.Join(",", allColumns.Select(c => $"`{c}`"))} FROM `{tableName}`{sqlWhereData}{sqlOrder}{sqlPaging};";
            using (var cnn = new MySqlConnection(connectionString))
            {
                var totalRecord = await cnn.ExecuteScalarAsync<int>(sqlCount, parametersForCount);
                var data = (await cnn.QueryAsync<BaseModel>(sqlData, parametersForData)).ToList();

                return new PagingResult<BaseModel>
                {
                    TotalRecord = totalRecord,
                    PageSize = request.Limit,
                    PageNumber = request.Limit == 0 ? 1 : (request.Offset / request.Limit) + 1,
                    TotalPage = request.Limit == 0 ? 1 : (int)Math.Ceiling((double)totalRecord / request.Limit),
                    Data = data
                };
            }
        } 
        #endregion

        #region Build query filter
        public string BuildQueryStringFilterPaging(FilterPagingRequest request, ref DynamicParameters param)
        {
            var tableName = typeof(BaseModel).GetTableNameOnly();
            var allColumns = typeof(BaseModel).GetAllColumns();

            var sql = new StringBuilder();
            var sqlWhere = SqlFilterBuilder.BuildWhereClause<BaseModel>(request, ref param);
            var sqlOrder = SqlFilterBuilder.BuildOrderByClause<BaseModel>(request);
            var sqlPaging = SqlFilterBuilder.BuildPagingClause(request, ref param);

            sql.Append($@"SELECT {string.Join(",", allColumns.Select(c => $"`{c}`"))}FROM `{tableName}`{sqlWhere}{sqlOrder} {sqlPaging};");
            return sql.ToString();
        }
        public string BuildQueryStringCountFilter(FilterPagingRequest request, ref DynamicParameters param)
        {
            var tableName = typeof(BaseModel).GetTableNameOnly();
            var sqlWhere = SqlFilterBuilder.BuildWhereClause<BaseModel>(request, ref param);

            return $@"SELECT COUNT(*) FROM `{tableName}`{sqlWhere};";
        } 
        #endregion
    }
}

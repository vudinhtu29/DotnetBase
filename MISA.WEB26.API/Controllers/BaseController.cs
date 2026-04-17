using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.WEB26.BL.Interfaces;
using MISA.WEB26.Common.Base;
using MISA.WEB26.Common.Enums;
using MISA.WEB26.Common.Extension;
using MISA.WEB26.Common.Model;
using MISA.WEB26.Common.Resources;

namespace MISA.WEB26.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<BaseModel> : ControllerBase
    {
        #region Contructor
        protected IBaseBL<BaseModel> _baseBL;
        public BaseController(IBaseBL<BaseModel> baseBL)
        {
            _baseBL = baseBL;
        }
        #endregion

        #region API Lấy ra tất cả bản ghi
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var res = await _baseBL.GetAll();
                if (res != null)
                {
                    return Ok(res);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }
        #endregion

        #region API Lấy ra theo ID
        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetById(Guid employeeId)
        {
            try
            {
                var res = await _baseBL.GetById(employeeId);
                if (res != null)
                {
                    return Ok(res);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }
        #endregion

        #region API Tạo mới
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] BaseModel baseModel)
        {
            try
            {
                BaseEntity baseEnitity = (BaseEntity)(object)baseModel;
                baseEnitity.State = Common.Enums.ModelState.Insert;
                var res = await _baseBL.SaveData(new List<BaseEntity>() { baseEnitity });

                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }
        #endregion

        #region API Sửa
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] BaseModel baseModel)
        {
            try
            {
                BaseEntity baseEnitity = (BaseEntity)(object)baseModel;
                baseEnitity.State = Common.Enums.ModelState.Update;
                var res = await _baseBL.SaveData(new List<BaseEntity>() { baseEnitity });
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        } 
        #endregion

        #region Delete Dapper
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(Guid id)
        //{
        //    try
        //    {
        //        var res = await _baseBL.Delete(id);
        //        return Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new ErrorResult()
        //        {
        //            DevMsg = ex.Message,
        //            UserMsg = ResourceVN.Exception,
        //            MoreInfo = ex.Data
        //        });
        //    }
        //}
        //[HttpDelete]
        //public async Task<IActionResult> DeleteMultiple([FromBody] List<Guid> ids)
        //{
        //    try
        //    {
        //        var res = await _baseBL.DeleteMultiple(ids);
        //        return Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new ErrorResult()
        //        {
        //            DevMsg = ex.Message,
        //            UserMsg = ResourceVN.Exception,
        //            MoreInfo = ex.Data
        //        });
        //    }
        //} 
        #endregion

        #region Tìm kiếm
        [HttpGet("Search")]
        public async Task<IActionResult> SearchByEmployeeCode([FromQuery] string? keyword)
        {
            try
            {
                var res = await _baseBL.SearchByEmployeeCode(keyword);
                if (res != null)
                {
                    return Ok(res);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }

        #endregion

        #region Save Multiple
        [HttpPost("SaveMultipleData")]
        public async Task<IActionResult> SaveMultipleData([FromBody] List<BaseModel> baseModel)
        {
            try
            {
                List<BaseEntity> baseEnitity = baseModel.Cast<BaseEntity>().ToList();
                foreach (var item in baseEnitity)
                {
                    item.State = Common.Enums.ModelState.Update;
                }
                var res = await _baseBL.SaveData(baseEnitity);

                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }
        #endregion

        #region Xoá nhiều truyền query
        [HttpDelete("multiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] List<Guid> ids)
        {
            try
            {
                var baseEntities = new List<BaseEntity>();

                foreach (var id in ids)
                {
                    var entity = Activator.CreateInstance<BaseModel>();
                    BaseEntity baseEntity = (BaseEntity)(object)entity;
                    var keyPrimary = baseEntity.GetType().GetPrimaryKeyType();
                    var keyName = baseEntity.GetType().GetProperty(keyPrimary);
                    keyName.SetValue(baseEntity, id);
                    baseEntity.State = Common.Enums.ModelState.Delete;

                    baseEntities.Add(baseEntity);
                }
                var res = await _baseBL.SaveData(baseEntities);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }
        #endregion


        #region Phân trang 
        [HttpGet("paging")]
        public async Task<IActionResult> GetPaging([FromQuery] PagingRequest request)
        {
            try
            {
                var res = await _baseBL.GetPaging(request);
                return Ok(res);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
         }
        #endregion

        [HttpPost("filter-paging")]
        public async Task<IActionResult> GetFilterPaging([FromBody] FilterPagingRequest request)
        {
            try
            {
                var res = await _baseBL.GetFilterPaging(request);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorResult()
                {
                    DevMsg = ex.Message,
                    UserMsg = ResourceVN.Exception,
                    MoreInfo = ex.Data
                });
            }
        }

    }
}



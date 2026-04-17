using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISA.WEB26.BL.Interfaces;
using MISA.WEB26.Common.Model;

namespace MISA.WEB26.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EmployeeController : BaseController<Employee>
    {
        public EmployeeController(IBaseBL<Employee> baseBL) : base(baseBL)
        {
        }
    }
}

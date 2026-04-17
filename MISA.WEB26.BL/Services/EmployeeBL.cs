using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MISA.WEB26.BL.Base;
using MISA.WEB26.BL.Interfaces;
using MISA.WEB26.Common.Base;
using MISA.WEB26.Common.Model;
using MISA.WEB26.Common.Resources;
using MISA.WEB26.DL.Interfaces;

namespace MISA.WEB26.BL.Services
{
    public class EmployeeBL : BaseBL<Employee>, IEmployeeBL
    {
        public EmployeeBL(IBaseDL<Employee> baseDL) : base(baseDL)
        {
        }

        //protected override bool IsMale(Employee model)
        //{
        //    return model.Gender == Common.Enums.EnumGneder.Male
        //}
        public override async Task BeforeSave(List<BaseEntity> baseEntities)
        {
            await base.BeforeSave(baseEntities);
            foreach (var baseEntity in baseEntities)
            {
                if(baseEntities.Count>0 && baseEntities[0] is Employee)
                {
                    List<Employee> employees = baseEntities.Cast<Employee>().ToList();
                    //foreach (var employee in employees)
                    //{
                    //    employee.EmployeeName = $"{employee.EmployeeName}_APU";
                    //}
                }
            }
        }
    }
}

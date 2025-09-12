using mvc_03.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mvc_03.BusinessLogic.Services
{
    public interface IDepartmentService
    {
        IEnumerable<Department> GetAll();
        Department? GetById(int id);
        void Create(Department dept);
        void Edit(Department dept);
        void Remove(int id);
    }
}

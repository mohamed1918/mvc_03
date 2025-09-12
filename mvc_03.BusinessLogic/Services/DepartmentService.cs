using mvc_03.DataAccess.Models;
using mvc_03.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mvc_03.BusinessLogic.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;
        public DepartmentService(IDepartmentRepository repo) => _repo = repo;

        public IEnumerable<Department> GetAll() => _repo.GetAll();
        public Department? GetById(int id) => _repo.GetById(id);
        public void Create(Department dept) => _repo.Add(dept);
        public void Edit(Department dept) => _repo.Update(dept);
        public void Remove(int id) => _repo.Delete(id);
    }
}

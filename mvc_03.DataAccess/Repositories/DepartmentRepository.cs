using mvc_03.DataAccess.Data;
using mvc_03.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mvc_03.DataAccess.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;
        public DepartmentRepository(ApplicationDbContext context) => _context = context;

        public IEnumerable<Department> GetAll() => _context.Departments.Where(d => !d.IsDeleted);
        public Department? GetById(int id) => _context.Departments.FirstOrDefault(d => d.Id == id && !d.IsDeleted);
        public void Add(Department dept) { _context.Departments.Add(dept); _context.SaveChanges(); }
        public void Update(Department dept) { _context.Departments.Update(dept); _context.SaveChanges(); }
        public void Delete(int id)
        {
            var d = GetById(id);
            if (d != null) { d.IsDeleted = true; _context.SaveChanges(); }
        }
    }
}

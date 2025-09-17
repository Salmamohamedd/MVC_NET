using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.DepartmentModule;

namespace Demo.DataAccess.Data.Repositories.Classes
{
    // C# 12 => .NET 8 feature => Primary Constructors
    public class DepartmentRepository(ApplicationDbContext _dbContext) : IDepartmentRepository
    {
        //private readonly ApplicationDbContext _dbContext = dbContext; // inside scope

        // 1] Inject object needed
        // 2] Lifetime [Memory]

        // 5 CRUD Operations
        // GET ALL
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return _dbContext.Departments.ToList();
            }
            else
            {
                return _dbContext.Departments.AsNoTracking().ToList();
            }
        }
        // GET BY ID
        public Department? GetById(int id) => _dbContext.Departments.Find(id);

        // ADD
        public int Add(Department department)
        {
            _dbContext.Departments.Add(department);
            return _dbContext.SaveChanges();
        }

        // UPDATE
        public int Update(Department department)
        {
            _dbContext.Departments.Update(department);
            return _dbContext.SaveChanges();
        }

        // REMOVE
        public int Remove(Department department)
        {
            _dbContext.Departments.Remove(department);
            return _dbContext.SaveChanges();
        }
    }
}

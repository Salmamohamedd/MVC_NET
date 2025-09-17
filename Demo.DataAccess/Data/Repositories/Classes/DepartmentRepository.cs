using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.DepartmentModule;

namespace Demo.DataAccess.Data.Repositories.Classes
{
    // C# 12 => .NET 8 feature => Primary Constructors
    public class DepartmentRepository(ApplicationDbContext _dbContext) :GenericRepository<Department>(_dbContext), IDepartmentRepository
    {
        
    }
}

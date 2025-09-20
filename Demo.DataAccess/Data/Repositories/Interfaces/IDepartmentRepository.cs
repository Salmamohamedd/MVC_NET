using Demo.DataAccess.Models.DepartmentModule;

namespace Demo.DataAccess.Data.Repositories.Interfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        // for any method that interacts with DB and Department entity
        // Get departments with description < 20 chars
    }
}
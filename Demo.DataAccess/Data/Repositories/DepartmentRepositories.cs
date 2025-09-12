using Demo.DataAccess.Data.Contexts;

namespace Demo.DataAccess.Data.Repositories
{
    // C# 12 => .NET 8 feature => Primary Constructors
    internal class DepartmentRepositories(ApplicationDbContext _dbContext)
    {
        //private readonly ApplicationDbContext _dbContext = dbContext; // inside scope

        // 1] Inject object needed
        // 2] Lifetime [Memory]

        // 5 CRUD Operations
        // GET ALL
        // GET BY ID
        public Department? GetById(int id)
        {
            var department = _dbContext.Departments.Find(id); // Find method uses primary key
            // checks if department with this id is in local cache
            // if not, it will query the database
            // better performance than FirstOrDefault
            return department;
        }
    }
}

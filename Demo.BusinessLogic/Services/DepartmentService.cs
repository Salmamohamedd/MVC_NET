using Demo.DataAccess.Data.Repositories;
using Demo.DataAccess.Data.Contexts;

namespace Demo.BusinessLogic.Services
{
    internal class DepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        // High level modules should not depend on low level modules
        // Both should depend on abstractions

        public DepartmentService(DepartmentRepository _departmentRepository)
        {
            this._departmentRepository = _departmentRepository;
        }
        // Methods => Repository

   
    }
}

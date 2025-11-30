using SalesWebMvc.Models;

namespace SalesWebMvc.Services
{
    public class DepartmentService
    {
        private readonly SalesWebMvcContext _context;

        public DepartmentService(SalesWebMvcContext context)
        {
            _context = context;
        }

        // Busca todos os departamentos de forma assíncrona e os ordena pelo nome.
        public async Task<List<Department>> FindAllAsync()
        {
            // Usamos Task.FromResult para simular uma operação assíncrona (boa prática)
            return await Task.FromResult(_context.Department.OrderBy(x => x.Name).ToList());
        }
    }
}

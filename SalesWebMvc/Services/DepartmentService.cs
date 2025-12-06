using SalesWebMvc.Models;
using Microsoft.EntityFrameworkCore;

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
            return await _context.Department.OrderBy(x => x.Name).ToListAsync();
        }
    }
}

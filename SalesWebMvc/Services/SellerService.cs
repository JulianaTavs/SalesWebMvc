using Microsoft.EntityFrameworkCore;
using SalesWebMvc.Models;
using SalesWebMvc.Services.Exceptions;

namespace SalesWebMvc.Services
{
    public class SellerService
    {
        private readonly SalesWebMvcContext _context;

        public SellerService(SalesWebMvcContext context)
        {
            _context = context;
        }

        public async Task<List<Seller>> FindAllAsync()
        {
            return await _context.Seller.ToListAsync();
        }

        public async Task InsertAsync(Seller seller)
        {
            // A adição à memória do contexto é geralmente síncrona:
            _context.Add(seller);
            // O 'await' pausa o método de forma não-bloqueante
            // enquanto a operação de I/O de salvar no banco de dados é executada.
            await _context.SaveChangesAsync();
        }

        public async Task<Seller> FindByIdAsync(int id)
        {
            return await _context.Seller
                .Include(obj => obj.Department)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task RemoveAsync(int id)
        {
            try
            {
                var obj = await _context.Seller.FindAsync(id);

                if (obj == null)
                {
                    // Opcional: Você pode lançar uma exceção específica se o objeto não for encontrado.
                    // throw new NotFoundException("Vendedor não encontrado.");
                    return; // Se simplesmente não fizer nada se não encontrar.
                }

                _context.Seller.Remove(obj);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException e)
            {
                // Esta exceção é comum quando há dependências (chaves estrangeiras)
                // Você pode relançar uma exceção de serviço mais amigável, como:
                throw new IntegrityException("Não é possível remover o vendedor pois ele possui registros associados.");
            }
        }

        public async Task UpdateAsync(Seller obj)
        {
            // O uso de .AnyAsync é crucial para verificar a existência de forma assíncrona
            if (!await _context.Seller.AnyAsync(x => x.Id == obj.Id))
            {
                throw new NotFoundException("Id not found");
            }
            
            try
            {
                _context.Update(obj);

                // O SaveChangesAsync deve ser usado para persistência
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DbConcurrencyException(ex.Message);
            }
            
        }
    }
}

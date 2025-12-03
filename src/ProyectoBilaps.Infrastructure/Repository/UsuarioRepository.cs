using Microsoft.EntityFrameworkCore;
using ProyectoBilaps.Domain.Entities;
using ProyectoBilaps.Domain.Interfaces;
using ProyectoBilaps.Infrastructure.Data;

namespace ProyectoBilaps.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }
        
        // =====================================================
        // GET ALL
        // =====================================================
        public async Task<IEnumerable<User>> GetAll()
        {
            return await _context.Users.ToListAsync();
        }

        // =====================================================
        // GET BY ID
        // =====================================================
        public async Task<User?> GetById(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // =====================================================
        // ADD
        // =====================================================
        public async Task<User> Add(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // =====================================================
        // UPDATE
        // =====================================================
        public async Task<User> Update(User user)
        {
            var exists = await _context.Users.AnyAsync(u => u.Id == user.Id);

            if (!exists)
                throw new KeyNotFoundException("El usuario no existe.");

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

        // =====================================================
        // DELETE
        // =====================================================
        public async Task<bool> Delete(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }
        //----
        // Email 
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }
        
        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

    }
    
    

}

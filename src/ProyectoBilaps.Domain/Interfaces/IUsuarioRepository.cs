using ProyectoBilaps.Domain.Entities;

namespace ProyectoBilaps.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<User>> GetAll();
        Task<User?> GetById(int id);
        Task<User> Add(User user);
        Task<User> Update(User user);
        Task<bool> Delete(int id);
        
        Task<User?> GetByEmailAsync(string email);
        Task<User> GetByRefreshTokenAsync(string refreshToken);
    }
}
using Code1Line.Domain;

namespace Code1Line.Interfaces;

public interface IUsuarioRepository
{
    Task<IEnumerable<Usuarios>> GetAllAsync();
    Task<Usuarios?> GetByIdAsync(int id);
    Task<Usuarios?> GetByEmailAsync(string email);
    Task AddAsync(Usuarios usuario);
    Task UpdateAsync(Usuarios usuario);
    Task DeleteAsync(int id);
}

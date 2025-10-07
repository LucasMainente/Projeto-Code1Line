using Microsoft.EntityFrameworkCore;
using Code1Line.Data;
using Code1Line.Domain;
using Code1Line.Interfaces;

namespace Code1Line.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Usuarios>> GetAllAsync() =>
        await _context.Usuarios.ToListAsync();

    public async Task<Usuarios?> GetByIdAsync(int id) =>
        await _context.Usuarios.FindAsync(id);

    public async Task<Usuarios?> GetByEmailAsync(string email) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.email == email);

    public async Task AddAsync(Usuarios usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Usuarios usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var u = await _context.Usuarios.FindAsync(id);
        if (u != null)
        {
            _context.Usuarios.Remove(u);
            await _context.SaveChangesAsync();
        }
    }
}

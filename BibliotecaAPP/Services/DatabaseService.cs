using SQLite;
using BibliotecaApp.Models;

namespace BibliotecaApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    private async Task Init()
    {
        if (_db is not null)
            return;

        var ruta = Path.Combine(FileSystem.AppDataDirectory, "biblioteca.db");
        _db = new SQLiteAsyncConnection(ruta);

        await _db.CreateTableAsync<Libro>();
        await _db.CreateTableAsync<Usuario>();
        await _db.CreateTableAsync<Prestamo>();
    }

    // CRUD Libros
    public async Task<List<Libro>> GetLibrosAsync()
    {
        await Init();
        return await _db!.Table<Libro>().ToListAsync();
    }

    public async Task<int> SaveLibroAsync(Libro libro)
    {
        await Init();
        if (libro.Id != 0)
            return await _db!.UpdateAsync(libro);
        return await _db!.InsertAsync(libro);
    }

    public async Task<int> DeleteLibroAsync(Libro libro)
    {
        await Init();
        return await _db!.DeleteAsync(libro);
    }

    // CRUD Usuarios
    public async Task<List<Usuario>> GetUsuariosAsync()
    {
        await Init();
        return await _db!.Table<Usuario>().ToListAsync();
    }

    public async Task<int> SaveUsuarioAsync(Usuario usuario)
    {
        await Init();
        if (usuario.Id != 0)
            return await _db!.UpdateAsync(usuario);
        return await _db!.InsertAsync(usuario);
    }

    public async Task<int> DeleteUsuarioAsync(Usuario usuario)
    {
        await Init();
        return await _db!.DeleteAsync(usuario);
    }

    // Prestamos
    public async Task<List<Prestamo>> GetPrestamosAsync()
    {
        await Init();
        return await _db!.Table<Prestamo>().ToListAsync();
    }

    public async Task CrearPrestamoAsync(int idLibro, int idUsuario)
    {
        await Init();

        var libro = await _db!.Table<Libro>().Where(x => x.Id == idLibro).FirstOrDefaultAsync();
        if (libro is null || !libro.Disponible)
            return;

        var prestamo = new Prestamo
        {
            IdLibro = idLibro,
            IdUsuario = idUsuario,
            FechaPrestamo = DateTime.Now,
            FechaDevolucion = null
        };

        await _db.InsertAsync(prestamo);
        libro.Disponible = false;
        await _db.UpdateAsync(libro);
    }

    public async Task DevolverPrestamoAsync(Prestamo prestamo)
    {
        await Init();

        prestamo.FechaDevolucion = DateTime.Now;
        await _db!.UpdateAsync(prestamo);

        var libro = await _db.Table<Libro>().Where(x => x.Id == prestamo.IdLibro).FirstOrDefaultAsync();
        if (libro is not null)
        {
            libro.Disponible = true;
            await _db.UpdateAsync(libro);
        }
    }
}
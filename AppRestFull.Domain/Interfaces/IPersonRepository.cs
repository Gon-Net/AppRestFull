using AppRestFull.Domain.Entities;

namespace AppRestFull.Domain.Interfaces;

public interface IPersonRepository
{
    // Crear una nueva persona
    Task<Person> CreateAsync(Person persona);

    // Obtener persona por ID
    Task<Person?> GetByIdAsync(int id);

    // Obtener todas las personas
    Task<IEnumerable<Person>> GetAllAsync();

    // Obtener personas con filtros
    Task<IEnumerable<Person>> GetWithFiltersAsync(
        string? nombreCompleto = null);

    // Actualizar persona
    Task<Person> UpdateAsync(Person persona);

    // Eliminar persona (borrado lógico - desactivar)
    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);
}

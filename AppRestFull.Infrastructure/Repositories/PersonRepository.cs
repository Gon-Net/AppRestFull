using AppRestFull.Domain.Entities;
using AppRestFull.Domain.Interfaces;
using AppRestFull.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AppRestFull.Infrastructure.Repositories;

public class PersonRepository : IPersonRepository
{
    // Inyeccion de dependecias
    private readonly AppDbContext _context;

    public PersonRepository(AppDbContext context)
    {
        _context = context;
    }

    // Obtener todas las personas
    public async Task<IEnumerable<Person>> GetAllAsync()
    {
        try
        {
            return await _context.Persons
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al obtener personas: {ex.Message}", ex);
        }
    }

    // Obtener persona por ID
    public async Task<Person?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Persons.FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al obtener persona con ID {id}: {ex.Message}", ex);
        }
    }

    // Crear nueva persona
    public async Task<Person> CreateAsync(Person person)
    {
        try
        {
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();
            return person;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al crear persona: {ex.Message}", ex);
        }
    }

    // Actualizar persona existente
    public async Task<Person?> UpdateAsync(Person person)
    {
        try
        {
            var existing = await _context.Persons.FindAsync(person.Id);
            if (existing == null)
                return null;

            // Actualizar propiedades
            existing.NombreCompleto = person.NombreCompleto;
            existing.Direccion = person.Direccion;
            existing.Email = person.Email;
            existing.FechaNacimiento = person.FechaNacimiento;

            _context.Persons.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al actualizar persona con ID {person.Id}: {ex.Message}", ex);
        }
    }

    // Eliminar persona
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return false;

            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al eliminar persona con ID {id}: {ex.Message}", ex);
        }
    }

    // Verificar si existe una persona
    public async Task<bool> ExistsAsync(int id)
    {
        try
        {
            return await _context.Persons.AnyAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al verificar existencia de persona con ID {id}: {ex.Message}", ex);
        }
    }

    public Task<IEnumerable<Person>> GetWithFiltersAsync(string? nombreCompleto = null)
    {
        throw new NotImplementedException();
    }

}

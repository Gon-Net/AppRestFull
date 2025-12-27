using AppRestFull.Application.DTOs;
using AppRestFull.Domain.Entities;
using AppRestFull.Domain.Interfaces;

namespace AppRestFull.Application.UseCases;

public class PersonUseCases
{
    // Inyeccion de dependencias
    private readonly IPersonRepository _repository;

    public PersonUseCases(IPersonRepository repository)
    {
        _repository = repository;
    }

    // Obtener todas las personas
    public async Task<IEnumerable<PersonDto>> GetAllPersonsAsync()
    {
        var persons = await _repository.GetAllAsync();
        return persons.Select(p => MapToDto(p));
    }

    // Obtener persona por ID
    public async Task<PersonDto?> GetPersonByIdAsync(int id)
    {
        var person = await _repository.GetByIdAsync(id);
        if (person == null)
            return null;

        return MapToDto(person);
    }

    // Crear nueva persona
    public async Task<PersonDto> CreatePersonAsync(CreatePersonDto dto)
    {
        var person = new Person
        {
            NombreCompleto = dto.NombreCompleto,
            Direccion = dto.Direccion,
            Email = dto.Email,
            FechaNacimiento = dto.FechaNacimiento
        };

        var created = await _repository.CreateAsync(person);
        return MapToDto(created);
    }

    // Actualizar persona existente
    public async Task<PersonDto?> UpdatePersonAsync(int id, UpdatePersonDto dto)
    {
        var exists = await _repository.ExistsAsync(id);
        if (!exists)
            return null;

        var person = new Person
        {
            Id = id,
            NombreCompleto = dto.NombreCompleto,
            Direccion = dto.Direccion,
            Email = dto.Email,
            FechaNacimiento = dto.FechaNacimiento
        };

        var updated = await _repository.UpdateAsync(person);
        if (updated == null)
            return null;

        return MapToDto(updated);
    }

    // Eliminar persona
    public async Task<bool> DeletePersonAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    // Método helper para mapear Entity a DTO
    private PersonDto MapToDto(Person person)
    {
        return new PersonDto
        {
            Id = person.Id,
            NombreCompleto = person.NombreCompleto,
            Direccion = person.Direccion,
            Email = person.Email,
            FechaNacimiento = person.FechaNacimiento
        };
    }
}
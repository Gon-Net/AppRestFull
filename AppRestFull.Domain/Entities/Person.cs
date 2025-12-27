// AppRestFull.Domain/Entities/Person.cs
namespace AppRestFull.Domain.Entities
{
    public class Person
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
    }
}
using Practica1PrograWebAvanzada.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace Practica1PrograWebAvanzada.Web.ViewModels
{
    public class ClienteFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La cedula es obligatoria.")]
        public string? Cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string? Nombre { get; set; }

        [EmailAddress(ErrorMessage = "Correo invalido.")]
        public string? Correo { get; set; }

        public List<TelefonoVM> Telefonos { get; set; } = new();
    }
}


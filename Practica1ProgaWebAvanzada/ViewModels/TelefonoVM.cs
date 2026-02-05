using System.ComponentModel.DataAnnotations;

namespace Practica1PrograWebAvanzada.Web.ViewModels
{
    public class TelefonoVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El telefono no puede ir vacio.")]
        public string? Numero { get; set; }
    }
}


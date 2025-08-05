using System;
using System.ComponentModel.DataAnnotations;

namespace WebClientes.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [Display(Name = "Nombre")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es requerido")]
        [Display(Name = "Apellido")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder los 100 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es requerido")]
        [Display(Name = "DNI")]
        [StringLength(20, ErrorMessage = "El DNI no puede exceder los 20 caracteres")]
        public string DNI { get; set; } = string.Empty;

        [Display(Name = "Email")]
        [StringLength(200, ErrorMessage = "El email no puede exceder los 200 caracteres")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres")]
        public string Telefono { get; set; }

        [Display(Name = "Dirección")]
        [StringLength(500, ErrorMessage = "La dirección no puede exceder los 500 caracteres")]
        public string Direccion { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; }

        [Display(Name = "Fecha de Modificación")]
        public DateTime? FechaModificacion { get; set; }

        public bool Activo { get; set; }

        [Display(Name = "Nombre Completo")]
        public string NombreCompleto => $"{Apellido}, {Nombre}";
    }

    public class ClienteCreateModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [Display(Name = "Nombre")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es requerido")]
        [Display(Name = "Apellido")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder los 100 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es requerido")]
        [Display(Name = "DNI")]
        [StringLength(20, ErrorMessage = "El DNI no puede exceder los 20 caracteres")]
        public string DNI { get; set; } = string.Empty;

        [Display(Name = "Email")]
        [StringLength(200, ErrorMessage = "El email no puede exceder los 200 caracteres")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres")]
        public string Telefono { get; set; }

        [Display(Name = "Dirección")]
        [StringLength(500, ErrorMessage = "La dirección no puede exceder los 500 caracteres")]
        public string Direccion { get; set; }
    }
} 
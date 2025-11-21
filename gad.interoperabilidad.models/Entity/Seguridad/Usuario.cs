namespace gad.interoperabilidad.models.Entity.Seguridad
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Seguridad.Usuario")]
    public partial class Usuario
    {
        [Key]
        [StringLength(50)]
        public string User { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombres { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }

        [Required]
        [StringLength(50)]
        public string Email { get; set; }

        public DateTime Fecha { get; set; }

        public DateTime FechaUltimoCambioClave { get; set; }

        public int DiasParaCambiarClave { get; set; }

        public bool CambiaClave { get; set; }

        public bool EstaBloqueado { get; set; }

        public bool Estado { get; set; }
    }
}

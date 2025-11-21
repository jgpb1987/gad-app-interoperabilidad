using gad.interoperabilidad.models.Entity.Seguridad;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gad.interoperabilidad.dataaccess
{
    public class GadInteroperabilidadContext : DbContext
     {
        public GadInteroperabilidadContext()
                : base("name=BaseDatos")
        {
        }
        public virtual DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Seguridad.UsuarioConfiguracion.MapeoDatosUsuario(modelBuilder);
        }
    }
}

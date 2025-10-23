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
                : base("name=GadInteroperabilidadContext")
        {
        }
    }
}

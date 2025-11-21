using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gad.interoperabilidad.commons.Dto.Seguridad
{
    public class UsuarioLoginDtoParam
    {
        public string User { get; set; }
        public string Password { get; set; }
    }
    public class UsuarioLoginDtoResult
    {
        public string User { get; set; }
        public string Nombres { get; set; }

    }
}

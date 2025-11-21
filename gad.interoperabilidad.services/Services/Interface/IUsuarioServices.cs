using gad.interoperabilidad.commons.Dto.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gad.interoperabilidad.services.Services.Interface
{
    public interface IUsuarioServices
    {
        Task<UsuarioLoginDtoResult> Login(UsuarioLoginDtoParam parametro);
    }
}

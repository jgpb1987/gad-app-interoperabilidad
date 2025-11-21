using gad.interoperabilidad.commons.Dto.Seguridad;
using gad.interoperabilidad.dataaccess;
using gad.interoperabilidad.services.Services.Interface;
using gad.interoperabilidad.services.Utilitarios;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gad.interoperabilidad.services.Services.Implementation
{
    public class UsuarioServices : IUsuarioServices
    {
        public async Task<UsuarioLoginDtoResult> Login(UsuarioLoginDtoParam parametro)
        {
            UsuarioLoginDtoResult result= new UsuarioLoginDtoResult();
            try
            {
                using (var ctx = new GadInteroperabilidadContext())
                {
                    var login = ctx.Usuarios.FirstOrDefaultAsync();
                }
            }
            catch(SystemExceptionCustomized sex) { 
            
            }
            catch (Exception ex) { 
            
            }
            return result;
        }
    }
}

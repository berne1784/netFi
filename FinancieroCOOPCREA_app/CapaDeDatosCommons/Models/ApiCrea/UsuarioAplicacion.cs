using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCommons.Models.ApiCrea
{
    public class UsuarioAplicacion
    {
        public Respuesta Respuesta { get; set; }
        public Usuario Usuario { get; set; }
    }

    public class Usuario
    {
        public string id { get; set; }
        public string usuario { get; set; }
        public string codigoSucursal { get; set; }
        public string rol { get; set; }
        public string JWT { get; set; }
        public string RefreshToken { get; set; }
    }

    public class Respuesta
    {
        public string CodigoError { get; set; }
        public string Descripcion { get; set; }
        public string Mensaje { get; set; }
    }

    public class RequestUsuario
    {
        public string sUser { get; set; }
        public string sRol { get; set; }
    }
}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsMovimientosTC
/// </summary>
public class clsMovimientosTC
{
    public clsMovimientosTC()
    {

    }

    public class MesesConsultaMovimientos
    {
        public List<MesesConsulta> fechasConsulta { get; set; }
    }
    public class MesesConsulta
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Year { get; set; }
        public string Mounth { get; set; }
        public string FInicial { get; set; }
        public string FFinal { get; set; }
    }


}

//---Para login de Usuario de Aplicacion para consumir ENDPOINTS desde cualquier canal
public class UsuarioAplicacion
{
    public string id { get; set; }
    public string usuario { get; set; }
    public string codigoSucursal { get; set; }
    public string rol { get; set; }
    public string JWT { get; set; }
    public string RefreshToken { get; set; }
}

public class DatosUsuarioAplicacion
{
    public UsuarioAplicacion Usuario { get; set; }
    public clsRespuestasLogin Respuesta { get; set; }
}

public class clsRespuestasLogin : clsRespuestas
{
    public string Mensaje { get; set; }
}

public class clsRespuestas
{
    public string CodigoError { get; set; }
    public string Descripcion { get; set; }
}
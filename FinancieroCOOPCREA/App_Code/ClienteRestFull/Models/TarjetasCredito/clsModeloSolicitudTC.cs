using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsRespuestasJSON
/// </summary>

public class clsModeloSolicitudTC
{
    public VeredictoRequisitosSolicitudTC sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}

public class VeredictoRequisitosSolicitudTC
{
    public List<CumpleRequisitoPoliticaSolicitudTC> Requisitos { get; set; }
    public bool CumpleRequisitos { get; set; }
    public string MensajeNoCumple { get; set; }
    public string idConsulta { get; set; }
    public string Continua { get; set; }
    public string Veridicto { get; set; } //Indica la cantidad de requisitos cumplidos y cuales no.
}

public class clsVeredictoPolitica
{
    public VeredictoPoliticasSolicitudTC sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}

public class VeredictoPoliticasSolicitudTC
{
    public List<CumpleRequisitoPoliticaSolicitudTC> Requisitos { get; set; }
    public bool CumpleRequisitos { get; set; }
    public string MensajeNoCumple { get; set; }
    public string Veridicto { get; set; } //Indica la cantidad de requisitos cumplidos y cuales no.
    public decimal MontoAsignado { get; set; } //Monto asignada por el Modelo
    public int Score { get; set; } //Score asignado por el modelo
    public int Rating_Code { get; set; } //Valor de AAA, AA, A, ANALISTA y RECHAZADO
    public bool excepcion { get; set; } //Para identificar si la solicitud se crea con Excepcion
}

public class CumpleRequisitoPoliticaSolicitudTC
{
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public bool Cumple { get; set; }
    public string Mensaje { get; set; }
    public bool MostrarPantalla { get; set; }
    public bool Restringe { get; set; } // campo que indica si puede generar la Solicitud y se guarda en Estado Pendiente: COOPCREA.TC_SOLICITUD_TC
    public string parametrosValidaRegla { get; set; } //Solo para guardar la auditoria
}

public class RequisitosModeloTC
{
    public int orden { get; set; }
    public int codigo { get; set; }
    public string nombre { get; set; }
}

//---Objetos para manejar la informacion del Socio y realizar el analisis del Modelo de TC
public class InfoSocioModeloTC
{
    public DatosSocioModeloTC datosGenerales { get; set; }
    public SocioVinculadoModeloTC socioVinculado { get; set; }
    public SocioSentenciadoModeloTC socioSentenciado { get; set; }
}

public class DatosSocioModeloTC
{
    public int anios { get; set; }
    public int mes { get; set; }
    public int dias { get; set; }
    public string cedula { get; set; }
    public int codigoPais { get; set; }
    public string nombrePais { get; set; }
    public string tipoIdentificacion { get; set; }
    public string esEmpleadoCrea { get; set; }
    public string esGarante { get; set; }
    public string tipoPersona { get; set; }
    public decimal flujoCaja { get; set; }
    public decimal patrimonio { get; set; }
    public decimal saldoCtaCertificados { get; set; }
}

public class SocioVinculadoModeloTC
{
    public string vinculado { get; set; }
    public string conyugueVinculado { get; set; }
    public string errorVinculado { get; set; }
}

public class SocioSentenciadoModeloTC
{
    public string sentenciado { get; set; }
    public string errorSentenciado { get; set; }
}

public class clsModeloTC<Type>
{
    public Type entity { get; set; }
    public string error { get; set; }

    public static clsModeloTC<Type> Build()
    {
        return new clsModeloTC<Type>
        {
            entity = default(Type),
            error = default(string)
        };
    }
}


/// <summary>
/// Para obtener datos de la solicitud (ctas de socio, Tipo pago, Forma de pago, fecha de corte y fecha de pago)
/// </summary>

public class clsInfoSolicitudTC
{
    public InfoSolicitudTC sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}


public class InfoSolicitudTC
{
    public List<CuentasSocios> Cuentas { get; set; }
    public List<TipoPago> tipoPagos { get; set; }
    public List<FormasPagoTC> formasPagos { get; set; }
    public string FechaCorte { get; set; }
    public string FechaPago { get; set; }
}

public class TipoPago
{
    public int id { get; set; }
    public string descripcion { get; set; }
}

public class FormasPagoTC
{
    public string id { get; set; }
    public string descripcion { get; set; }
}

public class CupoSociedadConyugal
{
    public decimal cupo { get; set; }
    public string tieneTarjeta { get; set; } //Valida si tiene sociedad conyugal
}

//---Comentarios por Defualt cuando el Modelo devuelve respuesta OK
public class Comentarios5C
{
    public string codigo { get; set; }
    public string observacion { get; set; }
}

public class SociosRequestModelo
{
    public long codigoSocio { get; set; }
    public string cedula { get; set; }
}

public class MontosSolicitudTC
{
    public decimal MontoMinimo { get; set; }
    public decimal MontoMaximo { get; set; }
}

public class TramasModeloTC
{
    public string Modulo { get; set; }
    public string Request { get; set; }
    public string Response { get; set; }
}

public class CuentasSocios
{
    public string sNumeroCuenta { get; set; }
    public string sNombreCuenta { get; set; }
    public string sNombreBeneficiario { get; set; }
    public double saldo { get; set; }
}

public class InfoSocioModTC
{
    public clsInfoSocioJSON InfoSocioResult { get; set; }
    public class clsInfoSocioJSON
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public string Sexo { get; set; }
        public string Profesion { get; set; }
        public string HabilidadEspecial { get; set; }
        public string TieneSeguro { get; set; }
    }
}

public class clsEquifax360
{
    public datosEquifax360 sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }

}

public class datosEquifax360
{
    public int CodigoEquifax { get; set; }
    public int ScoreEquifax { get; set; }

}

public class clsNomPlastico
{
    public List<NombrePlastico> sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}

public class NombrePlastico
{
    public string id { get; set; }
    public string nombre { get; set; }
}

public class clsRespCreacionTCSocio
{
    public RespCreacionTCSocio sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}

public class RespCreacionTCSocio
{
    public string sCodSocio { get; set; }
    public string sCedulaSocio { get; set; }
    public string sMensaje { get; set; }
    public string sNumeroTarjetaID { get; set; }
    public string sSecuenciaCoop { get; set; }
    public string sNumeroSolicitud { get; set; }
}

public class clsDireccionSocio
{
    public DireccionSocio sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }

}

public class DireccionSocio
{
    public string sCodigoSocio { get; set; }
    public string sCodigoEmpresa { get; set; }
    public string sCodigosDireccion { get; set; } //Pais, Ciudad, Provincia, Parroquia
    public string sCallePrincipal { get; set; }
    public string sNumeracion { get; set; }
    public string sCalleSecundaria { get; set; }
    public string sReferencia { get; set; }
}

// ***Para crea la TC del Socio
public class DatosCrearTCJSON
{
    public string codigoSocio { get; set; }
    public string cedulaSocio { get; set; }
    public string codigoSucursal { get; set; }
    public string tipoPago { get; set; }
    public string formaPago { get; set; }
    public string direccionEntrega { get; set; }
    public string nombrePlastico { get; set; }
    public int cupoAsignado { get; set; }
    public string ctaAhorroSocio { get; set; }
    public string nombreDispositivo { get; set; }
    public string codigoLugar { get; set; }
    public string callePrin { get; set; }
    public string numeroCasa { get; set; }
    public string calleSec { get; set; }
    public string referencia { get; set; }
    public string tipoLugarEntrega { get; set; }
    public string email { get; set; }
    public string canal { get; set; }
    public string tipoSolicitud { get; set; }
    public string estadoSolicitud { get; set; }
    public string ipOrigen { get; set; }
    public string imei { get; set; }
    public string sistemaoperativo { get; set; }
    public string codigoUsuario { get; set; }
}
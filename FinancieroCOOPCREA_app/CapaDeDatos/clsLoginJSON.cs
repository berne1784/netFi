using Newtonsoft.Json;

namespace CapaDeDatos
{
    public partial class loginCedulaRequest
    {
        [JsonProperty("cedula")]
        public string cedula { get; set; }

        [JsonProperty("contrasenia")]
        public string contrasenia { get; set; }


        [JsonProperty("codigoSucursal")]
        public int codigoSucursal { get; set; }

        [JsonProperty("codigoAgencia")]
        public int codigoAgencia { get; set; }

        [JsonProperty("codigoPeriodo")]
        public int codigoPeriodo { get; set; }

        [JsonProperty("forzarCierreSesiones")]
        public bool forzarCierreSesiones { get; set; }
    }

    public partial class loginUsuarioRequest
    {
        [JsonProperty("codigoRol")]
        public int codigoRol { get; set; }

        [JsonProperty("codigoAgencia")]
        public int codigoAgencia { get; set; }

        [JsonProperty("usuario")]
        public string usuario { get; set; }

		[JsonProperty("clave")]
		public string clave { get; set; }

		[JsonProperty("forzarCierreSesiones")]
		public bool forzarCierreSesiones { get; set; }

        /*[JsonProperty("codigoSucursal")]
        public int codigoSucursal { get; set; }

        [JsonProperty("codigoPeriodo")]
        public int codigoPeriodo { get; set; } */
    }

	public partial class loginCodigoUsuarioRequest
	{
        [JsonProperty("codigoRol")]
        public int codigoRol { get; set; }

        [JsonProperty("codigoAgencia")]
        public int codigoAgencia { get; set; }

        [JsonProperty("codigoUsuario")]
		public string codigoUsuario { get; set; }

		[JsonProperty("clave")]
		public string clave { get; set; }

        [JsonProperty("forzarCierreSesiones")]
        public bool forzarCierreSesiones { get; set; }
    }

    public partial class RespuestaLogin
    {
        public int Codigo { get; set; }
        public Resultado Resultado { get; set; }
        public string Mensaje { get; set; }

        public static RespuestaLogin FromJson(string json) => JsonConvert.DeserializeObject<RespuestaLogin>(json);
    }

    public partial class Resultado
    {
        public string Token { get; set; }
        public object[] Mensajes { get; set; }
        public Informacion Informacion { get; set; }
        public static Resultado FromJson(string json) => JsonConvert.DeserializeObject<Resultado>(json);

    }

    public class Informacion
    {
        public long CodigoAgencia { get; set; }
        public long CodigoUsuario { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Agencia { get; set; }
        public string Rol { get; set; }
        public string Empresa { get; set; }

        public static InfoSesion ToInfoSesion(Informacion info) {
            return new InfoSesion
            {
                nombres = info.Nombres,
                apellidoPaterno = info.ApellidoPaterno,
                apellidoMaterno = info.ApellidoMaterno,
                codigoAgencia = (int)info.CodigoAgencia,
                codigoUsuario = (int)info.CodigoUsuario,
                agencia = info.Agencia,
                codigoRol = 1,
                rol = info.Rol,
                empresa = info.Empresa,
                codigoPeriodo = 0
            };
        }
    }

    public class Sesion
    {
        public long codigoUsuario { get; set; }
        public string token { get; set; }
        public InfoSesion informacion { get; set; }
        public string ToJson() => JsonConvert.SerializeObject(this);
    }

    public class InfoSesion
    {
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public int codigoAgencia { get; set; }
        public int codigoUsuario { get; set; }
        public string agencia { get; set; }
        public int codigoRol { get; set; }
        public string rol { get; set; }
        public string empresa { get; set; }
        public int codigoPeriodo { get; set; }
    }

    public static class Serialize
    {
        public static string ToJson(this RespuestaLogin self) => JsonConvert.SerializeObject(self);
    }

    public class CustomResponse
    {
        public string body { get; set; }
        public string cookie { get; set; }
    }
}

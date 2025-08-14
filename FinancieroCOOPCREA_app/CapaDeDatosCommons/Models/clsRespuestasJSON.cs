using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsRespuestasJSON
/// </summary>
namespace CapaDeDatosCommons
{
    public class clsRespuestasJSON
    {
        public string CodigoError { get; set; }
        public string TipoError { get; set; }
        public string DescripcionError { get; set; }

        public static clsRespuestasJSON Build()
        {
            return new clsRespuestasJSON
            {
                CodigoError = "0",
                TipoError = "",
                DescripcionError = ""
            };
        }
    }

    public class clsRespuestasJSON<Type>
    {
        public clsRespuestasJSON sRespuesta { get; set; }
        public Type sPayload { get; set; }

        public static clsRespuestasJSON<Type> Build()
        {
            return new clsRespuestasJSON<Type>
            {
                sRespuesta = clsRespuestasJSON.Build(),
                sPayload = default(Type)
            };
        }
    }
    public class sPayload
    {
        List<fechasConsulta> fechasConsulta { get; set; }
        //[JsonProperty("sPayload")]
        //List<fechasConsulta> fechasConsulta { get; set; }

        public sPayload()
        {

            fechasConsulta = new List<fechasConsulta>();
        }
    }


    public class fechasConsulta
    {
        [JsonProperty("FFinal")]
        public string FFinal { get; set; }
        [JsonProperty("FInicial")]
        public string FInicial { get; set; }
        [JsonProperty("Id")]
        public string Id { get; set; }
        [JsonProperty("Mounth")]
        public string Mounth { get; set; }
        [JsonProperty("Name")]
        public string Name { get; set; }
        [JsonProperty("Year")]
        public string Year { get; set; }
    }

    public class clsRespuestasMicroJSON
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public TipoData data { get; set; }
        public static clsRespuestasMicroJSON Build()
        {
            return new clsRespuestasMicroJSON
            {
                Code = "0",
                Message = "",
                Status = ""
            };
        }
    }

    public class TipoData
    {
        public string PDF_BASE64 { get; set; }
    }
}




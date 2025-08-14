using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Globalization;

namespace CapaDeDatosFacilito
{
    public partial class Cabecera
    {
        [JsonProperty("Respuesta")]
        public Respuesta Respuesta { get; set; }

        [JsonProperty("Productos")]
        public Productocls[] Productos { get; set; }
    }

    public partial class Productocls
    {
        [JsonProperty("ID")]
        public string Id { get; set; }

        [JsonProperty("Servicio")]
        public string Servicio { get; set; }

        [JsonProperty("Proveedor")]
        public string Proveedor { get; set; }

        [JsonProperty("Producto")]
        public string Producto { get; set; }

        [JsonProperty("Nombre")]
        public string Nombre { get; set; }

        [JsonProperty("IDAuxiliar")]
        public string IdAuxiliar { get; set; }

        [JsonProperty("TipoTrxConsulta")]
        public string TipoTrxConsulta { get; set; }

        [JsonProperty("TipoTrxPago")]
        public string TipoTrxPago { get; set; }

        [JsonProperty("TipoTrxReverso")]
        public string TipoTrxReverso { get; set; }

        [JsonProperty("TipoTrxAux")]
        public string TipoTrxAux { get; set; }

        [JsonProperty("ComisionxRubro")]
        public string ComisionxRubro { get; set; }

        [JsonProperty("TituloReferencia")]
        public string TituloReferencia { get; set; }

        [JsonProperty("TipoDatoReferencia")]
        public string TipoDatoReferencia { get; set; }

        [JsonProperty("LongitudReferencia")]
        public string LongitudReferencia { get; set; }

        [JsonProperty("TipoPago")]
        public string TipoPago { get; set; }

        [JsonProperty("ConsultaAuxiliar")]
        public string ConsultaAuxiliar { get; set; }

        [JsonProperty("InfoAdd")]
        public string InfoAdd { get; set; }

        [JsonProperty("UrlImagen")]
        public string UrlImagen { get; set; }

        [JsonProperty("TipoControl")]
        public string TipoControl { get; set; }

        [JsonProperty("ValoresRecarga")]
        public ValorVal[] ValoresRecarga { get; set; }

        [JsonProperty("Campos")]
        public Campo[] Campos { get; set; }

        [JsonProperty("Orden")]
        public string Orden { get; set; }
    }

    public partial class Campo
    {
        [JsonProperty("TipoControl")]
        public string TipoControl { get; set; }

        [JsonProperty("Etiqueta")]
        public string Etiqueta { get; set; }

        [JsonProperty("Longitud")]
        public string Longitud { get; set; }

        [JsonProperty("Tipo_Dato")]
        public string TipoDato { get; set; }

        [JsonProperty("Tipo_trx")]
        public string TipoTrx { get; set; }

        [JsonProperty("ValoresRecarga")]
        public ValoresRecarga ValoresRecarga { get; set; }

        [JsonProperty("Orden")]
        public string Orden { get; set; }
    }

    public partial class ValoresRecarga
    {
        [JsonProperty("Valor")]
        public ValorVal[] Valor { get; set; }
    }

    public partial class ValorVal
    {
        [JsonProperty("Valor")]
        public string Valor { get; set; }
    }

    public partial class Respuesta
    {
        [JsonProperty("codigo")]
        public string Codigo { get; set; }

        [JsonProperty("mensaje")]
        public string Mensaje { get; set; }
    }
}

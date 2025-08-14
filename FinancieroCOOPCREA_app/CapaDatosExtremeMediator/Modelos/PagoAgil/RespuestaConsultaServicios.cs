using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.PagoAgil
{
    public class RespuestaConsultaServicios
    {
        [JsonProperty("consulta")]
        public string Consulta { get; set; }
        [JsonProperty("propietario")]
        public string Propietario { get; set; }
        [JsonProperty("identificacion")]
        public string Identificacion { get; set; }
        [JsonProperty("chasis")]
        public string Chasis { get; set; }
        [JsonProperty("codigo")]
        public string Codigo { get; set; }
        [JsonProperty("valor")]
        public string Valor { get; set; }
        [JsonProperty("comision")]
        public string Comision { get; set; }
        [JsonProperty("autorizacionSri")]
        public string Autorizacion_SRI { get; set; }
        [JsonProperty("criterio")]
        public string Criterio { get; set; }
        [JsonProperty("categoria")]
        public string Categoria { get; set; }
        [JsonProperty("numeroCuenta")]
        public string Numero_Cuenta { get; set; }
        [JsonProperty("fechaEmision")]
        public string Fecha_Emision { get; set; }
        [JsonProperty("numeroFactura")]
        public string Numero_Factura { get; set; }
        [JsonProperty("fechaValidez")]
        public string Fecha_Validez { get; set; }
        [JsonProperty("mesesImpagos")]
        public string Meses_Impagos { get; set; }
        [JsonProperty("codigo_consulta")]
        public string Codigo_Consulta { get; set; }
        [JsonProperty("valor_avaluo")]
        public string Valor_Avaluo { get; set; }
        [JsonProperty("psi_tipo_deuda")]
        public string Tipo_Deuda { get; set; }
        [JsonProperty("suministro")]
        public string Suministro { get; set; }

        public string mensaje_respuesta { get; set; }


        // public string consulta_xml { get; set; }        
    }
    public class RespuestaDetalle
    {
        public DetalleConsultaAgil detalle { get; set; }
    }


    public class DetalleConsultaAgil
    {
        [JsonProperty("pensionBasica")]
        public string Pension_Basica { get; set; }
        [JsonProperty("llamadaLocal")]
        public string Llamada_Local { get; set; }
        [JsonProperty("llamadaRegional")]
        public string Llamada_Regional { get; set; }
        [JsonProperty("llamadaNacional")]
        public string Llamada_Nacional { get; set; }
        [JsonProperty("llamadaInternacional")]
        public string Llamada_Internacional { get; set; }
        [JsonProperty("serviciosSuplementarios")]
        public string Otros_Servicios { get; set; }
        [JsonProperty("materialesInstalacion")]
        public string Instalacion { get; set; }
        [JsonProperty("materialesReparacion")]
        public string Reparacion { get; set; }
        [JsonProperty("traslado")]
        public string Traslado { get; set; }
        [JsonProperty("cambioNumero")]
        public string Cambio_Numero { get; set; }
        [JsonProperty("cambioCategoria")]
        public string Cambio_Categoria { get; set; }
        [JsonProperty("descuentoMinutos")]
        public string DescuentoMinutos { get; set; }
        [JsonProperty("interesMora")]
        public string intereses_Mora { get; set; }
        [JsonProperty("ice15")]
        public string Ice { get; set; }
        [JsonProperty("iva12")]
        public string Iva { get; set; }
        [JsonProperty("totalPagar")]
        public string Total_Pagar { get; set; }
        [JsonProperty("impuestoRodaje")]
        public string Impuesto_Rodaje { get; set; }
        [JsonProperty("impuesto_Ambiental")]
        public string Impuesto_Ambiental { get; set; }
        [JsonProperty("valorFisco")]
        public string Valor_Fisco { get; set; }
        [JsonProperty("numeroFactura")]
        public string Numero_Factura { get; set; }
        [JsonProperty("fechaVencimiento")]
        public string Fecha_Vencimiento { get; set; }
        [JsonProperty("periodoConsumo")]
        public string Periodo_Consumo { get; set; }
    }

    public class ConsultaXML
    {
        [JsonProperty("consulta_xml")]
        public string consulta_xml { get; set; }
    }

    public class RespuestaDetalleIESS
    {
        public List<DetalleIESS> detalleiess { get; set; }
    }

    public class DetalleIESS
    {
        [JsonProperty("prioridad_comprobante")]
        public string prioridad_comprobante { get; set; }

        [JsonProperty("numero_comprobante")]
        public string numero_comprobante { get; set; }

        [JsonProperty("tipo_comprobante")]
        public string tipo_comprobante { get; set; }

        [JsonProperty("periodo_comprobante")]
        public string periodo_comprobante { get; set; }

        [JsonProperty("monto_comprobante")]
        public string monto_comprobante { get; set; }
    }
}

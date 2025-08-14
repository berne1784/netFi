using CapaDatosObjetos;
using CapaDeDatosCommons.Models;
using CapaDeDatosCommons;
using CapaDeDatosDocumentologia;
using CapaDeDatosScoringCrediticio.Models.Documentos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using System.Web.Script.Serialization;

namespace CapaDeDatosScoringCrediticio
{
    public class DigitalizarDocumentos
    {
        private static readonly int ambienteApi = 1; //1:Producción. 0:Desarrollo

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /**
         * codigoSocio: Indica el codigo del socio que se analiza (TITULAR, CONYUGE, GARANTE Y CONYUGE GARANTE)
         * codigoSocioTitular: Codigo Socio titular del Crédito
         */
        public ResultadoDigitalizaDocumento DigitalizaDocumentos(objGeneral credencialesDB, CodigosDocumento codigosDoc, string numeroOpracion, string codigoSocioAnalisis,
                                                                 string identificacion, string codigoUsuario, string nombreReporte, string producto, string codigoSocioTitular)
        {
            byte[] documento = null;
            ResultadoDigitalizaDocumento documentSocio = new ResultadoDigitalizaDocumento()
            {
                titulo = "Información",
                error = "Documento digatalizado con éxito.",
                codError = 0
            };

            //--Consume WS para obtener documento Equifax360 y Scoring
            try
            {
                string endPoint = "pdfgeneration/generation";
                ProcedimientosCommons procCommons = new ProcedimientosCommons(credencialesDB);
                CredencialesProducto credencialesDocsApi = procCommons.GetCredencialesProducto(ambienteApi, 6, out string errorCred);

                if (errorCred.Length != 0)
                {
                    log.Info($"ERROR CREDENCIALES DOCUMENTS: {errorCred} >>>SOCIO: {identificacion}\n ");

                    documentSocio.titulo = "CREDENCIALES DOCUMENTS";
                    documentSocio.error = "Ha ocurrido un error al extraer credenciales para consumir Api Generar PDF.";
                    documentSocio.codError = 1;
                    return documentSocio;
                }

                //--Consume API Genera Documento
                RequestGenerationPDF requestPDF = new RequestGenerationPDF()
                {
                    header = new Header()
                    {
                        NOMBRE_REPORTE = nombreReporte,
                        NOMBRE_PDF = nombreReporte,
                        DIRECTORIO_REPORTE = "/home/marcaciones-relojes/reporte/modeloCredito/",
                        GUARDAR_PDF = "NO",
                        DIRECTORIO_GUARDAR_PDF = "/home/marcaciones-relojes/reporte/modeloCredito/",
                        RETORNAR_BASE64 = "SI",
                        USAR_BASE = "SI"
                    },
                    body = new Body()
                    {
                        IDENTIFICACION = identificacion
                    }
                };

                string requestJSON = new JavaScriptSerializer().Serialize(requestPDF);
                //log.Info($"{requestJSON} \n");
                var responseDocumentPDF = new WsGenerationPDF().ConsumeWSGetPDFBase64(credencialesDocsApi.Url + endPoint, requestJSON, out string msgError, out string etiqueta);

                if (msgError.Length != 0)
                {
                    documentSocio.titulo = "WS GENERAR PDF";
                    documentSocio.error = msgError;
                    documentSocio.codError = 1;
                    return documentSocio;
                }
                //log.Info($"{responseDocumentPDF} \n");
                var respPDF = new JavaScriptSerializer().Deserialize<ResponseGenerationPDF>(responseDocumentPDF);

                documento = System.Convert.FromBase64String(respPDF.data.PDF_BASE64);
            }
            catch (Exception e)
            {
                log.Error($"EXCEPTION GET_DOCUMENT_PDF: {e} >>>SOCIO: {identificacion}\n");
                documentSocio.titulo = "EXCEPTION DOCUMENTO PDF";
                documentSocio.error = "Ha ocurrido un error en el proceso de obtener el documento PDF de Scoring Crediticio.";
                documentSocio.codError = 3;
                return documentSocio;
            }

            try
            {
                string nombreDocDigitalizar = producto + "_" + identificacion + ".pdf";
                clsDocumentologia procDocs = new clsDocumentologia(credencialesDB);
                bool saveDocument = procDocs.GuardarDocumentos(codigosDoc.codigoOpcion, codigosDoc.codigoSubOpcion,
                                                                codigosDoc.codigoGrupo, codigosDoc.codigoDocumento, codigoSocioTitular, numeroOpracion,
                                                                documento, "1", codigoUsuario, nombreDocDigitalizar, "GRABAR", DateTime.Now.ToString("dd-MM-yyyy"),
                                                                "", "0", "", out string sNumeroImagenOut, out string sPVError, out string sError);

                if (sPVError.Length != 0)
                {
                    log.Error($"EXCEPTION GET_DOCUMENT_PDF: {sPVError} >>>SOCIO: {identificacion}\n");
                    documentSocio.titulo = "ERROR BASE DE DATOS";
                    documentSocio.error = "sPVError: Ha ocurrido un error en el proceso de digitalizar documento Scoring.";
                    documentSocio.codError = 2;
                    return documentSocio;
                }

                if (sError.Length != 0)
                {
                    log.Error($"EXCEPTION GET_DOCUMENT_PDF: {sError} >>>SOCIO: {identificacion}\n");
                    documentSocio.titulo = "ERROR DIGITALIZACIÓN";
                    documentSocio.error = "sError: Ha ocurrido un error en el proceso de digitalizar documento Scoring.";
                    documentSocio.codError = 2;
                    return documentSocio;
                }
            }
            catch (Exception ex)
            {
                log.Error($"EXCEPTION DIGITALIZAR PDF: {ex} >>>SOCIO: {identificacion}\n");
                documentSocio.titulo = "EXCEPTION DIGITALIZAR PDF";
                documentSocio.error = "Ha ocurrido un error al digitalizar el documento del Scoring.";
                documentSocio.codError = 3;
                return documentSocio;
            }

            return documentSocio;
        }
    }
}

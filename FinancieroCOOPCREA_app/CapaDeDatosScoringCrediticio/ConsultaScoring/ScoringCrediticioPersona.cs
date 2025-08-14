using CapaDatosObjetos;
using CapaDeDatosCommons.Models;
using CapaDeDatosCommons;
using CapaDeDatosScoringCrediticio.Models.Equifax360;
using CapaDeDatosScoringCrediticio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CapaDeDatosScoringCrediticio.ConsultaScoring
{
    public class ScoringCrediticioPersona
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly int ambienteApi = 1; //1:Producción. 0:Desarrollo

        public AnalisisScoringCrediticio ConsultaScoringCreditioPersona(string codigoSocio, string identificacion, string numOperacion, string usuarioConsulta, int codigoProducto, string terminal, objGeneral credencialesDB, int esSocio)
        {
            AnalisisScoringCrediticio analisis = new AnalisisScoringCrediticio()
            {
                scoring = null,
                equifax360 = null,
                titulo = "Información",
                error = ""
            };

            //--Variables Globales
            ResponseScoringCrediticio resultScoring;
            ResponseEquifax360 resultEquifax360;
            WsCallApiCrea callApiCrea = new WsCallApiCrea();


            log.Info($"-------------------------------------------------------------------------------------------------------");
            log.Info($"\t\t *** INICIO FLUJO OBTENER SCORING CREDITICIO, IDENTIFICACION: {identificacion}, NRO_OPERACION: {numOperacion} ***");
            log.Info($"-------------------------------------------------------------------------------------------------------\n");
            try
            {
                #region//--Se obtiene token de aplicación
                string encriptTkn = callApiCrea.getTokenUsrApplication(out string error);
                if (error.Length != 0)
                {
                    analisis.error = error;
                    return analisis;
                }
                #endregion

                #region//--Consulta Equifax360
                log.Info($"DEBUG>>> 1.- CONSULTA INFORMACIÓN EQUIFAX 360 >>>IDENTIFICACION: {identificacion} \n");
                string datosEquifax360URL = callApiCrea.GetURL("Equifax360Service.svc/ConsultaEquifax360");
                var requestEquifax360 = new RequestEquifax360()
                {
                    codigoSocio = long.Parse(codigoSocio),
                    cedula = identificacion,
                    tipoDocumento = "C",
                    canal = 4,
                    codigoUsuario = int.Parse(usuarioConsulta),
                    esSocio = esSocio,
                    codigoProducto = codigoProducto,
                    nombreDispositivo = terminal,
                    complete = true
                };

                string jsonRequestEq360 = new JavaScriptSerializer().Serialize(requestEquifax360);
                var dataEquifax360 = callApiCrea.MethodPostGeneric<clsRespuestasJSON<ResponseEquifax360>>(encriptTkn, datosEquifax360URL, jsonRequestEq360, codigoSocio);

                if (dataEquifax360.sRespuesta.CodigoError != "0")
                {
                    log.Info($"ERROR CONSULTAR INFORMACION EQUIFAX360: {dataEquifax360.sRespuesta.DescripcionError}\n");
                    analisis.titulo = "INFORMACIÓN EQUIFAX360";
                    analisis.error = "Ha ocurrido un error al consultar información de Equifax 360.";
                    return analisis;
                }

                resultEquifax360 = dataEquifax360.sPayload;
                analisis.descripcionEquifax360 = dataEquifax360.sRespuesta.DescripcionError;
                #endregion

                #region //--Flujo para consumir el API de Scoring Crediticio
                //--Se obtiene credenciales para consumir Scoring Crediticio
                log.Info($"DEBUG>>> 2.- CREDENCIALES API SCORING CREDITICIO >>>IDENTIFICACION: {identificacion}\n");
                ProcedimientosCommons procCommons = new ProcedimientosCommons(credencialesDB);
                CredencialesProducto credencialesScoring = procCommons.GetCredencialesProducto(ambienteApi, 5, out string errorCred);

                if (errorCred.Length != 0)
                {
                    log.Info($"ERROR CREDENCIALES SCORING: {errorCred}\n");

                    analisis.titulo = "CREDENCIALES SCORING";
                    analisis.error = "Ha ocurrido un error al extraer credenciales para consumir Api Scoring Crediticio.";
                    return analisis;
                }

                //--Se obtiene el Json Request para consumir el Api de Scoring Crediticio
                GeneraJsonRequestPersona generaJson = new GeneraJsonRequestPersona(credencialesDB);
                log.Info($"DEBUG>>> 3.- OBTIENE JSON REQUEST DESDE DATASET PARA CONSULTAR API SCORING >>>IDENTIFICACION: {identificacion} \n");
                string jsonRequestScoring = generaJson.GetJsonFromDatabase(identificacion, out string errorGeneraJson);

                if (errorGeneraJson.Length != 0)
                {
                    log.Info($"ERROR GET JSON FROM DATABASE: {errorGeneraJson}\n");

                    analisis.titulo = "JSON SCORING";
                    analisis.error = "Ha ocurrido un error al extraer información para consultar Scoring Crediticio.";
                    return analisis;
                }

                //--Consume el Api de Scoring Crediticio
                string sMensajeError, sEtiqueta;
                WsScoringCrediticio wsScoringCrediticio = new WsScoringCrediticio();
                log.Info($"DEBUG>>> 4.- CONSULTA API SCORING CREDITICIO >>>IDENTIFICACION: {identificacion} \n");
                var dataScoringCrediticio = wsScoringCrediticio.ConsumeWSApiModeloScoring(credencialesScoring.Url, jsonRequestScoring, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0 || dataScoringCrediticio == null)
                {
                    analisis.titulo = "WS SCORING";
                    analisis.error = sMensajeError.Length == 0 ? "No existe respuesta del WS de Scoring Crediticio." : sMensajeError;
                    return analisis;
                }

                resultScoring = new JavaScriptSerializer().Deserialize<ResponseScoringCrediticio>(dataScoringCrediticio);
                #endregion

                //--Todo es correcto
                analisis.equifax360 = resultEquifax360;
                analisis.scoring = resultScoring;
            }
            catch (Exception ex)
            {
                log.Error($"EXCEPTION GET_SCORING: {ex} \n");
                analisis.titulo = "EXCEPTION SCORING";
                analisis.error = "Ha ocurrido un error en el proceso de obtener Scoring Crediticio.";
            }

            return analisis;
        }
    }
}

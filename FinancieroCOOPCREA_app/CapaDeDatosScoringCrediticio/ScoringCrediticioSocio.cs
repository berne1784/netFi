using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCommons;
using CapaDeDatosCommons.Models;
using CapaDeDatosScoringCrediticio.Models;
using CapaDeDatosScoringCrediticio.Models.Documentos;
using CapaDeDatosScoringCrediticio.Models.Equifax360;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Xml.XPath;

namespace CapaDeDatosScoringCrediticio
{
    public class ScoringCrediticioSocio
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly int ambienteApi = 1; //1:Producción. 0:Desarrollo

        private static readonly string nombreReporteEquifax360 = "reporteEquifaxCreditos";
        private static readonly string nombreReporteScoring = "ScoreApiCreditos";

        /**
         * codigoSocioVinculado: Indica el CODEUDOR o GARANTE
         */
        public ResultadoScoringCrediticio ObtenerScoring(string codigoSocioTitular, string cedula, string terminal, objGeneral credencialesDB, string numOperacion, string tipoGarante, string codigoOficial, string codigoSocioVinculado, string codigoProducto)
        {
            ResultadoScoringCrediticio resultado = new ResultadoScoringCrediticio()
            {
                socio = null,
                conyuge = null,
                tieneConyuge = false,
                isCorrecto = true,
                titulo = "Información",
                error = "",
                codError = 0
            };

            string codigoSocioAnalisis = "";

            if (tipoGarante.Equals("TIT"))
            {
                codigoSocioAnalisis = codigoSocioTitular;
            }
            else if (tipoGarante.Equals("GAR"))
            {
                codigoSocioAnalisis = codigoSocioVinculado;
            }

            try
            {
                #region//--Analiza al Socio
                AnalisisScoringCrediticio analisisSocio = this.AnalisisScoring(codigoSocioTitular, cedula, terminal, credencialesDB, numOperacion, tipoGarante, codigoOficial, codigoSocioAnalisis, int.Parse(codigoProducto));
                if (analisisSocio.error.Length != 0)
                {
                    resultado.isCorrecto = false;
                    resultado.titulo = analisisSocio.titulo;
                    resultado.error = analisisSocio.error;
                    resultado.codError = 1;
                    return resultado;
                }
                #endregion

                resultado.socio = analisisSocio;

                //--Verifica si tiene conyuge y realiza el analisis
                ProcedimientosScoringCrediticio procScoring = new ProcedimientosScoringCrediticio(credencialesDB);
                DataSet dsConyuge = procScoring.VerificaConyuge(codigoSocioAnalisis, out bool tieneConyuge, out string sErrorVerificaCony);
                if (sErrorVerificaCony.Length != 0)
                {
                    resultado.isCorrecto = false;
                    resultado.titulo = "VERIFICAR CÓNYUGE";
                    resultado.error = "Ha ocurrido un error al verificar información del Cónyuge.";
                    resultado.codError = 1;
                    return resultado;
                }

                //--Analiza al Conyuge del TITULAR o GARANTE
                if (tieneConyuge)
                {
                    string codSocioConyuge = dsConyuge.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString();
                    string cedulaConyuge = dsConyuge.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString();
                    string nombresConyuge = dsConyuge.Tables[0].Rows[0]["NOMBRE_CONYUGE"].ToString();

                    log.Info($"DEBUG>>> SOCIO {codigoSocioAnalisis} TIENE CONYUGE, CODIGO_CONYUGE: {codSocioConyuge}. NOMBRES: {nombresConyuge}");

                    tipoGarante = tipoGarante.Equals("GAR") ? "CON_GAR" : "CON";
                    AnalisisScoringCrediticio analisisConyuge = this.AnalisisScoring(codigoSocioTitular, cedulaConyuge, terminal, credencialesDB, numOperacion, tipoGarante, codigoOficial, codSocioConyuge, int.Parse(codigoProducto));
                    if (analisisSocio.error.Length != 0)
                    {
                        resultado.isCorrecto = false;
                        resultado.titulo = analisisSocio.titulo;
                        resultado.error = analisisSocio.error;
                        resultado.codError = 1;
                        return resultado;
                    }

                    resultado.conyuge = analisisConyuge;
                    resultado.tieneConyuge = tieneConyuge;

                    resultado.error = String.Format("Analisis de Scoring al socio {0}, con cónyuge {1} fue realizado con éxito.", codigoSocioAnalisis, nombresConyuge);
                }
                else
                {
                    resultado.error = String.Format("Analisis de Scoring al socio {0}, fue realizado con éxito.", codigoSocioAnalisis);
                }
            }
            catch (Exception ex)
            {

                resultado.isCorrecto = false;
                log.Error($"EXCEPTION GET_SCORING: {ex} \n");
                resultado.titulo = "EXCEPTION SCORING";
                resultado.error = "Ha ocurrido un error en el proceso de obtener Scoring Crediticio.";
                resultado.codError = 3;
            }

            return resultado;
        }

        /**
         * Metodo para analizar el scoring de una persona (Titular, Conyuge o Garantes)
         */
        public AnalisisScoringCrediticio AnalisisScoring(string codigoSocioTitular, string cedula, string terminal, objGeneral credencialesDB, string numOperacion, string tipoGarante, string codigoOficial, string codigoSocioAnalisis, int codigoProducto)
        {
            WsCallApiCrea callApiCrea = new WsCallApiCrea();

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
            CodigosDocumento codigosDoc = null;
            DigitalizarDocumentos digitalizaDoc = null;

            log.Info($"-------------------------------------------------------------------------------------------------------");
            log.Info($"\t\t *** INICIO FLUJO OBTENER SCORING CREDITICIO, SOCIO: {codigoSocioAnalisis}, NRO_OPERACION: {numOperacion} ***");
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
                log.Info($"DEBUG>>> 1.- CONSULTA INFORMACIÓN EQUIFAX 360 >>>SOCIO: {codigoSocioAnalisis} \n");
                string datosEquifax360URL = callApiCrea.GetURL("Equifax360Service.svc/ConsultaEquifax360");
                var requestEquifax360 = new RequestEquifax360()
                {
                    codigoSocio = long.Parse(codigoSocioAnalisis),
                    cedula = cedula,
                    tipoDocumento = "C",
                    canal = 4,
                    codigoUsuario = int.Parse(codigoOficial),
                    esSocio = 1,
                    codigoProducto = codigoProducto,
                    nombreDispositivo = terminal,
                    complete = true
                };

                string jsonRequestEq360 = new JavaScriptSerializer().Serialize(requestEquifax360);
                var dataEquifax360 = callApiCrea.MethodPostGeneric<clsRespuestasJSON<ResponseEquifax360>>(encriptTkn, datosEquifax360URL, jsonRequestEq360, codigoSocioAnalisis);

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
                log.Info($"DEBUG>>> 3.- CREDENCIALES API SCORING CREDITICIO >>>SOCIO: {codigoSocioAnalisis}\n");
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
                GeneraJsonRequest generaJson = new GeneraJsonRequest(credencialesDB);
                log.Info($"DEBUG>>> 4.- OBTIENE JSON REQUEST DESDE DATASET PARA CONSULTAR API SCORING >>>SOCIO: {codigoSocioAnalisis} \n");
                string jsonRequestScoring = generaJson.GetJsonFromDatabase(codigoSocioAnalisis, out string errorGeneraJson);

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
                log.Info($"DEBUG>>> 5.- CONSULTA API SCORING CREDITICIO >>>SOCIO: {codigoSocioAnalisis} \n");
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

                //--Guarda auditoria de consultas Equifax360 y Scoring Crediticio
                log.Info($"DEBUG>>> 6.- REGISTRA CONSULTA SCORING CREDITICIO >>>SOCIO: {codigoSocioAnalisis} \n");
                string tipoGaranteAux = tipoGarante.Equals("CON_GAR") ? "CON" : tipoGarante;
                ProcedimientosScoringCrediticio procScoring = new ProcedimientosScoringCrediticio(credencialesDB);
                Boolean saveAuditScoring = procScoring.GuardarAuditoriaEquifax360Scoring(analisis, numOperacion, tipoGaranteAux, codigoOficial, codigoSocioAnalisis, cedula, terminal, jsonRequestScoring, dataScoringCrediticio, out string sErrorSave);

                if (!saveAuditScoring)
                {
                    if (sErrorSave.Length != 0)
                    {
                        log.Info($"ERROR GUARDAR AUDITORIA SCORING: {sErrorSave}\n");
                        analisis.titulo = "GUARDAR SCORING CREDITICIO";
                        analisis.error = "Ha ocurrido un error al momento de registrar auditoria del Scoring Crediticio.";
                        return analisis;
                    }
                }


                #region//--Digitaliza documento Scoring
                /*
                //--Se asigna los codigos del documento segun el tipoGarante, Scoring
                //--Titular
                if (tipoGarante.Equals("TIT"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "3",
                        codigoDocumento = "204"
                    };
                }
                //--Conyuge del Titular
                else if (tipoGarante.Equals("CON"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "11",
                        codigoDocumento = "205"
                    };
                }
                //--Garante
                else if (tipoGarante.Equals("GAR"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "6",
                        codigoDocumento = "206"
                    };
                }
                //--Conyuge de Garante
                else if (tipoGarante.Equals("CON_GAR"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "4",
                        codigoDocumento = "207"
                    };
                }

                log.Info($"DEBUG>>> 7.- DIGITALIZA DOCUMENTO SCORING >>>SOCIO: {codigoSocioAnalisis} \n");
                digitalizaDoc = new DigitalizarDocumentos();
                var respDigitalizaDocScoring = digitalizaDoc.DigitalizaDocumentos(credencialesDB, codigosDoc, numOperacion, codigoSocioAnalisis, cedula, codigoOficial, nombreReporteScoring, "Scoring", codigoSocioTitular);

                if (respDigitalizaDocScoring.codError != 0)
                {
                    analisis.titulo = respDigitalizaDocScoring.titulo;
                    analisis.error = respDigitalizaDocScoring.error;
                    return analisis;
                }
                 */
                #endregion

                #region//--Digitaliza documento Equifax360
                //--Se asigna los codigos del documento segun el tipoGarante
                if (tipoGarante.Equals("TIT"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "3",
                        codigoDocumento = "5"
                    };
                }
                //--Conyuge del Titular
                else if (tipoGarante.Equals("CON"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "11",
                        codigoDocumento = "13"
                    };
                }
                //--Garante
                else if (tipoGarante.Equals("GAR"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "6",
                        codigoDocumento = "16"
                    };
                }
                //--Conyuge de Garante
                else if (tipoGarante.Equals("CON_GAR"))
                {
                    codigosDoc = new CodigosDocumento()
                    {
                        codigoOpcion = "D1_F_CRE_SOL",
                        codigoSubOpcion = "SOLICITUD_CREDITO",
                        codigoGrupo = "4",
                        codigoDocumento = "28"
                    };
                }

                log.Info($"DEBUG>>> 7.- DIGITALIZA DOCUMENTO EQUIFAX 360 >>>SOCIO: {codigoSocioAnalisis} \n");
                digitalizaDoc = new DigitalizarDocumentos();
                var respDigitalizaDoc = digitalizaDoc.DigitalizaDocumentos(credencialesDB, codigosDoc, numOperacion, codigoSocioAnalisis, cedula, codigoOficial, nombreReporteEquifax360, "Equifax360_Scoring", codigoSocioTitular);

                if (respDigitalizaDoc.codError != 0)
                {
                    analisis.titulo = respDigitalizaDoc.titulo;
                    analisis.error = respDigitalizaDoc.error;
                    return analisis;
                }
                #endregion

                log.Info($"------------------------------------------------------------------------------");
                log.Info($"\t\t *** FIN FLUJO OBTENER SCORING CREDITICIO, SOCIO: {codigoSocioAnalisis} ***");
                log.Info($"------------------------------------------------------------------------------\n");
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

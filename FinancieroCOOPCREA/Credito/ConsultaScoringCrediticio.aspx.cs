using CapaDatosObjetos;
using CapaDeDatosCommons.Models;
using CapaDeDatosCommons;
using CapaDeDatosScoringCrediticio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.DataAccess.Client;
using Newtonsoft.Json;
using CapaDeDatosScoringCrediticio.Models.Documentos;
using CapaDeDatosScoringCrediticio.ConsultaScoring;
using DocumentFormat.OpenXml.Spreadsheet;

public partial class Credito_ConsultaScoringCrediticio : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CONSULTA_SCORING";
    r2d2 r = new r2d2();
    private static readonly int ambienteApi = 1; //1:Producción. 0:Desarrollo

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            btnGenerarPdf.Enabled = false;
            divDatosSocio.Visible = false;
        }
    }

    protected void btnConsultarScoring_Click(object sender, EventArgs e)
    {
        ScoringCrediticioPersona scoring = new ScoringCrediticioPersona();
        objUsario objSessionUsuario = (objUsario)Session["usuarios"];
        string sDispositivo = objSessionUsuario.SNombreMaquina;
        int esSocio;
        string codigoSocio;

        if (txtIdentificacion.Text.Length == 0) { return; }

        if (txtIdentificacion.Text.Length < 10 || txtIdentificacion.Text.Length > 13)
        {
            OKMessageBox1.ShowMessage("Debe ingresar un número de cédula o Ruc valido.", "Información");
            return;
        }

        this.CleanForm();

        this.FillDataSocio(out esSocio, out codigoSocio);

        var resultadoAnalisis = scoring.ConsultaScoringCreditioPersona(codigoSocio, txtIdentificacion.Text, "999", objSessionUsuario.SCodigoUser, 999, sDispositivo, (objGeneral)Session["servidor"], esSocio);

        if (resultadoAnalisis.error.Length != 0)
        {
            OKMessageBox1.ShowMessage(resultadoAnalisis.error, resultadoAnalisis.titulo);
            return;
        }

        if (esSocio == 0)
            this.FillDataPerson();

        this.FillDataUser(objSessionUsuario.SCodigoUser);

        //--Se llena informacion para consumir Api que genera el PDF
        DateTime date = DateTime.Now;
        btnGenerarPdf.Enabled = true;

        lblRatingScoring.Text = resultadoAnalisis.scoring.details[0].rating;
        lblCalificacionScoring.Text = resultadoAnalisis.scoring.details[0].score.ToString();
        lblFecha.Text = date.ToString("dd/MM/yyyy");
        lblHora.Text = date.ToString("HH:mm:ss");
    }

    protected void FillDataSocio(out int esSocio, out string codigoSocio)
    {
        esSocio = 0;
        codigoSocio = "0";
        sError = "";

        try
        {
            string sqlSocio = @"SELECT
                                    codigo_persona,
                                    coopcrea.f_nombre_socio(codigo_persona) AS nombres,
                                    numero_identificacion                   AS identificacion
                                FROM
                                    vimacoop.pers_personas
                                WHERE
                                    numero_identificacion = :IDENTIFICACION";
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);

            OracleParameter[] parameters = new OracleParameter[]
               {
                    new OracleParameter(":IDENTIFICACION", OracleDbType.NVarchar2) { Value = txtIdentificacion.Text }
               };
            DataSet dt = procCommons.CargarDatosSql(sqlSocio, parameters, out sError);

            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    esSocio = 1;
                    divDatosSocio.Visible = true;
                    txtCodigoSocio.Text = dt.Tables[0].Rows[0]["CODIGO_PERSONA"].ToString();
                    txtNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES"].ToString();
                    txtNorIdentificacion.Text = dt.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                    codigoSocio = dt.Tables[0].Rows[0]["CODIGO_PERSONA"].ToString();
                    rbtnSi.Checked = true;
                }
                else
                {
                    rbtnNo.Checked = true;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Verifica Socio");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Exception: Verifica Socio");
            return;
        }
    }

    protected void FillDataPerson()
    {
        //--Llenar información de una persona que no es Socio(a)
        try
        {
            sError = "";
            string sqlNoSocio = @"SELECT
                                        a.*
                                    FROM
                                        (
                                            SELECT
                                                *
                                            FROM
                                                datacred.datamodel_trama_xml_identificacion_consultada a
                                            WHERE
                                                icon_numero_identificacion = :IDENTIFICACION
                                            ORDER BY
                                                icon_id_tramaxml DESC
                                        ) a
                                    WHERE
                                        ROWNUM = 1";
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);

            OracleParameter[] parameters = new OracleParameter[]
              {
                    new OracleParameter(":IDENTIFICACION", OracleDbType.NVarchar2) { Value = txtIdentificacion.Text }
              };
            DataSet dtPerson = procCommons.CargarDatosSql(sqlNoSocio, parameters, out sError);


            if (sError.Length == 0)
            {
                if (dtPerson.Tables[0].Rows.Count > 0)
                {
                    divDatosSocio.Visible = true;
                    txtCodigoSocio.Text = "0";
                    txtNombreSocio.Text = dtPerson.Tables[0].Rows[0]["ICON_NOMBRESUJETO"].ToString();
                    txtNorIdentificacion.Text = dtPerson.Tables[0].Rows[0]["ICON_NUMERO_IDENTIFICACION"].ToString();
                    rbtnNo.Checked = true;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Info Usuario");
                return;
            }
        }
        catch { }
    }

    protected void FillDataUser(string codigoUsuario)
    {
        try
        {
            string sqlUsuario = @"select * from coopcrea.SIFV_USUARIOS_SISTEMA sus WHERE CODIGO_USUARIO = :CODIGO_USUARIO";
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);

            OracleParameter[] parameters = new OracleParameter[]
               {
                    new OracleParameter(":CODIGO_USUARIO", OracleDbType.Int64) { Value = Convert.ToInt64(int.Parse(codigoUsuario)) }
               };
            DataSet dt = procCommons.CargarDatosSql(sqlUsuario, parameters, out sError);


            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    lblUsuario.Text = dt.Tables[0].Rows[0]["USU_NOMBRES"].ToString() + " " + dt.Tables[0].Rows[0]["USU_APELLIDOS"].ToString();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Info Usuario");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Exception: Info Usuario");
            return;
        }
    }

    protected void GenerarYDescargarPDF_Click(object sender, EventArgs e)
    {
        GenerarYDescargarPDF();
    }

    private void GenerarYDescargarPDF()
    {
        try
        {
            string sError, titulo;
            byte[] pdfBytes = GenerarPDF(out sError, out titulo);

            if (pdfBytes == null)
            {
                OKMessageBox1.ShowMessage(sError, titulo);
                return;
            }

            string fileName = String.Format("ScoringInterno_{0}.pdf", txtIdentificacion.Text);

            // Configurar la respuesta HTTP para descargar el archivo
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}", fileName));
            Response.BinaryWrite(pdfBytes);
            Response.Flush();

            // Finalizar la solicitud correctamente
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            // Manejar la excepción
            // Puedes registrar el error o mostrar un mensaje
            log.Error("EXCEPTION GENERA_PDF_SCORING: " + ex + "\n");
        }
    }

    private byte[] GenerarPDF(out string sError, out string titulo)
    {

        byte[] pdfBytes = null;
        sError = ""; titulo = "";
        log.Info(String.Format("DEBUG>>>>> Ingresa a generar PDF SCORING_CREDITICIO. >>>IDENTIFICACION: {0} \n", txtIdentificacion.Text));


        #region//--Consume WS para obtener documento Scoring Interno
        try
        {
            log.Info(String.Format("DEBUG>>>>> Ingresa a obtener PDF SCORING_INTERNO por WS. >>>IDENTIFICACION: {0} \n", txtIdentificacion.Text));
            string endPoint = "pdfgeneration/generation";
            string errorCred;
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            CredencialesProducto credencialesDocsApi = procCommons.GetCredencialesProducto(ambienteApi, 6, out errorCred);

            if (errorCred.Length != 0)
            {
                log.Error(String.Format("ERROR CREDENCIALES DOCUMENTS: {0} >>>IDENTIFICACION: {1}\n", errorCred, txtIdentificacion.Text));

                titulo = "CREDENCIALES DOCUMENTS";
                sError = "Ha ocurrido un error al extraer credenciales para consumir Api Generar PDF.";
                return null;
            }

            //--Consume API Genera Documento
            var report = new Report
            {
                header = new Header
                {
                    NOMBRE_REPORTE = "reporteScoringCrediticio",
                    NOMBRE_PDF = "reporteScoringCrediticio",
                    DIRECTORIO_REPORTE = "/home/marcaciones-relojes/reporte/modeloCredito/",
                    GUARDAR_PDF = "NO",
                    DIRECTORIO_GUARDAR_PDF = "/home/marcaciones-relojes/reporte/modeloCredito/",
                    RETORNAR_BASE64 = "SI"
                },
                body = new Body
                {
                    IDENTIFICACION = txtIdentificacion.Text,
                    SUBREPORT_DIR = "/home/marcaciones-relojes/reporte/modeloCredito/",
                    RATING_SCORING = lblRatingScoring.Text,
                    CALIFICACION_SCORING = lblCalificacionScoring.Text,
                    FECHA = lblFecha.Text,
                    HORA = lblHora.Text,
                    USUARIO = lblUsuario.Text,
                }
            };

            // Convertir a JSON string
            string requestJSON = JsonConvert.SerializeObject(report, Formatting.Indented);

            //string requestJSON = new JavaScriptSerializer().Serialize(requestPDF);
            //log.Info($"{requestJSON} \n");
            string msgError, etiqueta;
            var responseDocumentPDF = new WsGenerationPDF().ConsumeWSGetPDFBase64(credencialesDocsApi.Url + endPoint, requestJSON, out msgError, out etiqueta);

            if (msgError.Length != 0)
            {
                titulo = "WS GENERAR PDF";
                sError = msgError;
                return null;
            }

            //log.Info(String.Format("{0} \n", responseDocumentPDF));

            var respPDF = new JavaScriptSerializer().Deserialize<ResponseGenerationPDF>(responseDocumentPDF);

            if (respPDF.code == 0)
            {
                // Convertir la cadena Base64 a un arreglo de bytes
                pdfBytes = Convert.FromBase64String(respPDF.data.PDF_BASE64);
            }
            else
            {
                sError = respPDF.data.ToString();
                return null;
            }
        }
        catch (Exception e)
        {
            log.Error(String.Format("EXCEPTION GET_DOCUMENT_PDF: {0} >>>IDENTIFICACION: {1}\n", e, txtIdentificacion.Text));
            titulo = "EXCEPTION DOCUMENTO PDF";
            sError = "Ha ocurrido un error en el proceso de obtener el documento PDF de Scoring.";
            return null;
        }
        #endregion

        return pdfBytes;
    }

    protected void cmdBuscarSocio_Click(object sender, EventArgs e)
    {
        this.CleanForm();
    }

    protected void txtIdentificacion_TextChanged(object sender, EventArgs e)
    {
        this.CleanForm();
    }

    protected void CleanForm()
    {
        divDatosSocio.Visible = false;
        btnGenerarPdf.Enabled = false;
        lblRatingScoring.Text = "";
        lblCalificacionScoring.Text = "";
        lblFecha.Text = "";
        lblHora.Text = "";
        txtCodigoSocio.Text = "";
        txtNombreSocio.Text = "";
        txtNorIdentificacion.Text = "";
        rbtnSi.Checked = false;
        rbtnNo.Checked = false;
    }


    public class Header
    {
        public string NOMBRE_REPORTE { get; set; }
        public string NOMBRE_PDF { get; set; }
        public string DIRECTORIO_REPORTE { get; set; }
        public string GUARDAR_PDF { get; set; }
        public string DIRECTORIO_GUARDAR_PDF { get; set; }
        public string RETORNAR_BASE64 { get; set; }
    }

    public class Body
    {
        public string IDENTIFICACION { get; set; }
        public string SUBREPORT_DIR { get; set; }
        public string RATING_SCORING { get; set; }
        public string CALIFICACION_SCORING { get; set; }
        public string FECHA { get; set; }
        public string HORA { get; set; }
        public string USUARIO { get; set; }
    }

    public class Report
    {
        public Header header { get; set; }
        public Body body { get; set; }
    }

}
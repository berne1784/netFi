using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatosScoringCrediticio;
using CapaDeDatosScoringCrediticio.Models.Scoring;
using CapaDeValidacion;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Web.UI;

public partial class Credito_PopuScoringInterno : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopuPDFDOCSMART";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblNumeroCredito.Text = Request.QueryString["sNumeroCredito"].ToString();
            txtIdentificacion.Text = Request.QueryString["identificacion"].ToString();

            if (lblNumeroCredito.Text.Length == 0 || txtIdentificacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("ENVIO VALORES NULOS", "Información");
                return;
            }

            dvAcordeonTitular.Visible = false;
            dvAcordeonConyuge.Visible = false;
            dvAcordeonGarante.Visible = false;
            dvAcordeonConyugeGarante.Visible = false;
            this.ConsultaInfoScoring();
        }
    }

    protected void ConsultaInfoScoring()
    {
        string sError;

        try
        {
            //--Nueva consulta Scoring
            ProcedimientosScoringCrediticio procScoring = new ProcedimientosScoringCrediticio((objGeneral)Session["servidor"]);
            InfoScoringCrediticio infoScoringCrediticio = procScoring.InfoUltimaConsultaScoringAll(lblNumeroCredito.Text, out sError);

            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Información");
                return;
            }
            else
            {
                if (infoScoringCrediticio.dsTitular.Tables[0].Rows.Count > 0)
                {
                    DataSet dsTit = infoScoringCrediticio.dsTitular;
                    dvAcordeonTitular.Visible = true;
                    dvAcordeonConyuge.Visible = false;
                    txtNombreSocio.Text = dsTit.Tables[0].Rows[0]["SOCIO"].ToString();
                    txtCalificacionEquifax.Text = dsTit.Tables[0].Rows[0]["CALIFICACION_EQUIFAX"].ToString();
                    txtCalificacionScoring.Text = dsTit.Tables[0].Rows[0]["CALIFICACION_SCORING"].ToString();
                    txtSegmentoScoring.Text = dsTit.Tables[0].Rows[0]["RATING_SCORING"].ToString();
                    txtCodigoOficial.Text = dsTit.Tables[0].Rows[0]["CODIGO_OFICIAL"].ToString();
                    txtOficial.Text = dsTit.Tables[0].Rows[0]["NOMBRE_OFICIAL"].ToString();
                    txtFechaConsulta.Text = Convert.ToDateTime(dsTit.Tables[0].Rows[0]["FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy HH:mm:ss");

                    int codeScoring = int.Parse(dsTit.Tables[0].Rows[0]["RATING_CODE_SCORING"].ToString());

                    txtSegmentoScoring.Font.Bold = true;
                    txtSegmentoScoring.ForeColor = System.Drawing.ColorTranslator.FromHtml(this.getColorScoring(int.Parse(txtCalificacionScoring.Text)));

                    acordeonTitular.Style["display"] = "block";
                }

                try
                {
                    if (infoScoringCrediticio.dsConyugeTitular != null)
                    {
                        if (infoScoringCrediticio.dsConyugeTitular.Tables[0].Rows.Count > 0)
                        {
                            DataSet ds = infoScoringCrediticio.dsConyugeTitular;
                            dvAcordeonConyuge.Visible = true;
                            txtIdentificacionCony.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                            txtNombreSocioCony.Text = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                            txtCalificacionEquifaxCony.Text = ds.Tables[0].Rows[0]["CALIFICACION_EQUIFAX"].ToString();
                            txtCalificacionScoringCony.Text = ds.Tables[0].Rows[0]["CALIFICACION_SCORING"].ToString();
                            txtSegmentoScoringCony.Text = ds.Tables[0].Rows[0]["RATING_SCORING"].ToString();
                            txtCodigoOficialCony.Text = ds.Tables[0].Rows[0]["CODIGO_OFICIAL"].ToString();
                            txtOficialCony.Text = ds.Tables[0].Rows[0]["NOMBRE_OFICIAL"].ToString();
                            txtFechaConsultaCony.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy HH:mm:ss");

                            txtSegmentoScoringCony.Font.Bold = true;
                            txtSegmentoScoringCony.ForeColor = System.Drawing.ColorTranslator.FromHtml(this.getColorScoring(int.Parse(txtCalificacionScoringCony.Text)));
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex.ToString() + "\n");
                    OKMessageBox1.ShowMessage("Ha ocurrido un error al cargar información de Scoring Crediticio.", "Excepcion Cónyuge");
                    return;
                }

                if (infoScoringCrediticio.dsGarante != null)
                {
                    if (infoScoringCrediticio.dsGarante.Tables[0].Rows.Count > 0)
                    {
                        DataSet ds = infoScoringCrediticio.dsGarante;
                        dvAcordeonGarante.Visible = true;
                        txtIdentificacionGar1.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                        txtNombreSocioGar1.Text = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                        txtCalificacionEquifaxGar1.Text = ds.Tables[0].Rows[0]["CALIFICACION_EQUIFAX"].ToString();
                        txtCalificacionScoringGar1.Text = ds.Tables[0].Rows[0]["CALIFICACION_SCORING"].ToString();
                        txtSegmentoScoringGar1.Text = ds.Tables[0].Rows[0]["RATING_SCORING"].ToString();
                        txtCodigoOficialGar1.Text = ds.Tables[0].Rows[0]["CODIGO_OFICIAL"].ToString();
                        txtOficialGar1.Text = ds.Tables[0].Rows[0]["NOMBRE_OFICIAL"].ToString();
                        txtFechaConsultaGar1.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy HH:mm:ss");

                        txtSegmentoScoringGar1.Font.Bold = true;
                        txtSegmentoScoringGar1.ForeColor = System.Drawing.ColorTranslator.FromHtml(this.getColorScoring(int.Parse(txtCalificacionScoringGar1.Text)));
                    }
                }

                if (infoScoringCrediticio.dsConyugeGarante != null)
                {
                    if (infoScoringCrediticio.dsConyugeGarante.Tables[0].Rows.Count > 0)
                    {
                        DataSet ds = infoScoringCrediticio.dsConyugeGarante;
                        dvAcordeonConyugeGarante.Visible = true;
                        txtIdentificacionConyGar1.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                        txtNombreSocioConyGar1.Text = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                        txtCalificacionEquifaxConyGar1.Text = ds.Tables[0].Rows[0]["CALIFICACION_EQUIFAX"].ToString();
                        txtCalificacionScoringConyGar1.Text = ds.Tables[0].Rows[0]["CALIFICACION_SCORING"].ToString();
                        txtSegmentoScoringConyGar1.Text = ds.Tables[0].Rows[0]["RATING_SCORING"].ToString();
                        txtCodigoOficialConyGar1.Text = ds.Tables[0].Rows[0]["CODIGO_OFICIAL"].ToString();
                        txtOficialConyGar1.Text = ds.Tables[0].Rows[0]["NOMBRE_OFICIAL"].ToString();
                        txtFechaConsultaConyGar1.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CONSULTA"].ToString()).ToString("dd/MM/yyyy HH:mm:ss");

                        txtSegmentoScoringConyGar1.Font.Bold = true;
                        txtSegmentoScoringConyGar1.ForeColor = System.Drawing.ColorTranslator.FromHtml(this.getColorScoring(int.Parse(txtCalificacionScoringConyGar1.Text)));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            log.Error(ex.ToString() + "\n");
            OKMessageBox1.ShowMessage("Ha ocurrido un error al cargar información de Scoring Crediticio.", "Excepcion");
        }
    }

    protected string getColorScoring(int calificacionScoring)
    {
        string color = "";

        if (calificacionScoring >= 300 && calificacionScoring <= 499)
        {
            color = "#d83831";
        }
        else if (calificacionScoring >= 500 && calificacionScoring <= 600)
        {
            color = "#df653b";
        }
        else if (calificacionScoring >= 601 && calificacionScoring <= 660)
        {
            color = "#e7c36d";
        }
        else if (calificacionScoring >= 661 && calificacionScoring <= 780)
        {
            color = "#60b358";
        }
        else if (calificacionScoring >= 781 && calificacionScoring <= 1000)
        {
            color = "#99c555";
        }
        else
        {
            color = "#000000";
        }

        return color;
    }
}
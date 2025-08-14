using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.Data;
using CapaDeDatosRiesgos;
using System.Diagnostics;

public partial class Riesgos_Riesgos : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_RIESGOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer2.ActiveTabIndex = 0;

            TxtFechaRiesgo.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaIncial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            DeshabilitarDDL(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            CargarCombos(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ddlNivel11_SelectedIndexChanged(null, null);
            ddlNivel21_SelectedIndexChanged(null, null);
            ddlNivel31_SelectedIndexChanged(null, null);
            ddlNivel41_SelectedIndexChanged(null, null);
            ddlNivel51_SelectedIndexChanged(null, null);

            if (ddlNivel11.SelectedValue.Length == 0)
                pnlNivel1.Visible = false;
            else
                pnlNivel1.Visible = true;

            if (ddlNivel21.SelectedValue.Length == 0)
                pnlNivel2.Visible = false;
            else
                pnlNivel2.Visible = true;

            if (ddlNivel31.SelectedValue.Length == 0)
                pnlNivel3.Visible = false;
            else
                pnlNivel3.Visible = true;

            if (ddlNivel41.SelectedValue.Length == 0)
                pnlNivel4.Visible = false;
            else
                pnlNivel4.Visible = true;

            if (ddlNivel51.SelectedValue.Length == 0)
                pnlNivel5.Visible = false;
            else
                pnlNivel5.Visible = true;

            DatosCalificacion(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            CalificacionImpacto(ddlConfidencialidad.SelectedValue, ddlIntegridad.SelectedValue, ddlDisponibilidad.SelectedValue, 
                                out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            rblRiesgoOportunidad_SelectedIndexChanged(null, null);

            ConsultaImpacto(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ConsultaProbalidad(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

    }

    private void DeshabilitarDDL(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            foreach (Control pnl in pnlNiveles.Controls)
            {
                if (pnl is Panel)
                {
                    foreach (Control c in pnl.Controls)
                    {
                        if (c is DropDownList)
                        {
                            ((DropDownList)c).DataSource = "";
                            ((DropDownList)c).DataBind();

                            ((DropDownList)c).Visible = false;
                        }

                        if (c is Label)
                            ((Label)c).Text = "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : DESHABILITAR DDL";
            sMensajeError = "Ha ocurrido un error al momento de deshabilitar los ddl..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CargarCombos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVerror, sError, sCodigoDDl;
        int aux = 0, aux1 = 4;
        DataSet dsDatosDDL = null;

        try
        {
            DataSet ds = (new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).CargarNivelesCombos(out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        sCodigoDDl = ds.Tables[0].Rows[i]["CODIGO"].ToString();

                        foreach (Control pnl in pnlNiveles.Controls)
                        {
                            if (pnl is Panel)
                            {
                                if (pnl.ID == "pnlNivel" + ds.Tables[0].Rows[i]["CODIGO"].ToString())
                                {
                                    aux1 = 4;
                                    foreach (Control lblTit in pnl.Controls)
                                    {
                                        if (lblTit is Label)
                                        {
                                            ((Label)lblTit).Text = ds.Tables[0].Rows[i]["NOMBRE_NIVEL"].ToString();
                                            break;
                                        }
                                    }

                                    foreach (Control control in pnl.Controls)
                                    {
                                        if (int.Parse(ds.Tables[0].Rows[i]["NUMERO_COMBOS"].ToString()) > 0)
                                        {
                                            if (control is Label)
                                            {
                                                if (control.ID != "lblTituloNivel" + ds.Tables[0].Rows[i]["CODIGO"].ToString())
                                                {
                                                    ((Label)control).Text = ds.Tables[0].Rows[i][aux1].ToString();
                                                    aux1++;
                                                }
                                            }

                                            if (control is DropDownList)
                                            {
                                                if (control.ID == "ddlNivel" + sCodigoDDl + "1")
                                                {
                                                    DatosCombos(ds.Tables[0].Rows[i]["CODIGO"].ToString(), "01", "0", "0", out dsDatosDDL, out sMensajeError, out sEtiqueta);
                                                    if (sMensajeError.Length == 0)
                                                    {
                                                        ((DropDownList)control).DataValueField = "CODIGO";
                                                        ((DropDownList)control).DataTextField = "DESCRIPCION";

                                                        ((DropDownList)control).DataSource = dsDatosDDL.Tables[0];
                                                        ((DropDownList)control).DataBind();
                                                    }
                                                    else
                                                    {
                                                        return;
                                                    }
                                                }

                                                ((DropDownList)control).Visible = true;
                                                aux++;

                                                if (aux == int.Parse(ds.Tables[0].Rows[i]["NUMERO_COMBOS"].ToString()))
                                                {
                                                    aux = 0;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR COMBOS";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR COMBOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CARGAR COMBOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar los combos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void DatosCombos(string sCodigoNivel, string sCodigoCombo, string sNumeroComboAnt, string sCodigoComboAnt,
                             out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sPVerror, sError;

        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).DatosCombos(sCodigoNivel, sCodigoCombo, sNumeroComboAnt, sCodigoComboAnt, out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS COMBOS";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS COMBOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : DATOS COMBOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información de los combos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void DatosCalificacion(out string sMensajeError, out string sEtiqueta)
    {
        string sPVerror, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).CosultaCalificacion(out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                { 
                    ddlConfidencialidad.DataValueField = "CALIFICACION";
                    ddlConfidencialidad.DataTextField = "DESCRIPCION";

                    ddlConfidencialidad.DataSource = ds.Tables[0];
                    ddlConfidencialidad.DataBind();

                    //---

                    ddlIntegridad.DataValueField = "CALIFICACION";
                    ddlIntegridad.DataTextField = "DESCRIPCION";

                    ddlIntegridad.DataSource = ds.Tables[0];
                    ddlIntegridad.DataBind();

                    //---

                    ddlDisponibilidad.DataValueField = "CALIFICACION";
                    ddlDisponibilidad.DataTextField = "DESCRIPCION";

                    ddlDisponibilidad.DataSource = ds.Tables[0];
                    ddlDisponibilidad.DataBind();


                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CALIFICACIÓN";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CALIFICACIÓN";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : DATOS CALIFICACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de cargar la iformación de la calificación..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CalificacionImpacto(string sCodigoConfidencialidad, string sCodigoIntegridad, string sCodigoDisponibilidad, out string sMensajeError, out string sEtiqueta)
    {
        string sPVerror, sError;

        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            DataSet ds = (new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).CosultaCalificacionImpacto(sCodigoConfidencialidad,sCodigoIntegridad,sCodigoDisponibilidad,out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    ddlImpactoResultado.DataValueField = "CODIGO_IMPACTO";
                    ddlImpactoResultado.DataTextField = "DESCRIPCION";

                    ddlImpactoResultado.DataSource = ds.Tables[0];
                    ddlImpactoResultado.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CALIFICACIÓN IMPACTO";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CALIFICACIÓN IMPACTO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CALIFICACIÓN IMPACTO";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos de la calificación del impacto..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ConsultaProbalidad(out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ConsultaProbabilidad(out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    ddlProbabilidad.DataTextField = "DESCRIPCION";
                    ddlProbabilidad.DataValueField = "CODIGO_PROBABILIDAD";
                    ddlProbabilidad.DataSource = ds.Tables[0];
                    ddlProbabilidad.DataBind();

                    ddlProbabilidad_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CONSULTA PROBABILIDAD";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA PROBABILIDAD";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CONSULTA PROBABILIDAD";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información de la Probabilidad..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void DatoRiesgoInherente(string sCodigoProbabilidad, string sCodigoImpacto, out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).RiesgoInherente(sCodigoProbabilidad, sCodigoImpacto, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    lblCodigoRiesgoInherente.Text = ds.Tables[0].Rows[0]["CODIGO_RIESGO_INHERENTE"].ToString();
                    lblDescripcionRiesgoInherente.Text = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CONSULTA RIESGO INHERENTE";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA RIESGO INHERENTE";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CONSULTA RIESGO INHERENTE";
            sMensajeError = "Ha ocurrido un error al momento de Obtener el Riesgo Inherente..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ConsultaImpacto(out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ConsultaImpacto(out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    ddlImpacto.DataTextField = "DESCRIPCION";
                    ddlImpacto.DataValueField = "CODIGO_IMPACTO";
                    ddlImpacto.DataSource = ds.Tables[0];
                    ddlImpacto.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CONSULTA IMPACTO";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA IMPACTO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CONSULTA IMPACTO";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información del Impacto..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void cargarFactorRiesgo(string sDescripcion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).cargarFactorRiesgo(sDescripcion, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    grdFR.DataSource = ds.Tables[0];
                    grdFR.DataBind();

                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        grdFR.EmptyDataText = "0 Registros encontrados";
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR FACTOR RIESGO", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR FACTOR RIESGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR FACTOR RIESGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR FACTOR RIESGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR FACTOR RIESGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR FACTOR RIESGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    private void GuardarEliminarRiesgos(string sAccion, string sCodigoMacroProceso, string sCodigoProceso, string sCodigoFuncion,
                                        string sCodigoTipoR, string sCodigoOrigenR, string sCodigoFactorR, string sEventoRiesgo,
                                        string sPosibleCausa, string sConsecuencia, string sCodigoProbabilidad, string sCodigoImpacto,
                                        string sCodigoRiesgoInherente, string sFechaRiesgo, string sInputNumeroRiesgo,
                                        string sCodigoSubOriR, string sOportunidadMejorar,

                                       string sOportunidadRiesgo, string sNivel1Combo1, string sNivel1Combo2, string sNivel1Combo3, string sNivel1Combo4, string sNivel1Combo5,
                                       string sNivel2Combo1, string sNivel2Combo2, string sNivel2Combo3, string sNivel2Combo4, string sNivel2Combo5,
                                       string sNivel3Combo1, string sNivel3Combo2, string sNivel3Combo3, string sNivel3Combo4, string sNivel3Combo5,
                                       string sNivel4Combo1, string sNivel4Combo2, string sNivel4Combo3, string sNivel4Combo4, string sNivel4Combo5,

                                       string sValorActivosSegInfo, string sVulnerabilidadSegInfo, string sAmenazaSegInfo, string sCaliConfidencialidadInfo,
                                       string sCaliIntegridadInfo, string sCaliDisponibilidadInfo, string sCodigoImpactoInfo, string sDescripcionImapactoIfno,

                                        out string sOutPutNumeroRiesgo,
                                        out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutPutNumeroRiesgo = "";
        string sPvError, sError;

        lblNumRegistroGRD.Text = "0";

        try
        {
            if ((new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).GrabarRiesgoReestructuracion(sAccion, sCodigoMacroProceso, sCodigoProceso, sCodigoFuncion, sCodigoTipoR, sCodigoOrigenR,
                                                                               sCodigoFactorR, sEventoRiesgo, sPosibleCausa, sConsecuencia, sCodigoProbabilidad, sCodigoImpacto,
                                                                               sCodigoRiesgoInherente, sFechaRiesgo, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                               ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                               ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                               sInputNumeroRiesgo, sCodigoSubOriR, sOportunidadMejorar,

                                                                                sOportunidadRiesgo, sNivel1Combo1, sNivel1Combo2, sNivel1Combo3, sNivel1Combo4, sNivel1Combo5,
                                                                                sNivel2Combo1, sNivel2Combo2, sNivel2Combo3, sNivel2Combo4, sNivel2Combo5,
                                                                                sNivel3Combo1, sNivel3Combo2, sNivel3Combo3, sNivel3Combo4, sNivel3Combo5,
                                                                                sNivel4Combo1, sNivel4Combo2, sNivel4Combo3, sNivel4Combo4, sNivel4Combo5,

                                                                                sValorActivosSegInfo, sVulnerabilidadSegInfo, sAmenazaSegInfo, sCaliConfidencialidadInfo,
                                                                                sCaliIntegridadInfo, sCaliDisponibilidadInfo, sCodigoImpactoInfo, sDescripcionImapactoIfno,

                                                                                out sOutPutNumeroRiesgo, out sPvError, out sError))
            {
                if (sPvError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR ELIMINAR RIESGOS";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR ELIMINAR RIESGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : GUARDAR ELIMINAR RIESGOS";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaRiesgos(string sFechaInicial, string sFechaFinal, out string sMensajeError, out string sEtiquera)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiquera = "";
        sMensajeError = "";

        try
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaIncial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquera, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquera);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet ds = (new clsRiesgosReestructuracion(objGen)).ConsultaRiesgos(sFechaInicial, sFechaFinal, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    grdRiesgos.DataSource = ds.Tables[0];
                    grdRiesgos.DataBind();
                }
                else
                {
                    sEtiquera = "MENSAJE_BD : LISTA RIESGOS";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiquera = "ERROR : LISTA RIESGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiquera = "Exception :  LISTA RIESGOS";
            sMensajeError = "Ha ocurrido un error al momento de Buscar la Actividad." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    protected void btnConsultaFR_Click(object sender, EventArgs e)
    {
        cargarFactorRiesgo(txtFiltroFR.Text);
    }

    protected void grdFR_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
        }
    }

    protected void btnFactorRiesgo_Click(object sender, EventArgs e)
    {
        //btnFactorRiesgo_ModalPopupExtender.Show();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutNumeroRiesgo, sMensajeError, sEtiqueta;

        GuardarEliminarRiesgos("GRABAR", "0", "0", "0", "0", "0",
                               "0", txtEventoRiesgo.Text, txtPosibleCausa.Text, txtConsecuencia.Text, ddlProbabilidad.SelectedValue, ddlImpacto.SelectedValue, lblCodigoRiesgoInherente.Text,
                               TxtFechaRiesgo.Text, lblNumeroRiesgo.Text, "0", txtOportunidadMejora.Text,

                               rblRiesgoOportunidad.SelectedValue, ddlNivel11.SelectedValue, ddlNivel12.SelectedValue, ddlNivel13.SelectedValue, ddlNivel14.SelectedValue, ddlNivel15.SelectedValue,
                               ddlNivel21.SelectedValue, ddlNivel22.SelectedValue, ddlNivel23.SelectedValue, ddlNivel24.SelectedValue, ddlNivel25.SelectedValue,
                               ddlNivel31.SelectedValue, ddlNivel32.SelectedValue, ddlNivel33.SelectedValue, ddlNivel34.SelectedValue, ddlNivel35.SelectedValue,
                               ddlNivel41.SelectedValue, ddlNivel42.SelectedValue, ddlNivel43.SelectedValue, ddlNivel44.SelectedValue, ddlNivel45.SelectedValue,

                               txtValoracionActSeg.Text, txtVulnerabilidades.Text, txtAmenazas.Text, ddlConfidencialidad.SelectedValue,
                               ddlIntegridad.SelectedValue, ddlDisponibilidad.SelectedValue, ddlImpactoResultado.SelectedValue, ddlImpactoResultado.SelectedItem.ToString(),

                               out sOutNumeroRiesgo, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroRiesgo.Text = sOutNumeroRiesgo;
            OKMessageBox1.ShowMessage("La Información se ha guardado exitosamente.");
            btnGuardar.Enabled = false;

            ListaRiesgos(txtFechaIncial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("Riesgos.aspx");
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        //Nuevo();
    }

    protected void grdRiesgos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar_riesgo")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRiesgos.Rows[int.Parse(lblNumRegistroGRD.Text)].BackColor = System.Drawing.Color.White;

                grdRiesgos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistroGRD.Text = rowNum.ToString();

                lblNumeroRiesgo.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNumeroRiesgoGRDRIES")).Text;
                TxtFechaRiesgo.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblFechaRiesgoGRDRIES")).Text;

                txtEventoRiesgo.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblEventoRiesgoGRDRIES")).Text;
                txtPosibleCausa.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblPosibleCausaProGRDRIES")).Text;
                txtConsecuencia.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblConsecuenciaGRDRIES")).Text;
                ddlProbabilidad.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoProbabilidadGRDRIES")).Text;
                ddlImpacto.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoImpactoGRDRIES")).Text;
                lblCodigoRiesgoInherente.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoRiesgoInherenteGRDRIES")).Text;
                lblDescripcionRiesgoInherente.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblDescripRiesgoInherenteGRDRIES")).Text;

                //--NIVEL 1
                ddlNivel11.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel1Combo1CodGRDRIES")).Text;
                ddlNivel11_SelectedIndexChanged(null, null);

                ddlNivel12.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel1Combo2CodGRDRIES")).Text;
                ddlNivel12_SelectedIndexChanged(null, null);

                ddlNivel13.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel1Combo3CodGRDRIES")).Text;
                ddlNivel13_SelectedIndexChanged(null, null);

                ddlNivel14.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel1Combo4CodGRDRIES")).Text;
                ddlNivel14_SelectedIndexChanged(null, null);

                ddlNivel15.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel1Combo5CodGRDRIES")).Text;


                //--NIVEL 2
                ddlNivel21.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel2Combo1CodGRDRIES")).Text;
                ddlNivel21_SelectedIndexChanged(null, null);

                ddlNivel22.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel2Combo2CodGRDRIES")).Text;
                ddlNivel22_SelectedIndexChanged(null, null);

                ddlNivel23.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel2Combo3CodGRDRIES")).Text;
                ddlNivel23_SelectedIndexChanged(null, null);

                ddlNivel24.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel2Combo4CodGRDRIES")).Text;
                ddlNivel24_SelectedIndexChanged(null, null);

                ddlNivel25.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel2Combo5CodGRDRIES")).Text;

                //--NIVEL 3
                ddlNivel31.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel3Combo1CodGRDRIES")).Text;
                ddlNivel31_SelectedIndexChanged(null, null);

                ddlNivel32.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel3Combo2CodGRDRIES")).Text;
                ddlNivel32_SelectedIndexChanged(null, null);

                ddlNivel33.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel3Combo3CodGRDRIES")).Text;
                ddlNivel33_SelectedIndexChanged(null, null);

                ddlNivel34.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel3Combo4CodGRDRIES")).Text;
                ddlNivel34_SelectedIndexChanged(null, null);

                ddlNivel35.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel3Combo5CodGRDRIES")).Text;

                //--NIVEL 4
                ddlNivel41.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel4Combo1CodGRDRIES")).Text;
                ddlNivel41_SelectedIndexChanged(null, null);

                ddlNivel42.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel4Combo2CodGRDRIES")).Text;
                ddlNivel42_SelectedIndexChanged(null, null);

                ddlNivel43.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel4Combo3CodGRDRIES")).Text;
                ddlNivel43_SelectedIndexChanged(null, null);

                ddlNivel44.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel4Combo4CodGRDRIES")).Text;
                ddlNivel44_SelectedIndexChanged(null, null);

                ddlNivel45.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel4Combo5CodGRDRIES")).Text;

                rblRiesgoOportunidad.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblOportunidadRiesgoCodGRDRIES")).Text;
                rblRiesgoOportunidad_SelectedIndexChanged(null, null);

                txtOportunidadMejora.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblOportunidadMejoraGRDRIES")).Text;

                txtValoracionActSeg.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblValoracionActSegInfoGRDRIES")).Text;
                txtVulnerabilidades.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblVulnerabilidadGRDRIES")).Text;
                txtAmenazas.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblAmenazaGRDRIES")).Text;

                ddlConfidencialidad.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblConfidencialidadGRDRIES")).Text;
                ddlIntegridad.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblIntegridadGRDRIES")).Text;
                ddlDisponibilidad.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblDisponibilidadGRDRIES")).Text;
                ddlDisponibilidad_SelectedIndexChanged(null, null);

                ddlImpactoResultado.SelectedValue = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoImpactoInfoGRDRIES")).Text;
                TabContainer2.ActiveTabIndex = 0;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR RIESGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR RIESGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar_riego")
        {
            string sOutPutNumeroRiesgo, sMensajeError, sEtiqueta;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            GuardarEliminarRiesgos("ELIMINAR", "0", "0", "0", "0", "0", "0", "", "", "", ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoProbabilidadGRDRIES")).Text, ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoImpactoGRDRIES")).Text,
                                  ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoRiesgoInherenteGRDRIES")).Text, "01/01/1900",
                                  ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNumeroRiesgoGRDRIES")).Text, "0", "",

                                  rblRiesgoOportunidad.SelectedValue, ddlNivel11.SelectedValue, ddlNivel12.SelectedValue, ddlNivel13.SelectedValue, ddlNivel14.SelectedValue, ddlNivel15.SelectedValue,
                                  ddlNivel21.SelectedValue, ddlNivel22.SelectedValue, ddlNivel23.SelectedValue, ddlNivel24.SelectedValue, ddlNivel25.SelectedValue,
                                  ddlNivel31.SelectedValue, ddlNivel32.SelectedValue, ddlNivel33.SelectedValue, ddlNivel34.SelectedValue, ddlNivel35.SelectedValue,
                                  ddlNivel41.SelectedValue, ddlNivel42.SelectedValue, ddlNivel43.SelectedValue, ddlNivel44.SelectedValue, ddlNivel45.SelectedValue,

                                  txtValoracionActSeg.Text, txtVulnerabilidades.Text, txtAmenazas.Text, ddlConfidencialidad.SelectedValue,
                                  ddlIntegridad.SelectedValue, ddlDisponibilidad.SelectedValue, ddlImpactoResultado.SelectedValue, ddlImpactoResultado.SelectedItem.ToString(),

                                  out sOutPutNumeroRiesgo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                OKMessageBox2.ShowMessage("Los datos se eliminaron exitosamente.");
                ListaRiesgos(txtFechaIncial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaRiesgos(txtFechaIncial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region Nivel1DDL 
    protected void ddlNivel11_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("1", "02", "1", ddlNivel11.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel12.DataValueField = "CODIGO";
                ddlNivel12.DataTextField = "DESCRIPCION";

                ddlNivel12.DataSource = dsDatosDDL.Tables[0];
                ddlNivel12.DataBind();

                ddlNivel12_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N11", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N11");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel12_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("1", "03", "2", ddlNivel12.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel13.DataValueField = "CODIGO";
                ddlNivel13.DataTextField = "DESCRIPCION";

                ddlNivel13.DataSource = dsDatosDDL.Tables[0];
                ddlNivel13.DataBind();

                ddlNivel13_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N12", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N12");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel13_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("1", "04", "3", ddlNivel13.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel14.DataValueField = "CODIGO";
                ddlNivel14.DataTextField = "DESCRIPCION";

                ddlNivel14.DataSource = dsDatosDDL.Tables[0];
                ddlNivel14.DataBind();

                ddlNivel14_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N13", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N13");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel14_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("1", "05", "4", ddlNivel14.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel15.DataValueField = "CODIGO";
                ddlNivel15.DataTextField = "DESCRIPCION";

                ddlNivel15.DataSource = dsDatosDDL.Tables[0];
                ddlNivel15.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N14", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N14");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion


    #region Nivel2DDL
    protected void ddlNivel21_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("2", "02", "1", ddlNivel21.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel22.DataValueField = "CODIGO";
                ddlNivel22.DataTextField = "DESCRIPCION";

                ddlNivel22.DataSource = dsDatosDDL.Tables[0];
                ddlNivel22.DataBind();

                ddlNivel22_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N21", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N21");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel22_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("2", "03", "2", ddlNivel22.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel23.DataValueField = "CODIGO";
                ddlNivel23.DataTextField = "DESCRIPCION";

                ddlNivel23.DataSource = dsDatosDDL.Tables[0];
                ddlNivel23.DataBind();

                ddlNivel23_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N22", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N22");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel23_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("2", "04", "3", ddlNivel23.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel24.DataValueField = "CODIGO";
                ddlNivel24.DataTextField = "DESCRIPCION";

                ddlNivel24.DataSource = dsDatosDDL.Tables[0];
                ddlNivel24.DataBind();

                ddlNivel24_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N23", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N23");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel24_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("2", "05", "4", ddlNivel24.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel25.DataValueField = "CODIGO";
                ddlNivel25.DataTextField = "DESCRIPCION";

                ddlNivel25.DataSource = dsDatosDDL.Tables[0];
                ddlNivel25.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N24", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N24");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion;


    #region Nivel3DDL
    protected void ddlNivel31_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            divSeguridadInformacion.Visible = false;

            txtValoracionActSeg.Text = null;
            txtVulnerabilidades.Text = null;
            txtAmenazas.Text = null;
            ddlConfidencialidad.SelectedIndex = 0;
            ddlIntegridad.SelectedIndex = 0;
            ddlDisponibilidad.SelectedIndex = 0;


            if (ddlNivel31.SelectedValue == "07")
                divSeguridadInformacion.Visible = true;

            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("3", "02", "1", ddlNivel31.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel32.DataValueField = "CODIGO";
                ddlNivel32.DataTextField = "DESCRIPCION";

                ddlNivel32.DataSource = dsDatosDDL.Tables[0];
                ddlNivel32.DataBind();

                ddlNivel32_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N31", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N31");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel32_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("3", "03", "2", ddlNivel32.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel33.DataValueField = "CODIGO";
                ddlNivel33.DataTextField = "DESCRIPCION";

                ddlNivel33.DataSource = dsDatosDDL.Tables[0];
                ddlNivel33.DataBind();

                ddlNivel33_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N32", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N32");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel33_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("3", "04", "3", ddlNivel33.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel34.DataValueField = "CODIGO";
                ddlNivel34.DataTextField = "DESCRIPCION";

                ddlNivel34.DataSource = dsDatosDDL.Tables[0];
                ddlNivel34.DataBind();

                ddlNivel34_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N33", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N33");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel34_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("3", "05", "4", ddlNivel34.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel35.DataValueField = "CODIGO";
                ddlNivel35.DataTextField = "DESCRIPCION";

                ddlNivel35.DataSource = dsDatosDDL.Tables[0];
                ddlNivel35.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N34", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N34");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion


    #region Nivel4ddl
    protected void ddlNivel41_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("4", "02", "1", ddlNivel41.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel42.DataValueField = "CODIGO";
                ddlNivel42.DataTextField = "DESCRIPCION";

                ddlNivel42.DataSource = dsDatosDDL.Tables[0];
                ddlNivel42.DataBind();

                ddlNivel42_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N41", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N41");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel42_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("4", "03", "2", ddlNivel42.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel43.DataValueField = "CODIGO";
                ddlNivel43.DataTextField = "DESCRIPCION";

                ddlNivel43.DataSource = dsDatosDDL.Tables[0];
                ddlNivel43.DataBind();

                ddlNivel43_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N42", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N42");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel43_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("4", "04", "3", ddlNivel43.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel44.DataValueField = "CODIGO";
                ddlNivel44.DataTextField = "DESCRIPCION";

                ddlNivel44.DataSource = dsDatosDDL.Tables[0];
                ddlNivel44.DataBind();

                ddlNivel44_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N43", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N43");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel44_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("4", "05", "4", ddlNivel44.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel45.DataValueField = "CODIGO";
                ddlNivel45.DataTextField = "DESCRIPCION";

                ddlNivel45.DataSource = dsDatosDDL.Tables[0];
                ddlNivel45.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N44", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N44");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion


    #region Nivel5DDL
    protected void ddlNivel51_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("5", "02", "1", ddlNivel51.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel52.DataValueField = "CODIGO";
                ddlNivel52.DataTextField = "DESCRIPCION";

                ddlNivel52.DataSource = dsDatosDDL.Tables[0];
                ddlNivel52.DataBind();

                ddlNivel52_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N51", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N51");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel52_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("5", "03", "2", ddlNivel52.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel53.DataValueField = "CODIGO";
                ddlNivel53.DataTextField = "DESCRIPCION";

                ddlNivel53.DataSource = dsDatosDDL.Tables[0];
                ddlNivel53.DataBind();

                ddlNivel53_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N52", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N52");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel53_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("5", "04", "3", ddlNivel53.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel54.DataValueField = "CODIGO";
                ddlNivel54.DataTextField = "DESCRIPCION";

                ddlNivel54.DataSource = dsDatosDDL.Tables[0];
                ddlNivel54.DataBind();

                ddlNivel54_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N53", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N53");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlNivel54_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet dsDatosDDL = null;

            DatosCombos("5", "05", "4", ddlNivel54.SelectedValue, out dsDatosDDL, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivel55.DataValueField = "CODIGO";
                ddlNivel55.DataTextField = "DESCRIPCION";

                ddlNivel55.DataSource = dsDatosDDL.Tables[0];
                ddlNivel55.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR N54", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR N54");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion

    protected void ddlConfidencialidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        CalificacionImpacto(ddlConfidencialidad.SelectedValue, ddlIntegridad.SelectedValue, ddlDisponibilidad.SelectedValue,
                                out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlIntegridad_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        CalificacionImpacto(ddlConfidencialidad.SelectedValue, ddlIntegridad.SelectedValue, ddlDisponibilidad.SelectedValue,
                                out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlDisponibilidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        CalificacionImpacto(ddlConfidencialidad.SelectedValue, ddlIntegridad.SelectedValue, ddlDisponibilidad.SelectedValue,
                                out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblRiesgoOportunidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        divOportunidad.Visible = false;
        txtOportunidadMejora.Text = null;

        if (rblRiesgoOportunidad.SelectedValue == "O")
            divOportunidad.Visible = true;
    }

    protected void ddlProbabilidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DatoRiesgoInherente(ddlProbabilidad.SelectedValue, ddlImpacto.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlImpacto_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DatoRiesgoInherente(ddlProbabilidad.SelectedValue, ddlImpacto.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
}
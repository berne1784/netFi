using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeValidacion;
using CapaDatosObjetos;
using CapaDeDatosRiesgos;
using System.Diagnostics;
using System.Data;
using System.IO;
using ClosedXML.Excel;

public partial class Riesgos_AdminEventoRiesgo : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_EVEN_RISK";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            limpiarCampos();
            txtFechaIncial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaEve.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaInicialBusca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinalBusca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            btnBuscar_Click(null, null);

            ListarTipoControl();
            ListarDocControl();
            ListarFrecuencia();
            ListaAnexos(out sMensajeError, out sEtiqueta);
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

            ListaEstrategiaImplementar(out sMensajeError, out sEtiqueta);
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

            divAnexoControl.Visible = false;
            divEstrategiaImplementar.Visible = false;
            /*string sCodigoAnexo = "";
            if (lblCodigoCombo1N3.Text == "07")
                sCodigoAnexo = ddlAnexoControl.SelectedValue;
            else
                sCodigoAnexo = "-1";

            ListarRiesgoControl("0","0",ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue, ddlFrecuencia.SelectedValue, sCodigoAnexo);
            */
        }
    }

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }

    private void limpiarCampos()
    {
        lblNumRegistroGRD.Text = "0";
        lblNumEventoRiesgo.Text = "0";
        txtPorcCalculo.Text = "0";
        txtRiesgoResidual.Text = "0";
        txtEfectividadTipoControl.Text = "0";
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

        limpiarCampos();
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
                sEtiquera = "VALIDA FECHA";
                return;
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

    private void ListaAnexos(out string sMensajeError, out string sEtiqueta)
    {
        string sPVerror, sError;
        sEtiqueta = "";
        sMensajeError="";

        try
        {
            DataSet ds = (new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).ConsultaAnexos(out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    ddlAnexoControl.DataValueField = "CODIGO";
                    ddlAnexoControl.DataTextField = "DESCRIPCION";

                    ddlAnexoControl.DataSource = ds.Tables[0];
                    ddlAnexoControl.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : ANEXOS";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ANEXOS";
                sMensajeError = sError;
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

            sEtiqueta = "Exception :  ANEXOS";
            sMensajeError = "Ha ocurrido un error listar los anexos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaEstrategiaImplementar(out string sMensajeError, out string sEtiqueta)
    {
        string sPVerror, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).EstragiaImplementar(out sPVerror, out sError);
            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    ddlEstrategiaImpletar.DataValueField = "CODIGO_ESTRA_IMP";
                    ddlEstrategiaImpletar.DataTextField = "DESCRIPCION";

                    ddlEstrategiaImpletar.DataSource = ds.Tables[0];
                    ddlEstrategiaImpletar.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : ESTRATEGIA";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ESTRATEGIA";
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

            sEtiqueta = "Exception : ESTRATEGIA";
            sMensajeError = "Ha ocurrido un error al momento de obtener la estrategia a implementar..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void grdRiesgos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar_riesgo")
        {
            try
            {
                try
                {
                    ddlAnexoControl.SelectedIndex = 0;
                }
                catch (Exception ex) { }

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRiesgos.Rows[int.Parse(lblNumRegistroGRD.Text)].BackColor = System.Drawing.Color.White;

                grdRiesgos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistroGRD.Text = rowNum.ToString();

                lblNumEventoRiesgo.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNumeroRiesgoGRDRIES")).Text;

                lblCodigoCombo1N3.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblNivel3Combo1CodGRDRIES")).Text;

                lblCodigoProbabilidad.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoProbabilidadGRDRIES")).Text;
                lblCodigoImpacto.Text = ((Label)grdRiesgos.Rows[rowNum].FindControl("lblCodigoImpactoGRDRIES")).Text;

                if (lblCodigoCombo1N3.Text == "07")
                    divAnexoControl.Visible = true;
                else
                    divAnexoControl.Visible = false;

                //calcularEfectividadRiesgoControl();
                //calcularRiesgoResidual();
                //ListarCalificacionResidual();

                string sCodigoAnexo = "";
                if (lblCodigoCombo1N3.Text == "07")
                    sCodigoAnexo = ddlAnexoControl.SelectedValue;
                else
                    sCodigoAnexo = "-1";


                ListarRiesgoControl(lblCodigoProbabilidad.Text, lblCodigoImpacto.Text, ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue, ddlFrecuencia.SelectedValue, sCodigoAnexo);
                //calcularEfectividadRiesgoControl();
                //calcularRiesgoResidual();
                ListarCalificacionResidual();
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
    }

    private void calcularEfectividadRiesgoControl()
    {
        decimal efectividadTipoControl = Convert.ToDecimal(txtPorcCalculo.Text) * Convert.ToDecimal(txtValRiesgoControl.Text);
        txtEfectividadTipoControl.Text = Convert.ToString(efectividadTipoControl);
    }

    private void calcularRiesgoResidual()
    {
        decimal riesgoResidual = Convert.ToDecimal(txtValRiesgoControl.Text) - Convert.ToDecimal(txtEfectividadTipoControl.Text);
        txtRiesgoResidual.Text = Convert.ToString(riesgoResidual);
    }

    private void ListarCalificacionResidual()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ListaRiesgoResidual(txtRiesgoResidual.Text, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    ddlRiesgoResidual.DataTextField = "DESCRIPCION";
                    ddlRiesgoResidual.DataValueField = "CODIGO_RIESGO_RESIDUAL";
                    ddlRiesgoResidual.DataSource = ds.Tables[0];
                    ddlRiesgoResidual.DataBind();
                    ddlRiesgoResidual_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR CALIFICACION RESIDUAL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR CALIFICACION RESIDUAL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CALIFICACION RESIDUAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CALIFICACION RESIDUAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CALIFICACION RESIDUAL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CALIFICACION RESIDUAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ListarTipoControl()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ListaTipoControl(out sPVError, out sError);

            if(sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    ddlTipoControl.DataTextField = "DESCRIPCION";
                    ddlTipoControl.DataValueField = "CODIGO_TIPO_CONTROL";
                    ddlTipoControl.DataSource = ds.Tables[0];
                    ddlTipoControl.DataBind();
                    //ddlTipoControl_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR TIPO CONTROL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TIPO CONTROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR TIPO CONTROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TIPO CONTROL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TIPO CONTROL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TIPO CONTROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListarDocControl()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ListaDocControl(out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    ddlDocControl.DataTextField = "DESCRIPCION";
                    ddlDocControl.DataValueField = "CODIGO_DOCU_CONTROL";
                    ddlDocControl.DataSource = ds.Tables[0];
                    ddlDocControl.DataBind();
                    //ddlDocControl_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR DOC. CONTROL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR DOC. CONTROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DOC. CONTROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DOC. CONTROL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOC. CONTROL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DOC. CONTROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListarFrecuencia()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ListaFrecuencia(out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    ddlFrecuencia.DataTextField = "DESCRIPCION";
                    ddlFrecuencia.DataValueField = "CODIGO_FRECUENCIA";
                    ddlFrecuencia.DataSource = ds.Tables[0];
                    ddlFrecuencia.DataBind();
                    //ddlFrecuencia_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR FRECUENCIA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR FRECUENCIA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR FRECUENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR FRECUENCIA");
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
            OKMessageBox1.ShowMessage("" + ex, "Exception: ListarFrecuencia");
        }
    }

    private void ListarRiesgoControl(string sCodigoProbabilidad, string sCodigoImpacto, string sCodTipoControl, string sCodDocuControl, string sCodFrecuencia, string sCodSegInformacion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError ="", sPVError="";

        try
        {
            DataSet ds = (new clsRiesgosReestructuracion(objGen)).ListaRiesgoControl(sCodigoProbabilidad,sCodigoImpacto,sCodTipoControl, sCodDocuControl, sCodFrecuencia, sCodSegInformacion,out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    ddlRiesgoControl.DataTextField = "DESCRIPCION";
                    ddlRiesgoControl.DataValueField = "CODIGO_RIESGO_CONTROL";
                    ddlRiesgoControl.DataSource = ds.Tables[0];
                    ddlRiesgoControl.DataBind();
                    ddlRiesgoControl_SelectedIndexChanged(null, null);

                    txtValRiesgoControl.Text = ds.Tables[0].Rows[0]["VALOR_RIESGO_CONTROL"].ToString();

                    if (Convert.ToDecimal(ds.Tables[0].Rows[0]["RIESGO_RESIDUAL"].ToString()) < 0)
                        txtRiesgoResidual.Text = "0";
                    else
                        txtRiesgoResidual.Text = ds.Tables[0].Rows[0]["RIESGO_RESIDUAL"].ToString();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR RIESGO CONTROL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR RIESGO CONTROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RIESGO CONTROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR RIESGO CONTROL");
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
            //OKMessageBox1.ShowMessage("" + ex  + sError + sPVError, "Exception: ListarRiesgoControl");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RIESGO CONTROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR RIESGO CONTROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaAdminEventoRiesgo(string sFechaIcial, string sFechaFinal, out DataSet ds ,out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsRiesgosReestructuracion(objGen)).AdministracionRiesgosConsulta(sFechaIcial,sFechaFinal, out sPVError, out sError);//--DatosRiesgoAdmin
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS RIESGO ADMIN.";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS RIESGO ADMIN.";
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

            sEtiqueta = "Exception :  DATOS RIESGO ADMIN.";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Productos." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void ListaAdminEventoRiesgoExcel(string sFechaIcial, string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsRiesgosReestructuracion(objGen)).AdministracionRiesgosConsultaExcel(sFechaIcial, sFechaFinal, out sPVError, out sError);//--DatosRiesgoAdmin
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS RIESGO ADMIN. EXCEL";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS RIESGO ADMIN. EXCEL";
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

            sEtiqueta = "Exception :  DATOS RIESGO ADMIN. EXCEL";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Productos." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }


    private void DatosMapaCalor(string sFechaIcial, string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sError, sPVError;

        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsRiesgosReestructuracion(objGen)).DatosMapaCalorRes(((objUsario)Session["usuarios"]).SCodigoUser,sFechaIcial, sFechaFinal, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS MAPA DE CALOR";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS MAPA DE CALOR";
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

            sEtiqueta = "Exception :  DATOS MAPA DE CALOR";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los datos para el Mapa de Calor" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void ddlTipoControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sCodigoAnexo = "";
        if (lblCodigoCombo1N3.Text == "07")
            sCodigoAnexo = ddlAnexoControl.SelectedValue;
        else
            sCodigoAnexo = "-1";

        ListarRiesgoControl(lblCodigoProbabilidad.Text,lblCodigoImpacto.Text,ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue, ddlFrecuencia.SelectedValue, sCodigoAnexo);
        //calcularEfectividadRiesgoControl();
        //calcularRiesgoResidual();
        ListarCalificacionResidual();
    }

    protected void ddlDocControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sCodigoAnexo = "";
        if (lblCodigoCombo1N3.Text == "07")
            sCodigoAnexo = ddlAnexoControl.SelectedValue;
        else
            sCodigoAnexo = "-1";

        ListarRiesgoControl(lblCodigoProbabilidad.Text, lblCodigoImpacto.Text, ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue, ddlFrecuencia.SelectedValue, sCodigoAnexo);
        //calcularEfectividadRiesgoControl();
        //calcularRiesgoResidual();
        ListarCalificacionResidual();
    }

    protected void ddlFrecuencia_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sCodigoAnexo = "";
        if (lblCodigoCombo1N3.Text == "07")
            sCodigoAnexo = ddlAnexoControl.SelectedValue;
        else
            sCodigoAnexo = "-1";

        ListarRiesgoControl(lblCodigoProbabilidad.Text, lblCodigoImpacto.Text, ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue, ddlFrecuencia.SelectedValue, sCodigoAnexo);
        //calcularEfectividadRiesgoControl();
        //calcularRiesgoResidual();
        ListarCalificacionResidual();
    }

    protected void ddlAnexoControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sCodigoAnexo = "";
        if (lblCodigoCombo1N3.Text == "07")
            sCodigoAnexo = ddlAnexoControl.SelectedValue;
        else
            sCodigoAnexo = "-1";

        ListarRiesgoControl(lblCodigoProbabilidad.Text, lblCodigoImpacto.Text, ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue, ddlFrecuencia.SelectedValue, sCodigoAnexo);
        //calcularEfectividadRiesgoControl();
        //calcularRiesgoResidual();
        ListarCalificacionResidual();
    }

    protected void ddlRiesgoControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }

    protected void ddlRiesgoResidual_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblPlanAccionTexto.Visible = false;
        divEstrategiaImplementar.Visible = false;
        //divEstrategiaImplementar.Attributes.Add("style", "background-color:#FFFFFF");
        if (ddlRiesgoResidual.SelectedValue != "1") //--CODIGO 1 RIESGO BAJO
        {
            lblPlanAccionTexto.Visible = true;
            lblPlanAccionTexto.Text = "Requiere plan de acción.";
            try { ddlEstrategiaImpletar.SelectedIndex = 0; } catch { }
            divEstrategiaImplementar.Visible = true;
            //divEstrategiaImplementar.Attributes.Add("style", "background-color:#FFFFFF");
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, sEtiqueta, sMensajeError;
        try
        {
            string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtFechaEve.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if ((new clsRiesgosReestructuracion((objGeneral)Session["servidor"])).GuardarEnventoRiesgos("GRABAR", lblNumEventoRiesgo.Text,txtFechaEve.Text, 
                                                                                  ddlTipoControl.SelectedValue, ddlDocControl.SelectedValue,
                                                                                  ddlFrecuencia.SelectedValue,ddlRiesgoControl.SelectedValue, 
                                                                                  txtValRiesgoControl.Text, txtEfectividadTipoControl.Text, 
                                                                                  txtPorcCalculo.Text, ddlRiesgoResidual.SelectedValue, txtRiesgoResidual.Text,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                  ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, 
                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina,ddlAnexoControl.SelectedValue,txtInteresesGanados.Text.Length == 0 ? "0" : txtInteresesGanados.Text,
                                                                                  txtNumeroCredito.Text.Length == 0 ? "0": txtNumeroCredito.Text, txtValorPatrimonio.Text.Length == 0 ? "0" : txtValorPatrimonio.Text, 
                                                                                  txtNumCreditosPromedios.Text.Length == 0 ? "0" : txtNumCreditosPromedios.Text,
                                                                                  lblEstimacionPerdida.Text.Length == 0 ? "0" : lblEstimacionPerdida.Text, lblAfectacionPerdidaEstResult.Text.Length == 0 ? "0" : lblAfectacionPerdidaEstResult.Text, 
                                                                                  ddlRiesgoControl.SelectedValue == "4" ? "S" : "N",txtDescripTipoControl.Text,
                                                                                  txtDescripDocuControl.Text,txtDescripFrecuencia.Text,txtDescripAnexoControl.Text,ddlEstrategiaImpletar.SelectedValue,
                                                                                  out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los Datos se guardaron exitosamente.");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACION");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR GUARDAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR GUARDAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarAdminEvento_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaInicialBusca.Text, txtFechaFinalBusca.Text, out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        ListaAdminEventoRiesgo(txtFechaInicialBusca.Text, txtFechaFinalBusca.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdListaRiesgos.DataSource = ds.Tables[0];
            grdListaRiesgos.DataBind();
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

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        try
        {
            string ruta = @"C:\tempRiesgos";

            Directory.CreateDirectory(ruta);

            string sMensajeError, sEtiqueta, sFile;
            DataSet ds;

            string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaInicialBusca.Text, txtFechaFinalBusca.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListaAdminEventoRiesgoExcel(txtFechaInicialBusca.Text, txtFechaFinalBusca.Text, out ds, out sMensajeError, out sEtiqueta);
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

            var workbook = new XLWorkbook();
            var worksheetAdminEveR = workbook.Worksheets.Add("AdminEventoRiesgo");
            var worksheetMapaCalor = workbook.Worksheets.Add("Mapa de Calor");

            //****INICIO REPORTE ADMINISTRACIÓN DE EVENTOS DE RIESGOS****
            int aux1 = 1;

            worksheetAdminEveR.Cell("D" + aux1).SetValue("ADMINISTRACIÓN DE EVENTOS DE RIESGO").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheetAdminEveR.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            worksheetAdminEveR.Cell("D" + aux1).SetValue("FECHA INCIAL: " + txtFechaInicialBusca.Text).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
            worksheetAdminEveR.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            worksheetAdminEveR.Cell("D" + aux1).SetValue("FECHA FINAL: " + txtFechaFinalBusca.Text).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
            worksheetAdminEveR.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = ds.Tables[0].Columns.Count;
            for (int k = 0; k < ds.Tables[0].Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var Columnas = worksheetAdminEveR.Column(ColumnWidth).Width = ds.Tables[0].Columns[k].ToString().Length + 5;

                worksheetAdminEveR.Cell(aux1, 1 + k).SetValue(ds.Tables[0].Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheetAdminEveR.Cell("A" + (aux1 + 1)).Value = ds.Tables[0].AsEnumerable();

            //****FIN REPORTE ADMINISTRACIÓN DE EVENTOS DE RIESGOS****



            //*******INICION MAPA DE CALOR******
            DataTable dt = new DataTable();

            dt.Columns.Add("COLUMNA_IMP");
            dt.Columns.Add("FILA_IMP");
            dt.Columns.Add("VALOR_IMP");
            dt.Columns.Add("COLUMNA_PRO");
            dt.Columns.Add("FILA_PRO");
            dt.Columns.Add("VALOR_PRO");

            int aux3 = 0,
                aux4 = 0,
                sColumnImpacto = 3,//--columna de inicio para dibujar el mapa de calor 
                sRowImpacto = 3, //3 --fila de inicio para dibujar el mapa de calor 
                sValueColumRow = 4, //--valor en cual se va incrementar los ejes X y Y 
                sValorIniFor = 0,
                sRowColorIni = 0,
                sValueColorYGreen = 0,
                sValueColorYyellow = 0,
                sValueColumnaFinYellow = 0,
                sValueColumnaRestaYellow = 0,
                sValueColumnYellow = 0,
                sColumnaYellow = 0,
                sRowColorIniOrange = 0,
                sRowColorIniRed = 0,
                sIniForOrange = 0,
                sIniForRed = 0,
                sNumeroFilas = 0,
                sLetraMargen = 0;
            
            int sColumnProbalidad = 0, sRowProbabilidad = 0, sLinea1 = 0, sNewColumna = 0;
            string sLetraColumn, sLetraColumProb, sNewLetraColumna, sTituloImpacto, sTituloProbabilidad;
            sTituloImpacto = "IMPACTO";
            sTituloProbabilidad = "PROBABILIDAD";
            sRowColorIni = sRowImpacto;
            sNumeroFilas = sRowImpacto;
            sRowColorIniOrange = sRowImpacto;
            sRowColorIniRed = sRowImpacto;
            sValueColorYGreen = sValueColumRow;//-- -1
            sValueColorYyellow = sValueColumRow;
            sRowProbabilidad = sRowImpacto + sValueColumRow;
            sLinea1= (sRowImpacto + sValueColumRow) - 1;
            sValueColumnaFinYellow = sValueColumRow;
            sValueColumnaRestaYellow = sValueColumRow;
            sColumnaYellow = sColumnImpacto;
            sLetraMargen = sColumnImpacto + 1;

            sLetraColumn = RetornaColumnName(sColumnImpacto + 1);
            worksheetMapaCalor.Cell(sLetraColumn + (sRowImpacto -1)).SetValue("MAPA DE CALOR").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";

            sLetraColumProb = RetornaColumnName(sColumnImpacto + sValueColumRow);
            worksheetMapaCalor.Range(sLetraColumn + (sRowImpacto - 1), sLetraColumProb + (sRowImpacto - 1)).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            

            //--Dibuja la linea de Impacto
            sLetraColumn = RetornaColumnName(sColumnImpacto + 1);
            worksheetMapaCalor.Range(sLetraColumn + sRowImpacto, sLetraColumn + sLinea1).Style.Border.LeftBorder = XLBorderStyleValues.Thick;

            //--Escribimos el titulo "IMPACTO" y lo centramos
            sLetraColumn = RetornaColumnName(sColumnImpacto - 1);
            var DCI = worksheetMapaCalor.Column(sColumnImpacto - 1).Width = sTituloImpacto.Length + 7;
            worksheetMapaCalor.Cell(sLetraColumn + sRowImpacto).SetValue(sTituloImpacto).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheetMapaCalor.Range(sLetraColumn + sRowImpacto, sLetraColumn + sLinea1).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            //--Dibujamos la Linea de Probabilidad
            sLetraColumn = RetornaColumnName(sColumnImpacto + 1);
            sLetraColumProb = RetornaColumnName(sColumnImpacto + sValueColumRow);
            worksheetMapaCalor.Range(sLetraColumn + sLinea1, sLetraColumProb + sLinea1).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

            //--Escribimos el titulo "PROBABILIDAD" y lo centramos
            worksheetMapaCalor.Cell(sLetraColumn + (sLinea1 + 2)).SetValue(sTituloProbabilidad).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheetMapaCalor.Range(sLetraColumn + (sLinea1 + 2), sLetraColumProb + (sLinea1 + 2)).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            //---for para agregar los margenes al mapa de calor
            for (int i = 0; i < sValueColumRow; i++)
            {
                for (int j = 0; j < sValueColumRow; j++)
                {
                    sLetraColumn = RetornaColumnName(sLetraMargen);
                    worksheetMapaCalor.Range(sLetraColumn + sNumeroFilas).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    sLetraMargen++;
                }
                sLetraMargen = sColumnImpacto + 1;
                sNumeroFilas++;
            }


            //--for para agregar los numero del mapa de calor y lo guardamos en una tabla
            sValorIniFor = sValueColumRow + 1; //--+1
            for (int i = 0; i < sValorIniFor; i++)
            {
                DataRow dr = dt.NewRow();

                sLetraColumn = RetornaColumnName(sColumnImpacto);
                worksheetMapaCalor.Cell(sLetraColumn + sRowImpacto).SetValue(sValueColumRow).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";

                dr["COLUMNA_IMP"] = sColumnImpacto;
                dr["FILA_IMP"] = sRowImpacto;
                dr["VALOR_IMP"] = sValueColumRow;

                sColumnProbalidad = sColumnImpacto + sValueColumRow;
                sLetraColumn = RetornaColumnName(sColumnProbalidad);
                worksheetMapaCalor.Cell(sLetraColumn + sRowProbabilidad).SetValue(sValueColumRow).Style.Font.SetFontSize(14).Alignment.SetVertical(XLAlignmentVerticalValues.Top).Font.SetBold(true).Font.FontName = "Arial";

                dr["COLUMNA_PRO"] = sColumnProbalidad;
                dr["FILA_PRO"] = sRowProbabilidad;
                dr["VALOR_PRO"] = sValueColumRow;

                dt.Rows.Add(dr);

                var DC = worksheetMapaCalor.Column(sColumnProbalidad).Width = 20;
                var DR = worksheetMapaCalor.Row(sRowImpacto).Height = 50;

                sRowImpacto++;
                sValueColumRow--;
            }

            var DC1 = worksheetMapaCalor.Column(sColumnImpacto).Width = 3;//--3
            var DR1 = worksheetMapaCalor.Row(sRowImpacto - 1).Height = 20;

            //---Color verde
            sLetraColumn = RetornaColumnName(sColumnImpacto + 1);//Border.SetOutsideBorder(XLBorderStyleValues.Thin)
            worksheetMapaCalor.Range(sLetraColumn + (sRowColorIni), sLetraColumn + sLinea1).Style.Fill.BackgroundColor = XLColor.FromArgb(0x32CD32);//--sRowColorIni + 1

            sLetraColumProb = RetornaColumnName(sColumnImpacto + sValueColorYGreen);
            worksheetMapaCalor.Range(sLetraColumn + sLinea1, sLetraColumProb + sLinea1).Style.Fill.BackgroundColor = XLColor.FromArgb(0x32CD32);


            //--Color Amarrillo
            sLetraColumn = RetornaColumnName(sColumnImpacto + 2);
            sColumnaYellow = sColumnImpacto + sValueColumnaFinYellow;
            sRowColorIni = sRowColorIni - 1;
            for (int i = 0; i < sValueColumnaFinYellow; i++)
            {
                sValueColumnaRestaYellow--;

                sValueColumnYellow = sColumnaYellow - sValueColumnaRestaYellow;

                sLetraColumProb = RetornaColumnName(sValueColumnYellow);
                worksheetMapaCalor.Range(sLetraColumn + sRowColorIni, sLetraColumProb + sRowColorIni).Style.Fill.BackgroundColor = XLColor.FromArgb(0xFFFF00);

                if (i != (sValueColumnaFinYellow)) //-- -2
                    sLetraColumn = RetornaColumnName(sColumnImpacto + 2);//-- + 2
                else
                    sLetraColumn = RetornaColumnName(sColumnImpacto + sValueColumnaFinYellow);

                sRowColorIni++;
            }

            
            //---Color Naranja
            aux3 = 3;// 2
            aux4 = 2;
            sIniForOrange = sValueColumnaFinYellow - 2 ;// -1

            /*OKMessageBox1.ShowMessage("" + sIniForOrange);
            return;*/

            for (int i = 0; i < sIniForOrange; i++)
            {
                if (i == (sIniForOrange)) // -1
                    aux4 = (sColumnImpacto + aux3);
                else
                    aux4 = (sColumnImpacto + aux3 + 1);

                sLetraColumn = RetornaColumnName(sColumnImpacto + aux3);
                sLetraColumProb = RetornaColumnName(aux4);
                worksheetMapaCalor.Range(sLetraColumn + sRowColorIniOrange, sLetraColumProb + sRowColorIniOrange).Style.Fill.BackgroundColor = XLColor.FromArgb(0xDBA901);

                if (i != 0)
                    aux3++;

                sRowColorIniOrange++;
            }

            
            //--Color Rojo
            aux3 = 4;//--4
            sIniForRed = sValueColumnaFinYellow - 3;//--3
            for (int i = 0; i < sIniForRed; i++)
            {
                sLetraColumn = RetornaColumnName(sColumnImpacto + aux3);
                sLetraColumProb = RetornaColumnName(sValueColumnYellow);
                worksheetMapaCalor.Range(sLetraColumn + sRowColorIniRed, sLetraColumProb + sRowColorIniRed).Style.Fill.BackgroundColor = XLColor.FromArgb(0,255,0,0);
                sRowColorIniRed++;
                aux3++;
            }

            //---Obtenemos los datos de la base de datos y lo colocamos en el mapa de calor
            DatosMapaCalor(txtFechaInicialBusca.Text, txtFechaFinalBusca.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    if (ds.Tables[0].Rows[i]["EJE_IMPACTO"].ToString() == dt.Rows[j]["VALOR_IMP"].ToString())
                    {
                        sNewColumna = int.Parse(dt.Rows[j]["COLUMNA_IMP"].ToString()) + int.Parse(ds.Tables[0].Rows[i]["EJE_PROBABILIDAD"].ToString());

                        sNewLetraColumna = RetornaColumnName(sNewColumna);
                        worksheetMapaCalor.Cell(sNewLetraColumna + dt.Rows[j]["FILA_IMP"].ToString()).SetValue(ds.Tables[0].Rows[i]["NUMERO_RIESGOS"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                        worksheetMapaCalor.Cell(sNewLetraColumna + dt.Rows[j]["FILA_IMP"].ToString()).SetValue(ds.Tables[0].Rows[i]["NUMERO_RIESGOS"].ToString()).Comment.AddText(ds.Tables[0].Rows[i]["CODIGOS_RIESGO"].ToString()).SetFontSize(14).SetBold(true).FontName = "Arial";
                    }
                }
            }
            
            workbook.SaveAs(@"" + ruta + "\\AdminEventoRiesgo.xlsx");
            sFile = @"" + ruta + "\\AdminEventoRiesgo.xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\AdminEventoRiesgo.xlsx", false);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESCARGA EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESCARGA EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCalculoPerdidaEstResulado_Click(object sender, EventArgs e)
    {
        try
        {
            lblAfectacionPerdidaEstResult.Text = Convert.ToDecimal(Convert.ToDecimal(txtInteresesGanados.Text) / Convert.ToDecimal(txtNumeroCredito.Text)).ToString("#####0.00");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CALCULO ESTADO RESULTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CALCULO ESTADO RESULTADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCalculoAfecPatrimonio_Click(object sender, EventArgs e)
    {
        try
        {
            lblEstimacionPerdida.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPatrimonio.Text) / Convert.ToDecimal(txtNumCreditosPromedios.Text)).ToString("#####0.00");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CALCULO AFECTACIÓN PATRIMONIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CALCULO AFECTACIÓN PATRIMONIO");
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
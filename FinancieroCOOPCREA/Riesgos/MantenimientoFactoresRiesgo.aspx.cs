using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosRiesgos;
using CapaDeValidacion;
using System.Diagnostics;
using System.Data;

public partial class Riesgos_MantenimientoFactoresRiesgo : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "FACTOR_RIESGO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlEstado_SelectedIndexChanged(null, null);
        }
    }

    private void GuardarEliminarRiesgos(string sAccion, string sInputCodigo, string sDescripcion, string sEstado, out string sOutCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutCodigo = "";
        lblNumRegistro.Text = "0";
        string sPvError, sError;
        try
        {
            if ((new clsRiesgos((objGeneral)Session["servidor"])).GrabarFactorRiesgo(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser,sInputCodigo, sDescripcion, sEstado, out sOutCodigo, out sPvError, out sError))
            {
                if (sPvError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR FACTOR RIESGO";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR FACTOR RIESGO";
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

            sEtiqueta = "Exception : GUARDAR ELIMINAR FACTOR RIESGO";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    
    private void ListaFactoresRiesgos(string sTipoConsulta, string sFiltro, out string sMensajeError, out string sEtiquera)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiquera = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgos(objGen)).ConsultaFactoresRiesgo(sTipoConsulta,sFiltro, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    grdFactorRiesgo.DataSource = ds.Tables[0];
                    grdFactorRiesgo.DataBind();
                }
                else
                {
                    sEtiquera = "MENSAJE_BD : LISTA FACTORES RIESGOS";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiquera = "ERROR : LISTA FACTORES RIESGOS";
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

            sEtiquera = "Exception :  LISTA FACTORES RIESGOS";
            sMensajeError = "Ha ocurrido un error al momento de realizar la busqueda." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Nuevo()
    {
        lblCodigoFact.Text = null;
        txtDescripcion.Text = null;
        ddlEstado.SelectedIndex = 0;
        ddlEstado_SelectedIndexChanged(null, null);
    }

    protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoEstado.Text = ddlEstado.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("MantenimientoFactoresRiesgo.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutCodigo, sMensajeError, sEtiqueta;

        GuardarEliminarRiesgos("GRABAR", lblCodigoFact.Text, txtDescripcion.Text, txtCodigoEstado.Text,
                               out sOutCodigo, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblCodigoFact.Text = sOutCodigo;
            OKMessageBox.ShowMessage("La Información se ha guardado exitosamente.");
            ListaFactoresRiesgos("T", txtFiltro.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaFactoresRiesgos(rblTipoBusqueda.SelectedValue, txtFiltro.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdFactorRiesgo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdFactorRiesgo.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdFactorRiesgo.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistro.Text = rowNum.ToString();

                lblCodigoFact.Text = ((Label)grdFactorRiesgo.Rows[rowNum].FindControl("lblCodigoGRDFACTRIES")).Text;
                txtDescripcion.Text = ((Label)grdFactorRiesgo.Rows[rowNum].FindControl("lblDescripcionGRDFACTRIES")).Text;
                ddlEstado.SelectedValue = ((Label)grdFactorRiesgo.Rows[rowNum].FindControl("lblEstadoGRDFACTRIES")).Text;
                ddlEstado_SelectedIndexChanged(null, null);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR FACTOR RIESGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR FACTOR RIESGO");
                    return;
                }
                else
                {
                    OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


        if (e.CommandName == "eliminar")
        {
            try
            {
                string sOutCodigo, sMensajeError, sEtiqueta;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdFactorRiesgo.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdFactorRiesgo.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumRegistro.Text = rowNum.ToString();

                GuardarEliminarRiesgos("ELIMINAR", ((Label)grdFactorRiesgo.Rows[rowNum].FindControl("lblCodigoGRDFACTRIES")).Text, "", "", 
                                       out sOutCodigo, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox.ShowMessage("El registro se ha eliminado exitosamente.");

                    ListaFactoresRiesgos("T", txtFiltro.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox.ShowMessage(sMensajeAUDI, sEtiqueta);
                            return;
                        }
                        else
                        {
                            OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    Nuevo();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox.ShowMessage(sMensajeAUDI, sEtiqueta);
                        return;
                    }
                    else
                    {
                        OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR FACTOR RIESGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR FACTOR RIESGO");
                    return;
                }
                else
                {
                    OKMessageBox.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
    }
}
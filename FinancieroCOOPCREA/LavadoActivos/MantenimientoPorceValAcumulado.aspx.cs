using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using CapaDeDatosLavadoActivos;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class LavadoActivos_MantenimientoPorceValAcumulado : System.Web.UI.Page
{
    string  sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_IND_OPE_ACU";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }

    private void GuardarEliminarValorAcumulado(string sAccion, string sInputCodigo, string sDescripcion, string sPorcentaje, string sNivelRiesgo,
                                               out string sOutCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutCodigo = "";
        lblNumRegistro.Text = "0";

        string sPvError, sError;
        try
        {
            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).GrabarConfPorceValAcumulado(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, sInputCodigo, sDescripcion, sPorcentaje, sNivelRiesgo,
                                                                                                    out sOutCodigo, out sPvError, out sError))
            {
                if (sPvError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR VALOR ACUMULADO";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR VALOR ACUMULADO";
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

            sEtiqueta = "Exception : GUARDAR ELIMINAR VALOR ACUMULADO";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaValorAcumulado(string sTipoConsulta, string sFiltro, out string sMensajeError, out string sEtiquera)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiquera = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsLavadoActivos(objGen)).ConsultaConfPorceValAcumulado(sTipoConsulta, sFiltro, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    grdValorAcumulado.DataSource = ds.Tables[0];
                    grdValorAcumulado.DataBind();
                }
                else
                {
                    sEtiquera = "MENSAJE_BD : LISTA VALOR ACUMULADO";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiquera = "ERROR : LISTA VALOR ACUMULADO";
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

            sEtiquera = "Exception :  LISTA VALOR ACUMULADO";
            sMensajeError = "Ha ocurrido un error al momento de realizar la busqueda." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Nuevo()
    {
        lblCodigoValAcu.Text = null;
        txtDescripcion.Text = null;
        txtPorcentaje.Text = null;
        ddlNivelRiesgo.SelectedIndex = 0;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Nuevo();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutCodigo, sMensajeError, sEtiqueta;

        GuardarEliminarValorAcumulado("GRABAR", lblCodigoValAcu.Text, txtDescripcion.Text, txtPorcentaje.Text, ddlNivelRiesgo.SelectedValue,
                                      out sOutCodigo, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblCodigoValAcu.Text = sOutCodigo;

            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

            ListaValorAcumulado("C", lblCodigoValAcu.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaValorAcumulado(rblTipoBusqueda.SelectedValue, txtFiltro.Text, out sMensajeError, out sEtiqueta);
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

    protected void grdValorAcumulado_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdValorAcumulado.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdValorAcumulado.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistro.Text = rowNum.ToString();

                lblCodigoValAcu.Text = ((Label)grdValorAcumulado.Rows[rowNum].FindControl("lblCodigoGRDVALACU")).Text;
                txtDescripcion.Text = ((Label)grdValorAcumulado.Rows[rowNum].FindControl("lblDescripcionGRDVALACU")).Text;
                txtPorcentaje.Text = ((Label)grdValorAcumulado.Rows[rowNum].FindControl("lblPorcentajeGRDVALACU")).Text;
                ddlNivelRiesgo.SelectedValue = ((Label)grdValorAcumulado.Rows[rowNum].FindControl("lblNivelRiesgoGRDVALACU")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR ACUMULADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR ACUMULADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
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

                grdValorAcumulado.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdValorAcumulado.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumRegistro.Text = rowNum.ToString();

                GuardarEliminarValorAcumulado("ELIMINAR", ((Label)grdValorAcumulado.Rows[rowNum].FindControl("lblCodigoGRDVALACU")).Text, "", "0","1",
                                              out sOutCodigo, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El registro se ha eliminado exitosamente.");

                    ListaValorAcumulado("T", txtFiltro.Text, out sMensajeError, out sEtiqueta);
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

                    Nuevo();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR ACUMULADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR ACUMULADO");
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
}
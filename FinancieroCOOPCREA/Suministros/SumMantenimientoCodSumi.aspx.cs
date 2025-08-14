using CapaDatosExtremeMediator.Modelos;
using CapaDatosObjetos;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Suministros_SumMantenimientoCodSumi : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_RECEPCION_SUMINISTROS";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    private void listaCodigoSuministro(out string sMensajeError, out string sEtiqueta)
    {
        string sError, sPV_Error;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).listaIniCodigoSumi(rblTipoBusqueda.SelectedValue, txtReferencia.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdListaCodigo.DataSource = ds.Tables[0];
                    grdListaCodigo.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CODIGOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CODIGOS";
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

            sEtiqueta = "Exception : LISTA CODIGOS";
            sMensajeError = "" + ex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumMantenimientoCodSumi.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOUtNumRegistro, sPv_Error = "", sError = "", mensajeError, etiqueta;

        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).guardarIniCodigoSuministros("GRABAR", txtCodigo.Text, txtDescripcion.Text,
                                                                     ddlEstado.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                     ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                     ((objUsario)Session["usuarios"]).SNombreMaquina, lblNumeroRegistro.Text.Trim().Length == 0 ? "0" : lblNumeroRegistro.Text,
                                                                     out sOUtNumRegistro, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    lblNumeroRegistro.Text = sOUtNumRegistro;
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente");

                    listaCodigoSuministro(out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECEPCIÓN SUMINISTROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex + sPv_Error + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        listaCodigoSuministro(out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            return;
        }
    }

    protected void grdListaCodigo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sOUtNumRegistro, sPv_Error, sError, mensajeError, etiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaCodigo.Rows.Count; i++)
                    grdListaCodigo.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdListaCodigo.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                txtCodigo.Text = ((Label)grdListaCodigo.Rows[numRow].FindControl("lblCodigoGRDLSTCOD")).Text;
                lblNumeroRegistro.Text = ((Label)grdListaCodigo.Rows[numRow].FindControl("lblNumRegistroGRDLSTCOD")).Text;
                txtDescripcion.Text = ((Label)grdListaCodigo.Rows[numRow].FindControl("lblDescripcionGRDLSTCOD")).Text;
                ddlEstado.SelectedValue = ((Label)grdListaCodigo.Rows[numRow].FindControl("lblEstadoGRDLSTCOD")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
            int numRow = int.Parse(e.CommandArgument.ToString());

            try
            {
                if ((new clsSuministros((objGeneral)Session["servidor"])).guardarIniCodigoSuministros("ELIMINAR", ((Label)grdListaCodigo.Rows[numRow].FindControl("lblCodigoGRDLSTCOD")).Text, ((Label)grdListaCodigo.Rows[numRow].FindControl("lblDescripcionGRDLSTCOD")).Text,
                                                                     ((Label)grdListaCodigo.Rows[numRow].FindControl("lblEstadoGRDLSTCOD")).Text, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                     ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                     ((objUsario)Session["usuarios"]).SNombreMaquina, ((Label)grdListaCodigo.Rows[numRow].FindControl("lblNumRegistroGRDLSTCOD")).Text,
                                                                     out sOUtNumRegistro, out sPv_Error, out sError))
                {
                    if (sPv_Error.Length == 0)
                    {
                        lblNumeroRegistro.Text = sOUtNumRegistro;
                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("La información se elimino exitosamente");

                        listaCodigoSuministro(out mensajeError, out etiqueta);
                        if (mensajeError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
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
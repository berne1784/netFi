using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Caja_CajaAutorizacionReversos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAJA_AUTO_TRX_OT";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            _ListaTrasanccionesReverso(out sMensajeError, out sEtiqueta);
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

    private void _ListaTrasanccionesReverso(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"]))._ListaTransaReversos(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length == 0)
            {
                grdTransaccionesRev.DataSource = ds;
                grdTransaccionesRev.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TRANSACCIONES";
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

            sEtiqueta = "Exception : LISTA TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento del procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void grdTransaccionesRev_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "", sEtiqueta = "";
        try
        {
            for (int i = 0; i < grdTransaccionesRev.Rows.Count; i++)
            {
                if (((DropDownList)grdTransaccionesRev.Rows[i].FindControl("ddlEstadosGRDTRXREV")).SelectedValue == "A" ||
                   ((DropDownList)grdTransaccionesRev.Rows[i].FindControl("ddlEstadosGRDTRXREV")).SelectedValue == "N")
                {
                    if ((new clsCaja((objGeneral)Session["servidor"]))._AprobacionReverso(((objUsario)Session["usuarios"]).SCodigoEmp, ((Label)grdTransaccionesRev.Rows[i].FindControl("lblCodigoMovimientoGRDTRXREV")).Text,
                                                                                          ((DropDownList)grdTransaccionesRev.Rows[i].FindControl("ddlEstadosGRDTRXREV")).SelectedValue, 
                                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length != 0)
                        {
                            sMensajeError = sMensajeError + "Cajero: " + ((Label)grdTransaccionesRev.Rows[i].FindControl("lblNombreCajeroGRDTRXREV")).Text + "<br>" +
                                                            "Código Transacción: " + ((Label)grdTransaccionesRev.Rows[i].FindControl("lblCodigoMovimientoGRDTRXREV")).Text + "<br>" +
                                                            "MENSAJE BD: " + sPV_Error + "<br>";
                        }
                    }
                    else
                    {
                        sMensajeError = sMensajeError + "Cajero: " + ((Label)grdTransaccionesRev.Rows[i].FindControl("lblNombreCajeroGRDTRXREV")).Text + "<br>" +
                                                        "Código Transacción: " + ((Label)grdTransaccionesRev.Rows[i].FindControl("lblCodigoMovimientoGRDTRXREV")).Text + "<br>" +
                                                        "ERROR : " + sError + "<br>";
                    }
                }
            }

            if (sMensajeError.Length == 0)
            {
                OKMessageBox1.ShowMessage("Las transacciones fueron procesadas exitosamente.");

                _ListaTrasanccionesReverso(out sMensajeError, out sEtiqueta);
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TRANSACCIONES NO PROCESADAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TRANSACCIONES NO PROCESADAS");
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

        

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void ddlEstadosGRDTRXREV_SelectedIndexChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdTransaccionesRev.Rows.Count; i++)
        {
            if (((DropDownList)grdTransaccionesRev.Rows[i].FindControl("ddlEstadosGRDTRXREV")).SelectedValue == "-1")
                grdTransaccionesRev.Rows[i].BackColor = System.Drawing.Color.White;

            if (((DropDownList)grdTransaccionesRev.Rows[i].FindControl("ddlEstadosGRDTRXREV")).SelectedValue == "A")
                grdTransaccionesRev.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#67f90e");

            if (((DropDownList)grdTransaccionesRev.Rows[i].FindControl("ddlEstadosGRDTRXREV")).SelectedValue == "N")
                grdTransaccionesRev.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#f95d5d");

        }
    }
}
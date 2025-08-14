using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosActivosFijos;
using CapaDatosObjetos;
using CapaDeValidacion;
using Org.BouncyCastle.Asn1.X509;
using iTextSharp.text.pdf.codec.wmf;

public partial class ActivosFijos_ActBandejaDevolucionBienes : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_BAN_DEV_SOLI";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void Documentos()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).bandejaSoliDevolicionActivos(rblTipoBusqueda.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp,"1", TxtFechaInicial.Text, txtFechaFinal.Text, out sError);
            if (sError.Length == 0)
            {
                grdDocumentos.DataSource = ds.Tables[0];
                grdDocumentos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DOCUMENTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DOCUMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void aceptarDevolucion(string codigoDevolucion, string estado, string observaciones, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).aceptarDevolucion(codigoDevolucion, estado, observaciones, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                       ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                       ((objUsario)Session["usuarios"]).SCodSuc, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    etiqueta = "MENSAJE_BD: ACEPTAR DEVOLUCIÓN";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR: ACEPTAR DEVOLUCIÓN";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: ACEPTAR DEVOLUCIÓN";
            mensajeError = "" + ex;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "T")
            pnlFechas.Enabled = false;
    }    

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Documentos();
    }

    protected void grdDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "guardar")
        {
            try
            {
                for (int i = 0; i < grdDocumentos.Rows.Count; i++)
                    grdDocumentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (((Label)grdDocumentos.Rows[rowNum].FindControl("lblNumDocumentoGRD")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código de devolución");
                    return;
                }

                if (((DropDownList)grdDocumentos.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue == "-1")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el estado del registro.");
                    return;
                }

                if (((TextBox)grdDocumentos.Rows[rowNum].FindControl("txtObservacionesGRD")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }

                aceptarDevolucion(((Label)grdDocumentos.Rows[rowNum].FindControl("lblNumDocumentoGRD")).Text, 
                                  ((DropDownList)grdDocumentos.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue, 
                                  ((TextBox)grdDocumentos.Rows[rowNum].FindControl("txtObservacionesGRD")).Text, 
                                  out mensajeError, out etiqueta);
                if (mensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                    Documentos();
                }
                else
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
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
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
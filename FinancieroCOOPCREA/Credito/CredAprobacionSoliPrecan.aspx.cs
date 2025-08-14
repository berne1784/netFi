using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_CredAprobacionSoliPrecan : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_APROB_SOLI_PRECAN";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            listaSolicitudes(out sMensajeError, out sEtiqueta);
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

    private void listaSolicitudes(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            DataSet ds = (new clsPagosCredito((objGeneral)Session["servidor"])).solicitudesPrecancelaciones(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdSolicitudes.DataSource = ds.Tables[0];
                    grdSolicitudes.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LISTA SOLICITUDES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SOLICITUDES";
                sMensajeError = sError;
            }

        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: LISTA SOLICITUDES";
            sMensajeError = "" + ex;
        }
    }

    protected void grdSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            try
            {
                for (int i = 0; i < grdSolicitudes.Rows.Count; i++)
                    grdSolicitudes.Rows[i].BackColor = System.Drawing.Color.White;

                int NUMROW = int.Parse(e.CommandArgument.ToString());

                grdSolicitudes.Rows[NUMROW].BackColor = System.Drawing.Color.Yellow;

                IframeNoti.Attributes["src"] = "PopupCredAutorizaSolicitudPrecan.aspx?NUMERO_CREDITO=" + ((Label)grdSolicitudes.Rows[NUMROW].FindControl("lblNumeroCreditoGRDSOLI")).Text;
                ModalPopupExtenderNoti.Show();
            }
            catch(Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR PRECANCELACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR PRECANCELACION");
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

    protected void btnCargaSolicitudes_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        listaSolicitudes(out sMensajeError, out sEtiqueta);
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
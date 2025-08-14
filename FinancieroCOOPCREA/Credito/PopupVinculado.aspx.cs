using CapaDatosObjetos;
using CapaDeDatosCommons;
using CapaDeDatosCredito;
using CapaDeValidacion;
//using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_PopupVinculado : System.Web.UI.Page
{
    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "POPUP_VINCULADOS";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblCodigoSocio.Text = Request["codigoSocio"].ToString();
            lblNroIdentificacion.Text = Request["identificacion"].ToString();
            lblNombreSocio.Text = Request["nombres"].ToString();
            lblNumeroCredito.Text = Request["numcredito"].ToString();

            this.FillMessage();
        }
    }

    protected void FillMessage()
    {
        string sMensaje, sPv_Error;
        try
        {
            string ds = (new clsVinculados((objGeneral)Session["servidor"])).VerificaFamiliarEmpleado(lblCodigoSocio.Text, lblNroIdentificacion.Text,
                                                                                out sMensaje, out sPv_Error, out sError, lblNumeroCredito.Text);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    //log.Info("MENSAJE VINCULADO: " + sMensaje + "\n");
                    if (sMensaje.Length != 0)
                    {
                        lblMensaje.InnerHtml = sMensaje;
                    }
                    else
                    {
                        //Cerrar modal
                        this.btnCerrarModal_Click(null, null);
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : MENSAJE SOCIO VINCULADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : MENSAJE SOCIO VINCULADO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MENSAJE SOCIO VINCULADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MENSAJE SOCIO VINCULADO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MENSAJE SOCIO VINCULADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MENSAJE SOCIO VINCULADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCerrarModal_Click(object sender, EventArgs e)
    {
        // Generar un script para ejecutar la función JavaScript
        string script = "window.parent.document.getElementById('btnCancelModalVinculado').click();";
        ClientScript.RegisterStartupScript(this.GetType(), "CancelModal", script, true);
    }
}
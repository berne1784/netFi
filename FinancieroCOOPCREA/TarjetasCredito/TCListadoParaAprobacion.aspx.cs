using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;
using CapaDeDatosTarjetasCredito;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_APROVACION";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            if (((objUsario)Session["usuarios"]).SCodSuc == "0")
            {
                OKMessageBox2.ShowMessage("No se puede ingresar con la sucursal 0 Administración General.");
                return;
            }

            ddlNivelaprovacion_SelectedIndexChanged(null, null);
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    protected void ddlNivelaprovacion_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ListaSolicitudesPorTipo(((objUsario)Session["usuarios"]).SCodigoEmp, ddlNivelaprovacion.SelectedValue, "V", out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA DE SOLICITUDES TARJETAS CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA DE SOLICITUDES TARJETAS CREDITOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA DE SOLICITUDES TARJETAS CREDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DE SOLICITUDES TARJETAS CREDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string codigoSocio = ((Label)grdDatos.Rows[rowNum].FindControl("lblCoridoSocioGRD")).Text;
                string codigoSolicitud = ((Label)grdDatos.Rows[rowNum].FindControl("lnkNumCreditoGRDDAT")).Text;

                string url = "TCAprobacionTarjetaCredito.aspx?codigoSocio=" + codigoSocio + "&codigoSolicitud=" + codigoSolicitud + "&estadoSolicitud=R" + "&modulo=AP";
                Iframe2.Attributes["src"] = url;
                ModalPopupExtenderConozca.OnCancelScript = "Cancelari()";
                ModalPopupExtenderConozca.OnOkScript = "Cancelari()";
                ModalPopupExtenderConozca.Show();
            }
            catch (Exception ex)
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE SOLICITUD TARJETA CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE SOLICITUD TARJETA CREDITO");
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

    protected void btnConsultas_Click1(object sender, EventArgs e)
    {
        ddlNivelaprovacion_SelectedIndexChanged(null, null);
    }
}
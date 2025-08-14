using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosTarjetaDebito;
using System.Data;
using CapaDeDatos;
using CapaDeValidacion;

public partial class TarjetasDebito_listadoTarjetasDeb : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "listadoTarjetasDeb";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_BUSCA_PENDIENTES(((objUsario)Session["usuarios"]).SCodSuc,txtFiltro.Text,"", out sError);
            //grdCreditos.DataSource = dt.Tables[0];
            //grdCreditos.DataBind();
        }
    }
    void Buscar()
    {
        try
        {
            lblMensaje.Text = null;
            if (txtFiltro.Text.Length != 0)
            {
                if (rbNombre.Checked)
                {

                    lblMensaje.Text = null;
                    DataSet dt = (new clsTarjetasDebito((objGeneral)Session["servidor"])).DatosSociosTarjetas(txtFiltro.Text, "", "", out sError);
                    if (sError.Length == 0)
                    {
                        if (dt.Tables[0].Rows.Count != 0)
                        {
                            grdCreditos.DataSource = dt.Tables[0];
                            grdCreditos.DataBind();
                        }
                        else
                        {
                            lblMensaje.Text = "No Existen registros de tarjetas para su busqueda...";
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS TARJETAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : DATOS SOCIOS TARJETAS";

                            return;
                        }
                        else
                        {

                            lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }

                    }
                }

                if (rbCedula.Checked)
                {
                    lblMensaje.Text = null;
                    DataSet dt = (new clsTarjetasDebito((objGeneral)Session["servidor"])).DatosSociosTarjetas("", txtFiltro.Text, "", out sError);
                    if (sError.Length == 0)
                    {
                        grdCreditos.DataSource = dt.Tables[0];
                        grdCreditos.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS TARJETAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : DATOS SOCIOS TARJETAS";

                            return;
                        }
                        else
                        {

                            lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }
                    }
                }

                if (rbCodigo.Checked)
                {
                    lblMensaje.Text = null;
                    DataSet dt = (new clsTarjetasDebito((objGeneral)Session["servidor"])).DatosSociosTarjetas("", "", txtFiltro.Text, out sError);
                    if (sError.Length == 0)
                    {
                        grdCreditos.DataSource = dt.Tables[0];
                        grdCreditos.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS TARJETAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : DATOS SOCIOS TARJETAS";

                            return;
                        }
                        else
                        {

                            lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }
                    }
                }
            }
            else
            {
                lblMensaje.Text = "Tiene que Ingresar el Nombre o la Cedula...";
            }
        }
        catch (Exception ex)
        {
            lblMensaje.Text = "" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIOS TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : DATOS SOCIOS TARJETAS";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumTarjeta")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Buscar();
    }
    protected void rbNombre_CheckedChanged(object sender, EventArgs e)
    {
        rbCedula.Checked = false;
        rbCodigo.Checked = false;

    }
    protected void rbCedula_CheckedChanged(object sender, EventArgs e)
    {
        rbNombre.Checked = false;
        rbCodigo.Checked = false;
    }

    protected void rbCodigo_CheckedChanged(object sender, EventArgs e)
    {
        rbCedula.Checked = false;
        rbNombre.Checked = false;
    }
}
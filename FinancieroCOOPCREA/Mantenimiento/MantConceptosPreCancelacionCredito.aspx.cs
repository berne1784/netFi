using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosMantenimiento;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;

public partial class Credito_MantConceptosPreCancelacionCredito : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MAN_CONCEP_PRE_CAN_CRED";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Lista();
        }
    }

    void Lista()
    {
        try
        {
            DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).ListaConceptoPrecancelacion("", txtNomBus.Text, out sError);
            if (sError.Length == 0)
            {
                grdMedidasCautelares.DataSource = dt.Tables[0];
                grdMedidasCautelares.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarEliminar()
    {
        string sCodigoOut, sMensaje, sPV_Error;
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarConceptosPreCancelCred(txtCodigo.Text, ((objUsario)Session["usuarios"]).SCodigoUser,txtConcepto.Text,ddlEstado.SelectedValue, lblAccion.Text, out sCodigoOut, out sMensaje, out sPV_Error,out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    Lista();
                }
                else
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("MantConceptosPreCancelacionCredito.aspx");
    }

    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        if (txtCodigo.Text.Length == 0)
        {
            txtCodigo.Text = "NEW";
        }
        if (txtConcepto.Text.Length == 0 || ddlEstado.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos...", "ELIMINAR");
            return;
        }
        GuardarEliminar();

        txtCodigo.Text = null;
        txtConcepto.Text = null;
        ddlEstado.SelectedIndex = 0;
    }

    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        if (txtCodigo.Text.Length == 0 || txtConcepto.Text.Length == 0 || ddlEstado.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos...", "ELIMINAR");
            return;
        }
        GuardarEliminar();

        txtCodigo.Text = null;
        txtConcepto.Text = null;
        ddlEstado.SelectedIndex = 0;
    }

    protected void grdMedidasCautelares_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdMedidasCautelares.Rows[rowNum].FindControl("lblCodigo")).Text;
                DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).ListaConceptoPrecancelacion(sCodigo, "", out sError);
                if (sError.Length == 0)
                {
                    txtCodigo.Text = dt.Tables[0].Rows[0]["CODIGO"].ToString();
                    txtConcepto.Text = dt.Tables[0].Rows[0]["CONCEPTO"].ToString();
                    ddlEstado.SelectedValue= dt.Tables[0].Rows[0]["ESTADO"].ToString();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR CONCEPTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR CONCEPTO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR CONCEPTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR CONCEPTO");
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

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        Lista();
    }
}
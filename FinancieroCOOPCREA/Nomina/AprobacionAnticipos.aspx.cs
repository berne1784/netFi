using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_AprobacionAnticipos : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_SOLI_APRO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            grdAnticiposPendientes.DataSource = null;
            grdAnticiposPendientes.DataBind();
            ListarAnticipos("");
            grdAutorizados.DataSource = null;
            grdAutorizados.DataBind();
            txtFechaInicio.Text = System.DateTime.Now.ToShortDateString();
            txtFechaFin.Text = System.DateTime.Now.ToShortDateString();
        }
    }

    private void ListarAnticipos(string filtro)
    {
        string sError, sPVError;
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).ListarAnticipos(filtro, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    grdAnticiposPendientes.DataSource = dt.Tables[0];
                    grdAnticiposPendientes.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR LISTADO ANTICIPO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR LISTADO ANTICIPO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO ANTICIPO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO ANTICIPO");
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
            OKMessageBox1.ShowMessage("Exception : LISTADO ANTICIPOS : " + ex);
        }
    }

    protected void grdAnticiposPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        limpiarCampos();

        int rowNum = int.Parse(e.CommandArgument.ToString());
        txtCodEmpleado.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblCodEmpGRD")).Text;
        txtNombreEmpleado.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblNombreGRD")).Text + " " + ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblApePatGRD")).Text + " " + ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblApeMatGRD")).Text;
        txtCodTipoAnticipo.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblCodTipoAnticipoGRD")).Text;
        txtTipoAnticipo.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblTipoAnticipoGRD")).Text;
        txtMontoAnticipo.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblValorGRD")).Text;
        txtNumSolicitud.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblNumSolicitudGRD")).Text;
        lblObservacionesSolicitud.Text = ((Label)grdAnticiposPendientes.Rows[rowNum].FindControl("lblObservacionesGRD")).Text;
    }

    protected void btnBuscarAnticipo_Click(object sender, EventArgs e)
    {
        ListarAnticipos(txtFiltroBusqueda.Text);
    }

    private bool validarCampos()
    {
        if (txtCodEmpleado.Text.Length == 0 || txtNumSolicitud.Text.Length == 0 || txtCodTipoAnticipo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Seleccione un anticipo para continuar.");
            return false;
        }

        if (txtMontoAnticipo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingrese el valor del anticipo para continuar.");
            return false;
        }

        try
        {
            decimal val = Convert.ToDecimal(txtMontoAnticipo.Text);
        }
        catch
        {
            OKMessageBox1.ShowMessage("Ingrese un valor valido de anticipo.");
            return false;
        }

        if (txtObservaciones.Value.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingrese una observacion para continuar.");
            return false;
        }

        if (!rbAutorizado.Checked && !rbNegado.Checked && !rbEliminado.Checked)
        {
            OKMessageBox1.ShowMessage("Debe aprobar, negar o eliminar el anticipo.");
            return false;
        }
        return true;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if(validarCampos())
        {
            string sError, sPVError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string estado = "";
            if(rbAutorizado.Checked)
            {
                estado = "A";
            } else if(rbNegado.Checked)
            {
                estado = "N";
            } else if(rbEliminado.Checked)
            {
                estado = "E";
            }

            try
            {
                bool grabado = (new clsNomina(objGen)).GrabarAutorizacionAnticipos(txtNumSolicitud.Text, objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, 
                        txtCodEmpleado.Text, estado, txtObservaciones.InnerText, txtMontoAnticipo.Text, objUse.SNombreMaquina, out sPVError, out sError);

                if (grabado && sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Autorizacion de anticipo grabada exitosamente.");
                        ListarAnticipos("");
                        btnGuardar.Enabled = false;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR AUTORIZACION ANTICIPO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR AUTORIZACION ANTICIPO");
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
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR AUTORIZACION ANTICIPO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR AUTORIZACION ANTICIPO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR AUTORIZACION ANTICIPO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR AUTORIZACION ANTICIPO");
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

    protected void txtCodEmpleado_TextChanged(object sender, EventArgs e)
    {
        btnGuardar.Enabled = true;
    }

    private void limpiarCampos()
    {
        txtMontoAnticipo.Text = "";
        txtObservaciones.Value = "";
        rbAutorizado.Checked = false;
        rbEliminado.Checked = false;
        rbNegado.Checked = false;
        btnGuardar.Enabled = true;
    }

    private void ListarAnticiposAutorizados(string fechaIni, string fechaFin, string estado)
    {
        string sError, sPVError;
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).ListarAnticiposAutorizados(fechaIni, fechaFin, estado, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdAutorizados.DataSource = dt.Tables[0];
                    grdAutorizados.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTADO ANTICIPOS AUTORIZADOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTADO ANTICIPOS AUTORIZADOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTADO ANTICIPOS AUTORIZADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTADO ANTICIPOS AUTORIZADOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO ANTICIPOS AUTORIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO ANTICIPOS AUTORIZADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarAutorizados_Click(object sender, EventArgs e)
    {
        ListarAnticiposAutorizados(txtFechaInicio.Text, txtFechaFin.Text, ddlEstadoAutorizacion.SelectedValue);
    }
}
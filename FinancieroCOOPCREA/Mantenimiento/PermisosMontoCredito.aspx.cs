using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

//22/07/2015
public partial class Credito_Asignacion : System.Web.UI.Page
{
    string sError, Mensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B27_F_CAJ_PERMISOS_LIQUIDA_CRE";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            /*dtCredito.DetalleTabAsignacionDataTable TabAsignacion = new dtCredito.DetalleTabAsignacionDataTable();
            ViewState.Add("detalle", TabAsignacion);
            grdAsignacion.DataSource = TabAsignacion;
            grdAsignacion.DataBind();*/

            Cargar_Usuarios();

            if (IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
            }
        }

    }

/***********************************************************************************
 *************************************CARGAR LOS USUARIO****************************
 ************************************************************************************/
    void Cargar_Usuarios()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).CargarUsuarios(out sError);
            if (sError.Length == 0)
            {
                grdUsuarios.DataSource = dt.Tables[0];
                grdUsuarios.DataBind();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR USUARIOS");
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
  
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR USUARIOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
/***************************************************************************************
 ***************************************************************************************/


    void Consulta()
    {
        //ConsultaAutorizacionCredito
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsInformacion(objGen)).ConsultaAutorizacionCredito("CONSULTAR", objUse.SCodigoUser, objUse.SCodigoEmp, lblCodUsuario.Text, txtMontoMax.Text, "", objUse.SCodigoUser, "0",out Mensaje, out sError);
            if (sError.Length == 0)
            {
                grdAsignacion.DataSource = dt.Tables[0];
                grdAsignacion.DataBind();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA AUTORIZACION CREDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA AUTORIZACION CREDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA AUTORIZACION CREDITO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA AUTORIZACION CREDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarEliminar()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        if ((new clsInformacion((objGeneral)Session["servidor"])).GrabarManteCredito(lblAccion.Text, objUse.SCodigoUser, objUse.SCodigoEmp, lblCodUsuario.Text, 
                                                                                     txtMontoMax.Text,ddlAccion.SelectedValue, objUse.SCodigoUser,
                                                                                     txtMontoInicial.Text,out Mensaje, out sError))
        {
            if (sError.Trim().Length == 0)
            {                
                OKMessageBox1.ShowMessage(Mensaje);
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR MANTENIMIENTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR MANTENIMIENTO");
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
   
    //protected void grdAsignacion_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //    int rowNum = e.RowIndex;
    //    DataTable TabAsignacion = (DataTable)ViewState["detalle"];
    //    TabAsignacion.Rows.RemoveAt(rowNum);
    //    ViewState["detalle"] = TabAsignacion;
        
    //    grdAsignacion.DataSource = TabAsignacion;
    //    grdAsignacion.DataBind();

    //    lblGrdEstado.Text = null;
    //    txtMontoMax.Text = null;
    //}
    //protected void grdAsignacion_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "seleccionar")
    //    {
    //        try
    //        {
    //            int rowNum = int.Parse(e.CommandArgument.ToString());
    //            DataTable TabAsignacion = (DataTable)ViewState["detalle"];
    //            lblGrilla.Text = rowNum.ToString();
    //            lblGrdEstado.Text = "MODIFICA";
    //            ddlAccion.SelectedValue = TabAsignacion.Rows[rowNum]["Accion"].ToString();
    //            txtMontoMax.Text = TabAsignacion.Rows[rowNum]["MONTO_CREDITO"].ToString();
    //        }
    //        catch { }
            
    //    }
    //}
    protected void txtMontoMax_TextChanged(object sender, EventArgs e)
    {

    }
    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblAccion.Text = null;
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
            lblCodUsuario.Text = grdUsuarios.SelectedRow.Cells[0].Text;
            lblNombres.Text = grdUsuarios.SelectedRow.Cells[1].Text;
            
            ddlAccion.SelectedValue = "S";
            txtMontoMax.Text = null;
            txtMontoInicial.Text = null;
            //ibBorra.Enabled = false;

            Consulta();
        }
        catch { }
    }
    protected void grdUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUsuarios.PageIndex = e.NewPageIndex;
        Cargar_Usuarios();       
    }
    
    protected void grdAsignacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdAsignacion.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
        ddlAccion.SelectedValue = ((Label)grdAsignacion.SelectedRow.FindControl("lblAccionGRDASIG")).Text;
        txtMontoInicial.Text= ((Label)grdAsignacion.SelectedRow.FindControl("lblMontoInicialGRDASIG")).Text;
        txtMontoMax.Text = ((Label)grdAsignacion.SelectedRow.FindControl("lblMontoCreditoGRDASIG")).Text;
        lblAccion.Text = "GRABAR";
        btnEliminar.Enabled = true;

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (lblCodUsuario.Text.Length != 0 && lblNombres.Text.Length != 0)
        {
            if (txtMontoMax.Text.Length != 0 || txtMontoInicial.Text.Length != 0)
            {
                if (Convert.ToDecimal(txtMontoInicial.Text) < Convert.ToDecimal(txtMontoMax.Text))
                {
                    lblAccion.Text = null;
                    lblAccion.Text = "GRABAR";
                    GrabarEliminar();
                    Consulta();

                    ddlAccion.SelectedValue = "S";
                    txtMontoMax.Text = null;
                }
                else
                {
                    OKMessageBox1.ShowMessage("El monto Inicial no puede ser Mayor al Monto Final...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que LLenar el MONTO DE CREDITO...", "ATENCIÓN");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un USUARIO...", "ATENCIÓN");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (lblCodUsuario.Text.Length != 0 && lblNombres.Text.Length != 0)
        {
            if (txtMontoMax.Text.Length != 0)
            {
                lblAccion.Text = null;
                lblAccion.Text = "ELIMINAR";

                GrabarEliminar();
                Consulta();

                ddlAccion.SelectedValue = "S";
                txtMontoMax.Text = null;
                btnEliminar.Enabled = false;
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun dato para la eliminacion...", "ATENCIÓN");

            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un USUARIO...", "ATENCIÓN");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeDatos;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D12_F_CRE_CONFIR_NOT";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            try
            {
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_CONFIRMA_NOTIFICACIONES(((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                if (sError.Length == 0)
                {
                    grdNotificaciones.DataSource = dt.Tables[0];
                    grdNotificaciones.DataBind();
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONFIRMA NOTIFICACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONFIRMA NOTIFICACIONES");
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
                OKMessageBox1.ShowMessage("" + ex);


            }
        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string sPVError;
        DataTable dt = new DataTable("notificaciones");
        dt.Columns.Add("PN_NUMERO_CREDITO");
        dt.Columns.Add("PN_NUMERO_NOTIFICACION");
        dt.Columns.Add("PN_ESTADO");
        dt.Columns.Add("PD_FECHA_COMP_PAGO");
        dt.Columns.Add("PN_OBSERVACIONES_E");
        try
        {
            for (int i = 0; i < grdNotificaciones.Rows.Count; i++)
            {
                if (((DropDownList)grdNotificaciones.Rows[i].Cells[3].FindControl("cmdEstado")).SelectedValue.ToString() != "P" && ((TextBox)grdNotificaciones.Rows[i].Cells[4].FindControl("txtFecha")).Text.Length != 0)
                {

                    DataRow dw = dt.NewRow();
                    dw["PN_NUMERO_CREDITO"] = ((Label)grdNotificaciones.Rows[i].Cells[0].FindControl("lblNumCredito")).Text;
                    dw["PN_NUMERO_NOTIFICACION"] = ((Label)grdNotificaciones.Rows[i].Cells[1].FindControl("lblNumNot")).Text;
                    dw["PN_ESTADO"] = ((DropDownList)grdNotificaciones.Rows[i].Cells[3].FindControl("cmdEstado")).SelectedValue.ToString();
                    dw["PD_FECHA_COMP_PAGO"] = ((TextBox)grdNotificaciones.Rows[i].Cells[4].FindControl("txtFecha")).Text;
                    dw["PN_OBSERVACIONES_E"] = ((TextBox)grdNotificaciones.Rows[i].Cells[5].FindControl("txtObservaciones")).Text;
                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count != 0)
            {
                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ACTUALIZA_CONFIRM_NOTIF(dt, ((objUsario)Session["usuarios"]).SCodigoUser,out sPVError, out sError))
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Se Grabo Correctamente...");
                        DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_CONFIRMA_NOTIFICACIONES(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                        grdNotificaciones.DataSource = dt1.Tables[0];
                        grdNotificaciones.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR");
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
                OKMessageBox1.ShowMessage("Solo se Puede Guardar Notificaciones cuando el ESTADO es **Recibidas** o **Anulada** y tenga la **FECHA DE PAGO**...");
            }
        }
        catch (Exception ex)
        {
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR");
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
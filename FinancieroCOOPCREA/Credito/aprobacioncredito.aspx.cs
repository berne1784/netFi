using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D3_F_CRE_APCRE";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            try
            {
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_APROB_CRED(((objUsario)Session["usuarios"]).SCodigoEmp,
                                            ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                if (sError.Length == 0)
                {
                    grdDatos.DataSource = dt.Tables[0];
                    grdDatos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA DE CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA DE CREDITOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA DE CREDITOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DE CREDITOS");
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
    protected void cmdActualizarCampos_Click(object sender, EventArgs e)
    {
        string sPv_Error;
        DataTable dt = new DataTable("flujoefectivo");
        dt.Columns.Add("Pn_numero_credito");
        dt.Columns.Add("Pn_estado_cred");

        DataTable dtActCred = new DataTable("ActCred");

        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            DataRow dw = dt.NewRow();
            dw["Pn_numero_credito"] = ((LinkButton)grdDatos.Rows[i].FindControl("lnkNumCreditoGRDDAT")).Text;
            dw["Pn_estado_cred"] = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
            dt.Rows.Add(dw);
        }

        dtActCred = null;


        if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ACTUALIZA_APROBCRED(((objUsario)Session["usuarios"]).SCodigoEmp,
                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                            ((objUsario)Session["usuarios"]).SNombreMaquina, dt, dtActCred, out sPv_Error, out sError))
        {
            if (sPv_Error.Length == 0)
            {
                OKMessageBox1.ShowMessage("Se Grabo Correctamente");

                DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_APROB_CRED(((objUsario)Session["usuarios"]).SCodigoEmp,
                                ((objUsario)Session["usuarios"]).SCodSuc, out sError);

                grdDatos.DataSource = dt1.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void cmbEstado_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {
        //DropDownList ddl = (DropDownList)sender;
        //GridViewRow row = (GridViewRow)ddl.Parent.Parent;
        //int idx = row.RowIndex;
        txtNumCredAprobados.Text = "0";
        txtTotalCredAprobados.Text = "0";
        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            string sEstado = ((DropDownList)grdDatos.Rows[i].Cells[9].FindControl("cmbEstado")).SelectedValue.ToString();
            string sValor = ((Label)grdDatos.Rows[i].Cells[7].FindControl("lblValor")).Text;
            if (sEstado.Equals("A"))
            {
                txtTotalCredAprobados.Text = (Convert.ToDecimal(txtTotalCredAprobados.Text) + Convert.ToDecimal(sValor)).ToString();
                txtNumCredAprobados.Text = (Convert.ToDecimal(txtNumCredAprobados.Text) + 1).ToString();
            }
        }
    }

    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                string CU = "" + 1;
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodProductoGRD")).Text;
                string sCodSocio = ((Label)row.FindControl("lblCodigoSocioGRD")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "SOLICITUD DE CREDITO", "NuevaPestanaSoliCredito('" + CU + "','" + sCodSocio + "','" + sCodProducto + "','" + id + "');", true);
            }
            catch (Exception ex)
            {
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE CREDITO");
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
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

public partial class Credito_CreditosExcepciones : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_CREDITOS_EXCEP";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            sListaCreditoExcepciones(out sMensajeError, out sEtiqueta);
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

    private void sListaCreditoExcepciones(out string sMensajeError, out string sEtiquetas)
    {
        sEtiquetas = "";
        sMensajeError = "";
        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).BandejaExcepciones(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, "X",
                                                                                                       out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosExcepciones.DataSource = ds.Tables[0];
                    grdCreditosExcepciones.DataBind();

                    grdCredExcepcionesPlazo.DataSource = ds.Tables[1];
                    grdCredExcepcionesPlazo.DataBind();
                    //--Validamos para presentar la informacion
                    //--Solo usuarios autorizados podran verificar este tipo de excepciones.
                    if (ds.Tables[1].Rows.Count == 0)
                        TabContainer1.Tabs[1].Visible = false;
                    else
                        TabContainer1.Tabs[1].Visible = true;
                }
                else
                {
                    sEtiquetas = "MENSAJE_BD : LISTA CRÉDITOS EXCEPCIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA CRÉDITOS EXCEPCIONES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : LISTA CRÉDITOS EXCEPCIONES";
            sMensajeError = "" + ex;
        }
    }

    protected void grdCreditosExcepciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDEXCEP")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDEXCEP")).Text;
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDCREDEXCEP")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NÚMERO DE CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NÚMERO DE CRÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "CodigoSocio")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDEXCEP")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CÓDIGO DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CÓDIGO DEL SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ListaExcepciones")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDEXCEP")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDEXCEP")).Text;

                IframeEx.Attributes["src"] = "PopupListaExcepcionesCreditos.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR EXCEPCIONES CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR EXCEPCIONES CRÉDITO");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            DataTable dtActCred = new DataTable("ActCred");

            dtActCred.Columns.Add("Pn_Numero_credito");
            dtActCred.Columns.Add("Pv_estado_cred");
            dtActCred.Columns.Add("Pv_observaciones");
            dtActCred.Columns.Add("Pv_estado_nuevo");

            for (int i = 0; i < grdCreditosExcepciones.Rows.Count; i++)
            {
                if (((DropDownList)grdCreditosExcepciones.Rows[i].FindControl("cmbEstadoGRDCREDTECAPRO")).SelectedValue != "X")
                {
                    DataRow drAC = dtActCred.NewRow();
                    drAC["Pn_Numero_credito"] = ((LinkButton)grdCreditosExcepciones.Rows[i].FindControl("lnkNumCreditoGRDCREDEXCEP")).Text;
                    drAC["Pv_estado_cred"] = "X";
                    drAC["Pv_observaciones"] = ((TextBox)grdCreditosExcepciones.Rows[i].FindControl("txtObservacionesGRDCREDEXCEP")).Text;
                    drAC["Pv_estado_nuevo"] = ((DropDownList)grdCreditosExcepciones.Rows[i].FindControl("cmbEstadoGRDCREDTECAPRO")).SelectedValue.ToString();

                    dtActCred.Rows.Add(drAC);
                }
            }
            
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarEstadoCreditosExcepcion(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                           ((objUsario)Session["usuarios"]).SNombreMaquina, dtActCred, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Correctamente");

                    sListaCreditoExcepciones(out sMensajeError, out sEtiqueta);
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
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region EXCEPTION PLAZO
    protected void grdCredExcepcionesPlazo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDEXPLAZO")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDEXPLAZO")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDEXPLAZO")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NÚMERO DE CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NÚMERO DE CRÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "CodigoSocio")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDEXPLAZO")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CÓDIGO DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CÓDIGO DEL SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ListaExcepciones")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDEXPLAZO")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDEXPLAZO")).Text;

                IframeEx.Attributes["src"] = "PopupListaExcepcionesCreditos.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR EXCEPCIONES CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR EXCEPCIONES CRÉDITO");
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

    protected void btnGuardarExPlazo_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            DataTable dtActCred = new DataTable("ActCred");

            dtActCred.Columns.Add("Pn_Numero_credito");
            dtActCred.Columns.Add("Pv_estado_cred");
            dtActCred.Columns.Add("Pv_observaciones");
            dtActCred.Columns.Add("Pv_estado_nuevo");

            for (int i = 0; i < grdCredExcepcionesPlazo.Rows.Count; i++)
            {
                if (((DropDownList)grdCredExcepcionesPlazo.Rows[i].FindControl("cmbEstadoGRDCREDEXPLAZO")).SelectedValue != "X")
                {
                    DataRow drAC = dtActCred.NewRow();
                    drAC["Pn_Numero_credito"] = ((LinkButton)grdCredExcepcionesPlazo.Rows[i].FindControl("lnkNumCreditoGRDCREDEXPLAZO")).Text;
                    drAC["Pv_estado_cred"] = "X";
                    drAC["Pv_observaciones"] = ((TextBox)grdCredExcepcionesPlazo.Rows[i].FindControl("txtObservacionesGRDCREDEXPLAZO")).Text;
                    drAC["Pv_estado_nuevo"] = ((DropDownList)grdCredExcepcionesPlazo.Rows[i].FindControl("cmbEstadoGRDCREDEXPLAZO")).SelectedValue.ToString();

                    dtActCred.Rows.Add(drAC);
                }
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarEstadoCreditosExcepcion(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                           ((objUsario)Session["usuarios"]).SNombreMaquina, dtActCred, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Correctamente");

                    sListaCreditoExcepciones(out sMensajeError, out sEtiqueta);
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
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS EX. PLAZO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS EX. PLAZO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS EX. PLAZO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS EX. PLAZO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS EX. PLAZO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS EX. PLAZO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion
}
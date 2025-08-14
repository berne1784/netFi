using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_ModificarTablaAmortizacion : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MOD_TABLA_AMORTIZA";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
        }
    }
    
    private void DevuelveDatosCreditos(string sNumeroCredito,out string sMensajeError, out string sEtiqueta)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";
        
       try
        {
            DataSet ds = (new clsSolicitudCredito(objGen)).TablaCreditoCalculada(objUse.SCodigoEmp,objUse.SCodigoUser,sNumeroCredito,out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdAmortaC.DataSource = ds.Tables[0];
                    grdAmortaC.DataBind();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS ADICIONALES CREDITOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS ADICIONALES CREDITOS");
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
                sEtiqueta = "ERROR : DATOS ADICIONALES CREDITOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : DATOS ADICIONALES CREDITOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    protected void txtCliente_TextChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sMensajeriaCreditos, sPv_Error;
        try
        {
            if (txtNumeroCuenta.Text.Trim().Length == 0)
            {
                txtNumeroCuenta.Text = "";
                txtCliente.Text = "Cuenta inválida";
                return;
            }

            string sNoCuenta = txtNumeroCuenta.Text;

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select MCLI_NUMERO_ID, CODIGO_SOCIO, MCLI_APELLIDO_MAT, MCLI_APELLIDO_PAT, MCLI_NOMBRES from socios WHERE CODIGO_SOCIO=" + sNoCuenta, out sError));
            //if (sError.Length == 0)
            //{
            //    txtCliente.Text = dt1.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim();
            //    txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            //}
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_numero_id, vds.codigo_socio, vds.nombres_socio from v_datos_socios vds where codigo_socio = " + sNoCuenta, out sError));
            if (sError.Length == 0)
            {
                txtCliente.Text = dt1.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
                txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL SOCIO");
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

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        try
        {
             DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, "N", 
                                                                         out sMensajeriaCreditos, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (sMensajeriaCreditos.Trim().Length > 0 && sMensajeriaCreditos.Trim() != "null")
                        OKMessageBox1.ShowMessage(sMensajeriaCreditos);

                    grdCreditos.DataSource = dt2.Tables[0];
                    grdCreditos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CRÉDITOS DEL SOCIO", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CRÉDITOS DEL SOCIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CRÉDITOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CRÉDITOS DEL SOCIO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CRÉDITOS DEL SOCIO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CRÉDITOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selecc")
        {
            string sMensajeError, sEtiqueta;

            for (int i = 0; i < grdCreditos.Rows.Count; i++)
                grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            lblNumeroCredito.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;

            DevuelveDatosCreditos(((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text, out sMensajeError, out sEtiqueta);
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

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVError, sMensajeError, sEtiqueta, sCostoJudicialNuevo = "", sNotificacionesNuevo = "", sNotificacionesAnt = "", sCostoJudicialAnt = "", sMensajeriaCreditos;
        try
        {

            if (lblNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede actualizar la información debido a que no existe el número de crédito...");
                return;
            }

            if (grdAmortaC.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se puede actualizar la información debido a que no exite los datos de la tabla de amortización...");
                return;
            }

            for (int i = 0; i < grdCreditos.Rows.Count; i++)
            {
                if (lblNumeroCredito.Text == ((Label)grdCreditos.Rows[i].FindControl("lblNumeroCreditoGRDCRED")).Text)
                {
                    sNotificacionesNuevo = ((TextBox)grdCreditos.Rows[i].FindControl("txtNotificacionesGRDCRED")).Text;
                    sCostoJudicialNuevo = ((TextBox)grdCreditos.Rows[i].FindControl("txtCostoJudicialGRDCRED")).Text;

                    sNotificacionesAnt = ((Label)grdCreditos.Rows[i].FindControl("lblNotificacionesGRDCRED")).Text;
                    sCostoJudicialAnt = ((Label)grdCreditos.Rows[i].FindControl("lblCostoJudicialGRDCRED")).Text;
                }
            }


            DataTable dt = new DataTable("TablaCalculada");

            dt.Columns.Add("Pn_numero_cuota");
            dt.Columns.Add("Pn_capitalcal");
            dt.Columns.Add("Pn_interescal");
            dt.Columns.Add("Pn_moracal");
            dt.Columns.Add("Pn_gestion_cobro");

            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (((TextBox)grdAmortaC.Rows[i].FindControl("txtInteresGRDTABCAL")).Text.Length != 0 &&
                   ((TextBox)grdAmortaC.Rows[i].FindControl("txtMoraGRDTABCAL")).Text.Length != 0 &&
                   ((TextBox)grdAmortaC.Rows[i].FindControl("txtGestionCobroGRDTABCAL")).Text.Length != 0)
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_numero_cuota"] = ((Label)grdAmortaC.Rows[i].FindControl("lblOrdenCalGRDTABCAL")).Text;
                    dw["Pn_capitalcal"] = ((Label)grdAmortaC.Rows[i].FindControl("lblCapitalCalGRDTABCAL")).Text;
                    dw["Pn_interescal"] = ((TextBox)grdAmortaC.Rows[i].FindControl("txtInteresGRDTABCAL")).Text;
                    dw["Pn_moracal"] = ((TextBox)grdAmortaC.Rows[i].FindControl("txtMoraGRDTABCAL")).Text;
                    dw["Pn_gestion_cobro"] = ((TextBox)grdAmortaC.Rows[i].FindControl("txtGestionCobroGRDTABCAL")).Text;

                    dt.Rows.Add(dw);
                }
                else
                {
                    OKMessageBox1.ShowMessage("Por favor verficar la información a modificar antes de guardar...");
                    return;
                }
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).ActualizacionTablaCalculada(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                          ((objUsario)Session["usuarios"]).SCodigoUser,lblNumeroCredito.Text,dt,
                                                                          sNotificacionesNuevo,sCostoJudicialNuevo,sNotificacionesAnt,sCostoJudicialAnt, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, "N",
                                                                         out sMensajeriaCreditos, out sPVError, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPVError.Length == 0)
                        {
                            grdCreditos.DataSource = dt2.Tables[0];
                            grdCreditos.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CRÉDITOS DEL SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CRÉDITOS DEL SOCIO");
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
                  
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CRÉDITOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CRÉDITOS DEL SOCIO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    DevuelveDatosCreditos(lblNumeroCredito.Text, out sMensajeError, out sEtiqueta);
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

                    OKMessageBox1.ShowMessage("La información se actualizo exitosamente...");
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR DATOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR DATOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR DATOS");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR DATOS");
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
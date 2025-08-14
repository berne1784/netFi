using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class Credito_CredReprogramacionCreditos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_REP_CREDITOS";


    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtNumCuotasPend.Text = "0";
            txtValorInteresDistrib.Text = "0.00";
            txtNumCuotasAdicional.Text = "0";
            txtCuotasDitrib.Text = "0";
            txtPeriodosGracia.Text = "0";

            txtInteresPrimCuota.Enabled = false;
            txtValorInteresDistrib.Enabled = false;
            txtTotalIntDistribuir.Enabled = false;

            TabContainer1.ActiveTabIndex = 0;

            TipoAplazamiento(out sMensajeError, out sEtiqueta);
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

            btnReimprimeSolicitud.Visible = false;
        }
    }

    private void TipoAplazamiento(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsSolicitudCredito((objGeneral)Session["servidor"])).TipoTablasSoliCred("25", out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlTiempoAplazamiento.DataValueField = "codigo_campo";
                    ddlTiempoAplazamiento.DataTextField = "descripcion_campo";

                    ddlTiempoAplazamiento.DataSource = ds.Tables[0];
                    ddlTiempoAplazamiento.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : APLAZAMIENTO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : APLAZAMIENTO";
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

            sEtiqueta = "Exception : APLAZAMIENTO";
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

    private void DevuelveDatosCreditos(string sNumeroCredito, out string sMensajeError, out string sEtiqueta)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string pCuotaPend, pCuotaPendTotal, pFecCuotaPend, pCapitalPend, pTotalPendiente;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsInformacion(objGen)).devuelvePagosCuotasCreditos(objUse.SCodigoEmp, "1", txtNumeroCuenta.Text, sNumeroCredito,
                                                      out pCuotaPend, out pCuotaPendTotal, out pFecCuotaPend, out pCapitalPend, out pTotalPendiente, out sError);
            if (sError.Length == 0)
            {
                grdOriginal.DataSource = ds.Tables[0];
                grdOriginal.DataBind();

                grdAmortaC.DataSource = ds.Tables[1];
                grdAmortaC.DataBind();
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

    private void GuardarAutorizacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        if (lblNumeroCredito.Text.Length == 0)
        {
            sMensajeError = "Por favor seleccione un crédito";
            return;
        }

        if (txtNumeroCuenta.Text.Length == 0)
        {
            sMensajeError = "No existe información del socio.";
            return;
        }

        if (ddlTiempoAplazamiento.SelectedValue.Length == 0 || txtNumCuotasPend.Text.Length == 0 || txtNumCuotasAdicional.Text.Length == 0 ||
            txtValorInteresDistrib.Text.Length == 0 || txtCuotasDitrib.Text.Length == 0 || txtInteresPrimCuota.Text.Length ==0  ||txtTotalIntDistribuir.Text.Length==0)
        {
            OKMessageBox1.ShowMessage("Tiene que que completar la información.");
            return;
        }

        try
        {
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, "S",
                                                                           lblNumeroCredito.Text, txtNumeroCuenta.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                           "", ddlTiempoAplazamiento.SelectedValue, txtPeriodosGracia.Text.Length == 0 ? "0" : txtPeriodosGracia.Text, txtNumCuotasPend.Text, txtNumCuotasAdicional.Text,
                                                                           txtValorInteresDistrib.Text, txtCuotasDitrib.Text, chkDifAdi.Checked == true ? "1" : "0",txtInteresPrimCuota.Text,txtTotalIntDistribuir.Text, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR AUTORIZACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR AUTORIZACIÓN";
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

            sEtiqueta = "Exception : GUARDAR AUTORIZACIÓN";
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

    protected void txtNumeroCuenta_TextChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sMensajeriaCreditos;
        try
        {
            if (txtNumeroCuenta.Text.Trim().Length == 0)
            {
                txtNumeroCuenta.Text = "";
                txtCliente.Text = "Cuenta inválida";
                return;
            }

            string sNoCuenta = txtNumeroCuenta.Text;

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select MCLI_NUMERO_ID, CODIGO_SOCIO, " +
            //                                                           "(case when s.sing_tipopersona = 1 THEN " +
            //                                                           "MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES " +
            //                                                           "else MCLI_RAZON_SOCIAL end) nombre_socios " +
            //                                                           "from socios s WHERE CODIGO_SOCIO = " + sNoCuenta, out sError));
            //if (sError.Length == 0)
            //{
            //    txtCliente.Text = dt1.Tables[0].Rows[0]["nombre_socios"].ToString().Trim();
            //    txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            //}
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_numero_id, vds.codigo_socio, vds.nombres_socio as nombre_socios from v_datos_socios vds where codigo_socio = " + sNoCuenta, out sError));
            if (sError.Length == 0)
            {
                txtCliente.Text = dt1.Tables[0].Rows[0]["nombre_socios"].ToString().Trim();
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
                                                                        out sMensajeriaCreditos, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sMensajeriaCreditos.Trim().Length > 0 && sMensajeriaCreditos.Trim() != "null")
                        OKMessageBox1.ShowMessage(sMensajeriaCreditos);

                    grdCreditos.DataSource = dt2.Tables[0];
                    grdCreditos.DataBind();

                    lblNumeroCredito.Text = null;
                    ddlTiempoAplazamiento.SelectedIndex = 0;

                    grdAmortaC.DataSource = "";
                    grdAmortaC.DataBind();

                    grdOriginal.DataSource = "";
                    grdOriginal.DataBind();

                    grdTablaReprogramada.DataSource = "";
                    grdTablaReprogramada.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : CRÉDITOS DEL SOCIO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CRÉDITOS DEL SOCIO");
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

    protected void grdCreditos_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selecc")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                for (int i = 0; i < grdCreditos.Rows.Count; i++)
                    grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroCredito.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;

                txtNumCuotasPend.Text = "0";
                txtValorInteresDistrib.Text = "0.00";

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

                ddlTiempoAplazamiento.SelectedIndex = 0;
                txtPeriodosGracia.Text = "0";
                txtNumCuotasAdicional.Text = "0";
                txtCuotasDitrib.Text = null;
                chkDifAdi.Checked = false;

                btnGenerarReprogramacion.Enabled = true;
                btnGuardarReprogramacion.Enabled = true;

                ddlTiempoAplazamiento.Enabled = true;
                txtNumCuotasPend.Enabled = true;
                txtNumCuotasAdicional.Enabled = true;
                txtCuotasDitrib.Enabled = true;

                grdTablaReprogramada.DataSource = null;
                grdTablaReprogramada.DataBind();

                DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ReprogramarTabla(lblNumeroCredito.Text, "0", "0", "0",
                                          "I", "0", "", ((objUsario)Session["usuarios"]).SCodigoUser,chkDifAdi.Checked==true?"1":"0", ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            if (ds.Tables[0].Rows[0]["tabla_temp"].ToString() == "N")//--N = TABLA GUARDADA S = TABLA TEMPORAL
                            {
                                ddlTiempoAplazamiento.SelectedValue = ds.Tables[0].Rows[0]["DIAS_GRACIA"].ToString();
                                txtPeriodosGracia.Text = ds.Tables[0].Rows[0]["PERIODOS_GRACIA"].ToString();
                                txtNumCuotasPend.Text = ds.Tables[0].Rows[0]["CUOTAS_PENDIENTES"].ToString();
                                txtNumCuotasAdicional.Text = ds.Tables[0].Rows[0]["CUOTAS_ADICI_REPROG"].ToString();
                                txtValorInteresDistrib.Text = ds.Tables[0].Rows[0]["VALOR_DISTRIBUYE"].ToString();
                                txtCuotasDitrib.Text = ds.Tables[0].Rows[0]["CUOTAS_DISTRIBUYE"].ToString();
                                chkDifAdi.Checked = ds.Tables[0].Rows[0]["DIFER_INT_ADIC"].ToString() == "1" ? true : false;

                                grdTablaReprogramada.DataSource = ds.Tables[0];
                                grdTablaReprogramada.DataBind();

                                btnGenerarReprogramacion.Enabled = false;
                                btnGuardarReprogramacion.Enabled = false;

                                ddlTiempoAplazamiento.Enabled = false;
                                txtNumCuotasPend.Enabled = false;
                                txtNumCuotasAdicional.Enabled = false;
                                txtValorInteresDistrib.Enabled = false;
                                txtCuotasDitrib.Enabled = false;
                            }
                            else
                            {
                                string sTipoTabla = "";

                                if (ds.Tables[0].Rows[0]["DIAS_GRACIA"].ToString().Length != 0 &&
                                    ds.Tables[0].Rows[0]["CUOTAS_PENDIENTES"].ToString().Length != 0 &&
                                    ds.Tables[0].Rows[0]["CUOTAS_ADICI_REPROG"].ToString().Length != 0 &&
                                    ds.Tables[0].Rows[0]["VALOR_DISTRIBUYE"].ToString().Length != 0 &&
                                    ds.Tables[0].Rows[0]["CUOTAS_DISTRIBUYE"].ToString().Length != 0)
                                {
                                    if (ds.Tables[0].Rows[0]["ESTADO"].ToString() == "A")
                                    {
                                        ddlTiempoAplazamiento.Enabled = false;
                                        txtNumCuotasPend.Enabled = false;
                                        txtNumCuotasAdicional.Enabled = false;
                                        txtValorInteresDistrib.Enabled = false;
                                        txtCuotasDitrib.Enabled = false;
                                    }

                                    if (ds.Tables[0].Rows[0]["estado_reprog"].ToString() != "E")
                                    {
                                        ddlTiempoAplazamiento.SelectedValue = ds.Tables[0].Rows[0]["DIAS_GRACIA"].ToString();
                                        txtPeriodosGracia.Text = ds.Tables[0].Rows[0]["PERIODOS_GRACIA"].ToString();
                                        txtNumCuotasPend.Text = ds.Tables[0].Rows[0]["CUOTAS_PENDIENTES"].ToString();
                                        txtNumCuotasAdicional.Text = ds.Tables[0].Rows[0]["CUOTAS_ADICI_REPROG"].ToString();
                                        txtValorInteresDistrib.Text = ds.Tables[0].Rows[0]["VALOR_DISTRIBUYE"].ToString();
                                        txtCuotasDitrib.Text = ds.Tables[0].Rows[0]["CUOTAS_DISTRIBUYE"].ToString();
                                        chkDifAdi.Checked = ds.Tables[0].Rows[0]["DIFER_INT_ADIC"].ToString() == "1" ? true : false;

                                        //--dias de gracia 0 = P  y si es diferente de cero va H en el parametro sTipoTabla
                                        if (ddlTiempoAplazamiento.SelectedValue == "0")
                                            sTipoTabla = "P";
                                        else
                                            sTipoTabla = "H";

                                        ReprogramacionTabla(lblNumeroCredito.Text, ddlTiempoAplazamiento.SelectedValue, txtPeriodosGracia.Text.Length == 0 ? "0" : txtPeriodosGracia.Text, txtNumCuotasAdicional.Text, "C", txtCuotasDitrib.Text, sTipoTabla, out sMensajeError, out sEtiqueta);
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
                            }

                            if (ds.Tables[0].Rows[0]["estado_reprog"].ToString() == "S")
                            {
                                OKMessageBox1.ShowMessage("Crédito en proceso de autorización.");
                            }

                            if (ds.Tables[0].Rows[0]["estado_reprog"].ToString() == "A" || ds.Tables[0].Rows[0]["estado_reprog"].ToString() == "E")
                            {
                                string sEstado = "";
                                if (ds.Tables[0].Rows[0]["estado_reprog"].ToString() == "A")
                                    sEstado = "APROBACIÓN";
                                else
                                    sEstado = "NEGACIÓN";

                                OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0]["observaciones_reprog"].ToString(), "OBSERVACIONES DE " + sEstado);
                            }

                            if (ds.Tables[0].Rows[0]["estado_reprog"].ToString() == "E")
                            {
                                btnReimprimeSolicitud.Visible = false;
                                btnImprimirSolicitud.Visible = true;
                            }
                            else
                            {
                                btnReimprimeSolicitud.Visible = true;
                                btnImprimirSolicitud.Visible = false;
                            }
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : INFORMACIÓN");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : INFORMACIÓN");
                    return;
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CRÉDITO");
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

    protected void grdAmortaC_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblEstadoGRDTABCAL")).Text == "P")
            {
                txtNumCuotasPend.Text = (int.Parse(txtNumCuotasPend.Text) + 1).ToString();

                txtValorInteresDistrib.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorInteresDistrib.Text) + Convert.ToDecimal(Convert.ToDecimal(((Label)e.Row.FindControl("lblInteresGRDTABCAL")).Text) +
                                                                Convert.ToDecimal(((Label)e.Row.FindControl("lblInteres1GRDTABCAL")).Text))).ToString("#####0.00");

            }
        }
    }

    private void ReprogramacionTabla(string sNumeroCredito, string sDiasGracia, string sPeriodoGracia, string sCuotaAdicional, string sGenera, string sNumCuotasDist, string sTipoTabla, out string sMensajeError, out string sEtiqueta)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito(objGen)).ReprogramarTabla(sNumeroCredito, sDiasGracia, sPeriodoGracia, sCuotaAdicional, sGenera, sNumCuotasDist,
                                                                            sTipoTabla, ((objUsario)Session["usuarios"]).SCodigoUser, chkDifAdi.Checked == true ? "1" : "0", ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTablaReprogramada.DataSource = ds.Tables[0];
                    grdTablaReprogramada.DataBind();

                    txtInteresPrimCuota.Text = ds.Tables[0].Rows[0]["INTERES_AGREGADO"].ToString().Length == 0 ? "0" : ds.Tables[0].Rows[0]["INTERES_AGREGADO"].ToString();

                    txtTotalIntDistribuir.Text = Convert.ToDecimal(Convert.ToDecimal(txtInteresPrimCuota.Text) +
                                                                   Convert.ToDecimal(txtValorInteresDistrib.Text)).ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : GENERAR REPROGRAMACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR REPROGRAMACIÓN";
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

            sEtiqueta = "Exception : GENERAR REPROGRAMACIÓN";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnGenerarReprogramacion_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sTipoTabla = "";
        int sCuotas = 0;

        if (lblNumeroCredito.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un crédito...");
            return;
        }

        if (ddlTiempoAplazamiento.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el tiempo de aplazamiento...");
            return;
        }

        if (txtNumCuotasAdicional.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el tiempo adicional reprogramado.");
            return;
        }

        if (txtCuotasDitrib.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la cuotas a distribuir.");
            return;
        }

        //--dias de gracia 0 = P  y si es diferente de cero va H en el parametro sTipoTabla
        if (ddlTiempoAplazamiento.SelectedValue == "0")
            sTipoTabla = "P";
        else
            sTipoTabla = "H";

        sCuotas = int.Parse(txtNumCuotasPend.Text) + int.Parse(txtNumCuotasAdicional.Text);

        if (int.Parse(txtCuotasDitrib.Text) > sCuotas)
        {
            OKMessageBox1.ShowMessage("El número de cuotas a distribuir no puede ser mayor al número de cuotas pendientes.");
            return;
        }

        ReprogramacionTabla(lblNumeroCredito.Text, ddlTiempoAplazamiento.SelectedValue, txtPeriodosGracia.Text.Length == 0 ? "0" : txtPeriodosGracia.Text, txtNumCuotasAdicional.Text, "C", txtCuotasDitrib.Text, sTipoTabla, out sMensajeError, out sEtiqueta);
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

    protected void btnGuardarReprogramacion_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de guardar la Reprogramación?");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sTipoTabla = "", sMensajeError, sEtiqueta;

        try
        {
            if (ddlTiempoAplazamiento.SelectedValue == "0")
                sTipoTabla = "P";
            else
                sTipoTabla = "H";


            if (grdTablaReprogramada.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que generar la tabla reprogramada.");
                return;
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarReprogramarTabla(lblNumeroCredito.Text, ddlTiempoAplazamiento.SelectedValue, txtPeriodosGracia.Text.Length == 0 ? "0": txtPeriodosGracia.Text,txtNumCuotasAdicional.Text,
                                                                          "G", txtCuotasDitrib.Text, sTipoTabla, ((objUsario)Session["usuarios"]).SCodigoUser, chkDifAdi.Checked == true ? "1" : "0", ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                          out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    btnGenerarReprogramacion.Enabled = false;
                    btnGuardarReprogramacion.Enabled = false;
                    btnImprimirTabla.Enabled = true;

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

                    DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ReprogramarTabla(lblNumeroCredito.Text, "0", "0", "0",
                                      "I", "0", "", ((objUsario)Session["usuarios"]).SCodigoUser, chkDifAdi.Checked == true ? "1" : "0", ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPV_Error.Length == 0)
                        {
                            ddlTiempoAplazamiento.SelectedValue = ds.Tables[0].Rows[0]["DIAS_GRACIA"].ToString();
                            txtPeriodosGracia.Text = ds.Tables[0].Rows[0]["PERIODOS_GRACIA"].ToString();
                            txtNumCuotasPend.Text = ds.Tables[0].Rows[0]["CUOTAS_PENDIENTES"].ToString();
                            txtNumCuotasAdicional.Text = ds.Tables[0].Rows[0]["CUOTAS_ADICI_REPROG"].ToString();
                            txtValorInteresDistrib.Text = ds.Tables[0].Rows[0]["VALOR_DISTRIBUYE"].ToString();
                            txtCuotasDitrib.Text = ds.Tables[0].Rows[0]["CUOTAS_DISTRIBUYE"].ToString();
                            chkDifAdi.Checked = ds.Tables[0].Rows[0]["DIFER_INT_ADIC"].ToString() == "1" ? true : false;
                        }
                        else
                        {
                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : INFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : INFORMACIÓN");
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    OKMessageBox1.ShowMessage("La reprogramación se guardó exitosamente...");
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR REPROGRAMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR REPROGRAMACIÓN");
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
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR REPROGRAMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR REPROGRAMACIÓN");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR REPROGRAMACIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR REPROGRAMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template, footerTemplate;

        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            //base.OnOpenDocument(writer, document);
            /*PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.SpacingAfter = 10F;
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);*/

            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(30, 30);
                footerTemplate = cb.CreateTemplate(30, 30);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 15, 15 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(20), pageSize.GetTop(10), cb);
            }


        }

        // write on end of each page
        int cont, suma;


        public override void OnEndPage(PdfWriter writer, Document Doc)
        {

            iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
            iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
            Phrase p1Header = new Phrase("Sample Header Here", baseFontNormal);

            r2d2 r = new r2d2();

            //******************NUMERACION  DE PAGINAS*************************
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(10));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(10));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;


            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png"), true);

            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true); 
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************

            //**** 
            //Add paging to footer 
            {
                cb.BeginText();
                cb.SetFontAndSize(bf, 10);
                cb.SetTextMatrix(Doc.PageSize.GetRight(320), Doc.PageSize.GetBottom(10));
                cb.EndText();
                // float lenfooter = bf.GetWidthPoint(text, 12);
                cb.AddTemplate(footerTemplate, Doc.PageSize.GetRight(320) + len, Doc.PageSize.GetBottom(10));

            }

            //Move the pointer and draw line to separate footer section from rest of page 
            cb.MoveTo(20, Doc.PageSize.GetBottom(20));
            cb.LineTo(Doc.PageSize.Width - 20, Doc.PageSize.GetBottom(20));
            cb.Stroke();
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

            //footerTemplate.BeginText();
            //footerTemplate.SetFontAndSize(bf, 12);
            //footerTemplate.SetTextMatrix(0, 0);
            //footerTemplate.ShowText((writer.PageNumber - 1).ToString());
            //footerTemplate.EndText();

        }
    }

    protected void btnImprimirTabla_Click(object sender, EventArgs e)
    {
        DataSet ds;
        try
        {

            DataSet dsAprob = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select count(*) exite  from CRED_REPROGRAMACION_CREDITOS where numero_credito = " + lblNumeroCredito.Text + " and estado in ('A','R')", out sError));
            if (sError.Length == 0)
            {
                if (dsAprob.Tables[0].Rows[0]["exite"].ToString() == "0")
                {
                    OKMessageBox1.ShowMessage("Solo se puede imprimir la tabla reprogramada cuando la solicitud este aprobada.");
                    return;
                }
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICAR ESTADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICAR ESTADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (grdTablaReprogramada.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Para imprimir la tabla tiene que generar la reprogramación.");
                return;
            }

            ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ReprogramarTabla(lblNumeroCredito.Text, "0", "0", "0",
                  "I", "0", "", ((objUsario)Session["usuarios"]).SCodigoUser, chkDifAdi.Checked == true ? "1" : "0", ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : INFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : INFORMACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que generar la reprogramación del crédito para imprimir la tabla.");
                return;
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN");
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
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Repro_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30f, 30f, 70f, 25f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Chunk Titulo = new Chunk("TABLA REPROGRAMADA", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            #region DATOS CABECERA
            try
            {
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font LetraSubt = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable DatosCab = new PdfPTable(4);
                DatosCab.WidthPercentage = 100;
                DatosCab.TotalWidth = page.Width - 90;
                DatosCab.LockedWidth = true;
                DatosCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f, .1f };
                DatosCab.SetWidths(widthstDatCred);
                DatosCab.SpacingBefore = 10f;

                //----
                PdfPCell celdC1 = new PdfPCell(new Phrase(("Socio:"), LetraSubt));
                celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC1);

                PdfPCell celdC2 = new PdfPCell(new Phrase((txtNumeroCuenta.Text + " " + txtCliente.Text), letravalor));
                celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC2.Colspan = 3;
                DatosCab.AddCell(celdC2);
                //----

                //----
                PdfPCell celdC3 = new PdfPCell(new Phrase(("Número Crédito:"), LetraSubt));
                celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC3);

                PdfPCell celdC4 = new PdfPCell(new Phrase((lblNumeroCredito.Text), letravalor));
                celdC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC4);

                PdfPCell celdC5 = new PdfPCell(new Phrase(("Días Gracia Primera Cuota:"), LetraSubt));
                celdC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC5.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC5);

                PdfPCell celdC6 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["DIAS_GRACIA"].ToString()), letravalor));
                celdC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC6.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC6);
                //----

                //----
                PdfPCell celdC7 = new PdfPCell(new Phrase(("Nro. Cuotas Pendientes:"), LetraSubt));
                celdC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC7.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC7);

                PdfPCell celdC8 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CUOTAS_PENDIENTES"].ToString()), letravalor));
                celdC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC8.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC8);

                PdfPCell celdC9 = new PdfPCell(new Phrase(("Tiempo Adicional Reprogramación:"), LetraSubt));
                celdC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC9.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC9);

                PdfPCell celdC10 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CUOTAS_ADICI_REPROG"].ToString()), letravalor));
                celdC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC10.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC10);
                //----

                //----
                PdfPCell celdC11 = new PdfPCell(new Phrase(("Valor Interes a Distribuir:"), LetraSubt));
                celdC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC11.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC11);

                PdfPCell celdC12 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["VALOR_DISTRIBUYE"].ToString()), letravalor));
                celdC12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC12.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC12);

                PdfPCell celdC13 = new PdfPCell(new Phrase(("Cuotas a Distribuir:"), LetraSubt));
                celdC13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC13.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC13);

                PdfPCell celdC14 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CUOTAS_DISTRIBUYE"].ToString()), letravalor));
                celdC14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC14.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC14);
                //----

                //----
                PdfPCell celdC15 = new PdfPCell(new Phrase(("Fecha Reprograma:"), LetraSubt));
                celdC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC15.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosCab.AddCell(celdC15);

                PdfPCell celdC16 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["FECHA_REPROGRAMA"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_REPROGRAMA"].ToString()).ToString("dd/MM/yyyy")), letravalor));
                celdC16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdC16.HorizontalAlignment = Element.ALIGN_LEFT;
                celdC16.Colspan = 3;
                DatosCab.AddCell(celdC16);

                Doc.Add(DatosCab);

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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : DATOS CABECERA");
                return;
            }
            #endregion

            #region TABLA REPROGRAMADA
            try
            {
                Font letravalorTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font LetraSubtTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable DatosTab = new PdfPTable(12);
                DatosTab.WidthPercentage = 100;
                DatosTab.TotalWidth = page.Width - 90;
                DatosTab.LockedWidth = true;
                DatosTab.HorizontalAlignment = 0;
                float[] widthstDatTab = new float[] { .06f, .1f, .1f, .05f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatosTab.SetWidths(widthstDatTab);
                DatosTab.SpacingBefore = 10f;
                //---

                //---
                PdfPCell celdCTC1 = new PdfPCell(new Phrase(("Cuota"), LetraSubtTab));
                celdCTC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTC1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTC1);

                PdfPCell celdCT1 = new PdfPCell(new Phrase(("Fec.Ini"), LetraSubtTab));
                celdCT1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT1);

                PdfPCell celdCT2 = new PdfPCell(new Phrase(("Fec.Pago"), LetraSubtTab));
                celdCT2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT2);

                PdfPCell celdCT3 = new PdfPCell(new Phrase(("Días"), LetraSubtTab));
                celdCT3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT3);

                PdfPCell celdCTS1 = new PdfPCell(new Phrase(("Saldo Capital"), LetraSubtTab));
                celdCTS1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTS1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTS1);

                PdfPCell celdCTN1 = new PdfPCell(new Phrase(("Capital"), LetraSubtTab));
                celdCTN1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTN1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTN1);

                PdfPCell celdCT4 = new PdfPCell(new Phrase(("Interes"), LetraSubtTab));
                celdCT4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT4);

                PdfPCell celdCTI4 = new PdfPCell(new Phrase(("Int.Distri."), LetraSubtTab));
                celdCTI4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTI4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTI4);

                PdfPCell celdCTM4 = new PdfPCell(new Phrase(("Mora"), LetraSubtTab));
                celdCTM4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTM4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTM4);

                PdfPCell celdCTG4 = new PdfPCell(new Phrase(("Gestion Cobro"), LetraSubtTab));
                celdCTG4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTG4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTG4);

                PdfPCell celdCTR4 = new PdfPCell(new Phrase(("Rubros"), LetraSubtTab));
                celdCTR4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCTR4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCTR4);

                PdfPCell celdCT7 = new PdfPCell(new Phrase(("TOTAL CUOTAS"), LetraSubtTab));
                celdCT7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdCT7.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTab.AddCell(celdCT7);

                Doc.Add(DatosTab);
                //---

                //---
                PdfPTable DatosTabDet = new PdfPTable(12);
                DatosTabDet.WidthPercentage = 100;
                DatosTabDet.TotalWidth = page.Width - 90;
                DatosTabDet.LockedWidth = true;
                DatosTabDet.HorizontalAlignment = 0;
                float[] widthstDatTabdet = new float[] { .06f, .1f, .1f, .05f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                DatosTabDet.SetWidths(widthstDatTabdet);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PdfPCell celdCU1 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["cuota"].ToString()), letravalorTab));
                    celdCU1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCU1.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatosTabDet.AddCell(celdCU1);

                    PdfPCell celdCD1 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["fecini_nueva"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["fecini_nueva"].ToString()).ToString("dd/MM/yyyy")), letravalorTab));
                    celdCD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD1.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatosTabDet.AddCell(celdCD1);

                    PdfPCell celdCD2 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["fecha_pago_nueva"].ToString().Length == 0 ? "" : Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_pago_nueva"].ToString()).ToString("dd/MM/yyyy")), letravalorTab));
                    celdCD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD2.HorizontalAlignment = Element.ALIGN_LEFT;
                    DatosTabDet.AddCell(celdCD2);

                    PdfPCell celdCD3 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["dias_nuevo"].ToString()), letravalorTab));
                    celdCD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD3);

                    PdfPCell celdCD4 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["saldo_capital_nuevo"].ToString()), letravalorTab));
                    celdCD4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD4.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD4);

                    PdfPCell celdCD5 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["CAPITAL_NUEVO"].ToString()), letravalorTab));
                    celdCD5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD5);

                    PdfPCell celdCD6 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["interes_nuevo"].ToString()), letravalorTab));
                    celdCD6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD6);

                    PdfPCell celdCD7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["interes_1_nuevo"].ToString()), letravalorTab));
                    celdCD7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCD7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCD7);

                    PdfPCell celdCDM7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["mora_nue"].ToString()), letravalorTab));
                    celdCDM7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCDM7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCDM7);

                    PdfPCell celdCDG7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["gestion_cobro_nue"].ToString()), letravalorTab));
                    celdCDG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCDG7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCDG7);

                    PdfPCell celdCDR7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["rubros_nuevo"].ToString()), letravalorTab));
                    celdCDR7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCDR7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCDR7);

                    PdfPCell celdCDT7 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["total_cuota_n"].ToString()), letravalorTab));
                    celdCDT7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdCDT7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatosTabDet.AddCell(celdCDT7);
                }

                PdfPTable TabContainer = new PdfPTable(1);
                TabContainer.WidthPercentage = 100;
                TabContainer.TotalWidth = page.Width - 90;
                TabContainer.LockedWidth = true;
                TabContainer.HorizontalAlignment = 0;
                float[] widthstTabContainer = new float[] { .1f };
                TabContainer.SetWidths(widthstTabContainer);

                PdfPCell celdTC1 = new PdfPCell(DatosTabDet);
                celdTC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdTC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdTC1.Padding = 1;
                TabContainer.AddCell(celdTC1);

                Doc.Add(TabContainer);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : DATOS TABLA");
                return;
            }
            #endregion

            #region GLOSARIO DE TERMINOS
            try
            {
                Font letravalorTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font LetraSubtTab = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable DatosTabG = new PdfPTable(2);
                DatosTabG.WidthPercentage = 100;
                DatosTabG.TotalWidth = page.Width - 90;
                DatosTabG.LockedWidth = true;
                DatosTabG.HorizontalAlignment = 0;
                float[] widthstDatTabG = new float[] { .1f, .3f };
                DatosTabG.SetWidths(widthstDatTabG);
                DatosTabG.SpacingBefore = 10f;
                //--

                //--
                PdfPCell celdG1 = new PdfPCell(new Phrase(("Glosario de Términos"), LetraSubtTab));
                celdG1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdG1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdG1.Colspan = 2;
                DatosTabG.AddCell(celdG1);
                //--

                //--
                PdfPCell celdG2 = new PdfPCell(new Phrase(("Días Gracia Primera Cuota"), LetraSubtTab));
                celdG2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdG2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTabG.AddCell(celdG2);

                PdfPCell celdG3 = new PdfPCell(new Phrase(("Corresponde al número de días de prórroga de pago que se agregan a partir de la fecha de vencimiento de la primera cuota pendiente."), letravalorTab));
                celdG3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTabG.AddCell(celdG3);
                //--

                //--
                PdfPCell celdG4 = new PdfPCell(new Phrase(("Interés Distribuido"), LetraSubtTab));
                celdG4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdG4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTabG.AddCell(celdG4);

                PdfPCell celdG5 = new PdfPCell(new Phrase(("Representa el valor total de los intereses acumulados hasta la fecha y distribuidos en las diferentes cuotas del crédito."), letravalorTab));
                celdG5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                DatosTabG.AddCell(celdG5);

                Doc.Add(DatosTabG);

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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la información..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : GLOSARIO TERMINOS");
                return;
            }
            #endregion

            /*Chunk Nota = new Chunk("Debo(emos) y  aceptamos la tabla de amortización reprogramada, valor pendiente de  intereses diferidos y " +
                                   "seguro de desgravamen por la aplicación de las  resoluciones y leyes emitidas  por los  entes de  control en " +
                                   "relación al estado de emergencia sanitaria, a mi (nuestra)  entera  satisfacción sin lugar a ningún reclamo y que  " +
                                   "corresponden  a  intereses corrientes  de la operación  de  crédito Nro. " + lblNumeroCredito.Text + " los cuales  adeudo (amos) y no generan  " +
                                   "ningún tipo de intereses adicionales.", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
            Paragraph pNota = new Paragraph();
            pNota.Alignment = Element.ALIGN_JUSTIFIED;
            pNota.Add(Nota);
            Doc.Add(pNota);*/

            #region NOTA
            try
            {
                Font TituloCabDetFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LertraContenidoFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetTabN = new PdfPTable(1);
                tDetTabN.WidthPercentage = 100;
                tDetTabN.TotalWidth = page.Width - 90;
                tDetTabN.HorizontalAlignment = 0;
                float[] widthstTabN = new float[] { .3f };
                tDetTabN.SetWidths(widthstTabN);

                //-------------------
                PdfPCell celdN1 = new PdfPCell(new Phrase("Debo(emos) y  aceptamos la tabla de amortización reprogramada, valor pendiente de  intereses diferidos y " +
                                                          "seguro de desgravamen por la aplicación de las  resoluciones y leyes emitidas  por los  entes de  control en " +
                                                          "relación al estado de emergencia sanitaria, a mi (nuestra)  entera  satisfacción sin lugar a ningún reclamo y que  " +
                                                          "corresponden  a  intereses corrientes  de la operación  de  crédito Nro. " + lblNumeroCredito.Text + " los cuales  adeudo (amos) y no generan  " +
                                                          "ningún tipo de intereses adicionales.", LertraContenidoFG));
                celdN1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdN1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDetTabN.AddCell(celdN1);


                Doc.Add(tDetTabN);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la tabla..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : NOTA");
                return;
            }
            #endregion

            #region FIRMAS
            try
            {
                Font TituloCabDetFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LertraContenidoFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetTabFG = new PdfPTable(2);
                tDetTabFG.WidthPercentage = 100;
                tDetTabFG.TotalWidth = page.Width - 90;
                tDetTabFG.HorizontalAlignment = 0;
                float[] widthstTabFG = new float[] { .3f, .3f };
                tDetTabFG.SetWidths(widthstTabFG);

                //-------------------
                PdfPCell celdFirFG1 = new PdfPCell(new Phrase("\n\n\n\n\n\n" + "__________________________________", LertraContenidoFG));
                celdFirFG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG1);

                PdfPCell celdFirFG2 = new PdfPCell(new Phrase("\n\n\n\n\n\n" + "__________________________________", LertraContenidoFG));
                celdFirFG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG2);
                //--------------------

                //--------------------
                PdfPCell celdFirFG3 = new PdfPCell(new Phrase("Socio: " + txtCliente.Text + "\n" +
                                                              "ID: " + txtId.Text, LertraContenidoFG));
                celdFirFG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG3);

                PdfPCell celdFirFG4 = new PdfPCell(new Phrase("Por la Cooperativa: " + ds.Tables[0].Rows[0]["NOMBRES_USU_REPROGRAMA"].ToString(), LertraContenidoFG));
                celdFirFG4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG4);


                Doc.Add(tDetTabFG);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la tabla..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : FIRMAS");
                return;
            }
            #endregion

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR TABLA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR TABLA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CredReprogramacionCreditos.aspx");
    }

    protected void btnImprimirSolicitud_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            GuardarAutorizacion(out sMensajeError, out sEtiqueta);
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

            btnReimprimeSolicitud.Visible = true;
            btnImprimirSolicitud.Visible = false;

            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_sucursales where codigo_sucursal=" + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select (select vl.ciudad from VIMACOOP.vista_lugares vl " +
                                                                                                       "where vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = " +
                                                                                                        "ag.codigo_pais||ag.codigo_provincia||ag.codigo_ciudad||ag.codigo_parroquia ) as ciudad " +
                                                                                                "from vimacoop.sifv_agencias ag where ag.codigo_agencia = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS SUCURSAL");
                return;
            }

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SoliReprogramacion_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(40.0f, 30.0f, 70.0f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Chunk Titulo = new Chunk("SOLICITUD DE REPROGRAMACION DE CREDITO", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk Contenido2 = new Chunk("\n\nYo, " + txtCliente.Text + " con cédula de ciudadanía número " + txtId.Text + " en calidad de socio de la " +
                                         "Cooperativa de Ahorro y Crédito CREA solicito y acepto la reprogramación conforme la resolución 587-2020-F " +
                                         "emitida por la Junta de Política y Regulación Monetaria y Financiera  sobre la obligación crediticia que mantengo " +
                                         "en esta institución financiera respecto al crédito número " + lblNumeroCredito.Text + ", de la misma manera,  acepto la tabla de amortización " +
                                         "que se genere producto de esta reprogramación y declaro que conozco y acepto los valores así como las condiciones pactadas." +

                                         "\n\nDe igual forma, declaro que conozco la manera en como se ha realizado la reprogramación que solicité en mi crédito en conformidad " +
                                         "con el análisis realizado sobre mi situación económica y que la Cooperativa CREA por medio de sus funcionarios me ha expuesto todas las " +
                                         "condiciones mismas que autorizo para que se ejecuten y con mi firma son aceptadas." +

                                         "\n\nMe ratifico en todo lo expuesto, y para constancia firmo en la ciudad de " + ds.Tables[0].Rows[0]["CIUDAD"].ToString() + " a los " + System.DateTime.Now.ToString("dd") + " días del mes de " + System.DateTime.Now.ToString("MMMM") + " del año " + System.DateTime.Now.ToString("yyyy") + ".", FontFactory.GetFont("Verdana", 10, Font.NORMAL));
            Paragraph pContenido2 = new Paragraph();
            pContenido2.Alignment = Element.ALIGN_JUSTIFIED;
            pContenido2.Add(Contenido2);
            Doc.Add(pContenido2);


            #region FIRMAS
            try
            {
                Font TituloCabDetFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LertraContenidoFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetTabFG = new PdfPTable(1);
                tDetTabFG.WidthPercentage = 100;
                tDetTabFG.TotalWidth = page.Width - 90;
                tDetTabFG.HorizontalAlignment = 0;
                float[] widthstTabFG = new float[] { .3f };
                tDetTabFG.SetWidths(widthstTabFG);

                //-------------------
                PdfPCell celdFirFG1 = new PdfPCell(new Phrase("\n\n\n\n\n\n" + "__________________________________", LertraContenidoFG));
                celdFirFG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG1);
                //----

                //----
                PdfPCell celdFirFG4 = new PdfPCell(new Phrase("Sr(a) " + txtCliente.Text, LertraContenidoFG));
                celdFirFG4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG4);
                //---

                //---
                PdfPCell celdFirFG5 = new PdfPCell(new Phrase("c.c. " + txtId.Text, LertraContenidoFG));
                celdFirFG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG5);

                Doc.Add(tDetTabFG);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la tabla..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : FIRMAS");
                return;
            }
            #endregion

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnReimprimeSolicitud_Click(object sender, EventArgs e)
    {
        try
        {
            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_sucursales where codigo_sucursal=" + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select (select vl.ciudad from VIMACOOP.vista_lugares vl " +
                                                                                                       "where vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = " +
                                                                                                        "ag.codigo_pais||ag.codigo_provincia||ag.codigo_ciudad||ag.codigo_parroquia ) as ciudad " +
                                                                                                "from vimacoop.sifv_agencias ag where ag.codigo_agencia = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS SUCURSAL");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SUCURSAL", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SUCURSAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SoliReprogramacion_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(40.0f, 30.0f, 70.0f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Chunk Titulo = new Chunk("SOLICITUD DE REPROGRAMACION DE CREDITO", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk Contenido2 = new Chunk("\n\nYo, " + txtCliente.Text + " con cédula de ciudadanía número " + txtId.Text + " en calidad de socio de la " +
                                         "Cooperativa de Ahorro y Crédito CREA solicito y acepto la reprogramación conforme la resolución 587-2020-F " +
                                         "emitida por la Junta de Política y Regulación Monetaria y Financiera  sobre la obligación crediticia que mantengo " +
                                         "en esta institución financiera respecto al crédito número " + lblNumeroCredito.Text + ", de la misma manera,  acepto la tabla de amortización " +
                                         "que se genere producto de esta reprogramación y declaro que conozco y acepto los valores así como las condiciones pactadas." +

                                         "\n\nDe igual forma, declaro que conozco la manera en como se ha realizado la reprogramación que solicité en mi crédito en conformidad " +
                                         "con el análisis realizado sobre mi situación económica y que la Cooperativa CREA por medio de sus funcionarios me ha expuesto todas las " +
                                         "condiciones mismas que autorizo para que se ejecuten y con mi firma son aceptadas." +

                                         "\n\nMe ratifico en todo lo expuesto, y para constancia firmo en la ciudad de " + ds.Tables[0].Rows[0]["CIUDAD"].ToString() + " a los " + System.DateTime.Now.ToString("dd") + " días del mes de " + System.DateTime.Now.ToString("MMMM") + " del año " + System.DateTime.Now.ToString("yyyy") + ".", FontFactory.GetFont("Verdana", 10, Font.NORMAL));
            Paragraph pContenido2 = new Paragraph();
            pContenido2.Alignment = Element.ALIGN_JUSTIFIED;
            pContenido2.Add(Contenido2);
            Doc.Add(pContenido2);


            #region FIRMAS
            try
            {
                Font TituloCabDetFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LertraContenidoFG = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetTabFG = new PdfPTable(1);
                tDetTabFG.WidthPercentage = 100;
                tDetTabFG.TotalWidth = page.Width - 90;
                tDetTabFG.HorizontalAlignment = 0;
                float[] widthstTabFG = new float[] { .3f };
                tDetTabFG.SetWidths(widthstTabFG);

                //-------------------
                PdfPCell celdFirFG1 = new PdfPCell(new Phrase("\n\n\n\n\n\n" + "__________________________________", LertraContenidoFG));
                celdFirFG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG1);
                //----

                //----
                PdfPCell celdFirFG4 = new PdfPCell(new Phrase("Sr(a) " + txtCliente.Text, LertraContenidoFG));
                celdFirFG4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG4);
                //---

                //---
                PdfPCell celdFirFG5 = new PdfPCell(new Phrase("c.c. " + txtId.Text, LertraContenidoFG));
                celdFirFG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirFG5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTabFG.AddCell(celdFirFG5);

                Doc.Add(tDetTabFG);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la tabla..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Nmero Linea: " + linea, "Exception : FIRMAS");
                return;
            }
            #endregion

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR SOLICITUD");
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
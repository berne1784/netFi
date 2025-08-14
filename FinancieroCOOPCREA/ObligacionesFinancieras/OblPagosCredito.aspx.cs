using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosObligacionesFinancieras;
using CapaDeValidacion;

public partial class ObligacionesFinancieras_OblPagosCredito : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "OBL_FINAN_PAGO_OBL";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            CargarInstituciones(out sMensajeError, out sEtiqueta);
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

            Cuentas(out sMensajeError, out sEtiqueta);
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

            lblNumRegGRDCRED.Text = "0";
            btnGuardarPago.Enabled = false;
            btnPagoTotal.Enabled = false;

            txtCapital.Enabled = false;
            txtInteres.Enabled = false;
            txtMora.Enabled = false;
            txtRubros.Enabled = false;
            txtCuotas.Enabled = false;
            txtNotificaciones.Enabled = false;
            CostoJudicial.Enabled = false;
            txtGestionCobro.Enabled = false;
            txtValorCuota.Enabled = false;
            txtpagoTotalCredito.Enabled = false;
            chkVerCancelados.Enabled = false;
        }
    }

    private void Cuentas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsObligacionesFinancieras((objGeneral)Session["servidor"])).LisCuentasBancos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlCuentasBancos.DataValueField = "CUE_CODIGO";
                ddlCuentasBancos.DataTextField = "DESCRIPCION";
                ddlCuentasBancos.DataSource = ds.Tables[0];
                ddlCuentasBancos.DataBind();

                ddlCuentasBancos_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO CUENTAS BANCOS";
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

            sEtiqueta = "Exception : LISTADO CUENTAS BANCOS";
            sMensajeError = "Ha ocurrido un error al momento de listar las cuentas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void CargarInstituciones(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        var objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsObligacionesFinancieras(objGen)).CargarInstFinancieras(out sError);
            if (sError.Length == 0)
            {
                grdBusquedaInstitucion.DataSource = ds.Tables[0];
                grdBusquedaInstitucion.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR: CARGAR INSTITUCIONES FINANCIERAS";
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

            sEtiqueta = "Exception : Cargar Instituciones Financieras";
            sMensajeError = "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CreditosInstituciones(string sCodigoInstitucion, string sMuestraCancelados, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsObligacionesFinancieras((objGeneral)Session["servidor"])).ListaCreditosInst(((objUsario)Session["usuarios"]).SCodigoEmp, "1", sCodigoInstitucion, sMuestraCancelados, out sError);
            if (sError.Length == 0)
            {
                grdCreditosIns.DataSource = ds.Tables[0];
                grdCreditosIns.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CRÉDITOS";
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

            sEtiqueta = "Exception : LISTA CRÉDITOS";
            sMensajeError = "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CuotasCreditosInstituciones(string sCodigoInstitucion, string sNumeroCredito, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sCuotaPendiente, sCuotaTotalPendiente, sFechaCuotaPendiente, sCapitalPendiente, sTotalPendiente;

        try
        {
            DataSet ds = (new clsObligacionesFinancieras((objGeneral)Session["servidor"])).CuotasCreditoInst(((objUsario)Session["usuarios"]).SCodigoEmp, sNumeroCredito,out sCuotaPendiente,out sCuotaTotalPendiente,out sFechaCuotaPendiente,out sCapitalPendiente,out sTotalPendiente,out sError);
            if (sError.Length == 0)
            {
                grdTablaVariable.DataSource = ds.Tables[0];
                grdTablaVariable.DataBind();

                grdCuotasCanceladas.DataSource = ds.Tables[1];
                grdCuotasCanceladas.DataBind();

                lblCuotaPendiente.Text = sCuotaPendiente;
                lblCuotaTotalPendiente.Text = sCuotaTotalPendiente;
                lblFechaCuotaPendiente.Text = sFechaCuotaPendiente;
                lblCapitalPendiente.Text = sCapitalPendiente;
                lblTotalPendiente.Text = sTotalPendiente;

                if (ds.Tables[2].Rows.Count != 0)
                {
                    txtCapital.Text = ds.Tables[2].Rows[0]["CAPITAL"].ToString();
                    txtInteres.Text = ds.Tables[2].Rows[0]["INTERES"].ToString();
                    txtMora.Text = ds.Tables[2].Rows[0]["MORA"].ToString();
                    txtRubros.Text = ds.Tables[2].Rows[0]["RUBROS"].ToString();
                    txtCuotas.Text = ds.Tables[2].Rows[0]["CUOTAS"].ToString();
                    txtNotificaciones.Text = ds.Tables[2].Rows[0]["NOTIFICACION"].ToString();
                    CostoJudicial.Text = ds.Tables[2].Rows[0]["COSTO_JUDICIAL"].ToString();
                    txtGestionCobro.Text = ds.Tables[2].Rows[0]["GESTION_COBRO"].ToString();
                    txtValorCuota.Text = ds.Tables[2].Rows[0]["VALOR_CUOTA"].ToString();
                    txtpagoTotalCredito.Text = ds.Tables[2].Rows[0]["PAGO_TOTAL_CRED"].ToString();
                }
                else
                {
                    txtCapital.Text = "";
                    txtInteres.Text = "";
                    txtMora.Text = "";
                    txtRubros.Text = "";
                    txtCuotas.Text = "";
                    txtNotificaciones.Text = "";
                    CostoJudicial.Text = "";
                    txtGestionCobro.Text = "";
                    txtValorCuota.Text = "";
                    txtpagoTotalCredito.Text = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CUOTAS CRÉDITOS";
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

            sEtiqueta = "Exception : CUOTAS CRÉDITOS";
            sMensajeError = "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOUTSecuencia = "";

        try
        {
            if (txtCodInstitucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la institución...");
                return;
            }

            if (lblNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccinar un crédito para realizar el pago...");
                return;
            }

            if (txtCuotas.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el número de cuotas a cancelar...");
                return;
            }

            if (txtValorCuota.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la cuota a cancelar...");
                return;
            }

            if (Convert.ToDecimal(txtValorCuota.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor de la cuota tiene que ser mayor a cero(0)...");
                return;
            }

            if ((new clsObligacionesFinancieras((objGeneral)Session["servidor"])).GuardarPagoCuota(((objUsario)Session["usuarios"]).SCodigoEmp,
                                               txtValorCuota.Text, txtCodInstitucion.Text, lblNumeroCredito.Text, txtCuotas.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                               ((objUsario)Session["usuarios"]).SCodigoUser, txtObservaciones.Text,txtCodigoCuentaBancos.Text, out sOUTSecuencia, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroPago.Text = sOUTSecuencia;
                    OKMessageBox1.ShowMessage("El pago se ha realizado exitosamente...");
                    btnGuardarPago.Enabled = false;
                    btnPagoTotal.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sOUTSecuencia = "";

        try
        {
            if (txtCodInstitucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la institución...");
                return;
            }

            if (lblNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccinar un crédito para realizar el pago...");
                return;
            }

            if (txtCuotas.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el número de cuotas a cancelar...");
                return;
            }

            if (txtValorCuota.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la cuota a cancelar...");
                return;
            }

            if (Convert.ToDecimal(txtValorCuota.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor de la cuota tiene que ser mayor a cero(0)...");
                return;
            }

            if ((new clsObligacionesFinancieras((objGeneral)Session["servidor"])).GuardarPagoTotal(((objUsario)Session["usuarios"]).SCodigoEmp,
                                               txtpagoTotalCredito.Text, txtCodInstitucion.Text, lblNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                               ((objUsario)Session["usuarios"]).SCodigoUser, txtObservaciones.Text, txtCodigoCuentaBancos.Text, out sOUTSecuencia, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroPago.Text = sOUTSecuencia;
                    OKMessageBox1.ShowMessage("El pago total se ha realizado exitosamente...");
                    btnGuardarPago.Enabled = false;
                    btnPagoTotal.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO TOTAL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO TOTAL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO TOTAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO TOTAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGO TOTAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PAGO TOTAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBusquedaInstitucion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sEstadoCredito = "", sMensajeError, sEtiqueta;

        if (e.CommandName.Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdBusquedaInstitucion.Rows.Count; i++)
                    grdBusquedaInstitucion.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtCodInstitucion.Text = ((Label)grdBusquedaInstitucion.Rows[rowNum].FindControl("lblCodInstGRDListaInst")).Text;
                txtNombreInstitucion.Text = ((Label)grdBusquedaInstitucion.Rows[rowNum].FindControl("lblNomInstGRDListaInst")).Text;

                CreditosInstituciones(txtCodInstitucion.Text, chkVerCancelados.Checked == true ? "S" : "N", out sMensajeError, out sEtiqueta);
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

                //--Seleccionamos el primero credito--
                string sNumeroCredito = "0";
                if (grdCreditosIns.Rows.Count != 0)
                {
                    grdCreditosIns.Rows[0].BackColor = System.Drawing.Color.Yellow;
                    lblNumeroCredito.Text = ((Label)grdCreditosIns.Rows[0].FindControl("lblNumeroCreditoGRDCREDINS")).Text;
                    sNumeroCredito = ((Label)grdCreditosIns.Rows[0].FindControl("lblNumeroCreditoGRDCREDINS")).Text;
                    sEstadoCredito = ((Label)grdCreditosIns.Rows[0].FindControl("lblEstadoCreditoGRDCREDINS")).Text;
                }

                
                CuotasCreditosInstituciones(txtCodInstitucion.Text, sNumeroCredito, out sMensajeError, out sEtiqueta);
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

                if (sEstadoCredito == "C")
                {
                    btnGuardarPago.Enabled = false;
                    btnPagoTotal.Enabled = false;
                }
                else
                {
                    btnGuardarPago.Enabled = true;
                    btnPagoTotal.Enabled = true;
                }

                chkVerCancelados.Enabled = true;
                ModalPopupExtender7.Hide();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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

    protected void grdCreditosIns_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                int sNUMREG = int.Parse(e.CommandArgument.ToString());

                grdCreditosIns.Rows[int.Parse(lblNumRegGRDCRED.Text)].BackColor = System.Drawing.Color.White;

                lblNumRegGRDCRED.Text = sNUMREG.ToString();

                lblNumeroCredito.Text = ((Label)grdCreditosIns.Rows[sNUMREG].FindControl("lblNumeroCreditoGRDCREDINS")).Text;

                CuotasCreditosInstituciones(txtCodInstitucion.Text, lblNumeroCredito.Text, out sMensajeError, out sEtiqueta);
                if(sMensajeError.Length!=0)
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

                grdCreditosIns.Rows[sNUMREG].BackColor = System.Drawing.Color.Yellow;
                btnGuardarPago.Enabled = true;
                btnPagoTotal.Enabled = true;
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

    protected void btnGuardarPago_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de realizar el PAGO?");
    }

    protected void btnPagoTotal_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta seguro de realizar el PAGO TOTAL?");
    }

    protected void ddlCuentasBancos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoCuentaBancos.Text = ddlCuentasBancos.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("OblPagosCredito.aspx");
    }

    protected void chkVerCancelados_CheckedChanged(object sender, EventArgs e)
    {
        string sNumeroCredito = "0", sEstadoCredito = "", sMensajeError, sEtiqueta;

        CreditosInstituciones(txtCodInstitucion.Text, chkVerCancelados.Checked == true ? "S" : "N", out sMensajeError, out sEtiqueta);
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

        if (grdCreditosIns.Rows.Count != 0)
        {
            grdCreditosIns.Rows[0].BackColor = System.Drawing.Color.Yellow;
            lblNumeroCredito.Text = ((Label)grdCreditosIns.Rows[0].FindControl("lblNumeroCreditoGRDCREDINS")).Text;
            sNumeroCredito = ((Label)grdCreditosIns.Rows[0].FindControl("lblNumeroCreditoGRDCREDINS")).Text;
            sEstadoCredito = ((Label)grdCreditosIns.Rows[0].FindControl("lblEstadoCreditoGRDCREDINS")).Text;
        }

        CuotasCreditosInstituciones(txtCodInstitucion.Text, sNumeroCredito, out sMensajeError, out sEtiqueta);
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

        if (sEstadoCredito == "C")
        {
            btnGuardarPago.Enabled = false;
            btnPagoTotal.Enabled = false;
        }
        else
        {
            btnGuardarPago.Enabled = true;
            btnPagoTotal.Enabled = true;
        }
    }
}
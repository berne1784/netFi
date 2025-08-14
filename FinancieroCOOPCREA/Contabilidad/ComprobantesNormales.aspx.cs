using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using CapaDeValidacion;
using System.Diagnostics;
using System.Net;

public partial class Contabilidad_ComprobantesNormales : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "Q_1CFRMCOMPROBANTES";
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblEstado.Text = "MAYORIZADO";
        GrabarDatosComprobantes();
    }
    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        GrabarDatosComprobantes();
    }
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sEstado = "";
        if (lblEstado.Text.Equals("PENDIENTE"))
            sEstado = "P";
        if (lblEstado.Text.Equals("INCOMPLETO"))
            sEstado = "I";
        if (lblEstado.Text.Equals("MAYORIZADO"))
            sEstado = "M";
        if (lblEstado.Text.Equals("ANULADO"))
            sEstado = "A";

        Iframe2.Attributes["src"] = "crearretencionforma1.aspx?numcomprobante=" + lblNumComprobante.Text + "&codigomoneda=" + txtMoneda.Text + "&estado=" + sEstado;
        ModalPopupExtender3.Show();
    }
    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
    }
    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        nuevoSi();
    }
    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        nuevoNo();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //preparaImpresionNeo();
        preparaImpresionComandos();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {

            string sMensajeError, sEtiqueta;

            _sucursales(out sMensajeError, out sEtiqueta);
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

            DataTable dtTipoCuenta = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosTipoCuentas(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, out sError).Tables[0];
            cmbTipoCuenta.DataValueField = "tip_cue_codigo";
            cmbTipoCuenta.DataTextField = "tip_cue_descripcion";
            cmbTipoCuenta.DataSource = dtTipoCuenta;
            cmbTipoCuenta.DataBind();

            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtFecha.Attributes.Add("readonly", "readonly");

            dt = (new clsAgencias((objGeneral)Session["servidor"])).CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            cmbRevisado.DataTextField = "nombres";
            cmbRevisado.DataValueField = "codigo_usuario";
            cmbRevisado.DataSource = dt.Tables[1];
            cmbRevisado.DataBind();
            //txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;
            nuevoNo();
            //cmdCargarComprobantes_Click(null, null);
            if (Request["numero"] != null)
            {
                txtNumComprobantes.Text = Request["numero"].ToString();
                cmdCargarComprobantes_Click(null, null);
            }
        }


        //CARGA LOS COMPROBANTES QUE VIENE DESDE LAS COMPRAS.ASPX
        lblC.Text = Request.QueryString["valor1"];
        if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
        {
            btnRegresarCompra.Visible = true;
            txtNumComprobantes.Text = Request["NumCompra"].ToString();
            lblCodSucursal.Text = Request["CodSucursal"].ToString();
            lblPeriodoCOM.Text = Request["Periodo"].ToString();
            CargarDatosCompras();
        }

        if (Page.Request.QueryString["data"] != null && !Page.IsPostBack)
        {
            txtConceptoCabecera.Text = Request["sDescripcion"].ToString();
            txtConceptoCabecera_TextChanged(null, null);
            txtFuente.Text = Request["sFuente"].ToString();
            cmbTipoDoc.SelectedValue = Request["sTipoDocumento"].ToString();
            cmbTipoDoc_SelectedIndexChanged(null, null);
            lblCodigoProveedor.Text = Request["sCodigoProveedor"].ToString();
            lblNumeroFactura.Text = Request["sNumeroFactura"].ToString();
        }
    }
    
    private void _sucursales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new CapaDeDatos.clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursalComprobante.DataTextField = "descripcion";
                ddlSucursalComprobante.DataValueField = "codigo_sucursal";
                ddlSucursalComprobante.DataSource = dt.Tables[0];
                ddlSucursalComprobante.DataBind();

                ddlSucursalComprobante.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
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

            sEtiqueta = "Exception : SUCURSALES";
            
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
    void CargarDatosCompras()
    {
        try
        {
            //txtNumComprobantes.Text = "CC000000001";
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                                    DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                                    lblPeriodoCOM.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    lblCodSucursal.Text, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, txtNumComprobantes.Text, "-1","-1", out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
                cmbMoneda_SelectedIndexChanged(null, null);
                cmbTipoDoc.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
                cmbTipoDoc_SelectedIndexChanged(null, null);
                lblNumComprobante.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
                //txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString());
                txtFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).ToString("dd/MM/yyyy");
                cmdAgregar.Visible = true;
                cmdGrabar.Visible = true;
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("M"))
                {
                    lblEstado.Text = "MAYORIZADO";
                    cmdAgregar.Visible = false;
                    cmdGrabar.Visible = false;
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("A"))
                {
                    lblEstado.Text = "ANULADO";
                    cmdAgregar.Visible = false;
                    cmdGrabar.Visible = false;
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("P"))
                    lblEstado.Text = "PENDIENTE";
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("I"))
                    lblEstado.Text = "INCOMPLETO";
                txtConceptoCabecera.Text = dt.Tables[0].Rows[0]["com_concepto"].ToString();
                txtFuente.Text = dt.Tables[0].Rows[0]["com_fuente"].ToString();
                txtCodigoContabilizado.Text = dt.Tables[0].Rows[0]["com_contabilizado"].ToString();
                txtNombreContabilizado.Text = dt.Tables[0].Rows[0]["nomcontabilizado"].ToString();
                cmbRevisado.SelectedValue = dt.Tables[0].Rows[0]["com_revisado"].ToString();
                cmbRevisado_SelectedIndexChanged(null, null);
                txtBeneficiarioDeudor.Text = dt.Tables[0].Rows[0]["com_beneficiario"].ToString();
                txtNumFactura.Text = dt.Tables[0].Rows[0]["com_factura"].ToString();
                txtCodigoBanco.Text = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[0].Rows[0]["nombanco"].ToString();
                txtNumCheque.Text = dt.Tables[0].Rows[0]["com_cheque"].ToString();
                txtNumCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
                txtClienteProveedor.Text = dt.Tables[0].Rows[0]["com_cliprov"].ToString();
                dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
                dtDetalle.Merge(dt.Tables[1]);
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();
                ViewState.Add("detalle", dtDetalle);
                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }
                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();
                txtConcepto.Text = txtConceptoCabecera.Text;
                lblNumReteComp.Text = "";
                cmdImprimir.Visible = true;
                // cmdImprimir0.Visible = true;
                cmdImpCheq.Visible = true;

                if (dt.Tables[0].Rows[0]["retencion"].ToString().Equals("1"))
                {
                    cmdVerRetencion.Visible = true;
                    lblNumReteComp.Visible = true;
                    lblNumReteComp.Text = "Tiene " + dt.Tables[0].Rows[0]["numretencion"].ToString() + " Reten";
                }
                else
                {
                    cmdVerRetencion.Visible = false;
                    lblNumReteComp.Visible = false;
                }

            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS COMPROBANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS COMPROBANTES");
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
    
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS COMPROBANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS COMPROBANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarDatos()
    {
        try
        {
            //txtNumComprobantes.Text = "CC000000001";
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                                    DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                                    ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    lblCodSucursal.Text, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, txtNumComprobantes.Text, "-1","-1", out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
                cmbMoneda_SelectedIndexChanged(null, null);
                cmbTipoDoc.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
                cmbTipoDoc_SelectedIndexChanged(null, null);
                lblNumComprobante.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
                //txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString());
                txtFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).ToString("dd/MM/yyyy");
                cmdAgregar.Visible = true;
                cmdGrabar.Visible = true;
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("M"))
                {
                    lblEstado.Text = "MAYORIZADO";
                    cmdAgregar.Visible = false;
                    cmdGrabar.Visible = false;
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("A"))
                {
                    lblEstado.Text = "ANULADO";
                    cmdAgregar.Visible = false;
                    cmdGrabar.Visible = false;
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("P"))
                    lblEstado.Text = "PENDIENTE";
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("I"))
                    lblEstado.Text = "INCOMPLETO";
                txtConceptoCabecera.Text = dt.Tables[0].Rows[0]["com_concepto"].ToString();
                txtFuente.Text = dt.Tables[0].Rows[0]["com_fuente"].ToString();
                txtCodigoContabilizado.Text = dt.Tables[0].Rows[0]["com_contabilizado"].ToString();
                txtNombreContabilizado.Text = dt.Tables[0].Rows[0]["nomcontabilizado"].ToString();
                cmbRevisado.SelectedValue = dt.Tables[0].Rows[0]["com_revisado"].ToString();
                cmbRevisado_SelectedIndexChanged(null, null);
                txtBeneficiarioDeudor.Text = dt.Tables[0].Rows[0]["com_beneficiario"].ToString();
                txtNumFactura.Text = dt.Tables[0].Rows[0]["com_factura"].ToString();
                txtCodigoBanco.Text = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[0].Rows[0]["nombanco"].ToString();
                txtNumCheque.Text = dt.Tables[0].Rows[0]["com_cheque"].ToString();
                txtNumCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
                txtClienteProveedor.Text = dt.Tables[0].Rows[0]["com_cliprov"].ToString();
                dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
                dtDetalle.Merge(dt.Tables[1]);
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();
                ViewState.Add("detalle", dtDetalle);
                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }
                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();
                txtConcepto.Text = txtConceptoCabecera.Text;
                lblNumReteComp.Text = "";
                cmdImprimir.Visible = true;
                // cmdImprimir0.Visible = true;
                cmdImpCheq.Visible = true;

                if (dt.Tables[0].Rows[0]["retencion"].ToString().Equals("1"))
                {
                    cmdVerRetencion.Visible = true;
                    lblNumReteComp.Visible = true;
                    lblNumReteComp.Text = "Tiene " + dt.Tables[0].Rows[0]["numretencion"].ToString() + " Reten";
                }
                else
                {
                    cmdVerRetencion.Visible = false;
                    lblNumReteComp.Visible = false;
                }

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS COMPROBANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS COMPROBANTES");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS COMPROBANTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS COMPROBANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, "", "", out sError);
        cmbTipoDoc.DataValueField = "tip_doc_codigo";
        cmbTipoDoc.DataTextField = "tip_doc_descripcion";
        cmbTipoDoc.DataSource = dt.Tables[0];
        cmbTipoDoc.DataBind();
        ViewState.Add("tipodocumentos", dt.Tables[0]);
        cmbTipoDoc_SelectedIndexChanged(null, null);
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            OKMessageBox1.ShowMessage("No Existe la Moneda");
        }
    }
    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue.ToString();
        DataRow dr = ((DataTable)ViewState["tipodocumentos"]).Rows[cmbTipoDoc.SelectedIndex];
        if (dr["tip_con_codigo"].ToString().Equals("1") || dr["tip_con_codigo"].ToString().Equals("2"))
        {
            Panel1.Visible = true;
            Panel2.Visible = false;
            Panel3.Visible = true;
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        txtMoneda.Text, txtTipoDoc.Text, "", out sError);
            try
            {
                txtCodigoBanco.Text = dt.Tables[1].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[1].Rows[0]["banco"].ToString();
                txtNumCuenta.Text = dt.Tables[1].Rows[0]["cue_numero"].ToString();
            }
            catch
            {
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
            }
            if (dr["tip_con_codigo"].ToString().Equals("1"))
                lblBeneficiarioDeudor.Text = "Beneficiario";
            else
                if (dr["tip_con_codigo"].ToString().Equals("2"))
                lblBeneficiarioDeudor.Text = "Deudor";
        }
        else
        {
            if (dr["tip_con_codigo"].ToString().Equals("4") || dr["tip_con_codigo"].ToString().Equals("5"))
            {
                Panel1.Visible = false;
                Panel2.Visible = true;
                Panel3.Visible = false;
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
                if (dr["tip_con_codigo"].ToString().Equals("4"))
                    lblClienteProveedor.Text = "Cliente";
                else
                    if (dr["tip_con_codigo"].ToString().Equals("5"))
                    lblClienteProveedor.Text = "Proveedor";
            }
            else
            {
                Panel1.Visible = false;
                Panel2.Visible = false;
                Panel3.Visible = false;
                txtCodigoBanco.Text = "";
                txtNombreBanco.Text = "";
                txtNumCuenta.Text = "";
            }
        }
    }
    protected void txtTipoDoc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDoc.SelectedValue = txtTipoDoc.Text;
        }
        catch
        {
            OKMessageBox1.ShowMessage("No Existe la Tipo Documento");
        }
    }
    protected void cmbRevisado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoRevisado.Text = cmbRevisado.SelectedValue.ToString();
        lblMensajeRevisado.Text = "";
    }
    protected void txtCodigoRevisado_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbRevisado.SelectedValue = txtCodigoRevisado.Text;
            lblMensajeRevisado.Text = "";
            cmbRevisado_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeRevisado.Text = "No Existe la Moneda";
        }
    }
    protected void cmbTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodigoTipoCuenta.Text = cmbTipoCuenta.SelectedValue;
        if (cmbTipoCuenta.SelectedValue.ToString().Equals("1"))
        {
            Panel5.Visible = true;
            Panel4.Visible = false;
            optDC.SelectedValue = "C";
            optDC.Enabled = false;
            lblOpciones.Visible = true;
            chkR.Visible = true;
            chkR_CheckedChanged(null, null);
        }
        else
        {
            if (cmbTipoCuenta.SelectedValue.ToString().Equals("2"))
            {
                Panel5.Visible = false;
                Panel4.Visible = true;
                optDC.SelectedValue = "D";
                optDC.Enabled = false;
                lblOpciones.Visible = true;
                chkR.Visible = true;
                chkR_CheckedChanged(null, null);
            }
            else
            {
                Panel5.Visible = false;
                Panel4.Visible = false;
                lblOpciones.Visible = false;
                optDC.Enabled = true;
                chkR.Visible = false;
            }
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (txtNumCuentaPlan.Text.Trim().Length > 0 && lblNomCuentaPlan.Text.Trim().Length > 0 && txtValor.Text.Trim().Length > 0)
        {
            Decimal dValor;
            try
            {
                dValor = Convert.ToDecimal(txtValor.Text);
            }
            catch
            {
                OKMessageBox1.ShowMessage("Ingrese Solo Valores Numericos");
                return;
            }
            if (lblTipoCuentaPlan.Text.Equals("M"))
            {
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                string sCom = "", sDG = "", sDI = "", sR = "";
                if (cmbTipoCuenta.SelectedValue.ToString().Equals("1"))
                {
                    sR = chkR.Checked ? "S" : "N";
                    sCom = "";
                    sDG = "";
                    sDI = "S";
                }
                if (cmbTipoCuenta.SelectedValue.ToString().Equals("2"))
                {
                    sR = chkR.Checked ? "S" : "N";
                    sCom = chkC.Checked ? "S" : "N";
                    sDG = chkDG.Checked ? "S" : "N";
                    sDI = "";
                }
                if (cmbTipoCuenta.SelectedValue.ToString().Equals("3"))
                {
                    sR = "";
                    sCom = "";
                    sDG = "";
                    sDI = "";
                }
                dtDetalle.Rows.Add(sR, cmbTipoCuenta.SelectedValue.ToString(), cmbTipoCuenta.SelectedItem.Text,
                                    txtNumCuentaPlan.Text, lblNomCuentaPlan.Text, txtConcepto.Text, optDC.SelectedValue, dValor,
                                    sCom, sDG, sDI);

                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }

                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();

                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                chkR.Checked = false;
                cmbTipoCuenta.SelectedValue = "3";
                cmbTipoCuenta_SelectedIndexChanged(null, null);
                txtNumCuentaPlan.Text = "";
                lblNomCuentaPlan.Text = "";
                txtConcepto.Text = txtConceptoCabecera.Text;
                txtValor.Text = "";
                optDC.SelectedIndex = 0;
                chkC.Checked = false;
                chkDG.Checked = false;
                if (dD == dC)
                    lblEstado.Text = "PENDIENTE";
                else
                    lblEstado.Text = "INCOMPLETO";
            }
            else
                OKMessageBox1.ShowMessage("Solo Cuentas de Movimiento");
        }
        else
            OKMessageBox1.ShowMessage("Verificar Datos Mal Ingresados");
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, txtMoneda.Text, lblCodigoTipoCuenta.Text,
                                                                                               txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            lblTipoCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (lblTipoCuentaPlan.Text.Equals("G"))
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");
        }
        catch
        {
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }
    protected void txtConceptoCabecera_TextChanged(object sender, EventArgs e)
    {
        txtConcepto.Text = txtConceptoCabecera.Text;
        txtFuente.Focus();
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("Desea Hacer un Nuevo Comprobante Sobre este Comprobante", "Comprobantes");
    }
    void nuevoNo()
    {
        dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
        ViewState.Add("detalle", dtDetalle);
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();

        Panel1.Visible = false;
        Panel2.Visible = false;
        Panel3.Visible = false;
        cmbTipoDoc.SelectedIndex = 0;
        cmbTipoDoc_SelectedIndexChanged(null, null);

        lblNumComprobante.Text = "NEW";
        //txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;
        lblEstado.Text = "";
        txtConceptoCabecera.Text = "";
        txtFuente.Text = "";

        chkR.Checked = false;
        cmbTipoCuenta.SelectedValue = "3";
        cmbTipoCuenta_SelectedIndexChanged(null, null);
        txtNumCuentaPlan.Text = "";
        lblNomCuentaPlan.Text = "";
        txtConcepto.Text = "";
        txtValor.Text = "";
        txtBeneficiarioDeudor.Text = "";
        txtNumFactura.Text = "";
        txtClienteProveedor.Text = "";
        txtNumCheque.Text = "";
        txtNumTransferencia.Text = "";
        txtCodigoContabilizado.Text = ((objUsario)Session["usuarios"]).SCodigoUser;
        txtNombreContabilizado.Text = ((objUsario)Session["usuarios"]).SNomApe;
        cmbRevisado.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
        cmbRevisado_SelectedIndexChanged(null, null);
        txtDebito.Text = "0";
        txtCredito.Text = "0";
        txtDiferencia.Text = "0";
        txtComprometivo.Text = "0";
        txtDevengadoG.Text = "0";
        txtDevengadoI.Text = "0";
        cmdAgregar.Visible = true;
        cmdGrabar.Visible = true;
        lblNumReteComp.Text = "";
        cmdVerRetencion.Visible = false;
        lblNumReteComp.Visible = false;
        cmdImprimir.Visible = false;
        //   cmdImprimir0.Visible = false;
        cmdImpCheq.Visible = false;
    }
    void nuevoSi()
    {
        lblNumComprobante.Text = "NEW";
        //txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;

        chkR.Checked = false;
        cmbTipoCuenta.SelectedValue = "3";
        cmbTipoCuenta_SelectedIndexChanged(null, null);
        txtNumCuentaPlan.Text = "";
        lblNomCuentaPlan.Text = "";
        txtConcepto.Text = "";
        txtValor.Text = "";
        txtCodigoContabilizado.Text = ((objUsario)Session["usuarios"]).SCodigoUser;
        txtNombreContabilizado.Text = ((objUsario)Session["usuarios"]).SNomApe;
        cmbRevisado.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
        cmbRevisado_SelectedIndexChanged(null, null);
        cmdAgregar.Visible = true;
        cmdGrabar.Visible = true;
        lblNumReteComp.Text = "";
        cmdVerRetencion.Visible = false;
        lblNumReteComp.Visible = false;
        cmdImprimir.Visible = false;
        // cmdImprimir0.Visible = false;
        cmdImpCheq.Visible = false;
        if (lblEstado.Text.Equals("MAYORIZADO"))
            lblEstado.Text = "PENDIENTE";
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        try
        {
            if (((DataTable)ViewState["detalle"]).Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No Tiene Movimientos para el Comprobante");
                return;
            }
            if (lblEstado.Text.Equals("MAYORIZADO"))
            {
                OKMessageBox1.ShowMessage("El Comprobante ya esta Mayoizado");
                return;
            }

            if (((objUsario)Session["usuarios"]).SCodSuc != ddlSucursalComprobante.SelectedValue)
            {
                OKMessageBox1.ShowMessage("La sucursal del comprobante es diferente a la sucursal activa, por favor actualice la pagina e ingrese con la sucursal correcta.<br>" +
                                          "Sucursal Activa: " + ((objUsario)Session["usuarios"]).SCodSuc + " " + ((objUsario)Session["usuarios"]).SNomSuc + "<br>" +
                                          "Sucursal Comprobante: " + ddlSucursalComprobante.SelectedValue + " " + ddlSucursalComprobante.SelectedItem);
                return;
            }

            /*DataSet dt = (new clsParametros((objGeneral)Session["servidor"])).CargarDatosCierreANMEParametros(((objUsario)Session["usuarios"]).SCodigoPer,
                                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            DateTime sFecha;
            if (txtFecha.Text.Trim().Length == 0)
                sFecha = System.DateTime.Today;
            else
            {
                txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
                sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
            }
            if (dt.Tables[0].Rows.Count > 0)
            {
                if (sFecha.Year <= Convert.ToInt32(dt.Tables[0].Rows[0]["ano"].ToString()) && sFecha.Month <= Convert.ToInt32(dt.Tables[0].Rows[0]["mes"].ToString()))
                {
                    OKMessageBox1.ShowMessage("No se Puede generar el comprobante. Periodo cerrado. " + (new clsComun()).DevolverMes(sFecha.Month) + " Del Año " + sFecha.Year.ToString());
                    return;
                }
            }*/

            if (lblEstado.Text.Equals("PENDIENTE"))
            {
                SINOMessageBox1.ShowMessage("Desea Mayorizar la Transaccion", "Contable");
            }
            else
            {
                GrabarDatosComprobantes();
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CIERRE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void GrabarDatosComprobantes()
    {
        string sPV_Error = "";

        if (txtFecha.Text.Trim().Length == 0)
            txtFecha.Text = DateTime.Today.ToString();

        /*txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
        DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;*/

        DateTime sFecha = Convert.ToDateTime(txtFecha.Text);

        string sCodBan = "-1";
        if (Panel3.Visible)
            sCodBan = txtCodigoBanco.Text;
        else
            sCodBan = "-1";
        string sEstado = "";
        if (lblEstado.Text.Equals("PENDIENTE"))
            sEstado = "P";
        if (lblEstado.Text.Equals("INCOMPLETO"))
            sEstado = "I";
        if (lblEstado.Text.Equals("MAYORIZADO"))
            sEstado = "M";
        if (lblEstado.Text.Equals("ANULADO"))
            sEstado = "A";
        string sNum, sMensaje, snRet;
        if ((new clsComprobantes((objGeneral)Session["servidor"])).GuardaComprobantesNormales(((objUsario)Session["usuarios"]).SCodigoUser, txtTipoDoc.Text, txtMoneda.Text, lblNumComprobante.Text, txtConceptoCabecera.Text,
                                                                                txtFuente.Text, txtCodigoContabilizado.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtBeneficiarioDeudor.Text,
                                                                                txtNumFactura.Text, sCodBan, txtNumCheque.Text, txtNumCuenta.Text, txtClienteProveedor.Text,
                                                                                txtNumTransferencia.Text, sFecha.ToString(clsVariables.SFormatoFecha), sEstado,
                                                                                ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, "GRABAR",
                                                                                (DataTable)ViewState["detalle"], lblNumeroFactura.Text, lblCodigoProveedor.Text, chkGastoNoDeducible.Checked == true ? "S" : "N", ((objUsario)Session["usuarios"]).SNombreMaquina, 
                                                                                out sNum, out sMensaje, out snRet, out sPV_Error, out sError))
        {
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: GUARDAR");
                return;
            }

            if (sPV_Error.Length == 0)
            {
                lblNumComprobante.Text = sNum;
                OKMessageBox1.ShowMessage(sMensaje);
                lblNumReteComp.Text = "";
                cmdImprimir.Visible = true;
                //cmdImprimir0.Visible = true;
                cmdImpCheq.Visible = true;
                if (snRet.Equals("1"))
                {
                    SINOMessageBox2.ShowMessage("Desea Realizar la Retencion", "Contable");
                    cmdVerRetencion.Visible = true;
                    lblNumReteComp.Visible = true;
                }
                else
                {
                    cmdVerRetencion.Visible = false;
                    lblNumReteComp.Visible = false;
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR COMPROBANTES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR COMPROBANTES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR COMPROBANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR COMPROBANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Show();
    }
    protected void cmdCargarComprobantes_Click(object sender, EventArgs e)
    {
        try
        {
            string[] IDTransaIP = new string[2];
            string sIdentificador = "";

            char[] delimiterChars = { ':' };
            string[] words = txtNumComprobantes.Text.ToString().Split(delimiterChars);

            txtNumComprobantes.Text = words[0];

            //txtNumComprobantes.Text = "CC000000001";
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                                    DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                                    ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, txtNumComprobantes.Text, "-1", "-1",out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
                cmbMoneda_SelectedIndexChanged(null, null);
                cmbTipoDoc.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
                cmbTipoDoc_SelectedIndexChanged(null, null);
                lblNumComprobante.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
                //txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString());
                txtFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).ToString("dd/MM/yyyy");
                cmdAgregar.Visible = true;
                cmdGrabar.Visible = true;
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("M"))
                {
                    lblEstado.Text = "MAYORIZADO";
                    cmdAgregar.Visible = false;
                    cmdGrabar.Visible = false;
                }
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("A"))
                {
                    lblEstado.Text = "ANULADO";
                    cmdAgregar.Visible = false;
                    cmdGrabar.Visible = false;
                }

                #region MEJORA MODULO COMPRAS
                if (dt.Tables[0].Rows[0]["gasto_no_deducible"].ToString() == "S")
                    chkGastoNoDeducible.Checked = true;
                else
                    chkGastoNoDeducible.Checked = false;
                #endregion

                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("P"))
                    lblEstado.Text = "PENDIENTE";
                if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("I"))
                    lblEstado.Text = "INCOMPLETO";
                txtConceptoCabecera.Text = dt.Tables[0].Rows[0]["com_concepto"].ToString();
                txtFuente.Text = dt.Tables[0].Rows[0]["com_fuente"].ToString();
                txtCodigoContabilizado.Text = dt.Tables[0].Rows[0]["com_contabilizado"].ToString();
                txtNombreContabilizado.Text = dt.Tables[0].Rows[0]["nomcontabilizado"].ToString();
                cmbRevisado.SelectedValue = dt.Tables[0].Rows[0]["com_revisado"].ToString();
                cmbRevisado_SelectedIndexChanged(null, null);
                txtBeneficiarioDeudor.Text = dt.Tables[0].Rows[0]["com_beneficiario"].ToString();
                txtNumFactura.Text = dt.Tables[0].Rows[0]["com_factura"].ToString();
                txtCodigoBanco.Text = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
                txtNombreBanco.Text = dt.Tables[0].Rows[0]["nombanco"].ToString();
                txtNumCheque.Text = dt.Tables[0].Rows[0]["com_cheque"].ToString();
                txtNumCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
                txtClienteProveedor.Text = dt.Tables[0].Rows[0]["com_cliprov"].ToString();

                txtNumTransferencia.Text = dt.Tables[0].Rows[0]["com_notran"].ToString();

                dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
                dtDetalle.Merge(dt.Tables[1], true, MissingSchemaAction.Ignore);
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();
                ViewState.Add("detalle", dtDetalle);
                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }
                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();
                txtConcepto.Text = txtConceptoCabecera.Text;
                lblNumReteComp.Text = "";
                cmdImprimir.Visible = true;
                // cmdImprimir0.Visible = true;
                cmdImpCheq.Visible = true;

                if (dt.Tables[0].Rows[0]["retencion"].ToString().Equals("1"))
                {
                    cmdVerRetencion.Visible = true;
                    lblNumReteComp.Visible = true;
                    lblNumReteComp.Text = "Tiene " + dt.Tables[0].Rows[0]["numretencion"].ToString() + " Reten";
                }
                else
                {
                    cmdVerRetencion.Visible = false;
                    lblNumReteComp.Visible = false;
                }

            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN COMPROBANTES");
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
      
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN COMPROBANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDetalle_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowNum = e.RowIndex;
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        dtDetalle.Rows.RemoveAt(rowNum);
        ViewState["detalle"] = dtDetalle;
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();
        decimal dD = 0, dC = 0;
        decimal dCom = 0, dDG = 0, dDI = 0;
        for (int i = 0; i < dtDetalle.Rows.Count; i++)
        {
            if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
            {
                if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                    dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                else
                    dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            }

            if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        }
        txtDebito.Text = dD.ToString();
        txtCredito.Text = dC.ToString();
        txtDiferencia.Text = (dD - dC).ToString();
        txtComprometivo.Text = dCom.ToString();
        txtDevengadoG.Text = dDG.ToString();
        txtDevengadoI.Text = dDI.ToString();
        if (dD == dC)
            lblEstado.Text = "PENDIENTE";
        else
            lblEstado.Text = "INCOMPLETO";
        if (dtDetalle.Rows.Count == 0)
            lblEstado.Text = "";
    }
    protected void grdDetalle_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalle.EditIndex = e.NewEditIndex;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalle.EditIndex = -1;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
    }
    protected void grdDetalle_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        string sTipoCuenta = ((Label)grdDetalle.Rows[e.RowIndex].FindControl("lblCodTipCuenta")).Text;
        if (!sTipoCuenta.Equals("3"))
            dtDetalle.Rows[e.RowIndex]["R"] = ((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkR")).Checked ? "S" : "N";
        dtDetalle.Rows[e.RowIndex]["concepto"] = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtConcepto")).Text;
        if (sTipoCuenta.Equals("3"))
            dtDetalle.Rows[e.RowIndex]["dc"] = ((RadioButtonList)grdDetalle.Rows[e.RowIndex].FindControl("optDC")).SelectedValue;
        if (sTipoCuenta.Equals("1"))
            if (((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkR")).Checked)
                dtDetalle.Rows[e.RowIndex]["dc"] = "D";
            else
                dtDetalle.Rows[e.RowIndex]["dc"] = "C";
        if (sTipoCuenta.Equals("2"))
            if (((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkR")).Checked)
                dtDetalle.Rows[e.RowIndex]["dc"] = "C";
            else
                dtDetalle.Rows[e.RowIndex]["dc"] = "D";

        dtDetalle.Rows[e.RowIndex]["valor"] = ((TextBox)grdDetalle.Rows[e.RowIndex].FindControl("txtValor")).Text;
        if (sTipoCuenta.Equals("2"))
        {
            dtDetalle.Rows[e.RowIndex]["c"] = ((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkc")).Checked ? "S" : "N";
            dtDetalle.Rows[e.RowIndex]["dg"] = ((CheckBox)grdDetalle.Rows[e.RowIndex].FindControl("chkdg")).Checked ? "S" : "N";
        }
        ViewState["detalle"] = dtDetalle;
        grdDetalle.EditIndex = -1;
        grdDetalle.DataSource = (DataTable)ViewState["detalle"];
        grdDetalle.DataBind();
        decimal dD = 0, dC = 0;
        decimal dCom = 0, dDG = 0, dDI = 0;
        for (int i = 0; i < dtDetalle.Rows.Count; i++)
        {
            if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
            {
                if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                    dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                else
                    dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            }
            if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
            if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        }
        txtDebito.Text = dD.ToString();
        txtCredito.Text = dC.ToString();
        txtDiferencia.Text = (dD - dC).ToString();
        txtComprometivo.Text = dCom.ToString();
        txtDevengadoG.Text = dDG.ToString();
        txtDevengadoI.Text = dDI.ToString();
        if (dD == dC)
            lblEstado.Text = "PENDIENTE";
        else
            lblEstado.Text = "INCOMPLETO";
        if (dtDetalle.Rows.Count == 0)
            lblEstado.Text = "";
    }
    protected void cmdVerRetencion_Click(object sender, EventArgs e)
    {
        string sEstado = "";
        if (lblEstado.Text.Equals("PENDIENTE"))
            sEstado = "P";
        if (lblEstado.Text.Equals("INCOMPLETO"))
            sEstado = "I";
        if (lblEstado.Text.Equals("MAYORIZADO"))
            sEstado = "M";
        if (lblEstado.Text.Equals("ANULADO"))
            sEstado = "A";

        Iframe2.Attributes["src"] = "crearretencionforma1.aspx?numcomprobante=" + lblNumComprobante.Text + "&codigomoneda=" + txtMoneda.Text + "&estado=" + sEstado;
        ModalPopupExtender3.Show();
    }
    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        Iframe3.Attributes["src"] = "printpdfemergente.aspx?pagina=printpdfcomprobantes.aspx&hoja=V&parametros={moneda=" + txtMoneda.Text + "^numcomprobante=" + lblNumComprobante.Text + "}";
        ModalPopupExtender4.Show();
    }
    protected void chkR_CheckedChanged(object sender, EventArgs e)
    {
        if (cmbTipoCuenta.SelectedValue.ToString().Equals("1"))
            if (chkR.Checked)
                optDC.SelectedValue = "D";
            else
                optDC.SelectedValue = "C";
        else
            if (cmbTipoCuenta.SelectedValue.ToString().Equals("2"))
            if (chkR.Checked)
                optDC.SelectedValue = "C";
            else
                optDC.SelectedValue = "D";
    }
    protected void cmdImprimir1_Click(object sender, EventArgs e)
    {
        cargarpdfcomprobantes();
    }
    void cargarpdfcomprobantes()
    {
        iTextSharp.text.Document doc = null;
        try
        {
            // Initialize the PDF document
            doc = new Document();
            string ruta = Server.MapPath("~/pdf/rpMiRpt_comprobantes" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");
            iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(ruta, System.IO.FileMode.Create));

            // Set the margins and page size
            this.SetStandardPageSize(doc);

            // Add metadata to the document.  This information is visible when viewing the 
            // document properities within Adobe Reader.
            doc.AddTitle("Comprobantes");
            doc.AddHeader("title", "Comprobantes");
            doc.AddHeader("author", "Juan Barrera");
            doc.AddCreator("J.Barrera");
            doc.AddKeywords("paper airplanes");
            doc.AddHeader("subject", "paper airplanes");

            //// Add Xmp metadata to the document.
            //this.CreateXmpMetadata(writer);

            //// Open the document for writing content
            doc.Open();

            //// Add pages to the document
            this.AddPageWithBasicFormatting(doc);
            //this.AddPageWithInternalLinks(doc);
            //this.AddPageWithBulletList(doc);

            //// Add a page with an image to the document.  The page will be sized to match the image size.
            //this.AddPageWithImage(doc, System.IO.Directory.GetCurrentDirectory() + "\\FinalGraph.jpg");

            //// Add a final page
            //this.SetStandardPageSize(doc);  // Reset the margins and page size
            //this.AddPageWithExternalLinks(doc);

            // Add page labels to the document
            iTextSharp.text.pdf.PdfPageLabels pdfPageLabels = new iTextSharp.text.pdf.PdfPageLabels();
            pdfPageLabels.AddPageLabel(1, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Basic Formatting");
            pdfPageLabels.AddPageLabel(2, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Internal Links");
            pdfPageLabels.AddPageLabel(3, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Bullet List");
            pdfPageLabels.AddPageLabel(4, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "Image");
            pdfPageLabels.AddPageLabel(5, iTextSharp.text.pdf.PdfPageLabels.EMPTY, "External Links");
            writer.PageLabels = pdfPageLabels;
        }
        catch (iTextSharp.text.DocumentException dex)
        {
            // Handle iTextSharp errors
        }
        finally
        {
            // Clean up
            doc.Close();
            doc = null;
            string path = Server.MapPath("~/pdf/rpMiRpt_comprobantes" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
    }
    private void AddPageWithBasicFormatting(iTextSharp.text.Document doc)
    {
        iTextSharp.text.Font _largeFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 14, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
        iTextSharp.text.Font _standardFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
        iTextSharp.text.Font _smallFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
        iTextSharp.text.Font _smallFont1 = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.COURIER, 10, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                                    sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).
                        CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                        DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                        ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, lblNumComprobante.Text, "-1","-1", out sError);

        DataSet dtTD = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, "", "", out sError);
        string sComp = "";
        for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
            if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
            {
                sComp = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                break;
            }
        sComp += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();
        string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " De " +
                        (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " De " +
                        Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

        decimal dH = 0, dD = 0;

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("Codigo");
        dtt.Columns.Add("Cuenta");
        dtt.Columns.Add("Debe");
        dtt.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), dt.Tables[1].Rows[i]["valor"].ToString(), "");
                    dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
                else
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), "", dt.Tables[1].Rows[i]["valor"].ToString());
                    dH += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
        }
        string sLec = "";
        try
        {
            string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
            sLec = Numalet.ToString(dH.ToString());
        }
        catch (Exception ex)
        {
            sLec = ex.Message;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _largeFont, new Chunk(dtDatos.Tables[0].Rows[0]["empresa"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _largeFont, new Chunk(sComp));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _largeFont, new Chunk(dtDatos.Tables[0].Rows[0]["agencia"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("\n\n"));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_RIGHT, _smallFont, new Chunk(sFec));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("BENEFIC: \t" + dt.Tables[0].Rows[0]["com_beneficiario"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("LA SUMA DE: \t" + sLec));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("Concepto: \t" + dt.Tables[0].Rows[0]["com_concepto"].ToString()));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk("D. Fuente: \t" + dt.Tables[0].Rows[0]["com_fuente"].ToString()));
        string sTe = "Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "Nro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk(sTe));

        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("AFECTACION CONTABLE"));

        var PdfTable = new PdfPTable(4);


        PdfTable.HorizontalAlignment = 0;
        PdfTable.SpacingBefore = 10;
        PdfTable.SpacingAfter = 10;
        PdfTable.DefaultCell.BorderWidth = 1;
        PdfTable.DefaultCell.Padding = 3;
        PdfTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
        PdfTable.SetWidths(new int[] { 1, 4, 1, 1 });

        PdfPCell PdfPCell = new PdfPCell();
        PdfPCell.BorderColorLeft = new BaseColor(255, 255, 0, 0);
        PdfPCell.BorderColorRight = new iTextSharp.text.BaseColor(255, 255, 0, 0);


        //relative col widths in proportions - 1/3 and 2/3
        //float[] widths = new float[] { 100f, 400f, 100f, 100f };
        //PdfTable.SetWidths(widths);
        PdfTable.WidthPercentage = 100;

        PdfPCell = new PdfPCell(new Phrase(new Chunk("Código", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("Descripción", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("DEBE", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("HABER", _smallFont1)));
        PdfTable.AddCell(PdfPCell);


        for (int i = 0; i < dtt.Rows.Count; i++)
        {

            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Codigo"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);
            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Cuenta"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);
            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Debe"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);
            PdfPCell = new PdfPCell(new Phrase(new Chunk(dtt.Rows[i]["Haber"].ToString(), _smallFont1)));
            PdfTable.AddCell(PdfPCell);

        }
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);
        PdfPCell = new PdfPCell(new Phrase(new Chunk("", _smallFont1)));
        PdfTable.AddCell(PdfPCell);

        doc.Add(PdfTable);

        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("\n\n"));

        DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
        string sEla = "";
        for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
            if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
            {
                sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                break;
            }


        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("\n\n"));

        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk(" _________________   _________________   _________________    _________________ "));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_CENTER, _standardFont, new Chunk("  ELABORADO            REVISADO             GERENTE             BENEFICIARIO  "));
        this.AddParagraph(doc, iTextSharp.text.Element.ALIGN_LEFT, _standardFont, new Chunk(sEla + "" + dt.Tables[0].Rows[0]["com_beneficiario"].ToString()));
        string ruta = Server.MapPath("~/pdf/rpMiRpt_comprobantes" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf");
        //Iframe3.Attributes["src"] = "printpdfarchivo.aspx?pagina=" + ruta;
        //ModalPopupExtender4.Show();
    }
    private void SetStandardPageSize(iTextSharp.text.Document doc)
    {
        // Set margins and page size for the document
        doc.SetMargins(40, 40, 10, 10);
        // There are a huge number of possible page sizes, including such sizes as
        // EXECUTIVE, POSTCARD, LEDGER, LEGAL, LETTER_LANDSCAPE, and NOTE
        doc.SetPageSize(new iTextSharp.text.Rectangle(iTextSharp.text.PageSize.A4));
    }
    private void AddParagraph(Document doc, int alignment, iTextSharp.text.Font font, iTextSharp.text.IElement content)
    {
        Paragraph paragraph = new Paragraph();
        paragraph.SetLeading(0f, 1.2f);
        paragraph.Alignment = alignment;
        paragraph.Font = font;
        paragraph.Add(content);
        doc.Add(paragraph);
    }
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
            string txtFilePath = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }
    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }
    private void agregarTextoFile(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fic = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }
    private void agregarTexto(List<string> L)
    {
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    protected void cmdImpCheq_Click(object sender, EventArgs e)
    {
        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                           sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                       ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).
                        CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                        DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                        ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, lblNumComprobante.Text, "-1", "-1", out sError);

        DataSet dtTD = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, "", "", out sError);
        string sComp = "";
        for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
            if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
            {
                sComp = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                break;
            }
        sComp += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();

        string sFec = DateTime.Today.Year.ToString() + "/"
            + DateTime.Today.Month.ToString().Trim().PadLeft(2, '0')
              + "/" + DateTime.Today.Day.ToString().Trim().PadLeft(2, '0');


        //string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " de " +
        //                (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " del " +
        //                Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

        decimal dH = 0, dD = 0;

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("Codigo");
        dtt.Columns.Add("Cuenta");
        dtt.Columns.Add("Debe");
        dtt.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            int largo_cuenta = 0;
            largo_cuenta = dtTD.Tables[0].Rows[0]["tip_doc_cueparasum"].ToString().Trim().Length;
            if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["numerocuentaplan"].ToString().Substring(0, largo_cuenta).Equals(dtTD.Tables[0].Rows[0]["tip_doc_cueparasum"].ToString()) && dt.Tables[1].Rows[i]["dc"].ToString().Equals("C"))
                    if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                    {
                        dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), dt.Tables[1].Rows[i]["valor"].ToString(), " ");
                        dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                    }
                    else
                    {
                        dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), " ", dt.Tables[1].Rows[i]["valor"].ToString());
                        dH += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                    }
        }
        if (dH > 0)
        {
            string sLec = "";
            string sTo = "";
            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            sLec += " " + sTo;
            List<string> L = new List<string>();
            string s;
            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = " ";
            L.Add(s);

            //s += sBene.Length > 54 ? sBene.Substring(0, 58).PadRight(60) + ESC + "0x42" : "              " + sBene.PadRight(54) + ESC + "0x42";
            //s += "            " + dH.ToString("###,###.00"); 

            s += dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Length > 54 ? dt.Tables[0].Rows[0]["com_beneficiario"].ToString().Substring(0, 54).PadRight(54) + ESC + "0x42" : "            " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString().PadRight(54) + ESC + "0x42";
            s += "                 " + dH.ToString("###,###.00");
            L.Add(s);



            s = "            " + (sLec);//cantidad en letras
            L.Add(s);

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("   CUENCA, " + sFec.ToUpper());
            L.Add(s);


            //            s = "0x0C"; //para expulsar la hoja.
            //            L.Add(s);


            agregarTexto(L);
        }

    }
    protected void cmdImprimir0_Click(object sender, EventArgs e)
    {
        string sCodigoSucursal = "";
        decimal valor = 0;
        if (lblCodSucursal.Text.Length != 0)
            sCodigoSucursal = lblCodSucursal.Text;
        else
            sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;

        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                            sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSucursal,
                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).
                        CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                        DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                        ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSucursal,
                                                                ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, lblNumComprobante.Text, "-1", "-1", out sError);

        DataSet dtTD = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text, "", "", out sError);

        //DataSet dt2 = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosComprobantes("","", out sError);


        string sComp = "";
        string sTipoComp = "";

        for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
            if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
            {
                sComp = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                sTipoComp = dtTD.Tables[0].Rows[i]["tip_con_codigo"].ToString();
                break;
            }
        sComp += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();
        string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " De " +
                        (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " De " +
                        Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

        decimal dH = 0, dD = 0;

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("Codigo");
        dtt.Columns.Add("Cuenta");
        dtt.Columns.Add("Debe");
        dtt.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString()).ToString("###,###.00"), " ");
                    dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
                else
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), " ", Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString()).ToString("###,###.00"));
                    dH += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
                }
        }
        string sLec = "", sTo = "";
        try
        {
            //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
            Numalet let = new Numalet();
            let.MascaraSalidaDecimal = "00/100";
            let.ConvertirDecimales = false;
            let.Decimales = 0;
            let.ApocoparUnoParteEntera = true;
            sLec = let.ToCustomString(dH.ToString()).ToUpper();
            if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
            {
                sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                if (sTo.Length == 1)
                    sTo += "0/100";
                else
                    sTo += "/100";
            }
            else
                sTo = "00/100";
        }
        catch (Exception ex)
        {
            sLec = ex.Message;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        sLec += " " + sTo;

        //for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
        //    if (sTipoComp.Equals(dt2.Tables[0].Rows[0]["tip_con_codigo"].ToString()))
        //    {
        //        sTipoComp = dt2.Tables[0].Rows[i]["tip_con_codigo"].ToString();
        //        break;
        //    }

        string sConcepto = "";
        int Longitud = 110, aux = 2, aux1 = 0;

        if (cmbTipoDoc.SelectedValue == "1")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);
                    
                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");*/

            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 15 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);

            if (Convert.ToDecimal(txtDebito.Text) <= 999)
            {
                s = "    ________________________            ________________________            ________________________";
                L.Add(s);
                s = "        ELABORADO                            CONTADOR                             TESORERO";
                L.Add(s);
                DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                string sEla = "             ";
                for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                    if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                    {
                        sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                        break;
                    }
                s = " " + sEla;
                L.Add(s);
            }
            else
            {
                if (Convert.ToDecimal(txtDebito.Text) >= 1000 && Convert.ToDecimal(txtDebito.Text) <= 4999)
                {
                    s = "________________________         ________________________         ________________________";
                    L.Add(s);
                    s = "    ELABORADO                          CONTADOR                    DIRECTOR FINANCIERO";
                    L.Add(s);
                    DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                    string sEla = "             ";
                    for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                        if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                        {
                            sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                            break;
                        }
                    s = " " + sEla;
                    L.Add(s);
                }
                else
                {
                    s = "________________________         ________________________         ________________________";
                    L.Add(s);
                    s = "      ELABORADO                          CONTADOR                        GERENTE";
                    L.Add(s);
                    DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                    string sEla = "             ";
                    for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                        if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                        {
                            sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                            break;
                        }
                    s = "       " + sEla;
                    L.Add(s);
                }
            }

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);

        }

        if (cmbTipoDoc.SelectedValue == "15")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);

                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");*/
            
            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 15 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            if (Convert.ToDecimal(txtDebito.Text) <= 500000)
            {
                s = "        _______________________________          _______________________________          ";
                L.Add(s);
                s = "                ELABORADO                                  TESORERO                        ";
                L.Add(s);
            }
            else
            {
                s = "        _______________________________          _______________________________          _______________________________";
                L.Add(s);
                s = "                ELABORADO                                  TESORERO                           DIRECTOR FINANCIERO";
                L.Add(s);
            }
            DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            string sEla = "             ";
            for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                {
                    sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                    break;
                }
            s = "                   " + sEla;
            L.Add(s);

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);


        }

        if (cmbTipoDoc.SelectedValue == "16")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);
                    
                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);

                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");*/

            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 15 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            if (Convert.ToDecimal(txtDebito.Text) <= 999)
            {
                s = "    ________________________            ________________________            ________________________";
                L.Add(s);
                s = "        ELABORADO                            CONTADOR                             TESORERO";
                L.Add(s);
                DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                string sEla = "             ";
                for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                    if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                    {
                        sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                        break;
                    }
                s = " " + sEla;
                L.Add(s);
            }
            else
            {
                if (Convert.ToDecimal(txtDebito.Text) >= 1000 && Convert.ToDecimal(txtDebito.Text) <= 4999)
                {
                    s = "________________________         ________________________         ________________________";
                    L.Add(s);
                    s = "    ELABORADO                          CONTADOR                    DIRECTOR FINANCIERO";
                    L.Add(s);
                    DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                    string sEla = "             ";
                    for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                        if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                        {
                            sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                            break;
                        }
                    s = " " + sEla;
                    L.Add(s);
                }
                else
                {
                    s = "________________________         ________________________         ________________________";
                    L.Add(s);
                    s = "      ELABORADO                          CONTADOR                        GERENTE";
                    L.Add(s);
                    DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                    string sEla = "             ";
                    for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                        if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                        {
                            sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                            break;
                        }
                    s = "       " + sEla;
                    L.Add(s);
                }
            }

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);


        }


        if (cmbTipoDoc.SelectedValue == "17")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);

                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");*/
            
            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 15 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            //s = "                    _______________________________          _______________________________       ";
            //L.Add(s);
            //s = "                             ELABORADO                                    TESORERO";
            //L.Add(s);
            DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            string sEla = "             ";
            for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                {
                    sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                    break;
                }
            s = "                      " + sEla;
            L.Add(s);

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);
        }


        if (cmbTipoDoc.SelectedValue == "22")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);
                    
                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");*/
            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 15 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            //s = "                    _______________________________          _______________________________       ";
            //L.Add(s);
            //s = "                             ELABORADO                                TESORERO";
            //L.Add(s);
            DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            string sEla = "             ";
            for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                {
                    sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                    break;
                }
            s = "                     " + sEla;
            L.Add(s);

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);


        }

        if (cmbTipoDoc.SelectedValue == "31")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = ("  ");
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);
            s = ("  ");
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);
                    
                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);
            s = ("  ");*/

            s = ("  ");
            L.Add(s);
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 15 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);

            if (Convert.ToDecimal(txtDebito.Text) <= 999)
            {
                s = "    ________________________            ________________________            ________________________";
                L.Add(s);
                s = "        ELABORADO                            CONTADOR                             TESORERO";
                L.Add(s);
                DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                string sEla = "             ";
                for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                    if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                    {
                        sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                        break;
                    }
                s = "" + sEla;
                L.Add(s);
            }
            else
            {
                if (Convert.ToDecimal(txtDebito.Text) >= 1000 && Convert.ToDecimal(txtDebito.Text) <= 4999)
                {
                    s = "________________________       ________________________       ________________________";
                    L.Add(s);
                    s = "    ELABORADO                        CONTADOR                   DIRECTOR FINANCIERO";
                    L.Add(s);
                    DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                    string sEla = "             ";
                    for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                        if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                        {
                            sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                            break;
                        }
                    s = "" + sEla;
                    L.Add(s);
                }
                else
                {
                    s = "________________________         ________________________         ________________________";
                    L.Add(s);
                    s = "      ELABORADO                          CONTADOR                        GERENTE";
                    L.Add(s);
                    DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
                    CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
                    string sEla = "             ";
                    for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
                        if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
                        {
                            sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
                            break;
                        }
                    s = "           " + sEla;
                    L.Add(s);

                }
            }


            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);

        }


        if (cmbTipoDoc.SelectedValue == "5")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);


            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);

                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);*/
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 10 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);

            //s = "                                              __________________________________                                    ";
            //L.Add(s);
            //s = "                                                       ELABORADO POR                                                ";
            //L.Add(s);
            //DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
            //       CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            //string sEla = " ";
            //for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
            //    if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
            //    {
            //        sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
            //        break;
            //    }
            //s = "                                               " + sEla;
            //L.Add(s);
            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);

        }


        if (cmbTipoDoc.SelectedValue == "30")
        {
            valor = 1;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);


            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  FECHA: " + sFec);
            L.Add(s);
            s = ("  POR: " + dH.ToString("###,###.00"));
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);

                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);
                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
            L.Add(s);*/
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 10 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            //s = "                                              __________________________________                                    ";
            //L.Add(s);
            //s = "                                                       ELABORADO POR                                                ";
            //L.Add(s);
            //DataSet dt1 = (new clsAgencias((objGeneral)Session["servidor"])).
            //        CargarDatosUsuariosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            //string sEla = " ";
            //for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
            //    if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
            //    {
            //        sEla = dt1.Tables[1].Rows[i]["nombres"].ToString();
            //        break;
            //    }
            //s = "                                               " + sEla;
            //L.Add(s);
            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);

        }
        ///   ----===== hasta aqui

        if (valor == 0)
        {
            valor = 0;
            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation
            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);
            s = ESC + "0x6C"; //justificar texto
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
            L.Add(s);
            
            s = ("  " + sComp);
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["sucursal"].ToString());
            L.Add(s);

            s = ("  " + dtDatos.Tables[0].Rows[0]["agencia"].ToString());
            L.Add(s);
            s = ("  BENEFIC:    " + dt.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("FECHA: " + sFec);
            L.Add(s);
            s = ("  LA SUMA DE: " + sLec);
            L.Add(s);

            try
            {
                if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Length > Longitud)
                {
                    sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(0, Longitud);

                    s = ("  Concepto: " + sConcepto);
                    L.Add(s);

                    aux1 = Longitud;

                    for (int i = 0; i < aux; i++)
                    {
                        if (dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1).Length > Longitud)
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, Longitud);
                            s = ("  " + sConcepto);
                            L.Add(s);
                            
                            aux1 = aux1 + Longitud;
                            aux = 2;
                        }
                        else
                        {
                            sConcepto = dt.Tables[0].Rows[0]["com_concepto"].ToString().Substring(aux1, dt.Tables[0].Rows[0]["com_concepto"].ToString().Length - aux1);

                            s = ("  " + sConcepto);
                            L.Add(s);

                            break;
                        }
                    }
                }
                else
                {
                    s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                    L.Add(s);
                    s = ("  ");
                }
            }
            catch (Exception ex)
            {
                s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString() + "             ");
                L.Add(s);
            }

            /*s = ("  Concepto: " + dt.Tables[0].Rows[0]["com_concepto"].ToString());
            L.Add(s);*/
            s = ("  D. Fuente: " + dt.Tables[0].Rows[0]["com_fuente"].ToString());
            L.Add(s);
            string sTe = "  Banco: " + dt.Tables[0].Rows[0]["nombanco"].ToString() + "\t Nro Cta: " + dt.Tables[0].Rows[0]["cue_numero"].ToString() + "\tNro Cheque: " + dt.Tables[0].Rows[0]["com_cheque"].ToString();
            s = (sTe);
            L.Add(s);
            s = ("  \t\t\t\t        AFECTACION CONTABLE");
            L.Add(s);
            s = ("   __________________________________________________________________________________________________________________");
            L.Add(s);
            s = "  |  CODIGO            | DESCRIPCION                                                           |  DEBE    |   HABER  |";
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                s = "  |";
                s += dtt.Rows[i]["Codigo"].ToString().Length > (int)20 ? dtt.Rows[i]["Codigo"].ToString().PadRight(20) : dtt.Rows[i]["Codigo"].ToString().PadRight(20);
                s += "|";
                s += dtt.Rows[i]["Cuenta"].ToString().Length > (int)71 ? dtt.Rows[i]["Cuenta"].ToString().Substring(0, 71).PadRight(71) : dtt.Rows[i]["Cuenta"].ToString().PadRight(71);
                s += "|" + dtt.Rows[i]["Debe"].ToString().PadLeft(10) + "|" + dtt.Rows[i]["Haber"].ToString().PadLeft(10) + "|";
                L.Add(s);
            }
            for (int i = 0; i < 10 - dtt.Rows.Count; i++)
            {
                s = ("  |                    |                                                                       |          |          |");
                L.Add(s);
            }
            s = ("  |                    |    TOTALES==========================>                                 |" + dD.ToString("###,###.00").PadLeft(10) + "|" + dH.ToString("###,###.00").PadLeft(10) + "|");
            L.Add(s);
            s = ("  |____________________|_______________________________________________________________________|__________|__________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);
            s = "                          __________________________________                                         __________________________________                                    ";
            L.Add(s);
            s = "                                   CONTADOR                                                         GERENTE                                                ";
            L.Add(s);

            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);

        }
    }
    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }
    protected void btnRegresarCompra_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Compras/compras.aspx");
    }

    private void DescripcionCuenta(string sNumeroCuenta, out string sDescripcionCuenta, out string sMensajeError, out string sEtiqueta)
    {
        sDescripcionCuenta = "";
        sEtiqueta = "";
        sMensajeError = "";
        string sTipoCuenta = "";

        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, txtMoneda.Text, "3",
                                                                                               sNumeroCuenta, "", "C", out sError);
            if (sError.Length == 0)
            {
                sDescripcionCuenta = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
                sTipoCuenta = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
                if (sTipoCuenta.Equals("G"))
                    sMensajeError = "Cuenta de Grupo Verificar";
            }
            else
            {
                sEtiqueta = "ERROR : DESCRIPCIÓN CUENTA";
                sMensajeError = sError;
            }
        }
        catch
        {
            sEtiqueta = "Exception: DESCRIPCIÓN CUENTA";
            sMensajeError = "Cuenta No Existe";
        }
    }

    protected void brnCargarDocumentoDetalle_Click(object sender, EventArgs e)
    {
        string sDescripcionCuenta, sMensajeError, sEtiqueta;

        DataTable dt = null;
        Decimal sValor = 0;
        string sDC = "";

        try
        {
            string ruta = Server.MapPath("~/xlsx");

            (new clsValidacion()).CargarArchivo(fuLoadExcelDetalle, "xlsx", ruta, out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
                ViewState.Add("detalle", dtDetalle);
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sDC = "";

                    if (dt.Rows[i]["C1"].ToString().Length == 0 || dt.Rows[i]["C2"].ToString().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Uno de los registros no tiene la información completa. Por favor revise el documento.<br>" +
                                                  "Num.Reg.: " + (i + 2));
                        break;
                    }

                    try
                    {
                        if (dt.Rows[i]["C3"].ToString().Length != 0)
                        {
                            sDC = "D";
                            sValor = Convert.ToDecimal(dt.Rows[i]["C3"].ToString());
                        }

                        if (dt.Rows[i]["C4"].ToString().Length != 0)
                        {
                            sDC = "C";
                            sValor = Convert.ToDecimal(dt.Rows[i]["C4"].ToString());
                        }
                    }
                    catch
                    {
                        OKMessageBox1.ShowMessage("El valor del registro " + (i + 2) + " no es el correcto. Por favor revise la información.");
                        break;
                    }

                    DescripcionCuenta(dt.Rows[i]["C1"].ToString(), out sDescripcionCuenta, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage("Numero Cuenta: " + dt.Rows[i]["C1"].ToString() + " " + sMensajeError + " Num.Reg.: " + (i + 2), sEtiqueta);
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

                    dtDetalle.Rows.Add("",
                                       "3",//--cmbTipoCuenta.SelectedValue.ToString(), 
                                       "Patrimonio",//--cmbTipoCuenta.SelectedItem.Text,
                                       dt.Rows[i]["C1"].ToString(),//--txtNumCuentaPlan.Text,
                                       sDescripcionCuenta,//--lblNomCuentaPlan.Text,
                                       dt.Rows[i]["C2"].ToString(),//--txtConcepto.Text,
                                       sDC,//--optDC.SelectedValue,
                                       sValor,//--dValor,
                                       "",//--sCom,
                                       "",//--sDG,
                                       ""//--sDI
                                       );
                }

                decimal dD = 0, dC = 0;
                decimal dCom = 0, dDG = 0, dDI = 0;
                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                    {
                        if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
                            dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                        else
                            dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    }

                    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
                        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
                        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
                        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
                }
                txtDebito.Text = dD.ToString();
                txtCredito.Text = dC.ToString();
                txtDiferencia.Text = (dD - dC).ToString();
                txtComprometivo.Text = dCom.ToString();
                txtDevengadoG.Text = dDG.ToString();
                txtDevengadoI.Text = dDI.ToString();

                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                chkR.Checked = false;
                cmbTipoCuenta.SelectedValue = "3";
                cmbTipoCuenta_SelectedIndexChanged(null, null);
                txtNumCuentaPlan.Text = "";
                lblNomCuentaPlan.Text = "";
                txtConcepto.Text = txtConceptoCabecera.Text;
                txtValor.Text = "";
                optDC.SelectedIndex = 0;
                chkC.Checked = false;
                chkDG.Checked = false;
                if (dD == dC)
                    lblEstado.Text = "PENDIENTE";
                else
                    lblEstado.Text = "INCOMPLETO";
            }
            else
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
        catch (Exception ex)
        { }
    }
}
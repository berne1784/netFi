using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;
using System.IO;
using Neodynamic.SDK.Web;
using System.Diagnostics;
using CapaDeValidacion;
using System.Windows.Forms;
using Label = System.Web.UI.WebControls.Label;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "M2_ING_PRODU";

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            if (((objUsario)Session["usuarios"]).SCodSuc != "0")
            {
                OKMessageBox2.ShowMessage("Tiene que Ingresar con la Sucursal [0] Administración General...");
                return;
            }

            lblEtiquetaNotCred.Visible = false;
            txtFechaFact.CalendarDate = System.DateTime.Today;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];
            try
            {
                DataSet dti = null;
                //UpdatePanel1.Controls.Add(DatePicker1);
                DataSet dtpais = (new clsCompras(objGen)).cargarPais(out sError);
                cmbPais.DataTextField = "NOMBRE";
                cmbPais.DataValueField = "CCOM_PAISEFECPAGO";
                cmbPais.DataSource = dtpais.Tables[0];
                cmbPais.DataBind();
                cmbPais_SelectedIndexChanged(null, null);

                dti = (new clsCompras(objGen)).p_obtiene_tipo_documentos(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, out sError);
                if (sError.Length == 0)
                {
                    ddlTipDoc.DataTextField = "TIPO_DOC_DESCRIP";
                    ddlTipDoc.DataValueField = "TIPO_DOC_CODIGO";
                    ddlTipDoc.DataSource = dti.Tables[0];
                    ddlTipDoc.DataBind();
                    ddlTipDoc.SelectedValue = "01";
                    ddlTipDoc_SelectedIndexChanged(null, null);
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPO DOCUMENTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO DOCUMENTO");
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
                    dti = (new clsCompras(objGen)).p_obtiene_comprobantes(out sError);
                    ddlTipoDocComp.DataSource = dti.Tables[0];
                    ddlTipoDocComp.DataTextField = "DESCRIPCION";
                    ddlTipoDocComp.DataValueField = "CODIGO_TIPO_COMPROBANTE";
                    ddlTipoDocComp.DataBind();
                    txtTipoDocCod.Text = dti.Tables[0].Rows[0]["CODIGO_TIPO_COMPROBANTE"].ToString();
                }
                catch
                {
                    elmensaje.Text = elmensaje.Text + "No se han registrado Comprobantes. ";
                }
                try
                {
                    dti = (new clsCompras(objGen)).p_obtiene_sustento_tributario(out sError);
                    ddlDescSust.DataSource = dti.Tables[0];
                    ddlDescSust.DataTextField = "DESCRIPCION";
                    ddlDescSust.DataValueField = "CODIGO_SUSTENTO";
                    ddlDescSust.DataBind();
                    txtCodSust.Text = dti.Tables[0].Rows[0]["CODIGO_SUSTENTO"].ToString();
                    if (dti.Tables[0].Rows[0]["AFECTA_INVENTARIO"].ToString().Trim().Equals("0"))
                        chkAfectaInv.Checked = true;
                    else
                        chkAfectaInv.Checked = false;

                    ddlDescSust.SelectedValue = "02";
                    ddlDescSust_SelectedIndexChanged(null, null);
                }
                catch
                {
                    elmensaje.Text = elmensaje.Text + "No se ha registrado Sustento tributario. ";
                }

                try
                {
                    dti = (new clsCompras(objGen)).p_obtiene_bodegas(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, out sError);
                    ddlDesBodega.DataSource = dti.Tables[0];
                    ddlDesBodega.DataTextField = "BOD_DESCRIPCION";
                    ddlDesBodega.DataValueField = "BOD_CODIGO";
                    ddlDesBodega.DataBind();
                    txtCodBodega.Text = dti.Tables[0].Rows[0]["BOD_CODIGO"].ToString();
                }
                catch
                {
                    elmensaje.Text = elmensaje.Text + "No se han registrado Bodegas. ";
                }

                txtFecReg.CalendarDate = System.DateTime.Now;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }

            txtCod.Attributes.Add("readonly", "readonly");
            txtNomProv2.Attributes.Add("readonly", "readonly");
            txtDirProv.Attributes.Add("readonly", "readonly");
            txtTelfProv.Attributes.Add("readonly", "readonly");
            txtCIRUCProv.Attributes.Add("readonly", "readonly");
            txtRISEProv.Attributes.Add("readonly", "readonly");
            //txtSRIProv.Attributes.Add("readonly", "readonly");

            txtnetIVA.Attributes.Add("readonly", "readonly");
            txtNetSinIVA.Attributes.Add("readonly", "readonly");
            txtDesPIVA.Attributes.Add("readonly", "readonly");
            txtDesPSinIVA.Attributes.Add("readonly", "readonly");
            txtDesVIVA.Attributes.Add("readonly", "readonly");
            txtDesVSinIVA.Attributes.Add("readonly", "readonly");
            txtSubTIVA.Attributes.Add("readonly", "readonly");
            txtSubTSinIva.Attributes.Add("readonly", "readonly");

            dtDatos.detalleComprasDataTable dtDetalle = new dtDatos.detalleComprasDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetCompra.DataSource = dtDetalle;
            grdDetCompra.DataBind();


            try
            {
                string PV_Error;
                DataSet dtFP = (new clsCompras(objGen)).CargarFormaPago(out PV_Error, out sError);
                if (PV_Error.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        ddlFormaPago.DataTextField = "DESCRIPCION";
                        ddlFormaPago.DataValueField = "CODIGO_FORMA_PAGO";
                        ddlFormaPago.DataSource = dtFP.Tables[0];
                        ddlFormaPago.DataBind();

                        txtCodFormaPago.Text = dtFP.Tables[0].Rows[0]["CODIGO_FORMA_PAGO"].ToString();
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR FORMA DE PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR FORMA DE PAGO");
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
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR FORMA DE PAGO", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR FORMA DE PAGO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR FORMA DE PAGO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR FORMA DE PAGO");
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
                DataSet dtIva = ((new clsCompras(objGen)).CargaDatosSQL("SELECT descrip_cod_secun, valor "
                                                                 + "FROM FACT_PARAM_GENERALES "
                                                                 + "WHERE CODIGO_PARAMETRO=1 "
                                                                 + "order by VALOR_DEFECTO desc", out sError));
                cmbPorctajeIva.DataTextField = "descrip_cod_secun";
                cmbPorctajeIva.DataValueField = "valor";
                cmbPorctajeIva.DataSource = dtIva.Tables[0];
                cmbPorctajeIva.DataBind();
                cmbPorctajeIva_SelectedIndexChanged(null, null);
            }
            catch
            {
                elmensaje.Text = elmensaje.Text + "Falta Parametrización de % IVA tabla FACT_PARAM_GENERALES.";
            }

            btnRegresar.Visible = false;
            cmbTipo.SelectedValue = "3";
            //cmbTipo_SelectedIndexChanged(null, null);
            chkExcentoIva_CheckedChanged(null, null);

            tipoIVA(out sMensajeError, out sEtiqueta);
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

        lblA.Text = Request.QueryString["activa"];
        if (Page.Request.QueryString["activa"] != null && !Page.IsPostBack)
        {
            lblCodCompraNotCred.Text = Request["valor1"].ToString();
            ddlTipoDocComp.SelectedValue = Request["TipDoc"].ToString();
            txtTipoDocCod.Text = ddlTipoDocComp.SelectedValue;

            lblEtiquetaNotCred.Visible = true;


        }

        if (Page.Request.QueryString["sCargaCompra"] != null && !Page.IsPostBack)
        {
            txtCod.Text = Request.QueryString["sCodigoCompra"].ToString();
            cmbBuscar_Click(null, null);
        }

        if (Page.Request.QueryString["sCompra"] != null && !Page.IsPostBack)
        {
            btnRegresar.Visible = true;
            btnNuevo.Visible = false;

            txtCod.Text = Request.QueryString["sCodigoCompra"].ToString();
            cmbBuscar_Click(null, null);
        }

        if (Page.Request.QueryString["Activar"] != null && !Page.IsPostBack)
        {
            lblCodigoActiva.Text = Request.QueryString["Activar"].ToString();

            btnRegresar.Visible = true;
            btnNuevo.Visible = false;

            string[] IDTransaIP = new string[2];

            char[] delimiterChars = { '-' };
            string[] words = Request.QueryString["sNumeroFactura"].Split(delimiterChars);

            txtNFac1.Text = words[0];
            txtNFac2.Text = words[1];
            txtNFac3.Text = words[2];

            txtFechaFact.CalendarDate = Convert.ToDateTime(Request.QueryString["sFechaFactura"].ToString());
            txtCodProv.Text = Request.QueryString["sCodigoProveedor"].ToString();
            txtCodProv_TextChanged(null, null);
            txtSRIProv.Text = Request.QueryString["sNumeroAutorizacion"].ToString();
            lblTipoFactura.Text = Request.QueryString["tipoFactura"].ToString();

            if (Request.QueryString["sTotalFactura"].ToString().Length != 0)
            {
                txtTotalCosto.Text = Request.QueryString["sTotalFactura"].ToString();
            }
        }
    }

    private void tipoIVA(out string mensajeError, out string etiqueta)
    {
        string sPV_Error;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).listaTipoIVA(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlTIpoIVA.DataValueField = "codigo_tipo_iva";
                    ddlTIpoIVA.DataTextField = "descripcion";
                    ddlTIpoIVA.DataSource = ds.Tables[0];
                    ddlTIpoIVA.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD :  TIPO IVA";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR :  TIPO IVA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception :  TIPO IVA";
            mensajeError = "" + ex;
        }
    }

    protected void ddlTipDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipDoc.Text = ddlTipDoc.SelectedValue;
    }
    protected void txtCodTipDoc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlTipDoc.SelectedValue = txtCodTipDoc.Text;
        }
        catch { }
    }
    protected void ddlNomProv1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProv.Text = ddlNomProv1.SelectedValue;
        prov_rep(txtCodProv.Text);
    }
    protected void txtCodProv_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlNomProv1.SelectedValue = txtCodProv.Text;
            prov_rep(txtCodProv.Text);
        }
        catch { }
    }
    private void prov_rep(string codprov)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        //DataSet dti = (new clsCompras(objGen)).p_obtiene_proveedores(objUse.SCodigoEmp, out sError);

        //DataSet dti = (DataSet)ViewState["proveedores"];

        //

        DataSet dsDatosProv = ((new clsCompras(objGen)).CargaDatosSQL("select * from comp_proveedores where prov_codigo=" + codprov, out sError));
        if (sError.Length == 0)
        {
            ddlNomProv1.DataSource = dsDatosProv.Tables[0];
            ddlNomProv1.DataTextField = "PROV_NOMBRES_RAZON_SOC";
            ddlNomProv1.DataValueField = "PROV_CODIGO";
            ddlNomProv1.DataBind();

            txtCodProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
            txtNomProv2.Text = dsDatosProv.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();

            ddlNomProv1.SelectedValue = codprov;
            txtNomProv2.Text = dsDatosProv.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();
            txtDirProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_CALLE_PRINCIPAL"].ToString();
            txtTelfProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_TELEFONOS"].ToString();
            txtCIRUCProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_NUMERO_IDENTIFICA"].ToString();
            txtRISEProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_TIENE_RISE"].ToString();
            txtSRIProv.Text = dsDatosProv.Tables[0].Rows[0]["NUM_AUTORIZA_FAC"].ToString();
            txtNumProvCasa.Text = dsDatosProv.Tables[0].Rows[0]["PROV_NUMERO_CASA"].ToString();
        }
        else
        {
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS PROVEEDORES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS PROVERDORES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void txtCodSust_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlDescSust.SelectedValue = txtCodSust.Text;
        }
        catch { }
    }
    protected void ddlDescSust_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSust.Text = ddlDescSust.SelectedValue;
    }
    protected void txtTipoDocCod_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlTipoDocComp.SelectedValue = txtTipoDocCod.Text;
        }
        catch { }
    }
    protected void ddlTipoDocComp_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDocCod.Text = ddlTipoDocComp.SelectedValue;
        if (txtTipoDocCod.Text == "4")
        {
            if (txtCod.Text.Length != 0)
            {
                lblA.Text = "1";
                Response.Redirect("~/Compras/compras.aspx?valor1=" + txtCod.Text + "&activa=" + lblA.Text + "&TipDoc=" + txtTipoDocCod.Text);
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha Recuperado Ninguna Factura para la Nota de Credito...");
                ddlTipoDocComp.SelectedValue = "1";
                txtTipoDocCod.Text = ddlTipoDocComp.SelectedValue;
            }
        }
    }
    protected void ddlDesBodega_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodBodega.Text = ddlDesBodega.SelectedValue;
    }
    protected void txtCodBodega_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlDesBodega.SelectedValue = txtCodBodega.Text;
        }
        catch { }
    }

    
    string FormaPago;
    protected void ingGuarda()
    {
        try
        {
            //txtFechaFact_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFact.Text);
            DateTime sFecEmision = Convert.ToDateTime(txtFechaFact.CalendarDateString);

            //CalendarExtender1.SelectedDate = Convert.ToDateTime(txtFecReg.Text);
            DateTime sFecRegistro = Convert.ToDateTime(txtFecReg.CalendarDateString);

            if (sFecEmision > sFecRegistro)
            {
                OKMessageBox1.ShowMessage("La fecha de la factura no puede ser mayor a la fecha de registro");
                return;
            }

            string s_ccom_documento, sPVError;
            string s_ccom_pagolocext = "", s_ccom_paisefecpago = "", s_ccom_aplicconvdobtrib = "", s_ccompagextsujretnorleg = "";

            if ((Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text)) >= 500)
            {
                s_ccom_pagolocext = cmbElejirLocalExterior.SelectedValue.ToString();
                if (cmbElejirLocalExterior.SelectedValue.ToString().Equals("02"))//02 Forma de Pago Exterior
                {
                    s_ccom_paisefecpago = txtCodigoPais.Text;
                    s_ccom_aplicconvdobtrib = optAplicaTrib.SelectedValue.ToString();
                    s_ccompagextsujretnorleg = optPagoSujRet.SelectedValue.ToString();
                }


                if (cmbElejirLocalExterior.SelectedValue.ToString().Equals("01"))//01 Forma de Pago Local
                {

                    FormaPago = txtCodFormaPago.Text;
                }

            }

            if ((new clsCompras((objGeneral)Session["servidor"])).p_ingreso_compras(txtCod.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "0", ((objUsario)Session["usuarios"]).SCodigoUser,
                                    txtCodBodega.Text, txtCodProv.Text, txtSRIProv.Text,
                                    txtNFac1.Text, txtNFac2.Text, txtNFac3.Text, txtCodTipDoc.Text, txtCodSust.Text, chkAfectaInv.Checked ? "1" : "0", txtnetIVA.Text,// txtSubTIVA.Text
                                    txtSubTSinIva.Text, txtValIVA1.Text, txtValIVA2.Text, sn_ccom_porc_trans.Text, sn_ccom_valor_trans.Text, txtDesPIVA.Text,
                                    txtDesVIVA.Text, txtDesPSinIVA.Text, txtDesVSinIVA.Text, (Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text) + Convert.ToDecimal(txtSubtExcentoIVA.Text)).ToString(),
                                    txtRetIva.Text, txtRetFte.Text, sFecEmision.ToString(clsVariables.SFormatoFecha), sFecRegistro.ToString(clsVariables.SFormatoFecha),
                                    chkPagaIvaTransp.Checked ? "1" : "0", txtSRIProv.Text, "", sn_ccom_baseimponibleice.Text, sn_cod_porcentaje_ice.Text, sn_ccom_valorice.Text,
                                    sn_ccom_valorice0.Text, txtTipoDocCod.Text, (Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text) + Convert.ToDecimal(txtSubtExcentoIVA.Text)).ToString(),
                                    s_ccom_pagolocext, s_ccom_paisefecpago, s_ccom_aplicconvdobtrib, s_ccompagextsujretnorleg, (DataTable)ViewState["detalle"],
                                    out s_ccom_documento, out sPVError, FormaPago, lblCodCompraNotCred.Text, txtSubtExcentoIVA.Text, out sError))
            {
                if (sPVError.Trim().Length > 0)
                    elmensaje.Text = sPVError;
                else
                {
                    txtCod.Text = s_ccom_documento;
                    elmensaje.Text = "Se Actualizo Exitosamente";
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    objUsario objUse = (objUsario)Session["usuarios"];
                    DataSet dti = (new clsCompras(objGen)).p_obtiene_proveedores(objUse.SCodigoEmp, out sError);
                    ViewState["proveedores"] = dti;
                    prov_rep(txtCodProv.Text);
                }
            }
            else
            {
                elmensaje.Text = sError;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdDetCompra_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void cmdActualiza_Click(object sender, EventArgs e)
    {
        calculaTotales();
    }
    public void calculaTotales()
    {
        decimal f = 0, coiv = 0, siiv = 0, excIva = 0;

        for (int i = 0; i < grdDetCompra.Rows.Count; i++)
        {
            string sIva = ((Label)grdDetCompra.Rows[i].FindControl("lblIva")).Text;
            string sCos = ((Label)grdDetCompra.Rows[i].FindControl("lblCostoTotal")).Text;
            
            try
            {
                f = Convert.ToDecimal(sCos);
            }
            catch
            {
                f = 0;
            }

            if (sIva.Equals("S"))
            {
                coiv = coiv + f;
            }
            else
            {
                siiv = siiv + f;
            }

            try
            {
                excIva = excIva + Convert.ToDecimal(((Label)grdDetCompra.Rows[i].FindControl("lblValorExceptoIVA")).Text);
            }
            catch
            {
                excIva = 0;
            }
        }

        txtnetIVA.Text = coiv.ToString("###,###.00");
        //Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString()).ToString("###,###.00")
        coiv = coiv - Convert.ToDecimal(txtDesPIVA.Text);
        coiv = coiv - Convert.ToDecimal(txtDesVIVA.Text);
        decimal ivacal = coiv * Convert.ToDecimal(txtValIVA1.Text) / 100;
        txtValIVA2.Text = ivacal.ToString("###,###.00");
        coiv = coiv + ivacal;
        txtSubTIVA.Text = coiv.ToString("###,###.00");

        txtNetSinIVA.Text = siiv.ToString("###,###.00");
        siiv = siiv - Convert.ToDecimal(txtDesPSinIVA.Text);
        siiv = siiv - Convert.ToDecimal(txtDesVSinIVA.Text);
        txtSubTSinIva.Text = siiv.ToString("###,###.00");
        txtSubtExcentoIVA.Text = Convert.ToDecimal(excIva).ToString("#####0.00");

        lblTotalCompra.Text = Convert.ToDecimal(Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text) + Convert.ToDecimal(txtSubtExcentoIVA.Text)).ToString("#####0.00");
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        /*if (txtCod.Text.Trim().Length > 0)
        {
            elmensaje.Text = "Debe Hacer una Nueva Factura";
            return;
        }*/
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        int iCot = dtDetalle.Rows.Count + 1;
        elmensaje.Text = "";
        if (txtTotalCosto.Text.Trim().Length > 0)
        {
            try
            {
                if (chkExcentoIva.Checked == true)
                {
                    if (txtValorExcIVA.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar el valor excento de IVA");
                        return;
                    }

                    if (Convert.ToDecimal(txtValorExcIVA.Text) <= 0)
                    {
                        OKMessageBox1.ShowMessage("El valor excento de IVA tiene que ser mayor a cero(0).");
                        return;
                    }
                }
                
                decimal dCosto = Convert.ToDecimal(txtTotalCosto.Text);
                dtDetalle.Rows.Add(iCot.ToString(), 
                                   cmbTipo.SelectedValue, 
                                   cmbTipo.Items[cmbTipo.SelectedIndex].Text, 
                                   chkIva.Checked ? "S" : "N", 
                                   chkRet.Checked ? "S" : "N", 
                                   dCosto.ToString(), 
                                   chkIngGasto.Checked ? "S" : "N", 
                                   "N",
                                   chkExcentoIva.Checked ? "S" : "N",
                                   txtValorExcIVA.Text,
                                   ddlTIpoIVA.SelectedValue
                                   );
                
                ViewState["detalle"] = dtDetalle;
                grdDetCompra.DataSource = dtDetalle;
                grdDetCompra.DataBind();
                calculaTotales();
                txtTotalCosto.Text = "";
                chkIva.Checked = false;
                chkExcentoIva.Checked = false;
                chkExcentoIva_CheckedChanged(null, null);
                chkIva_CheckedChanged(null, null);
                chkRet.Checked = true;
                cmbTipo.SelectedValue = "3";
                ddlTIpoIVA.SelectedValue = "B";
            }
            catch(Exception ex)
            {
                elmensaje.Text = "En El Costo Solo Numeros";
            }
        }
    }
    protected void chkIva_CheckedChanged(object sender, EventArgs e)
    {
        chkIngGasto.Checked = chkIva.Checked;
    }
    protected void grdDetCompra_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar") 
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            if (txtCod.Text.Trim().Length > 0)
            {
                string sTipo = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblTipoItem")).Text;
                if (sTipo.Equals("Activos"))
                {
                    string sNumLinea = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;
                    string sIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIva")).Text;
                    string sAsuIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIvaGasto")).Text;
                    string sValor = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblCostoTotal")).Text;
                    Iframe2.Attributes["src"] = "lstActivos.aspx?codigodoc=" + txtCod.Text + "&codigoProv=" + txtCodProv.Text +
                                                                "&codigoBod=" + txtCodBodega.Text + "&numFac=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text +
                                                                "&numLinea=" + sNumLinea + "&iva=" + sIva + "&valorgasto=" + sValor + "&IvaAsu=" + sAsuIva + "&Porcentaje=" + txtValIVA1.Text + "&sTipoItem=A";
                    ModalPopupExtender3.Show();
                }
                if (sTipo.Equals("Gastos"))
                {
                    string sNumLinea = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;
                    string sIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIva")).Text;
                    string sAsuIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIvaGasto")).Text;
                    string sValor = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblCostoTotal")).Text;
                    Iframe2.Attributes["src"] = "lstGastos.aspx?codigodoc=" + txtCod.Text + "&codigoProv=" + txtCodProv.Text +
                                                                "&codigoBod=" + txtCodBodega.Text + "&numFac=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text +
                                                                "&numLinea=" + sNumLinea + "&iva=" + sIva + "&valorgasto=" + sValor + "&IvaAsu=" + sAsuIva + "&Porcentaje=" + txtValIVA1.Text;
                    ModalPopupExtender3.Show();
                }
                if (sTipo.Equals("Otros"))
                {
                    string sNumLinea = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;
                    string sIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIva")).Text;
                    string sAsuIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIvaGasto")).Text;
                    string sValor = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblCostoTotal")).Text;
                    Iframe2.Attributes["src"] = "lstOtros.aspx?codigodoc=" + txtCod.Text + "&codigoProv=" + txtCodProv.Text +
                                                                "&codigoBod=" + txtCodBodega.Text + "&numFac=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text +
                                                                "&numLinea=" + sNumLinea + "&iva=" + sIva + "&valorgasto=" + sValor + "&IvaAsu=" + sAsuIva + "&Porcentaje=" + txtValIVA1.Text ;
                    ModalPopupExtender3.Show();
                }
                if (sTipo.Equals("Suministros"))
                {
                    string sNumLinea = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;
                    string sIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIva")).Text;
                    string sAsuIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIvaGasto")).Text;
                    string sValor = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblCostoTotal")).Text;
                    Iframe2.Attributes["src"] = "lstSubministros.aspx?codigodoc=" + txtCod.Text + "&codigoProv=" + txtCodProv.Text +
                                                                "&codigoBod=" + txtCodBodega.Text + "&numFac=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text +
                                                                "&numLinea=" + sNumLinea + "&iva=" + sIva + "&valorgasto=" + sValor + "&IvaAsu=" + sAsuIva + "&valorExceptoIva=" + txtSubtExcentoIVA.Text;
                    ModalPopupExtender3.Show();
                }
                if (sTipo.Equals("Inventario"))
                {
                    string sNumLinea = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;
                    string sIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIva")).Text;
                    string sAsuIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIvaGasto")).Text;
                    string sValor = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblCostoTotal")).Text;
                    Iframe2.Attributes["src"] = "lstSubministros.aspx?codigodoc=" + txtCod.Text + "&codigoProv=" + txtCodProv.Text +
                                                                "&codigoBod=" + txtCodBodega.Text + "&numFac=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text +
                                                                "&numLinea=" + sNumLinea + "&iva=" + sIva + "&valorgasto=" + sValor + "&IvaAsu=" + sAsuIva;
                    ModalPopupExtender3.Show();
                }
                if (sTipo.Equals("Software"))
                {
                    string sNumLinea = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;
                    string sIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIva")).Text;
                    string sAsuIva = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblIvaGasto")).Text;
                    string sValor = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblCostoTotal")).Text;
                    Iframe2.Attributes["src"] = "PopupDetalleCompraSoftware.aspx?codigodoc=" + txtCod.Text + "&codigoProv=" + txtCodProv.Text +
                                                                "&codigoBod=" + txtCodBodega.Text + "&numFac=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text +
                                                                "&numLinea=" + sNumLinea + "&iva=" + sIva + "&valorgasto=" + sValor + "&IvaAsu=" + sAsuIva + "&Porcentaje=" + txtValIVA1.Text + "&sTipoItem=S";
                    ModalPopupExtender3.Show();
                }
            }
            else
            {
                elmensaje.Text = "Primero debe grabar la Factura";
            }
        }
        if (e.CommandName == "eliminar")
        {
            if (txtCod.Text.Trim().Length == 0)
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdDetCompra.DataSource = dtDetalle;
                grdDetCompra.DataBind();
                calculaTotales();
            }
            else
            {
                lblCodigoItem.Text = null;
                try
                {
                    string sTipo;
                    int rowNum = int.Parse(e.CommandArgument.ToString());
                    sTipo = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblTipoItem")).Text;
                    lblNumLineaDetalle.Text = ((Label)grdDetCompra.Rows[rowNum].FindControl("lblNumero")).Text;

                    if (sTipo.Equals("Activos"))
                        lblCodigoItem.Text = "1";

                    if (sTipo.Equals("Suministros"))
                        lblCodigoItem.Text = "2";

                    if (sTipo.Equals("Gastos"))
                        lblCodigoItem.Text = "3";

                    if (sTipo.Equals("Otros"))
                        lblCodigoItem.Text = "4";

                    if (sTipo.Equals("Inventario"))
                        lblCodigoItem.Text = "5";

                    SINOMessageBox2.ShowMessage("¿Esta seguro de Eliminar el Detalle?");

                }
                catch (Exception ex)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE");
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

    protected void cmbElejirLocalExterior_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbElejirLocalExterior.SelectedValue.ToString().Equals("01"))
        {
            Panel2.Visible = false;
            Panel3.Visible = true;
        }
        else
        {
            Panel2.Visible = true;
            Panel3.Visible = false;
        }
        ModalPopupExtender2.Show();
    }
    protected void cmbPais_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoPais.Text = cmbPais.SelectedValue.ToString();
    }
    protected void txtCodigoPais_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbPais.SelectedValue = txtCodigoPais.Text;
        }
        catch
        {
            txtCodigoPais.Text = cmbPais.SelectedValue.ToString();
        }
    }
    protected void cmbBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCod.Text.Trim().Length == 0)
            {
                elmensaje.Text = "Factura en Blanco";
                return;
            }
            DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargarDatosP_LISTADO_COMPRAS(((objUsario)Session["usuarios"]).SCodigoEmp, "1", "0",
                                "0", DateTime.Today.ToString(clsVariables.SFormatoFecha),
                                DateTime.Today.ToString(clsVariables.SFormatoFecha), txtCod.Text, "", out sError);

            string com_numero = dt.Tables[0].Rows[0]["com_numero"].ToString();

            if (dt.Tables[0].Rows[0]["com_numero"].ToString().Length == 0)
            {
                lblContabilizado.Text = " ";
            }
            else
            {
                lblContabilizado.Text = "CONTABILIZADO";
            }



            if (dt.Tables[0].Rows[0]["ccom_estado"].ToString().Equals("I"))
                lblEstado.Text = "INCOMPLETO";

            if (dt.Tables[0].Rows[0]["ccom_estado"].ToString().Equals("C"))
                lblEstado.Text = "CANCELADO";

            if (dt.Tables[0].Rows[0]["ccom_estado"].ToString().Equals("A"))
                lblEstado.Text = "ANULADO";

            if (dt.Tables[0].Rows[0]["ccom_estado"].ToString().Equals("P"))
                lblEstado.Text = "CREDITO";



            ddlTipDoc.SelectedValue = dt.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString();
            ddlTipDoc_SelectedIndexChanged(null, null);
            txtNFac1.Text = dt.Tables[0].Rows[0]["CCOM_NUM_FAC_ESTABL"].ToString();
            txtNFac2.Text = dt.Tables[0].Rows[0]["CCOM_NUM_FAC_PUNTOEMITE"].ToString();
            txtNFac3.Text = dt.Tables[0].Rows[0]["CCOM_NUM_FAC_SECUENCIA"].ToString();
            txtFechaFact.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["CCOM_FECHA_EMISION"].ToString());
            lblTipoFactura.Text = dt.Tables[0].Rows[0]["tipo_factura"].ToString();

            DataSet dsDatosProv = ((new clsCompras((objGeneral)Session["servidor"])).CargaDatosSQL("select * from comp_proveedores where prov_codigo=" + dt.Tables[0].Rows[0]["PROV_CODIGO"].ToString(), out sError));
            if (sError.Length == 0)
            {
                ddlNomProv1.DataSource = dsDatosProv.Tables[0];
                ddlNomProv1.DataTextField = "PROV_NOMBRES_RAZON_SOC";
                ddlNomProv1.DataValueField = "PROV_CODIGO";
                ddlNomProv1.DataBind();

                ddlNomProv1.SelectedValue = dt.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
               //ddlNomProv1_SelectedIndexChanged(null, null);

                txtCodProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
                txtNomProv2.Text = dsDatosProv.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();

                txtNomProv2.Text = dsDatosProv.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();
                txtDirProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_CALLE_PRINCIPAL"].ToString();
                txtTelfProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_TELEFONOS"].ToString();
                txtCIRUCProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_NUMERO_IDENTIFICA"].ToString();
                txtRISEProv.Text = dsDatosProv.Tables[0].Rows[0]["PROV_TIENE_RISE"].ToString();
                txtSRIProv.Text = dsDatosProv.Tables[0].Rows[0]["NUM_AUTORIZA_FAC"].ToString();
                txtNumProvCasa.Text = dsDatosProv.Tables[0].Rows[0]["PROV_NUMERO_CASA"].ToString();
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS PROVEEDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtFecReg.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["CCOM_FECHA_REGISTRO"].ToString());
            ddlTipoDocComp.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_TIPO_COMPROBANTE"].ToString();
            ddlTipoDocComp_SelectedIndexChanged(null, null);
            ddlDescSust.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_SUSTENTO"].ToString();
            ddlDescSust_SelectedIndexChanged(null, null);
            chkAfectaInv.Checked = dt.Tables[0].Rows[0]["CCOM_AFECTA_INVENTARIO"].ToString().Equals("1") ? true : false;
            ddlDesBodega.SelectedValue = dt.Tables[0].Rows[0]["BOD_CODIGO"].ToString();
            ddlDesBodega_SelectedIndexChanged(null, null);
            chkPagaIvaTransp.Checked = dt.Tables[0].Rows[0]["CCOM_TRANS_IVA"].ToString().Equals("1") ? true : false;
            sn_ccom_valor_trans.Text = dt.Tables[0].Rows[0]["ccom_valor_trans"].ToString();
            sn_ccom_porc_trans.Text = dt.Tables[0].Rows[0]["ccom_porc_trans"].ToString();
            txtRetIva.Text = dt.Tables[0].Rows[0]["RET_VALOR_IVA"].ToString();//ccom_retiva
            txtRetFte.Text = dt.Tables[0].Rows[0]["RET_VALOR_FUENTE"].ToString();//ccom_retfue
            lblNumCompra.Text = dt.Tables[0].Rows[0]["com_numero"].ToString(); ;


            sn_ccom_baseimponibleice.Text = dt.Tables[0].Rows[0]["ccom_baseimponibleice"].ToString();
            sn_cod_porcentaje_ice.Text = dt.Tables[0].Rows[0]["cod_porcentaje_ice"].ToString();
            //sn_ccom_porcentajeice.Text = dt.Tables[0].Rows[0][""].ToString();
            sn_ccom_valorice.Text = dt.Tables[0].Rows[0]["ccom_porcentajeice"].ToString();
            sn_ccom_valorice0.Text = dt.Tables[0].Rows[0]["ccom_valorice"].ToString();

            txtCcomPorcIva.Text = dt.Tables[0].Rows[0]["ccom_porc_iva"].ToString();
            if (txtCcomPorcIva.Text.Length > 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtIva = ((new clsCompras(objGen)).CargaDatosSQL("SELECT descrip_cod_secun, valor "
                                                 + "FROM FACT_PARAM_GENERALES "
                                                 + "WHERE CODIGO_PARAMETRO=1 "
                                                 + "AND VALOR=" + txtCcomPorcIva.Text, out sError));
                cmbPorctajeIva.DataTextField = "descrip_cod_secun";
                cmbPorctajeIva.DataValueField = "valor";
                cmbPorctajeIva.DataSource = dtIva.Tables[0];
                cmbPorctajeIva.DataBind();
                cmbPorctajeIva_SelectedIndexChanged(null, null);

            }

            dtDatos.detalleComprasDataTable dtDetalle = new dtDatos.detalleComprasDataTable();
            dtDetalle.Merge(dt.Tables[1]);
            ViewState.Add("detalle", dtDetalle);
            grdDetCompra.DataSource = dtDetalle;
            grdDetCompra.DataBind();
            calculaTotales();
            elmensaje.Text = "Factura Recuperada";
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void UpdatePanel1_Load(object sender, EventArgs e)
    {

    }
    protected void cmdElaborarRetencion_Click(object sender, EventArgs e)
    {                                                                    //txtNFac1.Text + txtNFac2.Text + txtNFac3.Text
        int contadorRetencion = 0;
        DataTable dt = ((DataTable)ViewState["detalle"]);

        foreach (DataRow row in dt.Rows)
        {
            if (row["ret"].ToString() == "S")
            {
                contadorRetencion++;
            }
        }

        if (contadorRetencion > 0)
        {
            Iframe2.Attributes["src"] = "crearretencion.aspx?numcomprobante=" + txtNFac1.Text + txtNFac2.Text + txtNFac3.Text + "&codigomoneda=1&estado=M&" +
                                    "numAuto=" + txtSRIProv.Text + "&razonsocial=" + ddlNomProv1.SelectedItem.ToString() + "&calle=" + txtDirProv.Text + "&telefono=" + txtTelfProv.Text +
                                    "&numcasa=" + txtNumProvCasa.Text + "&ruc=" + txtCIRUCProv.Text + "&coniva=" + txtnetIVA.Text + "&iva=" + txtValIVA2.Text + "&siniva=" + txtNetSinIVA.Text + "&numero=" + txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text + "&TipDoc=" + txtTipoDocCod.Text +
                                    "&codigo=" + txtCod.Text + "&numCompra=" + lblNumCompra.Text + "&FechaRegistro=" + txtFecReg.CalendarDate + "&codigoProv=" + txtCodProv.Text;
            ModalPopupExtender3.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No puede generar la retencion ya que no ha seleccionado la opcion para poder generar retencion", "Atención");
        }
        
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCod.Text != "")
            {
                int contadorRetencion = 0;
                DataTable dt = ((DataTable)ViewState["detalle"]);

                foreach (DataRow row in dt.Rows)
                {
                    if (row["ret"].ToString() == "S")
                    {
                        contadorRetencion++;
                    }
                }

                if (contadorRetencion > 0)
                {

                    DataSet dataSet = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(@"select *
                                                                                                              from con_cabecera_retenciones
                                                                                                              where per_codigo = " + ((objUsario)Session["usuarios"]).SCodigoPer + @"
                                                                                                               and ccom_documento = '" + txtCod.Text + "'", out sError));
                    if (sError.Trim().Length > 0)
                    {
                        OKMessageBox1.ShowMessage(sError, "Error");
                        return;
                    }

                    if (dataSet.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("Debe de ingresar la retencion ya que en el detalle se especifica que si existe retencion", "Atención");
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "ERROR");
        }

        try
        {
            string sPVError;
            if ((new clsCompras((objGeneral)Session["servidor"])).grabarP_CONTA_COMPRAS(((objUsario)Session["usuarios"]).SCodigoEmp, "0", ((objUsario)Session["usuarios"]).SCodigoUser,
                                            txtCodProv.Text, txtCod.Text, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    //elmensaje.Text = sPVError;
                    elmensaje.Text = "SE GUARDO CORRECTAMENTE...";
                    cmbBuscar_Click(null, null);

                }
                else
                {
                    //elmensaje.Text = sPVError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CONTABILIZAR COMPRAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CONTABILIZAR COMPRAS");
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
                //elmensaje.Text = sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONTABILIZAR COMPRAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONTABILIZAR COMPRAS");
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
     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONTABILIZAR COMPRAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONTABILIZAR COMPRAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdFormasPagos_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "lstFormasPagos.aspx?numcomprobante=" + txtNFac1.Text + txtNFac2.Text + txtNFac3.Text + "&codigomoneda=1&estado=M&" +
                            "numAuto=" + txtSRIProv.Text + "&razonsocial=" + txtNomProv2.Text + "&calle=" + txtDirProv.Text + "&telefono=" + txtTelfProv.Text +
                            "&numcasa=&ruc=" + txtCIRUCProv.Text + "&coniva=" + txtnetIVA.Text + "&iva=" + txtValIVA2.Text + "&siniva=" + txtNetSinIVA.Text;
        ModalPopupExtender3.Show();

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

    //protected void cmdImprimir(object sender, ImageClickEventArgs e)
    //{


    //}


    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            string periodo;

            periodo = txtFecReg.CalendarDate.Year.ToString();

            string PV_Error;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];
            //objUse.SCodigoPer
            DataSet dt = (new clsCompras(objGen)).CargarComprobantesContables(periodo, objUse.SCodigoEmp, txtCodProv.Text, txtCod.Text, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {

                    grdComprobantesCon.DataSource = dt.Tables[0];
                    grdComprobantesCon.DataBind();
                    ModalPopupExtender5.Show();
                }
                else
                {
                    //elmensaje.Text = PV_Error;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR COMPROBANTES", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR COMPROBANTES");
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
                //elmensaje.Text = sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR COMPROBANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR COMPROBANTES");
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
            //elmensaje.Text = "" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR COMPROBANTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR COMPROBANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sPVError;

            if ((new clsCompras((objGeneral)Session["servidor"])).ELIMINAR_COMPRA(txtCod.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Elimino Correctamente...");
                    cmbBuscar_Click(null, null);
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR COMPRA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR COMPRA");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR COMPRA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR COMPRA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR COMPRA");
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
        try
        {
            string sPVError, sMensajeDet;

            if (lblCodigoItem.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe el Código del Item.");
                return;
            }

            if (txtCod.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el Código de la Compra.");
                return;
            }

            if ((new clsCompras((objGeneral)Session["servidor"])).EliminarDetalleCompra(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, txtCod.Text, lblCodigoItem.Text, lblNumLineaDetalle.Text,
                                                                                        out sMensajeDet, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeDet);
                    cmbBuscar_Click(null, null);
                    calculaTotales();

                    btnGuardar_Click(null, null);
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR DETALLE");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR DETALLE");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    protected void grdComprobantesCon_SelectedIndexChanged(object sender, EventArgs e)
    {
        string periodo;
        lblCodCompras.Text = "1";
        periodo = txtFecReg.CalendarDate.Year.ToString();
        lblNumCom.Text = ((Label)grdComprobantesCon.SelectedRow.FindControl("lblNumComprobanteGRD")).Text;
        lblCodSucComCon.Text = ((Label)grdComprobantesCon.SelectedRow.FindControl("lblCodigoSucursalGRD")).Text;

        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + lblNumCom.Text + "','" + lblCodSucComCon.Text + "','" + periodo + "');", true);
    }
    protected void txtNFac3_TextChanged(object sender, EventArgs e)
    {
        if (txtNFac3.Text.Length < 9)
        {
            txtNFac3.Text = txtNFac3.Text.PadLeft(9, '0');
        }
    }
    protected void ddlFormaPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodFormaPago.Text = ddlFormaPago.SelectedValue.ToString();

        ModalPopupExtender2.Show();
    }

    protected void cmbPorctajeIva_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtValIVA1.Text = cmbPorctajeIva.SelectedValue;
    }

    private void VerificaProveedor(string sNumeroIdentificacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).VerificarProveedor(sNumeroIdentificacion, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : VERIFICAR PROVEEDOR";
                    sMensajeError = sPV_Error;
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
                sEtiqueta = "ERROR : VERIFICAR PROVEEDOR";
                sMensajeError = sError;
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
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : VERIFICAR PROVEEDOR";
          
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

    private void buscaProveedor(string identificacionComprador)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dtProv = ((new clsCompras(objGen)).CargaDatosSQL("select prov_codigo "
                                                                    + "from comp_proveedores "
                                                                    + "where prov_numero_identifica='" + identificacionComprador + "'", out sError));

            if (dtProv.Tables[0].Rows.Count != 0)
            {
                txtCodProv.Text = dtProv.Tables[0].Rows[0]["prov_codigo"].ToString();
                ddlNomProv1.SelectedValue = txtCodProv.Text;
                prov_rep(txtCodProv.Text);
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha encontrado los datos del proveedor.");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL PROVEEDOR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }

    }

    protected void cmdSalir_Click(object sender, EventArgs e)
    {
        try
        {
            string sPVError = "";
            elmensaje.ForeColor = System.Drawing.Color.OrangeRed;

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            bool b = (new clsCompras(objGen)).p_Act_AutorizacionProv(txtCodProv.Text, objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc,
                                                                     objUse.SCodigoUser, txtSRIProv.Text, out sPVError, out sError);

            if (b)
            {
                if (sPVError.Trim().Length == 0)
                    elmensaje.Text = "Proveedor Modificado";
                else
                {
                    //elmensaje.Text = sPVError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : AUTORIZACION PROVEEDOR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        elmensaje.Text = sMensajeAUDI;
                        //OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : AUTORIZACION PROVEEDOR");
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
                //OKMessageBox1.ShowMessage("Error:" + sPVError + "." + sError, "Atención");
                elmensaje.Text = "Error:" + sPVError + "." + sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AUTORIZACION PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AUTORIZACION PROVEEDOR");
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
            elmensaje.Text = "Exception:" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AUTORIZACION PROVEEDOR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AUTORIZACION PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnCargarArchivoXML_Click(object sender, EventArgs e)
    {
        try
        {
            using (BinaryReader reader1 = new BinaryReader(fUpCargaArchivoXML.PostedFile.InputStream))
            {
                byte[] sDocumento = reader1.ReadBytes(fUpCargaArchivoXML.PostedFile.ContentLength);

                string xmlString = System.Text.UTF8Encoding.UTF8.GetString(sDocumento);

                string rutaPrin = @"C:\tem_XML";
                Directory.CreateDirectory(rutaPrin);

                string sFileTemp = rutaPrin + "/" + "temp_" + fUpCargaArchivoXML.FileName;

                xmlString = xmlString.Replace("< ", "<");
                xmlString = xmlString.Replace(" >", ">");
                xmlString = xmlString.Replace("</ ", "</");

                int iposY = 0;
                int iposX = 0;

                iposX = xmlString.IndexOf("<comprobante>");
                iposY = xmlString.IndexOf("</comprobante>");

                if (iposY == -1)
                {
                    int aux = 0;

                    iposX = xmlString.IndexOf(@"<?xml");
                    iposY = xmlString.IndexOf("</infoAdicional>");

                    if (iposY == -1)
                    {
                        iposY = xmlString.IndexOf("</detalles>");
                        aux++;
                    }

                    xmlString = xmlString.Substring(iposX, iposY - iposX);

                    if (aux == 0)
                        xmlString = xmlString + "</infoAdicional></factura>";
                    else
                        xmlString = xmlString + "</detalles></factura>";


                    StreamWriter objWrite = new StreamWriter(sFileTemp);
                    objWrite.WriteLine(xmlString);
                    objWrite.Close();

                    System.IO.FileStream fsReadXml = new System.IO.FileStream(sFileTemp, System.IO.FileMode.Open);

                    DataSet ds = new DataSet();
                    ds.ReadXml(fsReadXml);

                    lblNombreArchivo.Text = fUpCargaArchivoXML.FileName;
                    lblClaveAcceso.Text = ds.Tables[1].Rows[0]["claveAcceso"].ToString();
                    lblCodigoFactura.Text = ds.Tables[1].Rows[0]["estab"].ToString() + "-" +
                                            ds.Tables[1].Rows[0]["ptoEmi"].ToString() + "-" +
                                            ds.Tables[1].Rows[0]["secuencial"].ToString();

                    lblFechaEmision.Text = ds.Tables[2].Rows[0]["fechaEmision"].ToString();
                    lblDireccionEsta.Text = ds.Tables[1].Rows[0]["dirMatriz"].ToString();
                    lblRazonSocialCompra.Text = ds.Tables[1].Rows[0]["razonSocial"].ToString();
                    lblRUCProveedor.Text = ds.Tables[1].Rows[0]["ruc"].ToString();
                    try
                    {
                        lblDireccionComprador.Text = ds.Tables[2].Rows[0]["direccionComprador"].ToString();
                    }
                    catch (Exception)
                    {
                        lblDireccionComprador.Text = "";
                    }

                    lblTotalSinImpuestos.Text = ds.Tables[2].Rows[0]["totalSinImpuestos"].ToString();
                    lblTotalDescuentos.Text = ds.Tables[2].Rows[0]["totalDescuento"].ToString();

                    try
                    {
                        lblPropina.Text = ds.Tables[2].Rows[0]["propina"].ToString();
                    }
                    catch (Exception)
                    {
                        lblPropina.Text = "";
                    }

                    lblImporteTotal.Text = ds.Tables[2].Rows[0]["importeTotal"].ToString();

                    try
                    {
                        for (int i = 0; i < ds.Tables["campoAdicional"].Rows.Count; i++)
                        {
                            if (ds.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Dirección")
                                lblDireccionComprador.Text = ds.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (ds.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Email")
                                lblEmail.Text = ds.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (ds.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Teléfono")
                                lblTelefono.Text = ds.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();
                        }
                    }
                    catch (Exception) { }

                    grdDetalle.DataSource = ds.Tables["Detalle"];
                    grdDetalle.DataBind();

                    grdImpuestos.DataSource = ds.Tables["impuesto"];
                    grdImpuestos.DataBind();
                }
                else
                {
                    string sComprobante = xmlString.Substring(iposX, iposY - iposX);

                    sComprobante = sComprobante.Replace("&lt;", "<");
                    sComprobante = sComprobante.Replace("&gt;", ">");
                    sComprobante = sComprobante.Replace("< ", "<");
                    sComprobante = sComprobante.Replace(" >", ">");
                    sComprobante = sComprobante.Replace("</ ", "</");


                    int posY = 0;
                    int posX = 0;
                    int aux = 0;

                    posX = sComprobante.IndexOf(@"<?xml");
                    posY = sComprobante.IndexOf("</infoAdicional>");

                    if (posX == -1)
                    {
                        posX = sComprobante.IndexOf(@"<factura id");
                        posY = sComprobante.IndexOf("</infoAdicional>");
                    }

                    if (posY == -1)
                    {
                        posY = sComprobante.IndexOf("</detalles>");
                        aux++;
                    }

                    sComprobante = sComprobante.Substring(posX, posY - posX);

                    if (aux == 0)
                        sComprobante = sComprobante + "</infoAdicional></factura>";
                    else
                        sComprobante = sComprobante + "</detalles></factura>";

                    StreamWriter objWrite = new StreamWriter(sFileTemp);
                    objWrite.WriteLine(sComprobante);
                    objWrite.Close();

                    System.IO.FileStream fsReadXmlCom = new System.IO.FileStream(sFileTemp, System.IO.FileMode.Open);

                    DataSet dsCom = new DataSet();
                    dsCom.ReadXml(fsReadXmlCom);

                    lblNombreArchivo.Text = fUpCargaArchivoXML.FileName;
                    lblClaveAcceso.Text = dsCom.Tables[1].Rows[0]["claveAcceso"].ToString();
                    lblCodigoFactura.Text = dsCom.Tables[1].Rows[0]["estab"].ToString() + "-" +
                                            dsCom.Tables[1].Rows[0]["ptoEmi"].ToString() + "-" +
                                            dsCom.Tables[1].Rows[0]["secuencial"].ToString();

                    lblFechaEmision.Text = dsCom.Tables[2].Rows[0]["fechaEmision"].ToString();

                    try
                    {
                        lblDireccionEsta.Text = dsCom.Tables[1].Rows[0]["dirMatriz"].ToString();
                    }
                    catch (Exception)
                    {
                        lblDireccionEsta.Text = "";
                    }

                    lblRazonSocialCompra.Text = dsCom.Tables[1].Rows[0]["razonSocial"].ToString();
                    lblRUCProveedor.Text = dsCom.Tables[1].Rows[0]["ruc"].ToString();

                    try
                    {
                        lblDireccionComprador.Text = dsCom.Tables[2].Rows[0]["direccionComprador"].ToString();
                    }
                    catch (Exception)
                    {
                        lblDireccionComprador.Text = "";
                    }

                    lblTotalSinImpuestos.Text = dsCom.Tables[2].Rows[0]["totalSinImpuestos"].ToString();
                    lblTotalDescuentos.Text = dsCom.Tables[2].Rows[0]["totalDescuento"].ToString();
                    lblPropina.Text = dsCom.Tables[2].Rows[0]["propina"].ToString();
                    lblImporteTotal.Text = dsCom.Tables[2].Rows[0]["importeTotal"].ToString();

                    try
                    {
                        for (int i = 0; i < dsCom.Tables["campoAdicional"].Rows.Count; i++)
                        {
                            if (dsCom.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Dirección")
                                lblDireccionComprador.Text = dsCom.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (dsCom.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Email")
                                lblEmail.Text = dsCom.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (dsCom.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Teléfono")
                                lblTelefono.Text = dsCom.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();
                        }
                    }
                    catch (Exception)
                    {

                    }

                    grdDetalle.DataSource = dsCom.Tables["Detalle"];
                    grdDetalle.DataBind();

                    grdImpuestos.DataSource = dsCom.Tables["impuesto"];
                    grdImpuestos.DataBind();
                }
            }
            ModalPopupExtender6.Show();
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ARCHIVO XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ARCHIVO XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        ModalPopupExtender6.Show();
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "PROVEEDORES", "NuevaPestanaProveedor('" + lblRazonSocialCompra.Text + "','" + lblRazonSocialCompra.Text + "','" + lblDireccionComprador.Text + "','" + lblTelefono.Text + "','" + lblRUCProveedor.Text + "','" + lblEmail.Text + "','" + lblClaveAcceso.Text + "','" + "1" + "');", true);
    }

    protected void btnCargarProveedor_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        VerificaProveedor(lblRUCProveedor.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox3.ShowMessage(sMensajeError + "<br>" +
                                        "La carga del Archivo XML se ha cargado exitosamente." + "<br>" +
                                        "Pero el proveedor no se encuentran regitrado en la base de datos. Presiones OK para realizar el registro del proveedor.", sEtiqueta);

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
        else
        {
            buscaProveedor(lblRUCProveedor.Text);

            if (lblRazonSocialCompra.Text.Length != 0)
                txtNomProv2.Text = lblRazonSocialCompra.Text;

            if (lblTelefono.Text.Length != 0)
                txtTelfProv.Text = lblTelefono.Text;

            if (lblClaveAcceso.Text.Length != 0)
                txtSRIProv.Text = lblClaveAcceso.Text;

            if (lblDireccionEsta.Text.Length != 0)
                txtDirProv.Text = lblDireccionEsta.Text;


            string[] IDTransaIP = new string[2];

            char[] delimiterChars = { '-' };
            string[] words = lblCodigoFactura.Text.Split(delimiterChars);

            txtNFac1.Text = words[0];
            txtNFac2.Text = words[1];
            txtNFac3.Text = words[2];

            txtFechaFact.CalendarDate = Convert.ToDateTime(lblFechaEmision.Text);
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Compras/compras.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //if (txtCod.Text.Trim().Length > 0)
        //{
        //    elmensaje.Text = "Factura solo de lectura";
        //    return;
        //}
        if (txtNFac1.Text.Trim().Length != 3 && txtNFac2.Text.Trim().Length != 3 && txtNFac3.Text.Trim().Length != 9)
        {
            elmensaje.Text = "Numero de Factura";
            return;
        }

        if ((Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text)) >= 500)
            ModalPopupExtender2.Show();
        else
            ingGuarda();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿ Realmente desea **ELIMINAR** la Compra ?'");
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                    sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);

        DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargarDatosP_LISTADO_COMPRAS(((objUsario)Session["usuarios"]).SCodigoEmp, "1", "0",
                    ddlNomProv1.SelectedValue.ToString(), DateTime.Today.ToString(clsVariables.SFormatoFecha),
                    DateTime.Today.ToString(clsVariables.SFormatoFecha), txtCod.Text, "", out sError);

        string sFec = Convert.ToDateTime(dt.Tables[0].Rows[0]["ccom_fecha_registro"].ToString()).Day.ToString() + "/" +
                (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["ccom_fecha_registro"].ToString()).Month) + "/" +
                Convert.ToDateTime(dt.Tables[0].Rows[0]["ccom_fecha_registro"].ToString()).Year.ToString();

        
        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("nombreitem");
        dtt.Columns.Add("iva");
        dtt.Columns.Add("ret");
        dtt.Columns.Add("costototal");
        dtt.Columns.Add(" ");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            dtt.Rows.Add(dt.Tables[1].Rows[i]["nombreitem"].ToString(), dt.Tables[1].Rows[i]["iva"].ToString(), dt.Tables[1].Rows[i]["ret"].ToString(), dt.Tables[1].Rows[i]["costototal"].ToString(), " ");
            //dD += Convert.ToDecimal(dt.Tables[1].Rows[i]["valor"].ToString());
        }

        List<string> L = new List<string>();
        string s;
        string ESC = "0x1B"; //ESC byte in hex notation

        s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
        L.Add(s);
        //            s = ESC + "C"+"0x43"; //HOJA DE 33 LINEAS
        //            L.Add(s);
        s = ESC + "!" + "0x04"; //LETRA CONDENSADA
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = ("                           " + dtDatos.Tables[0].Rows[0]["empresa"].ToString());
        L.Add(s);
        s = ("Ingreso por compra :   " + txtCod.Text);
        L.Add(s);
        s = ("Fecha del Ingreso   :   " + sFec + "                  Bodega:  " + txtCodBodega.Text + "-" + ddlDesBodega.Items[ddlDesBodega.SelectedIndex].Text);
        L.Add(s);
        s = ("Proveedor           :   " + txtCodProv.Text + "-" + ddlNomProv1.Items[ddlNomProv1.SelectedIndex].Text + "               RUC : " + txtCIRUCProv.Text + "       Autorización SRI: " + dt.Tables[0].Rows[0]["ccom_num_autoriza_sri_fact"].ToString());
        L.Add(s);
        s = ("Factura             :   " + dt.Tables[0].Rows[0]["ccom_num_fac_establ"].ToString() + "-" + dt.Tables[0].Rows[0]["ccom_num_fac_puntoemite"].ToString() + "-" + dt.Tables[0].Rows[0]["ccom_num_fac_secuencia"].ToString() + "              Agencia:  " + dtDatos.Tables[0].Rows[0]["agencia"].ToString());
        L.Add(s);


        s = (" ______________________________________________________________________________________________________");
        L.Add(s);
        s = "| Descripcion  Item                                    | Tiene Iva  | Tiene Retencion |  Costo Total  |";
        L.Add(s);
        s = ("|______________________________________________________|____________|_________________|_______________|");
        L.Add(s);

        for (int i = 0; i < dtt.Rows.Count; i++)
        {
            s = "|";
            s += dtt.Rows[i]["nombreitem"].ToString().Length > (int)54 ? dtt.Rows[i]["nombreitem"].ToString().Substring(0, 54).PadRight(18) : dtt.Rows[i]["nombreitem"].ToString().PadRight(54);
            s += "|      ";
            s += dtt.Rows[i]["iva"].ToString().PadRight(6);
            s += "|";
            s += dtt.Rows[i]["ret"].ToString().PadLeft(8);
            s += "         |";
            s += Convert.ToDecimal(dtt.Rows[i]["costototal"].ToString()).ToString("###,###.00").PadLeft(10);
            s += "     |";
            L.Add(s);
        }
        for (int i = 0; i < 10 - dtt.Rows.Count; i++)
        {
            s = ("|                                                      |            |                 |               |");
            L.Add(s);
        }

        s = ("|______________________________________________________|____________|_________________|_______________|");
        L.Add(s); s = "\n\n";
        string SubTotIva = ((Convert.ToDecimal(txtSubTIVA.Text))).ToString("###,###.00");
        s = ("                                                                       SubTotal Iva :    " + SubTotIva);
        L.Add(s);
        string SubTotSinIva = ((Convert.ToDecimal(txtSubTSinIva.Text))).ToString("###,###.00");
        s = ("                                                                   SubTotal Sin Iva :    " + SubTotSinIva);
        L.Add(s);
        string ValorIva = ((Convert.ToDecimal(txtValIVA1.Text))).ToString("###,###.00");
        s = ("                                                                          Valor Iva :    " + ValorIva);
        L.Add(s);
        s = ("                                                                                    __________________");
        L.Add(s);
        string totgeneral = ((Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text))).ToString("###,###.00");
        s = ("                                                                      TOTAL GENERAL :    " + totgeneral);
        L.Add(s);
        s = ("|_____________________________________________________________________________________________________|");
        L.Add(s); s = " ";
        L.Add(s); s = " ";
        L.Add(s); s = " ";
        s = "               __________________________________                                     ";
        L.Add(s);
        s = "                    RECIBI CONFORME                                                   ";
        L.Add(s);
        s = "0x0C"; //para expulsar la hoja.
        L.Add(s);
        agregarTexto(L);
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes["src"] = "lstCompras.aspx";
        ModalPopupExtender1.Show();
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        if(lblCodigoActiva.Text == "1")
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "SALIR COMPRAS", "cancelBF();", true);//Response.Redirect("BandejaFacturasAutorizadas.aspx");

        if (lblCodigoActiva.Text == "2")
            Response.Redirect("~/AdministracionContratosProv/BandejaOrdenesPago.aspx");
    }

    protected void btnCajaChica_Click(object sender, EventArgs e)
    {
        if(txtCod.Text.Length==0)
        {
            OKMessageBox1.ShowMessage("No existe el número de la compra.");
            return;
        }

        string sTotalCompra = (Convert.ToDecimal(txtSubTIVA.Text) + Convert.ToDecimal(txtSubTSinIva.Text)).ToString();

        IframeCC.Attributes["src"] = "PopupCajaChica.aspx?sNumeroCompra=" + txtCod.Text + "&sTotalCompra=" + sTotalCompra + "&sTipo=C" + "&sAsientoContable=" + "0" + "&sPeriodoContable=" + ((objUsario)Session["usuarios"]).SCodigoPer;
        ModalPopupExtenderCC.Show();
    }

    protected void btnRide_Click(object sender, EventArgs e)
    {
        if (txtNFac1.Text.Length == 0 && txtNFac2.Text.Length == 0 && txtNFac3.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el Número de Factura.");
            return;
        }

        if (txtCodProv.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del proveedor.");
            return;
        }

        string sNumeroFactura = txtNFac1.Text + "-" + txtNFac2.Text + "-" + txtNFac3.Text;
        string sCodigoProveedor = txtCodProv.Text;

        IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroFactura=" + sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor + "&tipoFactura=" + lblTipoFactura.Text;
        ModalPopupExtender_DOCUPDF.Show();
    }

    protected void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        /*chkRet.Checked = true;
        chkRet.Enabled = false;*/

        /*if (cmbTipo.SelectedValue == "2")
        {
            chkRet.Checked = true;
            chkRet.Enabled = false;
        }
        else
        {
            chkRet.Checked = false;
            chkRet.Enabled = true;
        }*/
    }

    protected void lnkCargarXML_Click(object sender, EventArgs e)
    {
        ModalPopupExtender6.Show();
    }

    protected void btnGuardarCompra_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Hide();
        ingGuarda();
    }

    #region EXCENTO DE IVA
    protected void chkExcentoIva_CheckedChanged(object sender, EventArgs e)
    {
        txtValorExcIVA.Text = "0.00";
        txtValorExcIVA.Enabled = false;

        if (chkExcentoIva.Checked == true)
            txtValorExcIVA.Enabled = true;
        else
            txtValorExcIVA.Enabled = false;

    }
    #endregion
}
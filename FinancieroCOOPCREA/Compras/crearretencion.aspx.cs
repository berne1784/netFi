using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class crearretencion : System.Web.UI.Page
{
    string sError,PV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    
    const string CODIGO_OPCION = "crearretencion";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            try
            {
                // if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
                if (Page.Request.QueryString["codigo"] !=null)
                {
                    lblCodCompra.Text = Request["codigo"].ToString();
                    txtNumComprobante.Text = Request["numcomprobante"].ToString();
                    lblBusNumComprobante.Text = Request["numero"].ToString();
                    txtNumCasa.Text = Request["numcasa"].ToString();
                    lblMonedaRet.Text = Request["codigomoneda"].ToString();
                    txtFechaRet.Text = Convert.ToDateTime(Request["FechaRegistro"].ToString()).ToString("dd/MM/yyyy");
                    lblCodigoProveedor.Text = Request["codigoProv"].ToString();
                }
            }
            catch (Exception ex)
            {
                lblMensajeRet.Text = "" + ex;
                return;
            }
            try
            {
                //CargarDatosRetencion
                DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarRetenciones(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                       ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                       lblMonedaRet.Text,lblCodCompra.Text,out PV_Error, out sError); //txtNumComprobante.Text cabiado por lblBusNumComprobante.Text
                if (sError.Length != 0)
                {
                    lblMensajeRet.Text = "ERROR..." + sError;
                    return;
                }

                if (PV_Error.Length != 0)
                {
                    lblMensajeRet.Text = PV_Error;
                    return;
                }

                grdRetencionBus.DataSource = dt.Tables[0];
                grdRetencionBus.DataBind();
                if (dt.Tables[0].Rows.Count == 0)
                {
                    cmdNuevoRet_Click(null, null);

                    txtEstablecimiento.Text = "000";
                    txtPuntoEmision.Text = "000";
                    txtSecuencial.Text = "000000000";

                    txtNumeroDocumento.Text = Request["numero"].ToString();//
                    txtNumAutComp.Text = Request["numAuto"].ToString();
                    txtRazonSocial.Text = Request["razonsocial"].ToString();
                    txtNumCalle.Text = Request["calle"].ToString();
                    txtTelefono.Text = Request["telefono"].ToString();
                    txtNumCasa.Text = Request["numcasa"].ToString();
                    txtNumIdentificacion.Text = Request["ruc"].ToString();
                    lblConIva.Text = Request["coniva"].ToString();
                    lblValorIva.Text = Request["iva"].ToString();
                    lblSinIva.Text = Request["siniva"].ToString();
                    txtConceptoRet.Text = "POR COMPRA # " + lblCodCompra.Text + " " + txtRazonSocial.Text + " " + txtNumeroDocumento.Text;
                    //txtFechaRet.Text = Convert.ToDateTime(Request["FechaRegistro"].ToString()).ToString("dd/MM/yyyy"); ;


                    if (txtNumIdentificacion.Text.Trim().Length > 10)
                        optIdentificacion.SelectedValue = "0";
                    else
                        optIdentificacion.SelectedValue = "1";
                    if (Request["estado"].ToString().Equals("A") || Request["estado"].ToString().Equals("I"))
                    {
                        cmdEliminarRetencion.Visible = false;
                        cmdGrabarRetencion.Visible = false;
                    }
                    else
                    {
                        cmdEliminarRetencion.Visible = true;
                        cmdGrabarRetencion.Visible = true;
                    }

                    listaRetenProv(lblCodigoProveedor.Text, lblCodCompra.Text, out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                    //CargarDatosRetencion
                    CargarRetenciones(dt.Tables[0].Rows[0]["ret_numero"].ToString());
                }

            }
            catch (Exception ex)
            {
                lblMensajeRet.Text = "" + ex;
            }


            try
            {
                DataSet dt1 = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosTiposRetencion(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                       ((objUsario)Session["usuarios"]).SCodSuc, "TIPO", "", out sError);
                if (sError.Length != 0)
                {
                    lblMensajeRet.Text = "ERROR...CARGAR TIPOS DE RETENCIÓN..."+sError;
                    return;
                }
                cmbTipos.DataValueField = "ret_tipo";
                cmbTipos.DataTextField = "ret_tipo";
                cmbTipos.DataSource = dt1.Tables[0];
                cmbTipos.DataBind();
                cmbTipos_SelectedIndexChanged(null, null);

                cmbDocumento.DataValueField = "codigo_tipo_comprobante";
                DataSet dt2 = (new clsTipoComprobante((objGeneral)Session["servidor"])).CargarDatosTipoComprobantes("", "", out sError);
                if (sError.Length != 0)
                {
                    lblMensajeRet.Text = "ERROR... CARGAR TIPOS COMPROBANTES..." + sError;
                    return;
                }
                cmbDocumento.DataTextField = "descripcion";
                cmbDocumento.DataSource = dt2.Tables[0];
                cmbDocumento.DataBind();
                cmbDocumento_SelectedIndexChanged(null, null);
                pnlimpRetencion.Visible = false;
                divDetalle.Visible = true;
                divBases.Visible = true;
                divCabecera.Visible = true;
                txtFechaRet.Attributes.Add("readonly", "readonly");

                cmbDocumento.SelectedValue = Request["TipDoc"].ToString();
                cmbDocumento_SelectedIndexChanged(null, null);

                txtEstablecimiento.Focus();
            }
            catch (Exception ex)
            {
                lblMensajeRet.Text = "" + ex;
            }
        }
    }

    private void listaRetenProv(string codigoProveedor, string numeroCompra, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, tipoRetencion = "", descripcionRet = "";
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).datosRetencion(codigoProveedor,numeroCompra, ((objUsario)Session["usuarios"]).SCodigoPer, "0", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ViewState["detalleRetencion"] == null)
                        {
                            dtDatos.detalleRetencionDataTable dtDetalle1 = new dtDatos.detalleRetencionDataTable();
                            ViewState.Add("detalleRetencion", dtDetalle1);
                        }

                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            //--codigo_tipo_iva
                            if (ds.Tables[1].Rows[i]["ret_tipo"].ToString() == "RF" && ds.Tables[1].Rows[i]["codigo_tipo_iva"].ToString() == "B")
                            {
                                if (Convert.ToDecimal(ds.Tables[0].Rows[0]["total_bienes"].ToString()) != 0)
                                {
                                    txtBaseRet.Text = ds.Tables[0].Rows[0]["total_bienes"].ToString();
                                    txtProcRet.Text = ds.Tables[1].Rows[i]["ret_porcentaje"].ToString();
                                    txtCodigoClase.Text = ds.Tables[1].Rows[i]["ret_clase"].ToString();
                                    tipoRetencion = ds.Tables[1].Rows[i]["ret_tipo"].ToString();
                                    descripcionRet = ds.Tables[1].Rows[i]["ret_descripcion"].ToString();
                                }
                            }

                            //--codigo_tipo_iva
                            if (ds.Tables[1].Rows[i]["ret_tipo"].ToString() == "RF" && ds.Tables[1].Rows[i]["codigo_tipo_iva"].ToString() == "S")
                            {
                                if (Convert.ToDecimal(ds.Tables[0].Rows[0]["total_servicios"].ToString()) != 0)
                                {
                                    txtBaseRet.Text = ds.Tables[0].Rows[0]["total_servicios"].ToString();
                                    txtProcRet.Text = ds.Tables[1].Rows[i]["ret_porcentaje"].ToString();
                                    txtCodigoClase.Text = ds.Tables[1].Rows[i]["ret_clase"].ToString();
                                    tipoRetencion = ds.Tables[1].Rows[i]["ret_tipo"].ToString();
                                    descripcionRet = ds.Tables[1].Rows[i]["ret_descripcion"].ToString();
                                }
                            }

                            if (ds.Tables[1].Rows[i]["ret_tipo"].ToString() == "RI")
                            {
                                if (Convert.ToDecimal(ds.Tables[0].Rows[0]["total_iva"].ToString()) != 0)
                                {
                                    txtBaseRet.Text = ds.Tables[0].Rows[0]["total_iva"].ToString();
                                    txtProcRet.Text = ds.Tables[1].Rows[i]["ret_porcentaje"].ToString();
                                    txtCodigoClase.Text = ds.Tables[1].Rows[i]["ret_clase"].ToString();
                                    tipoRetencion = ds.Tables[1].Rows[i]["ret_tipo"].ToString();
                                    descripcionRet = ds.Tables[1].Rows[i]["ret_descripcion"].ToString();
                                }
                                else
                                {
                                    if (ds.Tables[1].Rows[i]["ret_tipo"].ToString() == "RI" && ds.Tables[1].Rows[i]["codigo_tipo_iva"].ToString() == "B")
                                    {
                                        txtBaseRet.Text = ds.Tables[0].Rows[0]["iva_bienes"].ToString();
                                        txtProcRet.Text = ds.Tables[1].Rows[i]["ret_porcentaje"].ToString();
                                        txtCodigoClase.Text = ds.Tables[1].Rows[i]["ret_clase"].ToString();
                                        tipoRetencion = ds.Tables[1].Rows[i]["ret_tipo"].ToString();
                                        descripcionRet = ds.Tables[1].Rows[i]["ret_descripcion"].ToString();
                                    }

                                    if (ds.Tables[1].Rows[i]["ret_tipo"].ToString() == "RI" && ds.Tables[1].Rows[i]["codigo_tipo_iva"].ToString() == "S")
                                    {
                                        txtBaseRet.Text = ds.Tables[0].Rows[0]["iva_servicios"].ToString();
                                        txtProcRet.Text = ds.Tables[1].Rows[i]["ret_porcentaje"].ToString();
                                        txtCodigoClase.Text = ds.Tables[1].Rows[i]["ret_clase"].ToString();
                                        tipoRetencion = ds.Tables[1].Rows[i]["ret_tipo"].ToString();
                                        descripcionRet = ds.Tables[1].Rows[i]["ret_descripcion"].ToString();
                                    }
                                }
                            }

                            try
                            {
                                txtValorRet.Text = ((Convert.ToDecimal(txtBaseRet.Text) * Convert.ToDecimal(txtProcRet.Text)) / 100).ToString("###,###.00");
                            }
                            catch (Exception ex)
                            {
                                txtValorRet.Text = "0";
                            }

                            if (Convert.ToDecimal(txtValorRet.Text) > 0)
                            {
                                if (txtCodigoClase.Text.Trim().Length > 0 && txtBaseRet.Text.Trim().Length > 0 && txtProcRet.Text.Trim().Length > 0 && txtValorRet.Text.Trim().Length > 0)
                                {
                                    Decimal dValor, dBase, dPorc;
                                    try
                                    {
                                        dBase = Convert.ToDecimal(txtBaseRet.Text);
                                        dPorc = Convert.ToDecimal(txtProcRet.Text);
                                        dValor = Convert.ToDecimal(txtValorRet.Text);
                                    }
                                    catch
                                    {
                                        lblMensajeRet.Text = "Ingrese Solo Valores Numericos";
                                        return;
                                    }

                                    DataTable dtDetalle = (DataTable)ViewState["detalleRetencion"];
                                    dtDetalle.Rows.Add(tipoRetencion,
                                                       txtCodigoClase.Text,
                                                       descripcionRet,
                                                       txtBaseRet.Text,
                                                       txtProcRet.Text,
                                                       txtValorRet.Text
                                                       );
                                    decimal dTotal = 0;
                                    for (int j = 0; j < dtDetalle.Rows.Count; j++)
                                    {
                                        dTotal += Convert.ToDecimal(dtDetalle.Rows[j]["Valor"].ToString());
                                    }
                                    lblTotalRet.Text = dTotal.ToString();
                                    ViewState["detalleRetencion"] = dtDetalle;
                                    grdDetalleRet.DataSource = dtDetalle;
                                    grdDetalleRet.DataBind();
                                    txtBaseRet.Text = "";

                                    txtBaseRet_TextChanged(null, null);
                                }
                                else
                                    lblMensajeRet.Text = "Verificar Datos Mal Ingresados";
                            }
                        }
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD :  LISTA RETENCIONES";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR :  LISTA RETENCIONES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception :  LISTA RETENCIONES";
            mensajeError = "" + ex;
        }
    }

    protected void grdRetencionBus_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdRetencionBus.Rows[rowNum].FindControl("lblCodigoRetBus")).Text;
            CargarRetenciones(sCodigo);
            pnlimpRetencion.Visible = false;
        }
    }
    void CargarRetenciones(string sCodigo)
    {
        try
        {
            //CargarDatosRetencion
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarRetenciones(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                   ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                   lblMonedaRet.Text,lblCodCompra.Text,out PV_Error, out sError); //txtNumComprobante.Text cabiado por lblBusNumComprobante.Text 
            if (sError.Length != 0)
            {
                lblMensajeRet.Text = "ERROR..." + sError;
                return;
            }

            if (PV_Error.Length != 0)
            {
                lblMensajeRet.Text = PV_Error;
                return;
            }


            txtNumComprobante.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
            txtNumRetencion.Text = dt.Tables[0].Rows[0]["ret_numero"].ToString();
            //txtNumRetDoc.Text = dt.Tables[0].Rows[0]["numero_retencion_documento"].ToString();
            txtNumAutComp.Text = dt.Tables[0].Rows[0]["num_autorizacion_comp"].ToString();
            txtNumAutRet.Text = dt.Tables[0].Rows[0]["num_autorizacion_retencion"].ToString();
            txtConceptoRet.Text = dt.Tables[0].Rows[0]["ret_concepto"].ToString();
            //txtFechaRet_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["ret_fecha"].ToString());
            txtFechaRet.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["ret_fecha"].ToString()).ToString("dd/MM/yyyy");
           
            txtRazonSocial.Text = dt.Tables[0].Rows[0]["ret_razsoc"].ToString();
            txtNumCalle.Text = dt.Tables[0].Rows[0]["ret_calle"].ToString();
            txtNumCasa.Text = dt.Tables[0].Rows[0]["ret_ncasa"].ToString();
            txtTelefono.Text = dt.Tables[0].Rows[0]["ret_telefono"].ToString();
            optIdentificacion.SelectedValue = dt.Tables[0].Rows[0]["ret_tipcirucpas"].ToString();
            txtNumIdentificacion.Text = dt.Tables[0].Rows[0]["ret_identif"].ToString();
            cmbDocumento.SelectedValue = dt.Tables[0].Rows[0]["ret_tipfacliqnot"].ToString();
            cmbDocumento_SelectedIndexChanged(null, null);
            txtNumeroDocumento.Text = dt.Tables[0].Rows[0]["ret_factura"].ToString();
            txtPais.Text = dt.Tables[0].Rows[0]["ret_pais"].ToString();
            txtProvincia.Text = dt.Tables[0].Rows[0]["ret_provincia"].ToString();
            txtCiudad.Text = dt.Tables[0].Rows[0]["ret_ciudad"].ToString();
            txtCanton.Text = dt.Tables[0].Rows[0]["ret_canton"].ToString();
            lblEstadoRetencion.Text = dt.Tables[0].Rows[0]["ret_estado"].ToString().Equals("A") ? "ANULADO" : "NORMAL";
            
            txtEstablecimiento.Text = dt.Tables[0].Rows[0]["NUMERO_RETENCION_DOCUMENTO"].ToString().Substring(0,3);
            txtPuntoEmision.Text = dt.Tables[0].Rows[0]["NUMERO_RETENCION_DOCUMENTO"].ToString().Substring(3, 3);
            txtSecuencial.Text = dt.Tables[0].Rows[0]["NUMERO_RETENCION_DOCUMENTO"].ToString().Substring(6);


            if (dt.Tables[0].Rows[0]["ret_estado"].ToString().Equals("A"))
            {
                cmdGrabarRetencion.Visible = false;
                cmdEliminarRetencion.Visible = false;
            }
            else
            {
                if (Request["estado"].ToString().Equals("A") || Request["estado"].ToString().Equals("I"))
                {
                    cmdEliminarRetencion.Visible = false;
                    cmdGrabarRetencion.Visible = false;
                }
                else
                {
                    cmdEliminarRetencion.Visible = true;
                    cmdGrabarRetencion.Visible = true;
                }
            }
            dtDatos.detalleRetencionDataTable dtDetalle = new dtDatos.detalleRetencionDataTable();
            dtDetalle.Merge(dt.Tables[1]);
            ViewState.Add("detalleRetencion", dtDetalle);
            grdDetalleRet.DataSource = dtDetalle;
            grdDetalleRet.DataBind();
            decimal dTotal = 0;
            for (int i = 0; i < dtDetalle.Rows.Count; i++)
            {
                dTotal += Convert.ToDecimal(dtDetalle.Rows[i]["Valor"].ToString());
            }
            lblTotalRet.Text = dTotal.ToString("###,##0.00");
        }
        catch (Exception ex)
        {
            lblMensajeRet.Text = "" + ex;
        }
    }
    protected void cmdNuevoRet_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosNuevosRetencion(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                       ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length != 0)
            {
                lblMensajeRet.Text = "ERROR... CARGAR DATOS NUEVOS RETENCION.." + sError;
                return;
            }
            dtDatos.detalleRetencionDataTable dtDetalle = new dtDatos.detalleRetencionDataTable();
            ViewState.Add("detalleRetencion", dtDetalle);
            grdDetalleRet.DataSource = dtDetalle;
            grdDetalleRet.DataBind();
            txtNumRetencion.Text = "NEW";
            //txtEstablecimiento.Text = dt.Tables[0].Rows[0]["numret"].ToString();  
            txtNumAutComp.Text = "";
            txtNumAutRet.Text = "";
            txtConceptoRet.Text = "";
            //txtFechaRet_CalendarExtender.SelectedDate = DateTime.Now;
            txtRazonSocial.Text = "";
            txtNumCalle.Text = "";
            txtNumCasa.Text = "";
            txtTelefono.Text = "";
            optIdentificacion.SelectedIndex = 0;
            txtNumIdentificacion.Text = "";
            txtCodigoDocumento.Text = "";
            txtNumeroDocumento.Text = "";
            txtPais.Text = dt.Tables[0].Rows[0]["pais"].ToString();
            txtProvincia.Text = dt.Tables[0].Rows[0]["provincia"].ToString();
            txtCiudad.Text = dt.Tables[0].Rows[0]["ciudad"].ToString();
            txtCanton.Text = dt.Tables[0].Rows[0]["canton"].ToString();
            lblTotalRet.Text = "";
            lblEstadoRetencion.Text = "NORMAL";
            cmbDocumento.SelectedIndex = 0;
            cmbDocumento_SelectedIndexChanged(null, null);
            cmdGrabarRetencion.Visible = true;
            cmdEliminarRetencion.Visible = true;
            pnlimpRetencion.Visible = false;
        }
        catch (Exception ex)
        {
            lblMensajeRet.Text = "" + ex;
        }
    }
    protected void cmbTipos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet dt1 = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosTiposRetencion(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                           ((objUsario)Session["usuarios"]).SCodSuc, "CLASE", cmbTipos.SelectedValue.ToString(), out sError);
            if (sError.Length != 0)
            {
                lblMensajeRet.Text = "ERROR..." + sError;
                return;
            }
            if (ViewState["tablatiporetencion"] == null)
                ViewState.Add("tablatiporetencion", dt1.Tables[0]);
            else
                ViewState["tablatiporetencion"] = dt1.Tables[0];
            cmbClase.DataValueField = "ret_clase";
            cmbClase.DataTextField = "descripcion";
            cmbClase.DataSource = dt1.Tables[0];
            cmbClase.DataBind();
            cmbClase_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            lblMensajeRet.Text = "" + ex;
        }
    }
    protected void txtCodigoClase_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbClase.SelectedValue = txtCodigoClase.Text;
            cmbClase_SelectedIndexChanged(null, null);
            lblMensajeClaseRet.Text = "";
        }
        catch
        {
            lblMensajeClaseRet.Text = "No Existe la Retención";
            cmbClase.SelectedIndex = 0;
            cmbClase_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbClase_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoClase.Text = cmbClase.SelectedValue.ToString();
        DataTable dtt = (DataTable)ViewState["tablatiporetencion"];
        txtProcRet.Text = dtt.Rows[cmbClase.SelectedIndex]["ret_porcentaje"].ToString();
        try
        {
            //txtValorRet.Text = (Convert.ToDecimal(txtBaseRet.Text) * Convert.ToDecimal(txtProcRet.Text)).ToString(); 
            txtValorRet.Text = ((Convert.ToDecimal(txtBaseRet.Text) * Convert.ToDecimal(txtProcRet.Text) / 100)).ToString("###,###.00");
        }
        catch
        {
            txtValorRet.Text = "0";
            txtBaseRet.Text = "";
        }
    }
    protected void txtBaseRet_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtValorRet.Text = ((Convert.ToDecimal(txtBaseRet.Text) * Convert.ToDecimal(txtProcRet.Text)) / 100).ToString("###,###.00");
        }
        catch
        {
            txtValorRet.Text = "0";
            txtBaseRet.Text = "";
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (ViewState["detalleRetencion"] == null)
        {
            dtDatos.detalleRetencionDataTable dtDetalle1 = new dtDatos.detalleRetencionDataTable();
            ViewState.Add("detalleRetencion", dtDetalle1);
        }

        if (txtCodigoClase.Text.Trim().Length > 0 && txtBaseRet.Text.Trim().Length > 0 && txtProcRet.Text.Trim().Length > 0 && txtValorRet.Text.Trim().Length > 0)
        {
            Decimal dValor,dBase,dPorc;
            try
            {
                dBase = Convert.ToDecimal(txtBaseRet.Text);
                dPorc = Convert.ToDecimal(txtProcRet.Text);
                dValor = Convert.ToDecimal(txtValorRet.Text);
            }
            catch
            {
                lblMensajeRet.Text = "Ingrese Solo Valores Numericos";
                return;
            }

            DataTable dtDetalle = (DataTable)ViewState["detalleRetencion"];
            dtDetalle.Rows.Add(cmbTipos.SelectedValue.ToString(), txtCodigoClase.Text, cmbClase.SelectedItem.Text, txtBaseRet.Text, txtProcRet.Text, txtValorRet.Text);
            decimal dTotal = 0;
            for (int i = 0; i < dtDetalle.Rows.Count; i++)
            {
                dTotal += Convert.ToDecimal(dtDetalle.Rows[i]["Valor"].ToString());
            }
            lblTotalRet.Text = dTotal.ToString();
            ViewState["detalleRetencion"] = dtDetalle;
            grdDetalleRet.DataSource = dtDetalle;
            grdDetalleRet.DataBind();
            txtBaseRet.Text = "";
            txtBaseRet_TextChanged(null, null);
        }
        else
            lblMensajeRet.Text = "Verificar Datos Mal Ingresados";
    }
    protected void cmdGrabarRetencion_Click(object sender, EventArgs e)
    {
        /*if (txtNumAutComp.Text.Trim().Length != 10)
        {
            lblMensajeRet.Text = "# Autorización Comprobante 10 Caracteres";
            return;
        }
        if (txtNumAutRet.Text.Trim().Length != 10)
        {
            lblMensajeRet.Text = "# Autorización Retención 10 Caracteres";
            return;
        }
        */
        if (optIdentificacion.SelectedValue.Equals("1"))
        {
            if (txtNumIdentificacion.Text.Trim().Length != 10)
            {
                lblMensajeRet.Text = "# Cedula tiene que ser 10 caracteres";
                return;
            }
            else
            {
                if (!(new clsComun()).comprobar_cedula(txtNumIdentificacion.Text))
                {
                    lblMensajeRet.Text = "# Cedula no es Valida";
                    return;
                }
            }
        }
        else
            if (optIdentificacion.SelectedValue.Equals("0"))
            {
                string spverr;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                if (txtNumIdentificacion.Text.Trim().Length <= 10)
                {

                    try
                    {
                        bool b = (new clsComprobantes(objGen)).ValidaRUC_ID(txtNumIdentificacion.Text, out spverr, out sError);

                        if (spverr.Trim().Length != 0)
                        {
                            lblMensajeRet.Text = (spverr);
                            return;
                        }
                        if (sError.Length != 0)
                        {
                            lblMensajeRet.Text = (sError);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        lblMensajeRet.Text = "" + ex;
                    }
                }
                else
                {
                    try
                    {
                        //VALIDA RUC
                        bool b = (new clsComprobantes(objGen)).ValidaRUC_ID(txtNumIdentificacion.Text, out spverr, out sError);

                        if (spverr.Trim().Length != 0)
                        {
                            lblMensajeRet.Text = (spverr);
                            return;
                        }

                        if (sError.Length != 0)
                        {
                            lblMensajeRet.Text = (sError);
                            return;
                        }
                        //if (!(new clsComun()).comprobar_cedula(txtNumIdentificacion.Text.Substring(0, 9)))
                        //{
                        //    lblMensajeRet.Text = "# Ruc no es Valida";
                        //    return;
                        //}
                    }
                    catch (Exception ex)
                    {
                        lblMensajeRet.Text = "" + ex;
                    }
                }
            }

        txtFechaRet_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaRet.Text);
        DateTime sFecha = txtFechaRet_CalendarExtender.SelectedDate.Value;
        string sNumeroRetencion;
        string sRucCed=optIdentificacion.SelectedValue;
        string sNum, sMensaje, sEstado = "";
        sNumeroRetencion= txtEstablecimiento.Text+txtPuntoEmision.Text+txtSecuencial.Text;
        if (lblEstadoRetencion.Text.Equals("NORMAL"))
            sEstado = "N";
        if ((new clsComprobantes((objGeneral)Session["servidor"])).GrabarDatosRetencion(txtNumComprobante.Text, ((objUsario)Session["usuarios"]).SCodigoPer, lblMonedaRet.Text, txtRazonSocial.Text, txtPais.Text,
                                                                            txtProvincia.Text, txtCiudad.Text, txtCanton.Text, txtNumCalle.Text, txtNumCasa.Text,
                                                                            txtNumIdentificacion.Text, txtNumeroDocumento.Text, txtConceptoRet.Text, txtTelefono.Text,
                                                                            sFecha.ToString(), sRucCed, txtCodigoDocumento.Text, sEstado,
                                                                            ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                            txtNumRetencion.Text, txtNumAutComp.Text, sNumeroRetencion, txtNumAutRet.Text, lblCodCompra.Text, "GRABAR",
                                                                            (DataTable)ViewState["detalleRetencion"], out sNum,lblCodCompra.Text, out sMensaje,out PV_Error, out sError))
        {
            if (PV_Error.Length != 0)
            {
                lblMensajeRet.Text = PV_Error;
                return;
            }
            if (sError.Length != 0)
            {
                lblMensajeRet.Text="ERROR..." + sError; 
                return;
            }
            txtNumRetencion.Text = sNum;
            lblMensajeRet.Text = sMensaje;
            DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarRetenciones(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                   ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                   lblMonedaRet.Text,lblCodCompra.Text,out PV_Error, out sError); // txtNumComprobante.Text cabiado por lblBusNumComprobante.Text
            if (PV_Error.Length != 0)
            {
                lblMensajeRet.Text = PV_Error;
                return;
            }

            if (sError.Length != 0)
            {
                lblMensajeRet.Text = "ERROR..." + sError;
                return;
            }
            if (dt.Tables[0].Rows.Count != 0)
            {
                grdRetencionBus.DataSource = dt.Tables[0];
                grdRetencionBus.DataBind();
            }
            else
            {
                grdRetencionBus.DataSource = null;
                grdRetencionBus.DataBind();
            }
        }
        else
        {
            lblMensajeRet.Text = sError; 
        }
    }
    protected void txtCodigoDocumento_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbDocumento.SelectedValue = txtCodigoDocumento.Text;
            lblMensajeDocumento.Text = "";
        }
        catch
        {
            lblMensajeDocumento.Text = "";
            cmbDocumento.SelectedIndex = 0;            
        }
        cmbDocumento_SelectedIndexChanged(null, null);
    }
    protected void cmbDocumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoDocumento.Text = cmbDocumento.SelectedValue.ToString();
    }
    protected void cmdImprimirRet_Click(object sender, EventArgs e)
    {
        frameImprRete.Attributes["src"] = "printpdf.aspx?pagina=printpdfretencion.aspx&hoja=H&parametros={moneda=" + lblMonedaRet.Text + "^numcomprobante=" +
                                                        txtNumComprobante.Text + "^numretencion=" + txtNumRetencion.Text + "}";
        pnlimpRetencion.Visible = true;

        divDetalle.Visible = false;
        divBases.Visible = false;
        divCabecera.Visible = false;
    }
    protected void cmdEliminarRetencion_Click(object sender, EventArgs e)
    {
        string sNum, sMensaje;
        if ((new clsComprobantes((objGeneral)Session["servidor"])).GrabarDatosRetencion(txtNumComprobante.Text, ((objUsario)Session["usuarios"]).SCodigoPer, lblMonedaRet.Text, "", "",
                                                                    "", "", "", "", "", "", "", "", "", DateTime.Now.ToString(), "0", "0", "",
                                                                    ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                    txtNumRetencion.Text, "", "", "", lblCodCompra.Text, "ELIMINAR",
                                                                    (DataTable)ViewState["detalleRetencion"], out sNum,lblCodCompra.Text, out sMensaje,out PV_Error, out sError))
        {
            if (PV_Error.Length == 0)
            {
                txtNumRetencion.Text = sNum;
                lblMensajeRet.Text = sMensaje;
                DataSet dt = (new clsComprobantes((objGeneral)Session["servidor"])).CargarRetenciones(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                       ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                       lblMonedaRet.Text, lblCodCompra.Text, out PV_Error, out sError);// txtNumComprobante.Text cambiado por lblBusNumComprobante.Text
                if (PV_Error.Length != 0)
                {
                    lblMensajeRet.Text = "MENSAJE BD : RECUPERAR RETENCIÓN<br>" + PV_Error;
                    return;
                }

                if (sError.Length != 0)
                {
                    lblMensajeRet.Text = "ERROR : RECUPERAR RETENCIÓN<br>" + sError;
                    return;
                }

                if (dt.Tables[0].Rows.Count != 0)
                {
                    grdRetencionBus.DataSource = dt.Tables[0];
                    grdRetencionBus.DataBind();
                    cmdGrabarRetencion.Visible = false;
                    cmdEliminarRetencion.Visible = false;
                    CargarRetenciones(txtNumRetencion.Text);
                }
                else
                {
                    cmdNuevoRet_Click(null, null);

                    txtNumeroDocumento.Text = Request["numero"].ToString();//
                    txtNumAutComp.Text = Request["numAuto"].ToString();
                    txtRazonSocial.Text = Request["razonsocial"].ToString();
                    txtNumCalle.Text = Request["calle"].ToString();
                    txtTelefono.Text = Request["telefono"].ToString();
                    txtNumCasa.Text = Request["numcasa"].ToString();
                    txtNumIdentificacion.Text = Request["ruc"].ToString();
                    lblConIva.Text = Request["coniva"].ToString();
                    lblValorIva.Text = Request["iva"].ToString();
                    lblSinIva.Text = Request["siniva"].ToString();
                    txtConceptoRet.Text = "POR COMPRA # " + lblCodCompra.Text + " " + txtRazonSocial.Text + " " + txtNumeroDocumento.Text;
                    //txtFechaRet.Text = Convert.ToDateTime(Request["FechaRegistro"].ToString()).ToString("dd/MM/yyyy"); ;


                    if (txtNumIdentificacion.Text.Trim().Length > 10)
                        optIdentificacion.SelectedValue = "0";
                    else
                        optIdentificacion.SelectedValue = "1";
                    if (Request["estado"].ToString().Equals("A") || Request["estado"].ToString().Equals("I"))
                    {
                        cmdEliminarRetencion.Visible = false;
                        cmdGrabarRetencion.Visible = false;
                    }
                    else
                    {
                        cmdEliminarRetencion.Visible = true;
                        cmdGrabarRetencion.Visible = true;
                    }

                    txtEstablecimiento.Text = null;
                    txtPuntoEmision.Text = null;
                    txtSecuencial.Text = null;
                }
            }
            else
            {
                lblMensajeRet.Text = "MENSAJE BD : ELIMINAR<br>" + PV_Error;
            }
        }
        else
        {
            lblMensajeRet.Text = "ERROR : ELIMINAR<br>" + sError;
        }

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

    protected void cmdImprimirRet0_Click(object sender, EventArgs e)
    {
        DataSet dtDatos = (new clsImpresiones((objGeneral)Session["servidor"])).
                            sacarEmpresaSusursalAgenciaUsuarioPeriodo(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);


        //lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dtr = (new clsComprobantes((objGeneral)Session["servidor"])).CargarRetenciones(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                               lblMonedaRet.Text,lblCodCompra.Text,out PV_Error, out sError); //txtNumComprobante.Text cambiado por lblBusNumComprobante.Text
        if (PV_Error.Length != 0)
        {
            lblMensajeRet.Text = PV_Error;
            return;
        }

        if (sError.Length != 0)
        {
            lblMensajeRet.Text = sError;
            return;
        }


        string sFec = Convert.ToDateTime(dtr.Tables[0].Rows[0]["ret_fecha"].ToString()).Day.ToString() + "/" +
                        (new clsComun()).DevolverMes(Convert.ToDateTime(dtr.Tables[0].Rows[0]["ret_fecha"].ToString()).Month) + "/" +
                        Convert.ToDateTime(dtr.Tables[0].Rows[0]["ret_fecha"].ToString()).Year.ToString();

        string sComp = "";
        string sRaz = "";
        string sCedu = "";

        sComp += "Periodo Fiscal: " + dtr.Tables[0].Rows[0]["per_codigo"].ToString() + "                              Factura: " + dtr.Tables[0].Rows[0]["ret_factura"].ToString() + "        Fecha: " + sFec;// dtr.Tables[0].Rows[0]["ret_fecha"].ToString();
        sRaz += "Nombre o Razón Social: " + dtr.Tables[0].Rows[0]["ret_razsoc"].ToString();
        sCedu += "C.I. / RUC : " + dtr.Tables[0].Rows[0]["ret_identif"].ToString() + "                             Teléfonos: " + dtr.Tables[0].Rows[0]["ret_telefono"].ToString();

        decimal dH = 0, dD = 0;

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("clase");
        dtt.Columns.Add("descripcion");
        dtt.Columns.Add("monto");
        dtt.Columns.Add("porcentaje");
        dtt.Columns.Add("valoret");
        dtt.Columns.Add(" ");

        for (int i = 0; i < dtr.Tables[1].Rows.Count; i++)
        {
            dtt.Rows.Add(dtr.Tables[1].Rows[i]["clase"].ToString(), dtr.Tables[1].Rows[i]["descripcion"].ToString(), dtr.Tables[1].Rows[i]["base"].ToString(), dtr.Tables[1].Rows[i]["porcentaje"].ToString(), dtr.Tables[1].Rows[i]["valor"].ToString(), " ");
            dD += Convert.ToDecimal(dtr.Tables[1].Rows[i]["valor"].ToString());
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
        s = (" ");
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = (" ");
        L.Add(s);
        s = ("" + sComp);
        L.Add(s);
        s = ("" + sRaz);
        L.Add(s);
        s = ("" + sCedu);
        L.Add(s);
        s = " ";//elije recibo en TMU
        L.Add(s);
        s = (" ______________________________________________________________________________________________________________________");
        L.Add(s);
        s = "| Clase    | Concepto                                                |  Monto a aplicar |  Porcentaje | Valor Retenido |";
        L.Add(s);
        s = ("|__________|_________________________________________________________|__________________|_____________|________________|");
        L.Add(s);

        for (int i = 0; i < dtt.Rows.Count; i++)
        {
            s = "|";
            s += dtt.Rows[i]["Clase"].ToString().PadRight(10);
            s += "|";
            s += dtt.Rows[i]["Descripcion"].ToString().Length > (int)57 ? dtt.Rows[i]["Descripcion"].ToString().Substring(0, 57).PadRight(27) : dtt.Rows[i]["Descripcion"].ToString().PadRight(57);
            s += "|";
            s += dtt.Rows[i]["Monto"].ToString().PadLeft(9);
            s += "         |";
            s += dtt.Rows[i]["Porcentaje"].ToString().PadLeft(8);
            s += "     |";
            s += dtt.Rows[i]["valoret"].ToString().PadLeft(8);
            s += "        |";
            L.Add(s);
        }
        for (int i = 0; i < 10 - dtt.Rows.Count; i++)
        {
            s = ("|          |                                                         |                  |             |                |");
            L.Add(s);
        }

        s = ("|__________|_________________________________________________________|__________________|_____________|________________|");
        L.Add(s); s = "\n\n";
        //lblTotalRet.Text += Convert.ToDecimal(lblTotalRet.Text).ToString();
        s = ("|          |                                 TOTAL RETENCIONES:      |                  |             |      " + lblTotalRet.Text + "    |");
        L.Add(s);
        s = ("|__________|_________________________________________________________|__________________|_____________|________________|");
        L.Add(s); s = " ";
        L.Add(s); s = " ";
        L.Add(s); s = " ";
        s = "               __________________________________                     __________________________________                 ";
        L.Add(s);
        s = "                    AGENTE DE RETENCIóN                                   RECEPTOR DEL COMPROBANTE                       ";
        L.Add(s);

        s = "0x0C"; //para expulsar la hoja.
        L.Add(s);
        agregarTexto(L);
    }
    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }
    protected void grdDetalleRet_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminarRete")
        {
            //ViewState.Add("detalleRetencion", dtDetalle1);
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dt = (DataTable)ViewState["detalleRetencion"];
            dt.Rows.RemoveAt(rowNum);
            ViewState.Add("detalleRetencion", dt);
            grdDetalleRet.DataSource = dt;
            grdDetalleRet.DataBind();
        }
    }

    protected void txtEstablecimiento_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargarNroDocumento(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length != 0)
            {
                lblMensajeRet.Text = "ERROR... CARGAR NUMERO DE DOCUMENTO..." + sError;
                return;
            }

            if (dt.Tables[0].Rows.Count > 0)
            {
                txtPuntoEmision.Text = dt.Tables[0].Rows[0]["punto_emision"].ToString();
                txtSecuencial.Text = dt.Tables[0].Rows[0]["secuencial"].ToString();
            }
            else
            {
                txtPuntoEmision.Text = null;
                txtSecuencial.Text = null;
 
            }
            //  txtNumAutComp.Text = txtEstablecimiento.Text + "-" + txtPuntoEmision.Text + "-" + txtSecuencial.Text;
        }
        catch (Exception ex)
        {
            lblMensajeRet.Text = "" + ex;
        }

    }

    protected void txtSecuencial_TextChanged(object sender, EventArgs e)
    {
        txtSecuencial.Text = txtSecuencial.Text.PadLeft(9, '0');
    }

    protected void lnkCerrarPDF_Click(object sender, EventArgs e)
    {
        pnlimpRetencion.Visible = false;

        divDetalle.Visible = true;
        divBases.Visible = true;
        divCabecera.Visible = true;
    }
}
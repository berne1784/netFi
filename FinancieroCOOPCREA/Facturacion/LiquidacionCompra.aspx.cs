using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeValidacion;
using CapaDeDatosCompras;

public partial class Facturacion_LiquidacionCompra : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sAccion;
    string sPerCodigo;
    string sTipDocContable;
    string sMonCodigo;
    const string CODIGO_OPCION = "V_LIQUIDACION_COMPRA";

    protected void Page_Load(object sender, EventArgs e)
    {
        //        preparaImpresionComandos();
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            txtfechaEmision.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dti = (new clsFacturacion(objGen)).CargaTipoDocumentos(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, out sError);
            ddlDesTipoDoc.DataTextField = "TIPO_DOC_DESCRIP";
            ddlDesTipoDoc.DataValueField = "TIPO_DOC_CODIGO";
            ddlDesTipoDoc.DataSource = dti.Tables[0];
            ddlDesTipoDoc.DataBind();
            ddlDesTipoDoc.SelectedValue = "12";
            ddlDesTipoDoc_SelectedIndexChanged(null, null);

            DataSet dt = (new clsFacturacion(objGen)).p_obtiene_ambiente(objUse.SCodigoEmp, out sError);
            ddlAmbiente.DataValueField = "PAR_VALOR";
            ddlAmbiente.DataSource = dt.Tables[0];
            ddlAmbiente.SelectedValue = "2";
            ddlDesTipoDoc_SelectedIndexChanged(null, null);

            DataSet dt1 = (new clsFacturacion(objGen)).p_obtiene_nrodoc(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
            txtEstablecimiento.Text = dt1.Tables[3].Rows[0]["ESTABLECIMIENTO"].ToString();
            txtPuntoEmision.Text = dt1.Tables[3].Rows[0]["PUNTO_EMISION"].ToString();
            txtSecuencial.Text = dt1.Tables[3].Rows[0]["SECUENCIAL"].ToString();
            btnGuardar.Visible = true;
            btnActualizar.Visible = false;
            btnSRI.Visible = true;


            DataSet dtIva = ((new clsFacturacion(objGen)).CargaDatosSQL("SELECT codigo_secundario, descrip_cod_secun, valor "
                                                                      + "FROM FACT_PARAM_GENERALES "
                                                                      + "WHERE CODIGO_PARAMETRO=1 "
                                                                      + "order by valor_defecto desc", out sError));
            cmbPorctajeIva.DataTextField = "descrip_cod_secun";
            cmbPorctajeIva.DataValueField = "codigo_secundario";
            cmbPorctajeIva.DataSource = dtIva.Tables[0];
            cmbPorctajeIva.DataBind();
            cmbPorctajeIva_SelectedIndexChanged(null, null);

            DataSet dtFpago = ((new clsFacturacion(objGen)).CargaDatosSQL("SELECT CODIGO, FORMA_PAGO "
                                                                          + "FROM  CC_ELEC_FORMA_PAGO "
                                                                          + "order by 2 desc", out sError));
            cmbFormaPago.DataTextField = "forma_pago";
            cmbFormaPago.DataValueField = "codigo";
            cmbFormaPago.DataSource = dtFpago.Tables[0];
            cmbFormaPago.DataBind();
            //cmbFormaPago_SelectedIndexChanged(null, null);


            //cmbDocumento.DataValueField = "codigo_tipo_comprobante";
            //DataSet dt2 = (new clsTipoComprobante((objGeneral)Session["servidor"])).CargarDatosTipoComprobantes("", "", out sError);
            //cmbDocumento.DataTextField = "descripcion";
            //cmbDocumento.DataSource = dt2.Tables[0];
            //cmbDocumento.DataBind();
            //cmbDocumento_SelectedIndexChanged(null, null);
            //pnlimpRetencion.Visible = false;
            //pnlcrearRegistros.Visible = true;
            //txtFechaRet.Attributes.Add("readonly", "readonly");

            dtDatos.detalleFacturacionDataTable dtDetalle = new dtDatos.detalleFacturacionDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleFact.DataSource = dtDetalle;
            grdDetalleFact.DataBind();
        }

    }


    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (lblGrillaEstado.Text.Equals("MODIFICA"))
        {
            int rowNum = Convert.ToInt32(lblGrilla.Text);
            DataTable dtdetalle = (DataTable)ViewState["detalle"];
            dtdetalle.Rows[rowNum]["CODIGOPRINCIPAL"] = txtProducto.Text;
            dtdetalle.Rows[rowNum]["DESCRIPCION"] = txtDescripcion.Text;
            dtdetalle.Rows[rowNum]["CANTIDAD"] = txtCantidad.Text;
            dtdetalle.Rows[rowNum]["TARIFAIVA"] = chkIva.Checked ? "S" : "N";
            dtdetalle.Rows[rowNum]["PRECIO"] = txtCostoUnitario.Text;
            dtdetalle.Rows[rowNum]["DESCUENTO"] = txtDescuento.Text;
            dtdetalle.Rows[rowNum]["COSTO"] = txtCostoTotal.Text;
            ViewState["detalle"] = dtdetalle;
            grdDetalleFact.DataSource = dtdetalle;
            grdDetalleFact.DataBind();
            calculaTotales();
            calculaTotal();
            txtProducto.Text = "";
            txtDescripcion.Text = "";
            txtCantidad.Text = "";
            chkIva.Checked = false;
            txtCostoUnitario.Text = "";
            txtDescuento.Text = "";
            txtCostoTotal.Text = "";
            lblGrillaEstado.Text = "NUEVO";

        }
        else
        {

            if (txtProducto.Text.Trim().Length > 0 && txtCantidad.Text.Trim().Length > 0 && txtCostoUnitario.Text.Trim().Length > 0 && txtDescuento.Text.Trim().Length > 0)
            {

                //if (txtCod.Text.Trim().Length > 0)
                //{
                //    elmensaje.Text = "Debe Hacer una Nueva Factura";
                //    return;
                //}
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                int iCot = dtDetalle.Rows.Count + 1;
                //elmensaje.Text = "";

                if (txtCostoTotal.Text.Trim().Length > 0)
                {
                    try
                    {
                        decimal dCosto = Convert.ToDecimal(txtCostoTotal.Text);
                        dtDetalle.Rows.Add(txtProducto.Text, txtDescripcion.Text, txtCantidad.Text, chkIva.Checked ? "S" : "N", txtCostoUnitario.Text, txtDescuento.Text, txtCostoTotal.Text);
                        ViewState["detalle"] = dtDetalle;
                        grdDetalleFact.DataSource = dtDetalle;
                        grdDetalleFact.DataBind();
                        calculaTotales();
                        calculaTotal();
                        txtProducto.Text = "";
                        txtDescripcion.Text = "";
                        txtCantidad.Text = "";
                        chkIva.Checked = false;
                        txtCostoUnitario.Text = "";
                        txtDescuento.Text = "";
                        txtCostoTotal.Text = "";

                    }
                    catch
                    {
                        // elmensaje.Text = "En El Costo Solo Numeros";
                    }
                }
            }

            else
                OKMessageBox1.ShowMessage("Verificar, Datos Mal Ingresados");
        }

        txtProducto.Focus();
    }

    private void calculaTotales()
    {
        decimal f = 0, d = 0, coiv = 0, siiv = 0, desc = 0, sDescuento = 0;

        for (int i = 0; i < grdDetalleFact.Rows.Count; i++)
        {
            string sIva = ((Label)grdDetalleFact.Rows[i].FindControl("lblIva")).Text;
            string sCos = ((Label)grdDetalleFact.Rows[i].FindControl("lblCostoTotal")).Text;
            string sDesc = ((Label)grdDetalleFact.Rows[i].FindControl("lblDescuento")).Text;

            try
            {
                f = Convert.ToDecimal(sCos);
                d = Convert.ToDecimal(sDesc);
            }
            catch
            {
                f = 0;
            }

            if (sIva.Equals("S"))
            {
                coiv = coiv + f;
                desc = desc + d;
                chkIva.Checked = true;
            }
            else
            {
                siiv = siiv + f;
                desc = desc + d;
                chkIva.Checked = false;
            }

        }



        if (chkIva.Checked)
        {
            txtSubTotConIva.Text = coiv.ToString("###,##.00");
            txtSubtotLiqConIva.Text = txtSubTotConIva.Text;
            txtTotDescuentos.Text = desc.ToString("###,###.00");
            decimal ivacal = coiv * Convert.ToDecimal(txtIvaValor.Text) / 100;
            txtValorIva.Text = ivacal.ToString("###,###.00");
            txtSubTotConIva.Text = coiv.ToString("###,###.00");
            coiv = (coiv + ivacal) - Convert.ToDecimal(txtDesAdConIva.Text);
            chkIva.Checked = false;
        }
        else
        {

            txtSubTotSinIva.Text = siiv.ToString("###,###.00");
            txtSubtotLiqSinIva.Text = txtSubTotSinIva.Text;
            txtTotDescuentos.Text = desc.ToString("###,###.00");
            txtTotalFactura.Text = sDescuento.ToString("###,###.00");

        }
    }

    private void calculaTotal()
    {
        decimal stotalFact = 0, sDesAdConIva = 0;
        sDesAdConIva = 1;
        stotalFact = (Convert.ToDecimal(txtSubTotSinIva.Text) - Convert.ToDecimal(txtDesAdSinIva.Text)) + ((Convert.ToDecimal(txtSubTotConIva.Text) + Convert.ToDecimal(txtValorIva.Text)) - Convert.ToDecimal(txtDesAdConIva.Text)) + Convert.ToDecimal(txtTransporte.Text);
        txtTotalFactura.Text = stotalFact.ToString("###,###.00");
    }

    private bool editapro(int p1, string p2, string p3, string p4, string p5, string p6, string p7, string p8, int p9)
    {
        throw new NotImplementedException();
    }
    protected void grdDetalleFact_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalleFact.EditIndex = -1;
        grdDetalleFact.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleFact.DataBind();

    }
    protected void grdDetalleFact_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowNum = e.RowIndex;
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        dtDetalle.Rows.RemoveAt(rowNum);
        ViewState["detalle"] = dtDetalle;
        grdDetalleFact.DataSource = dtDetalle;
        grdDetalleFact.DataBind();
        txtSubTotSinIva.Text = "0";
        txtSubTotConIva.Text = "0";
        txtDesAdSinIva.Text = "0";
        txtDesAdConIva.Text = "0";
        txtSubtotLiqSinIva.Text = "0";
        txtSubtotLiqConIva.Text = "0";
        txtValorIva.Text = "0";
        txtTransporte.Text = "0";
        txtTotalFactura.Text = "0";

        calculaTotales();
        calculaTotal();
        txtSubTotConIva.Focus();
    }

    protected void grdDetalleFact_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalleFact.EditIndex = e.NewEditIndex;
        grdDetalleFact.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleFact.DataBind();

    }
    protected void grdDetalleFact_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = (DataTable)Session["TaskTable"];

        //Update the values.
        GridViewRow row = grdDetalleFact.Rows[e.RowIndex];
        dt.Rows[row.DataItemIndex]["cantidad"] = ((TextBox)(row.Cells[2].Controls[0])).Text;
        dt.Rows[row.DataItemIndex]["precio"] = ((TextBox)(row.Cells[4].Controls[0])).Text;
        dt.Rows[row.DataItemIndex]["descuento"] = ((CheckBox)(row.Cells[5].Controls[0])).Checked;

        //Reset the edit index.
        grdDetalleFact.EditIndex = -1;

        DataTable dtDetalle = (DataTable)ViewState["detalle"];

    }

    protected void txtDescuento_TextChanged(object sender, EventArgs e)
    {
        decimal s = 0, coiv = 0, siiv = 0;
        //decimal Descuento = 0;

        try
        {
            decimal Descuento = Convert.ToDecimal(txtDescuento.Text);
            decimal Cantidad = Convert.ToDecimal(txtCantidad.Text);
            decimal CostoUnitario = Convert.ToDecimal(txtCostoUnitario.Text);
            decimal CostoTotal = (Cantidad * CostoUnitario) - Descuento;
            txtCostoTotal.Text = CostoTotal.ToString("###,###.00");

        }
        catch
        {
            txtCostoTotal.Text = "0";
            txtCostoUnitario.Text = "";
        }

    }


    protected void ddlDesTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoDoc.Text = ddlDesTipoDoc.SelectedValue;
    }

    protected void btnBuscaprod_Click(object sender, EventArgs e)
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            string sError = "";
            DataSet dsp = ((new clsFacturacion(objGen)).CargaDatosSQL("select prod_descripcion from comp_productos WHERE prod_codigo =" + txtProducto.Text + " and grup_codigo='FE' ", out sError));
            txtDescripcion.Text = dsp.Tables[0].Rows[0]["prod_descripcion"].ToString();
            txtDescripcion.Focus();
        }
        catch
        {
        }

    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        btnBuscaprod_Click(null, null);
    }
    protected void btnBuscaCliente_Click(object sender, EventArgs e)
    {


        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dti = (new clsFacturacion(objGen)).p_obtiene_clientes(objUse.SCodigoEmp, "", txtCodigoProveedor.Text, out sError);
        txtNomRazonSocial.Text = dti.Tables[0].Rows[0]["razon_social"].ToString();
        txtDireccion.Text = dti.Tables[0].Rows[0]["direccion"].ToString();
        txtTelefonos.Text = dti.Tables[0].Rows[0]["telefono"].ToString();
        txtCedRuc.Text = dti.Tables[0].Rows[0]["numero_id"].ToString();
        txtEmail.Text = dti.Tables[0].Rows[0]["email"].ToString();
        txtTipoIdentificacion.Text = dti.Tables[0].Rows[0]["codigo_identificacion"].ToString();
        txtfechaEmision.Focus();

    }

    protected void txtDesAdSinIva_TextChanged(object sender, EventArgs e)
    {
        Decimal sTotAdDescSinIva = Convert.ToDecimal(txtSubTotSinIva.Text) - Convert.ToDecimal(txtDesAdSinIva.Text);
        txtSubtotLiqSinIva.Text = sTotAdDescSinIva.ToString("###,####.00");
        calculaTotal();
    }
    protected void txtDesAdConIva_TextChanged(object sender, EventArgs e)
    {

        Decimal sTotAdDescConIva = Convert.ToDecimal(txtSubTotConIva.Text) - Convert.ToDecimal(txtDesAdConIva.Text);
        txtSubtotLiqConIva.Text = sTotAdDescConIva.ToString("###,####.00");
        Decimal sIvaTotAd = Convert.ToDecimal(txtSubtotLiqConIva.Text) * Convert.ToDecimal(txtIvaValor.Text) / 100;
        txtValorIva.Text = sIvaTotAd.ToString("###,###.00");
        calculaTotal();

    }

    protected void txtTransporte_TextChanged(object sender, EventArgs e)
    {
        calculaTotal();
    }

    protected void btnBuscarFactura_Click(object sender, EventArgs e)
    {
        try
        {
            string sPVError;
            btnGuardar.Visible = false;
            btnActualizar.Visible = true;
            string sRucEmpresa = txtRucEmp.Text.Substring(17);
            string sDocumento = txtRucEmp.Text.Substring(0, 2);
            string sEstablecimeinto = txtRucEmp.Text.Substring(2, 3);
            string sPuntoEmision = txtRucEmp.Text.Substring(5, 3);
            string sSecuencial = txtRucEmp.Text.Substring(8, 9);
            //   01 001 004 000000001 .
            btnSRI.Visible = true;



            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsFacturacion(objGen)).p_busca_factura(sRucEmpresa, sDocumento, sEstablecimeinto, sPuntoEmision, sSecuencial, "", "", out sPVError);

            if (sPVError.Trim().Length > 0)
            {
            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERAR INFORMACIÓN DE LA FACTURA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERAR INFORMACIÓN DE LA FACTURA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtNumDocumento.Text = dt.Tables[1].Rows[0]["documento"].ToString();
            txtEstablecimiento.Text = dt.Tables[1].Rows[0]["establecimiento"].ToString();
            txtPuntoEmision.Text = dt.Tables[1].Rows[0]["puntoemision"].ToString();
            txtSecuencial.Text = dt.Tables[1].Rows[0]["secuencial"].ToString();
            ddlAmbiente.SelectedValue = dt.Tables[1].Rows[0]["ambiente"].ToString();

            txtNomRazonSocial.Text = dt.Tables[1].Rows[0]["razonsocialcomprador"].ToString();
            txtTipoIdentificacion.Text = dt.Tables[1].Rows[0]["tipoidentificacioncomprador"].ToString();
            txtDireccion.Text = dt.Tables[1].Rows[0]["direccion"].ToString();
            txtTelefonos.Text = dt.Tables[1].Rows[0]["telefono"].ToString();
            txtCedRuc.Text = dt.Tables[1].Rows[0]["identificacioncomprador"].ToString();
            txtFechaEmision_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[1].Rows[0]["fechaemision"].ToString());
            txtEmail.Text = dt.Tables[1].Rows[0]["email"].ToString();
            txtSubtotLiqSinIva.Text = Convert.ToDecimal(dt.Tables[1].Rows[0]["totalsinimpuestos"].ToString()).ToString("###,###.00");
            txtTotDescuentos.Text = Convert.ToDecimal(dt.Tables[1].Rows[0]["totaldescuentos"].ToString()).ToString("###,###.00");
            txtTotalFactura.Text = Convert.ToDecimal(dt.Tables[1].Rows[0]["importetotal"].ToString()).ToString("###,###.00");


            txtCodigoProveedor.Text = dt.Tables[0].Rows[0]["codigo_cliente"].ToString();
            txtFechaVence_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fechavence"].ToString());
            txtSubTotSinIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["subtotal_sin_iva"].ToString()).ToString("###,###.00");
            txtSubTotConIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["subtotal_con_iva"].ToString()).ToString("###,###.00");
            txtDesAdSinIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["desc_ad_sin_iva"].ToString()).ToString("###,###.00");
            txtDesAdConIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["desc_ad_con_iva"].ToString()).ToString("###,###.00");
            txtSubtotLiqSinIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["liquido_sin_iva"].ToString()).ToString("###,###.00");
            txtSubtotLiqConIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["liquido_con_iva"].ToString()).ToString("###,###.00");
            txtValorIva.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_iva"].ToString()).ToString("###,###.00");
            txtTransporte.Text = Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_transp"].ToString()).ToString("###,###.00");
            lblContabilizado.Text = dt.Tables[0].Rows[0]["contabilizado"].ToString();
            lblNroCompContable.Text = dt.Tables[0].Rows[0]["com_numero"].ToString();
            cmbFormaPago.SelectedValue = dt.Tables[0].Rows[0]["forma_pago"].ToString();

            if (lblContabilizado.Text == "S" && lblNroCompContable.Text.Length != 0)
            {
                btnSRI.Visible = false;
            }

            try
            {
                cmbPorctajeIva.SelectedValue = dt.Tables[2].Rows[0]["codigoporcentajeiva"].ToString();
            }
            catch (Exception ex)
            {
                cmbPorctajeIva.SelectedValue = "2";
            }

            if (dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString().Length > 0)
            {
                sTipDocContable = Convert.ToDecimal(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()).ToString();
            }
            else
                sTipDocContable = Convert.DBNull.ToString();

            if (dt.Tables[0].Rows[0]["mon_codigo"].ToString().Length > 0)
            {
                sMonCodigo = Convert.ToDecimal(dt.Tables[0].Rows[0]["mon_codigo"].ToString()).ToString();
            }
            else
                sMonCodigo = Convert.DBNull.ToString();


            if (dt.Tables[0].Rows[0]["estado"].ToString().Equals("P"))
            {
                chkPendiente.Checked = true;
                chkCancelado.Checked = false;
                chkEliminado.Checked = false;
            }
            else
                if (dt.Tables[0].Rows[0]["estado"].ToString().Equals("C"))
            {
                chkCancelado.Checked = true;
                chkPendiente.Checked = false;
                chkEliminado.Checked = false;

            }
            else
            {
                chkEliminado.Checked = true;
                chkCancelado.Checked = false;
                chkPendiente.Checked = false;

            }

            if (lblContabilizado.Text.Equals("S"))
            {
                btnActualizar.Visible = false;
            }

            dtDatos.detalleFacturacionDataTable dtDetalle = new dtDatos.detalleFacturacionDataTable();
            dtDetalle.Merge(dt.Tables[2]);
            grdDetalleFact.DataSource = dtDetalle;
            grdDetalleFact.DataBind();
            ViewState.Add("detalle", dtDetalle);
            txtCodigoProveedor.Focus();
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR INFORMACIÓN DE LA FACTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR INFORMACIÓN DE LA FACTURA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkEliminado_CheckedChanged(object sender, EventArgs e)
    {
        if (chkEliminado.Checked)
        {
            btnGuardar.Visible = false;
            btnActualizar.Visible = false;

        }
    }

    protected void grdDetalleFact_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtDetalle = (DataTable)ViewState["detalle"];
            lblGrilla.Text = rowNum.ToString();
            lblGrillaEstado.Text = "MODIFICA";
            txtProducto.Text = dtDetalle.Rows[rowNum]["codigoprincipal"].ToString();
            txtDescripcion.Text = dtDetalle.Rows[rowNum]["descripcion"].ToString();
            txtCantidad.Text = dtDetalle.Rows[rowNum]["cantidad"].ToString();

            if (dtDetalle.Rows[rowNum]["tarifaiva"].ToString().Equals("S"))
            {
                chkIva.Checked = true;
            }
            else
            {
                chkIva.Checked = false;
            }

            txtCostoUnitario.Text = dtDetalle.Rows[rowNum]["precio"].ToString();
            txtDescuento.Text = dtDetalle.Rows[rowNum]["descuento"].ToString();
            txtCostoTotal.Text = dtDetalle.Rows[rowNum]["costo"].ToString();
            ViewState["detalle"] = dtDetalle;
        }

    }

    private void VerificarDetalle(out string sValida, out string sMensajeError, out string sEtiqueta)
    {
        sValida = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            for (int i = 0; i < grdDetalleFact.Rows.Count; i++)
            {
                if (((Label)grdDetalleFact.Rows[i].FindControl("lblIva")).Text == "S")
                {
                    sValida = "1";

                    break;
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

            sEtiqueta = "Exception : VERIFICAR IVA DETALLE";
            sMensajeError = "Ha ocurrido un error al momento de verificar el detalle." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void cmbPorctajeIva_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sValida, sMensajeError, sEtiqueta;

        VerificarDetalle(out sValida, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (sValida == "1")//--1 el detalle tiene IVA 0 no tiene IVA
            {
                if (cmbPorctajeIva.SelectedValue != "2")
                {
                    cmbPorctajeIva.SelectedValue = txtCodPorcentaje.Text;
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }
            }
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

        txtCodPorcentaje.Text = cmbPorctajeIva.SelectedValue;
        if (txtCodPorcentaje.Text == "2")
        {
            txtIvaValor.Text = "12";
        }
        if (txtCodPorcentaje.Text == "3")
        {
            txtIvaValor.Text = "14";
        }
        if (txtCodPorcentaje.Text == "6")
        {
            txtIvaValor.Text = "0";
        }
        if (txtCodPorcentaje.Text == "7")
        {
            txtIvaValor.Text = "0";
        }
        if (txtCodPorcentaje.Text == "4")
        {
            txtIvaValor.Text = "15";
        }
        if (txtCodPorcentaje.Text == "5")
        {
            txtIvaValor.Text = "5";
        }
        if (txtCodPorcentaje.Text == "10")
        {
            txtIvaValor.Text = "13";
        }

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Facturacion/Facturacion.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPVError, sRucEmp, sRazSocial, sNomComer, sDirecc, sResolContribEspe, sObligCont, sDireccEstab, sEstado;
        decimal sSumDescAdicional = 0;
        sAccion = "NUEVO";


        sSumDescAdicional = Convert.ToDecimal(txtDesAdConIva.Text) + Convert.ToDecimal(txtDesAdSinIva.Text);
        if (chkPendiente.Checked)
        {
            sEstado = "P";
        }
        else
            if (chkEliminado.Checked)
        {
            sEstado = "E";
        }
        else
        {
            sEstado = "C";
        }

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dti = (new clsFacturacion(objGen)).p_obtiene_nrodoc(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
        sRucEmp = dti.Tables[1].Rows[0]["ruc_empresa"].ToString();
        sRazSocial = dti.Tables[1].Rows[0]["razon_social"].ToString();
        sNomComer = dti.Tables[1].Rows[0]["nombre_comercial"].ToString();
        sDirecc = dti.Tables[1].Rows[0]["direccion"].ToString();
        sResolContribEspe = dti.Tables[1].Rows[0]["resol_contrib_especial"].ToString();
        sObligCont = dti.Tables[1].Rows[0]["obligado_llevar_conta"].ToString();
        sDireccEstab = dti.Tables[1].Rows[0]["direcc_estab"].ToString();

        sPerCodigo = "2014";//Convert.DBNull.ToString(); 
        sTipDocContable = "0";//Convert.DBNull.ToString();
        sMonCodigo = "1";//Convert.DBNull.ToString();

        string sValida, sMensajeError, sEtiqueta;

        (new clsValidacion()).ValidaFecha("1", txtFechaVence.Text, "", out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : FECHA VENCIMIENTO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : FECHA VENCIMIENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        VerificarDetalle(out sValida, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (sValida == "1")//--1 el detalle tiene IVA 0 no tiene IVA
            {
                if (cmbPorctajeIva.SelectedValue != "2")
                {
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }
            }
            else
            {
                if (cmbPorctajeIva.SelectedValue == "2")
                {
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }

                if (cmbPorctajeIva.SelectedValue == "3")
                {
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }
            }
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


        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_ingreso_Liquidacion(sAccion, sRucEmp, ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text, txtPuntoEmision.Text, txtSecuencial.Text, sRazSocial, sNomComer, sDirecc,
                                                                                 txtfechaEmision.Text, sDireccEstab, sResolContribEspe, sObligCont, txtTipoIdentificacion.Text, txtNomRazonSocial.Text, txtCedRuc.Text, (Convert.ToDecimal(txtSubtotLiqSinIva.Text)).ToString(),
                                                                                 (Convert.ToDecimal(txtTotDescuentos.Text)).ToString(), (Convert.ToDecimal(sSumDescAdicional)).ToString(), "", "", "", "", (Convert.ToDecimal(txtTotalFactura.Text)).ToString(),
                                                                                 "1", txtDireccion.Text, txtTelefonos.Text, txtEmail.Text, "", "", "", "", "", "", "", "", "01/01/1900", "", "",
                                                                                 (DataTable)ViewState["detalle"], "2", txtCodPorcentaje.Text, "0", "0", "0", "0", "0", "0", "0", "", "", "", objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtCodigoProveedor.Text,
                                                                                 txtFechaVence.Text, sEstado, cmbFormaPago.SelectedValue, (Convert.ToDecimal(txtSubtotLiqSinIva.Text)).ToString(), (Convert.ToDecimal(txtSubtotLiqConIva.Text)).ToString(), (Convert.ToDecimal(txtSubTotConIva.Text)).ToString(),
                                                                                 (Convert.ToDecimal(txtSubTotSinIva.Text)).ToString(), (Convert.ToDecimal(txtDesAdConIva.Text)).ToString(), (Convert.ToDecimal(txtDesAdSinIva.Text)).ToString(), (Convert.ToDecimal(txtValorIva.Text)).ToString(),
                                                                                 (Convert.ToDecimal(txtTransporte.Text)).ToString(), "N", objUse.SCodigoPer, sTipDocContable, sMonCodigo, "", objUse.SCodigoUser, txtIvaValor.Text, cmbFormaPago.SelectedItem.Text, out sPVError))

        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR LIQUIDACION DE COMPRA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR LIQUIDACION DE COMPRA");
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
                btnGuardar.Visible = false;
                OKMessageBox1.ShowMessage("Registro Guardado...");
            }
        }
        else
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR LIQUIDACION DE COMPRA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR LIQUIDACION DE COMPRA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        string sPVError, sRucEmp, sRazSocial, sNomComer, sDirecc, sResolContribEspe, sObligCont, sDireccEstab, sEstado;
        decimal sSumDescAdicional = 0;
        sAccion = "MOD";

        sSumDescAdicional = Convert.ToDecimal(txtDesAdConIva.Text) + Convert.ToDecimal(txtDesAdSinIva.Text);
        if (chkPendiente.Checked)
        {
            sEstado = "P";
        }
        else
            if (chkEliminado.Checked)
        {
            sEstado = "E";
        }
        else
        {
            sEstado = "C";
        }

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dti = (new clsFacturacion(objGen)).p_obtiene_nrodoc(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
        sRucEmp = dti.Tables[1].Rows[0]["ruc_empresa"].ToString();
        sRazSocial = dti.Tables[1].Rows[0]["razon_social"].ToString();
        sNomComer = dti.Tables[1].Rows[0]["nombre_comercial"].ToString();
        sDirecc = dti.Tables[1].Rows[0]["direccion"].ToString();
        sResolContribEspe = dti.Tables[1].Rows[0]["resol_contrib_especial"].ToString();
        sObligCont = dti.Tables[1].Rows[0]["obligado_llevar_conta"].ToString();
        sDireccEstab = dti.Tables[1].Rows[0]["direcc_estab"].ToString();

        string sValida, sMensajeError, sEtiqueta;

        (new clsValidacion()).ValidaFecha("1", txtFechaVence.Text, "", out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : FECHA VENCIMIENTO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : FECHA VENCIMIENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        VerificarDetalle(out sValida, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (sValida == "1")//--1 el detalle tiene IVA 0 no tiene IVA
            {
                if (cmbPorctajeIva.SelectedValue != "2")
                {
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }
            }
            else
            {
                if (cmbPorctajeIva.SelectedValue == "2")
                {
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }

                if (cmbPorctajeIva.SelectedValue == "3")
                {
                    OKMessageBox1.ShowMessage("El tipo de IVA no corresponde al detalle de la factura...");
                    return;
                }
            }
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


        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_ingreso_Liquidacion(sAccion, sRucEmp, ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text, txtPuntoEmision.Text, txtSecuencial.Text, sRazSocial, sNomComer, sDirecc,
                                                                                 txtfechaEmision.Text, sDireccEstab, sResolContribEspe, sObligCont, txtTipoIdentificacion.Text, txtNomRazonSocial.Text, txtCedRuc.Text, (Convert.ToDecimal(txtSubtotLiqSinIva.Text)).ToString(),
                                                                                 (Convert.ToDecimal(txtTotDescuentos.Text)).ToString(), (Convert.ToDecimal(sSumDescAdicional)).ToString(), "", "", "", "", (Convert.ToDecimal(txtTotalFactura.Text)).ToString(),
                                                                                 "1", txtDireccion.Text, txtTelefonos.Text, txtEmail.Text, "", "", "", "", "", "", "", "", "01/01/1900", "", "",
                                                                                 (DataTable)ViewState["detalle"], "2", txtCodPorcentaje.Text, "0", "0", "0", "0", "0", "0", "0", "", "", "", objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtCodigoProveedor.Text,
                                                                                 txtFechaVence.Text, sEstado, cmbFormaPago.SelectedValue, (Convert.ToDecimal(txtSubtotLiqSinIva.Text)).ToString(), (Convert.ToDecimal(txtSubtotLiqConIva.Text)).ToString(), (Convert.ToDecimal(txtSubTotConIva.Text)).ToString(),
                                                                                 (Convert.ToDecimal(txtSubTotSinIva.Text)).ToString(), (Convert.ToDecimal(txtDesAdConIva.Text)).ToString(), (Convert.ToDecimal(txtDesAdSinIva.Text)).ToString(), (Convert.ToDecimal(txtValorIva.Text)).ToString(),
                                                                                 (Convert.ToDecimal(txtTransporte.Text)).ToString(), "N", objUse.SCodigoPer, sTipDocContable, sMonCodigo, "", objUse.SCodigoUser, txtIvaValor.Text, cmbFormaPago.SelectedItem.Text, out sPVError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR FACTURA 1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR FACTURA 1");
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
                OKMessageBox1.ShowMessage("Registro Actualizado..");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR FACTURA 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR FACTURA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        string sPVError;
        string sRucEmpresa = txtRucEmp.Text.Substring(17);
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_EliminaFact(sRucEmpresa, ((objUsario)Session["usuarios"]).SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text,
                                                                                txtPuntoEmision.Text, txtSecuencial.Text, out sPVError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR FACTURA 1", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR FACTURA 1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            else
                OKMessageBox1.ShowMessage("Registro en Estado Eliminado");
        }
        else
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR FACTURA 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR FACTURA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


        txtCodigoProveedor.Focus();
    }

    protected void btnSRI_Click(object sender, EventArgs e)
    {
        string sPVError, sRucEmp;

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if (lblContabilizado.Text == "S" && lblNroCompContable.Text.Length != 0)
        {
            OKMessageBox1.ShowMessage("No se puede enviar al SRI porque ya se encuentra contabilizado...");
            return;
        }

        DataSet dti = (new clsFacturacion(objGen)).p_obtiene_nrodoc(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
        sRucEmp = dti.Tables[1].Rows[0]["ruc_empresa"].ToString();

        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_actualizaSriLQ(sRucEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text,
                                                                                 txtPuntoEmision.Text, txtSecuencial.Text, out sPVError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ENVIAR SRI", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ENVIAR SRI");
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
                btnSRI.Visible = false;
                OKMessageBox1.ShowMessage("Se Actualizo Exitosamente ENVIADO SRI...");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ENVIAR SRI", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ENVIAR SRI");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    //protected void btnCliente_Click(object sender, EventArgs e)
    //{

    //    Iframe3.Attributes["src"] = "ListadoClientes.aspx";
    //    ModalPopupExtender1.Show();

    //}

    //protected void txtCodCliente_TextChanged(object sender, EventArgs e)
    //{
    //    btnBuscaCliente_Click(null, null);
    //}

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            string sMensajeError, sEtiqueta;

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            txtNomRazonSocial.Text = dti.Tables[0].Rows[0]["prov_nombres_razon_soc"].ToString();
            txtDireccion.Text = dti.Tables[0].Rows[0]["prov_calle_principal"].ToString() + " " + dti.Tables[0].Rows[0]["prov_numero_casa"].ToString() + " " + dti.Tables[0].Rows[0]["prov_calle_secundaria"].ToString();
            txtTelefonos.Text = dti.Tables[0].Rows[0]["prov_telefonos"].ToString();
            txtCedRuc.Text = dti.Tables[0].Rows[0]["prov_numero_identifica"].ToString();
            txtEmail.Text = dti.Tables[0].Rows[0]["prov_mail"].ToString();

            if (dti.Tables[0].Rows[0]["codigo_identifica"].ToString() == "02")
            {
                txtTipoIdentificacion.Text = "05";
            }
            else
            {
                txtTipoIdentificacion.Text = "04";
            }
            
            txtfechaEmision.Focus();

        }
        catch
        {
        }
    }
}
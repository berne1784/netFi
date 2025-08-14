using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeValidacion;

public partial class Facturacion_NotaCredito : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sAccion;
    string sPerCodigo;
    string sTipDocContable;
    string sMonCodigo;
    const string CODIGO_OPCION = "V_NOTA_CREDITO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;

            txtfechaEmision.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtfechaEmisionMod.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dti = (new clsFacturacion(objGen)).CargaTipoDocumentos(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, out sError);
            ddlDesTipoDocMod.DataTextField = "TIPO_DOC_DESCRIP";
            ddlDesTipoDocMod.DataValueField = "TIPO_DOC_CODIGO";
            ddlDesTipoDocMod.DataSource = dti.Tables[0];
            ddlDesTipoDocMod.DataBind();
            ddlDesTipoDocMod.SelectedValue = "01";
            ddlDesTipoDocMod_SelectedIndexChanged(null, null);


            DataSet dt1 = (new clsFacturacion(objGen)).p_obtiene_nrodoc(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
            txtEstablecimiento.Text = dt1.Tables[2].Rows[0]["ESTABLECIMIENTO"].ToString();
            txtPuntoEmision.Text = dt1.Tables[2].Rows[0]["PUNTO_EMISION"].ToString();
            txtSecuencial.Text = dt1.Tables[2].Rows[0]["SECUENCIAL"].ToString();
            lblRucCoop.Text = dt1.Tables[1].Rows[0]["ruc_empresa"].ToString();
            txtRazSocial.Text = dt1.Tables[1].Rows[0]["nombre_comercial"].ToString();
            txtNombComercial.Text = dt1.Tables[1].Rows[0]["razon_social"].ToString();
            txtContribEsp.Text = dt1.Tables[1].Rows[0]["resol_contrib_especial"].ToString();
            lblObligadoConta.Text = dt1.Tables[1].Rows[0]["obligado_llevar_conta"].ToString();
            txtDirSucursal.Text = dt1.Tables[1].Rows[0]["direcc_estab"].ToString();
            txtDirMatriz.Text = dt1.Tables[1].Rows[0]["direccion"].ToString();
            //ibGuarda.Visible = true;
            //cmdModifica.Visible = false;
            //ibSri.Visible = true;

            DataSet dtIva = ((new clsFacturacion(objGen)).CargaDatosSQL("SELECT codigo_secundario, descrip_cod_secun, valor, valor_defecto "
                                                                        + "FROM FACT_PARAM_GENERALES "
                                                                        + "WHERE CODIGO_PARAMETRO=1 "
                                                                        + "order by 4 desc", out sError));
            cmbPorctajeIva.DataTextField = "descrip_cod_secun";
            cmbPorctajeIva.DataValueField = "codigo_secundario";
            cmbPorctajeIva.DataSource = dtIva.Tables[0];
            cmbPorctajeIva.DataBind();
            cmbPorctajeIva_SelectedIndexChanged(null, null);

            dtDatos.detalleFacturacionDataTable dtDetalle = new dtDatos.detalleFacturacionDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleFact.DataSource = dtDetalle;
            grdDetalleFact.DataBind();
        }

    }
    
    protected void btnBuscaCliente_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        
        
        DataSet dti = (new clsFacturacion(objGen)).p_obtiene_clientes("1", "", txtCodCliente.Text, out sError);
        txtRazonSocial.Text = dti.Tables[0].Rows[0]["razon_social"].ToString();
        txtDireccion.Text = dti.Tables[0].Rows[0]["direccion"].ToString();
        txtTelefonos.Text = dti.Tables[0].Rows[0]["telefono"].ToString();
        txtCiRucNotCred.Text = dti.Tables[0].Rows[0]["numero_id"].ToString();
        txtEmail.Text = dti.Tables[0].Rows[0]["email"].ToString();
        txtTipoIdentificacion.Text = dti.Tables[0].Rows[0]["codigo_identificacion"].ToString();
        txtfechaEmision.Focus();

    }
    protected void chkConFinal_CheckedChanged(object sender, EventArgs e)
    {
        if (chkConFinal.Checked)
        {
            txtRazonSocial.Text = "CONSUMIDOR FINAL";
            txtCiRucNotCred.Text = "9999999999999";
            txtTipoIdentificacion.Text="07";
            txtDireccion.Text = ".";
            txtTelefonos.Text = ".";
            txtEmail.Text     = ".";

        }
        else
        {
            txtRazonSocial.Text = "";
            txtCiRucNotCred.Text = "";
            txtTipoIdentificacion.Text = "";
            txtDireccion.Text = "";
            txtTelefonos.Text = "";
            txtEmail.Text = "";
        }

    }
    protected void ddlDesTipoDocMod_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoDocMod.Text = ddlDesTipoDocMod.SelectedValue;
    }

    protected void btnBuscaprod_Click(object sender, EventArgs e)
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            string sError = "";
            DataSet dsp = ((new clsFacturacion(objGen)).CargaDatosSQL("select prod_descripcion from comp_productos WHERE prod_codigo =" + txtProducto.Text + " AND   grup_codigo = 'FE'", out sError));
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
    protected void grdDetalleFact_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalleFact.EditIndex = -1;
        grdDetalleFact.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleFact.DataBind();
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
    protected void cmbPorctajeIva_SelectedIndexChanged(object sender, EventArgs e)
    {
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
    protected void txtTransporte_TextChanged(object sender, EventArgs e)
    {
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
    protected void txtDesAdSinIva_TextChanged(object sender, EventArgs e)
    {
        Decimal sTotAdDescSinIva = Convert.ToDecimal(txtSubTotSinIva.Text) - Convert.ToDecimal(txtDesAdSinIva.Text);
        txtSubtotLiqSinIva.Text = sTotAdDescSinIva.ToString("###,####.00");
        calculaTotal();

    }
    protected void cmdModifica_Click(object sender, ImageClickEventArgs e)
    {
        string sPVError, sRucEmp, sRazSocial, sNomComer, sDirecc, sResolContribEspe, sObligCont, sDireccEstab, sEstado, sNumeroModificado;
        decimal sSumDescAdicional = 0;
        sAccion = "MOD";

        sSumDescAdicional = Convert.ToDecimal(txtDesAdConIva.Text) + Convert.ToDecimal(txtDesAdSinIva.Text);

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        sNumeroModificado = txtEstablecimientoMod.Text + "-" + txtPuntoEmisionMod.Text + "-" + txtSecuencialMod.Text;
        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_ingreso_NotaCredito(sAccion, lblRucCoop.Text, ((objUsario)Session["usuarios"]).SCodigoUser,ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text, txtPuntoEmision.Text, txtSecuencial.Text, txtRazSocial.Text, txtNombComercial.Text, txtDirMatriz.Text,
                                                                                        txtfechaEmision.Text, txtDirSucursal.Text, txtContribEsp.Text, lblObligadoConta.Text, txtTipoIdentificacion.Text, txtRazonSocial.Text, txtCiRucNotCred.Text, (Convert.ToDecimal(txtSubtotLiqSinIva.Text)).ToString(),
                                                                                        (Convert.ToDecimal(txtTotDescuentos.Text)).ToString(), (Convert.ToDecimal(sSumDescAdicional)).ToString(), "0", (Convert.ToDecimal(txtTotalFactura.Text)).ToString(),
                                                                                        "1", "", "01", sNumeroModificado, txtfechaEmisionMod.Text, txtMotivo.Text, txtDireccion.Text, txtTelefonos.Text, txtEmail.Text, "", "", "", "", "", "", "", "", "01/01/1900", "", "", (Convert.ToDecimal(txtSubTotConIva.Text)).ToString(),
                                                                                        (Convert.ToDecimal(txtSubTotSinIva.Text)).ToString(), (DataTable)ViewState["detalle"], "2", txtCodPorcentaje.Text, "0", "0", "0", "0", "0", "0", "0", "", "", "", txtIvaValor.Text, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sPVError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : MODIFICAR NOTA DE CRÉDITO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : MODIFICAR NOTA DE CRÉDITO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MODIFICAR NOTA DE CRÉDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MODIFICAR NOTA DE CRÉDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    
    protected void txtCodCliente_TextChanged(object sender, EventArgs e)
    {
        btnBuscaCliente_Click(null, null);
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Facturacion/NotaCredito.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPVError, sRucEmp, sRazSocial, sNomComer, sDirecc, sResolContribEspe, sObligCont, sDireccEstab, sEstado, sNumeroModificado;
        decimal sSumDescAdicional = 0;

        sAccion = "NUEVO";


        sSumDescAdicional = Convert.ToDecimal(txtDesAdConIva.Text) + Convert.ToDecimal(txtDesAdSinIva.Text);

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        sMonCodigo = "1";//Convert.DBNull.ToString();
        sNumeroModificado = txtEstablecimientoMod.Text + "-" + txtPuntoEmisionMod.Text + "-" + txtSecuencialMod.Text;

        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_ingreso_NotaCredito(sAccion, lblRucCoop.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text, txtPuntoEmision.Text, txtSecuencial.Text, txtRazSocial.Text, txtNombComercial.Text, txtDirMatriz.Text,
                                                                                        txtfechaEmision.Text, txtDirSucursal.Text, txtContribEsp.Text, lblObligadoConta.Text, txtTipoIdentificacion.Text, txtRazonSocial.Text, txtCiRucNotCred.Text, (Convert.ToDecimal(txtSubtotLiqSinIva.Text)).ToString(),
                                                                                        (Convert.ToDecimal(txtTotDescuentos.Text)).ToString(), (Convert.ToDecimal(sSumDescAdicional)).ToString(), "0", (Convert.ToDecimal(txtTotalFactura.Text)).ToString(),
                                                                                        "1", "", "01", sNumeroModificado, txtfechaEmisionMod.Text, txtMotivo.Text, txtDireccion.Text, txtTelefonos.Text, txtEmail.Text, "", "", "", "", "", "", "", "", "01/01/1900", "", "", (Convert.ToDecimal(txtSubTotConIva.Text)).ToString(),
                                                                                        (Convert.ToDecimal(txtSubTotSinIva.Text)).ToString(), (DataTable)ViewState["detalle"], "2", txtCodPorcentaje.Text, "0", "0", "0", "0", "0", "0", "0", "", "", "", txtIvaValor.Text, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sPVError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR NOTA DE CRÉDITO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR NOTA DE CRÉDITO");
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
                OKMessageBox1.ShowMessage("Registro Guardado...");
            }
        }
        else
        {
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR NOTA DE CRÉDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR NOTA DE CRÉDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSri_Click(object sender, EventArgs e)
    {
        string sPVError, sRucEmp;

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if ((new clsFacturacion((objGeneral)Session["servidor"])).p_actualizaSriNC(lblRucCoop.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ddlAmbiente.SelectedValue, txtNumDocumento.Text, txtEstablecimiento.Text,
                                                                                 txtPuntoEmision.Text, txtSecuencial.Text, out sPVError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SRI", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : SRI");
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
                btnSri.Enabled = false;
                OKMessageBox1.ShowMessage("Se Actualizo Exitosamente ENVIADO SRI...");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SRI", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SRI");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtEstablecimientoMod_TextChanged(object sender, EventArgs e)
    {
        txtEstablecimientoMod.Text = txtEstablecimientoMod.Text.PadLeft(3, '0');
        txtPuntoEmisionMod.Focus();
    }

    protected void txtPuntoEmisionMod_TextChanged(object sender, EventArgs e)
    {
        txtPuntoEmisionMod.Text = txtPuntoEmisionMod.Text.PadLeft(3, '0');
        txtSecuencialMod.Focus();
    }

    protected void txtSecuencialMod_TextChanged(object sender, EventArgs e)
    {
        txtSecuencialMod.Text = txtSecuencialMod.Text.PadLeft(9, '0');
    }
}
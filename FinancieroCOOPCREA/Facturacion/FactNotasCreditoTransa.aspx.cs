using CapaDatosFacturacion;
using CapaDatosObjetos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDeValidacion;

public partial class Facturacion_FactNotasCreditoTransa : System.Web.UI.Page
{
    string sPV_Error, sError;
    const string sAmbiente = "1";
    protected void Page_Load(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (!IsPostBack)
        {
            rblTipoTransaccion_SelectedIndexChanged(null, null);

            _datosIVA(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            txtFechaEmision.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void _productos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarProducto(((objUsario)Session["usuarios"]).SCodigoUser, "1", "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlProducto.DataTextField = "descripcion";
                ddlProducto.DataValueField = "codigo_producto";
                ddlProducto.DataSource = dt.Tables[0];
                ddlProducto.DataBind();

                ddlProducto_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : PRODUCTO";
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

            sEtiqueta = "Exception : PRODUCTO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _transaccionesOT(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarCodigoTRX_OT(((objUsario)Session["usuarios"]).SCodigoUser,
                                               "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                ddlTransaccion.DataTextField = "descripcion";
                ddlTransaccion.DataValueField = "codigo_ot_transaccion";
                ddlTransaccion.DataSource = ds.Tables[0];
                ddlTransaccion.DataBind();

                ddlTransaccion_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : PRODUCTO";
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

            sEtiqueta = "Exception : PRODUCTO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _datosIVA(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dtIva = ((new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("SELECT codigo_secundario, descrip_cod_secun, valor "
                                                                      + "FROM FACT_PARAM_GENERALES "
                                                                      + "WHERE CODIGO_PARAMETRO=1 "
                                                                      + "order by valor_defecto desc", out sError));
            if (sError.Length == 0)
            {
                cmbPorctajeIva.DataTextField = "descrip_cod_secun";
                cmbPorctajeIva.DataValueField = "codigo_secundario";
                cmbPorctajeIva.DataSource = dtIva.Tables[0];
                cmbPorctajeIva.DataBind();
                cmbPorctajeIva_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "";
                sMensajeError = "";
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

            sEtiqueta = "Exception : DATOS IVA";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnBuscaFacturas_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupFactBuscaFacturas.aspx");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayS()";
        ModalPopupExtender2.OnCancelScript = "CancelarS()";
        ModalPopupExtender2.Show();
    }

    protected void btnCargaDatos_Click(object sender, EventArgs e)
    {
        try
        {
            char[] delimiterChars = { '-' };
            string[] words = txtParametros.Text.Split(delimiterChars);

            txtEstFactura.Text = words[0];
            txtPuntoEmiFactura.Text = words[1];
            txtSecuencialFactura.Text = words[2];
            lblDocumento.Text = words[3];

            txtSubtotLiqConIva.Text = "0.00";
            txtSubTotConIva.Text = "0.00";

            txtSubtotLiqSinIva.Text = "0.00";
            txtSubTotSinIva.Text = "0.00";

            DataSet ds = (new clsNotaCredito((objGeneral)Session["servidor"]))._listaFacturas("CD", "", "01/01/1900",
                                                                                            "01/01/1900", lblDocumento.Text, txtEstFactura.Text, txtPuntoEmiFactura.Text, txtSecuencialFactura.Text,
                                                                                            out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        txtNomRazonSocial.Text = ds.Tables[0].Rows[0]["razonsocialcomprador"].ToString();
                        txtTipoIdentificacion.Text = ds.Tables[0].Rows[0]["tipoidentificacioncomprador"].ToString();
                        txtDireccion.Text = ds.Tables[0].Rows[0]["direccion"].ToString();
                        txtTelefonos.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                        txtCedRuc.Text = ds.Tables[0].Rows[0]["identificacioncomprador"].ToString();
                        txtEmail.Text = ds.Tables[0].Rows[0]["email"].ToString();
                        
                        txtTotDescuentos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["totaldescuentos"].ToString()).ToString("###,###.00");
                        txtTotalFactura.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["importetotal"].ToString()).ToString("###,###.00");
                        txtTotalNotaCredito.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["importetotal"].ToString()).ToString("###,###.00");

                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            if (ds.Tables[1].Rows[i]["TARIFAIVA"].ToString() == "S")
                            {
                                txtSubtotLiqConIva.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["totalsinimpuestos"].ToString()).ToString("###,###.00");
                                txtSubTotConIva.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["totalsinimpuestos"].ToString()).ToString("###,###.00");
                            }
                            else
                            {
                                txtSubtotLiqSinIva.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["totalsinimpuestos"].ToString()).ToString("###,###.00");
                                txtSubTotSinIva.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["totalsinimpuestos"].ToString()).ToString("###,###.00");
                            }
                        }

                        txtDesAdSinIva.Text = "0.00";// Convert.ToDecimal(ds.Tables[0].Rows[0]["desc_ad_sin_iva"].ToString()).ToString("###,###.00");
                        txtDesAdConIva.Text = "0.00";// Convert.ToDecimal(ds.Tables[0].Rows[0]["desc_ad_con_iva"].ToString()).ToString("###,###.00");
                       
                        grdDetalleFact.DataSource = ds.Tables[1];
                        grdDetalleFact.DataBind();

                        cmbPorctajeIva_SelectedIndexChanged(null, null);

                        Decimal sIvaTotAd = Convert.ToDecimal(txtSubtotLiqConIva.Text) * Convert.ToDecimal(txtIvaValor.Text) / 100;
                        txtValorIva.Text = sIvaTotAd.ToString("###,###.00");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No existe ningun registro verifique la  información");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : BUSCA FACTURAS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCA FACTURAS");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea, "Exception : CARGAR DATOS");
        }
    }

    protected void rblTipoTransaccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoProducto.Text = null;
        ddlProducto.Items.Clear();
        
        txtCodigoTransaccion.Text = null;
        ddlTransaccion.Items.Clear();
        
        txtCodigoConcepto.Text = null;
        ddlConcepto.Items.Clear();

        divDatosSocio.Visible = true;

        txtNumeroCuenta.Text = null;
        txtNombreCuenta.Text = null;
        txtNombreSocio.Text = null;
        txtCodigoSocio.Text = null;
        txtSaldoDisponible.Text = null;
        txtSaldoTotal.Text = null;

        if (rblTipoTransaccion.SelectedValue == "TN")
        {
            _productos(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }

        if (rblTipoTransaccion.SelectedValue == "OT")
        {
            divDatosSocio.Visible = false;
            _transaccionesOT(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    protected void ddlProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodigoProducto.Text = ddlProducto.SelectedValue;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).CargarCodigoTRX(objUse.SCodigoUser, txtCodigoProducto.Text, "1", "1", objUse.SCodigoEmp, out sError);
            ddlTransaccion.DataTextField = "descripcion";
            ddlTransaccion.DataValueField = "codigo_transaccion";
            ddlTransaccion.DataSource = dt.Tables[0];
            ddlTransaccion.DataBind();

            ddlTransaccion_SelectedIndexChanged(null, null);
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea, "Exception : TRANSACCIONES");
        }
    }

    protected void ddlTransaccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodigoTransaccion.Text = ddlTransaccion.SelectedValue;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (rblTipoTransaccion.SelectedValue == "TN")
            {
                DataSet dt = (new clsInformacion(objGen)).CargarConceptosTRX(objUse.SCodigoUser, txtCodigoProducto.Text, "1", "1", ddlTransaccion.SelectedValue.ToString(), objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlConcepto.DataTextField = "descripcion";
                    ddlConcepto.DataValueField = "codigo_concepto";
                    ddlConcepto.DataSource = dt.Tables[0];
                    ddlConcepto.DataBind();

                    ddlConcepto_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : TRANSACCION");
                    return;
                }
            }

            if (rblTipoTransaccion.SelectedValue == "OT")
            {
                DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarConceptosTRX_OT(((objUsario)Session["usuarios"]).SCodigoUser,
                                           "1", txtCodigoTransaccion.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlConcepto.DataTextField = "descripcion";
                    ddlConcepto.DataValueField = "codigo_concepto_ot";
                    ddlConcepto.DataSource = ds.Tables[0];
                    ddlConcepto.DataBind();

                    ddlConcepto_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CONCEPTO OT");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea, "Exception : TRANSACCIONES");
        }
    }

    protected void ddlConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoConcepto.Text = ddlConcepto.SelectedValue;
    }

    protected void btnDatosCuenta_Click(object sender, EventArgs e)
    {
        try
        {
            r2d2 r = new r2d2();
            string sMensajeria, sPv_Error, sMensajesSocio = "";
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).
                        Cargar_Cuenta_Socio(txtCodigoProducto.Text, "1", "1", objUse.SCodigoEmp, txtNumeroCuenta.Text, out sMensajeria, out sPv_Error, out sError);
            if (sMensajeria.Trim().Length > 0)
                sMensajesSocio = sMensajeria;
            if (sPv_Error.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sPv_Error);
                return;
            }

            txtNombreCuenta.Text = dt1.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
            txtNombreSocio.Text = dt1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
            txtSaldoDisponible.Text = r.solo(dt1.Tables[0].Rows[0]["CUEN_SALDO_DISP"].ToString(), ".");
            txtSaldoTotal.Text = r.solo(dt1.Tables[0].Rows[0]["CUEN_SALDO_TOTAL"].ToString(), ".");
            txtCodigoSocio.Text = dt1.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
        }
        catch (Exception ex)
        { }
    }

    private void GenerarSecuencia(out string sEstablecimiento, out string sPuntoEmision, out string sSecuencia, 
                                  out string sRucEmpresa, out string sNombreComercial, out string sRazonSocio, out string sContriEspecial, 
                                  out string sObligadoLlevarConta, out string sDireccionEsta, out string sDireccionMatriz, out string sMensajeError, out string sEtiqueta)
    {
        sEstablecimiento = ""; sPuntoEmision = ""; sSecuencia = ""; sMensajeError = ""; sEtiqueta = "";
        sRucEmpresa = ""; sNombreComercial = ""; sRazonSocio = ""; sContriEspecial = ""; sObligadoLlevarConta = "";
        sDireccionEsta = ""; sDireccionMatriz = "";
        try
        {
            DataSet dt1 = (new clsFacturacion((objGeneral)Session["servidor"])).p_obtiene_nrodoc(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, out sError);
            if (sError.Length == 0)
            {
                sEstablecimiento = dt1.Tables[2].Rows[0]["ESTABLECIMIENTO"].ToString();
                sPuntoEmision = dt1.Tables[2].Rows[0]["PUNTO_EMISION"].ToString();
                sSecuencia = dt1.Tables[2].Rows[0]["SECUENCIAL"].ToString();

                sRucEmpresa = dt1.Tables[1].Rows[0]["ruc_empresa"].ToString();
                sRazonSocio = dt1.Tables[1].Rows[0]["nombre_comercial"].ToString();
                sNombreComercial = dt1.Tables[1].Rows[0]["razon_social"].ToString();
                sContriEspecial = dt1.Tables[1].Rows[0]["resol_contrib_especial"].ToString();
                sObligadoLlevarConta = dt1.Tables[1].Rows[0]["obligado_llevar_conta"].ToString();
                sDireccionEsta = dt1.Tables[1].Rows[0]["direcc_estab"].ToString();
                sDireccionMatriz = dt1.Tables[1].Rows[0]["direccion"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA NOTA CREDITO";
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

            sEtiqueta = "Exception : SECUENCIA NOTA CREDITO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la informacion." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarInformacion()
    {
        string sDevFechaTN, sDevConcepTN, sDevNumeTransaccionTN, sDevFechaOT, sDevNumeTransaccionOT, sEstablecimiento, sPuntoEmision, sSecuencia,
               sRucEmpresa, sNombreComercial, sRazonSocio, sContriEspecial, sObligadoLlevarConta, sDireccionEsta,  sDireccionMatriz, sNumeroModificado, sMensajeError, sEtiqueta;
        
        Decimal sSumDescAdicional = 0;

        DataTable dt = new DataTable();

        try
        {
            dt.Columns.Add("CODIGOPRINCIPAL");
            dt.Columns.Add("DESCRIPCION");
            dt.Columns.Add("CANTIDAD");
            dt.Columns.Add("PRECIO");
            dt.Columns.Add("DESCUENTO");
            dt.Columns.Add("COSTO");
            dt.Columns.Add("TARIFAIVA");

            if (txtEstFactura.Text.Length == 0 || txtPuntoEmiFactura.Text.Length == 0 || txtSecuencialFactura.Text.Length == 0 ||
                txtNomRazonSocial.Text.Length == 0 || txtDireccion.Text.Length == 0 || txtTelefonos.Text.Length == 0 ||
                txtTipoIdentificacion.Text.Length == 0 || txtCedRuc.Text.Length == 0 || txtEmail.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Los datos de la factura no esta completa. Verifique la información");
                return;
            }

            if (txtFechaEmision.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Verifique la fecha de la nota de crédito");
                return;
            }

            if (txtTotalNotaCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("NO existe el total de la nota de crédito.");
                return;
            }

            (new clsValidacion()).ValidaFecha("1", txtFechaEmision.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "FECHA");
                return;
            }

            if (rblTipoTransaccion.SelectedValue == "TN")
            {
                if (ddlProducto.SelectedValue.Length == 0 || ddlTransaccion.SelectedValue.Length == 0 || ddlConcepto.SelectedValue.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los datos de la transaccion no estan completos.","TRANSACCIONES TN");
                    return;
                }

                if (txtNumeroCuenta.Text.Length == 0 || txtNombreCuenta.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe la cuenta del socio. Verifique la información");
                    return;
                }
            }
            else
            {
                if (ddlTransaccion.SelectedValue.Length == 0 || ddlConcepto.SelectedValue.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los datos de la transaccion no estan completos.","TRANSACCIONES OT");
                    return;
                }
            }

            if (txtMotivo.Text.Length < 5)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el motivo de la nota de crédito");
                return;
            }
            sSumDescAdicional = Convert.ToDecimal(txtDesAdConIva.Text) + Convert.ToDecimal(txtDesAdSinIva.Text);

            sNumeroModificado = txtEstFactura.Text + "-" + txtPuntoEmiFactura.Text + "-" + txtSecuencialFactura.Text;

            GenerarSecuencia(out sEstablecimiento, out sPuntoEmision, out sSecuencia, out sRucEmpresa, out sNombreComercial, out sRazonSocio, out sContriEspecial,
                             out sObligadoLlevarConta, out sDireccionEsta, out sDireccionMatriz, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            for (int i = 0; i < grdDetalleFact.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["CODIGOPRINCIPAL"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblCodigoProd")).Text;
                dw["DESCRIPCION"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblDescripcion")).Text;
                dw["CANTIDAD"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblCantidad")).Text;
                dw["PRECIO"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblValor")).Text;
                dw["DESCUENTO"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblDescuento")).Text;
                dw["COSTO"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblCostoTotal")).Text;
                dw["TARIFAIVA"] = ((Label)grdDetalleFact.Rows[i].FindControl("lblIva")).Text;

                dt.Rows.Add(dw);
            }

            if(dt.Rows.Count==0)
            {
                OKMessageBox1.ShowMessage("No existe le detalle revise la información.");
                return;
            }

            if ((new clsNotaCredito((objGeneral)Session["servidor"]))._guardarNotaCreditoTransa("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                  ddlProducto.SelectedValue.ToString(), ddlTransaccion.SelectedValue.ToString(), ddlConcepto.SelectedValue.ToString(), "", txtNumeroCuenta.Text.Length==0?"0": txtNumeroCuenta.Text,
                                                                                                  txtCedRuc.Text, "NC-" + sEstablecimiento +"-"+ sPuntoEmision + "-" + sSecuencia, txtTotalNotaCredito.Text, "0", txtMotivo.Text + " " + " Nro NOTA CREDITO" + sEstablecimiento + "-" + sPuntoEmision + "-" + sSecuencia, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, txtCedRuc.Text, txtNomRazonSocial.Text, "0", null, null,
                                                                                                  "0", out sDevFechaTN, out sDevConcepTN, out sDevNumeTransaccionTN,
                                                                                                  //---

                                                                                                  //----OTRAS TRANSACCIONES--
                                                                                                  ddlTransaccion.SelectedValue.ToString(), ddlConcepto.SelectedValue.ToString(), "N", "NC-" + sEstablecimiento + "-" + sPuntoEmision + "-" + sSecuencia, txtTotalNotaCredito.Text,
                                                                                                  "0", txtMotivo.Text + " " + " Nro NOTA CREDITO" + sEstablecimiento + "-" + sPuntoEmision + "-" + sSecuencia, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                  null, out sDevFechaOT, out sDevNumeTransaccionOT,

                                                                                                  //--DATOS TRANSACCION NOTA DE CREDITO
                                                                                                  rblTipoTransaccion.SelectedValue, lblDocumento.Text, txtEstFactura.Text, txtPuntoEmiFactura.Text, txtSecuencialFactura.Text,
                                                                                                  txtNumeroCuenta.Text.Length==0 ? "0": txtNumeroCuenta.Text, txtCodigoSocio.Text.Length==0 ? "0": txtCodigoSocio.Text, txtTotalNotaCredito.Text, txtMotivo.Text, "N", "04",
                                                                                                  sEstablecimiento, sPuntoEmision, sSecuencia,

                                                                                                  //--DATOS NOTA CREDITO CAB
                                                                                                  sRucEmpresa, sAmbiente, sRazonSocio, sNombreComercial, sDireccionMatriz, txtFechaEmision.Text,
                                                                                                  sDireccionEsta, sContriEspecial, sObligadoLlevarConta, txtTipoIdentificacion.Text, txtNomRazonSocial.Text,
                                                                                                  txtCedRuc.Text, txtSubtotLiqSinIva.Text, txtTotDescuentos.Text, sSumDescAdicional.ToString(), "0", txtTotalFactura.Text,
                                                                                                  "0", "", "01", sNumeroModificado, System.DateTime.Now.ToString("dd/MM/yyyy"), txtMotivo.Text,
                                                                                                  txtDireccion.Text, txtTelefonos.Text, txtEmail.Text, "", "", "", "",
                                                                                                  "", "", "", "1", "01/01/1900", "",
                                                                                                  "", txtSubTotConIva.Text, txtSubTotSinIva.Text, txtIvaValor.Text,

                                                                                                  //--DATOS NOTA CREDITO DET 
                                                                                                  dt, "2", txtCodPorcentaje.Text, "0", "0", "0", "0", "0",
                                                                                                  "0", "0", "", "", "",


                                                                                                  out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    txtEstaNotaCred.Text = sEstablecimiento;
                    txtPuntoEmiCred.Text = sPuntoEmision;
                    txtSecuencialNotaCred.Text = sSecuencia;

                    OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GUARDAR");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : GUARDAR");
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
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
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
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("FactNotasCreditoTransa.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        GuardarInformacion();
    }
}
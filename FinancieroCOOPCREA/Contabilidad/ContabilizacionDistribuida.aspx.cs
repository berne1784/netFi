using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class Contabilidad_ContabilizacionDistribuida : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Q_8CONTA_DIS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSIButtton_Click);
        string sMensajeError, sEtiqueta;

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            lblNEWComprobantes.Text = "NEW";
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            grdSucursaleConta.Visible = false;

            CargarSucursales(out sMensajeError, out sEtiqueta);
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

            TipoDocumentos(out sMensajeError, out sEtiqueta);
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

            rblDCOfi18_SelectedIndexChanged(null, null);

            lblDebito.Text = "0.00";
            lblCredito.Text = "0.00";
            lblDiferencia.Text = "0.00";

            lblAccion.Text = "NUEVO";
        }
    }

    private void CargarSucursales(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarDatosSucursal(out PV_Error, out sError);
            if (PV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    DataRow[] rows;
                    rows = dt.Tables[0].Select("CODIGO_SUCURSAL = '0'");
                    foreach (DataRow row in rows)
                        dt.Tables[0].Rows.Remove(row);//***PERIMITE ELIMINAR LA SUCURSAL 18

                    grdSucursales.DataSource = dt.Tables[0];
                    grdSucursales.DataBind();
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR SUCURSALES";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : CARGAR SUCURSALES";
                sMensajeError = PV_Error;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR SUCURSALES";
            sMensajeError = "" + ex;
        }
    }

    private void TipoDocumentos(out string sMensajeError,out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        "1", "", "", out sError);
            if (sError.Length == 0)
            {
                cmbTipoDoc.DataValueField = "tip_doc_codigo";
                cmbTipoDoc.DataTextField = "tip_doc_descripcion";
                cmbTipoDoc.DataSource = dt.Tables[0];
                cmbTipoDoc.DataBind();
                ViewState.Add("tipodocumentos", dt.Tables[0]);
                cmbTipoDoc_SelectedIndexChanged(null, null);
            }
            else
            {
                sMensajeError = "ERROR : DATOS TIPO DOCUMENTO";
                sEtiqueta = sError;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception : DATOS TIPO DOCUMENTO";
            sEtiqueta = "" + ex;
        }
    }

    private void RecuperaDatos(string sNumeroContabilizacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsContabilidadDistribuida((objGeneral)Session["servidor"])).DatosContaDistribuida(sNumeroContabilizacion,out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows[0]["ESTADO"].ToString() == "N")
                    {
                        lblEstado.Text = "NORMAL";
                        lblEstado.ForeColor = System.Drawing.Color.DarkGreen;
                    }
                    else
                    {
                        lblEstado.Text = "ANULADO";
                        lblEstado.ForeColor = System.Drawing.Color.DarkRed;
                    }

                    lnkBtnAsientoContable.Text = ds.Tables[0].Rows[0]["COM_NUMERO"].ToString();
                    if (lnkBtnAsientoContable.Text != "0")
                    {
                        grdSucursaleConta.Visible = true;
                        grdSucursales.Visible = false;

                        btnGuardar.Enabled = false;
                        btnContabilizar.Enabled = false;

                        DataTable dt = new DataTable();

                        dt.Columns.Add("CODIGO_SUCURSAL");
                        dt.Columns.Add("DESCRIPCION");
                        dt.Columns.Add("COM_NUMERO");

                        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                        {
                            DataRow[] resulta = dt.Select("CODIGO_SUCURSAL='" + ds.Tables[1].Rows[i]["CODIGO_SUCURSAL"].ToString() + "'");

                            if (resulta.Count() == 0)
                            {
                                DataRow dwDT = dt.NewRow();

                                dwDT["CODIGO_SUCURSAL"] = ds.Tables[1].Rows[i]["CODIGO_SUCURSAL"].ToString();
                                dwDT["DESCRIPCION"] = ds.Tables[1].Rows[i]["DESCRIPCION"].ToString();
                                dwDT["COM_NUMERO"] = ds.Tables[1].Rows[i]["COM_NUMERO"].ToString();

                                dt.Rows.Add(dwDT);
                            }
                        }

                        grdSucursaleConta.DataSource = dt;
                        grdSucursaleConta.DataBind();
                    }
                    else
                    {
                        grdSucursaleConta.Visible = false;
                        grdSucursales.Visible = true;

                        lnkBtnAsientoContable.Text = null;
                        btnGuardar.Enabled = true;
                        btnContabilizar.Enabled = true;
                    }

                    cmbTipoDoc.SelectedValue = ds.Tables[0].Rows[0]["TIP_DOC_CODIGO"].ToString();
                    txtFecha.Text = ds.Tables[0].Rows[0]["FECHA_CONTABILIZA"].ToString();
                    txtNumCuentaPlan.Text = ds.Tables[0].Rows[0]["CUE_CODIGO"].ToString();
                    lblNombreCuenta.Text = ds.Tables[0].Rows[0]["CUE_DESCRIPCION"].ToString();
                    rblDCOfi18.SelectedValue= ds.Tables[0].Rows[0]["COM_CRE_DEB"].ToString();
                    rblDCOfi18_SelectedIndexChanged(null, null);
                    txtValorOfi18.Text = ds.Tables[0].Rows[0]["COM_VALOR"].ToString();
                    txtObservacionesOfi18.Text = ds.Tables[0].Rows[0]["COM_CONCEPTO"].ToString();

                    dsContabilidad.dtComprobantesOficinasDataTable dtComprobantes = new dsContabilidad.dtComprobantesOficinasDataTable();
                    dtComprobantes.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("comprobantes", dtComprobantes);
                    grdCuentasOficinas.DataSource = dtComprobantes;
                    grdCuentasOficinas.DataBind();

                    btnCredDeb_Click(null, null);
                    SumaCreditoDebito();

                    lblAccion.Text = "MODIFICA";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR DATOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR DATOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : RECUPERA DATOS";
            sMensajeError = "" + ex;
        }
    }

    private void SumaCreditoDebito()
    {
        try
        {
            decimal sSuma = 0;
            for (int i = 0; i < grdCuentasOficinas.Rows.Count; i++)
            {
                sSuma = sSuma + Convert.ToDecimal(((Label)grdCuentasOficinas.Rows[i].FindControl("lblValorGRDCUEOFI")).Text);
            }

            if (rblDCOficinas.SelectedValue == "D")
                lblDebito.Text = Convert.ToDecimal(sSuma).ToString("#####0.00");
            else
                lblCredito.Text = Convert.ToDecimal(sSuma).ToString("#####0.00");

            if(rblDCOfi18.SelectedValue == "D")
                lblDiferencia.Text = Convert.ToDecimal(Convert.ToDecimal(lblDebito.Text) - Convert.ToDecimal(lblCredito.Text)).ToString("#####0.00");
            else
                lblDiferencia.Text = Convert.ToDecimal(Convert.ToDecimal(lblCredito.Text) - Convert.ToDecimal(lblDebito.Text)).ToString("#####0.00");

            if (Convert.ToDecimal(lblDiferencia.Text) == 0)
                lblDiferencia.ForeColor = System.Drawing.ColorTranslator.FromHtml("#00004d");
            else
                lblDiferencia.ForeColor = System.Drawing.ColorTranslator.FromHtml("#800000");
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUMA DÉBITOS CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUMA DÉBITOS CRÉDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void Guardar(string sAccion)
    {
        string sNumeroContaOUT, sMensajeError, sEtiqueta;
        try
        {
            if (new clsContabilidadDistribuida((objGeneral)Session["servidor"]).GuardarContabilidadDistribuida(sAccion, lblNumeroContabilizacion.Text, txtFecha.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                               txtNumCuentaPlan.Text, txtObservacionesOfi18.Text, rblDCOfi18.SelectedValue, txtValorOfi18.Text,
                                                                               ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                               ((objUsario)Session["usuarios"]).SCodAge, "0", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                               (DataTable)ViewState["comprobantes"], cmbTipoDoc.SelectedValue,out sNumeroContaOUT, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroContabilizacion.Text = sNumeroContaOUT;
                    OKMessageBox1.ShowMessage("Los Datos se guardaron exitosamente...");
                    RecuperaDatos(lblNumeroContabilizacion.Text, out sMensajeError, out sEtiqueta);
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
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CONTABILIZACIÓN DISTRIBUIDA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CONTABILIZACIÓN DISTRIBUIDA");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CONTABILIZACIÓN DISTRIBUIDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CONTABILIZACIÓN DISTRIBUIDA");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CONTABILIZACIÓN DISTRIBUIDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CONTABILIZACIÓN DISTRIBUIDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void NuevoOfi()
    {
        txtNumCuentaPlanOfi.Text = null;
        lblNombreCuentaOfi.Text = null;
        txtValorOficinas.Text = null;
        lblNEWComprobantes.Text = "NEW";
    }
    protected void btnSIButtton_Click(object sender, EventArgs e)
    {
        if (lblEstado.Text == "ANULADO")
        {
            OKMessageBox1.ShowMessage("No se puede Eliminar la información porque el comprobante se encuentra ANULADO...");
            return;
        }

        Guardar("ANULA");
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        string sTipoCuenta = "";
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3",
                                                                                               txtNumCuentaPlan.Text, "", "C", out sError);
            lblNombreCuenta.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            sTipoCuenta = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (sTipoCuenta.Equals("G"))
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");
        }
        catch (Exception ex)
        {
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaCuentas_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupPlanCuentas.aspx?codigo=hidCodL&nombre=hidNomL&tipoCuenta=3");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('OFI18')";
        ModalPopupExtender1.Show();
    }

    protected void txtNombreCuentaOFI18_TextChanged(object sender, EventArgs e)
    {
        lblNombreCuenta.Text = txtNombreCuentaOFI18.Text;
    }

    protected void grdSucursales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if(e.CommandName== "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdSucursales.Rows.Count; i++)
                    grdSucursales.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSucursales.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoSucursal.Text = ((Label)grdSucursales.Rows[rowNum].FindControl("lblCodSucursalGRDSUCUR")).Text;
                lblNombreSucursal.Text = ((Label)grdSucursales.Rows[rowNum].FindControl("lblSucursalGRDSUCUR")).Text;
            }
            catch(Exception ex)
            {
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SUCURSALES");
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

    protected void btnBuscarCtaOfi_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupPlanCuentas.aspx?codigo=hidCodOfi&nombre=hidNomOfi&tipoCuenta=3");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('OFI')";
        ModalPopupExtender1.Show();
    }

    protected void txtNombreCuentaOfi_TextChanged(object sender, EventArgs e)
    {
        lblNombreCuentaOfi.Text = txtNombreCuentaOfi.Text;
    }

    protected void bnrAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtComprobantes = (DataTable)ViewState["comprobantes"];
            if (dtComprobantes == null)
                dtComprobantes = new dsContabilidad.dtComprobantesOficinasDataTable();

            if (txtNumCuentaPlan.Text.Length == 0 || lblNombreCuenta.Text.Length == 0 || rblDCOfi18.SelectedValue.Length == 0 || 
                txtValorOfi18.Text.Length == 0 || txtObservacionesOfi18.Text.Length == 0 || txtFecha.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información de la oficina pricipal para agregar el detalle de las Oficinas.");
                return;
            }


            if (lblCodigoSucursal.Text.Length == 0 || lblNombreSucursal.Text.Length == 0 || txtNumCuentaPlanOfi.Text.Length == 0 ||
                lblNombreCuentaOfi.Text.Length == 0 || rblDCOficinas.SelectedValue.Length == 0 || txtValorOficinas.Text.Length == 0 || 
                txtObservacionesOFI.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Para agregar el registro tiene que completar la información...");
                return;
            }
            
            if (lblNEWComprobantes.Text == "NEW")
            {
                if (dtComprobantes.Rows.Count != 0)
                {
                    DataRow[] resulta = dtComprobantes.Select("CODIGO_SUCURSAL='" + lblCodigoSucursal.Text + "' and CUE_CODIGO='" + txtNumCuentaPlanOfi.Text + "'");

                    if (resulta.Count() != 0)
                    {
                        OKMessageBox1.ShowMessage("La cuenta que desea Ingresar ya se agrego anteriormente...");
                        return;
                    }
                }

                dtComprobantes.Rows.Add(lblCodigoSucursal.Text, //***CODIGO_SUCURSAL
                                        lblNombreSucursal.Text, //***DESCRIPCION
                                        txtNumCuentaPlanOfi.Text, //***CUE_CODIGO
                                        lblNombreCuentaOfi.Text, //***CUE_DESCRIPCION
                                        rblDCOficinas.SelectedValue, //***COM_CRE_DEB
                                        txtValorOficinas.Text, //***COM_VALOR
                                        txtObservacionesOFI.Text //**COM_CONCEPTO
                                        );
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNEWComprobantes.Text);

                dtComprobantes.Rows[rowNum]["CODIGO_SUCURSAL"] = lblCodigoSucursal.Text;
                dtComprobantes.Rows[rowNum]["DESCRIPCION"] = lblNombreSucursal.Text;
                dtComprobantes.Rows[rowNum]["CUE_CODIGO"] = txtNumCuentaPlanOfi.Text;
                dtComprobantes.Rows[rowNum]["CUE_DESCRIPCION"] = lblNombreCuentaOfi.Text;
                dtComprobantes.Rows[rowNum]["COM_CRE_DEB"] = rblDCOficinas.SelectedValue;
                dtComprobantes.Rows[rowNum]["COM_VALOR"] = txtValorOficinas.Text;
                dtComprobantes.Rows[rowNum]["COM_CONCEPTO"] = txtObservacionesOFI.Text;
            }

            ViewState.Add("comprobantes", dtComprobantes);

            DataView dv = dtComprobantes.DefaultView;
            dv.Sort = "CODIGO_SUCURSAL";
            dtComprobantes = dv.ToTable();

            grdCuentasOficinas.DataSource = dtComprobantes;
            grdCuentasOficinas.DataBind();

            NuevoOfi();
            SumaCreditoDebito();
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblDCOfi18_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblDebito.Text = "0.00";
        lblCredito.Text = "0.00";

        if (rblDCOfi18.SelectedValue == "D")
        {
            rblDCOficinas.SelectedValue = "C";
            lblDebito.Text = Convert.ToDecimal(txtValorOfi18.Text).ToString("#####0.00");
        }

        if (rblDCOfi18.SelectedValue == "C")
        {
            rblDCOficinas.SelectedValue = "D";
            lblCredito.Text = Convert.ToDecimal(txtValorOfi18.Text).ToString("#####0.00");
        }

        SumaCreditoDebito();
    }

    protected void btnCargarCuentasOfi_Click(object sender, EventArgs e)
    {
        string sTipoCuenta = "";
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3",
                                                                                               txtNumCuentaPlanOfi.Text, "", "C", out sError);
            lblNombreCuentaOfi.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();

            sTipoCuenta = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (sTipoCuenta.Equals("G"))
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA OFICINAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA OFICINAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCuentasOficinas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            try
            {
                for (int i = 0; i < grdCuentasOficinas.Rows.Count; i++)
                    grdCuentasOficinas.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCuentasOficinas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNEWComprobantes.Text = rowNum.ToString();

                lblCodigoSucursal.Text = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblCodigoSucursalGRDCUEOFI")).Text;
                lblNombreSucursal.Text = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblNombreSucursalGRDCUEOFI")).Text;
                txtNumCuentaPlanOfi.Text = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblNumeroCuentaGRDCUEOFI")).Text;
                lblNombreCuentaOfi.Text = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblCuentaDescripcionGRDCUEOFI")).Text;
                rblDCOficinas.SelectedValue = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblDebitoCreditoGRDCUEOFI")).Text;
                txtValorOficinas.Text = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblValorGRDCUEOFI")).Text;
                txtObservacionesOFI.Text = ((Label)grdCuentasOficinas.Rows[rowNum].FindControl("lblObservacionesGRDCUEOFI")).Text;
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EDITAR COMPROBANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EDITAR COMPROBANTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if(e.CommandName=="eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                
                DataTable dtComprobantes = (DataTable)ViewState["comprobantes"];
                if (dtComprobantes == null)
                    dtComprobantes = new dtCredito.garantiasrealesDataTable();

                dtComprobantes.Rows.RemoveAt(rowNum);
                ViewState.Add("comprobantes", dtComprobantes);
                grdCuentasOficinas.DataSource = dtComprobantes;
                grdCuentasOficinas.DataBind();

                NuevoOfi();
                SumaCreditoDebito();
            }
            catch(Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR COMPROBANTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR COMPROBANTES");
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

    protected void btnCredDeb_Click(object sender, EventArgs e)
    {
        lblDebito.Text = "0.00";
        lblCredito.Text = "0.00";
        lblDiferencia.Text = "0.00";

        if (rblDCOfi18.SelectedValue == "D")
            lblDebito.Text = Convert.ToDecimal(txtValorOfi18.Text).ToString("#####0.00");
        

        if (rblDCOfi18.SelectedValue == "C")
            lblCredito.Text = Convert.ToDecimal(txtValorOfi18.Text).ToString("#####0.00");

        txtObservacionesOfi18.Focus();

        SumaCreditoDebito();
    }

    protected void txtObservacionesOfi18_TextChanged(object sender, EventArgs e)
    {
        txtObservacionesOFI.Text = txtObservacionesOfi18.Text;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("ContabilizacionDistribuida.aspx");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupBuscaContaDistribuida.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (lblEstado.Text == "ANULADO")
        {
            OKMessageBox1.ShowMessage("No se puede guardar la información porque el comprobante se encuentra ANULADO...");
            return;
        }

        if (Convert.ToDecimal(lblDiferencia.Text) != 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar un comprobante descuadrado...");
            return;
        }

        if (lnkBtnAsientoContable.Text.Length != 0)
        {
            OKMessageBox1.ShowMessage("No se puede Guardar un Comprobante que esta Contabilizado...");
            return;
        }

        Guardar(lblAccion.Text);
    }

    protected void txtNumeroContabilizacion_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroContabilizacion.Text = txtNumeroContabilizacion.Text;

        RecuperaDatos(lblNumeroContabilizacion.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de eliminar los asientos contables?");
    }

    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue;
    }

    protected void btnContabilizar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            if (lblEstado.Text == "ANULADO")
            {
                OKMessageBox1.ShowMessage("No se puede Contabilizar porque el comprobante se encuentra ANULADO...");
                return;
            }

            if (Convert.ToDecimal(lblDiferencia.Text) != 0)
            {
                OKMessageBox1.ShowMessage("No se puede Contabilizar un comprobante con diferencia...");
                return;
            }

            if (lblNumeroContabilizacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar la contabilización debido a que no exite el Número Contable...");
                return;
            }

            if (lnkBtnAsientoContable.Text.Length != 0)
            {
                OKMessageBox1.ShowMessage("El Comprobante se encuentra Contabilizado...");
                return;
            }

            if (new clsContabilidadDistribuida((objGeneral)Session["servidor"]).ContabilizaContabilidadDistribuida(lblNumeroContabilizacion.Text, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Contabilización se ha realizado con exito");
                    RecuperaDatos(lblNumeroContabilizacion.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CONTABILIZAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CONTABILIZAR");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONTABILIZAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONTABILIZAR");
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
         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONTABILIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONTABILIZAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkBtnAsientoContable_Click(object sender, EventArgs e)
    {
        string periodo;

        periodo = Convert.ToDateTime(txtFecha.Text).ToString("yyyy");

        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + lnkBtnAsientoContable.Text + "','" + "0" + "','" + periodo + "');", true);
    }

    protected void grdSucursaleConta_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "contable")
        {
            string periodo,sCodigoSucursal;

            periodo = Convert.ToDateTime(txtFecha.Text).ToString("yyyy");

            GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            string id = ((LinkButton)row.FindControl("lnkBtnAsientoContaGRDSUCCONTA")).Text;

            sCodigoSucursal =((Label)row.FindControl("lblCodigoSucursalGRDSUCCONTA")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + id + "','" + sCodigoSucursal + "','" + periodo + "');", true);
        }
    }
}
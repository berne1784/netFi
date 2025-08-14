using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosContabilidad;
using System.Diagnostics;
using CapaDeValidacion;

public partial class ActivosFijos_IngresoBienesControl : System.Web.UI.Page
{
    string PV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_INGRE_BIE_CONTROL";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            divNumeroCompra.Visible = false;
            lblNumeroCompra.Text = null;
            lblNumROWGRD.Text = "0";

            rblEsSoftware_SelectedIndexChanged(null, null);
        }

        if (!Page.IsPostBack && Page.Request.QueryString["sNumeroCompra"] != null)
        {
            divNumeroCompra.Visible = true;
            lblNumeroCompra.Text = Request.QueryString["sNumeroCompra"].ToString();
        }
    }

    public void ListarActivosBienes(string OP, string sFiltro)
    {

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaActivosBienes(OP, sFiltro, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdBienes.DataSource = ds.Tables[0];
                    grdBienes.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR BIENES", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: LISTAR BIENES");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        lblNumROWGRD.Text = "0";
        ListarActivosBienes(ddlFiltro.SelectedValue, txtFiltro.Text);
    }

    protected void grdBienes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdBienes.Rows[int.Parse(lblNumROWGRD.Text)].BackColor = System.Drawing.Color.White;

                lblNumROWGRD.Text = sNUMROW.ToString();

                lblCodigoBien.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblCodigoBienGRD")).Text;
                txtDescripcion.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblDescBienGRD")).Text;

                if (((Label)grdBienes.Rows[sNUMROW].FindControl("lblEsSoftwareCodigoGRD")).Text.Length != 0)
                    rblEsSoftware.SelectedValue = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblEsSoftwareCodigoGRD")).Text;
                else
                    rblEsSoftware.SelectedValue = "N";

                rblEsSoftware_SelectedIndexChanged(null, null);
                txtPrograma.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblProgramaGRD")).Text;
                txtVersion.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblVersionGRD")).Text;
                txtNombreVersion.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblNombreVersionGRD")).Text;
                txtLicencia.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblLicenciaGRD")).Text;

                TxtFechaCompra.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblFechaCompraGRD")).Text;
                txtFechaVencimiento.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblFechaVencimientoGRD")).Text;

                txtSerie.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblSerieGRD")).Text;
                ddlActivoBienControl.SelectedValue = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblASBienGRD")).Text;
                txtNumCuentaPlan.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblNumeroCuentaGRD")).Text;
                cmdCargarCuenta_Click(null, null);
                txtValor.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblValorBienGRD")).Text;
                ddlTipoVidaUtil.SelectedValue = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblTipoVidaUtilGRD")).Text;
                txtVidaUtil.Text = ((Label)grdBienes.Rows[sNUMROW].FindControl("lblVidaUtilGRD")).Text;

                grdBienes.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;
                txtCantidad.Text = "1";
                btnGuardar.Enabled = true;
                btnCalValUni_Click(null, null);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INFORMACIÓN");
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

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3", txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            string sTipoCuenta = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (sTipoCuenta.Equals("G"))
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");
        }
        catch
        {
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        if (lblNumeroCompra.Text.Length == 0)
        {
            lblNumeroCompra.Text = null;
        }
        
        lblCodigoBien.Text = null;
        txtDescripcion.Text = null;
        txtPrograma.Text = null;
        txtVersion.Text = null;
        txtNombreVersion.Text = null;
        txtLicencia.Text = null;
        txtSerie.Text = null;
        ddlActivoBienControl.SelectedIndex = 0;
        txtNumCuentaPlan.Text = null;
        lblNomCuentaPlan.Text = null;
        txtValor.Text = null;
        rblEsSoftware.SelectedValue = "N";
        rblEsSoftware_SelectedIndexChanged(null, null);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sBienCodigoOutPut = "", sMensajeError = "";
        try
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("pv_bie_descripcion");
            dt.Columns.Add("pv_bie_serie");
            dt.Columns.Add("pv_bie_as");
            dt.Columns.Add("pv_di_codigo");
            dt.Columns.Add("pn_bie_valor");
            dt.Columns.Add("pv_bie_baja");
            dt.Columns.Add("pv_dep_codigo");
            dt.Columns.Add("pv_ci_documento");
            dt.Columns.Add("pv_programa");
            dt.Columns.Add("pv_version");
            dt.Columns.Add("pv_nombre_version");
            dt.Columns.Add("pv_licencia");
            dt.Columns.Add("pv_es_software");
            dt.Columns.Add("pn_vida_util");
            dt.Columns.Add("pv_tipo_vida_util");

            if (txtDescripcion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la descripción...");
                return;
            }

            if (txtNumCuentaPlan.Text.Length == 0 || lblNomCuentaPlan.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de cuenta...");
                return;
            }

            if (txtValor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor...");
                return;
            }

            if (rblEsSoftware.SelectedValue == "S")
            {
                if (txtPrograma.Text.Length == 0 || txtVersion.Text.Length == 0 || txtNombreVersion.Text.Length == 0 || txtLicencia.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Completar la información del Software...");
                    return;
                }

                if (TxtFechaCompra.Text.Length != 0)
                {
                    (new clsValidacion()).ValidaFecha("1", TxtFechaCompra.Text, "", out sMensajeError);
                    if (sMensajeError.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "FECHA COMPRA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "FECHA COMPRA");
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
                    TxtFechaCompra.Text = "01/01/1900";
                }

                if (txtFechaVencimiento.Text.Length != 0)
                {
                    (new clsValidacion()).ValidaFecha("1", txtFechaVencimiento.Text, "", out sMensajeError);
                    if (sMensajeError.Length != 0)
                    {


                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "FECHA VENCIMIENTO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "FECHA VENCIMIENTO");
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
                    txtFechaVencimiento.Text = "01/01/1900";
                }

                for (int i = 0; i < int.Parse(txtCantidad.Text); i++)
                {
                    DataRow dw = dt.NewRow();

                    dw["pv_bie_descripcion"] = txtDescripcion.Text;
                    dw["pv_bie_serie"] = txtSerie.Text;
                    dw["pv_bie_as"] = ddlActivoBienControl.SelectedValue;
                    dw["pv_di_codigo"] = txtNumCuentaPlan.Text;
                    dw["pn_bie_valor"] = txtValorUnitario.Text;
                    dw["pv_bie_baja"] = "1";
                    dw["pv_dep_codigo"] = "";
                    dw["pv_ci_documento"] = "";
                    dw["pv_programa"] = txtPrograma.Text;
                    dw["pv_version"] = txtVersion.Text;
                    dw["pv_nombre_version"] = txtNombreVersion.Text;
                    dw["pv_licencia"] = txtLicencia.Text;
                    dw["pv_es_software"] = rblEsSoftware.SelectedValue;
                    dw["pn_vida_util"] = txtVidaUtil.Text.Length == 0 ? "0" : txtVidaUtil.Text;
                    dw["pv_tipo_vida_util"] = ddlTipoVidaUtil.SelectedValue;

                    dt.Rows.Add(dw);
                }
            }
            else
            {
                TxtFechaCompra.Text = "01/01/1900";
                txtFechaVencimiento.Text = "01/01/1900";

                for (int i = 0; i < int.Parse(txtCantidad.Text); i++)
                {
                    DataRow dw = dt.NewRow();

                    dw["pv_bie_descripcion"] = txtDescripcion.Text;
                    dw["pv_bie_serie"] = txtSerie.Text;
                    dw["pv_bie_as"] = ddlActivoBienControl.SelectedValue;
                    dw["pv_di_codigo"] = txtNumCuentaPlan.Text;
                    dw["pn_bie_valor"] = txtValorUnitario.Text;
                    dw["pv_bie_baja"] = "1";
                    dw["pv_dep_codigo"] = "";
                    dw["pv_ci_documento"] = "";
                    dw["pv_programa"] = txtPrograma.Text;
                    dw["pv_version"] = txtVersion.Text;
                    dw["pv_nombre_version"] = txtNombreVersion.Text;
                    dw["pv_licencia"] = txtLicencia.Text;
                    dw["pv_es_software"] = rblEsSoftware.SelectedValue;
                    dw["pn_vida_util"] = txtVidaUtil.Text.Length == 0 ? "0" : txtVidaUtil.Text;
                    dw["pv_tipo_vida_util"] = ddlTipoVidaUtil.SelectedValue;

                    dt.Rows.Add(dw);
                }
            }

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarBienesControlMasivo("GRABAR", lblNumeroCompra.Text,
                                                                       TxtFechaCompra.Text, txtFechaVencimiento.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                       ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                       ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, dt,
                                                                       lblCodigoBien.Text, out sBienCodigoOutPut, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    lblCodigoBien.Text = sBienCodigoOutPut;
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente...");

                    lblNumROWGRD.Text = "0";
                    ListarActivosBienes("AE", txtDescripcion.Text + "" + txtVidaUtil.Text + "" + txtNumCuentaPlan.Text);
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACIÓN", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN MASIVA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN MASIVA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            /*
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarBienesControl("GRABAR", txtDescripcion.Text, txtSerie.Text, ddlActivoBienControl.SelectedValue,
                                                                       ((objUsario)Session["usuarios"]).SCodigoEmp, txtNumCuentaPlan.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                       txtValor.Text, "1", ((objUsario)Session["usuarios"]).SCodSuc, "", "", lblCodigoBien.Text,
                                                                       txtPrograma.Text, txtVersion.Text, txtNombreVersion.Text, txtLicencia.Text, rblEsSoftware.SelectedValue,
                                                                       ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, lblNumeroCompra.Text,
                                                                       txtVidaUtil.Text.Length == 0 ? "0" : txtVidaUtil.Text, ddlTipoVidaUtil.SelectedValue, TxtFechaCompra.Text, txtFechaVencimiento.Text,
                                                                       out sBienCodigoOutPut, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    lblCodigoBien.Text = sBienCodigoOutPut;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente...");

                    lblNumROWGRD.Text = "0";
                    ListarActivosBienes("T", "");
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACIÓN", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        */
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




            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void rblEsSoftware_SelectedIndexChanged(object sender, EventArgs e)
    {
        divPrograma.Visible = false;
        divVersion.Visible = false;
        divNombreVersion.Visible = false;
        divLicencia.Visible = false;
        divFechaSoftware.Visible = false;

        txtPrograma.Text = null;
        txtVersion.Text = null;
        txtNombreVersion.Text = null;
        txtLicencia.Text = null;
        TxtFechaCompra.Text = null;
        txtFechaVencimiento.Text = null;

        if (rblEsSoftware.SelectedValue == "S")
        {
            divPrograma.Visible = true;
            divVersion.Visible = true;
            divNombreVersion.Visible = true;
            divLicencia.Visible = true;
            divFechaSoftware.Visible = true;
        }
    }

    #region CALCULAR VALOR UNITARIO
    protected void btnCalValUni_Click(object sender, EventArgs e)
    {
        decimal valorUnitario = 0;
        try
        {
            if (txtValor.Text.Trim().Length == 0)
                txtValor.Text = "0";

            if (txtValorUnitario.Text.Trim().Length == 0)
                txtValorUnitario.Text = "0";

            if (txtCantidad.Text.Trim().Length == 0)
                txtCantidad.Text = "1";

            if (Convert.ToDecimal(txtCantidad.Text) == 0)
                txtCantidad.Text = "1";

            valorUnitario = Convert.ToDecimal(txtValor.Text) / Convert.ToDecimal(txtCantidad.Text);
            txtValorUnitario.Text = Convert.ToDecimal(valorUnitario).ToString("#####0.00");

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALCULAR VALOR UNITARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULAR VALOR UNITARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion
}
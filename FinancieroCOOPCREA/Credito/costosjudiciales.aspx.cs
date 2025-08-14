using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "D5_F_CRE_CJ";
    string sSubCodigo = "CARGA_PROC_JUDI";
    const string CODIGO_OPCION = "D5_F_CRE_CJ";

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sPvError;
        if ((new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_ELIMINA_COSTO_JUDI(lblFilaSel0.Text, lblNumCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError))
        {
            if (sPvError.Trim().Length == 0)
            {
                
                cmdBuscarSocio_Click(null, null);
                lblCredSel.Text = lblNumCredito.Text;
                int rowNum = Convert.ToInt32(lblFilaSel.Text);
                DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_DATOS_COSTOS_JUDICIALES(lblNumCredito.Text, out sError);
                dtCredito.CostoCreditoDataTable dtCostCred = new dtCredito.CostoCreditoDataTable();
                dtCostCred.Merge(dt.Tables[0]);
                for (int i = 0; i < grdCreditos.Rows.Count; i++)
                    grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
                grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Blue;
                //lblNumCredito.Text = sCodigo;
                lblProducto.Text = grdCreditos.Rows[rowNum].Cells[2].Text;
                lblSaldo.Text = grdCreditos.Rows[rowNum].Cells[4].Text;
                ViewState.Add("CostoCredito", dtCostCred);
                grdDetalleCostos.DataSource = dtCostCred;
                grdDetalleCostos.DataBind();
                cmdNuevo_Click(null, null);
                lblMensaje.Text = "Se Elimino Exitosamente";
            }
            else
                lblMensaje.Text = sPvError;
        }

    }
    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {

       
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US", false);

        CultureInfo forceDotCulture = new CultureInfo("en-US", true);
        forceDotCulture.NumberFormat.DigitSubstitution = DigitShapes.NativeNational;
        forceDotCulture.NumberFormat.NumberDecimalSeparator = ".";
        Thread.CurrentThread.CurrentCulture = forceDotCulture;


        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            lblCredSel.Text = "";
            lblFilaSel.Text = "";

            string sMensajeError, sEtiqueta;
            lblAuxBuscaSocio.Text = "0";

            CostosJudiciales(out sMensajeError, out sEtiqueta);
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

            DatosMedidasCautelares(out sMensajeError, out sEtiqueta);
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

            ListaCostoJudiciales(out sMensajeError, out sEtiqueta);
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

            //txtCodigoCiudadDemanda.Attributes.Add("readonly", "readonly");
            txtCiudadDemanda.Attributes.Add("readonly", "readonly");

            txtCuantia.Enabled = false;
            cmbEstadoProceso.Visible = false;
            txtCodigoCiudadDemanda.Enabled = false;
            txtCiudadDemanda.Enabled = false;
            lblEtiEstadoProceso.Visible = false;
            //ProcesoJudicial.Visible = false;
            lblDigitalizaSiNo.Text = "0";

            chkMedidaCautelar_CheckedChanged(null, null);
        }
    }

    private void CostosJudiciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_CLIENTES_COSJUD_ABOGADOS(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbCostosJudiciales.DataValueField = "CJ_CODIGO";
                cmbCostosJudiciales.DataTextField = "CJ_DESCRIPCION";
                cmbCostosJudiciales.DataSource = dt.Tables[0];
                cmbCostosJudiciales.DataBind();
                cmbCostosJudiciales_SelectedIndexChanged(null, null);

                cmbAbogado.DataValueField = "ABO_CODIGO";
                cmbAbogado.DataTextField = "ABO_NOMBRE";
                cmbAbogado.DataSource = dt.Tables[1];
                cmbAbogado.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : COSTO JUDICIAL ABOGADOS";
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

            sEtiqueta = "Exception : COSTO JUDICIAL ABOGADOS";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Costos Judiciales..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }

    private void DatosMedidasCautelares(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            DataSet dt = (new clsMedidasCautelares((objGeneral)Session["servidor"])).ListaMedidasCautelares(cmbCostosJudiciales.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    cmbMedidaCautelar.DataValueField = "COD_CAUTELAR";
                    cmbMedidaCautelar.DataTextField = "DESCRIPCION";
                    cmbMedidaCautelar.DataSource = dt.Tables[0];
                    cmbMedidaCautelar.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : MEDIDAS CAUTELARES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : MEDIDAS CAUTELARES";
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

            sEtiqueta = "Exception : MEDIDAS CAUTELARES";
            sMensajeError = "Ha ocurrido un error al momento de recupera las Medidas Cautelares..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }

    private void ListaCostoJudiciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            DataSet dt = (new clsTramitesJudiciales((objGeneral)Session["servidor"])).CargaP_COSTOSJUDICIALES("", "", out sError);
            if (sError.Length == 0)
            {
                cmbTramite.DataValueField = "cod_tramite";
                cmbTramite.DataTextField = "nombretramite";
                cmbTramite.DataSource = dt.Tables[0];
                cmbTramite.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA COSTOS JUDICIALES";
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

            sEtiqueta = "Exception : LISTA COSTOS JUDICIALES";
            sMensajeError = "Ha ocurrido un error al momento de recupera el listado de los Costos Judiciales..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }


    protected void cmdBuscarSocio_Click(object sender, EventArgs e)
    {
        
        if (txtCodigoSocio.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_DATOS_CREDITOS(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, out sError);
            if (sError.Length == 0)
            {
                grdCreditos.DataSource = dt.Tables[0];
                grdCreditos.DataBind();


                lblCredSel.Text = "";
                if (dt.Tables[0].Rows.Count != 0)
                {
                    lblNombres.Text = dt.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                }
                else
                {
                    lblNombres.Text = "";
                    OKMessageBox1.ShowMessage("No hay Datos...");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
                lblNombres.Text = "";
                lblCredSel.Text = "";
            }
        }
        catch (Exception ex)
        {
            lblCredSel.Text = "";
            OKMessageBox1.ShowMessage("" + ex);
            //lblNombres.Text = "No Existe El Socio";
            //OKMessageBox1.ShowMessage("No Existe el Socio.");
        }

        if (ViewState["CostoCredito"] != null)
        {
            DataTable dtCostCred = (DataTable)ViewState["CostoCredito"];
            dtCostCred.Rows.Clear();
            grdDetalleCostos.DataSource = dtCostCred;
            grdDetalleCostos.DataBind();
            ViewState["CostoCredito"] = dtCostCred;
        }
        lblAuxBuscaSocio.Text = "1";
        cmdNuevo_Click(null, null);
    }
    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumCredito")).Text;
                lblCredSel.Text = sCodigo;
                lblFilaSel.Text = rowNum.ToString();
                DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_DATOS_COSTOS_JUDICIALES(sCodigo, out sError);
                if (sError.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE COSTOS JUDICIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE COSTOS JUDICIALES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                dtCredito.CostoCreditoDataTable dtCostCred = new dtCredito.CostoCreditoDataTable();
                dtCostCred.Merge(dt.Tables[0]);
                for (int i = 0; i < grdCreditos.Rows.Count; i++)
                    grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
                grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                lblNumCredito.Text = sCodigo;
                lblAuxBuscaSocio.Text = "0";
                lblProducto.Text = grdCreditos.Rows[rowNum].Cells[2].Text;
                lblSaldo.Text = grdCreditos.Rows[rowNum].Cells[4].Text;
                ViewState.Add("CostoCredito", dtCostCred);
                grdDetalleCostos.DataSource = dtCostCred;
                grdDetalleCostos.DataBind();
                cmdNuevo_Click(null, null);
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

         
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE COSTOS JUDICIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE COSTOS JUDICIALES");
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
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtValor.Text.Trim().Length > 0 && txtRecibo.Text.Trim().Length > 0 && lblCredSel.Text.Trim().Length > 0)
            {
                if (chkMedidaCautelar.Checked == true)
                {
                    if (cmbMedidaCautelar.SelectedValue.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe el código de medida cautelar.");
                        return;
                    }

                    if (cmbMedidaCautelar.SelectedValue == "0")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar una tipo de medida cautelar.");
                        return;
                    }
                }
                

                if (lblGrilla.Text.Equals("NEW"))
                {
                    DataTable dtCostCred = (DataTable)ViewState["CostoCredito"];
                    dtCostCred.Rows.Add("NEW",
                                        cmbCostosJudiciales.SelectedValue.ToString(),
                                        cmbCostosJudiciales.Items[cmbCostosJudiciales.SelectedIndex].Text,
                                        cmbAbogado.SelectedValue.ToString(),
                                        cmbAbogado.Items[cmbAbogado.SelectedIndex].Text,
                                        DateTime.Today.ToShortDateString(),
                                        "NEW",
                                        ((objUsario)Session["usuarios"]).SCodigoUser,
                                        ((objUsario)Session["usuarios"]).SNomApe,
                                        lblCredSel.Text,
                                        txtMotivo.Text,
                                        txtRecibo.Text,
                                        txtValor.Text,
                                        cmbEstado.SelectedValue.ToString(),
                                        cmbEstado.Items[cmbEstado.SelectedIndex].Text,
                                        cmbTramite.SelectedValue.ToString(),
                                        cmbTramite.Items[cmbTramite.SelectedIndex].Text,
                                        txtCodigoCiudadDemanda.Text,
                                        txtCiudadDemanda.Text,
                                        chkMedidaCautelar.Checked == true ? cmbMedidaCautelar.SelectedValue : "0",
                                        chkMedidaCautelar.Checked == true ? cmbMedidaCautelar.Items[cmbMedidaCautelar.SelectedIndex].Text : "Ninguno",
                                        txtCuantia.Text,
                                        txtAquien.Text,
                                        cmbEstadoProceso.SelectedValue.ToString(),
                                        cmbEstadoProceso.Items[cmbEstadoProceso.SelectedIndex].Text,
                                        txtNorJucio.Text,
                                        txtNorJuzgado.Text,
                                        chkMedidaCautelar.Checked == true ? "S" : "N");
                    ViewState["CostoCredito"] = dtCostCred;
                    grdDetalleCostos.DataSource = dtCostCred;
                    grdDetalleCostos.DataBind();
                }
                else
                {
                    int rowNum = Convert.ToInt32(lblGrilla.Text);
                    DataTable dtCostCred = (DataTable)ViewState["CostoCredito"];

                    dtCostCred.Rows[rowNum]["CJ_CODIGO"] = cmbCostosJudiciales.SelectedValue.ToString();
                    dtCostCred.Rows[rowNum]["DESCRIP_COSTO_JUDICIAL"] = cmbCostosJudiciales.Items[cmbCostosJudiciales.SelectedIndex].Text;
                    dtCostCred.Rows[rowNum]["ABO_CODIGO"] = cmbAbogado.SelectedValue;
                    dtCostCred.Rows[rowNum]["ABOGADO"] = cmbAbogado.Items[cmbAbogado.SelectedIndex].Text;
                    dtCostCred.Rows[rowNum]["CJ_MOTIVO"] = txtMotivo.Text;
                    dtCostCred.Rows[rowNum]["CJ_RECIBO"] = txtRecibo.Text;
                    dtCostCred.Rows[rowNum]["CJ_VALOR"] = txtValor.Text;
                    dtCostCred.Rows[rowNum]["ESTADO"] = cmbEstado.SelectedValue;
                    dtCostCred.Rows[rowNum]["NOMBRE_ESTADO"] = cmbEstado.Items[cmbEstado.SelectedIndex].Text;
                    dtCostCred.Rows[rowNum]["NRO_JUZGADO"] = txtNorJuzgado.Text;
                    dtCostCred.Rows[rowNum]["COD_TRAMITE"] = cmbTramite.SelectedValue;
                    dtCostCred.Rows[rowNum]["CIUDAD_DEMANDA"] = txtCodigoCiudadDemanda.Text;
                    dtCostCred.Rows[rowNum]["CUIDAD_NOMBRE"] = txtCiudadDemanda.Text;
                    dtCostCred.Rows[rowNum]["COD_CAUTELAR"] = chkMedidaCautelar.Checked == true ? cmbMedidaCautelar.SelectedValue : "0";
                    dtCostCred.Rows[rowNum]["NOM_CAUTELAR"] = chkMedidaCautelar.Checked == true ?  cmbMedidaCautelar.Items[cmbMedidaCautelar.SelectedIndex].Text : "Ninguno";
                    dtCostCred.Rows[rowNum]["CUANTIA"] = txtCuantia.Text;
                    dtCostCred.Rows[rowNum]["A_QUIEN"] = txtAquien.Text;
                    dtCostCred.Rows[rowNum]["ESTADO_PROCESO"] = cmbEstadoProceso.SelectedValue;
                    dtCostCred.Rows[rowNum]["NOM_PROCESO"] = cmbEstadoProceso.Items[cmbEstadoProceso.SelectedIndex].Text;
                    dtCostCred.Rows[rowNum]["NRO_JUCIO"] = txtNorJucio.Text;
                    dtCostCred.Rows[rowNum]["MEDIDA_CAUTELAR"] = chkMedidaCautelar.Checked == true ? "S" : "N";

                    ViewState["CostoCredito"] = dtCostCred;
                    grdDetalleCostos.DataSource = dtCostCred;
                    grdDetalleCostos.DataBind();
                }
                cmdNuevo_Click(null, null);
            }
        }
        catch (Exception ee)
        {
            lblMensaje.Text = ee.Message;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MEDIDA CAUTELAR", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MEDIDA CAUTELAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void grdDetalleCostos_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        lblFilaSel0.Text = ((LinkButton)grdDetalleCostos.Rows[e.RowIndex].FindControl("lnkNumeroCJGRD")).Text;
        SINOMessageBox1.ShowMessage("Desea Eliminar Registro del Costo Judicial " + lblFilaSel0.Text);
        //DataTable dtt = (DataTable)ViewState["CostoCredito"];
        //dtt.Rows[e.RowIndex]["OPCION"] = "ELI";
        //grdDetalleCostos.DataSource = dtt;
        //ViewState["CostoCredito"] = dtt;
        //grdDetalleCostos.DataBind();
    }
    protected void grdDetalleCostos_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalleCostos.EditIndex = e.NewEditIndex;
        grdDetalleCostos.DataSource = (DataTable)ViewState["CostoCredito"];
        grdDetalleCostos.DataBind();
    }
    protected void grdDetalleCostos_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dtDetalle = (DataTable)ViewState["CostoCredito"];
        dtDetalle.Rows[e.RowIndex]["CJ_MOTIVO"] = ((TextBox)grdDetalleCostos.Rows[e.RowIndex].FindControl("txtMotivo")).Text;
        dtDetalle.Rows[e.RowIndex]["CJ_RECIBO"] = ((TextBox)grdDetalleCostos.Rows[e.RowIndex].FindControl("txtRecibo")).Text;
        dtDetalle.Rows[e.RowIndex]["CJ_VALOR"] = ((TextBox)grdDetalleCostos.Rows[e.RowIndex].FindControl("txtValor")).Text;
        ViewState["CostoCredito"] = dtDetalle;
        grdDetalleCostos.EditIndex = -1;
        grdDetalleCostos.DataSource = (DataTable)ViewState["CostoCredito"];
        grdDetalleCostos.DataBind();

    }
    protected void grdDetalleCostos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalleCostos.EditIndex = -1;
        grdDetalleCostos.DataSource = (DataTable)ViewState["CostoCredito"];
        grdDetalleCostos.DataBind();
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        if (lblDigitalizaSiNo.Text == "0")
        {
            OKMessageBox1.ShowMessage("Tiene que realizar la Digitalizacion para continuar.", "INFO:  COSTOS JUDICIALES");
            return;
        }
        try
        {
            DataTable dtT = (DataTable)ViewState["CostoCredito"];
            string sPvError;
            if ((new clsConsultas((objGeneral)Session["servidor"])).GrabarDatosP_ACT_CABECERA_CJ(((objUsario)Session["usuarios"]).SCodigoEmp,
                                            dtT, out sPvError, out sError))
            {
                if (sPvError.Trim().Length == 0)
                {
                    cmdBuscarSocio_Click(null, null);
                    lblCredSel.Text = lblNumCredito.Text;
                    int rowNum = Convert.ToInt32(lblFilaSel.Text);
                    DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_DATOS_COSTOS_JUDICIALES(lblNumCredito.Text, out sError);
                    if (sError.Length != 0)
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE COSTOS JUDICIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE COSTOS JUDICIALES");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    dtCredito.CostoCreditoDataTable dtCostCred = new dtCredito.CostoCreditoDataTable();
                    dtCostCred.Merge(dt.Tables[0]);
                    for (int i = 0; i < grdCreditos.Rows.Count; i++)
                        grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
                    grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                    //lblNumCredito.Text = sCodigo;
                    lblProducto.Text = grdCreditos.Rows[rowNum].Cells[2].Text;
                    lblSaldo.Text = grdCreditos.Rows[rowNum].Cells[4].Text;
                    ViewState.Add("CostoCredito", dtCostCred);
                    grdDetalleCostos.DataSource = dtCostCred;
                    grdDetalleCostos.DataBind();
                    cmdNuevo_Click(null, null);
                    //lblMensaje.Text = "Se Grabo Exitosamente";
                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente", "COSTOS JUDICIALES");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPvError);
                    //lblMensaje.Text = sPvError;
                }
            }
            else
            {
                //lblMensaje.Text = sError;
                OKMessageBox1.ShowMessage(sError);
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR COSTOS JUDICIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR COSTOS JUDICIALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDetalleCostos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                int rowNum = int.Parse(row.DataItemIndex.ToString());

                DataTable dtCostCred = (DataTable)ViewState["CostoCredito"];
                lblGrilla.Text = rowNum.ToString();
                cmbCostosJudiciales.SelectedValue = dtCostCred.Rows[rowNum]["CJ_CODIGO"].ToString();
                cmbCostosJudiciales_SelectedIndexChanged(null, null);
                cmbAbogado.SelectedValue = dtCostCred.Rows[rowNum]["ABO_CODIGO"].ToString();
                txtMotivo.Text = dtCostCred.Rows[rowNum]["CJ_MOTIVO"].ToString();
                txtRecibo.Text = dtCostCred.Rows[rowNum]["CJ_RECIBO"].ToString();
                txtValor.Text = dtCostCred.Rows[rowNum]["CJ_VALOR"].ToString();
                txtValor.Enabled = false;
                cmbEstado.SelectedValue = dtCostCred.Rows[rowNum]["ESTADO"].ToString();
                txtNorJuzgado.Text = dtCostCred.Rows[rowNum]["NRO_JUZGADO"].ToString();
                cmbTramite.SelectedValue = dtCostCred.Rows[rowNum]["COD_TRAMITE"].ToString();
                txtCodigoCiudadDemanda.Text = dtCostCred.Rows[rowNum]["CIUDAD_DEMANDA"].ToString();
                txtCiudadDemanda.Text = dtCostCred.Rows[rowNum]["CUIDAD_NOMBRE"].ToString();

                if (dtCostCred.Rows[rowNum]["MEDIDA_CAUTELAR"].ToString() == "S")
                    chkMedidaCautelar.Checked = true;
                else
                    chkMedidaCautelar.Checked = false;

                chkMedidaCautelar_CheckedChanged(null, null);

                try
                {
                    cmbMedidaCautelar.SelectedValue = dtCostCred.Rows[rowNum]["COD_CAUTELAR"].ToString();
                }
                catch (Exception ex)
                {
                    cmbMedidaCautelar.SelectedValue = "0";
                }

                txtCuantia.Text = dtCostCred.Rows[rowNum]["CUANTIA"].ToString();
                txtAquien.Text = dtCostCred.Rows[rowNum]["A_QUIEN"].ToString();
                cmbEstadoProceso.SelectedValue = dtCostCred.Rows[rowNum]["ESTADO_PROCESO"].ToString();
                txtNorJucio.Text = dtCostCred.Rows[rowNum]["NRO_JUCIO"].ToString();

                for (int i = 0; i < grdDetalleCostos.Rows.Count; i++)
                    grdDetalleCostos.Rows[i].BackColor = System.Drawing.Color.White;
                grdDetalleCostos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                ViewState["CostoCredito"] = dtCostCred;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DETALLE COSTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DETALLE COSTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                int rowNum = int.Parse(row.DataItemIndex.ToString());

                lblFilaSel0.Text = ((LinkButton)grdDetalleCostos.Rows[rowNum].FindControl("lnkNumeroCJGRD")).Text;

                if (lblFilaSel0.Text == "NEW")
                {
                    DataTable dtCostCred = (DataTable)ViewState["CostoCredito"];
                    dtCostCred.Rows.RemoveAt(rowNum);
                    ViewState["CostoCredito"] = dtCostCred;
                    grdDetalleCostos.DataSource = dtCostCred;
                    grdDetalleCostos.DataBind();
                }
                else
                {
                    SINOMessageBox1.ShowMessage("Desea Eliminar Registro del Costo Judicial " + lblFilaSel0.Text);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR COSTOS JUDICIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR COSTOS JUDICIALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "Digit")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                int rowNum = int.Parse(row.DataItemIndex.ToString());

                string sNumCostoJudi = ((LinkButton)grdDetalleCostos.Rows[rowNum].FindControl("lnkNumeroCJGRD")).Text;

                if (lblNumCredito.Text.Length != 0)
                {
                    string sActiva = "A";
                    IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + lblNumCredito.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sNumCostoJudi;
                    ModalPopupExtender_DOCUFIN.Show();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia debido a que no existe el número de crédito...");
                }
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  DIGITALIZAR");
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
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        try
        {
            btnBuscaCiudad.Visible = false;

            lblGrilla.Text = "NEW";
            txtMotivo.Text = "";
            txtValor.Text = "0";
            int rowNum = 0;
            txtValor.Enabled = true;
            if (grdDetalleCostos.Rows.Count > 0)
            {
                DataTable dtCostCred = (DataTable)ViewState["CostoCredito"];
                cmbCostosJudiciales.SelectedValue = dtCostCred.Rows[rowNum]["CJ_CODIGO"].ToString();
                cmbCostosJudiciales_SelectedIndexChanged(null, null);
                try
                {
                    cmbAbogado.SelectedValue = dtCostCred.Rows[rowNum]["ABO_CODIGO"].ToString();
                }
                catch
                {
                    cmbAbogado.SelectedValue = "0";
                }
                txtRecibo.Text = dtCostCred.Rows[rowNum]["CJ_RECIBO"].ToString();
                cmbEstado.SelectedValue = dtCostCred.Rows[rowNum]["ESTADO"].ToString();
                cmbEstado.SelectedValue = "P";
                txtNorJuzgado.Text = dtCostCred.Rows[rowNum]["NRO_JUZGADO"].ToString();
                try
                {
                    cmbTramite.SelectedValue = dtCostCred.Rows[rowNum]["COD_TRAMITE"].ToString();
                }
                catch { cmbTramite.SelectedValue = "0"; }
                txtCodigoCiudadDemanda.Text = dtCostCred.Rows[rowNum]["CIUDAD_DEMANDA"].ToString();
                txtCiudadDemanda.Text = dtCostCred.Rows[rowNum]["CUIDAD_NOMBRE"].ToString();
                try
                {
                    cmbMedidaCautelar.SelectedValue = dtCostCred.Rows[rowNum]["COD_CAUTELAR"].ToString();
                }
                catch { cmbMedidaCautelar.SelectedIndex = 0; }
                txtCuantia.Text = dtCostCred.Rows[rowNum]["CUANTIA"].ToString();
                txtAquien.Text = dtCostCred.Rows[rowNum]["A_QUIEN"].ToString();
                cmbEstadoProceso.SelectedValue = dtCostCred.Rows[rowNum]["ESTADO_PROCESO"].ToString();
                txtNorJucio.Text = dtCostCred.Rows[rowNum]["NRO_JUCIO"].ToString();

                if (dtCostCred.Rows[rowNum]["MEDIDA_CAUTELAR"].ToString() == "S")
                    chkMedidaCautelar.Checked = true;
                else
                    chkMedidaCautelar.Checked = false;

                chkMedidaCautelar_CheckedChanged(null, null);
            }
            else
            {
                cmbCostosJudiciales.SelectedIndex = 0;
                cmbCostosJudiciales_SelectedIndexChanged(null, null);
                cmbAbogado.SelectedIndex = 0;
                txtRecibo.Text = "S/R";
                cmbEstado.SelectedIndex = 0;
                cmbEstado.SelectedValue = "P";
                txtNorJuzgado.Text = "S/J";
                cmbTramite.SelectedValue = "1";
                txtCodigoCiudadDemanda.Text = "";
                txtCiudadDemanda.Text = "";
                try { cmbMedidaCautelar.SelectedIndex = 0; } catch { }
                txtCuantia.Text = "0";
                txtAquien.Text = ".";
                cmbEstadoProceso.SelectedIndex = 0;
                txtNorJucio.Text = "S/N";
                btnBuscaCiudad.Visible = true;

                chkMedidaCautelar.Checked = false;
                chkMedidaCautelar_CheckedChanged(null, null);
            }
        }
        catch (Exception ex)
        {
           // OKMessageBox1.ShowMessage("" + ex);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : COSTOS JUDICIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  COSTOS JUDICIALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdCiudad_Click(object sender, EventArgs e)
    {
        if (txtCodigoCiudadDemanda.Text.Trim().Length > 0)
        {
            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarDatosLugaresXCodigo(txtCodigoCiudadDemanda.Text, out sError);
            if (dt1.Tables[0].Rows.Count > 0)
                txtCiudadDemanda.Text = dt1.Tables[0].Rows[0]["descripcion"].ToString();
            else
            {
                txtCiudadDemanda.Text = "No Existe la Ciudad";
                txtCodigoCiudadDemanda.Text = "";
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblDigitalizaSiNo.Text = "0";
        Response.Redirect("costosjudiciales.aspx");
    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
       

        if (lblNumCredito.Text.Length != 0)
        {
            //cmdGrabar.Visible = true;
            lblDigitalizaSiNo.Text = "1";
            string sActiva = "A";
            IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + lblNumCredito.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentologia debido a que no existe el número de crédito...");
        }


    }

    protected void cmbCostosJudiciales_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiRecibo.Visible = true;
        txtRecibo.Visible = true;
        lblEtiValor.Visible = true;
        txtValor.Visible = true;
        lblEtiNroJuz.Visible = true;
        txtNorJuzgado.Visible = true;
        lblEtiNroJuicio.Visible = true;
        txtNorJucio.Visible = true;
        lblEtiEstadoProceso.Visible = true;
        //cmbEstadoProceso.Visible = true;

        txtNorJuzgado.Enabled = false;
        txtNorJucio.Enabled = false;

        cmbAbogado.Enabled = false;
        divAbogado.Visible = false;

        if (cmbCostosJudiciales.SelectedValue == "1" || cmbCostosJudiciales.SelectedValue == "2")
        {
            cmbAbogado.Enabled = true;
            divAbogado.Visible = true;
        }


        if (cmbCostosJudiciales.SelectedValue == "1" ||
            cmbCostosJudiciales.SelectedValue == "11")//--1 = PREJUDICIAL, 10 = INICIO DE DEMANDA, 11 = CUANTIA INFIMA
        {
            lblEtiRecibo.Visible = false;
            txtRecibo.Visible = false;
            lblEtiValor.Visible = false;
            txtValor.Visible = false;
            lblEtiNroJuz.Visible = false;
            txtNorJuzgado.Visible = false;
            lblEtiNroJuicio.Visible = false;
            txtNorJucio.Visible = false;
            lblEtiEstadoProceso.Visible = false;
            //cmbEstadoProceso.Visible = false;
        }

        //--SE COMENTA HASTA DEFINIR SI ES LO MISMO ACCCION JUDICAL QUE CAUTELAR
        //if (cmbCostosJudiciales.SelectedValue == "10")
        //{
        string sCuantiaCredito, sPV_Error;
        try
        {
            if (!IsPostBack)
                return;

            if (lblAuxBuscaSocio.Text == "1")
                return;

            if (lblNumCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun crédito...");
                return;
            }

            DataSet dt1 = (new clsConsultas((objGeneral)Session["servidor"])).ValorCuantiaCostoJudicial(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                              lblNumCredito.Text, out sCuantiaCredito, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtCuantia.Text = Convert.ToDecimal(sCuantiaCredito).ToString("###,##0.00");
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  VALOR CUANTIA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  VALOR CUANTIA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  VALOR CUANTIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  VALOR CUANTIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sMensajeError, sEtiqueta;
            DatosMedidasCautelares(out sMensajeError, out sEtiqueta);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

      
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  VALOR CUANTIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  VALOR CUANTIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        //}


        if (cmbCostosJudiciales.SelectedValue == "2")
        {
            txtNorJuzgado.Enabled = true;
            txtNorJucio.Enabled = true;
        }
    }

    protected void btnBuscaCiudad_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender2.OnCancelScript = "CancelarLG()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayLG()";
        ModalPopupExtender2.Show();
    }

    protected void chkMedidaCautelar_CheckedChanged(object sender, EventArgs e)
    {
        divTipoMedCautelar.Visible = false;
        if (chkMedidaCautelar.Checked == true)
            divTipoMedCautelar.Visible = true;
    }
}
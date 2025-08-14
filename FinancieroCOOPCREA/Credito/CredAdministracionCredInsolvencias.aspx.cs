using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDeDatos;

public partial class Credito_CredAdministracionCredInsolvencias : System.Web.UI.Page
{
    const string CODIGO_OPCION = "PROC_JUDI_ADMIN_INSOL";
    const string SUBCODIGO = "DOC_PRO_INSOLVENCIA";
    string sError, sMensajeErrorAUDI, sMensajeAUDI, sEtiquetaAUDI, sCodigoErrorAUDI;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            TabContainer1.ActiveTabIndex = 0;
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            listatiposProcesos(out mensajeError, out etiqueta);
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
    }

    #region LISTA CREDITOS INSOLVENCIA
    private void ListaCreditosJudiciales(string paramNumeric, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsTramitesJudiciales((objGeneral)Session["servidor"])).buscaCreditosInsolvencia(rblTipoBusqueda.SelectedValue, paramNumeric, TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosCostosJudi.DataSource = dt.Tables[0];
                    grdCreditosCostosJudi.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CREDITOS INSOLVENCIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CREDITOS INSOLVENCIA";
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

            sEtiqueta = "Exception : LISTA CREDITOS INSOLVENCIA";
            sMensajeError = "Ha ocurrido un error al momento de Listar los Créditos de Costos Judiciales..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    protected void grdCreditosCostosJudi_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdCreditosCostosJudi.Rows.Count; i++)
                grdCreditosCostosJudi.Rows[i].BackColor = System.Drawing.Color.White;

            int numRow = int.Parse(e.CommandArgument.ToString());

            grdCreditosCostosJudi.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

            lblCodSocio.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblCodigoSocioGRDCREDCJ")).Text;
            lblNomSocio.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblNombreSocioGRDCREDCJ")).Text;
            txtNombreDemandado.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblNombreSocioGRDCREDCJ")).Text;
            lblNumeroCredito.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblNumeroCreditoGRDCREDCJ")).Text;
            lblDescripcionProducto.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblDescripcionProductoGRDCREDCJ")).Text;
            lblCanSoli.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblCantidadSolicitadaGRDCREDCJ")).Text;
            lblTotDeuda.Text = ((Label)grdCreditosCostosJudi.Rows[numRow].FindControl("lblTotalDeudaGRDCREDCJ")).Text;

            TabContainer1.ActiveTabIndex = 1;

            detalleCostosJudiciales(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        divNumeroCredito.Visible = false;
        divSocios.Visible = false;
        pnlFechas.Visible = false;
        txtCodigoSocio.Text = "";
        lblNombreSocio.Text = "";
        txtNumeroCredito.Text = "";

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "SO")
            divSocios.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "NC")
            divNumeroCredito.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Visible = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string paramNumeric = "-1", mensajeError, etiqueta;

        if (rblTipoBusqueda.SelectedValue == "SO")
            paramNumeric = txtCodigoSocio.Text;

        if (rblTipoBusqueda.SelectedValue == "NC")
            paramNumeric = txtNumeroCredito.Text;


        ListaCreditosJudiciales(paramNumeric, out mensajeError, out etiqueta);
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

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodigoSocio.Text.Length == 0)
                return;

            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_nombre_socio(" + txtCodigoSocio.Text + ") nombre_socio from dual", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblNombreSocio.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe ningun socio con el código ingresado");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO");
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

    #region ADMINISTRACION
    private void listatiposProcesos(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsTramitesJudiciales((objGeneral)Session["servidor"])).listaTiposProcesos(((objUsario)Session["usuarios"]).SCodigoEmp,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlProceso.DataValueField = "CJ_CODIGO";
                    ddlProceso.DataTextField = "CJ_DESCRIPCION";

                    ddlProceso.DataSource = ds.Tables[0];
                    ddlProceso.DataBind();

                    ddlProceso_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TIPOS PROCESOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPOS PROCESOS";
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

            sEtiqueta = "Exception : LISTA TIPOS PROCESOS";
            sMensajeError = "Ha ocurrido un error al momento de Listar los Créditos de Costos Judiciales..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }
    private void detalleCostosJudiciales(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_DATOS_COSTOS_JUDICIALES(lblNumeroCredito.Text, out sError);
            if (sError.Length == 0)
            {
                grdDetalleCostos.DataSource = ds;
                grdDetalleCostos.DataBind();
            }
            else
            {
                etiqueta = "ERROR : DETALLE PROCESOS JUDICIALES";
                mensajeError = sError;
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

            etiqueta = "Exception : DETALLE PROCESOS JUDICIALES";
            mensajeError = "Ha ocurrido un error al momento de obtener el detalle." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPvError = "", codigoAbogado, codigoCiudad, mensajeError, etiqueta;

        try
        {
            if (lblNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un crédito para continuar con el proceso.");
                return;
            }

            if (ddlProceso.SelectedValue.Length == 0 || txtNombreDemandado.Text.Length == 0 || txtNumeroJuicio.Text.Length == 0 || txtMotivo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información para continuar con le proceso.");
                return;
            }

            DataTable dt = new DataTable("INSOLVENCIA");

            dt.Columns.Add("CJ_CODIGO");
            dt.Columns.Add("OPCION");
            dt.Columns.Add("NUMERO_CREDITO");
            dt.Columns.Add("CODIGO_USUARIO");
            dt.Columns.Add("CJ_MOTIVO");
            dt.Columns.Add("CJ_RECIBO");
            dt.Columns.Add("CJ_VALOR");
            dt.Columns.Add("ESTADO");
            dt.Columns.Add("ABO_CODIGO");
            dt.Columns.Add("CJ_NUMERO");
            dt.Columns.Add("COD_CAUTELAR");
            dt.Columns.Add("COD_TRAMITE");
            dt.Columns.Add("NRO_JUCIO");
            dt.Columns.Add("NRO_JUZGADO");
            dt.Columns.Add("CUANTIA");
            dt.Columns.Add("A_QUIEN");
            dt.Columns.Add("ESTADO_PROCESO");
            dt.Columns.Add("CIUDAD_DEMANDA");
            dt.Columns.Add("MEDIDA_CAUTELAR");

            for (int i = 0; i < grdDetalleCostos.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["CJ_CODIGO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCodigo")).Text;
                dw["OPCION"] = "MOD";
                dw["NUMERO_CREDITO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblNumeroCreditoGRDDET")).Text; 
                dw["CODIGO_USUARIO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCodUsuario")).Text;
                dw["CJ_MOTIVO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblMotivo")).Text;
                dw["CJ_RECIBO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblRecibo")).Text;
                dw["CJ_VALOR"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblValor")).Text;
                dw["ESTADO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblEstado")).Text;
                dw["ABO_CODIGO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCodAbog")).Text;
                dw["CJ_NUMERO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCJNumeroGRD")).Text;
                dw["COD_CAUTELAR"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCodigoCautelarGRD2")).Text;
                dw["COD_TRAMITE"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCodigoTramiteGRD")).Text;
                dw["NRO_JUCIO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblNroJuicioGRD")).Text;
                dw["NRO_JUZGADO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblNroJuzgadoGRD")).Text;
                dw["CUANTIA"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCuantiaGRD")).Text;
                dw["A_QUIEN"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblAquienGRD")).Text;
                dw["ESTADO_PROCESO"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblEstadoProcesoGRD")).Text;
                dw["CIUDAD_DEMANDA"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblCiudadDemandaGRD")).Text;
                dw["MEDIDA_CAUTELAR"] = ((Label)grdDetalleCostos.Rows[i].FindControl("lblMedidaCautelarGRD")).Text;

                dt.Rows.Add(dw);
            }

            codigoAbogado = ((Label)grdDetalleCostos.Rows[0].FindControl("lblCodAbog")).Text;
            codigoCiudad = ((Label)grdDetalleCostos.Rows[0].FindControl("lblCiudadDemandaGRD")).Text;

            DataRow dwNew = dt.NewRow();

            dwNew["CJ_CODIGO"] = ddlProceso.SelectedValue;
            dwNew["OPCION"] = "NEW";
            dwNew["NUMERO_CREDITO"] = lblNumeroCredito.Text;
            dwNew["CODIGO_USUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;
            dwNew["CJ_MOTIVO"] = txtMotivo.Text;
            dwNew["CJ_RECIBO"] = ".";
            dwNew["CJ_VALOR"] = "0";
            dwNew["ESTADO"] = "P";
            dwNew["ABO_CODIGO"] = codigoAbogado;
            dwNew["CJ_NUMERO"] = "-1";
            dwNew["COD_CAUTELAR"] = "0";
            dwNew["COD_TRAMITE"] = "0";
            dwNew["NRO_JUCIO"] = txtNumeroJuicio.Text;
            dwNew["NRO_JUZGADO"] = ".";
            dwNew["CUANTIA"] = "0";
            dwNew["A_QUIEN"] = txtNombreDemandado.Text;
            dwNew["ESTADO_PROCESO"] = "T";
            dwNew["CIUDAD_DEMANDA"] = codigoCiudad;
            dwNew["MEDIDA_CAUTELAR"] = "N";

            dt.Rows.Add(dwNew);

            if ((new clsConsultas((objGeneral)Session["servidor"])).GrabarDatosP_ACT_CABECERA_CJ(((objUsario)Session["usuarios"]).SCodigoEmp, dt, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    ddlProceso.SelectedIndex = 0;
                    txtMotivo.Text = "";
                    txtNumeroJuicio.Text = "";

                    OKMessageBox1.ShowMessage("La información se guardó exitosamente");

                    detalleCostosJudiciales(out mensajeError, out etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlProceso_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProceso.Text = ddlProceso.SelectedValue;
    }
    protected void grdDetalleCostos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Digit")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                int rowNum = int.Parse(row.DataItemIndex.ToString());

                string sNumCostoJudi = ((Label)grdDetalleCostos.Rows[rowNum].FindControl("lblCJNumeroGRD")).Text;

                if (lblNumeroCredito.Text.Length != 0)
                {
                    string sActiva = "A";
                    IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + CODIGO_OPCION + "&SUBCODIGO=" + SUBCODIGO + "&CODIGO_SOCIO=" + lblCodSocio.Text + "&NUMERO_OPERACION=" + lblNumeroCredito.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sNumCostoJudi;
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
    #endregion
}
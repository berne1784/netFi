using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosWSMunicipioCuenca;
using CapaDatosObjetos;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using CapaDeValidacion;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosExtremeMediator;
using System.Configuration;
using CapaDatosExtremeMediator.Modelos;
using CapaDatosPagoServicios;

public partial class MunicipioCuenca_MCPagosRubrosImpuestos : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string sCodigoIP = "4";
    const string CODIGO_OPCION = "C_RECAU_MUNI_CUENCA";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        //preparaImpresionComandos();
        preparaImpresionNeo();

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        //***************APERTURA CAJA*****
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "GRD", "AbrirGRD();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sAux;
            CargarBilletes(out sMensajeError, out sEtiqueta);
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

            CredencialesWS(out sMensajeError, out sEtiqueta);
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

            IVA(out sMensajeError, out sEtiqueta);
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

            ListaTransacciones(out sMensajeError, out sEtiqueta);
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

            perturaCaja(out sMensajeError, out sEtiqueta, out sAux);
            /*if (sAux == "0")
            {
                if (sMensajeError.Length != 0)
                {
                    SINOMessageBox2.ShowMessage(sMensajeError + "<br>" +
                                               "¿Desea Aperturar Caja?", sEtiqueta);
                    return;
                }
            }
            else
            {
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }*/

            dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
            ViewState.Add("serie", dtSerie);
            grdSeries.DataSource = dtSerie;
            grdSeries.DataBind();

            lblValorDesgloseSeries.Text = "NEW";


            dsTransacciones.dtSeriesBilletesDataTable dtSerie50 = new dsTransacciones.dtSeriesBilletesDataTable();
            ViewState.Add("serie50", dtSerie50);
            grdSeries50.DataSource = dtSerie50;
            grdSeries50.DataBind();

            lblValorDesgloseSeries50.Text = "NEW";

            TabContainer1.ActiveTabIndex = 0;

            grdDetallePagos.Visible = false;
            btnAnularPago.Visible = false;
            btnImprimir.Visible = false;

            divObservacionesReverso.Visible = false;
            txtObservaciones.Text = null;

            lblTotalGeneral.Text = "0.00";
        }
    }

    public void perturaCaja(out string sMensajeError, out string sEtiqueta, out string sAux)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";
        sAux = "0";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            string ss = (new clsInformacion((objGeneral)Session["servidor"])).ValidaAperturaCaja(
                    objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, "1", "1", "1", "1",
                    "1", objUse.SCodigoUser, out sError);

            if (ss.Length != 0)
            {
                sAux = "0";
                sEtiqueta = "MENSAJE";
                sMensajeError = ss;
            }
        }
        catch (Exception ex)
        {
            sAux = "1";
            sEtiqueta = "Exception : APERTURA CAJA";
            sMensajeError = "" + ex;
        }
    }

    private void CredencialesWS(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        try
        {
            DataSet ds = (new clsProcedimientosMCUE((objGeneral)Session["servidor"])).Credenciales(sCodigoIP, "2", "V", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["URL"].ToString().Length != 0 && ds.Tables[0].Rows[0]["ADQUIRIENTE"].ToString().Length != 0 &&
                           ds.Tables[0].Rows[0]["TERMINAL"].ToString().Length != 0)
                        {
                            lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                            lblAdquiriente.Text = ds.Tables[0].Rows[0]["ADQUIRIENTE"].ToString();
                            lblterminal.Text = ds.Tables[0].Rows[0]["TERMINAL"].ToString();

                            lblCodigoProductoTN.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                            lblCodigoTransaccionTN.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                            lblCodigoConceptoTN.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();
                            lblCuentaDeposito.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                            lblRucGAD.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                            /*lblCodigoTransaccionOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                            lblCodigoConceptoOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();*/

                            lblCodigoProdReverso.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                            lblCodigoTransaReverso.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                            lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();

                            txtValorComision.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                            lblValorComisionAUX.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE 1";
                            sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : CREDENCIALES";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                sMensajeError = sPVError;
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #region DESGLOSE DE BILLETES
    void CargarBilletes(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).CargarDatosEfectivo(objUse.SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdBilletes.DataSource = dt1.Tables[0];
                grdBilletes.Visible = true;
                grdBilletes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR BILLETES";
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

            sEtiqueta = "Exception : CARGAR BILLETES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        try
        {
            lblCantidadBilletes.Text = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
            lblCantidadBilletes50.Text = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);
        }
        catch (Exception ex)
        {
            lblMensajeDesgloseEfec.Text = "Exception : SALIR DESGLOSE <br>" + ex;
        }
    }
    #endregion

    //--Pasamos los datos a un DataTable
    public DataTable ToDataTable<T>(IEnumerable<T> collection)
    {
        DataTable newDataTable = new DataTable();
        Type impliedType = typeof(T);
        PropertyInfo[] _propInfo = impliedType.GetProperties();
        foreach (PropertyInfo pi in _propInfo)
            newDataTable.Columns.Add(pi.Name, pi.PropertyType);

        foreach (T item in collection)
        {
            DataRow newDataRow = newDataTable.NewRow();
            newDataRow.BeginEdit();
            foreach (PropertyInfo pi in _propInfo)
                newDataRow[pi.Name] = pi.GetValue(item, null);
            newDataRow.EndEdit();
            newDataTable.Rows.Add(newDataRow);
        }
        return newDataTable;
    }

    private void GenerarSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosMCUE(objGen)).SecuenciaConsulta(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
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

            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void IVA(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosMCUE(objGen)).DatosIVA(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        ddlPorcentajeIVA.DataTextField = "descrip_cod_secun";
                        ddlPorcentajeIVA.DataValueField = "valor";
                        ddlPorcentajeIVA.DataSource = ds.Tables[0];
                        ddlPorcentajeIVA.DataBind();
                    }
                    else
                    {
                        sEtiqueta = "";
                        sMensajeError = "Falta Parametrización de % IVA tabla.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : IVA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : IVA";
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

            sEtiqueta = "Exception : IVA";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarInfoConsulta(DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        string sSecuencia = "";
        DataSet ds = null;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            GenerarSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            if (sSecuencia.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia de la consulta.");
                return;
            }


            if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GuardarInformacionConsulta(sSecuencia, txtIdentificacion.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            dt, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR INFO. CONSULTA";
                    sMensajeError = sPVError;
                }
                else
                {
                    ddlSocio.SelectedIndex = 0;
                    lblCodigoSocio.Text = "";
                    txtTelefono.Text = "";
                    txtEmail.Text = "";

                    //**OJO QUITAR
                    /*lblIdentificacionContribuyente.Text = txtIdentificacion.Text;*/

                    CargarDatos("CAB", sSecuencia, "", "", lblIdentificacionContribuyente.Text, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        grdDatosRubros.DataSource = ds.Tables[0];
                        grdDatosRubros.DataBind();

                        /*if (ds.Tables[1].Rows[0]["SOCIO"].ToString() == "N")
                        {
                            txtTelefono.Enabled = true;
                            txtEmail.Enabled = true;
                        }*/

                        txtTelefono.Enabled = true;
                        txtEmail.Enabled = true;

                        ddlSocio.SelectedValue = ds.Tables[1].Rows[0]["SOCIO"].ToString();
                        lblCodigoSocio.Text = ds.Tables[1].Rows[0]["CODIGO_SOCIO"].ToString();
                        txtTelefono.Text = ds.Tables[1].Rows[0]["NUMERO"].ToString();
                        txtEmail.Text = ds.Tables[1].Rows[0]["EMAIL"].ToString();

                        if (ddlSocio.SelectedValue == "N")
                        {
                            txtValorComision.Text = lblValorComisionAUX.Text;
                            CalcularIVA(out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length != 0)
                                return;
                        }
                    }
                    else
                    {
                        return;
                    }
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR INFO. CONSULTA";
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

            sEtiqueta = "Exception :  GUARDAR INFO. CONSULTA";
            sMensajeError = "Ha ocurrido un error al momento de guardar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarTramas(string sJsonPago, string sCodigoSocio, string sIdentificacionContribuyente, string sNombreContribuyente, string sTotalRubros,
                               string sTipoTrama, string sSecuenciaPago, string sAutorizacion, string sCodigoError, string sMensajeError,
                               string sDescripcionError, string sSecuencia, out string sMensajeErrorFuncion, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeErrorFuncion = "";

        try
        {
            if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GuardarTramasPagos(sJsonPago, sCodigoSocio, sIdentificacionContribuyente, sNombreContribuyente, sTotalRubros,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, sTipoTrama, sSecuenciaPago,
                                                                            sAutorizacion, sCodigoError, sMensajeError, sDescripcionError, sSecuencia, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA";
                    sMensajeErrorFuncion = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMA";
                sMensajeErrorFuncion = sError;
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

            sEtiqueta = "Exception :  GUARDAR TRAMA";
            sMensajeErrorFuncion = "Ha ocurrido un error al momento de guardar las tramas." + "<br>" +
                                   "Mensaje de Error: " + ex.Message + "<br>" +
                                   "Número Línea: " + linea;
        }
    }

    private void CargarDatos(string sTipoBusqueda, string sIDConsulta, string sCodigoRubro, string sClaveCatastral, string sNumeroIDContri,
                             out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosMCUE(objGen)).DatosRubros(sTipoBusqueda, sIDConsulta, sCodigoRubro, sClaveCatastral, sNumeroIDContri, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dsOUT = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS RUBROS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS RUBROS";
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

            sEtiqueta = "Exception : DATOS RUBROS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CalcularIVA(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            decimal sIva = 0, sValorIVa = 0;

            sIva = Convert.ToDecimal(Convert.ToDecimal(ddlPorcentajeIVA.SelectedValue) / 100);

            sValorIVa = Convert.ToDecimal(Convert.ToDecimal(txtValorComision.Text) * sIva);

            txtValorComision.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorComision.Text) + sValorIVa).ToString("#####0.00");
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

            sEtiqueta = "Exception : CALCULAR IVA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GenerarSecuenciaPago(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosMCUE(objGen)).SecuenciaPago(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString().PadLeft(6, '0');
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SECUENCIA PAGO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA PAGO";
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

            sEtiqueta = "Exception : SECUENCIA PAGO";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaTransacciones(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).LisTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoIP, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();

                    txtValorTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recuadacion"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TRANSACCIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TRANSACCIONES";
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

            sEtiqueta = "Exception : LISTA TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar las transacciones." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void sConceptosComision(string sSocio, out string sCodigoOTTransaccion, out string sCodigoOTConcepto, out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sCodigoOTTransaccion = "";
        sCodigoOTConcepto = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            if (sSocio == "S")//--Es socio
            {
                DataSet ds = ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'SINIVA' and codigo_ip = 4", out sError));
                if (sError.Length == 0)
                {
                    sCodigoOTTransaccion = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    sCodigoOTConcepto = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                }
                else
                {
                    sEtiqueta = "ERROR : CONCEPTOS COMISIÓN";
                    sMensajeError = sError;
                }
            }

            if (sSocio == "N")//--No es Socio
            {
                DataSet ds = ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'CONIVA' and codigo_ip = 4", out sError));
                if (sError.Length == 0)
                {
                    sCodigoOTTransaccion = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    sCodigoOTConcepto = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                }
                else
                {
                    sEtiqueta = "ERROR : CONCEPTOS COMISIÓN";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception : CONCEPTOS COMISIÓN";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    #region IMPRIMIR
    void ImprimirComprobante(string sSecuenciaPago, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError, sClaveCatastral, sCodigoRubro;

        sEtiqueta = "";
        sMensajeError = "";

        //sSecuenciaPago = "000263";

        try
        {
            DataSet ds = ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).DatosImpresion(sSecuenciaPago, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : DATOS IMPRESIÓN";
                    sMensajeError = sPVError;
                    return;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : DATOS IMPRESIÓN";
                sMensajeError = sPVError;
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            /*string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);*/

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = ("          " + obj.SNomEmp);
            L.Add(s);

            s = ("       COMPROBANTE DE PAGO ");
            L.Add(s);
            s = (" IMPUESTOS GAD MUNICIPAL DE CUENCA");
            L.Add(s);

            s = (" Contribuyente: " + ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString());
            L.Add(s);

            s = (" Cedula/RUC: " + ds.Tables[0].Rows[0]["id_contribuyente"].ToString());
            L.Add(s);

            s = (" No. Autorizacion: " + ds.Tables[0].Rows[0]["autorizacion"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" TOTAL RUBROS:       " + ds.Tables[0].Rows[0]["total_rubros"].ToString().PadLeft(7));
            L.Add(s);
            s = (" COMISION:           " + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:    " + ds.Tables[0].Rows[0]["total_pagar"].ToString().PadLeft(7));
            L.Add(s);

            s = "";
            L.Add(s);

            s = (" ****** DETALLE ******");
            L.Add(s);

            sClaveCatastral = ds.Tables[1].Rows[0]["clavecatastral"].ToString();
            sCodigoRubro = ds.Tables[1].Rows[0]["codigorubro"].ToString();

            s = (" Clave Catastral: " + sClaveCatastral);
            L.Add(s);
            s = (" Rubro: " + sCodigoRubro + " " + ds.Tables[1].Rows[0]["nombrerubro"].ToString());
            L.Add(s);

            s = (" TITULO    |    AÑO     |    VALOR    ");
            L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                if (sClaveCatastral != ds.Tables[1].Rows[i]["clavecatastral"].ToString() &&
                   sCodigoRubro != ds.Tables[1].Rows[i]["codigorubro"].ToString())
                {
                    s = ("Clave Catastral: " + sClaveCatastral);
                    L.Add(s);
                    s = ("Rubro: " + sCodigoRubro + " " + ds.Tables[1].Rows[i]["nombrerubro"].ToString());
                    L.Add(s);

                    sClaveCatastral = ds.Tables[1].Rows[i]["clavecatastral"].ToString();
                    sCodigoRubro = ds.Tables[1].Rows[i]["codigorubro"].ToString();

                    s = (" TITULO    |    AÑO     |    VALOR    ");
                    L.Add(s);
                }


                s = ("  " + ds.Tables[1].Rows[i]["titulo"].ToString().PadRight(9) + "|" + ds.Tables[1].Rows[i]["anio"].ToString().PadLeft(8).PadRight(12) + "|" + ds.Tables[1].Rows[i]["totalapagar"].ToString().PadLeft(9));
                L.Add(s);
            }

            s = ("");
            L.Add(s);

            s = (" Fecha de pago: " + ds.Tables[0].Rows[0]["fecha_registro"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("       " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" ------------------------------");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = (" Este comprobante es valido");
            L.Add(s);
            s = (" para tramites municipales.");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("             Ingrese a         ");
            L.Add(s);
            s = (" serviciosweb.cuenca.gob.ec/impresioncartas/");
            L.Add(s);
            s = (" y obtenga su comprobante de pago.");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" ~~~~~GRACIAS POR SU PAGO~~~~~");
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

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);

            agregarTexto(L);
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir el comprobante." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : IMPRIMIR COMPROBANTE");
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
            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\MCUE_" + sIP + ".txt";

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

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\MCUE_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < L.Count; i++)
            {
                texto = L[i];

                sw.WriteLine(texto);
            }
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }
    /*
    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            //////////////////////////////////////
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed

            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\MuniCuenca_" + sIP + ".txt";

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);

            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  

            ClientPrintJob cpj = new ClientPrintJob();

            //set file to print...
            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            ////set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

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

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\MuniCuenca_" + sIP + ".txt";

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

        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);


    }

    */
    #endregion

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        ImprimirComprobante(lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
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

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/APERTURACAJA.aspx");
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            if ((new clsProcedimientosMCUE(objGen)).GeneraTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                    txtValorTotalRecaudacion.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                    ((objUsario)Session["usuarios"]).SCodigoUser,sCodigoIP, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Transacciones Generadas Exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR TRANSACCIONES");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sStatusCode, sResultInfo, sDatos, sMensajeError="", sEtiqueta;
        DataSet ds = null;
        string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
        CabeceraExtreme respuestaConsultaMC = null;
        string sMsgError = "";
        string sRetCode = "";
        string sMappedRespCode;

        try
        {
            if (txtIdentificacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de identificación.");
                return;
            }

            //(new clsConsumoWS()).ConsultaWS(lblURL.Text + "/" + txtIdentificacion.Text, out sStatusCode, out sResultInfo, out sDatos, out sMensajeError);
            respuestaConsultaMC = (new clsConsultas((objGeneral)Session["servidor"])).consultaEntidades<CabeceraExtreme>(maquinaIP, "11100", "1000", "",
                                                                                txtIdentificacion.Text, "", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                out sMsgError, out sMappedRespCode, out sRetCode);
            if (sMsgError.Equals("ALL: TRANSACCION CORRECTA"))
            {
                //sDatos = @"{ ""clsJson"":" + sDatos + "}";
                //    var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsDatosConsulta>(sDatos);

                List<DetalleCabecera> detallesList = respuestaConsultaMC.detallesList;

                DataTable data = new DataTable();

                data.Columns.Add(new DataColumn("titulo", typeof(string)));
                data.Columns.Add(new DataColumn("recargo", typeof(string)));
                data.Columns.Add(new DataColumn("porcentajeExoneracion", typeof(string)));
                data.Columns.Add(new DataColumn("nombreRubro", typeof(string)));
                data.Columns.Add(new DataColumn("nombre", typeof(string)));
                data.Columns.Add(new DataColumn("intereses", typeof(string)));
                data.Columns.Add(new DataColumn("indentificacion", typeof(string)));
                data.Columns.Add(new DataColumn("totalAPagar", typeof(string)));
                data.Columns.Add(new DataColumn("fechaEmision", typeof(string)));
                data.Columns.Add(new DataColumn("direccion", typeof(string)));
                data.Columns.Add(new DataColumn("descuento", typeof(string)));
                data.Columns.Add(new DataColumn("codigoRubro", typeof(string)));
                data.Columns.Add(new DataColumn("codgrupo", typeof(string)));
                data.Columns.Add(new DataColumn("claveCatastral", typeof(string)));
                data.Columns.Add(new DataColumn("anio", typeof(string)));
                data.Columns.Add(new DataColumn("abonos", typeof(string)));
                data.Columns.Add(new DataColumn("exoneracion", typeof(string)));
                data.Columns.Add(new DataColumn("valorEmision", typeof(string)));

                foreach (var detalle in detallesList)
                {
                    DataRow dw = data.NewRow();
                    dw["titulo"] = detalle.impuestoIdentificador;
                    dw["recargo"] = detalle.multa;
                    dw["porcentajeExoneracion"] = detalle.descuentoRecargo;
                    dw["nombreRubro"] = detalle.descripcion;
                    dw["nombre"] = respuestaConsultaMC.nombreDeudor;
                    dw["intereses"] = detalle.interes;
                    dw["indentificacion"] = respuestaConsultaMC.cedulaDeudor;
                    dw["totalAPagar"] = detalle.valorTotal;
                    dw["fechaEmision"] = detalle.emision;
                    dw["direccion"] = detalle.referencia;
                    dw["descuento"] = detalle.descuentoCuenta;
                    dw["codigoRubro"] = detalle.codigo;
                    dw["codgrupo"] = detalle.rubro;
                    dw["claveCatastral"] = respuestaConsultaMC.medidor;
                    dw["anio"] = detalle.fecha;
                    dw["abonos"] = detalle.concepto;
                    dw["exoneracion"] = detalle.exoneracion;
                    dw["valorEmision"] = detalle.valorEmision;
                    data.Rows.Add(dw);
                }
               

                lblNombreContribuyente.Text = data.Rows[0]["nombre"].ToString();
                lblIdentificacionContribuyente.Text = data.Rows[0]["indentificacion"].ToString();

                    GuardarInfoConsulta(data, out sMensajeError, out sEtiqueta);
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
                    btnConsultar.Enabled = false;
                /*}
                else
                {
                    var sDatosLDAP = new JavaScriptSerializer().Deserialize<RespuestaError>(sDatos);
                    OKMessageBox1.ShowMessage(sStatusCode + " " + sDatosLDAP.mensaje, "MENSAJE WS");
                }*/
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA WS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA WS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDatosRubros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataSet ds = null;
        string sMensajeError, sEtiqueta;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                GridView gv_Child = (GridView)e.Row.FindControl("grdRubrosDet");

                CargarDatos("DET", ((Label)e.Row.FindControl("lbIDConsultaGRDRUB")).Text, ((Label)e.Row.FindControl("lblCodigoRubroGRDRUB")).Text,
                            ((Label)e.Row.FindControl("lblClaveCatastralGRDRUB")).Text, "", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    gv_Child.DataSource = ds;
                    gv_Child.DataBind();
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

                lblTotalGeneral.Text = Convert.ToDecimal(Convert.ToDecimal(lblTotalGeneral.Text) + Convert.ToDecimal(((Label)e.Row.FindControl("lbltotalPagarRubGRDRUB")).Text)).ToString();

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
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

    protected void grdRubrosDet_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    protected void chkSeleccionaRC_CheckedChanged(object sender, EventArgs e)
    {
        Decimal sSumaRubros = 0, sSumaRubrosDetalle = 0;
        try
        {
            
            for (int i = 0; i < grdDatosRubros.Rows.Count; i++)
            {
                if (((CheckBox)grdDatosRubros.Rows[i].FindControl("chkSeleccionaRC")).Checked == true)
                {
                    GridView GVChildDet = ((GridView)grdDatosRubros.Rows[i].FindControl("grdRubrosDet"));

                    for (int j = 0; j < GVChildDet.Rows.Count; j++)
                    {
                        ((CheckBox)GVChildDet.Rows[j].FindControl("chkSeleccionaRD")).Checked = true;
                    }

                    sSumaRubros += Convert.ToDecimal(((Label)grdDatosRubros.Rows[i].FindControl("lbltotalPagarRubGRDRUB")).Text);
                }
                else
                {
                    GridView GVChildDet = ((GridView)grdDatosRubros.Rows[i].FindControl("grdRubrosDet"));

                    for (int j = 0; j < GVChildDet.Rows.Count; j++)
                    {

                        if (ClaveCatastralGRD.Value == ((Label)GVChildDet.Rows[j].FindControl("lblClaveCatastralGRDDET")).Text &&
                            CodigoRubroGRD.Value == ((Label)GVChildDet.Rows[j].FindControl("lblCodigoRubroGRDDET")).Text)
                        {
                            ((CheckBox)GVChildDet.Rows[j].FindControl("chkSeleccionaRD")).Checked = false;
                        }
                        else
                        {
                            if (((CheckBox)GVChildDet.Rows[j].FindControl("chkSeleccionaRD")).Checked != true)
                                ((CheckBox)GVChildDet.Rows[j].FindControl("chkSeleccionaRD")).Checked = false;
                            else
                                sSumaRubrosDetalle += Convert.ToDecimal(((Label)GVChildDet.Rows[j].FindControl("lblTotalPagarGRDDET")).Text);
                        }
                    }
                }
            }

            txtTotalRubros.Text = Convert.ToDecimal(sSumaRubros + sSumaRubrosDetalle).ToString("#####0.00");

            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaRD_CheckedChanged(object sender, EventArgs e)
    {
        Decimal sSumaRubros = 0;
        int aux = 0;
        GridView GVChildDet = null;
        try
        {
            for (int i = 0; i < grdDatosRubros.Rows.Count; i++)
            {

                GVChildDet = ((GridView)grdDatosRubros.Rows[i].FindControl("grdRubrosDet"));

                for (int j = 0; j < GVChildDet.Rows.Count; j++)
                {
                    if (((CheckBox)GVChildDet.Rows[j].FindControl("chkSeleccionaRD")).Checked == true)
                    {
                        sSumaRubros += Convert.ToDecimal(((Label)GVChildDet.Rows[j].FindControl("lblTotalPagarGRDDET")).Text);
                        aux++;
                    }
                    else
                        ((CheckBox)grdDatosRubros.Rows[i].FindControl("chkSeleccionaRC")).Checked = false;
                }

                if (aux == GVChildDet.Rows.Count)
                    ((CheckBox)grdDatosRubros.Rows[i].FindControl("chkSeleccionaRC")).Checked = true;

                aux = 0;
            }


            txtTotalRubros.Text = Convert.ToDecimal(sSumaRubros).ToString("#####0.00");

            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region REGISTRO DE SERIE DE BILLETES
    protected void btnRegBilletes_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

            txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

            dtDetalle.Clear();
            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();

            if (txtNumeroBilletes100.Text.Length != 0)
            {
                for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                {
                    dtDetalle.Rows.Add("1",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "100",//***valor
                                       ""//***serie_billete
                                        );

                    sSuma = sSuma + sValor;
                }
            }

            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();
            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);


            #region billetes 50

            txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

            dtDetalle50.Clear();
            ViewState["serie50"] = dtDetalle50;
            grdSeries50.DataSource = dtDetalle50;
            grdSeries50.DataBind();

            if (txtNumeroBilletes50.Text.Length != 0)
            {
                for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                {
                    dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                    sSuma50 = sSuma50 + sValor50;
                }
            }

            ViewState["serie50"] = dtDetalle50;
            grdSeries50.DataSource = dtDetalle50;
            grdSeries50.DataBind();
            lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

            #endregion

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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de registrar la serie de los billetes." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : RESGISTRO SERIE");
        }
    }

    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas_Click(null, null);
    }

    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas50_Click(null, null);
    }

    protected void btnGenerarFilas50_Click(object sender, EventArgs e)
    {
        try
        {

            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor50 = 50, sSuma50 = 0;
            lblMensajeDesglose.Text = null;
            #region billetes 50

            if (grdSeries50.Rows.Count == 0)
            {

                if (lblCantidadBilletes50.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                        lblValorDesgloseSeries50.Text = null;

                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }

                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        //lblValorDesgloseSeries.Text = Convert.ToString(sSuma50);

                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }


                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle50.Clear();
                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                        sSuma50 = sSuma50 + sValor50;
                    }


                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ModalPopupExtender6.Show();
                    //return;
                }

                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                    txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes50.Text;
                    sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {

                    if (Convert.ToInt16(txtNumeroBilletes50.Text) < grdSeries50.Rows.Count) // la grilla tiene mas registros que el numero de billetes 50 elimina la diferencia
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont50 = grdSeries50.Rows.Count;
                        dtDetalle50.Clear();
                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text) - cont50; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);

                            ViewState["serie50"] = dtDetalle50;
                            grdSeries50.DataSource = dtDetalle50;
                            grdSeries50.DataBind();
                            lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                            ModalPopupExtender6.Show();
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>" + ex;
        }
    }

    protected void btnGenerarFilas_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            int sValor = 100, sSuma = 0;
            lblMensajeDesglose.Text = null;

            #region billetes 100
            if (grdSeries.Rows.Count == 0)//genera solo la primera vez
            {
                if (lblCantidadBilletes.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

                        lblValorDesgloseSeries.Text = null;


                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }

                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }


                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle.Clear();
                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma = sSuma + sValor;
                    }


                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ModalPopupExtender6.Show();
                    //return;
                }
                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                    txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                    sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < grdSeries.Rows.Count)
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont100 = grdSeries.Rows.Count;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text) - cont100; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);

                            ViewState["serie"] = dtDetalle;
                            grdSeries.DataSource = dtDetalle;
                            grdSeries.DataBind();
                            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        }
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>" + ex;
        }
    }

    protected void grdSeries_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma = 0;
        try
        {
            if (lblCantidadBilletes.Text == "")
            {
                lblCantidadBilletes.Text = "0";
            }
            if (e.CommandName == "eliminar100")
            {
                if (grdSeries.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle = (DataTable)ViewState["serie"];
                        ViewState["serie"] = dtDetalle;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle.Rows.RemoveAt(rowNum);
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR DETALLE DENOMINACION  $100.00");
        }
    }

    protected void grdSeries50_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma50 = 0;
        try
        {
            if (lblCantidadBilletes50.Text == "")
            {
                lblCantidadBilletes50.Text = "0";
            }
            if (e.CommandName == "eliminar50")
            {
                if (grdSeries50.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries50.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes50.Text;
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                        ViewState["serie50"] = dtDetalle50;
                        dtDetalle50.Clear();

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle50.Rows.RemoveAt(rowNum);
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR DETALLE DENOMINACION  $50.00");
        }
    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeDesglose.Text = null;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                if (((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes  de alta denominacion ($100.00)...";
                    ModalPopupExtender6.Show();
                }
            }
            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                if (((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim().Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes de alta denominacion ($50.00)...";
                    ModalPopupExtender6.Show();
                }
            }
        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : REGISTRO SERIE <br>" + ex;
            ModalPopupExtender6.Show();
        }
    }
    #endregion

    protected void btnNuevoPagoEtapa_Click(object sender, EventArgs e)
    {
        Response.Redirect("MCPagosRubrosImpuestos.aspx");
    }

    protected void btnGuardarPago_Click(object sender, EventArgs e)
    {
        GridView GVChildDet;
        string sSecuenciaPago, sMensajeErrorFuncion, sMensajeErrorOut, sEtiqueta, sAutorizacion, sCodigoError, sDescripcionError,
               sOutDevFechaTN = "", sOutDevConcepTN = "", sOutDevNumeTransaccionTN = "", sOutDevFechaOT = "", sOutDevNumeTransaccionOT = "",
               sNumBilletes, sNumBilletes50, sTipoID = "", sMensajeError, sValorComisionAUX, sValorComisionNoSocio, sCodigoOTTransaccion, sCodigoOTConcepto;

        decimal sIva = 0, sValorIVa = 0;

        string dtBJson = "", dtSerieJson = "", sJsonPagoNew, sSecuenciaPagoTransa,
                   datosTransaRevePago, datosComision, datosTransaccion, datosReverso, sMappedRespCode, sRetCode,
                   sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, comisionTrasa, comisionConcep, sActionCode, sMensajeCore;
        //Respuesta de Pago
        string MsgErr, sRespCode;

        string sPVError, sError;

        RubrosAPagar sParametrosJSONnew = new RubrosAPagar();
        List<rubrosPagar> sParametrosRubrosNew = new List<rubrosPagar>();

        try
        {
            CabTitulos sParametrosJSON = new CabTitulos();

            List<Titulo> sParametrosTitulos = new List<Titulo>();

            if (txtIdentificacion.Text.Length == 0 || lblNombreContribuyente.Text.Length == 0 || ddlSocio.SelectedValue == "0" ||
                txtTelefono.Text.Length == 0 || txtEmail.Text.Length == 0 || lblIdentificacionContribuyente.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Los datos del contribuyente no estan completos. Verifique la información.");
                return;
            }

            if (txtNombrePerRealTRX.Text.Length == 0 || txtIDPersonaRealiTRX.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la información de la persona que realiza la transacción.");
                return;
            }

            if (txtTotalRubros.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor total de rubros.");
                return;
            }

            if (Convert.ToDecimal(txtTotalRubros.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor total de rubros tiene que ser mayor a cero(0).");
                return;
            }

            if (txtValorComision.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la comisión.");
                return;
            }

            if (Convert.ToDecimal(txtValorComision.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor de la comisión tiene que ser mayor a cero(0).");
                return;
            }

            if (txtTotalPagar.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor total a pagar.");
                return;
            }

            if (txtValorRecibido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor recibido.");
                return;
            }

            if (Convert.ToDecimal(txtTotalPagar.Text) != Convert.ToDecimal(txtValorRecibido.Text))
            {
                OKMessageBox1.ShowMessage("El Total a Pagar es diferente al Valor Recibido.");
                return;
            }

            if (lblValorComisionAUX.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el valor de la comsión.");
                return;
            }

            if (ddlSocio.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Por favor verificar si es socio de la cooperativa.");
                return;
            }

            if (ddlSocio.SelectedValue == "S")
            {
                if (Convert.ToDecimal(txtValorComision.Text) != Convert.ToDecimal(lblValorComisionAUX.Text))
                {
                    OKMessageBox1.ShowMessage("El valor de la comisión no corresponde al socio.", "SOCIO");
                    return;
                }

            }

            if (ddlSocio.SelectedValue == "N")
            {
                sValorComisionAUX = lblValorComisionAUX.Text;

                sIva = Convert.ToDecimal(Convert.ToDecimal(ddlPorcentajeIVA.SelectedValue) / 100);

                sValorIVa = Convert.ToDecimal(Convert.ToDecimal(sValorComisionAUX) * sIva);

                sValorComisionNoSocio = Convert.ToDecimal(Convert.ToDecimal(lblValorComisionAUX.Text) + sValorIVa).ToString("#####0.00");

                if (Convert.ToDecimal(txtValorComision.Text) != Convert.ToDecimal(sValorComisionNoSocio))
                {
                    OKMessageBox1.ShowMessage("El valor de la comisión no corresponde al socio.", "NO SOCIO");
                    return;
                }

            }

            //--Obenemos la configuracion para el deposito de la comision de acuerdo a si es socio o no de la cooperativa.
            sConceptosComision(ddlSocio.SelectedValue, out sCodigoOTTransaccion, out sCodigoOTConcepto, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionOT.Text = sCodigoOTTransaccion;
                lblCodigoConceptoOT.Text = sCodigoOTConcepto;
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

            if (lblCodigoTransaccionOT.Text.Length == 0 || lblCodigoConceptoOT.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existen las transacciones de la comisión. Por favor informar a sistemas.");
                return;
            }

            //-- DESGLOSE DE BILLETES
            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }
            //----FIN DESGLOS DE BILLETES

            //----SERIE DE BILLETES
            DataTable dtSeries = new DataTable();

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes50.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                    return;
                }
            }

            decimal dvalordepositoaltadenominacion = 0;
            decimal dvalordeposito50billete = 0;
            decimal dvalordeposito100billete = 0;

            if (lblValorDesgloseSeries.Text != "NEW")
            {
                dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
            }
            if (lblValorDesgloseSeries50.Text != "NEW")
            {
                dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
            }
            dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);
            //---FIN SERIES


            //---GENERAMOS LA SECUENCIA PARA EL PAGO
            GenerarSecuenciaPago(out sSecuenciaPago, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            if (sSecuenciaPago.Length != 0)
            {
                if (sSecuenciaPago.Length != 6)
                {
                    OKMessageBox1.ShowMessage("La secuencia no tiene el formato correcto. " + sSecuenciaPago);
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :SECUENCIA PAGO", sSecuenciaPago, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    /*if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SECUENCIA PAGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }*/
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe la secuencia para el pago.");
                return;
            }
            //---FIN GENERACION DE SECUENCIA 

            //---VERIFICAMOS LOS RUBROS SELECCIONADOS PARA EL PAGO
            DataTable dtRubros = new DataTable();

            dtRubros.Columns.Add("pn_id_consulta");
            dtRubros.Columns.Add("pv_id_contribuyente");
            dtRubros.Columns.Add("pn_num_registro");
            dtRubros.Columns.Add("pn_anio");
            dtRubros.Columns.Add("pv_clavecatastral");
            dtRubros.Columns.Add("pv_titulo");
            dtRubros.Columns.Add("pv_codigorubro");
            dtRubros.Columns.Add("pn_total_rubros");

            sParametrosJSON.fechaHoraLocal = "";
            sParametrosJSON.fechaCompensacion = System.DateTime.Now.ToString("yyyyMMdd");
            sParametrosJSON.adquiriente = lblAdquiriente.Text;
            sParametrosJSON.secuencia = sSecuenciaPago;
            sParametrosJSON.terminal = lblterminal.Text;

            for (int i = 0; i < grdDatosRubros.Rows.Count; i++)
            {
                GVChildDet = ((GridView)grdDatosRubros.Rows[i].FindControl("grdRubrosDet"));

                for (int j = 0; j < GVChildDet.Rows.Count; j++)
                {
                    if (((CheckBox)GVChildDet.Rows[j].FindControl("chkSeleccionaRD")).Checked == true)
                    {
                        DataRow dw = dtRubros.NewRow();

                        dw["pn_id_consulta"] = ((Label)GVChildDet.Rows[j].FindControl("lblIdConsultaGRDDET")).Text;
                        dw["pv_id_contribuyente"] = lblIdentificacionContribuyente.Text;
                        dw["pn_num_registro"] = ((Label)GVChildDet.Rows[j].FindControl("lblNumeroRegistroGRDDET")).Text;
                        dw["pn_anio"] = ((Label)GVChildDet.Rows[j].FindControl("lblAnioGRDDET")).Text;
                        dw["pv_clavecatastral"] = ((Label)GVChildDet.Rows[j].FindControl("lblClaveCatastralGRDDET")).Text;
                        dw["pv_titulo"] = ((Label)GVChildDet.Rows[j].FindControl("lblTituloGRDDET")).Text;
                        dw["pv_codigorubro"] = ((Label)GVChildDet.Rows[j].FindControl("lblCodigoRubroGRDDET")).Text;
                        dw["pn_total_rubros"] = ((Label)GVChildDet.Rows[j].FindControl("lblTotalPagarGRDDET")).Text;

                        dtRubros.Rows.Add(dw);

                        sParametrosTitulos.Add(new Titulo()
                        {
                            titulo = ((Label)GVChildDet.Rows[j].FindControl("lblTituloGRDDET")).Text,
                            anio = int.Parse(((Label)GVChildDet.Rows[j].FindControl("lblAnioGRDDET")).Text),
                            rubro = ((Label)GVChildDet.Rows[j].FindControl("lblCodigoRubroGRDDET")).Text,
                        });

                        sParametrosRubrosNew.Add(new rubrosPagar()
                        {
                            DeudaId = ((Label)GVChildDet.Rows[j].FindControl("lblCodigoRubroGRDDET")).Text,
                            Valor = ((Label)GVChildDet.Rows[j].FindControl("lblTotalPagarGRDDET")).Text,
                            SolicitudId = ((Label)GVChildDet.Rows[j].FindControl("lblNumeroRegistroGRDDET")).Text,
                            descripcion = ((Label)GVChildDet.Rows[j].FindControl("lblNombreRubroGRDDET")).Text,
                            descuento = "0",
                            direccion = "MC",
                            fecha = ((Label)GVChildDet.Rows[j].FindControl("lblAnioGRDDET")).Text,
                            impuestoID = "140301",
                            impuestoNom = ((Label)GVChildDet.Rows[j].FindControl("lblClaveCatastralGRDDET")).Text,
                            iva = ((Label)GVChildDet.Rows[j].FindControl("lblTituloGRDDET")).Text,
                            mora = ((Label)GVChildDet.Rows[j].FindControl("lblIdConsultaGRDDET")).Text,
                            multas = "0"
                        });
                    }
                }
            }
            sParametrosJSON.titulos = sParametrosTitulos;

            var sJsonPago = new JavaScriptSerializer().Serialize(sParametrosJSON);
            //----FIN RUBROS

            if (lblIdentificacionContribuyente.Text.Length == 10)
                sTipoID = "C";

            if (lblIdentificacionContribuyente.Text.Length == 13)
                sTipoID = "R";

            if (sTipoID.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el tipo de identificación del contribuyente.");
                return;
            }

            if (dtRubros.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun rubro para el pago.");
                return;
            }
            //---

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(sJsonPago, "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubros.Text, "SP", sSecuenciaPago, "", "", "", "", "", out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            //-----

            DatosTransaRevePago sdatosTransaRP = new DatosTransaRevePago();
            sdatosTransaRP.sAccion = "GRABAR";
            sdatosTransaRP.sCodigoEmpresa = ((objUsario)Session["usuarios"]).SCodigoEmp;
            sdatosTransaRP.sCodigoMoneda = "1";
            sdatosTransaRP.sCodigoTipoCliente = "1";
            sdatosTransaRP.sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosTransaRP.sCodigoAgencia = ((objUsario)Session["usuarios"]).SCodAge;
            sdatosTransaRP.sCodigoProductoTN = lblCodigoProductoTN.Text;
            sdatosTransaRP.sCodigoTransaccionTN = lblCodigoTransaccionTN.Text;
            sdatosTransaRP.sCodigoConceptoTN = lblCodigoConceptoTN.Text;
            sdatosTransaRP.sCuentaBancos = "";
            sdatosTransaRP.sNumeroCuenta = lblCuentaDeposito.Text;
            sdatosTransaRP.sIdentificacion = "";
            sdatosTransaRP.sNumeroComprobante = "";
            sdatosTransaRP.sValorEfectivo = txtTotalRubros.Text;
            sdatosTransaRP.sValorCheque = "0";
            sdatosTransaRP.sObservaciones = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPago;
            sdatosTransaRP.sNombreMaquina = ((objUsario)Session["usuarios"]).SNombreMaquina;
            sdatosTransaRP.sCodigoUsuario = ((objUsario)Session["usuarios"]).SCodigoUser;
            sdatosTransaRP.sCedulaPersonaRealizaTransa = txtIDPersonaRealiTRX.Text;
            sdatosTransaRP.sNombrePersonaRealizaTransa = txtNombrePerRealTRX.Text;
            sdatosTransaRP.sValorTransaCodDesglose = dvalordepositoaltadenominacion.ToString();
            datosTransaRevePago = encriptarJson(sdatosTransaRP);

            DatosComision sdatosComision = new DatosComision();
            sdatosComision.sCodigoOTTransaccionesOT = lblCodigoTransaccionOT.Text;
            sdatosComision.sCodigoConceptoOT = lblCodigoConceptoOT.Text;
            sdatosComision.sCuentaBancosOT = "N";
            sdatosComision.sNumeroComprobanteOT = "B";
            sdatosComision.sValorEfectivoOT = txtValorComision.Text;
            sdatosComision.sValorChequeOT = "0";
            sdatosComision.sObservacionesOT = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPago;
            sdatosComision.sCodigoSucursalDestinoOT = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosComision.sCodTransaOTElimina = "0";
            sdatosComision.dtDineroOT = null;
            sdatosComision.sExclusivoComision = "0";
            datosComision = encriptarJson(sdatosComision);

            DatosTransaccion sdatosTransa = new DatosTransaccion();
            sdatosTransa.sTipoID = "C";
            sdatosTransa.sIDContribuyente = txtIdentificacion.Text;
            sdatosTransa.sNombreContribuyente = lblNombreContribuyente.Text;
            sdatosTransa.sEsSocio = ddlSocio.SelectedValue;
            sdatosTransa.sCodigoSocio = lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text;
            sdatosTransa.sPorcentajeIVA = ddlPorcentajeIVA.SelectedValue;
            sdatosTransa.sTotalRubros = txtTotalRubros.Text;
            sdatosTransa.sTotalPagar = txtTotalPagar.Text;
            sdatosTransa.sPlataforma = "V";
            sdatosTransa.sTelefonoContribuyente = txtTelefono.Text;
            sdatosTransa.sEmailContribuyente = txtEmail.Text;
            sdatosTransa.dsRubros = "";
            sdatosTransa.sObservacionesAnula = "";
            sdatosTransa.sCodigoIP = "4";
            sdatosTransa.sCanal = "2";
            sdatosTransa.sIDPropietario = txtIdentificacion.Text;
            sdatosTransa.sNombrePropietario = lblNombreContribuyente.Text;
            datosTransaccion = encriptarJson(sdatosTransa);

            DatosReverso sdatosReverso = new DatosReverso();
            sdatosReverso.sCodigoUsuarioTransaccion = "0";
            sdatosReverso.sCodigoSucursalTransaccion = "0";
            sdatosReverso.sCodigoAgenciaTransaccion = "0";
            datosReverso = encriptarJson(sdatosReverso);

            sParametrosJSONnew.rubros = sParametrosRubrosNew;
            sJsonPagoNew = encriptarJson(sParametrosJSON);

            GenerarSecuenciaPagoNew(out sSecuenciaPagoTransa, out sMensajeErrorFuncion, out sEtiqueta);

            new clsPagosReverso((objGeneral)Session["servidor"]).pagoRevEntidades("0", "11101", "1000",
                                                                          "2000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson, dtBJson,
                                                                          sJsonPagoNew, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalRubros.Text), ((objUsario)Session["usuarios"]).SCodigoUser, txtIdentificacion.Text,
                                                                          out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPagoRespuesta, out sRespuestaReverso, out MsgErr, out sRespCode, out sMensajeCore);

            /*if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GuardarPagoGAD("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                             lblCodigoProductoTN.Text, lblCodigoTransaccionTN.Text, lblCodigoConceptoTN.Text, "", lblCuentaDeposito.Text,
                                                                             lblRucGAD.Text, sSecuenciaPago, txtTotalRubros.Text, "0", "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPago, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                             ((objUsario)Session["usuarios"]).SCodigoUser, txtIDPersonaRealiTRX.Text, txtNombrePerRealTRX.Text, dtB, dtSeries,
                                                                             dvalordepositoaltadenominacion.ToString(), out sOutDevFechaTN, out sOutDevConcepTN, out sOutDevNumeTransaccionTN,

                                                                             //----TRANSACCION COMISION--
                                                                             lblCodigoTransaccionOT.Text, lblCodigoConceptoOT.Text, "N", sSecuenciaPago, txtValorComision.Text,
                                                                             "0", "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Pago: " + sSecuenciaPago, ((objUsario)Session["usuarios"]).SCodSuc, "0",
                                                                             null, out sOutDevFechaOT, out sOutDevNumeTransaccionOT,

                                                                             lblURL.Text + "/pago", sJsonPago, out sAutorizacion,
                                                                             out sCodigoError, out sMensajeErrorOut, out sDescripcionError,

                                                                              //----DATOS TRANSACCIONES
                                                                              sTipoID, lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, ddlSocio.SelectedValue,
                                                                              lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text, ddlPorcentajeIVA.SelectedValue, txtTotalRubros.Text, txtTotalPagar.Text, "V",
                                                                              txtTelefono.Text, txtEmail.Text, dtRubros, "", "", sCodigoIP,

                                                                              //----DATOS ANULACION
                                                                              "0", "0", "0",
                                                                             out sPVError, out sError))
            {*/
                //----
                GuardarTramas("", "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubros.Text, "EP", sSecuenciaPago,
                              "", sRespCode, MsgErr, sMensajeCore, "", out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            //-----

            if (sMappedRespCode != "")
            {
                if (sRespuestaReverso != "1" && sMensajeCore == "TRANSACCION OK") 
                {
                    ListaTransacciones(out sMensajeError, out sEtiqueta);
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
                        lblSecuenciaPago.Text = sSecuenciaPago;
                        SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sRespCode + " - " + MsgErr);
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sRespCode + " - " + MsgErr, sMensajeCore, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDA PAGO", MsgErr, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDA PAGO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRA PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTRA PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPVError, sError;

        if (e.CommandName == "verPago")
        {
            try
            {
                lblSecuenciaPago.Text = "";

                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;
                lblCodigoTRXComisionOT.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoOTGRDREGPAG")).Text;

                DataSet ds = ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).DatosImpresion(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtIdentificacion.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblIdentificacionContribuyente.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblNombreContribuyente.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                        lblCodigoSocio.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                        ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["es_socio"].ToString();
                        ddlPorcentajeIVA.SelectedValue = ds.Tables[0].Rows[0]["porcentaje_iva"].ToString();
                        txtTelefono.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                        txtEmail.Text = ds.Tables[0].Rows[0]["e_mail"].ToString();

                        txtIDPersonaRealiTRX.Text = ds.Tables[0].Rows[0]["cedula_realiza_transa"].ToString();
                        txtNombrePerRealTRX.Text = ds.Tables[0].Rows[0]["nombre_realiza_transa"].ToString();

                        txtTotalRubros.Text = ds.Tables[0].Rows[0]["total_rubros"].ToString();
                        txtValorComision.Text = ds.Tables[0].Rows[0]["comision"].ToString();
                        txtTotalPagar.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();
                        txtValorRecibido.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();

                        grdDetallePagos.DataSource = ds.Tables[1];
                        grdDetallePagos.DataBind();

                        btnConsultar.Visible = false;
                        btnGuardarPago.Visible = false;
                        btnRegBilletes.Visible = false;
                        grdDatosRubros.Visible = false;

                        grdDetallePagos.Visible = true;
                        //btnAnularPago.Visible = true;
                        btnImprimir.Visible = true;

                        TabContainer1.ActiveTabIndex = 0;

                        divObservacionesReverso.Visible = true;
                        txtObservaciones.Text = null;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE PAGO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE PAGO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE PAGO");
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

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        string sSecuenciaReverso, sMensajeErrorFuncion, sEtiqueta, sOutDevFechaTN, sOutDevConcepTN, sOutDevNumeTransaccionTN,
               sOutDevFechaOT, sOutDevNumeTransaccionOT, sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, sTipoID = "",
               sPVError, sError, sMensajeError;

        try
        {
            CabTitulos sParametrosJSON = new CabTitulos();

            List<Titulo> sParametrosTitulos = new List<Titulo>();

            //---GENERAMOS LA SECUENCIA PARA EL REVERSO
            /*GenerarSecuenciaPago(out sSecuenciaReverso, out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeErrorFuncion, sEtiqueta);
                return;
            }

            if (sSecuenciaReverso.Length != 0)
            {
                if (sSecuenciaReverso.Length != 6)
                {
                    OKMessageBox1.ShowMessage("La secuencia no tiene el formato correcto. " + sSecuenciaReverso);
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe la secuencia para la anulación.");
                return;
            }*/
            //---FIN GENERACION DE SECUENCIA 

            //---VERIFICAMOS LOS RUBROS SELECCIONADOS PARA EL PAGO
            sParametrosJSON.fechaHoraLocal = "";
            sParametrosJSON.fechaCompensacion = System.DateTime.Now.ToString("yyyyMMdd");
            sParametrosJSON.adquiriente = lblAdquiriente.Text;
            sParametrosJSON.secuencia = lblSecuenciaPago.Text;
            sParametrosJSON.autorizacion = lblSecuenciaPago.Text;
            sParametrosJSON.terminal = lblterminal.Text;

            for (int i = 0; i < grdDetallePagos.Rows.Count; i++)
            {
                sParametrosTitulos.Add(new Titulo()
                {
                    titulo = ((Label)grdDetallePagos.Rows[i].FindControl("lblTituloGRDDETPAG")).Text,
                    anio = int.Parse(((Label)grdDetallePagos.Rows[i].FindControl("lblAnioGRDDETPAG")).Text),
                    rubro = ((Label)grdDetallePagos.Rows[i].FindControl("lblCodigoRubroGRDDETPAG")).Text,
                });

            }
            sParametrosJSON.titulos = sParametrosTitulos;

            var sJsonPago = new JavaScriptSerializer().Serialize(sParametrosJSON);
            //----FIN RUBROS

            if (lblIdentificacionContribuyente.Text.Length == 10)
                sTipoID = "C";

            if (lblIdentificacionContribuyente.Text.Length == 13)
                sTipoID = "R";

            if (sTipoID.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el tipo de identificación del contribuyente.");
                return;
            }

            if (lblCodigoProdReverso.Text.Length == 0 || lblCodigoTransaReverso.Text.Length == 0 || lblCodigoConceptoReverso.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la configuración para realizar el reverso.");
                return;
            }

            if (txtObservaciones.Text.Length < 5)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la observaciones del reverso.");
                return;
            }

            if (lblCodigoTRXComisionOT.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código para anular la transacción.");
                return;
            }

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(sJsonPago, "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubros.Text, "SR", lblSecuenciaPago.Text, "", "", "", "", "", out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            //-----


            if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GuardarPagoGAD("REVERSO", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                 lblCodigoProdReverso.Text, lblCodigoTransaReverso.Text, lblCodigoConceptoReverso.Text, "", lblCuentaDeposito.Text,
                                                                 lblRucGAD.Text, lblSecuenciaPago.Text, txtTotalRubros.Text, "0", "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Reverso: " + lblSecuenciaPago.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, txtIDPersonaRealiTRX.Text, txtNombrePerRealTRX.Text, null, null,
                                                                 "0", out sOutDevFechaTN, out sOutDevConcepTN, out sOutDevNumeTransaccionTN,

                                                                 //----TRANSACCION COMISION--
                                                                 lblCodigoTransaccionOT.Text.Length==0 ? "-1" : lblCodigoTransaccionOT.Text, lblCodigoConceptoOT.Text.Length==0 ? "0" : lblCodigoConceptoOT.Text, "N", lblSecuenciaPago.Text, txtValorComision.Text,
                                                                 "0", "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Reverso: " + lblSecuenciaPago.Text, ((objUsario)Session["usuarios"]).SCodSuc, lblCodigoTRXComisionOT.Text,
                                                                 null, out sOutDevFechaOT, out sOutDevNumeTransaccionOT,

                                                                 lblURL.Text + "/reverso", sJsonPago, out sAutorizacion,
                                                                 out sCodigoError, out sMensajeErrorOut, out sDescripcionError,

                                                                  //----DATOS TRANSACCIONES
                                                                  sTipoID, lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, ddlSocio.SelectedValue,
                                                                  lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text, ddlPorcentajeIVA.SelectedValue, txtTotalRubros.Text, txtTotalPagar.Text, "V",
                                                                  txtTelefono.Text, txtEmail.Text, null, txtObservaciones.Text, lblSecuenciaPago.Text, sCodigoIP,

                                                                  //----DATOS ANULACION
                                                                  "0", "0", "0",
                                                                  out sPVError, out sError))
            {
                //----
                GuardarTramas("", "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubros.Text, "ER", lblSecuenciaPago.Text,
                              sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, lblSecuenciaPago.Text, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                //-----

                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorOut.Length == 0 && sDescripcionError.Length == 0)
                    {
                        ListaTransacciones(out sMensajeError, out sEtiqueta);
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

                        OKMessageBox1.ShowMessage("El reverso se realizo exitosamente");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sCodigoError + " - " + sMensajeErrorOut);
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sCodigoError + " - " + sMensajeErrorOut, sMensajeErrorOut, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        /*if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, sCodigoError + " - " + sMensajeErrorOut);
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }*/
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR REVERSO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR REVERSO");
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
                //----
                GuardarTramas(sJsonPago, "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubros.Text, "ER", lblSecuenciaPago.Text, sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, lblSecuenciaPago.Text, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeErrorFuncion, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                //-----

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR REVERSO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR REVERSO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        if (lblSecuenciaPago.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe la secuencia del pago.", "IMPRIMIR");
            return;
        }

        ImprimirComprobante(lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnGenerarTransacciones_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("¿Esta seguro de generar las transacciones?");
    }

    protected void btnCerrarRecaudacion_Click(object sender, EventArgs e)
    {
        string sPVError, sError;

        try
        {
            if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GenerarCierre("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            txtValorTotalRecaudacion.Text, sCodigoIP, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El cierre se realizo exitosamente.");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CIEERE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CIERRE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CIEERE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CIEERE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CIERRE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnAnularCierre_Click(object sender, EventArgs e)
    {
        string sPVError, sError;

        try
        {
            if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GenerarCierre("ELIMINAR", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            txtValorTotalRecaudacion.Text, sCodigoIP, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El cierre se elimino exitosamente.");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR CIERRE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR CIERRE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR CIERRE");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR CIERRE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR CIERRE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public String encriptarJson(Object clase)
    {
        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }

    private void GenerarSecuenciaPagoNew(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).getSecuencialTransaRecaudacion(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia. " +
                            "INFORMAR AL SISTEMA: ";
            log.Error("Ha ocurrido un error al momento de generar la secuencia: " + ex.Message + "Número Línea: " + linea + " Proyecto: MunicipioGualaceoPago");
        }
    }
}
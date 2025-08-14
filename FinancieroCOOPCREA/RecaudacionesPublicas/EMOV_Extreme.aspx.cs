using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosEMOV;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Diagnostics;
using System.Reflection;
using Neodynamic.SDK.Web;
using CapaDeValidacion;
using CapaWebServicesREGCIVIL;
using System.Net;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosExtremeMediator;
using System.Configuration;
using CapaDatosExtremeMediator.Modelos;
using CapaDatosPagoServicios;

public partial class RecaudacionesPublicas_EMOV_Extreme : System.Web.UI.Page
{
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string sCodigoIP = "5";
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAJA_RECAU_EMOV";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        //preparaImpresionComandos();
        preparaImpresionNeo();

        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery.min.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        //***************APERTURA CAJA*****
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);


        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sAux, sSucursal;

            TabContainer1.ActiveTabIndex = 0;
            TabContainer2.ActiveTabIndex = 0;

            chkConsumidorFinal.Enabled = false;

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

            CargarCredenciales(out sSucursal, out sMensajeError, out sEtiqueta);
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
            else
            {
                if (sSucursal == "N")
                {
                    OKMessageBox2.ShowMessage("Sucursal no autorizada.");
                    return;
                }
            }

            RubrosManuales(out sMensajeError, out sEtiqueta);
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

            /*TipoBusqueda(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }*/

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

            ListaTrasacciones(out sMensajeError, out sEtiqueta);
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

            txtTotalRubros.Text = "0";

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

            divObservacionesReverso.Visible = false;

            btnAnularPago.Visible = false;
            btnImprimir.Visible = false;

            ddlTipoBusqueda_SelectedIndexChanged(null, null);
            rblTipoPago_SelectedIndexChanged(null, null);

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

    private void CargarCredenciales(out string sSucursal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sSucursal = "";
        try
        {
            //--1 pruebas
            //--2 produccion
            DataSet ds = (new clsProcedimientosEMOV((objGeneral)Session["servidor"])).CargarCredenciales(sCodigoIP, "2", "V", ((objUsario)Session["usuarios"]).SCodSuc, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows[0]["sucursal"].ToString() != "S")
                    {
                        sSucursal = ds.Tables[0].Rows[0]["sucursal"].ToString();
                        return;
                    }

                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblXKEY.Text = ds.Tables[0].Rows[0]["XKEY"].ToString();
                    lblUsuarioEMOV.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();

                    lblCodigoProductoTN.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                    lblCodigoTransaccionTN.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                    lblCodigoConceptoTN.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();
                    lblCuentaDeposito.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    lblRucEMOV.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                    /*lblCodigoTransaccionOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                    lblCodigoConceptoOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();*/

                    lblCodigoProdReverso.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                    lblCodigoTransaReverso.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                    lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();

                    txtValorComision.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                    lblAuxValorComision.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();

                    //*****DETALLE****
                    dsEMOV.dtMensajesErrorDataTable dtMensajesError = new dsEMOV.dtMensajesErrorDataTable();
                    dtMensajesError.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("mensajesError", dtMensajesError);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void RubrosManuales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            DataSet ds = (new clsProcedimientosEMOV((objGeneral)Session["servidor"])).ListaRubrosManuales(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRubrosManuales.DataSource = ds.Tables[0];
                    grdRubrosManuales.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RUBROS MANUALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RUBROS MANUALES";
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

            sEtiqueta = "Exception : RUBROS MANUALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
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

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).DatosIVA(out sPVError, out sError));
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

    private void TipoBusqueda(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).CargarTipoBusqueda(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoBusqueda.DataValueField = "CODIGO";
                    ddlTipoBusqueda.DataTextField = "DESCRIPCION";

                    ddlTipoBusqueda.DataSource = ds.Tables[0];
                    ddlTipoBusqueda.DataBind();

                    ddlTipoBusqueda_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TIPO BUSQUEDA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TIPO BUSQUEDA";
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

            sEtiqueta = "Exception : TIPO BUSQUEDA";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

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
        if (txtNumeroBilletes100.Text.Length == 0)
            return;

        btnGenerarFilas_Click(null, null);
    }

    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        if (txtNumeroBilletes50.Text.Length == 0)
            return;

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

    private void GenerarSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).SecuenciaConsulta(out sPVError, out sError));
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

    private void GenerarSecuenciaPago(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).SecuenciaPago(out sPVError, out sError));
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

    private void CargarDatos(string sTipoBusqueda, string sSecuenciaConsulta, string sRubro, string sNumeroIdentificacion, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).DatosConsulta(sTipoBusqueda, sSecuenciaConsulta, sRubro, sNumeroIdentificacion, out sPVError, out sError));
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

            sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) * sIva);

            txtValorComision.Text = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) + sValorIVa).ToString("#####0.00");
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

    private void GuardarInfoConsulta(DataTable dt, DataTable dtCab, DataTable dtDet, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        string sSecuencia;
        DataSet ds, dsDatosRC;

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

            if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).GuardarConsultaRecaudacion(sSecuencia, ((objUsario)Session["usuarios"]).SCodigoUser, dt, dtCab, dtDet, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR INFO. CONSULTA";
                    sMensajeError = sPVError;
                }
                else
                {
                    ddlSocio.SelectedIndex = 0;
                    txtCodigoSocio.Text = "";
                    txtTelefono.Text = "";
                    txtEmail.Text = "";
                    txtNombreSocio.Text = "";
                    txtApellidos.Text = "";
                    txtCelular.Text = "";
                    txtDireccion.Text = "";

                    CargarDatos("CAB", sSecuencia, "", txtIdentificacion.Text, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        grdSDTDATOS.DataSource = ds.Tables[0];
                        grdSDTDATOS.DataBind();

                        grdSDTCABSERV.DataSource = ds.Tables[1];
                        grdSDTCABSERV.DataBind();

                        /*if (ds.Tables[2].Rows[0]["SOCIO"].ToString() == "N")
                        {
                            txtTelefono.Enabled = true;
                            txtEmail.Enabled = true;
                            txtNombreSocio.Enabled = true;
                            txtApellidos.Enabled = true;
                            txtCelular.Enabled = true;
                            txtDireccion.Enabled = true;
                            ddlTipoIdentificacion.Enabled = true;
                        }*/

                        //--SIEMPRE HABILITA
                        txtTelefono.Enabled = true;
                        txtEmail.Enabled = true;
                        txtNombreSocio.Enabled = true;
                        txtApellidos.Enabled = true;
                        txtCelular.Enabled = true;
                        txtDireccion.Enabled = true;
                        chkConsumidorFinal.Enabled = true;
                        //ddlTipoIdentificacion.Enabled = true;

                        ddlSocio.SelectedValue = ds.Tables[2].Rows[0]["SOCIO"].ToString();

                        if (ddlTipoBusqueda.SelectedValue != "PLA")
                        {
                            //ddlTipoIdentificacion.SelectedValue = ds.Tables[2].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                            if (ddlTipoBusqueda.SelectedValue != "RMA")
                                txtIdentificacion.Text = ds.Tables[2].Rows[0]["MCLI_NUMERO_ID"].ToString().Length == 0 ? txtReferencia.Text : ds.Tables[2].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        }

                        txtCodigoSocio.Text = ds.Tables[2].Rows[0]["CODIGO_SOCIO"].ToString();
                        txtNombreSocio.Text = ds.Tables[2].Rows[0]["NOMBRES"].ToString();
                        txtApellidos.Text = ds.Tables[2].Rows[0]["APELLIDOS"].ToString();
                        txtTelefono.Text = ds.Tables[2].Rows[0]["TELEFONO"].ToString();
                        txtCelular.Text = ds.Tables[2].Rows[0]["CELULAR"].ToString();
                        txtEmail.Text = ds.Tables[2].Rows[0]["EMAIL"].ToString();
                        txtDireccion.Text = ds.Tables[2].Rows[0]["DIRECCION"].ToString();

                        txtNombrePerRealTRX.Text = ds.Tables[2].Rows[0]["APELLIDOS"].ToString() + " " + ds.Tables[2].Rows[0]["NOMBRES"].ToString();
                        txtIDPersonaRealiTRX.Text = ds.Tables[2].Rows[0]["MCLI_NUMERO_ID"].ToString();

                        if(ds.Tables[2].Rows[0]["TELEFONO"].ToString().Trim().Length == 0)
                            txtTelefono.Enabled = true;

                        if (ds.Tables[2].Rows[0]["CELULAR"].ToString().Trim().Length == 0)
                            txtCelular.Enabled = true;

                        if (ds.Tables[2].Rows[0]["EMAIL"].ToString().Trim().Length == 0)
                            txtEmail.Enabled = true;

                        if (ds.Tables[2].Rows[0]["DIRECCION"].ToString().Trim().Length == 0)
                            txtDireccion.Enabled = true;


                        ddlTipoBusqueda.Enabled = false;

                        if (ddlSocio.SelectedValue == "N")
                        {
                            txtValorComision.Text = lblAuxValorComision.Text;
                            CalcularIVA(out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length != 0)
                                return;
                        }

                        if (ddlTipoIdentificacion.SelectedValue == "CED")
                        {
                            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            (new clsDatosRegistroCivil()).DatosRegistroCivil((objGeneral)Session["servidor"], (objUsario)Session["usuarios"],
                                                          txtIdentificacion.Text, "", "N", out dsDatosRC, out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length == 0)
                            {
                                if (dsDatosRC.Tables[0].Rows.Count != 0)
                                {
                                    txtNombreSocio.Text = dsDatosRC.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + dsDatosRC.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                    txtApellidos.Text = dsDatosRC.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + dsDatosRC.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                                    txtDireccion.Text = dsDatosRC.Tables[0].Rows[0]["CALLE"].ToString() + " " + dsDatosRC.Tables[0].Rows[0]["NUMERO_CASA"].ToString();

                                    txtNombrePerRealTRX.Text = dsDatosRC.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + dsDatosRC.Tables[0].Rows[0]["APELLIDO_MAT"].ToString() + " " +
                                                               dsDatosRC.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + dsDatosRC.Tables[0].Rows[0]["NOMBRE2"].ToString();
                                    txtIDPersonaRealiTRX.Text = txtIdentificacion.Text;
                                }
                            }
                            else
                            {
                                if (sMensajeError.Trim().ToUpper() == "NO ES POSIBLE CONECTAR CON EL SERVIDOR REMOTO")
                                    sMensajeError = "AL MOMENTO EL SERVICIO NO SE ENCUENTRA DISPONIBLE";
                                
                                return;
                            }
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

    private void ListaTrasacciones(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).ListaTransaccionesUsuarios(((objUsario)Session["usuarios"]).SCodigoUser, sCodigoIP, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();

                    txtValorTotalRecaudacion.Text = ds.Tables[1].Rows[0]["valor_recaudacion"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TRANSACCIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TRANSACCIONES";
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

            sEtiqueta = "Exception : TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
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
            if (chkConsumidorFinal.Checked == false)
            {
                if (sSocio == "S")//--Es socio
                {
                    DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'SINIVA' and codigo_ip = 5", out sError));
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
                    DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'CONIVA' and codigo_ip = 5", out sError));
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
            else
            {
                DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).CargarDatosSql("select * from CAPTA_CONF_TRANSA_COMISION_IP where tipo = 'CF' and codigo_ip = 5", out sError));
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
        catch (Exception ex)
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

    #region IMPRESION

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }


    private void ImprimirComprobante(string sCodigoImpresion,string SecuenciaConsulta, string sSecuenciaPago, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError, sClaveCatastral, sCodigoRubro;

        sEtiqueta = "";
        sMensajeError = "";

        /*SecuenciaConsulta = "444";
        sSecuenciaPago = "289";
        sCodigoImpresion = "I02";*/

        try
        {
            DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).DetalleTransaccion("CAB", SecuenciaConsulta, sSecuenciaPago, "", out sPVError, out sError));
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
                sEtiqueta = "ERROR : DATOS IMPRESIÓN";
                sMensajeError = sError;
                return;
            }

            DataSet dsRM = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).DetalleRubrosManuales(sSecuenciaPago, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : DATOS IMPRESIÓN RMA";
                    sMensajeError = sPVError;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS IMPRESIÓN RMA";
                sMensajeError = sError;
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];

            string s;
            List<string> L = new List<string>();

            //string ESC = "0x1B"; //ESC byte in hex notation

            //s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            //L.Add(s);

            //s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            //L.Add(s);

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = ("          " + obj.SNomEmp);
            L.Add(s);

            s = ("          Oficina: " + ds.Tables[2].Rows[0]["DESCRIPCION_SUCURSAL"].ToString());
            L.Add(s);

            s = ("       COMPROBANTE DE PAGO ");
            L.Add(s);
            s = ("        RECAUDACION EMOV");
            L.Add(s);

            s = ("     Numero Transaccion: " + ds.Tables[2].Rows[0]["SECUENCIA_PAGO"].ToString());
            L.Add(s);

            s = ("     Placa/Indentificacion: " + ds.Tables[2].Rows[0]["REFERENCIA"].ToString());
            L.Add(s);

            string sRuc = ds.Tables[2].Rows[0]["TIPO_IDENTIFICACION"].ToString();
            if (sRuc =="RUC")
            {
                s = ("     Nombres: " + ds.Tables[2].Rows[0]["NOMBRES"].ToString());

            }
            else
            {
                s = ("     Nombres: " + ds.Tables[2].Rows[0]["APELLIDOS"].ToString() + " " + ds.Tables[2].Rows[0]["NOMBRES"].ToString());
            }            
            L.Add(s);

            s = ("     Identificacion: " + ds.Tables[2].Rows[0]["IDENTIFICACION"].ToString());
            L.Add(s);

            if (ds.Tables[2].Rows[0]["TIPO_PAGO"].ToString() == "T")
            {
                s = ("     Numero Vaucher: " + ds.Tables[2].Rows[0]["VALOR_VAUCHER"].ToString());
                L.Add(s);
            }

            s = ("     Fecha de pago: " + ds.Tables[2].Rows[0]["fecha_registro"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            if (ds.Tables[2].Rows[0]["TIPO_PAGO"].ToString() == "T")
                s = ("     TOTAL RUBROS TC:    " + Convert.ToDecimal(ds.Tables[2].Rows[0]["total_rubros"].ToString()).ToString("#####0.00").PadLeft(7));
            else
                s = ("     TOTAL RUBROS:       " + Convert.ToDecimal(ds.Tables[2].Rows[0]["total_rubros"].ToString()).ToString("#####0.00").PadLeft(7));
                
            L.Add(s);

            s = ("     COMISION:           " + Convert.ToDecimal(ds.Tables[2].Rows[0]["comision"].ToString()).ToString("#####0.00").PadLeft(7));
            L.Add(s);
            s = ("     TOTAL CANCELADO:    " + Convert.ToDecimal(ds.Tables[2].Rows[0]["total_pagar"].ToString()).ToString("#####0.00").PadLeft(7));
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("       ****** DETALLE ******");
            L.Add(s);

            s = ("     ----------------------------------------");
            L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                s = ("     Tipo de Servicio: " + ds.Tables[1].Rows[i]["codigo"].ToString() + ":" + ds.Tables[1].Rows[i]["descrip"].ToString());
                L.Add(s);

                s = ("     Valor: " + Convert.ToDecimal(ds.Tables[1].Rows[i]["total"].ToString()).ToString("#####0.00").PadLeft(32));
                L.Add(s);

                s = ("     ----------------------------------------");
                L.Add(s);
            }

            //--Rubros Manuales
            for (int i = 0; i < dsRM.Tables[0].Rows.Count; i++)
            {
                s = ("     Tipo de Servicio: " + dsRM.Tables[0].Rows[i]["codigo"].ToString() + ":" + dsRM.Tables[0].Rows[i]["descripcion"].ToString());
                L.Add(s);

                s = ("     Valor: " + Convert.ToDecimal(dsRM.Tables[0].Rows[i]["total"].ToString()).ToString("#####0.00").PadLeft(32));
                L.Add(s);

                s = ("     ----------------------------------------");
                L.Add(s);

            }

            s = ("");
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("         __________________________");
            L.Add(s);
            s = ("                Cajero(a) ---");
            L.Add(s);
            s = ("          " + ds.Tables[2].Rows[0]["nombre_usuario"].ToString());
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("               " + sCodigoImpresion);
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("     ~~~~~GRACIAS POR SU PAGO~~~~~");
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

    /*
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

    //--Se utiliza para verificar la impresion en txt solo es para realizar las pruebas desde las fuentes
    private void agregarTextoTXT(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\EMOV" + sIP + ".txt";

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

    private void agregarTextoANT(List<string> L)
    {
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < L.Count; i++)
                texto += L[i] + NewLine;
        }

        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }
    */
    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed
            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\EMOV_" + sIP + ".txt";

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
        string fic = @"c:\tmpo\EMOV_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int j = 0; j < 3; j++)
        {
            for (int i = 0; i < L.Count; i++)
            {
                if (L[i].ToString().Trim() == "EMOVI1")
                    texto = L[i].Replace("EMOVI1", j == 0 ? "ORIGINAL" : "COPIA");
                else
                    texto = L[i].Replace("EMOVI2", "COPIA");

                sw.WriteLine(texto);
            }
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }
    #endregion

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        ImprimirComprobante("EMOVI1",lblSecuenciaConsulta.Text, lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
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

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError, sError;

            if ((new clsProcedimientosEMOV(objGen)).GeneraTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                    txtValorTotalRecaudacion.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoIP, out sPVError, out sError))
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

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void GuardarTramas(string sSecuenciaConsulta, string sSecuenciaPago, string sJson, string sTipoTrama, string sCodigo,
                               string sMensaje, string sDescripcionError, out string sMensajeErrorFuncion, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeErrorFuncion = "";

        try
        {
            if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).GuardarTramasPagos(sSecuenciaConsulta, sSecuenciaPago, sJson, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, sTipoTrama, sCodigo,
                                                                              sMensaje, sDescripcionError,"0","V", out sPVError, out sError))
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

    private void ActualizarInfoSocio(string sCodigoSocio, string sActTelefono, string sNumerotelefono, string sDireccion, string sActCelular,
                                     string sNumeroCelular, string sActEmail, string sEmail, out string sMensajeErrorFuncion, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeErrorFuncion = "";

        try
        {
            if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).ActualizarDatosSocio(sCodigoSocio, sActTelefono, sNumerotelefono, sDireccion, sActCelular,
                                                                                                  sNumeroCelular, sActEmail, sEmail, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ACTUALIZAR INFORMACIÓN";
                    sMensajeErrorFuncion = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR INFORMACIÓN";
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

            sEtiqueta = "Exception :  ACTUALIZAR INFORMACIÓN";
            sMensajeErrorFuncion = "Ha ocurrido un error al momento de actualizar la información." + "<br>" +
                                   "Mensaje de Error: " + ex.Message + "<br>" +
                                   "Número Línea: " + linea;
        }
    }
    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sResultadoJSON, sRespuestaJSON, sMensajeError="", sEtiqueta;

        clsJsonDatosRequest sRequestDatos = new clsJsonDatosRequest();

        CabeceraExtreme respuestaConsultaEMOV = null;
        string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
        string sMsgError = "";
        int impuestoIdentificador = 0;
        string sRetCode = "";
        string sMappedRespCode;

        try
        {
            if (ddlTipoBusqueda.SelectedValue != "RMA")
            {
                if (txtReferencia.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la referencia para la busqueda");
                    return;
                }


                if (ddlTipoBusqueda.SelectedValue == "RUC")
                {
                    if (txtReferencia.Text.Length != 13)
                    {
                        OKMessageBox1.ShowMessage("El RUC ingresado no es correcto.");
                        return;
                    }
                }

                if (ddlTipoBusqueda.SelectedValue == "CED")
                {
                    if (txtReferencia.Text.Length != 10)
                    {
                        OKMessageBox1.ShowMessage("La cédula ingresado no es correcto.");
                        return;
                    }
                }

                if (ddlTipoBusqueda.SelectedValue == "PLA")
                {
                    if (ddlTipoIdentificacion.SelectedValue == "-1")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de identificación");
                        return;
                    }

                    if (txtIdentificacion.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar la indentificación.");
                        return;
                    }

                    txtReferencia.Text = txtReferencia.Text.ToUpper();
                }
                else
                {
                    if (ddlTipoBusqueda.SelectedValue != "RMA")
                        txtIdentificacion.Text = txtReferencia.Text;
                }
            }

            if (ddlTipoBusqueda.SelectedValue != "RMA")
            {
                sRequestDatos.xKey = lblXKEY.Text;
                sRequestDatos.xIdBusqueda = txtReferencia.Text;
                sRequestDatos.xTipoBusqueda = ddlTipoBusqueda.SelectedValue;
                sRequestDatos.xTipoTran = "REC";
                sRequestDatos.xReferencia = "";

                var sDatosRequest = new JavaScriptSerializer().Serialize(sRequestDatos);

                //(new clsWSEMOV()).WSConsulta(lblURL.Text + "wsConsultaServicios", sDatosRequest, out sResultadoJSON, out sMensajeError, out sEtiqueta);
                respuestaConsultaEMOV = (new clsConsultas((objGeneral)Session["servidor"])).consultaEntidades<CabeceraExtreme>(maquinaIP, "10600", "1000", ddlTipoBusqueda.SelectedValue,
                                                                                txtReferencia.Text, impuestoIdentificador.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                out sMsgError, out sMappedRespCode, out sRetCode);

                if (sMsgError.Equals("ALL: TRANSACCION CORRECTA"))
                {
                    if (respuestaConsultaEMOV.detallesList.Count == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NO EXISTE DEUDA");
                        return;
                    }
                    List<DetalleCabecera> detallesList = respuestaConsultaEMOV.detallesList;

                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("nombre1", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("nombre2", typeof(string)));
                    dataSDTDATOS.Columns.Add(new DataColumn("total", typeof(string)));

                    DataRow dw = dataSDTDATOS.NewRow();

                    dw["nombre1"] = respuestaConsultaEMOV.nombreDeudor;
                    dw["nombre2"] = respuestaConsultaEMOV.nombreServicio;
                    dw["total"] = respuestaConsultaEMOV.medidor;

                    dataSDTDATOS.Rows.Add(dw);

                    DataTable dataSDTCABSERV = new DataTable();
                    dataSDTCABSERV.Columns.Add(new DataColumn("rubro", typeof(string)));
                    dataSDTCABSERV.Columns.Add(new DataColumn("codigo", typeof(string)));
                    dataSDTCABSERV.Columns.Add(new DataColumn("desccrip", typeof(string)));
                    dataSDTCABSERV.Columns.Add(new DataColumn("total", typeof(string)));
                    

                    DataTable dataSDTDETSERV = new DataTable();
                    dataSDTDETSERV.Columns.Add(new DataColumn("descrip", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("fecha", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("item", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("iva", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("otros", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("placa", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("refere", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("rubro", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("total", typeof(string)));
                    dataSDTDETSERV.Columns.Add(new DataColumn("valor", typeof(string)));
                    

                    var rubro = "";
                    List<string> listaRubros = new List<string>();

                    foreach (var detalle in detallesList)
                    {
                        if (!listaRubros.Contains(detalle.rubro))
                        {
                            DataRow dca = dataSDTCABSERV.NewRow();
                            rubro = detalle.rubro;
                            listaRubros.Add(rubro);
                            dca["rubro"] = rubro;
                            dca["codigo"] = detalle.codigo;
                            dca["desccrip"] = detalle.exoneracion;
                            dca["total"] = detalle.valorAPagar;
                            dataSDTCABSERV.Rows.Add(dca);
                        }
                        DataRow dde = dataSDTDETSERV.NewRow();
                        dde["descrip"] = detalle.descripcion;
                        dde["fecha"] = detalle.fecha;
                        dde["item"] = detalle.concepto;
                        dde["iva"] = detalle.iva;
                        dde["otros"] = detalle.multa;
                        dde["placa"] = detalle.emision;
                        dde["refere"] = detalle.referencia;
                        dde["rubro"] = detalle.rubro;
                        dde["total"] = detalle.valor;
                        dde["valor"] = detalle.valorTotal;
                        dataSDTDETSERV.Rows.Add(dde);
                    }

                    GuardarInfoConsulta(dataSDTDATOS, dataSDTCABSERV, dataSDTDETSERV, out sMensajeError, out sEtiqueta);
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
                    ddlTipoIdentificacion.Enabled = false;
                    txtIdentificacion.Enabled = false;
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDA CONSULTA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDA CONSULTA");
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
                if (ddlTipoIdentificacion.SelectedValue == "-1")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de identificación");
                    return;
                }

                if (txtIdentificacion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la indentificación.");
                    return;
                }

                DataTable dataSDTDATOS = new DataTable();

                dataSDTDATOS.Columns.Add(new DataColumn("nombre1", typeof(string)));
                dataSDTDATOS.Columns.Add(new DataColumn("nombre2", typeof(string)));
                dataSDTDATOS.Columns.Add(new DataColumn("total", typeof(string)));

                DataRow dw = dataSDTDATOS.NewRow();

                dw["nombre1"] = "";
                dw["nombre2"] = "RECAUDACION MANUAL";
                dw["total"] = "0";

                dataSDTDATOS.Rows.Add(dw);

                GuardarInfoConsulta(dataSDTDATOS, null, null, out sMensajeError, out sEtiqueta);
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

    protected void btNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("EMOV_Extreme.aspx");
    }

    protected void btnGuardarPago_Click(object sender, EventArgs e)
    {
        string sCodigoError = "";

        RubrosAPagar sParametrosJSON = new RubrosAPagar();
        List<rubrosPagar> sParametrosRubrosNew = new List<rubrosPagar>();

        try
        {
            string sMensajeError, sEtiqueta, sSecuencia, sNumBilletes, sNumBilletes50, sOutDevFechaTN, sOutDevConcepTN, sCodigoOTTransaccion, sCodigoOTConcepto,
                   sOutDevNumeTransaccionTN, sOutDevFechaOT, sOutDevNumeTransaccionOT, sMensajeErrorTramas, sEtiquetasTramas;

            string sSecuenciaPago, sMensajeErrorFuncion, dtBJson = "", dtSerieJson = "", sJsonPago, sSecuenciaPagoTransa,
                   datosTransaRevePago, datosComision, datosTransaccion, datosReverso, sMappedRespCode, sRetCode,
                   sRespuesta, sSecuenciaPagoRespuesta, sRespuestaReverso, comisionTrasa, comisionConcep, sActionCode, sMensajeCore;
            //Respuesta de Pago
            string MsgErr, sRespCode;

            clsParametrosPagoCab sParametrospago = new clsParametrosPagoCab();

            clsSdtPersona sParametrosPersona = new clsSdtPersona();
            List<clsSdtRecServicios> sParametrosRecServicios = new List<clsSdtRecServicios>();
            List<clsSdtRecManual> sRecManual = new List<clsSdtRecManual>();


            if (ddlTipoIdentificacion.SelectedValue == "-1")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de identificación.");
                return;
            }

            if (ddlTipoIdentificacion.SelectedValue == "CED")
            {

                if (txtIdentificacion.Text.Length != 10)
                {
                    OKMessageBox1.ShowMessage("La cédula ingresada no es correcta.");
                    return;
                }
            }

            if (ddlTipoIdentificacion.SelectedValue == "RUC")
            {

                if (txtIdentificacion.Text.Length != 13)
                {
                    OKMessageBox1.ShowMessage("El RUC ingresada no es correcto.");
                    return;
                }
            }

            if (ddlSocio.SelectedValue == "S")
            {
                if (chkConsumidorFinal.Checked == false)
                {
                    if (Convert.ToDecimal(txtValorComision.Text) != Convert.ToDecimal(lblAuxValorComision.Text))
                    {
                        OKMessageBox1.ShowMessage("Verificar el valor de la comisión.", "SOCIO");
                        return;
                    }
                }

                if (txtCodigoSocio.Text.Length != 0)
                {
                    DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).CargarDatosSql("select * from VIMACOOP.pers_personas p where p.codigo_persona = " + txtCodigoSocio.Text, out sError));
                    if (sError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("El código del socio no valido.");
                            return;
                        }
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICA SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICA SOCIO");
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
                    OKMessageBox1.ShowMessage("No existe el código del socio. Verifique la información.");
                    return;
                }
            }

            if (ddlSocio.SelectedValue == "N")
            {
                decimal sIva = 0, sValorIVa = 0;
                string sComsion;

                sIva = Convert.ToDecimal(Convert.ToDecimal(ddlPorcentajeIVA.SelectedValue) / 100);

                sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) * sIva);

                sComsion = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) + sValorIVa).ToString("#####0.00");

                if (Convert.ToDecimal(txtValorComision.Text) != Convert.ToDecimal(sComsion))
                {
                    OKMessageBox1.ShowMessage("Verificar el valor de la comisión.", "NO SOCIO");
                    return;
                }
            }

            //--Validamos consumidor final
            if (chkConsumidorFinal.Checked == true)
            {
                decimal sIva = 0, sValorIVa = 0;
                string sComsion;

                sIva = Convert.ToDecimal(Convert.ToDecimal(ddlPorcentajeIVA.SelectedValue) / 100);

                sValorIVa = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) * sIva);

                sComsion = Convert.ToDecimal(Convert.ToDecimal(lblAuxValorComision.Text) + sValorIVa).ToString("#####0.00");

                if (Convert.ToDecimal(txtValorComision.Text) != Convert.ToDecimal(sComsion))
                {
                    OKMessageBox1.ShowMessage("Verificar el valor de la comisión.", "CONSUMIDOR FINAL");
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

            if (txtTotalRubros.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe le total de rubros.");
                return;
            }

            if (txtValorComision.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de la comisión.");
                return;
            }

            if (txtTotalPagar.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el total a pagar.");
                return;
            }

            if (txtValorRecibido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el Valor recibido.");
                return;
            }

            Decimal sSumaTotalPagar = Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text);
            if (Convert.ToDecimal(txtTotalPagar.Text) != sSumaTotalPagar)
            {
                OKMessageBox1.ShowMessage("El total a pagar no es el correcto. Verifique la información.");
                return;
            }

            if (Convert.ToDecimal(txtTotalPagar.Text) != Convert.ToDecimal(txtValorRecibido.Text))
            {
                OKMessageBox1.ShowMessage("El valor recibido es diferente del total a pagar." + "<br>" +
                                          "Total a Pagar: " + txtTotalPagar.Text + "<br>" +
                                          "Valor Recibido: " + txtValorRecibido.Text);
                return;
            }
            

            if (txtNombrePerRealTRX.Text.Length == 0 || txtIDPersonaRealiTRX.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la información de la persona que realiza la transacción.");
                return;
            }

            string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmail.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError);
                return;
            }

            //----TIPO PAGO--
            if (rblTipoPago.SelectedValue == "T")
            {
                if (txtNumeroVaucher.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el número de váucher.");
                    return;
                }

                if (txtValorTarjetaCredito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar le valor de la tarjeta de crédito.");
                    return;
                }

                if (Convert.ToDecimal(txtValorTarjetaCredito.Text) != Convert.ToDecimal(txtTotalRubros.Text))
                {
                    OKMessageBox1.ShowMessage("El valor de la tarjeta es diferente al total de rubros.");
                    return;
                }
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


            GenerarSecuenciaPago(out sSecuencia, out sMensajeError, out sEtiqueta);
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

            if (sSecuencia.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia para relizar el pago. Verifique la información.");
                return;
            }

            lblSecuenciaPago.Text = sSecuencia;
            sParametrospago.xKey = lblXKEY.Text; //"ef07556b7d10f3206dd9125bc4ce6b9242031e3d";
            sParametrospago.xNroTransacc = sSecuencia; //"1";
            sParametrospago.xUsuario = lblUsuarioEMOV.Text;//"test";
            sParametrospago.xEstablecimiento = int.Parse(((objUsario)Session["usuarios"]).SCodSuc);

            sParametrosPersona.identificacion = txtIdentificacion.Text;//"0102145729";
            sParametrosPersona.tipoid = ddlTipoIdentificacion.SelectedValue;//CED PAS RUC
            sParametrosPersona.nombres = txtNombreSocio.Text;//"JOSE MIGUEL";
            sParametrosPersona.apellidos = txtApellidos.Text;//"VILLALTA MACHUCA";
            sParametrosPersona.telefono = txtTelefono.Text;//"2866266";
            sParametrosPersona.movil = txtCelular.Text;//"0999186217";
            sParametrosPersona.direccion = txtDireccion.Text;//"Condor y Totoracocha";
            sParametrosPersona.mail = txtEmail.Text;//"miguelv@vimasistem.com";

            DataTable dtRubros = new DataTable();

            dtRubros.Columns.Add("pn_secuencia_pago");
            dtRubros.Columns.Add("pn_secuencia_consulta");
            dtRubros.Columns.Add("pn_codigo");
            dtRubros.Columns.Add("pv_rubro");

            dtRubros.Columns.Add("pn_total_rubros");
            dtRubros.Columns.Add("pv_descripcion_rubro");

            dtRubros.Columns.Add("pv_placa");
            dtRubros.Columns.Add("pn_valor");
            dtRubros.Columns.Add("pn_cantidad");
            dtRubros.Columns.Add("pn_total");

            for (int i = 0; i < grdSDTCABSERV.Rows.Count; i++)
            {
                if (((CheckBox)grdSDTCABSERV.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dtRubros.NewRow();

                    lblSecuenciaConsulta.Text = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblSecuenciaConsultaGRDCABSER")).Text;
                    dw["pn_secuencia_pago"] = sSecuencia;
                    dw["pn_secuencia_consulta"] = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblSecuenciaConsultaGRDCABSER")).Text;// 
                    dw["pn_codigo"] = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblCodigoGRDCABSER")).Text;
                    dw["pv_rubro"] = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblRubroGRDCABSER")).Text;

                    dw["pn_total_rubros"] = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text;
                    dw["pv_descripcion_rubro"] = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblDescripcionGRDCABSER")).Text;

                    dw["pv_placa"] = "";
                    dw["pn_valor"] = "0";
                    dw["pn_cantidad"] = "0";
                    dw["pn_total"] = "0";

                    dtRubros.Rows.Add(dw);

                    sParametrosRecServicios.Add(new clsSdtRecServicios()
                    {
                        lote = int.Parse(((Label)grdSDTCABSERV.Rows[i].FindControl("lblCodigoGRDCABSER")).Text), //int.Parse(lblCodigoRubro.Text),
                        rubro = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblRubroGRDCABSER")).Text,//lblTipoRubro.Text,
                        total = Convert.ToDecimal(((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text) // Convert.ToDecimal(txtTotalRubros.Text)
                    });

                    sParametrosRubrosNew.Add(new rubrosPagar()
                    {
                        DeudaId = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblCodigoGRDCABSER")).Text, //int.Parse(lblCodigoRubro.Text),
                        Valor = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text, // Convert.ToDecimal(txtTotalRubros.Text)
                        SolicitudId = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblRubroGRDCABSER")).Text,//lblTipoRubro.Text,
                        descripcion = ((Label)grdSDTCABSERV.Rows[i].FindControl("lblDescripcionGRDCABSER")).Text,
                        descuento = "0",
                        direccion = "EMOV",
                        fecha = "0",
                        impuestoID = "140301",
                        impuestoNom = "0",
                        iva = "0",
                        mora = "0",
                        multas = "0"
                    });
                }
            }


            //--Recaudacion manual
            if (ddlTipoBusqueda.SelectedValue == "RMA")
            {
                if (grdSDTDATOS.Rows.Count != 0)
                {
                    lblSecuenciaConsulta.Text = ((Label)grdSDTDATOS.Rows[0].FindControl("lblSecunciaGRDDATOS")).Text;
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que realizar la consulta.");
                    return;
                }
            }

            if (lblSecuenciaConsulta.Text.Length == 0)
            {
                lblSecuenciaConsulta.Text = ((Label)grdSDTDATOS.Rows[0].FindControl("lblSecunciaGRDDATOS")).Text;
            }

                Decimal sSumaRMA = 0;
            for (int i = 0; i < grdRubrosManuales.Rows.Count; i++)
            {
                if (((CheckBox)grdRubrosManuales.Rows[i].FindControl("chkSeleccionaGRDRUBMAN")).Checked == true)
                {
                    if (((Label)grdRubrosManuales.Rows[i].FindControl("lblCodigoGRDRUBMAN")).Text != "83")
                    {
                        if (((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Text.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Tiene que ingresal el número de placa.<br>" + 
                                                      "Rubro: " + ((Label)grdRubrosManuales.Rows[i].FindControl("lblCodigoGRDRUBMAN")).Text +" "+ ((Label)grdRubrosManuales.Rows[i].FindControl("lblDescripcionGRDDRUBMAN")).Text);
                            return;
                        }
                    }

                    DataRow dw = dtRubros.NewRow();

                    dw["pn_secuencia_pago"] = sSecuencia;
                    dw["pn_secuencia_consulta"] = lblSecuenciaConsulta.Text;
                    dw["pn_codigo"] = ((Label)grdRubrosManuales.Rows[i].FindControl("lblCodigoGRDRUBMAN")).Text;
                    dw["pv_rubro"] = "RMA";

                    dw["pn_total_rubros"] = ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text;
                    dw["pv_descripcion_rubro"] = ((Label)grdRubrosManuales.Rows[i].FindControl("lblDescripcionGRDDRUBMAN")).Text;

                    dw["pv_placa"] = ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Text;
                    dw["pn_valor"] = ((Label)grdRubrosManuales.Rows[i].FindControl("lblRubroGRDDRUBMAN")).Text;
                    dw["pn_cantidad"] = ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text;
                    dw["pn_total"] = ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text;

                    dtRubros.Rows.Add(dw);


                    sRecManual.Add(new clsSdtRecManual()
                    {
                        rubro = "RMA",
                        item= int.Parse(((Label)grdRubrosManuales.Rows[i].FindControl("lblCodigoGRDRUBMAN")).Text),
                        precio=Convert.ToDecimal(((Label)grdRubrosManuales.Rows[i].FindControl("lblRubroGRDDRUBMAN")).Text),
                        cantidad=int.Parse(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text),
                        total= Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text),
                        placa = ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Text
                    }) ;

                    sSumaRMA += Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text);
                }
            }

            if (sSumaRMA != 0)
            {
                sParametrosRecServicios.Add(new clsSdtRecServicios()
                {
                    lote = 999, //int.Parse(lblCodigoRubro.Text),
                    rubro = "RMA",//lblTipoRubro.Text,
                    total = sSumaRMA // Convert.ToDecimal(txtTotalRubros.Text)
                });
            }
            //--Fin recaudacion Manual

            if (dtRubros.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun rubro para el pago.");
                return;
            }

            sParametrospago.sdtPersona = sParametrosPersona;
            sParametrospago.sdtRecServicios = sParametrosRecServicios;
            sParametrospago.sdtRecManual = sRecManual;

            var sDatosRequest = new JavaScriptSerializer().Serialize(sParametrospago);

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(lblSecuenciaConsulta.Text.Length==0 ? "0": lblSecuenciaConsulta.Text, sSecuencia, sDatosRequest, "SP", "", "", "", out sMensajeErrorTramas, out sEtiquetasTramas);
            if (sMensajeErrorTramas.Length != 0)
            {
                //OKMessageBox1.ShowMessage(sMensajeError, sEtiquetasTramas);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetasTramas, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetasTramas);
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
            sdatosTransaRP.sObservaciones = "Contribuyente: " + txtApellidos.Text + " " + txtNombreSocio.Text + " ID: " + txtIdentificacion.Text + " Secuencia Pago: " + sSecuencia;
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
            sdatosComision.sObservacionesOT = "Contribuyente: " + txtApellidos.Text + " " + txtNombreSocio.Text + " ID: " + txtIdentificacion.Text + " Secuencia Pago: " + sSecuencia;
            sdatosComision.sCodigoSucursalDestinoOT = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosComision.sCodTransaOTElimina = "0";
            sdatosComision.dtDineroOT = null;
            sdatosComision.sExclusivoComision = "0";
            datosComision = encriptarJson(sdatosComision);

            DatosTransaccion sdatosTransa = new DatosTransaccion();
            if (ddlTipoIdentificacion.Text.Equals("CEDULA"))
            {
                sdatosTransa.sTipoID = "C";
            }
            else
            {
                sdatosTransa.sTipoID = ddlTipoIdentificacion.Text;
            }

            sdatosTransa.sIDContribuyente = txtIdentificacion.Text;
            sdatosTransa.sNombreContribuyente = txtNombreSocio.Text;
            sdatosTransa.sEsSocio = ddlSocio.SelectedValue;
            sdatosTransa.sCodigoSocio = txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text;
            sdatosTransa.sPorcentajeIVA = ddlPorcentajeIVA.SelectedValue;
            sdatosTransa.sTotalRubros = txtTotalRubros.Text;
            sdatosTransa.sTotalPagar = txtTotalPagar.Text;
            sdatosTransa.sPlataforma = "V";
            sdatosTransa.sTelefonoContribuyente = txtTelefono.Text;
            sdatosTransa.sEmailContribuyente = txtEmail.Text;
            sdatosTransa.dsRubros = "";
            sdatosTransa.sObservacionesAnula = "";
            sdatosTransa.sCodigoIP = "5";
            sdatosTransa.sCanal = "2";
            sdatosTransa.sIDPropietario = txtIdentificacion.Text;
            sdatosTransa.sNombrePropietario = txtNombreSocio.Text + txtApellidos.Text;
            datosTransaccion = encriptarJson(sdatosTransa);

            DatosReverso sdatosReverso = new DatosReverso();
            sdatosReverso.sCodigoUsuarioTransaccion = "0";
            sdatosReverso.sCodigoSucursalTransaccion = "0";
            sdatosReverso.sCodigoAgenciaTransaccion = "0";
            datosReverso = encriptarJson(sdatosReverso);

            sParametrosJSON.rubros = sParametrosRubrosNew;
            sJsonPago = encriptarJson(sParametrosJSON);

            GenerarSecuenciaPagoNew(out sSecuenciaPagoTransa, out sMensajeErrorFuncion, out sEtiqueta);

            new clsPagosReverso((objGeneral)Session["servidor"]).pagoRevEntidades("0", "10601", "1000",
                                                                          "2000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtSerieJson, dtBJson,
                                                                          sJsonPago, "", sSecuenciaPagoTransa, Convert.ToDouble(txtTotalRubros.Text), ((objUsario)Session["usuarios"]).SCodigoUser, txtReferencia.Text,
                                                                          out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuenciaPagoRespuesta, out sRespuestaReverso, out MsgErr, out sRespCode, out sMensajeCore);

            /*if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).GuardarPagoEMOV("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                          lblCodigoProductoTN.Text, lblCodigoTransaccionTN.Text, lblCodigoConceptoTN.Text, "", lblCuentaDeposito.Text,
                                                                          lblRucEMOV.Text, "EMOV" + sSecuencia, txtTotalRubros.Text, "0", "Contribuyente: " + txtApellidos.Text + " " + txtNombreSocio.Text + " ID: " + txtIdentificacion.Text + " Secuencia Pago: " + sSecuencia, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, txtIDPersonaRealiTRX.Text, txtNombrePerRealTRX.Text, dtB, dtSeries,
                                                                          dvalordepositoaltadenominacion.ToString(), out sOutDevFechaTN, out sOutDevConcepTN, out sOutDevNumeTransaccionTN,

                                                                          //----TRANSACCION COMISION--
                                                                          lblCodigoTransaccionOT.Text, lblCodigoConceptoOT.Text, "N", "EMOV" + sSecuencia, txtValorComision.Text,
                                                                          "0", "Contribuyente: " + txtApellidos.Text + " " + txtNombreSocio.Text + " ID: " + txtIdentificacion.Text + " Secuencia Pago: " + sSecuencia, ((objUsario)Session["usuarios"]).SCodSuc, "0",
                                                                          null, out sOutDevFechaOT, out sOutDevNumeTransaccionOT,

                                                                         //----DATOS WEB SERVICES PAGO
                                                                         lblURL.Text + "wsRecaudaServicios", sDatosRequest, out sCodigoError, out sMensajeError,

                                                                          //----DATOS TRANSACCIONES
                                                                          sSecuencia, txtReferencia.Text, ddlTipoIdentificacion.Text, txtIdentificacion.Text, ddlSocio.SelectedValue,
                                                                          txtCodigoSocio.Text, txtNombreSocio.Text, txtApellidos.Text, txtTelefono.Text, txtCelular.Text, txtEmail.Text, txtDireccion.Text,
                                                                          txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, "V", lblSecuenciaConsulta.Text, dtRubros,
                                                                          "", sCodigoIP, rblTipoPago.SelectedValue, "", "", "0",
                                                                          "", txtNumeroVaucher.Text.Length==0 ? "0" : txtNumeroVaucher.Text, txtValorTarjetaCredito.Text.Length==0 ? "0": txtValorTarjetaCredito.Text, chkConsumidorFinal.Checked == true ? "S" : "N",

                                                                          //----DATOS CONTABILIZACION TARJETAS DE CREDITO
                                                                          "0", "0", "815", lblCodigoTransaccionOT.Text,
                                                                           lblCodigoConceptoOT.Text, "0", "0", System.DateTime.Now.ToString("dd/MM/yyyy"), "815",

                                                                          //----DATOS ANULACION TARJETA
                                                                          "0", "0",

                                                                          //---DATOS USUARIO TRANSACCION ANULACION
                                                                          "0", "0", "0",
                                                                           out sPVError, out sError))
            {*/
            if (sMappedRespCode != "")
            {
                if (sRespuestaReverso != "1")
                {
                    if (sMensajeCore == "TRANSACCION OK")
                    {
                        /*if (sPVError.Length == 0)
                        {
                            if (sMensajeError.Length == 0)
                            {
                                if (sCodigoError == "E000")
                                {*/
                        //----GUARDAMOS LAS TRAMAS DE ENTRADA
                        GuardarTramas(lblSecuenciaConsulta.Text.Length == 0 ? "0" : lblSecuenciaConsulta.Text, sSecuencia, sDatosRequest, "EP", sCodigoError, "GUARDAR PAGO", sMensajeError, out sMensajeErrorTramas, out sEtiquetasTramas);
                            if (sMensajeError.Length != 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorTramas, sEtiquetasTramas);
                            }
                            //-----

                            //-----ACTAULIZA LA INFORMACION DEL SOCIO---
                            if (ddlSocio.SelectedValue == "S")
                            {
                                string sActTelefono = "N", sActCelular = "N", sActEmail = "N";

                                if (txtTelefono.Enabled == true)
                                    sActTelefono = "S";

                                if (txtCelular.Enabled == true)
                                    sActCelular = "S";
                               
                                if (txtEmail.Enabled == true)
                                    sActEmail = "S";
                               

                                ActualizarInfoSocio(txtCodigoSocio.Text, sActTelefono, txtTelefono.Text, txtDireccion.Text, sActCelular, txtCelular.Text, sActEmail, txtEmail.Text, out sMensajeError, out sEtiqueta);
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
                            //--------

                            btnGuardarPago.Enabled = false;
                            SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");
                        }
                        else
                        {
                            DataTable dt = (DataTable)ViewState["mensajesError"];

                            DataRow[] resulta = dt.Select("CODIGO='" + sCodigoError + "'");

                            String sDescripcion = resulta[0]["DESCRIPCION"].ToString();

                            //----GUARDAMOS LAS TRAMAS DE ENTRADA
                            GuardarTramas(lblSecuenciaConsulta.Text.Length == 0 ? "0" : lblSecuenciaConsulta.Text, sSecuencia, sDatosRequest, "EP", sCodigoError, "GUARDAR PAGO", sMensajeError + " " + sDescripcion, out sMensajeErrorTramas, out sEtiquetasTramas);
                            if (sMensajeErrorTramas.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetasTramas, sMensajeErrorTramas, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetasTramas);
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }
                            //-----

                            OKMessageBox1.ShowMessage(sCodigoError + " " + sMensajeError + " " + sDescripcion);
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sCodigoError + " " + sMensajeError + " " + sDescripcion, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        }
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO EMOV", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO EMOV");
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
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            /*}
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }*/

            ListaTrasacciones(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex + " COD.ERROR: " + sCodigoError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            Decimal sSuma = 0, sSumaRubros = 0;

            for (int i = 0; i < grdSDTCABSERV.Rows.Count; i++)
            {
                if (((CheckBox)grdSDTCABSERV.Rows[i].FindControl("chkSelecciona")).Checked == true)
                    sSuma += Convert.ToDecimal(((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text);
            }

            for (int i = 0; i < grdRubrosManuales.Rows.Count; i++)
            {
                if (((CheckBox)grdRubrosManuales.Rows[i].FindControl("chkSeleccionaGRDRUBMAN")).Checked == true)
                    sSumaRubros += Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text);
            }

            txtTotalRubros.Text = Convert.ToDecimal(sSuma + sSumaRubros).ToString("#####0.00");

            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();

            if (rblTipoPago.SelectedValue == "T")
            {
                txtValorRecibido.Text = txtTotalPagar.Text;
                txtValorTarjetaCredito.Text = txtTotalRubros.Text;
            }

            txtTotPag.Text = txtTotalPagar.Text;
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

    protected void ddlTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            TabContainer2.ActiveTabIndex = 0;
            txtIdentificacion.Text = "";
            txtIdentificacion.Enabled = false;
            ddlTipoIdentificacion.Enabled = false;
            txtReferencia.Enabled = true;
            ddlTipoIdentificacion.SelectedIndex = 0;

            if (ddlTipoBusqueda.SelectedValue == "PLA")
            {
                txtIdentificacion.Enabled = true;
                ddlTipoIdentificacion.Enabled = true;
            }
            else
            {
                if (ddlTipoBusqueda.SelectedValue != "RMA")
                    ddlTipoIdentificacion.SelectedValue = ddlTipoBusqueda.SelectedValue;
            }

            if (ddlTipoBusqueda.SelectedValue == "RMA")
            {
                TabContainer2.ActiveTabIndex = 1;
                txtReferencia.Enabled = false;
                txtIdentificacion.Enabled = true;
                ddlTipoIdentificacion.Enabled = true;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO DE BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO DE BUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSDTCABSERV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataSet ds = null;
        string sMensajeError, sEtiqueta;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                GridView gv_Child = (GridView)e.Row.FindControl("grdSDTDETSERV");

                CargarDatos("DET", ((Label)e.Row.FindControl("lblSecuenciaConsultaGRDCABSER")).Text, ((Label)e.Row.FindControl("lblRubroGRDCABSER")).Text, "", out ds, out sMensajeError, out sEtiqueta);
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

                if (btnGuardarPago.Visible == false)
                    ((CheckBox)e.Row.FindControl("chkSelecciona")).Enabled = false;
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

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPago")
        {
            try
            {
                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;
                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;
                lblSecuenciaConsulta.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaConsultaGRDREGPAG")).Text;

                DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).DetalleTransaccion("CAB", ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaConsultaGRDREGPAG")).Text,
                                                                                                                    ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text, "",
                                                                                                                    out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtReferencia.Text = ds.Tables[2].Rows[0]["REFERENCIA"].ToString();
                        ddlTipoIdentificacion.SelectedValue = ds.Tables[2].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                        txtIdentificacion.Text = ds.Tables[2].Rows[0]["IDENTIFICACION"].ToString();
                        ddlSocio.SelectedValue = ds.Tables[2].Rows[0]["ES_SOCIO"].ToString();
                        txtCodigoSocio.Text = ds.Tables[2].Rows[0]["CODIGO_SOCIO"].ToString();
                        txtNombreSocio.Text = ds.Tables[2].Rows[0]["NOMBRES"].ToString();
                        txtApellidos.Text = ds.Tables[2].Rows[0]["APELLIDOS"].ToString();

                        txtTelefono.Text = ds.Tables[2].Rows[0]["TELEFONO"].ToString();
                        txtCelular.Text = ds.Tables[2].Rows[0]["CELULAR"].ToString();
                        txtEmail.Text = ds.Tables[2].Rows[0]["E_MAIL"].ToString();
                        txtDireccion.Text = ds.Tables[2].Rows[0]["DIRECCION"].ToString();

                        txtIDPersonaRealiTRX.Text = ds.Tables[2].Rows[0]["cedula_realiza_transa"].ToString();
                        txtNombrePerRealTRX.Text = ds.Tables[2].Rows[0]["nombre_realiza_transa"].ToString();

                        txtTotalRubros.Text = ds.Tables[2].Rows[0]["total_rubros"].ToString();
                        txtValorComision.Text = ds.Tables[2].Rows[0]["comision"].ToString();
                        txtTotalPagar.Text = ds.Tables[2].Rows[0]["total_pagar"].ToString();
                        txtValorRecibido.Text = ds.Tables[2].Rows[0]["total_pagar"].ToString();

                        lblCodigoTRXComision.Text = ds.Tables[2].Rows[0]["codigo_movimiento_ot"].ToString();

                        if (ds.Tables[2].Rows[0]["tipo_pago"].ToString().Length == 0)
                            rblTipoPago.SelectedValue = "E";
                        else
                            rblTipoPago.SelectedValue = ds.Tables[2].Rows[0]["tipo_pago"].ToString();


                        rblTipoPago_SelectedIndexChanged(null, null);

                        txtNumeroVaucher.Text = ds.Tables[2].Rows[0]["valor_vaucher"].ToString();
                        txtValorTarjetaCredito.Text = ds.Tables[2].Rows[0]["valor_tarjeta_credito"].ToString();

                        chkConsumidorFinal.Checked = ds.Tables[2].Rows[0]["consumidor_final"].ToString() == "S" ? true : false;

                        btnConsultar.Visible = false;
                        btnGuardarPago.Visible = false;
                        btnRegBilletes.Visible = false;

                        grdSDTDATOS.DataSource = ds.Tables[0];
                        grdSDTDATOS.DataBind();

                        grdSDTCABSERV.DataSource = ds.Tables[1];
                        grdSDTCABSERV.DataBind();

                        btnImprimir.Visible = true;

                        /*if (((objUsario)Session["usuarios"]).SCodigoRol != "CAJA")
                            btnAnularPago.Visible = true;*/

                        TabContainer1.ActiveTabIndex = 0;

                        divObservacionesReverso.Visible = true;
                        txtObservaciones.Text = null;

                        DataSet dsRM = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).DetalleRubrosManuales(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text,out sPVError, out sError));
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                grdRubrosManuales.DataSource = dsRM.Tables[0];
                                grdRubrosManuales.DataBind();
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE RUBROS MANUALES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE RUBROS MANUALES");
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
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE RUBROS MANUALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE RUBROS MANUALES");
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE");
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
              
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PAGO");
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

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ImprimirComprobante("EMOVI2",lblSecuenciaConsulta.Text, lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        try
        {
            OKMessageBox1.ShowMessage("Ud no tiene autorización para realizar le reverso");
            return;

            string sOutDevFechaTN, sOutDevConcepTN, sOutDevNumeTransaccionTN, sOutDevFechaOT, sOutDevNumeTransaccionOT,
                   sCodigoError, sMensajeError, sEtiqueta;

            clsSdtReverso sReverso = new clsSdtReverso();

            if (lblSecuenciaPago.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del pago. Verifique la información.");
                return;
            }

            sReverso.xKey = lblXKEY.Text;
            sReverso.xNroTransacc = lblSecuenciaPago.Text;
            sReverso.xUsuarioRec = ((objUsario)Session["usuarios"]).SCodigoUser;
            sReverso.xUsuarioApr = ((objUsario)Session["usuarios"]).SCodigoUser;

            var sDatosRequest = new JavaScriptSerializer().Serialize(sReverso);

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


            if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).GuardarPagoEMOV("REVERSO", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                              lblCodigoProdReverso.Text, lblCodigoTransaReverso.Text, lblCodigoConceptoReverso.Text, "", lblCuentaDeposito.Text,
                                                                              lblRucEMOV.Text, "EMOV-REV" + lblSecuenciaPago.Text, txtTotalRubros.Text, "0", "Contribuyente: " + txtApellidos.Text + " " + txtNombreSocio.Text + " ID: " + txtIdentificacion.Text + " Secuencia Anula: " + lblSecuenciaPago.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                              ((objUsario)Session["usuarios"]).SCodigoUser, txtIDPersonaRealiTRX.Text, txtNombrePerRealTRX.Text, null, null,
                                                                              "0", out sOutDevFechaTN, out sOutDevConcepTN, out sOutDevNumeTransaccionTN,

                                                                              //----TRANSACCION COMISION--
                                                                              lblCodigoTransaccionOT.Text.Length == 0 ? "-1" : lblCodigoTransaccionOT.Text, lblCodigoConceptoOT.Text.Length == 0 ? "-1" : lblCodigoConceptoOT.Text, "N", "EMOV-REV" + lblSecuenciaPago.Text, txtValorComision.Text,
                                                                              "0", "Contribuyente: " + txtApellidos.Text + " " + txtNombreSocio.Text + " ID: " + txtIdentificacion.Text + " Secuencia Anula: " + lblSecuenciaPago.Text, ((objUsario)Session["usuarios"]).SCodSuc, lblCodigoTRXComision.Text,
                                                                              null, out sOutDevFechaOT, out sOutDevNumeTransaccionOT,

                                                                             //----DATOS WEB SERVICES PAGO
                                                                             lblURL.Text + "wsReversoRecauda", sDatosRequest, out sCodigoError, out sMensajeError,

                                                                              //----DATOS TRANSACCIONES
                                                                              lblSecuenciaPago.Text, txtReferencia.Text, ddlTipoIdentificacion.Text, txtIdentificacion.Text, ddlSocio.SelectedValue,
                                                                              txtCodigoSocio.Text, txtNombreSocio.Text, txtApellidos.Text, txtTelefono.Text, txtCelular.Text, txtEmail.Text, txtDireccion.Text,
                                                                              txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, "V", lblSecuenciaConsulta.Text, null,
                                                                              txtObservaciones.Text, sCodigoIP, rblTipoPago.SelectedValue, "", "", "0","N",
                                                                              "", txtNumeroVaucher.Text, txtValorTarjetaCredito.Text,
                                                                              
                                                                              //----DATOS CONTABILIZACION TARJETAS DE CREDITO
                                                                              "1", "10", "815", "1",
                                                                              "1", "0", "1", System.DateTime.Now.ToString("dd/MM/yyyy"), "815",

                                                                              //----DATOS ANULACION TARJETA
                                                                              "0", "0",

                                                                              //---DATOS USUARIO TRANSACCION ANULACION
                                                                              "0", "0", "0",
                                                                             out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeError.Length == 0)
                    {
                        if (sCodigoError == "E000")
                        {
                            OKMessageBox1.ShowMessage("La Anulación se realizo exitosamente.");
                        }
                        else
                        {
                            DataTable dt = (DataTable)ViewState["mensajesError"];

                            DataRow[] resulta = dt.Select("CODIGO='" + sCodigoError + "'");

                            String sDescripcion = "";
                            try
                            {
                                sDescripcion = resulta[0]["DESCRIPCION"].ToString();
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Codigo de Error : " + sCodigoError + " no registrado, por favor comunicarse con la EMOV.");
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sCodigoError + " " + sMensajeError + " " + sDescripcion, "Codigo de Error : " + sCodigoError + " no registrado, por favor comunicarse con la EMOV.", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            }


                            OKMessageBox1.ShowMessage(sCodigoError + " " + sMensajeError + " " + sDescripcion);
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sCodigoError + " " + sMensajeError + " " + sDescripcion, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        }
                    }
                    else
                    {
                     
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PAGO EMOV", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PAGO EMOV");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR PAGO");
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR PAGO");
                    return;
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

            }

            ListaTrasacciones(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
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

    protected void btnGenerarTransacciones_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("¿Esta seguro de generar las transacciones?");
    }

    protected void btnCerrarRecaudacion_Click(object sender, EventArgs e)
    {
        string sPVError, sError;

        try
        {
            if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).GenerarCierre("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            txtValorTotalRecaudacion.Text, sCodigoIP,out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El cierre se realizo exitosamente.");
                }
                else
                {
               
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CIERRE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CIERRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CIERRE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            if ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).GenerarCierre("ELIMINAR", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            txtValorTotalRecaudacion.Text,sCodigoIP, out sPVError, out sError))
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

    #region RUBROS MANUALES
    private void CalcularRubrosManuales()
    {
        try
        {
            Decimal sSuma = 0;

            for (int i = 0; i < grdRubrosManuales.Rows.Count; i++)
            {
                if (((CheckBox)grdRubrosManuales.Rows[i].FindControl("chkSeleccionaGRDRUBMAN")).Checked == true)
                {
                    if (((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text.Length == 0)
                    {
                        ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text = "1";
                        sSuma = Convert.ToDecimal(((Label)grdRubrosManuales.Rows[i].FindControl("lblRubroGRDDRUBMAN")).Text) * Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text);

                        ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text = Convert.ToDecimal(sSuma).ToString("#####0.00");

                        SumaRubrosManuales();
                        return;
                    }
                    
                    if (Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text) == 0)
                    {
                        ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text = "1";
                        sSuma = Convert.ToDecimal(((Label)grdRubrosManuales.Rows[i].FindControl("lblRubroGRDDRUBMAN")).Text) * Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text);

                        ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text = Convert.ToDecimal(sSuma).ToString("#####0.00");

                        SumaRubrosManuales();

                        OKMessageBox1.ShowMessage("La cantidad no puede ser igual a cero");
                        return;
                    }

                    sSuma = Convert.ToDecimal(((Label)grdRubrosManuales.Rows[i].FindControl("lblRubroGRDDRUBMAN")).Text) * Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text);

                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text = Convert.ToDecimal(sSuma).ToString("#####0.00");
                }
            }

            SumaRubrosManuales();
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
                                      "Número Línea: " + linea, "Exception :  CALCULAR RUBROS MANUALES");
        }
    }

    private void SumaRubrosManuales()
    {
        try
        {
            Decimal sSuma = 0, sSumaRubros = 0;

            for (int i = 0; i < grdRubrosManuales.Rows.Count; i++)
            {
                if (((CheckBox)grdRubrosManuales.Rows[i].FindControl("chkSeleccionaGRDRUBMAN")).Checked == true)
                    sSumaRubros += Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text);
            }

            for (int i = 0; i < grdSDTCABSERV.Rows.Count; i++)
            {
                if (((CheckBox)grdSDTCABSERV.Rows[i].FindControl("chkSelecciona")).Checked == true)
                    sSuma += Convert.ToDecimal(((Label)grdSDTCABSERV.Rows[i].FindControl("lblTotalGRDCABSER")).Text);
            }

            txtTotalRubros.Text = Convert.ToDecimal(sSumaRubros + sSuma).ToString("#####0.00");

            txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();

            if (rblTipoPago.SelectedValue == "T")
            {
                txtValorRecibido.Text = txtTotalPagar.Text;
                txtValorTarjetaCredito.Text = txtTotalRubros.Text;
            }

            txtTotPag.Text = txtTotalPagar.Text;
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
                                      "Número Línea: " + linea, "Exception :  SUMA RUBROS MANUALES");
        }
    }

    protected void chkSeleccionaGRDRUBMAN_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            Decimal sSuma = 0;
            for (int i = 0; i < grdRubrosManuales.Rows.Count; i++)
            {
                if (((CheckBox)grdRubrosManuales.Rows[i].FindControl("chkSeleccionaGRDRUBMAN")).Checked == true)
                {
                    grdRubrosManuales.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Enabled = true;
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Enabled = true;

                    if (((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text == "0")
                        ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text = "1";

                    sSuma = Convert.ToDecimal(((Label)grdRubrosManuales.Rows[i].FindControl("lblRubroGRDDRUBMAN")).Text) * Convert.ToDecimal(((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text);
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text = Convert.ToDecimal(sSuma).ToString("#####0.00");

                    //--COPIAMOS LA PLACA
                    if (ddlTipoBusqueda.SelectedValue == "PLA")
                    {
                        if (txtReferencia.Text.Length != 0)
                        {
                            ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Text = txtReferencia.Text;
                            ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Enabled = false;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("No existe la placa. Por favor verifique la información.");
                            return;
                        }
                    }
                }
                else
                {
                    grdRubrosManuales.Rows[i].BackColor = System.Drawing.Color.White;
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Enabled = false;
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Enabled = false;

                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtCantidadGRDRUBMAN")).Text = "0";
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtPlacaGRDRUBMAN")).Text = "";
                    ((TextBox)grdRubrosManuales.Rows[i].FindControl("txtTotalGRDRUBMAN")).Text = "0.00";
                }
            }

            SumaRubrosManuales();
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de al momento de seleccionar los rubros." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception :  SELECCIONAR RUBROS MANUALES");
        }
    }

    protected void btnCalcularRubros_Click(object sender, EventArgs e)
    {
        CalcularRubrosManuales();
    }

    protected void grdRubrosManuales_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                if (btnGuardarPago.Visible == false)
                    ((CheckBox)e.Row.FindControl("chkSeleccionaGRDRUBMAN")).Enabled = false;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : DETALLE");
            }
        }
    }
    #endregion

    #region TIPO PAGO
    protected void rblTipoPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNumeroVaucher.Visible = false;
        lblEtiquetaVaucher.Visible = false;
        lblEtiquetaValTarCred.Visible = false;
        txtValorTarjetaCredito.Visible = false;
        txtValorTarjetaCredito.Text = "0.00";
        txtNumeroVaucher.Text = "";
        txtValorRecibido.Text = "0.00";
        LinkButton1.Enabled = true;

        if (rblTipoPago.SelectedValue == "T")
        {
            lblEtiquetaVaucher.Visible= true;
            txtNumeroVaucher.Visible = true;
            lblEtiquetaValTarCred.Visible = true;
            txtValorTarjetaCredito.Visible = true;
            LinkButton1.Enabled = false;

            txtValorRecibido.Text = txtTotalPagar.Text;
            txtValorTarjetaCredito.Text = txtTotalRubros.Text;
        }
    }
    #endregion

    protected void chkConsumidorFinal_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (chkConsumidorFinal.Checked == true)
        {
            txtValorComision.Text = lblAuxValorComision.Text;
            CalcularIVA(out sMensajeError, out sEtiqueta);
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
            if (ddlSocio.SelectedValue == "S")
            {
                txtValorComision.Text = lblAuxValorComision.Text;
            }
            else
            {
                txtValorComision.Text = lblAuxValorComision.Text;
                CalcularIVA(out sMensajeError, out sEtiqueta);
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
        }

        txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
    }

    public String encriptarJson(Object clase)
    {
        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }
}
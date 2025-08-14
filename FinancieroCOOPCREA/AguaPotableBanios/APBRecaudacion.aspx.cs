using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosBanios;
using CapaDatosObjetos;
using System.Diagnostics;
using System.Web.Script.Serialization;
using System.Reflection;
using CapaDeDatos;
using CapaDeValidacion;
using System.Net;
using Neodynamic.SDK.Web;

public partial class AguaPotableBanios_APBRecaudacion : System.Web.UI.Page
{
    const string PRINTER_COMMANDS = "-PrinterCommands";
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C_RECAU_AGUA_BANIOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery.min.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        if (!IsPostBack)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

            string sMensajeError, sEtiqueta;
            DataSet ds = null;

            CargarCredenciales(out sMensajeError, out sEtiqueta);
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

            TabContainer1.ActiveTabIndex = 0;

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

            CargarTransacciones("0", "TR", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdRegistroPagos.DataSource = ds.Tables[0];
                grdRegistroPagos.DataBind();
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

            btnImprimir.Visible = false;
        }
    }

    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosBanios((objGeneral)Session["servidor"])).CargarCredenciales("2", "V", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblToken.Text = ds.Tables[0].Rows[0]["TOKEN"].ToString();

                    lblCodigoProducto.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                    lblCodigoTransaccion.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION"].ToString();
                    lblCodigoConcepto.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString();

                    lblNumeroCuenta.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    lblNumeroIDJunta.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                    lblCodigoTransaOt.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_COMI"].ToString();
                    lblCodigoConceptoOt.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_COMI"].ToString();

                    txtValorComision.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                    lblAuxValorComision.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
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

    private void IVA(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosBanios(objGen)).DatosIVA(out sPVError, out sError));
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

            DataSet ds = ((new clsProcedimientosBanios(objGen)).SecuenciaConsulta(out sPVError, out sError));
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

    private void CargarDatos(string sSecuenciaConsulta, string sNumeroID, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosBanios(objGen)).DatosConsulta(sSecuenciaConsulta, sNumeroID, out sPVError, out sError));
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

    private void GuardarInfoConsulta(DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        string sSecuencia;
        DataSet ds;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            GenerarSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
                return;

            if (sSecuencia.Length == 0)
            {
                sEtiqueta = "MENSAJE";
                sMensajeError = "No existe la secuencia de la consulta.";
                return;
            }

            if ((new clsProcedimientosBanios((objGeneral)Session["servidor"])).GuardarConsultaRecaudacion(sSecuencia, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                              ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                              ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, dt,
                                                                              out sPVError, out sError))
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
                    txtDireccion.Text = "";

                    CargarDatos(sSecuencia, dt.Rows[0]["codprovcli"].ToString(), out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        grdRubros.DataSource = ds.Tables[0];
                        grdRubros.DataBind();

                        txtIdentificacion.Text = ds.Tables[0].Rows[0]["CODPROVCLI"].ToString();
                        txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRE"].ToString();
                        txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                        txtDireccion.Text = ds.Tables[0].Rows[0]["DIRECCION_COMERCIAL"].ToString();

                        ddlSocio.SelectedValue = ds.Tables[1].Rows[0]["SOCIO"].ToString();
                        txtCodigoSocio.Text = ds.Tables[1].Rows[0]["CODIGO_SOCIO"].ToString();
                        txtTelefono.Text = ds.Tables[1].Rows[0]["celular"].ToString();

                        if (ds.Tables[1].Rows[0]["SOCIO"].ToString() == "N")
                        {
                            txtIdentificacion.Enabled = true;
                            txtTelefono.Enabled = true;
                            txtEmail.Enabled = true;
                            txtNombreSocio.Enabled = true;
                            txtDireccion.Enabled = true;
                            ddlTipoIdentificacion.Enabled = true;

                            if (txtIdentificacion.Text.Length == 10)
                                ddlTipoIdentificacion.SelectedValue = "C";

                            if (txtIdentificacion.Text.Length == 13)
                                ddlTipoIdentificacion.SelectedValue = "R";

                            if (txtIdentificacion.Text.Length < 10)
                                ddlTipoIdentificacion.SelectedValue = "-1";
                        }
                        else
                        {
                            ddlSocio.SelectedValue = ds.Tables[1].Rows[0]["SOCIO"].ToString();
                            ddlTipoIdentificacion.SelectedValue = ds.Tables[1].Rows[0]["codigo_identificacion"].ToString();

                        }

                        txtNombrePerRealTRX.Text = ds.Tables[0].Rows[0]["NOMBRE"].ToString();
                        txtIDPersonaRealiTRX.Text = ds.Tables[0].Rows[0]["CODPROVCLI"].ToString();

                        if (ddlSocio.SelectedValue == "N")
                        {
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

    private void CargarTransacciones(string sSecuencialPago, string sTipoBuequeda, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        dsOUT = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosBanios(objGen)).DatosTrasancciones(sSecuencialPago, sTipoBuequeda, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dsOUT = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS TRANSACCIONES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS TRANSACCIONES";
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

            sEtiqueta = "Exception : DATOS TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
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

    r2d2 r = new r2d2();
    private void ImprimirComprobante(string sSecuenciaPago, out string sMensajeError, out string sEtiqueta)
    {
        DataSet ds = null;

        sEtiqueta = "";
        sMensajeError = "";
        string letra = "BAÑOS";


        try
        {
            CargarTransacciones(sSecuenciaPago, "CD", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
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

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = ("       COMPROBANTE DE PAGO ");
            L.Add(s);
            s = ("        RECAUDACION AGUA POTABLE " + r.doku(letra));
            L.Add(s);

            s = (" Contrato: " + ds.Tables[0].Rows[0]["CODCENTRO"].ToString());
            L.Add(s);

            s = (" CONTRIBUYENTE:");
            L.Add(s);

            s = (" Nombre: " + ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString());
            L.Add(s);

            s = (" Identificacion: " + ds.Tables[0].Rows[0]["id_contribuyente"].ToString());
            L.Add(s);

            s = (" BENEFICIARIO:");
            L.Add(s);

            s = (" Nombre: " + ds.Tables[0].Rows[0]["NOMBRE_BENEFICIARIO"].ToString());
            L.Add(s);

            s = (" Identificacion: " + ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" TOTAL RUBROS:       " + ds.Tables[0].Rows[0]["total_rubros"].ToString().PadLeft(7));
            L.Add(s);
            s = (" COMISION:           " + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:    " + ds.Tables[0].Rows[0]["TOTAL_PAGADO"].ToString().PadLeft(7));
            L.Add(s);

            s = "";
            L.Add(s);

            s = (" ****** DETALLE ******");
            L.Add(s);

            s = ("    ID     |       NOMBRE       |    VALOR    ");
            L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                s = ("  " + ds.Tables[1].Rows[i]["ID"].ToString().PadRight(9));
                s += ("|");
                s += (ds.Tables[1].Rows[i]["NOMBRE"].ToString().Length > (int)20 ? ds.Tables[1].Rows[i]["NOMBRE"].ToString().Substring(0, 20).PadRight(20) : ds.Tables[1].Rows[i]["NOMBRE"].ToString().PadLeft(8).PadRight(12));
                s += ("|");
                s += (ds.Tables[1].Rows[i]["SALDO1"].ToString().PadLeft(9).PadRight(12));
                L.Add(s);
            }

            s = ("");
            L.Add(s);

            s = (" Fecha de pago: " + ds.Tables[1].Rows[0]["FECHA_REGISTRO"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("          __________________________");
            L.Add(s);
            s = ("                  Cajero(a) ---");
            L.Add(s);
            s = ("     " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("   ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);



            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);


            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);

            //agregarTexto(L);

            //L = new List<string>();

            s = ("    " + obj.SNomEmp);
            L.Add(s);

            s = ("       COMPROBANTE DE PAGO ");
            L.Add(s);
            s = ("        RECAUDACION AGUA POTABLE " + r.doku(letra));
            L.Add(s);

            s = (" Contrato: " + ds.Tables[0].Rows[0]["CODCENTRO"].ToString());
            L.Add(s);

            s = (" CONTRIBUYENTE:");
            L.Add(s);

            s = (" Nombre: " + ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString());
            L.Add(s);

            s = (" Identificacion: " + ds.Tables[0].Rows[0]["id_contribuyente"].ToString());
            L.Add(s);

            s = (" BENEFICIARIO:");
            L.Add(s);

            s = (" Nombre: " + ds.Tables[0].Rows[0]["NOMBRE_BENEFICIARIO"].ToString());
            L.Add(s);

            s = (" Identificacion: " + ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" TOTAL RUBROS:       " + ds.Tables[0].Rows[0]["total_rubros"].ToString().PadLeft(7));
            L.Add(s);
            s = (" COMISION:           " + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7));
            L.Add(s);
            s = (" TOTAL CANCELADO:    " + ds.Tables[0].Rows[0]["TOTAL_PAGADO"].ToString().PadLeft(7));
            L.Add(s);

            s = "";
            L.Add(s);

            s = (" ****** DETALLE ******");
            L.Add(s);

            s = ("    ID     |       NOMBRE       |    VALOR    ");
            L.Add(s);

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                s = ("  " + ds.Tables[1].Rows[i]["ID"].ToString().PadRight(9));
                s += ("|");
                s += (ds.Tables[1].Rows[i]["NOMBRE"].ToString().Length > (int)20 ? ds.Tables[1].Rows[i]["NOMBRE"].ToString().Substring(0, 20).PadRight(20) : ds.Tables[1].Rows[i]["NOMBRE"].ToString().PadLeft(8).PadRight(12));
                s += ("|");
                s += (ds.Tables[1].Rows[i]["SALDO1"].ToString().PadLeft(9).PadRight(12));
                L.Add(s);
            }

            s = ("");
            L.Add(s);

            s = (" Fecha de pago: " + ds.Tables[1].Rows[0]["FECHA_REGISTRO"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("          __________________________");
            L.Add(s);
            s = ("                  SOCIO(A) ---");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("   ~~~~~GRACIAS POR SU PAGO~~~~~");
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

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            //////////////////////////////////////
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed

            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\AguaBanios_" + sIP + ".txt";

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
        string fic = @"c:\tmpo\AguaBanios_" + sIP + ".txt";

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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        ImprimirComprobante(lblSecuenciaPago.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
    }
    #endregion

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
            lblCodigoConceptoOt.Text = "106";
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

    private void CargarDatosBeneficiario(string sIDBeneficiario, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        ddlSocio.SelectedIndex = 0;
        txtCodigoSocio.Text = "";
        txtNombreSocio.Text = "";
        txtDireccion.Text = "";
        txtEmail.Text = "";
        txtTelefono.Text = "";

        ddlSocio.Enabled = false;
        txtCodigoSocio.Enabled = false;
        txtNombreSocio.Enabled = false;
        txtDireccion.Enabled = false;
        txtEmail.Enabled = false;
        txtTelefono.Enabled = false;

        try
        {
            (new clsValidacion()).ValidaCedulaRUC(sIDBeneficiario, (objGeneral)Session["servidor"], out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosBanios(objGen)).DatosBeneficiario(sIDBeneficiario, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    //ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    //txtIdentificacion.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["socio"].ToString();
                    txtCodigoSocio.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
                    txtDireccion.Text = ds.Tables[0].Rows[0]["direccion"].ToString();
                    txtEmail.Text = ds.Tables[0].Rows[0]["email"].ToString();
                    txtTelefono.Text = ds.Tables[0].Rows[0]["celular"].ToString();

                    if (ddlSocio.SelectedValue == "N")
                    {
                        ddlTipoIdentificacion.Enabled = true;
                        txtIdentificacion.Enabled = true;
                        ddlSocio.Enabled = true;
                        txtCodigoSocio.Enabled = true;
                        txtNombreSocio.Enabled = true;
                        txtDireccion.Enabled = true;
                        txtEmail.Enabled = true;
                        txtTelefono.Enabled = true;

                        CalcularIVA(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                            return;
                    }
                    else
                    {
                        txtValorComision.Text = lblAuxValorComision.Text;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS BENFICIARIO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS BENEFICIARIO";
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

    private void GuardarTramas(string sSecuenciaConsulta, string sSecuenciaPago, string sCodCentro, string sJson, string sTipoTrama, string sCodigo,
                               string sTipoMensaje, string sEstado, string sIdentificacion, string sCuenta, string sTotalRubro, string sComision,
                               string sTotalPagar, string sInputCodigoResponse, out string sCodigoResponse, out string sMensajeErrorFuncion, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeErrorFuncion = "";
        sCodigoResponse = "";

        try
        {
            if ((new clsProcedimientosBanios((objGeneral)Session["servidor"])).GuardarTramasPagos(sSecuenciaConsulta, sSecuenciaPago, sCodCentro, sJson, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, sTipoTrama, sCodigo,
                                                                              sTipoMensaje, "V", "0", sEstado, sIdentificacion, sCuenta, sTotalRubro, sComision, sTotalPagar, sInputCodigoResponse, out sCodigoResponse, out sPVError, out sError))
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

    protected void btnConsulta_Click(object sender, EventArgs e)
    {
        try
        {
            string sRespuestaJSON, sMensajeError, sEtiqueta;

            (new clsWSBANIOS()).sConsultaRubros(lblURL.Text + "?codcentro=" + txtContrato.Text, lblToken.Text, out sRespuestaJSON, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                sRespuestaJSON = @"{ ""clsInfoRubros"":" + sRespuestaJSON + "}";
                //sRespuestaJSON = @"{ ""clsInfoRubros"":" + "[{\"id\":803522,\"codprovcli\":\"0103738548\",\"nombre\":\"ANDRES SARMIENTO\",\"direccion_comercial\":\"RIOCENTRO\",\"codcentro\":\"003764\",\"telefono_comercial\":\"0984323232\",\"trans\":\"\",\"saldo1\":10.01,\"email\":\"sdsadsa@hotmail.com\"},{\"id\":803523,\"codprovcli\":\"0103738548\",\"nombre\":\"ANDRES SARMIENTO\",\"direccion_comercial\":\"RIOCENTRO\",\"codcentro\":\"003764\",\"telefono_comercial\":\"0984323232\",\"trans\":\"\",\"saldo1\":11.01,\"email\":\"sdsadsa@hotmail.com\"}]" + "}";
                var sDatosConsulta = new JavaScriptSerializer().Deserialize<clsRubros>(sRespuestaJSON);

                DataTable dataRubros = ToDataTable(sDatosConsulta.clsInfoRubros);

                if (dataRubros.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No se ha encontrado ningun rubro.");
                    return;
                }

                if (dataRubros.Rows.Count != 0)
                    lblNombreContribuyente.Text = dataRubros.Rows[0]["NOMBRE"].ToString();


                GuardarInfoConsulta(dataRubros, out sMensajeError, out sEtiqueta);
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

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            Decimal sSuma = 0;

            for (int i = 0; i < grdRubros.Rows.Count; i++)
            {
                if (((CheckBox)grdRubros.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    sSuma += Convert.ToDecimal(((Label)grdRubros.Rows[i].FindControl("lblValorGRDRUB")).Text);
                    grdRubros.Rows[i].BackColor = System.Drawing.Color.Yellow;
                }
                else
                {
                    grdRubros.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }

            txtTotalRubros.Text = sSuma.ToString("#####0.00");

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

    protected void chkSeleccionarTodo_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            Decimal sSuma = 0;

            if (chkSeleccionarTodo.Checked == true)
            {
                for (int i = 0; i < grdRubros.Rows.Count; i++)
                {
                    ((CheckBox)grdRubros.Rows[i].FindControl("chkSelecciona")).Checked = true;
                    sSuma += Convert.ToDecimal(((Label)grdRubros.Rows[i].FindControl("lblValorGRDRUB")).Text);
                    grdRubros.Rows[i].BackColor = System.Drawing.Color.Yellow;
                }

                txtTotalRubros.Text = sSuma.ToString("#####0.00");

                txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
            }
            else
            {
                for (int i = 0; i < grdRubros.Rows.Count; i++)
                {
                    ((CheckBox)grdRubros.Rows[i].FindControl("chkSelecciona")).Checked = false;
                    grdRubros.Rows[i].BackColor = System.Drawing.Color.White;
                }

                txtTotalRubros.Text = sSuma.ToString("#####0.00");
                txtTotalPagar.Text = Convert.ToDecimal(Convert.ToDecimal(txtTotalRubros.Text) + Convert.ToDecimal(txtValorComision.Text)).ToString();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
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

    protected void btNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("APBRecaudacion.aspx");
    }

    protected void btnGuardarPago_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sSecuencia = "", sNumBilletes, sNumBilletes50, sOutDevFechaTN, sOutDevConcepTN, sOutStatus = "", sResponseJSON = "",
               sOutDevNumeTransaccionTN, sOutDevFechaOT, sOutDevNumeTransaccionOT, sPVError = "", sError = "", sMensajeErrorTR, sEtiquetaTR,
               sMensajeErrorTramas, sEtiquetasTramas, sIdentificacion = "", sCodigoResponse;
        DataSet ds = null;

        clsJSONPago sParametrosPago = new clsJSONPago();
        List<clsPago> sParametrosRubros = new List<clsPago>();

        try
        {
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

            if (txtTotalRubros.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el valor de los rubros.");
                return;
            }

            if (txtValorRecibido.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar le valor a recibido.");
                return;
            }

            if (Convert.ToDecimal(txtTotalRubros.Text) == 0)
            {
                OKMessageBox1.ShowMessage("El valor de los rubros no puede ser cero(0).");
                return;
            }

            if (Convert.ToDecimal(txtValorRecibido.Text) == 0)
            {
                OKMessageBox1.ShowMessage("El valor recibido no puede ser cero(0)");
                return;
            }

            if (Convert.ToDecimal(txtTotalPagar.Text) != Convert.ToDecimal(txtValorRecibido.Text))
            {
                OKMessageBox1.ShowMessage("El valor recibido es diferente al valor de los rubros.");
                return;
            }

            if (txtContrato.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el numero de contrato.");
                return;
            }

            GenerarSecuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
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

            //---RUBROS PAGOS
            if (grdRubros.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existen información para realizar el pago.");
                return;
            }

            sParametrosPago.codcentro = ((Label)grdRubros.Rows[0].FindControl("lblCodCentroGRDRUB")).Text;
            sParametrosPago.codtrans = "ITCCR";
            sParametrosPago.fecha = System.DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");
            sParametrosPago.hora = System.DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");

            DataTable dtRubros = new DataTable();

            dtRubros.Columns.Add("pn_secuencia_pago");
            dtRubros.Columns.Add("pv_codigo_contrato");
            dtRubros.Columns.Add("pn_id");

            for (int i = 0; i < grdRubros.Rows.Count; i++)
            {
                if (((CheckBox)grdRubros.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dtRubros.NewRow();

                    lblCodigoConsulta.Text = ((Label)grdRubros.Rows[i].FindControl("lblSecuenciaGRDRUB")).Text;
                    dw["pn_secuencia_pago"] = sSecuencia;
                    dw["pv_codigo_contrato"] = ((Label)grdRubros.Rows[i].FindControl("lblCodCentroGRDRUB")).Text;// 
                    dw["pn_id"] = ((Label)grdRubros.Rows[i].FindControl("lblIDGRDRUB")).Text;

                    dtRubros.Rows.Add(dw);

                    sParametrosRubros.Add(new clsPago()
                    {
                        id = int.Parse(((Label)grdRubros.Rows[i].FindControl("lblIDGRDRUB")).Text),
                        valor = Convert.ToDecimal(((Label)grdRubros.Rows[i].FindControl("lblValorGRDRUB")).Text)
                    });
                }
            }

            if (dtRubros.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun rubro para el pago.");
                return;
            }

            sParametrosPago.pagos = sParametrosRubros;

            var sDatosRequest = new JavaScriptSerializer().Serialize(sParametrosPago);

            lblSecuenciaPago.Text = sSecuencia;
            sIdentificacion = ((Label)grdRubros.Rows[0].FindControl("lblIdentificacionGRDRUB")).Text;

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, sDatosRequest, "SP", "", "SALIDA PAGO", "0", sIdentificacion,
                          lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, "-1", out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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
            else
            {
                lblCodigoResponse.Text = sCodigoResponse;
            }

            //-----

            if ((new clsProcedimientosBanios((objGeneral)Session["servidor"])).GuardarPagoBanios("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                              lblCodigoProducto.Text, lblCodigoTransaccion.Text, lblCodigoConcepto.Text, "", lblNumeroCuenta.Text,
                                                                              lblNumeroIDJunta.Text, "B" + sSecuencia, txtTotalRubros.Text, "0", "Pago agua potable baños Beneficiario : " + txtNombreSocio.Text + "Contrato: " + txtContrato.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                              ((objUsario)Session["usuarios"]).SCodigoUser, txtIDPersonaRealiTRX.Text, txtNombrePerRealTRX.Text, dtB, dtSeries,
                                                                              dvalordepositoaltadenominacion.ToString(), out sOutDevFechaTN, out sOutDevConcepTN, out sOutDevNumeTransaccionTN,

                                                                              //----TRANSACCION COMISION--
                                                                              lblCodigoTransaOt.Text, lblCodigoConceptoOt.Text, "N", "B" + sSecuencia, txtValorComision.Text,
                                                                              "0", "Comisión Pago agua potable baños Beneficiario : " + txtNombreSocio.Text + "Contrato: " + txtContrato.Text, ((objUsario)Session["usuarios"]).SCodSuc, "0",
                                                                              null, out sOutDevFechaOT, out sOutDevNumeTransaccionOT,

                                                                              //----DATOS WEB SERVICES PAGO
                                                                              lblURL.Text, lblToken.Text, sDatosRequest, out sOutStatus, out sResponseJSON, out sMensajeError,

                                                                              //----DATOS TRANSACCIONES
                                                                              sSecuencia, lblCodigoConsulta.Text, txtContrato.Text, ddlTipoIdentificacion.Text, txtIdentificacion.Text,
                                                                              ddlSocio.SelectedValue, txtCodigoSocio.Text, txtNombreSocio.Text, txtDireccion.Text, txtEmail.Text, txtTelefono.Text, txtTotalRubros.Text,
                                                                              txtValorComision.Text, txtTotalPagar.Text, "V", dtRubros,

                                                                              out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    var sRespuesta = new JavaScriptSerializer().Deserialize<clsMensaje>(sResponseJSON);

                    if (sMensajeError.Length == 0)
                    {
                        if (sOutStatus == "CREATED")
                        {
                            //----GUARDAMOS LAS TRAMAS DE ENTRADA
                            GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, sResponseJSON, "EP", sOutStatus, "PAGO EXITOSO",
                                         "1", sIdentificacion, lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, lblCodigoResponse.Text, out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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
                            btnGuardarPago.Enabled = false;
                            SINOMessageBox1.ShowMessage("El pago se realizo exitosamente ¿Desea imprimir el comprobante?");

                            CargarTransacciones("0", "TR", out ds, out sMensajeErrorTR, out sEtiquetaTR);
                            if (sMensajeError.Length == 0)
                            {
                                grdRegistroPagos.DataSource = ds.Tables[0];
                                grdRegistroPagos.DataBind();
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquetaTR, sMensajeErrorTR, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetaTR);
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
                            //----GUARDAMOS LAS TRAMAS DE SALIDA
                            GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, sResponseJSON, "EP", sOutStatus, "ERROR PAGO",
                                         "0", sIdentificacion, lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, lblCodigoResponse.Text, out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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

                            //OKMessageBox1.ShowMessage(sRespuesta.error + " " + sRespuesta.message);
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TRAMAS", "" + sRespuesta, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TRAMAS " + sRespuesta.message);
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
                        //----GUARDAMOS LAS TRAMAS DE SALIDA
                        GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, sResponseJSON + sMensajeError, "EP", sOutStatus, "ERROR PAGO 1",
                                     "0", sIdentificacion, lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, lblCodigoResponse.Text, out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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

                         (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TRAMAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDA TRAMAS");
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
                    //----GUARDAMOS LAS TRAMAS DE SALIDA
                    GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, sPVError, "EP", sOutStatus, "MENSAJE BD: GUARDAR PAGO",
                                 "0", sIdentificacion, lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, lblCodigoResponse.Text, out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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
            }
            else
            {
                //----GUARDAMOS LAS TRAMAS DE SALIDA
                GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, sError, "EP", sOutStatus, "ERROR : GUARDAR PAGO",
                             "0", sIdentificacion, lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, lblCodigoResponse.Text, out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(lblCodigoConsulta.Text, sSecuencia, txtContrato.Text, "Ha ocurrido un error al momento de realizar la transacción. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + sPVError + sError, "EP", sOutStatus, "Exception :  GUARDAR PAGO",
                         "0", sIdentificacion, lblNumeroCuenta.Text, txtTotalRubros.Text, txtValorComision.Text, txtTotalPagar.Text, lblCodigoResponse.Text, out sCodigoResponse, out sMensajeErrorTramas, out sEtiquetasTramas);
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PAGO");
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

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPago")
        {
            string sMensajeError, sEtiqueta;
            DataSet ds = null;

            try
            {
                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;

                CargarTransacciones(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text, "CD", out ds, out sMensajeError, out sEtiqueta);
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

                txtContrato.Text = ds.Tables[0].Rows[0]["CODCENTRO"].ToString();
                lblNombreContribuyente.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();

                ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_ID_BENEFICIARIO"].ToString();
                txtIdentificacion.Text = ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString();
                ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["ES_SOCIO"].ToString();
                txtCodigoSocio.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRE_BENEFICIARIO"].ToString();
                txtDireccion.Text = ds.Tables[0].Rows[0]["DIRECCION_BENEFICIARIO"].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0]["E_MAIL"].ToString();
                txtTelefono.Text = ds.Tables[0].Rows[0]["TELEFONO"].ToString();

                txtNombrePerRealTRX.Text = ds.Tables[0].Rows[0]["nombre_realiza_transa"].ToString();
                txtIDPersonaRealiTRX.Text = ds.Tables[0].Rows[0]["cedula_realiza_transa"].ToString();

                txtTotalRubros.Text = ds.Tables[0].Rows[0]["TOTAL_RUBROS"].ToString();
                txtValorComision.Text = ds.Tables[0].Rows[0]["COMISION"].ToString();
                txtTotalPagar.Text = ds.Tables[0].Rows[0]["TOTAL_PAGADO"].ToString();

                TabContainer1.ActiveTabIndex = 0;

                pnlDatosTotales.Enabled = false;
                pnlDatosTransa.Enabled = false;

                btnGuardarPago.Enabled = false;
                btnRegBilletes.Visible = false;

                btnImprimir.Visible = true;

                //***DETALLE
                grdRubros.DataSource = ds.Tables[1];
                grdRubros.DataBind();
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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  VER TRANSACCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  VER TRANSACCIÓN");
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

    protected void grdRubros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (pnlDatosTransa.Enabled == false)
            {
                ((CheckBox)e.Row.FindControl("chkSelecciona")).Enabled = false;
                chkSeleccionarTodo.Visible = false;
            }
        }
    }

    protected void btnConsultarBeneficiario_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        CargarDatosBeneficiario(txtIdentificacion.Text, out sMensajeError, out sEtiqueta);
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
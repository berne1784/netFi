using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using CapaDeDatosTarjetasCredito;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using iTextSharp.text.pdf;
using iTextSharp.text;
using CapaDeDatos;
using System.IO;
using CapaDeDatosCaja;
using System.Net;
using System.Configuration;
using CapaDeDatosDocumentologia;
using System.Web.Script.Serialization;

public partial class TCSolicitud : System.Web.UI.Page
{
    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_SOLI_TARJETA";
    const string sSubCodigo = "DOC_TAR_SOLI_TARJETA";
    public string sCodigoRol;

    clsCallApiCrea callApi = new clsCallApiCrea();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            if (txtNroSolicitud.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT TIPO_SOLICITUD FROM COOPCREA.tc_solicitud_tc WHERE NUMERO_SOLICITUD =" + txtNroSolicitud.Text, out sError));
                string tipoSoli = Convert.ToString(ds.Tables[0].Rows[0][0]);

                if (tipoSoli.Equals("V"))
                {
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorManual();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVA PASOS", "activaPasos(document.querySelector('#MainContent_cmbEstado').value);", true);
                    lblTipoTransaccion.Text = "MANUAL";
                }
                else
                    if (tipoSoli.Equals("M"))
                {
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVA PASOS M", "activaPasos(document.querySelector('#MainContent_cmbEstado').value);", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorMode();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
                    lblTipoTransaccion.Text = "MODELO";
                }

            }
            else
            {
                if (txtTipoSolicitudAux.Text.Equals("M"))
                {
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorManual();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
                    lblTipoTransaccion.Text = "MANUAL";

                    if (txtNroSolicitud.Text.Length != 0)
                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVAR PASOS M", "activaPasos(document.querySelector('#MainContent_cmbEstado').value);", true);

                    txtNroSocio.Text = txtCodigoSocioAux.Text;

                    if (txtTModalValidacionAux.Text.Length == 0)
                        ModalPopupExtenderAN.Show();
                }

                if (txtTAprobarModelo.Text.Equals("1"))
                {
                    if (txtNroSolicitud.Text.Length != 0)
                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVA PASOS M", "activaPasos(document.querySelector('#MainContent_cmbEstado').value);", true);

                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorMode();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
                    ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
                }

            }

        }

        if (!IsPostBack)
        {
            if (((objUsario)Session["usuarios"]).SCodSuc == "0")
            {
                OKMessageBox2.ShowMessage("No se puede ingresar con la sucursal 0 Administración General.");
                return;
            }

            string sMensajeError, sEtiqueta;

            sCodigoRol = ((objUsario)Session["usuarios"]).SCodigoRol;

            pnlInfoTec.Enabled = false;
            divMontoAprox.Visible = false;
            Panel5.Visible = false;
            Panel6.Visible = false;
            pnlImpresiones.Enabled = false;

            btnGuardar.Enabled = false;
            txtFecha.Enabled = false;
            txtNroSolicitud.Enabled = false;
            txtNroTarjeta.Enabled = false;
            txtNombreCanal.Enabled = false;
            txtCupoSolicitado.Text = "00";

            btnImpContrato.Enabled = false;
            btnInfoTecnico.Enabled = false;
            btnEnvBanAnalista.Enabled = false;

            divRecSoli.Visible = false;
            divNegarSolicitud.Visible = false;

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

            chkGarante_CheckedChanged(null, null);
            chkGestionTarjeta_CheckedChanged(null, null);

            if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN")
            {
                if (((objUsario)Session["usuarios"]).SCodigoUser == "585")
                    btnGuardar.Enabled = true;
                else
                    btnGuardar.Enabled = false;
            }

            lblTipoTransaccion.Text = "MODELO";

            chkSelecSeguro.Checked = true;
            chkSeguroManual.Checked = true;
        }
    }

    private Control FindControlRecursively(Control root, string id)
    {
        if (root.ID == id)
        {
            return root;
        }

        foreach (Control control in root.Controls)
        {
            Control foundControl = FindControlRecursively(control, id);
            if (foundControl != null)
            {
                return foundControl;
            }
        }

        return null;
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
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

    DataTable CrearTablaTemporalIngresosEgresos()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add(new DataColumn("codigo", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));
        dt.Columns.Add(new DataColumn("observacion", typeof(string)));
        return dt;
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("Actividad", typeof(string)));
        dt.Columns.Add(new DataColumn("Tamano", typeof(string)));
        dt.Columns.Add(new DataColumn("Tipo", typeof(string)));
        dt.Columns.Add(new DataColumn("Ventas", typeof(string)));
        dt.Columns.Add(new DataColumn("CtasXCobrar", typeof(string)));
        dt.Columns.Add(new DataColumn("CompraCost", typeof(string)));
        dt.Columns.Add(new DataColumn("ManoObra", typeof(string)));
        dt.Columns.Add(new DataColumn("GastosEmpresa", typeof(string)));
        dt.Columns.Add(new DataColumn("DeudaEmpresa", typeof(string)));
        dt.Columns.Add(new DataColumn("Actividad1", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdNegocio.DataSource = dt;
        grdNegocio.DataBind();

        ////Extract and Fill the DropDownList with Data
        DropDownList ddl1 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbActividad");
        DropDownList ddl3 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbTipo");
        FillDropDownListFC(ddl1, "A");
        FillDropDownListFC(ddl3, "T");

    }

    private void FillDropDownListFC(DropDownList ddl, string sTipo)
    {
        ArrayList arr = GetDummyDataFC(sTipo);
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }

    private ArrayList GetDummyDataFC(string sTipo)
    {
        ArrayList arr = new ArrayList();
        DataTable dt = null;
        if (sTipo.Equals("A"))
            dt = ((DataSet)ViewState["P_NEGOCIO"]).Tables[0];
        else if (sTipo.Equals("T"))
            dt = ((DataSet)ViewState["P_NEGOCIO"]).Tables[1];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new System.Web.UI.WebControls.ListItem(dt.Rows[i]["descripcion"].ToString(), dt.Rows[i]["codigo"].ToString()));
        return arr;
    }

    public List<string> Combinaciones(int maxLength, string nombre1, string nombre2, string apellido1, string apellido2)
    {
        nombre1 = nombre1.ToUpper();
        nombre2 = nombre2.ToUpper();
        apellido1 = apellido1.ToUpper();
        apellido2 = apellido2.ToUpper();

        List<string> combinaciones = new List<string>();
        List<string> validas = new List<string>();

        combinaciones.Add(string.Join(" ", new string[] { nombre1, apellido1 })); // nombre1 apellido1
        combinaciones.Add(string.Join(" ", new string[] { nombre1, nombre2.Substring(0, 1), apellido1 })); // nombre1 n2 apellido1
        combinaciones.Add(string.Join(" ", new string[] { nombre1, apellido1, apellido2.Substring(0, 1) })); // nombre1 apellido1 ap2
        combinaciones.Add(string.Join(" ", new string[] { nombre2, apellido1 })); // nombre2 apellido1
        combinaciones.Add(string.Join(" ", new string[] { nombre2, apellido1, apellido2.Substring(0, 1) })); // nombre2 apellido1 ap2

        combinaciones.ForEach(c =>
        {
            if (c.Length <= maxLength)
            {
                validas.Add(c);
            }
        });

        return validas;
    }

    public static List<string> combinacionesNombres(int maxLength, string nombre1, string nombre2, string apellido1, string apellido2, string nombres)
    {
        nombre1 = nombre1.ToUpper();
        nombre2 = nombre2.ToUpper();
        apellido1 = apellido1.ToUpper();
        apellido2 = apellido2.ToUpper();

        List<string> combinaciones = new List<string>();
        List<string> validas = new List<string>();

        bool apellidoPaterno = true;

        if (string.IsNullOrEmpty(apellido1))
        {
            apellidoPaterno = false;
            apellido1 = apellido2;
        }

        char[] delimiterChars = { ' ' };
        string[] words = nombres.Split(delimiterChars);

        //----Cuando los nombres del socio esta compuesto por 3 palabras. Por ejemplo: MARIA DE CARMEN, MARIA DE LOURDES
        if (words.Length == 3)
        {
            combinaciones.Add(string.Join(" ", new string[] { words[0].ToUpper(), apellido1 })); // nombre1 apellido1

            if (words[2].Length != 0)
            {
                combinaciones.Add(string.Join(" ", new string[] { words[0].ToUpper(), words[2].ToUpper().Substring(0, 1), apellido1 })); // nombre1 n2 apellido1
                combinaciones.Add(string.Join(" ", new string[] { words[2].ToUpper(), apellido1 })); // nombre2 apellido1
                combinaciones.Add(string.Join(" ", new string[] { words[0].ToUpper(), words[2].ToUpper(), apellido1 })); // nombre2 apellido1
            }


            if (apellidoPaterno && apellido2.Length != 0)
            {
                combinaciones.Add(string.Join(" ", new string[] { words[0].ToUpper(), apellido1, apellido2.Substring(0, 1) })); // nombre1 apellido1 ap2
                combinaciones.Add(string.Join(" ", new string[] { words[2].ToUpper(), apellido1, apellido2.Substring(0, 1) })); // nombre2 apellido1 ap2
            }

            combinaciones.ForEach(c =>
            {
                if (c.Length <= maxLength)
                {
                    validas.Add(c);
                }
            });

            return validas;
        }
        else
        {
            combinaciones.Add(string.Join(" ", new string[] { nombre1, apellido1 })); // nombre1 apellido1

            if (nombre2.Length != 0)
            {
                combinaciones.Add(string.Join(" ", new string[] { nombre1, nombre2.Substring(0, 1), apellido1 })); // nombre1 n2 apellido1
                combinaciones.Add(string.Join(" ", new string[] { nombre2, apellido1 })); // nombre2 apellido1
                combinaciones.Add(string.Join(" ", new string[] { nombre1, nombre2, apellido1 })); // nombre2 apellido1
            }


            if (apellidoPaterno && apellido2.Length != 0)
            {
                combinaciones.Add(string.Join(" ", new string[] { nombre1, apellido1, apellido2.Substring(0, 1) })); // nombre1 apellido1 ap2
                combinaciones.Add(string.Join(" ", new string[] { nombre2, apellido1, apellido2.Substring(0, 1) })); // nombre2 apellido1 ap2
            }

            combinaciones.ForEach(c =>
            {
                if (c.Length <= maxLength)
                {
                    validas.Add(c);
                }
            });

            return validas;
        }
    }

    #region MUESTRA MENSAJES
    private void mensajeria(out string outMensajeria, out string outContinuar, out string mensajeError, out string etiqueta)
    {
        outMensajeria = "";
        outContinuar = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosValidacion((objGeneral)Session["servidor"])).muestraMensajes(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, "", out outMensajeria, out outContinuar, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    etiqueta = "MENSAJE_BD: MENSAJERIA";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR: MENSAJERIA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: MENSAJERIA";
            mensajeError = "" + ex;
        }
    }
    #endregion

    #region Metodos buscar socio
    private void BuscarSocio()
    {
        string outMensajeria, outContinuar, mensajeError, etiqueta, mensajes = "";

        chkGestionTarjeta_CheckedChanged(null, null);


        int aux = 1;
        List<string> nombrePlastico = new List<string>();
        Session["infoDireccionSocio"] = null;
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosSocioSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtNorIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                    txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                    rblSocioVinculado.SelectedValue = ds.Tables[0].Rows[0]["es_vinculado"].ToString();
                    //if(txtTipoSolicitudAux.Text.Equals("M"))
                    //    cmbEstado.SelectedValue = "R";
                    //else
                    cmbEstado.SelectedValue = "P";
                    txtFecha.Text = System.DateTime.Today.ToString();
                    txtBin.Text = ds.Tables[0].Rows[0]["BIN"].ToString();

                    //--DATOS EQUIFAX
                    lblSegmentacionSocio.Text = ds.Tables[0].Rows[0]["segmentacion_modelo"].ToString();                //rating TC_RESULTADO_MODELO
                    lblScoreDeudorSocio.Text = ds.Tables[0].Rows[0]["score_equifax"].ToString();                  //datamodel_trama_xml_score_v4_v10
                    lblTipoProductoSocio.Text = ds.Tables[0].Rows[0]["tipo_producto"].ToString();              //standar siempre 
                    lblCupoAprobadoSocio.Text = ds.Tables[0].Rows[0]["cupo_asignado"].ToString();
                    //--FIN DATOS EQUIFAX

                    //--DATOS DIRECCION SOCIO
                    txtLatitud.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                    txtLongitud.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                    InfoSocio infoDireccion = new InfoSocio();
                    infoDireccion.lalitud = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                    infoDireccion.longitud = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                    infoDireccion.callePrin = ds.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString();
                    infoDireccion.calleSecu = ds.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString();
                    infoDireccion.numeroCasa = ds.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString();
                    infoDireccion.nombresCompletos = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                    Session.Add("infoDireccionSocio", infoDireccion);
                    //--DATOS DIRECCION SOCIO

                    //---Cuentas de socio
                    grdDetalleCuentas.DataSource = ds.Tables[1];
                    grdDetalleCuentas.DataBind();

                    for (int i = 0; i < grdDetalleCuentas.Rows.Count; i++)
                    {
                        if (((TextBox)grdDetalleCuentas.Rows[i].FindControl("txtCodigoProducto")).Text == "1")
                        {
                            //ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CUENTAS SOCIOS", "CheckOtherIsCheckedByGVID(MainContent_grdDetalleCuentas_opSelecciona_" + i + ");", true);
                            ((RadioButton)grdDetalleCuentas.Rows[i].FindControl("opSelecciona")).Checked = true;
                            break;
                        }
                    }

                    for (int i = 0; i < grdDetalleCuentas.Rows.Count; i++)
                    {
                        ((CheckBox)grdDetalleCuentas.Rows[i].FindControl("chkCalculaSaldo")).Checked = true;
                    }

                    DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                    ViewState["P_NEGOCIO"] = dt1;
                    SetInitialRow();

                    /*char[] delimiterChars = { ' ' };
                    string[] words = txtNombreSocio.Text.Split(delimiterChars);*/

                    nombrePlastico = combinacionesNombres(20, ds.Tables[0].Rows[0]["primer_nombre"].ToString().Trim().Replace("Ñ", "N"), ds.Tables[0].Rows[0]["segundo_nombre"].ToString().Trim().Replace("Ñ", "N"), ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim().Replace("Ñ", "N"), ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim().Replace("Ñ", "N"), ds.Tables[0].Rows[0]["solo_nombres"].ToString());

                    DataTable dtCom = new DataTable("COMBINACIONES");
                    dtCom.Columns.Add("CODIGO");
                    dtCom.Columns.Add("NOMBRE");

                    for (int i = 0; i < nombrePlastico.Count; i++)
                    {
                        DataRow dw = dtCom.NewRow();
                        dw["CODIGO"] = nombrePlastico[i];
                        dw["NOMBRE"] = nombrePlastico[i];

                        dtCom.Rows.Add(dw);
                        aux++;
                    }

                    ddlNombrePlastico.DataValueField = "CODIGO";
                    ddlNombrePlastico.DataTextField = "NOMBRE";

                    ddlNombrePlastico.DataSource = dtCom;
                    ddlNombrePlastico.DataBind();

                    //--DATOS FLUJO DE CAJA
                    DataTable dtIngresos = null, dtEgresos = null;
                    DataSet dtCtas = null;
                    dtIngresos = CrearTablaTemporalIngresosEgresos();
                    dtEgresos = CrearTablaTemporalIngresosEgresos();
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        if (ds.Tables[2].Rows[i]["codigo"].ToString() != "4.02")
                            dtIngresos.Rows.Add(ds.Tables[2].Rows[i]["codigo"].ToString(), ds.Tables[2].Rows[i]["descripcion"].ToString(), ds.Tables[2].Rows[i]["valor"].ToString(), ds.Tables[2].Rows[i]["observacion"].ToString());
                    }

                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        dtEgresos.Rows.Add(ds.Tables[3].Rows[i]["codigo"].ToString(), ds.Tables[3].Rows[i]["descripcion"].ToString(), ds.Tables[3].Rows[i]["valor"].ToString(), ds.Tables[3].Rows[i]["observacion"].ToString());
                    }

                    dtCtas = new DataSet();
                    dtCtas.Tables.Add(dtIngresos);
                    dtCtas.Tables[0].TableName = "dtIngresosTC";
                    dtCtas.Tables.Add(dtEgresos);
                    dtCtas.Tables[1].TableName = "dtEgresosTC";
                    Session["dtCtasEITC"] = dtCtas;

                    grdIngresos.DataSource = dtCtas.Tables[0];
                    grdIngresos.DataBind();
                    grdEgresos.DataSource = dtCtas.Tables[1];
                    grdEgresos.DataBind();


                    cmdRefrescar_Click(null, null);

                    DataTable dtActivos = null, dtPasivos = null;
                    dtActivos = CrearTablaTemporalIngresosEgresos();
                    dtPasivos = CrearTablaTemporalIngresosEgresos();
                    for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                    {
                        dtActivos.Rows.Add(ds.Tables[4].Rows[i]["cue_codigo"].ToString(), ds.Tables[4].Rows[i]["descripcion"].ToString(), ds.Tables[4].Rows[i]["valor"].ToString(), ds.Tables[4].Rows[i]["observacion"].ToString());
                    }

                    for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                    {
                        dtPasivos.Rows.Add(ds.Tables[5].Rows[i]["cue_codigo"].ToString(), ds.Tables[5].Rows[i]["descripcion"].ToString(), ds.Tables[5].Rows[i]["valor"].ToString(), ds.Tables[5].Rows[i]["observacion"].ToString());
                    }


                    dtCtas = new DataSet();
                    dtCtas.Tables.Add(dtActivos);
                    dtCtas.Tables[0].TableName = "dtActivosTC";
                    dtCtas.Tables.Add(dtPasivos);
                    dtCtas.Tables[1].TableName = "dtPasivosTC";
                    Session["dtCtasTC"] = dtCtas;

                    grdActivos.DataSource = dtCtas.Tables[0];
                    grdActivos.DataBind();
                    grdPasivos.DataSource = dtCtas.Tables[1];
                    grdPasivos.DataBind();
                    cmdRefrescarInfFinanciera_Click(null, null);

                    //--Para el usuario de Brigitte Espinoza Ejecutivo de Servicios Electrónicos y Agencias de Cuenca, se muestra todas las opciones
                    bool flagAllOptions = false;
                    mostrarLugaresEntrega(out flagAllOptions);
                    if (((objUsario)Session["usuarios"]).SCodigoUser == "866" || flagAllOptions)
                    {
                        grdLugarEntrega.DataSource = ds.Tables[6];
                        grdLugarEntrega.DataBind();
                    }
                    else
                    {
                        //--Para el resto de Usuarios solo se muestra AGENCIA como lugar de Entrega
                        int[] indexRemoveArray = new int[2];
                        for (int i = 0; i < ds.Tables[6].Rows.Count; i++)
                        {
                            if (ds.Tables[6].Rows[i]["lugar_entrega"].ToString() == "DOMICILIO" || ds.Tables[6].Rows[i]["lugar_entrega"].ToString() == "TRABAJO")
                            {
                                indexRemoveArray[i] = i;
                            }
                        }

                        foreach (int index in indexRemoveArray)
                        {
                            ds.Tables[6].Rows[index].Delete();
                        }

                        grdLugarEntrega.DataSource = ds.Tables[6];
                        grdLugarEntrega.DataBind();
                    }

                    for (int i = 0; i < grdLugarEntrega.Rows.Count; i++)
                    {
                        if (((objUsario)Session["usuarios"]).SCodigoUser == "866")
                        {
                            if (((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text == "TRABAJO")
                            {
                                grdLugarEntrega.Rows[i].BackColor = System.Drawing.Color.Yellow;

                                ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue = ((objUsario)Session["usuarios"]).SNomAge;

                                lblLugarEntrega.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text;
                                lblDireccion.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblDireccionGRDLUGENT")).Text;
                            }
                        }
                        else
                        {
                            if (((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text == "AGENCIA")
                            {
                                grdLugarEntrega.Rows[i].BackColor = System.Drawing.Color.Yellow;

                                ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue = ((objUsario)Session["usuarios"]).SNomAge;

                                lblLugarEntrega.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text;
                                lblDireccion.Text = ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue;
                                lblNomAgencia.Text = ((objUsario)Session["usuarios"]).SNomAge;
                            }
                        }
                    }

                    btnGuardar.Enabled = true;

                    txtCodigoSocioAux.Text = txtNroSocio.Text;

                    #region VINCULADOS RIESGOS
                    mensajeria(out outMensajeria, out outContinuar, out mensajeError, out etiqueta);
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

                    if (ds.Tables[0].Rows[0]["mensaje_informativo"].ToString().Length != 0 || outMensajeria.Trim().Length != 0)
                    {
                        OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0]["mensaje_informativo"].ToString() + " <br> " + outMensajeria);
                    }
                    #endregion
                }
                else
                {
                    OKMessageBox1.ShowMessage("Debe realizar la consulta a equifax para continuar con este proceso");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO MODELO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO MODELO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        string sEstaActulizaForm = "", sMensajesSocio = "", sMensajeActDat = "";
        ValidaActualizacionFormulario(out sEstaActulizaForm);
        ValidaActualizacionCampos(txtNroSocio.Text, out sMensajeActDat);

        if (Convert.ToDecimal(sEstaActulizaForm) > 0 || sMensajeActDat.Length > 0)
        {
            txtNroSocio.Text = "";
            OKMessageBox1.ShowMessage(" LA PERSONA DEBE ACTUALIZAR SU INFORMACIÓN. " + "<br>" + sMensajeActDat.Replace("||", "<br>"));
            //return;
        }
        else { }

        #region Se valida que el Usuario logeado no pueda realizar transacciones sobre su misma tarjeta
        var clsComun = new clsComun();
        Boolean validateTransactionTC = clsComun.ValidateUserTransactionTC(((objGeneral)Session["servidor"]), ((objUsario)Session["usuarios"]).SCodigoUser, txtNroSocio.Text);
        if (!validateTransactionTC)
        {
            OKMessageBox1.ShowMessage(clsComun.MsgValidateTransactionTC(), "Información");
            return;
        }
        #endregion

        btnEnvBanAnalista.Enabled = false;

        //Se va por el proceso Manual
        //ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorManual();", true);     
        //BuscarSocio();

        //Proceso que va por el modelo
        string etiqueta = "", mensajeError = "";


        validarSocioModelo(out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            if (etiqueta == "MENSAJE_WS")
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta + ": CONSULTA MODELO TC");
            }
            else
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

    /*private void ValidaActualizacionCampos(string sCodigoSocio, out string sDatosPers)
    {
        sDatosPers = "";
        DataSet dsActDatosPers = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vimacoop.f_validar_actualizacion_datos(" + sCodigoSocio + ") as act_datospers FROM dual", out sError));
        sDatosPers = dsActDatosPers.Tables[0].Rows[0]["act_datospers"].ToString();
    }*/

    private void ValidaActualizacionCampos(string sCodigoSocio, out string sDatosPers)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        var codUser = objUse.SCodigoUser;
        sDatosPers = "";
        DataSet dsActDatosPers = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vimacoop.f_validar_actualizacion_datos(" + sCodigoSocio + "," + codUser + ") as act_datospers FROM dual", out sError));
        sDatosPers = dsActDatosPers.Tables[0].Rows[0]["act_datospers"].ToString();
    }

    private void ValidaActualizacionFormulario(out string sActFormulario)
    {
        sActFormulario = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string Mensaje;
        DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtNroSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sError, "ERROR: DATOS SOCIOS");
            return;
        }
        try
        {
            sActFormulario = dt1.Tables[0].Rows[0]["ACTUALIZA_FORMULARIO"].ToString();
        }
        catch
        {
            sActFormulario = "0";
        }
    }

    protected void grdLugarEntrega_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdLugarEntrega.Rows.Count; i++)
                    grdLugarEntrega.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdLugarEntrega.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblLugarEntrega.Text = ((Label)grdLugarEntrega.Rows[rowNum].FindControl("lblLugarEntregaGRDLUGENT")).Text;

                if (lblLugarEntrega.Text != "AGENCIA")
                    lblDireccion.Text = ((Label)grdLugarEntrega.Rows[rowNum].FindControl("lblDireccionGRDLUGENT")).Text;
                else
                    lblDireccion.Text = ((DropDownList)grdLugarEntrega.Rows[rowNum].FindControl("ddlDireccionSucursal")).SelectedItem.ToString();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR LUGAR ENTREGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR LUGAR ENTREGA");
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

    #region CONSULTAR CLIENTE
    private void ConsultarClienteTarjeta(string sIdentificacion, out string codigoSocioCAPTEC, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        codigoSocioCAPTEC = "";
        string sRespuesta;

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, "BuscaClientePrincipal", "cedula", sIdentificacion,
                                                     out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = sRespuesta.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    sMensajeError = "OK";
                    codigoSocioCAPTEC = sCharsVerificar[0];
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = sRespuesta;
                }
            }
            else
            {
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

            sEtiqueta = "EXCEPTION";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    #region GUARDAR INFORME TECNICO
    protected void btnGuardarInfoTecnico_Click(object sender, EventArgs e)
    {
        string sCodigoCliente, sMensajeErrorWebServices, sDatos = "", direccion = "", codigoSocioCAPTEC = "", cuenNumeroCuenta = "", sMensajeError, sEtiqueta, scoreSocio;
        int existeSocio = 0;
        int existeSolicitud = 0;

        try
        {
            DataSet ds = new DataSet();

            if (lblScoreDeudorSocio.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la calificación de Equifax");
                return;
            }

            if (chkSeguroManual.Checked != true)
            {
                OKMessageBox1.ShowMessage("Tiene que aceptar el seguro de desgravamen.");
                return;
            }

            if (txtCaracterObservacion.Text.Trim().Length == 0 || txtCapacidadGestionObservacion.Text.Trim().Length == 0 ||
                txtCapitalObservacion.Text.Trim().Length == 0 || txtColateralObservacion.Text.Trim().Length == 0 ||
                txtCondicionesObservacion.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información del análisis de las 5C");
                return;
            }

            if (txtObservacionesAclaratorias.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            DataTable dt = new DataTable("5C");
            dt.Columns.Add("CODIGO_CINCO_CS");
            dt.Columns.Add("OBSERVACIONES");

            if (txtCaracterObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dt.NewRow();
                dw["CODIGO_CINCO_CS"] = "01";
                dw["OBSERVACIONES"] = txtCaracterObservacion.Text;

                dt.Rows.Add(dw);
            }

            if (txtCapacidadGestionObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dt.NewRow();
                dw["CODIGO_CINCO_CS"] = "02";
                dw["OBSERVACIONES"] = txtCapacidadGestionObservacion.Text;

                dt.Rows.Add(dw);
            }

            if (txtCapitalObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dt.NewRow();
                dw["CODIGO_CINCO_CS"] = "03";
                dw["OBSERVACIONES"] = txtCapitalObservacion.Text;

                dt.Rows.Add(dw);
            }

            if (txtColateralObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dt.NewRow();
                dw["CODIGO_CINCO_CS"] = "04";
                dw["OBSERVACIONES"] = txtColateralObservacion.Text;

                dt.Rows.Add(dw);
            }

            if (txtCondicionesObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dt.NewRow();
                dw["CODIGO_CINCO_CS"] = "05";
                dw["OBSERVACIONES"] = txtCondicionesObservacion.Text;

                dt.Rows.Add(dw);
            }

            ds.Tables.Add(dt);

            char[] delimiterChars = { ' ' };
            string[] words = txtNombreSocio.Text.Split(delimiterChars);

            if (lblLugarEntrega.Text == "TRABAJO")
                direccion = "02";

            if (lblLugarEntrega.Text == "DOMICILIO")
                direccion = "01";

            if (direccion.Length == 0)
                direccion = "01";

            for (int i = 0; i < grdDetalleCuentas.Rows.Count; i++)
            {
                if (((RadioButton)grdDetalleCuentas.Rows[i].FindControl("opSelecciona")).Checked)
                {
                    cuenNumeroCuenta = ((Label)grdDetalleCuentas.Rows[i].FindControl("lblCUEN_NUMERO_CUENTA")).Text;
                    break;
                }
            }

            DataSet dsDS = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSocio(txtNroSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD: DATOS SOCIOS TARJETA");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS SOCIO TARJETA");
            }

            if (lblScoreDeudorSocio.Text.Trim().ToUpper() == "SIN SCORE")
                scoreSocio = "0";
            else
                scoreSocio = lblScoreDeudorSocio.Text;

            /*sDatos = dsDS.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString() + "|";//-- TIPO IDENTIFICACION|
            sDatos = sDatos + txtNorIdentificacion.Text + "|";//-- NUMERO IDENTIFICACION|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["NOMBRE1"].ToString() + "|";//--  PRIMER NOMBRE|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["NOMBRE2"].ToString() + "|";//-- SEGUNDO NOMBRE|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + "|";//-- PRIMER APELLIDO|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + "|";//-- SEGUNDO APELLIDO|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["mcli_sexo"].ToString() + "|";//-- CODIGO GENERO|
            sDatos = sDatos + Convert.ToDateTime(dsDS.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("yyyy-MM-dd") + "|";//-- FECHA NACIMIENTO|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["estado_civil"].ToString() + "|";//-- CODIGO ESTADO CIVIL|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["nacionalidad"].ToString() + "|";//-- COD NACIONALIDAD|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["actividad_economica"].ToString() + "|";//-- COD ACTIVIDAD ECONOMICA|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["ingresos"].ToString() + "|";//-- COD TABLA INGRESO|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- CODIGO OFICINA|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["ciudad"].ToString() + "|";//-- COD CIUDAD|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- COD ENTREGA TARJETA|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- COD ENTREGA ESTADO CUENTA|

            sDatos = sDatos + direccion + "|";//-- COD DIRECCION 1|
            sDatos = sDatos + lblDireccion.Text + "|";//-- DIRECCION 1|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["codtelefono"].ToString() + "|";//-- COD TELEFONO 1|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["numtelefono"].ToString() + "|";//-- NUMERO TELEFONO 1|

            sDatos = sDatos + direccion + "|";//-- COD DIRECCION 2|
            sDatos = sDatos + lblDireccion.Text + "|";//-- DIRECCION 2|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["codtelefono"].ToString() + "|";//-- COD TELEFONO 2|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["numtelefono"].ToString() + "|";//-- NUMERO TELEFONO 2|

            sDatos = sDatos + txtEmail.Text + "|";//-- EMAIL|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["total_ingresos"].ToString() + "|";//-- TOTAL INGRESOS|
            sDatos = sDatos + cuenNumeroCuenta;//-- NUMERO CUENTA.*/

            //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
            //GuardarTramasEntrada(txtNorIdentificacion.Text, "SOLICITUD", sDatos, out sMensajeError, out sEtiqueta);
            //if (sMensajeError.Length != 0)
            //{
            //    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            //    return;
            //}

            existeSocio = int.Parse(dsDS.Tables[0].Rows[0]["existe_socio"].ToString());

            //--Valida si el Socio tiene registrado una Solicitud
            string sErrorValidaSol;
            DataSet dsSolicitudSocio = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ValidaSolicitudTC(txtNroSocio.Text, "1", out sErrorValidaSol);
            if (sErrorValidaSol.Length != 0)
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al consultar si el Socio tiene una Solicitud Vigente", "VALIDA SOLICITUD");
                return;
            }
            else
            {
                existeSolicitud = int.Parse(dsSolicitudSocio.Tables[0].Rows[0]["TIENE_SOLICITUD"].ToString());
            }


            if (existeSocio == 0)
            {
                //--Validamos si el socio esta creado en CAPTEC
                //ConsultarClienteTarjeta(txtNorIdentificacion.Text, out codigoSocioCAPTEC, out sMensajeError, out sEtiqueta);
                //if (sMensajeError.Length != 0)
                //{
                //    if (sMensajeError == "OK")
                //    {
                //        OKMessageBox1.ShowMessage("El socio " + txtNroSocio.Text + " ya se encuentra registrado. Codigo CAPTEC: " + codigoSocioCAPTEC, sEtiqueta);
                //        return;
                //    }
                //}
                //--
                //fdf
                if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardarInformeTecnicoTC(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtNroSocio.Text, txtNroSolicitud.Text,
                                                                                            "", "", lblSegmentacionSocio.Text, "0", "0", "0", lblTipoProductoSocio.Text,
                                                                                            lblCupoAprobadoSocio.Text, scoreSocio, txtObservacionesAclaratorias.Text, ds, existeSolicitud,
                                                                                            //--

                                                                                            "GRABAR", ((objUsario)Session["usuarios"]).SCodSuc, dsDS.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString(),
                                                                                            txtNorIdentificacion.Text, dsDS.Tables[0].Rows[0]["NOMBRE1"].ToString(), dsDS.Tables[0].Rows[0]["NOMBRE2"].ToString(), dsDS.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString(), dsDS.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString(),
                                                                                            dsDS.Tables[0].Rows[0]["mcli_sexo"].ToString(), dsDS.Tables[0].Rows[0]["MCLI_FECNACI"].ToString(), dsDS.Tables[0].Rows[0]["estado_civil"].ToString(), dsDS.Tables[0].Rows[0]["nacionalidad"].ToString(), dsDS.Tables[0].Rows[0]["actividad_economica"].ToString(),
                                                                                            dsDS.Tables[0].Rows[0]["ingresos"].ToString(), ((objUsario)Session["usuarios"]).SCodSuc, dsDS.Tables[0].Rows[0]["ciudad"].ToString(), ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                            direccion, lblDireccion.Text, dsDS.Tables[0].Rows[0]["codtelefono"].ToString(), dsDS.Tables[0].Rows[0]["numtelefono"].ToString(), direccion, lblDireccion.Text,
                                                                                            dsDS.Tables[0].Rows[0]["codtelefono"].ToString(), dsDS.Tables[0].Rows[0]["numtelefono"].ToString(), txtEmail.Text, dsDS.Tables[0].Rows[0]["total_ingresos"].ToString(), cuenNumeroCuenta,

                                                                                            //--DATOS WEB SERVICES--
                                                                                            lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatos, out sCodigoCliente, out sMensajeErrorWebServices,
                                                                                            out sPVError, out sError))
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        if (sPVError.Length == 0)
                        {
                            //GuardarTramasSalida(txtNorIdentificacion.Text, "SOLICITUD", sDatos, "RESPUESTA : CLIENTE REGISTRADO " + "CODIGO CLIENTE: " + sCodigoCliente, txtNroSocio.Text, sCodigoCliente, out sMensajeError, out sEtiqueta);
                            //if (sMensajeError.Length != 0)
                            //{
                            //    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            //    return;
                            //}

                            //btnGuardarInfoTecnico.Enabled = false;
                            btnInfoTecnico.Enabled = true;

                            recuperaDatos();
                            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR INFORME TÉCNICO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR INFORME TÉCNICO");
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
                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "ERROR : WEB SERVICES");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR INFORME TÉCNICO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR INFORME TÉCNICO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (existeSocio == 1)
            {
                if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardarInformeTecnicoTCFinan(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtNroSocio.Text, txtNroSolicitud.Text,
                                                                                            "", "", lblSegmentacionSocio.Text, "0", "0", "0", lblTipoProductoSocio.Text,
                                                                                            lblCupoAprobadoSocio.Text, scoreSocio, txtObservacionesAclaratorias.Text, ds,
                                                                                            //---

                                                                                            //--
                                                                                            out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        btnGuardarInfoTecnico.Enabled = false;
                        btnInfoTecnico.Enabled = true;

                        recuperaDatos();
                        OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR INFORME TÉCNICO FINAN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR INFORME TÉCNICO FINAN");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR INFORME TÉCNICO FINAN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR INFORME TÉCNICO FINAN");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR INFORME TÉCNICO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR INFORME TÉCNICO");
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

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {

    }

    #region INGRESOS EGRESOS
    protected void cmdIngresosEgresos_Click(object sender, EventArgs e)
    {
        DataTable dtIngresos = null, dtEgresos = null;
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        if (dtCtas == null || dtCtas.Tables["dtIngresosTC"] == null)
            dtIngresos = CrearTablaTemporalIngresosEgresos();
        else
            dtIngresos = dtCtas.Tables["dtIngresosTC"].Copy();
        if (dtCtas == null || dtCtas.Tables["dtEgresosTC"] == null)
            dtEgresos = CrearTablaTemporalIngresosEgresos();
        else
            dtEgresos = dtCtas.Tables["dtEgresosTC"].Copy();

        dtCtas = new DataSet();
        dtCtas.Tables.Add(dtIngresos);
        dtCtas.Tables[0].TableName = "dtIngresosTC";
        dtCtas.Tables.Add(dtEgresos);
        dtCtas.Tables[1].TableName = "dtEgresosTC";
        Session["dtCtasEITC"] = dtCtas;
        ModalPopupExtender2.Show();
    }

    protected void cmdRefrescar_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        grdIngresos.DataSource = dtCtas.Tables["dtIngresosTC"];
        grdIngresos.DataBind();
        grdEgresos.DataSource = dtCtas.Tables["dtEgresosTC"];
        grdEgresos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtIngresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresosTC"].Rows[i]["valor"].ToString());
        lblTotalIngresos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtEgresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresosTC"].Rows[i]["valor"].ToString());
        lblTotalGastos.Text = dSuma.ToString();

        lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }
    }

    protected void grdIngresos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        int rowNum = int.Parse(e.CommandArgument.ToString());
        dtCtas.Tables["dtIngresosTC"].Rows.RemoveAt(rowNum);
        Session["dtCtasEITC"] = dtCtas;
        grdIngresos.DataSource = dtCtas.Tables["dtIngresosTC"];
        grdIngresos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtIngresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresosTC"].Rows[i]["valor"].ToString());
        lblTotalIngresos.Text = dSuma.ToString();

        lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }
    }

    protected void grdEgresos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        int rowNum = int.Parse(e.CommandArgument.ToString());
        dtCtas.Tables["dtEgresosTC"].Rows.RemoveAt(rowNum);
        Session["dtCtasEITC"] = dtCtas;
        grdEgresos.DataSource = dtCtas.Tables["dtEgresosTC"];
        grdEgresos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtEgresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresosTC"].Rows[i]["valor"].ToString());
        lblTotalGastos.Text = dSuma.ToString();

        lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }
    }
    #endregion

    protected void btnGuardar_Click(object sender, EventArgs e)
    {

        if (lblTipoTransaccion.Text.Equals("MODELO"))
            guardaSolicitudModelo();
        else
            guardaActualizaSolicitud();
    }

    protected void guardaActualizaSolicitud(string enviaBandejaAnalista = "N")
    {
        string sCodigoCliente, sMensajeErrorWebServices, cuenNumeroCuenta = "", outNumeroSolicitud, scoreSocio, mensajeError, etiqueta, estadoSolicitud;
        DataSet ds = new DataSet();

        try
        {
            if (chkSeguroManual.Checked != true)
            {
                OKMessageBox1.ShowMessage("Tiene que aceptar el seguro de desgravamen.");
                return;
            }

            if (!lblTipoTransaccion.Text.Equals("MODELO"))
            {
                if (lblLugarEntrega.Text.Length == 0 || lblDireccion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el lugar de entrega.");
                    return;
                }
            }

            if (lblDireccion.Text.Trim() == "Domicilio Agencia")
            {
                if (lblNomAgencia.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar una de las sucursales.");
                    return;
                }
            }

            for (int i = 0; i < grdDetalleCuentas.Rows.Count; i++)
            {
                if (((RadioButton)grdDetalleCuentas.Rows[i].FindControl("opSelecciona")).Checked)
                {
                    cuenNumeroCuenta = ((Label)grdDetalleCuentas.Rows[i].FindControl("lblCUEN_NUMERO_CUENTA")).Text;
                    break;
                }
            }

            if (cuenNumeroCuenta.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una cuenta.");
                return;
            }

            validaCupo(txtCupoSolicitado.Text, 500, 15000, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                txtCupoSolicitado.Text = "00";
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                return;
            }

            DataTable dt = new DataTable("infofinancieraTC");

            dt.Columns.Add("Pv_CodActNegocio");
            dt.Columns.Add("Pv_Tamano_Negocio");
            dt.Columns.Add("Pn_Codigo_Tipo_Negocio");
            dt.Columns.Add("Pn_Ingresos_Ventas_Contado");
            dt.Columns.Add("Pn_Recuperacion_Ctas_Cobrar");
            dt.Columns.Add("Pn_Compras_Costos_ventas");
            dt.Columns.Add("Pn_Mano_Obra_directa");
            dt.Columns.Add("Pn_Gastos_Empresa");
            dt.Columns.Add("Pn_Deuda_Financiera_Negocio");
            dt.Columns.Add("Pv_Tipo_Nivel");

            for (int i = 0; i < grdNegocio.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["Pv_CodActNegocio"] = ((DropDownList)grdNegocio.Rows[i].FindControl("cmbActividad")).SelectedValue;
                dw["Pv_Tamano_Negocio"] = ((DropDownList)grdNegocio.Rows[i].FindControl("cmbTamano")).SelectedValue;
                dw["Pn_Codigo_Tipo_Negocio"] = ((DropDownList)grdNegocio.Rows[i].FindControl("cmbTipo")).SelectedValue;
                dw["Pn_Ingresos_Ventas_Contado"] = ((TextBox)grdNegocio.Rows[i].FindControl("txtVentas")).Text;
                dw["Pn_Recuperacion_Ctas_Cobrar"] = ((TextBox)grdNegocio.Rows[i].FindControl("txtCtasxCobrar")).Text;
                dw["Pn_Compras_Costos_ventas"] = ((TextBox)grdNegocio.Rows[i].FindControl("txtComprasCost")).Text;
                dw["Pn_Mano_Obra_directa"] = ((TextBox)grdNegocio.Rows[i].FindControl("txtManoObraDirecta")).Text;
                dw["Pn_Gastos_Empresa"] = ((TextBox)grdNegocio.Rows[i].FindControl("txtGastosEmpresa")).Text;
                dw["Pn_Deuda_Financiera_Negocio"] = ((TextBox)grdNegocio.Rows[i].FindControl("txtDeudaEmpresa")).Text;
                dw["Pv_Tipo_Nivel"] = ((DropDownList)grdNegocio.Rows[i].FindControl("cmbActividad1")).SelectedValue;

                dt.Rows.Add(dw);
            }

            ds.Tables.Add(dt);

            DataTable dtI = new DataTable("ingresosTC");

            dtI.Columns.Add("Pv_Cue_Codigo");
            dtI.Columns.Add("Pv_Cue_Descripcion");
            dtI.Columns.Add("Pn_Valor");
            dtI.Columns.Add("Pv_Observacion");

            for (int i = 0; i < grdIngresos.Rows.Count; i++)
            {
                DataRow dw = dtI.NewRow();

                dw["Pv_Cue_Codigo"] = ((Label)grdIngresos.Rows[i].FindControl("lblCodigoGRDING")).Text;
                dw["Pv_Cue_Descripcion"] = ((Label)grdIngresos.Rows[i].FindControl("lblDescripionGRDING")).Text;
                dw["Pn_Valor"] = ((Label)grdIngresos.Rows[i].FindControl("lblValorGRDING")).Text;
                dw["Pv_Observacion"] = ((Label)grdIngresos.Rows[i].FindControl("lblObservacionesGRDING")).Text;

                dtI.Rows.Add(dw);
            }

            ds.Tables.Add(dtI);

            DataTable dtE = new DataTable("egresosTC");

            dtE.Columns.Add("Pv_Cue_Codigo");
            dtE.Columns.Add("Pv_Cue_Descripcion");
            dtE.Columns.Add("Pn_Valor");
            dtE.Columns.Add("Pv_Observacion");

            for (int i = 0; i < grdEgresos.Rows.Count; i++)
            {
                DataRow dw = dtE.NewRow();

                dw["Pv_Cue_Codigo"] = ((Label)grdEgresos.Rows[i].FindControl("lblCodigoGRDEGR")).Text;
                dw["Pv_Cue_Descripcion"] = ((Label)grdEgresos.Rows[i].FindControl("lblDescripionGRDEGR")).Text;
                dw["Pn_Valor"] = ((Label)grdEgresos.Rows[i].FindControl("lblValorGRDEGR")).Text;
                dw["Pv_Observacion"] = ((Label)grdEgresos.Rows[i].FindControl("lblObservacionesGRDEGR")).Text;

                dtE.Rows.Add(dw);
            }

            ds.Tables.Add(dtE);


            DataTable dtA = new DataTable("activosTC");

            dtA.Columns.Add("Pv_Cue_Codigo");
            dtA.Columns.Add("Pv_Cue_Descripcion");
            dtA.Columns.Add("Pn_Valor");
            dtA.Columns.Add("Pv_Observacion");

            for (int i = 0; i < grdActivos.Rows.Count; i++)
            {
                DataRow dw = dtA.NewRow();

                dw["Pv_Cue_Codigo"] = ((Label)grdActivos.Rows[i].FindControl("lblCodigoGRDACT")).Text;
                dw["Pv_Cue_Descripcion"] = ((Label)grdActivos.Rows[i].FindControl("lblDescripionGRDACT")).Text;
                dw["Pn_Valor"] = ((Label)grdActivos.Rows[i].FindControl("lblValorGRDACT")).Text;
                dw["Pv_Observacion"] = ((Label)grdActivos.Rows[i].FindControl("lblObservacionesGRDACT")).Text;

                dtA.Rows.Add(dw);
            }

            ds.Tables.Add(dtA);

            DataTable dtP = new DataTable("pasivosTC");

            dtP.Columns.Add("Pv_Cue_Codigo");
            dtP.Columns.Add("Pv_Cue_Descripcion");
            dtP.Columns.Add("Pn_Valor");
            dtP.Columns.Add("Pv_Observacion");

            for (int i = 0; i < grdPasivos.Rows.Count; i++)
            {
                DataRow dw = dtP.NewRow();

                dw["Pv_Cue_Codigo"] = ((Label)grdPasivos.Rows[i].FindControl("lblCodigoGRDPAS")).Text;
                dw["Pv_Cue_Descripcion"] = ((Label)grdPasivos.Rows[i].FindControl("lblDescripionGRDPAS")).Text;
                dw["Pn_Valor"] = ((Label)grdPasivos.Rows[i].FindControl("lblValorGRDPAS")).Text;
                dw["Pv_Observacion"] = ((Label)grdPasivos.Rows[i].FindControl("lblObservacionesGRDPAS")).Text;

                dtP.Rows.Add(dw);
            }

            ds.Tables.Add(dtP);

            DataTable dtC = new DataTable("5C");
            dtC.Columns.Add("CODIGO_CINCO_CS");
            dtC.Columns.Add("OBSERVACIONES");

            if (txtCaracterObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dtC.NewRow();
                dw["CODIGO_CINCO_CS"] = "01";
                dw["OBSERVACIONES"] = txtCaracterObservacion.Text;

                dtC.Rows.Add(dw);
            }

            if (txtCapacidadGestionObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dtC.NewRow();
                dw["CODIGO_CINCO_CS"] = "02";
                dw["OBSERVACIONES"] = txtCapacidadGestionObservacion.Text;

                dtC.Rows.Add(dw);
            }

            if (txtCapitalObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dtC.NewRow();
                dw["CODIGO_CINCO_CS"] = "03";
                dw["OBSERVACIONES"] = txtCapitalObservacion.Text;

                dtC.Rows.Add(dw);
            }

            if (txtColateralObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dtC.NewRow();
                dw["CODIGO_CINCO_CS"] = "04";
                dw["OBSERVACIONES"] = txtColateralObservacion.Text;

                dtC.Rows.Add(dw);
            }

            if (txtCondicionesObservacion.Text.Trim().Length != 0)
            {
                DataRow dw = dtC.NewRow();
                dw["CODIGO_CINCO_CS"] = "05";
                dw["OBSERVACIONES"] = txtCondicionesObservacion.Text;

                dtC.Rows.Add(dw);
            }

            ds.Tables.Add(dtC);

            if (lblScoreDeudorSocio.Text.Trim().ToUpper() == "SIN SCORE")
                scoreSocio = "0";
            else
                scoreSocio = lblScoreDeudorSocio.Text;

            if (chkGarante.Checked == true)
            {
                if (txtCodigoSocioGar.Text.Length == 0 || txtNombreSocioGar.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar un garante.");
                    return;
                }
            }

            if (cmbEstado.SelectedValue == "D" && enviaBandejaAnalista == "S")
            {
                estadoSolicitud = "R";
            }
            else
                estadoSolicitud = cmbEstado.SelectedValue;

            //log.Info("PV_DIRECCION...:" + lblDireccion.Text);
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardarSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSolicitud.Text.Length == 0 ? "NEW" : txtNroSolicitud.Text, txtNroSocio.Text, txtFecha.Text,
                                                                                                        cmbEstado.SelectedValue == "P" ? ((objUsario)Session["usuarios"]).SCodigoUser : lblCodigoUsuarioEjecutivo.Text,
                                                                                                        cuenNumeroCuenta,
                                                                                                        ddlTipoCobro.SelectedValue, txtCupoSolicitado.Text, txtBin.Text, ddlTipoPago.SelectedValue, ddlNombrePlastico.SelectedItem.ToString(), lblLugarEntrega.Text, lblDireccion.Text,
                                                                                                        chkGarante.Checked == true ? "S" : "N", estadoSolicitud, txtObservacionesAclaratorias.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtEmail.Text, rblSocioVinculado.SelectedValue,
                                                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser, txtTotalEndeudamiento.Text.Length == 0 ? "0" : txtTotalEndeudamiento.Text,
                                                                                                        txtCuotaMensual.Text.Length == 0 ? "0" : txtCuotaMensual.Text, txtObservacionesAclaratorias.Text, txtCodigoSocioGar.Text,

                                                                                                        //--Calificacion Equifax
                                                                                                        "", "", lblSegmentacionSocio.Text,
                                                                                                        "0", "0", "0", lblTipoProductoSocio.Text, lblCupoAprobadoSocio.Text,
                                                                                                        scoreSocio,

                                                                                                        ds,
                                                                                                        //--DATOS WEB SERVICES
                                                                                                        "", "", "", "", out sCodigoCliente, out sMensajeErrorWebServices,
                                                                                                        out outNumeroSolicitud, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    txtNroSolicitud.Text = outNumeroSolicitud;
                    recuperaDatos();
                    if (txtTipoSolicitudAux.Text.Equals("M"))
                    {
                        new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]).ActualizarEstSoli(txtNroSocio.Text, "G", out sPVError, out sError);
                        if (sPVError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR GRABAR ESTADO", "Ocurrio un error al guardar el estado", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage("Ocurrio un error al guardar el estado", "ERROR GRABAR ESTADO");
                                return;
                            }
                        }
                    }
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD: GUARDAR");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void recuperaDatos()
    {
        int aux = 1;
        List<string> nombrePlastico = new List<string>();
        Session["infoDireccionSocio"] = null;
        btnEnvBanAnalista.Enabled = false;

        try
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorManual();", true);
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);

            txtTAprobarModelo.Text = "0";

            pnlImpresiones.Enabled = true;
            btnGuardar.Visible = true;
            txtNroSocio.Text = txtCodigoSocioAux.Text;

            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, txtNroSolicitud.Text, out sError);
            if (sError.Length == 0)
            {
                txtNorIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                rblSocioVinculado.SelectedValue = ds.Tables[0].Rows[0]["VINCULADO"].ToString();
                cmbEstado.SelectedValue = ds.Tables[0].Rows[0]["ESTADO_CRED"].ToString();
                txtFecha.Text = ds.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString();
                txtBin.Text = ds.Tables[0].Rows[0]["BIN"].ToString();
                txtCupoSolicitado.Text = ds.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString();
                ddlTipoPago.SelectedValue = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                ddlTipoCobro.SelectedValue = ds.Tables[0].Rows[0]["TIPO_COBRO"].ToString();
                chkGarante.Checked = ds.Tables[0].Rows[0]["TIENE_GARANTE"].ToString() == "S" ? true : false;
                txtNombreCanal.Text = ds.Tables[0].Rows[0]["CANAL"].ToString();
                txtLatitud.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                txtLongitud.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                lblCodigoUsuarioEjecutivo.Text = ds.Tables[0].Rows[0]["CODIGO_USUARIO_EJECUTIVO"].ToString();

                chkGarante_CheckedChanged(null, null);
                chkGestionTarjeta_CheckedChanged(null, null);
                if (chkGarante.Checked == true)
                {
                    txtCodigoSocioGar.Text = ds.Tables[9].Rows[0]["codigo_socio_gar"].ToString();
                    txtNombreSocioGar.Text = ds.Tables[9].Rows[0]["nombre_garante"].ToString();
                }

                txtObservacionesAclaratorias.Text = ds.Tables[0].Rows[0]["OBSERVACION"].ToString();
                InfoSocio infoDireccion = new InfoSocio();
                infoDireccion.lalitud = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                infoDireccion.longitud = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                infoDireccion.callePrin = ds.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString();
                infoDireccion.calleSecu = ds.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString();
                infoDireccion.numeroCasa = ds.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString();
                infoDireccion.nombresCompletos = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                Session.Add("infoDireccionSocio", infoDireccion);

                DataSet dat = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosSocioSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, out sError);
                if (sError.Length == 0)
                {
                    //---Cuentas de socio
                    grdDetalleCuentas.DataSource = dat.Tables[1];
                    grdDetalleCuentas.DataBind();
                    //---

                    //--Direccion
                    bool flagAllOptions = false;
                    mostrarLugaresEntrega(out flagAllOptions);
                    if (((objUsario)Session["usuarios"]).SCodigoUser == "866" || flagAllOptions)
                    {
                        grdLugarEntrega.DataSource = dat.Tables[6];
                        grdLugarEntrega.DataBind();

                        for (int i = 0; i < grdLugarEntrega.Rows.Count; i++)
                        {
                            for (int j = 0; j < ds.Tables[6].Rows.Count; j++)
                            {
                                if (ds.Tables[6].Rows[j]["LUGAR_ENTREGA"].ToString() == ((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text)
                                {
                                    grdLugarEntrega.Rows[i].BackColor = System.Drawing.Color.Yellow;
                                    lblLugarEntrega.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text;
                                    lblDireccion.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblDireccionGRDLUGENT")).Text;

                                    if (lblLugarEntrega.Text == "AGENCIA")
                                    {
                                        ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue = ds.Tables[6].Rows[0]["DIRECCION"].ToString();
                                        lblNomAgencia.Text = ds.Tables[6].Rows[j]["DIRECCION"].ToString();
                                    }
                                    break;
                                }
                            }
                        }
                        //log.Info("|LUGAR_ENTREGA: " + lblLugarEntrega.Text + "|DIRECCION: " + lblDireccion.Text + "|NOMBRE_AGENCIA: " + lblNomAgencia.Text);
                    }
                    else //--Otros Usuarios, solo se muestra la direccion de entrega de acuerado al seleccionado por el Ejecutivo
                    {
                        grdLugarEntrega.DataSource = dat.Tables[6];
                        grdLugarEntrega.DataBind();
                        for (int i = 0; i < grdLugarEntrega.Rows.Count; i++)
                        {
                            for (int j = 0; j < ds.Tables[6].Rows.Count; j++)
                            {
                                if (ds.Tables[6].Rows[j]["LUGAR_ENTREGA"].ToString() == ((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text)
                                {
                                    grdLugarEntrega.Rows[i].BackColor = System.Drawing.Color.Yellow;
                                    lblLugarEntrega.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text;
                                    lblDireccion.Text = ((Label)grdLugarEntrega.Rows[i].FindControl("lblDireccionGRDLUGENT")).Text;

                                    if (lblLugarEntrega.Text == "AGENCIA")
                                    {
                                        ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue = ds.Tables[6].Rows[0]["DIRECCION"].ToString();
                                        lblNomAgencia.Text = ds.Tables[6].Rows[j]["DIRECCION"].ToString();
                                    }
                                    break;
                                }
                                else
                                {
                                    dat.Tables[6].Rows[i].Delete();
                                }
                            }
                        }

                        grdLugarEntrega.DataBind();
                        if (lblLugarEntrega.Text == "AGENCIA")
                        {
                            ((DropDownList)grdLugarEntrega.Rows[0].FindControl("ddlDireccionSucursal")).SelectedValue = ds.Tables[6].Rows[0]["DIRECCION"].ToString();
                        }
                        //log.Info("|LUGAR_ENTREGA: " + lblLugarEntrega.Text + "|DIRECCION: " + lblDireccion.Text + "|NOMBRE_AGENCIA: " + lblNomAgencia.Text);
                        grdLugarEntrega.Rows[0].BackColor = System.Drawing.Color.Yellow;
                    }

                    //---

                    //--DATOS EQUIFAX
                    lblSegmentacionSocio.Text = dat.Tables[0].Rows[0]["segmentacion_modelo"].ToString();
                    lblScoreDeudorSocio.Text = dat.Tables[0].Rows[0]["score_equifax"].ToString();
                    lblTipoProductoSocio.Text = dat.Tables[0].Rows[0]["tipo_producto"].ToString();
                    lblCupoAprobadoSocio.Text = dat.Tables[0].Rows[0]["cupo_asignado"].ToString();
                    //--FIN DATOS EQUIFAX
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR: DATOS CUENTAS");
                    return;
                }

                //--INFORME TECNICO
                //--DATOS EQUIFAX
                if (cmbEstado.SelectedValue != "P")
                {
                    if (ds.Tables[8].Rows.Count != 0)
                    {
                        lblSegmentacionSocio.Text = ds.Tables[8].Rows[0]["segmentacion"].ToString();
                        lblScoreDeudorSocio.Text = ds.Tables[8].Rows[0]["score_deudor"].ToString();
                        lblTipoProductoSocio.Text = ds.Tables[8].Rows[0]["modelo_tarjeta"].ToString();
                        lblCupoAprobadoSocio.Text = ds.Tables[8].Rows[0]["cupo_sugerido"].ToString();
                    }
                }
                //--FIN DATOS EQUIFAX

                for (int i = 0; i < grdDetalleCuentas.Rows.Count; i++)
                {
                    if (ds.Tables[1].Rows[0]["CUEN_NUMERO_CUENTA"].ToString() == ((Label)grdDetalleCuentas.Rows[i].FindControl("lblCUEN_NUMERO_CUENTA")).Text)
                    {
                        grdDetalleCuentas.Rows[i].BackColor = System.Drawing.Color.Yellow;
                        ((RadioButton)grdDetalleCuentas.Rows[i].FindControl("opSelecciona")).Checked = true;
                        break;
                    }
                }

                char[] delimiterChars = { ' ' };
                string[] words = txtNombreSocio.Text.Split(delimiterChars);

                //nombrePlastico = combinacionesNombres(20, words[2].Replace("Ñ", "N"), words[3].Replace("Ñ", "N"), words[0].Replace("Ñ", "N"), words[1].Replace("Ñ", "N"));
                nombrePlastico = combinacionesNombres(20, dat.Tables[0].Rows[0]["primer_nombre"].ToString().Trim().Replace("Ñ", "N"), dat.Tables[0].Rows[0]["segundo_nombre"].ToString().Trim().Replace("Ñ", "N"), dat.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim().Replace("Ñ", "N"), dat.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim().Replace("Ñ", "N"), dat.Tables[0].Rows[0]["solo_nombres"].ToString());

                DataTable dtCom = new DataTable("COMBINACIONES");
                dtCom.Columns.Add("CODIGO");
                dtCom.Columns.Add("NOMBRE");

                for (int i = 0; i < nombrePlastico.Count; i++)
                {
                    DataRow dw = dtCom.NewRow();
                    dw["CODIGO"] = nombrePlastico[i];
                    dw["NOMBRE"] = nombrePlastico[i];

                    dtCom.Rows.Add(dw);
                    aux++;
                }

                ddlNombrePlastico.DataValueField = "CODIGO";
                ddlNombrePlastico.DataTextField = "NOMBRE";

                ddlNombrePlastico.DataSource = dtCom;
                ddlNombrePlastico.DataBind();

                try
                {
                    ddlNombrePlastico.SelectedValue = ds.Tables[0].Rows[0]["NOMBRE_PLASTICO"].ToString();
                }
                catch (Exception ex)
                { }

                //--ACTIVA O DESACTIVA VER COMENTARIOS GESTIÓN TC
                DataSet infoGestionTC = null;
                getComentariosGestionTC(out infoGestionTC);
                if (infoGestionTC.Tables[0].Rows.Count == 0)
                {
                    btnVerComentariosGestionTC.Enabled = false;
                }
                else
                {
                    btnVerComentariosGestionTC.Enabled = true;
                }

                //--DATOS FLUJO DE CAJA
                DataTable dtIngresos = null, dtEgresos = null;
                DataSet dtCtas = null;
                dtIngresos = CrearTablaTemporalIngresosEgresos();
                dtEgresos = CrearTablaTemporalIngresosEgresos();
                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    dtIngresos.Rows.Add(ds.Tables[2].Rows[i]["codigo"].ToString(), ds.Tables[2].Rows[i]["descripcion"].ToString(), ds.Tables[2].Rows[i]["valor"].ToString(), ds.Tables[2].Rows[i]["observacion"].ToString());
                }

                for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                {
                    dtEgresos.Rows.Add(ds.Tables[3].Rows[i]["codigo"].ToString(), ds.Tables[3].Rows[i]["descripcion"].ToString(), ds.Tables[3].Rows[i]["valor"].ToString(), ds.Tables[3].Rows[i]["observacion"].ToString());
                }

                dtCtas = new DataSet();
                dtCtas.Tables.Add(dtIngresos);
                dtCtas.Tables[0].TableName = "dtIngresosTC";
                dtCtas.Tables.Add(dtEgresos);
                dtCtas.Tables[1].TableName = "dtEgresosTC";
                Session["dtCtasEITC"] = dtCtas;

                grdIngresos.DataSource = dtCtas.Tables[0];
                grdIngresos.DataBind();
                grdEgresos.DataSource = dtCtas.Tables[1];
                grdEgresos.DataBind();


                cmdRefrescar_Click(null, null);

                DataTable dtActivos = null, dtPasivos = null;
                dtActivos = CrearTablaTemporalIngresosEgresos();
                dtPasivos = CrearTablaTemporalIngresosEgresos();
                for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                {
                    dtActivos.Rows.Add(ds.Tables[4].Rows[i]["cue_codigo"].ToString(), ds.Tables[4].Rows[i]["descripcion"].ToString(), ds.Tables[4].Rows[i]["valor"].ToString(), ds.Tables[4].Rows[i]["observacion"].ToString());
                }

                for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                {
                    dtPasivos.Rows.Add(ds.Tables[5].Rows[i]["cue_codigo"].ToString(), ds.Tables[5].Rows[i]["descripcion"].ToString(), ds.Tables[5].Rows[i]["valor"].ToString(), ds.Tables[5].Rows[i]["observacion"].ToString());
                }


                dtCtas = new DataSet();
                dtCtas.Tables.Add(dtActivos);
                dtCtas.Tables[0].TableName = "dtActivosTC";
                dtCtas.Tables.Add(dtPasivos);
                dtCtas.Tables[1].TableName = "dtPasivosTC";
                Session["dtCtasTC"] = dtCtas;

                grdActivos.DataSource = dtCtas.Tables[0];
                grdActivos.DataBind();
                grdPasivos.DataSource = dtCtas.Tables[1];
                grdPasivos.DataBind();
                cmdRefrescarInfFinanciera_Click(null, null);

                for (int i = 0; i < ds.Tables[7].Rows.Count; i++)
                {
                    if (ds.Tables[7].Rows[i]["CODIGO_CINCO_CS"].ToString() == "01")
                        txtCaracterObservacion.Text = ds.Tables[7].Rows[i]["OBSERVACIONES"].ToString();

                    if (ds.Tables[7].Rows[i]["CODIGO_CINCO_CS"].ToString() == "02")
                        txtCapacidadGestionObservacion.Text = ds.Tables[7].Rows[i]["OBSERVACIONES"].ToString();


                    if (ds.Tables[7].Rows[i]["CODIGO_CINCO_CS"].ToString() == "03")
                        txtCapitalObservacion.Text = ds.Tables[7].Rows[i]["OBSERVACIONES"].ToString();

                    if (ds.Tables[7].Rows[i]["CODIGO_CINCO_CS"].ToString() == "04")
                        txtColateralObservacion.Text = ds.Tables[7].Rows[i]["OBSERVACIONES"].ToString();

                    if (ds.Tables[7].Rows[i]["CODIGO_CINCO_CS"].ToString() == "05")
                        txtCondicionesObservacion.Text = ds.Tables[7].Rows[i]["OBSERVACIONES"].ToString();
                }

                btnGuardar.Enabled = true;

                divNegarSolicitud.Visible = false;
                pnlInfoTec.Enabled = true;
                if (cmbEstado.SelectedValue == "P")
                {
                    btnGuardarInfoTecnico.Enabled = true;

                    if (((objUsario)Session["usuarios"]).SCodigoRol == "COOR_SE" || ((objUsario)Session["usuarios"]).SCodigoRol == "DIR-SE" ||
                        ((objUsario)Session["usuarios"]).SCodigoRol == "EJE_SER_EL" || ((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENTANILLA" ||
                        ((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN")
                    {
                        divNegarSolicitud.Visible = true;
                    }
                }
                //Se habilita boton Guardar en Informe tecnico
                else if (cmbEstado.SelectedValue == "P" || cmbEstado.SelectedValue == "R" || cmbEstado.SelectedValue == "D")
                {

                    if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENTANILLA" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN")

                    {
                        btnGuardarInfoTecnico.Enabled = true;
                    }
                }

                else
                    btnGuardarInfoTecnico.Enabled = false;

                if (cmbEstado.SelectedValue == "T" || cmbEstado.SelectedValue == "A" || cmbEstado.SelectedValue == "R" || cmbEstado.SelectedValue == "E")
                    btnInfoTecnico.Enabled = true;

                pnlImpresiones.Enabled = true;

                if (cmbEstado.SelectedValue == "E")//cmbEstado.SelectedValue == "A" || 
                {
                    btnImpContrato.Enabled = true;
                    btnGuardar.Enabled = false;
                }
                else
                {
                    btnImpContrato.Enabled = false;
                    btnGuardar.Enabled = true;
                }

                if (cmbEstado.SelectedValue == "D")
                {
                    OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0]["observaciones_solicitud"].ToString(), "MENSAJE DEVOLUCIÓN");

                    //Boton Enviar Bandeja Analista de TC
                    if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN" || ((objUsario)Session["usuarios"]).SCodigoUser == "866")
                    {
                        btnEnvBanAnalista.Enabled = true;
                    }
                    else
                    {
                        btnEnvBanAnalista.Enabled = false;
                    }
                    //return;
                }

                if (cmbEstado.SelectedValue == "N")
                {
                    btnGuardar.Visible = false;
                    pnlImpresiones.Enabled = false;
                }

                if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN")
                {
                    if (((objUsario)Session["usuarios"]).SCodigoUser == "585")
                        btnGuardar.Enabled = true;
                    else
                        btnGuardar.Enabled = false;
                }

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVA PASOS", "activaPasos('" + cmbEstado.SelectedValue + " E');", true);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO RECUPERAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO RECUPERAR");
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
            //OKMessageBox1.ShowMessage("" + ex);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: RECUPERAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: RECUPERAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnVerMapa_Click(object sender, EventArgs e)
    {
        InfoSocio infoSocio = (InfoSocio)Session["infoDireccionSocio"];
        Iframe6.Attributes.Add("src", "~/mapadelsocio.aspx?lat=" + infoSocio.lalitud +
                                                "&lng=" + infoSocio.longitud +
                                                "&nombre=" + infoSocio.nombresCompletos + "&sDireccionPri=" + infoSocio.callePrin +
                                                "&sDireccionSeg=" + infoSocio.calleSecu + "&sNumCasa=" + infoSocio.numeroCasa);
        ModalPopupExtender5.OnOkScript = "NewExpanseOkm()";
        ModalPopupExtender5.OnCancelScript = "Cancelarm()";
        ModalPopupExtender5.Show();
    }


    #region LUGAR DE ENTREGA - CARGA SUCURSALES
    protected void grdLugarEntrega_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblLugarEntregaGRDLUGENT")).Text == "AGENCIA")
            {
                ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Enabled = true;
                if (((objUsario)Session["usuarios"]).SCodigoUser == "866")
                    ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Enabled = true;
                else
                    ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Enabled = false;

                ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Visible = true;
                ((Label)e.Row.FindControl("lblDireccionGRDLUGENT")).Visible = false;

                DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDireccionSucursal");
                        DropDownList1.DataSource = dt.Tables[0];
                        DropDownList1.DataTextField = "descripcion";
                        DropDownList1.DataValueField = "descripcion";
                        //DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCriterioAutorizacion")).Text;
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA AUTORIZA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA AUTORIZA");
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
                ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Visible = false;
                ((Label)e.Row.FindControl("lblDireccionGRDLUGENT")).Visible = true;
            }
        }
    }

    protected void ddlDireccionSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdLugarEntrega.Rows.Count; i++)
            {
                if (((Label)grdLugarEntrega.Rows[i].FindControl("lblLugarEntregaGRDLUGENT")).Text == "AGENCIA")
                {
                    lblDireccion.Text = ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR SUCURSAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR SUCURSAL");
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

    protected void btnBuscarSolicitud_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ELIMINARCOOKIE", "EliminarCookie();", true);

        Session["dtCtasTC"] = null;
        Session["dtCtasEITC"] = null;

        lblTipoTransaccion.Text = "";

        chkGestionTarjeta.Checked = false;
        ModalPopupExtender4.Show();
    }

    protected void btnRecueperaDatosSoli_Click(object sender, EventArgs e)
    {
        if (txtTipoSolicitudAux.Text.Equals("M") && txtNroSolicitud.Text.Length != 0)
            recuperaDatosModelo();
        else
        {
            if (txtNroSolicitud.Text.Length != 0)
                recuperaDatos();
        }

    }

    protected void btnRecueperaDatosSoliM_Click(object sender, EventArgs e)
    {

        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMENSAJE", "mostrarMensaje();", true);
        BuscarSocio();
        //OKMessageBox1.ShowMessage("CONSULTA EQUIFAX REALIZADA");
        // ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Nro. De cuenta no válido." + "');", true);
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ELIMINARCOOKIE", "EliminarCookie();", true);

        Session["dtCtasTC"] = null;
        Session["dtCtasEITC"] = null;
        Response.Redirect("TCSolicitud.aspx");
    }

    #region INFORMACION FINANCIERA
    protected void cmdGenerarInformacion_Click(object sender, EventArgs e)
    {
        DataTable dtActivos = null, dtPasivos = null;
        DataSet dtCtas = (DataSet)Session["dtCtasTC"];
        if (dtCtas == null || dtCtas.Tables["dtActivosTC"] == null)
            dtActivos = CrearTablaTemporalIngresosEgresos();
        else
            dtActivos = dtCtas.Tables["dtActivosTC"].Copy();
        if (dtCtas == null || dtCtas.Tables["dtPasivosTC"] == null)
            dtPasivos = CrearTablaTemporalIngresosEgresos();
        else
            dtPasivos = dtCtas.Tables["dtPasivosTC"].Copy();

        dtCtas = new DataSet();
        dtCtas.Tables.Add(dtActivos);
        dtCtas.Tables[0].TableName = "dtActivosTC";
        dtCtas.Tables.Add(dtPasivos);
        dtCtas.Tables[1].TableName = "dtPasivosTC";
        Session["dtCtasTC"] = dtCtas;
        ModalPopupExtender3.Show();
    }

    protected void cmdRefrescarInfFinanciera_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasTC"];
        grdActivos.DataSource = dtCtas.Tables["dtActivosTC"];
        grdActivos.DataBind();
        grdPasivos.DataSource = dtCtas.Tables["dtPasivosTC"];
        grdPasivos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtActivosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivosTC"].Rows[i]["valor"].ToString());
        lblTotalActivos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtPasivosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivosTC"].Rows[i]["valor"].ToString());
        lblTotalPasivos.Text = dSuma.ToString();

        lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();

    }
    #endregion

    protected void grdActivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            DataSet dtCtas = (DataSet)Session["dtCtasTC"];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtCtas.Tables["dtActivosTC"].Rows.RemoveAt(rowNum);
            Session["dtCtasTC"] = dtCtas;
            dtCtas = (DataSet)Session["dtCtasTC"];
            grdActivos.DataSource = dtCtas.Tables["dtActivosTC"];
            grdActivos.DataBind();

            decimal dSuma = 0;
            for (int i = 0; i < dtCtas.Tables["dtActivosTC"].Rows.Count; i++)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivosTC"].Rows[i]["valor"].ToString());
            lblTotalActivos.Text = dSuma.ToString();

            lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();

        }
    }

    protected void grdPasivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            DataSet dtCtas = (DataSet)Session["dtCtasTC"];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dtCtas.Tables["dtPasivosTC"].Rows.RemoveAt(rowNum);
            Session["dtCtasTC"] = dtCtas;
            dtCtas = (DataSet)Session["dtCtasTC"];
            grdPasivos.DataSource = dtCtas.Tables["dtPasivosTC"];
            grdPasivos.DataBind();
            decimal dSuma = 0;
            for (int i = 0; i < dtCtas.Tables["dtPasivosTC"].Rows.Count; i++)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivosTC"].Rows[i]["valor"].ToString());
            lblTotalPasivos.Text = dSuma.ToString();

            lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();
        }
    }

    #region GUARDAR TRAMAS
    private void GuardarTramasEntrada(string sIdentificaccion, string sMetodoCadena, string sCadena, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTramaEntrada(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sIdentificaccion, sMetodoCadena, sCadena, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS ENTRADA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS ENTRADA";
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

            sEtiqueta = "GIARDAR TRAMAS ENTRADA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarTramasSalida(string sIdentificaccion, string sMetodoCadena, string sCadena, string sMensajeErrorTrama, string codigoSocio, string codigoClienteCaptec, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTramaSalida(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sIdentificaccion, sMetodoCadena, sCadena, sMensajeErrorTrama, codigoSocio, codigoClienteCaptec, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS SALIDA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS SALIDA";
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

            sEtiqueta = "GIARDAR TRAMAS SALIDA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    #region IMPRESIONES
    protected void btnImpresionSolicitud_Click(object sender, EventArgs e)
    {
        string sLugarnacimiento = "", sLugarnacimientoGar = "", sProfesion = "", sProfesionGar = "", sTipoPersona = "",
            sTipoIdentificacion = "", sTipoIdentificacionGar = "", sEstadoCivil = "", sGenero = "", sEstadoCivilGar = "", sGeneroGar = "";
        DataSet dt = null, dtGar = null, dtn = null, dtnGar = null, dtj, dti, dtiGar = null, dtc = null, dtb = null, dtgen = null, dtFluFin = null, dtfirmas = null;
        DataSet dtipcGar = null, dtfirmanteGar = null;

        try
        {

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolIngTarjetaCred_" + sIP + "_" + txtNroSolicitud.Text + ".pdf";
            //string fic = @"c:\temp\SolIngTarjetaCred_" + txtNroSolicitud.Text + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new Document(PageSize.A4, 15f, 15f, 80f, 185f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter pdfWriter = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            pdfWriter.PageEvent = new HeaderFooterSolicitud();
            Doc.Open();
            try
            {
                //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letravaItalic = FontFactory.GetFont(FontFactory.TIMES, 10, Font.ITALIC);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letraTitulos1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);


                PdfPTable tTitulo = new PdfPTable(1);
                tTitulo.WidthPercentage = 100;
                tTitulo.TotalWidth = page.Width;
                //tTitulo.LockedWidth = true;
                tTitulo.HorizontalAlignment = 0;
                float[] widthstTitulo = new float[] { .6f };
                tTitulo.SetWidths(widthstTitulo);
                tTitulo.SpacingBefore = .10f;

                PdfPTable tcab0 = new PdfPTable(2);
                tcab0.WidthPercentage = 100;
                tcab0.TotalWidth = page.Width;
                tcab0.LockedWidth = true;
                tcab0.HorizontalAlignment = 0;
                float[] widthstcab0 = new float[] { .5f, .1f };
                tcab0.SetWidths(widthstcab0);

                PdfPTable tcab1 = new PdfPTable(2);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width;
                tcab1.LockedWidth = true;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .5f, .1f };
                tcab1.SetWidths(widthstcab1);


                PdfPTable tcab2 = new PdfPTable(2);
                tcab2.WidthPercentage = 100;
                tcab2.TotalWidth = page.Width;
                tcab2.HorizontalAlignment = 0;
                tcab2.LockedWidth = true;
                float[] widthstcab2 = new float[] { .5f, .1f };
                tcab2.SetWidths(widthstcab2);


                PdfPTable tcab3 = new PdfPTable(2);
                tcab3.WidthPercentage = 100;
                tcab3.TotalWidth = page.Width;
                tcab3.HorizontalAlignment = 0;
                tcab3.LockedWidth = true;
                float[] widthstcab3 = new float[] { .5f, .1f };
                tcab3.SetWidths(widthstcab3);

                PdfPTable tcab4 = new PdfPTable(2);
                tcab4.WidthPercentage = 100;
                tcab4.TotalWidth = page.Width;
                tcab4.HorizontalAlignment = 0;
                tcab4.LockedWidth = true;
                float[] widthstcab4 = new float[] { .5f, .1f };
                tcab4.SetWidths(widthstcab4);

                PdfPTable tcab5 = new PdfPTable(2);
                tcab5.WidthPercentage = 100;
                tcab5.TotalWidth = page.Width;
                tcab5.HorizontalAlignment = 0;
                tcab5.LockedWidth = true;
                float[] widthstcab5 = new float[] { .5f, .1f };
                tcab5.SetWidths(widthstcab5);

                PdfPTable tcab6 = new PdfPTable(2);
                tcab6.WidthPercentage = 100;
                tcab6.TotalWidth = page.Width;
                tcab6.HorizontalAlignment = 0;
                tcab6.LockedWidth = true;
                float[] widthstcab6 = new float[] { .5f, .1f };
                tcab6.SetWidths(widthstcab6);

                PdfPTable tcab7 = new PdfPTable(2);
                tcab7.WidthPercentage = 100;
                tcab7.TotalWidth = page.Width;
                tcab7.HorizontalAlignment = 0;
                tcab7.LockedWidth = true;
                float[] widthstcab7 = new float[] { .5f, .1f };
                tcab7.SetWidths(widthstcab7);

                PdfPTable tcab8 = new PdfPTable(2);
                tcab8.WidthPercentage = 100;
                tcab8.TotalWidth = page.Width;
                tcab8.HorizontalAlignment = 0;
                tcab8.LockedWidth = true;
                float[] widthstcab8 = new float[] { .5f, .1f };
                tcab8.SetWidths(widthstcab8);

                PdfPTable tcab9 = new PdfPTable(2);
                tcab9.WidthPercentage = 100;
                tcab9.TotalWidth = page.Width;
                tcab9.HorizontalAlignment = 0;
                tcab9.LockedWidth = true;
                float[] widthstcab9 = new float[] { .5f, .1f };
                tcab9.SetWidths(widthstcab9);

                PdfPTable tcab10 = new PdfPTable(2);
                tcab10.WidthPercentage = 100;
                tcab10.TotalWidth = page.Width;
                tcab10.HorizontalAlignment = 0;
                tcab10.LockedWidth = true;
                float[] widthstcab10 = new float[] { .5f, .1f };
                tcab10.SetWidths(widthstcab10);

                PdfPTable tcab11 = new PdfPTable(2);
                tcab11.WidthPercentage = 100;
                tcab11.TotalWidth = page.Width;
                tcab11.HorizontalAlignment = 0;
                tcab11.LockedWidth = true;
                float[] widthstcab11 = new float[] { .5f, .1f };
                tcab11.SetWidths(widthstcab11);

                PdfPTable tcab12 = new PdfPTable(2);
                tcab12.WidthPercentage = 100;
                tcab12.TotalWidth = page.Width;
                tcab12.HorizontalAlignment = 0;
                tcab12.LockedWidth = true;
                float[] widthstcab12 = new float[] { .5f, .1f };
                tcab12.SetWidths(widthstcab12);

                PdfPTable tcab13 = new PdfPTable(2);
                tcab13.WidthPercentage = 100;
                tcab13.TotalWidth = page.Width;
                tcab13.HorizontalAlignment = 0;
                tcab13.LockedWidth = true;
                float[] widthstcab13 = new float[] { .5f, .1f };
                tcab13.SetWidths(widthstcab13);

                PdfPTable tcab14 = new PdfPTable(2);
                tcab14.WidthPercentage = 100;
                tcab14.TotalWidth = page.Width - 90;
                tcab14.HorizontalAlignment = 0;
                tcab14.LockedWidth = true;
                float[] widthstcab14 = new float[] { .5f, .1f };
                tcab14.SetWidths(widthstcab14);

                PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng.TotalWidth = page.Width;                 //Le damos el tamaño de la tabla
                                                                 // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng.HorizontalAlignment = 0;
                float[] widthstsolIng = new float[] { .1f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

                PdfPTable tsolIng0 = new PdfPTable(3);
                tsolIng0.WidthPercentage = 100;
                tsolIng0.TotalWidth = page.Width;
                tsolIng0.HorizontalAlignment = 0;
                float[] widthstsolIng0 = new float[] { .3f, .4f, .3f };
                tsolIng0.SetWidths(widthstsolIng0);
                //tsolIng1.SpacingBefore = 10f;

                PdfPTable tsolIng1 = new PdfPTable(3);
                tsolIng1.WidthPercentage = 100;
                tsolIng1.TotalWidth = page.Width;
                tsolIng1.HorizontalAlignment = 0;
                float[] widthstsolIng1 = new float[] { .3f, .4f, .3f };
                tsolIng1.SetWidths(widthstsolIng1);
                //tsolIng1.SpacingBefore = 10f;

                PdfPTable tsolIng2 = new PdfPTable(2);
                tsolIng2.WidthPercentage = 100;
                tsolIng2.TotalWidth = page.Width;
                tsolIng2.HorizontalAlignment = 0;
                float[] widthstsolIng2 = new float[] { .3f, .5f };
                tsolIng2.SetWidths(widthstsolIng2);
                tsolIng2.SpacingAfter = 10f;

                PdfPTable tsolIng3 = new PdfPTable(3);
                tsolIng3.WidthPercentage = 100;
                tsolIng3.TotalWidth = page.Width;
                tsolIng3.HorizontalAlignment = 0;
                float[] widthstsolIng3 = new float[] { .3f, .4f, .3f };
                tsolIng3.SetWidths(widthstsolIng3);

                PdfPTable tsolIng4 = new PdfPTable(2);
                tsolIng4.WidthPercentage = 100;
                tsolIng4.TotalWidth = page.Width;
                tsolIng4.HorizontalAlignment = 0;
                float[] widthstsolIng4 = new float[] { .3f, .5f };
                tsolIng4.SetWidths(widthstsolIng4);

                PdfPTable tsolIng5a = new PdfPTable(2);
                tsolIng5a.WidthPercentage = 100;
                tsolIng5a.TotalWidth = page.Width;
                tsolIng5a.HorizontalAlignment = 0;
                float[] widthstsolIng5a = new float[] { .3f, .5f };
                tsolIng5a.SetWidths(widthstsolIng5a);

                PdfPTable tsolIng5b = new PdfPTable(3);
                tsolIng5b.WidthPercentage = 100;
                tsolIng5b.TotalWidth = page.Width;
                tsolIng5b.HorizontalAlignment = 0;
                float[] widthstsolIng5b = new float[] { .3f, .4f, .3f };
                tsolIng5b.SetWidths(widthstsolIng5b);

                PdfPTable tsolIng5c = new PdfPTable(2);
                tsolIng5c.WidthPercentage = 100;
                tsolIng5c.TotalWidth = page.Width;
                tsolIng5c.HorizontalAlignment = 0;
                float[] widthstsolIng5c = new float[] { .3f, .5f };
                tsolIng5c.SetWidths(widthstsolIng5c);

                PdfPTable tsolIng5d = new PdfPTable(2);
                tsolIng5d.WidthPercentage = 100;
                tsolIng5d.TotalWidth = page.Width;
                tsolIng5d.HorizontalAlignment = 0;
                float[] widthstsolIng5d = new float[] { .3f, .5f };
                tsolIng5d.SetWidths(widthstsolIng5d);

                PdfPTable tsolIng5e = new PdfPTable(2);
                tsolIng5e.WidthPercentage = 100;
                tsolIng5e.TotalWidth = page.Width;
                tsolIng5e.HorizontalAlignment = 0;
                float[] widthstsolIng5e = new float[] { .3f, .5f };
                tsolIng5e.SetWidths(widthstsolIng5e);

                PdfPTable tsolIng5f = new PdfPTable(2);
                tsolIng5f.WidthPercentage = 100;
                tsolIng5f.TotalWidth = page.Width;
                tsolIng5f.HorizontalAlignment = 0;
                float[] widthstsolIng5f = new float[] { .3f, .5f };
                tsolIng5f.SetWidths(widthstsolIng5f);

                PdfPTable tsolIng5g = new PdfPTable(2);
                tsolIng5g.WidthPercentage = 100;
                tsolIng5g.TotalWidth = page.Width;
                tsolIng5g.HorizontalAlignment = 0;
                float[] widthstsolIng5g = new float[] { .3f, .5f };
                tsolIng5g.SetWidths(widthstsolIng5g);

                PdfPTable tsolIng5h = new PdfPTable(2);
                tsolIng5h.WidthPercentage = 100;
                tsolIng5h.TotalWidth = page.Width;
                tsolIng5h.HorizontalAlignment = 0;
                float[] widthstsolIng5h = new float[] { .3f, .5f };
                tsolIng5h.SetWidths(widthstsolIng5h);

                PdfPTable tsolIng5i = new PdfPTable(2);
                tsolIng5i.WidthPercentage = 100;
                tsolIng5i.TotalWidth = page.Width;
                tsolIng5i.HorizontalAlignment = 0;
                float[] widthstsolIng5i = new float[] { .5f, .5f };
                tsolIng5i.SetWidths(widthstsolIng5i);

                PdfPTable tsolIng5j = new PdfPTable(2);
                tsolIng5j.WidthPercentage = 100;
                tsolIng5j.TotalWidth = page.Width;
                tsolIng5j.HorizontalAlignment = 0;
                float[] widthstsolIng5j = new float[] { .3f, .5f };
                tsolIng5j.SetWidths(widthstsolIng5j);

                PdfPTable tsolIng5 = new PdfPTable(6);
                tsolIng5.WidthPercentage = 100;
                tsolIng5.HorizontalAlignment = 0;
                float[] widthstsolIng5 = new float[] { .04f, .04f, .03f, .03f, .03f, .02f };
                tsolIng5.SetWidths(widthstsolIng5);

                PdfPTable tsolIng6 = new PdfPTable(6);
                tsolIng6.WidthPercentage = 100;
                tsolIng6.HorizontalAlignment = 0;
                float[] widthstsolIng6 = new float[] { .04f, .04f, .03f, .03f, .03f, .02f };
                tsolIng6.SetWidths(widthstsolIng6);

                PdfPTable tbenefi = new PdfPTable(3);
                tbenefi.WidthPercentage = 100;
                tbenefi.HorizontalAlignment = 0;
                float[] widthstbenefi = new float[] { .04f, .04f, .03f };
                tbenefi.SetWidths(widthstbenefi);



                ////---------------Tablas Flujo de Informacion Socios----------------////

                PdfPTable tfinf = new PdfPTable(2);
                tfinf.WidthPercentage = 20;
                tfinf.HorizontalAlignment = 0;
                float[] widths = new float[] { .3f, .3f };
                tfinf.SetWidths(widths);
                //tfinf.SpacingBefore = 20f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tfinf1 = new PdfPTable(2);
                tfinf1.WidthPercentage = 20;
                tfinf1.HorizontalAlignment = 1;
                float[] widths1 = new float[] { .3f, .3f };
                tfinf1.SetWidths(widths1);

                PdfPTable tfinf2 = new PdfPTable(2);
                tfinf2.WidthPercentage = 100;
                tfinf2.TotalWidth = page.Width - 20;
                tfinf2.HorizontalAlignment = 0;
                float[] widths2 = new float[] { .3f, .3f };
                tfinf2.SetWidths(widths2);

                PdfPTable tfinf3 = new PdfPTable(2);
                tfinf3.WidthPercentage = 100;
                tfinf3.TotalWidth = page.Width - 20;
                //tfinf3.LockedWidth = true;
                tfinf3.HorizontalAlignment = 1;
                float[] widths3 = new float[] { .3f, .3f };
                tfinf3.SetWidths(widths3);

                PdfPTable tfinf4 = new PdfPTable(1);
                tfinf4.WidthPercentage = 100;
                tfinf4.TotalWidth = page.Width - 330;
                //tfinf3.LockedWidth = true;
                tfinf4.HorizontalAlignment = 1;
                float[] widths4 = new float[] { .2f };
                tfinf4.SetWidths(widths4);
                tfinf4.SpacingAfter = 20f;


                PdfPTable tfinf4a = new PdfPTable(1);
                tfinf4a.WidthPercentage = 100;
                tfinf4a.TotalWidth = page.Width - 330;
                //tfinf3.LockedWidth = true;
                tfinf4a.HorizontalAlignment = 1;
                float[] widths4a = new float[] { .2f };
                tfinf4a.SetWidths(widths4a);
                tfinf4a.SpacingAfter = 20f;

                PdfPTable tfinf6 = new PdfPTable(4);
                tfinf6.WidthPercentage = 100;
                tfinf6.TotalWidth = page.Width;
                tfinf6.HorizontalAlignment = 0;
                float[] widths6 = new float[] { .3f, .3f, .3f, .3f };
                tfinf6.SetWidths(widths6);
                //tfinf6.SpacingAfter = 20f;


                PdfPTable tfinf7 = new PdfPTable(4);
                tfinf7.WidthPercentage = 100;
                tfinf7.TotalWidth = page.Width;
                tfinf7.HorizontalAlignment = 0;
                float[] widths7 = new float[] { .3f, .3f, .3f, .3f };
                tfinf7.SetWidths(widths7);
                //tfinf7.SpacingBefore = 40f;
                //tfinf7.SpacingAfter = 20f;


                PdfPTable tfinf8 = new PdfPTable(2);
                tfinf8.WidthPercentage = 100;
                tfinf8.TotalWidth = page.Width - 90;
                tfinf8.HorizontalAlignment = 2;
                float[] widths8 = new float[] { .3f, .3f };
                tfinf8.SetWidths(widths8);
                tfinf8.SpacingAfter = 20f;

                PdfPTable tfinf9 = new PdfPTable(2);
                tfinf9.WidthPercentage = 100;
                tfinf9.TotalWidth = page.Width - 90;
                tfinf9.HorizontalAlignment = 2;
                float[] widths9 = new float[] { .3f, .3f };
                tfinf9.SetWidths(widths9);
                tfinf9.SpacingAfter = 20f;


                /////PARA IMAGEN---
                PdfPTable tTitCuadro = new PdfPTable(2);
                tTitCuadro.WidthPercentage = 100;
                tTitCuadro.TotalWidth = page.Width - 90;
                tTitCuadro.HorizontalAlignment = 0;
                float[] widthsTitCuadro = new float[] { .1f, .1f };
                tTitCuadro.SetWidths(widthsTitCuadro);

                PdfPTable tTit1 = new PdfPTable(1);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .2f };
                tTit1.SetWidths(widthsTit1);

                ////----------------------------------------------------------------////

                string sError = "";
                string Mensaje;

                DataSet dtSo = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(txtNroSocio.Text, objUse.SCodigoEmp, out Mensaje, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO RECUPERAR");
                    return;
                }

                dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtNroSocio.Text, objUse.SCodigoEmp, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR DATOS GENERALES");
                    return;
                }

                dtn = (new clsInformacion(objGen)).p_bsolingre_natural(txtNroSocio.Text, objUse.SCodigoEmp, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO NATURAL");
                    return;
                }

                dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtNroSocio.Text, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO JURIDICO");
                    return;
                }

                dti = (new clsInformacion(objGen)).p_obtiene_ref_personales(txtNroSocio.Text, objUse.SCodigoEmp, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR REFERENCIAS PERSONALES");
                    return;
                }

                dtc = (new clsInformacion(objGen)).p_obtiene_ref_comerciales(txtNroSocio.Text, objUse.SCodigoEmp, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR REFERENCIAS COMERCIALES");
                    return;
                }

                dtb = (new clsInformacion(objGen)).p_obtiene_ref_bancarias(txtNroSocio.Text, objUse.SCodigoEmp, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR REFERENCIAS BANCARIAS");
                    return;
                }

                dtgen = (new clsInformacion(objGen)).p_bsolingre(txtNroSocio.Text, objUse.SCodigoEmp, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR SOCIO NATURAL");
                    return;
                }

                //--Para obtener la edad del Socio
                string sqlFecNacSocio = String.Format(@"SELECT
                                                            f_calcula_edad_anios(pn.fecha_nacimiento, sysdate) anios,
                                                            f_calcula_edad_meses(pn.fecha_nacimiento, sysdate) meses,
                                                            f_calcula_edad_dias(pn.fecha_nacimiento, sysdate)  dias
                                                        FROM
                                                            vimacoop.pers_personas           s
                                                            LEFT JOIN vimacoop.pers_personas_naturales pn ON pn.codigo_persona = s.codigo_persona
                                                        WHERE
                                                            s.codigo_persona = {0} ", txtNroSocio.Text);

                DataSet dtEdadSocio = ((new clsInformacion(objGen)).CargarDatosSql(sqlFecNacSocio, out sError));
                if (sError.Length == 0)
                {
                    if (dtEdadSocio.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No se encontro información del Socio  ", "Informacion Edad Socio");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "Informacion Edad Socio");
                    return;
                }



                //dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, txtNroSocio.Text, out sActivos, out sPasivos,
                //														out sPatrimonio, out sIngresos, out Egresos, out sError);

                dtFluFin = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

                decimal dPasivoPatrimonio = 0;// Convert.ToDecimal(sPasivos) + Convert.ToDecimal(sPatrimonio);
                decimal dIngresosEgresos = 0;//Convert.ToDecimal(sIngresos) - Convert.ToDecimal(Egresos);

                decimal dActivos = 0, dPasivos = 0, dIngresos = 0, dEgresos = 0, dPatrimonio = 0, dSueldoPromedio = 0;

                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR INFORMACION FLUJO");
                    return;
                }
                else
                {
                    for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                    {
                        dIngresos = dIngresos + Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
                        /*if (dtFluFin.Tables[2].Rows[i]["CODIGO"].ToString() == "4.01")
                        {
                            dSueldoPromedio = Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
                        }*/
                    }
                    for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                    {
                        dEgresos = dEgresos + Convert.ToDecimal(dtFluFin.Tables[3].Rows[i]["VALOR"].ToString());
                    }
                    for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                    {
                        dActivos = dActivos + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                    }
                    for (int p = 0; p < dtFluFin.Tables[5].Rows.Count; p++)
                    {
                        dPasivos = dPasivos + Convert.ToDecimal(dtFluFin.Tables[5].Rows[p]["VALOR"].ToString());
                    }

                    dPatrimonio = dActivos - dPasivos;
                }

                dPasivoPatrimonio = dPasivos + dPatrimonio;


                DataSet dtipc = ((new clsInformacion(objGen)).CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                            + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                            + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                            + "from capta_cuentas_socios cs "
                                                                            + "where cs.codigo_socio=" + txtNroSocio.Text
                                                                            + " and codigo_producto in (1,9,10,12) and rownum=1", out sError));

                if (dtipc.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("El socio aun no tiene Cuentas Asignadas  ", "Informacion");
                    return;
                }

                DataSet dtfirmante = ((new clsAsignacionCuentas(objGen)).CargarDatosCuentasFirmantes(dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), "1", "1", "1",
                                                                                          "1", out sError));


                DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
                string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    DataSet d2 = ((new clsInformacion(objGen)).CargarDatosSql("select parroquia from VIMACOOP.vista_lugares where lpad(codigo_pais,2,0) || lpad(codigo_provincia,2,0) || lpad(codigo_ciudad,2,0) || lpad(codigo_parroquia,2,0) = '" + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString() + "'", out sError));
                    if (d2.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("Verificar el Lugar de Nacimiento  " + dtn.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), "Información");
                        return;
                    }
                    sLugarnacimiento = d2.Tables[0].Rows[0]["parroquia"].ToString();

                    DataSet d3 = ((new clsInformacion(objGen)).CargarDatosSql("select nombre from VIMACOOP.SIFV_PROFESIONES where codigo_profesion = " + dtSo.Tables[0].Rows[0]["codigo_profesion"].ToString(), out sError));
                    if (d3.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("Verificar la Profesion del Socio  ", "Información");
                        return;
                    }
                    sProfesion = d3.Tables[0].Rows[0]["nombre"].ToString();
                }

                string sExpoPolitica = "";

                if (dtSo.Tables[0].Rows.Count != 0)
                {
                    if (dtSo.Tables[0].Rows[0]["EXPO_POLITICA"].ToString().Equals("S"))
                    {
                        sExpoPolitica = "SI";
                    }
                    else
                    {
                        sExpoPolitica = "NO";
                    }

                }

                DataSet dtJefeAge = null;
                //validacion necesaria solo para el caso de la sucursal Terminal Terrestre
                //toma los datos del jefe de agencia de la sucursal Totoracocha
                /*if (dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() == "18")
                {
                    dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                    "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                    "where v.codigo_ventanilla = 9 union " +
                                                                                    "select  9 codigo_ventanilla from dual )) and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                    "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = 9 ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                    "end and estado = 'A'", out sError));
                }
                else
                {*/
                dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                    "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                    "where v.codigo_ventanilla = " + dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " union " +
                                                                                    "select  " + dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                    "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dtFluFin.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                    "end and estado = 'A'", out sError));
                //}


                if (sError.Length == 0)
                {
                    if (dtJefeAge.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia o Supervisor Ventanilla.<br>" +
                                                  "Sucursal: " + dtFluFin.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }


                ///// TIPO PERSONA /////
                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    sTipoPersona = "PERSONA NATURAL";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2"))
                {
                    sTipoPersona = "PERSONA JURÍDICA";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))
                {
                    sTipoPersona = "PATRONO";
                }

                ///// TIPO DE IDENTIFICACION /////
                if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
                {
                    sTipoIdentificacion = "CÉDULA";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
                {
                    sTipoIdentificacion = "PASAPORTE";
                }
                if (dt.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
                {
                    sTipoIdentificacion = "RUC";
                }

                ////// ESTADO CIVIL /////

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                    {
                        sEstadoCivil = "CASADO(A)";
                    }
                    else
                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("2"))
                    {
                        sEstadoCivil = "SOLTERO(A)";
                    }
                    else
                            if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("4"))
                    {
                        sEstadoCivil = "VIUDO(A)";
                    }
                    else
                                if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("3"))
                    {
                        sEstadoCivil = "DIVORCIADO(A)";
                    }
                    else
                                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                    {
                        sEstadoCivil = "UNIÓN LIBRE";
                    }

                    ///// GENERO /////

                    if (dtn.Tables[0].Rows[0]["SING_SEXO"].ToString().Trim().Equals("M"))
                    {
                        sGenero = "MASCULINO";
                    }
                    else
                    {
                        sGenero = "FEMENINO";
                    }
                }

                PdfPCell celdDivisoria = new PdfPCell(new Phrase("", letravalor));


                PdfPCell celdvacia = new PdfPCell(new Phrase("", letravalor));
                celdvacia.Border = Rectangle.NO_BORDER;
                celdvacia.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdvacia.Colspan = 1;


                DataSet dstjc = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);


                PdfPCell cellcab1 = new PdfPCell(new Phrase("DATOS DE LA TARJETA\n\n", letraTabla));
                cellcab1.Border = Rectangle.NO_BORDER;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab1.Colspan = 3;
                tcab0.AddCell(cellcab1);

                Doc.Add(tcab0);


                PdfPCell celd = new PdfPCell(new Phrase("Cupo Solicitado:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Nombre en la Tarjeta:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["NOMBRE_PLASTICO"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Notificación Estado de Cuenta:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Lugar de Entrega:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["LUGAR_DIRECCION"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase("Agencia/Dirección de Entrega:", letravalorTot));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng0.AddCell(celd);

                celd = new PdfPCell(new Phrase(dstjc.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                celd.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celdvacia);

                celd = new PdfPCell(new Phrase(" ", letravalor));
                celd.Border = Rectangle.NO_BORDER;
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celd);
                tsolIng0.AddCell(celd);


                Doc.Add(tsolIng0);

                celdDivisoria = new PdfPCell(new Phrase("", letravalor));
                celdDivisoria.Border = Rectangle.BOTTOM_BORDER;
                celdDivisoria.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDivisoria.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdDivisoria.Colspan = 2;

                tcab1.AddCell(celdDivisoria);

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    cellcab1 = new PdfPCell(new Phrase("\nINFORMACIÓN DEL SOLICITANTE\n\n", letraTabla));
                }
                else
                {
                    cellcab1 = new PdfPCell(new Phrase("\nINFORMACIÓN DE LA EMPRESA\n\n", letraTabla));
                }

                cellcab1.Border = Rectangle.NO_BORDER;
                cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab1.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab1.Colspan = 3;
                tcab1.AddCell(cellcab1);

                Doc.Add(tcab1);

                #region Informacion Tutular

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    PdfPCell celda0 = new PdfPCell(new Phrase("Número Solicitud:", letravalorTot));
                    celda0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda0.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celda0a = new PdfPCell(new Phrase(txtNroSolicitud.Text, letraTitulos));
                    celda0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celda0a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio:", letravalorTot));
                    celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd0.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd0a = new PdfPCell(new Phrase(txtNroSocio.Text, letraTitulos));
                    celd0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd4 = new PdfPCell(new Phrase("Nombres Completos:", letravalorTot));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd4a = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letravalor));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd5 = new PdfPCell(new Phrase("Nro. Cédula:", letravalorTot));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd5a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                    celd5a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación:", letravalorTot));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd6.Colspan = 1;

                    PdfPCell celd6a = new PdfPCell(new Phrase(sTipoIdentificacion, letravalor));
                    celd6a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd7 = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento:", letravalorTot));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd7.Colspan = 1;

                    PdfPCell celd7a = new PdfPCell(new Phrase(sLugarnacimiento + " " + Convert.ToDateTime(dtn.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), letravalor));
                    celd7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7a.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celd7a.Colspan = 2;

                    PdfPCell celd8 = new PdfPCell(new Phrase("Nacionalidad:", letravalorTot));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                    // celd8.Colspan = 2;

                    PdfPCell celd8a = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
                    celd8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                    // celd8.Colspan = 2;

                    PdfPCell celd9 = new PdfPCell(new Phrase("Estado Civil:", letravalorTot));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd9a = new PdfPCell(new Phrase(sEstadoCivil, letravalor));
                    celd9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd9b = new PdfPCell(new Phrase("Género:", letravalorTot));
                    celd9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9b.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9b.Colspan = 1;

                    PdfPCell celd9c = new PdfPCell(new Phrase(sGenero, letravalor));
                    celd9c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9c.HorizontalAlignment = Element.ALIGN_LEFT;

                    if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                    {
                        PdfPCell celd9d = new PdfPCell(new Phrase("Profesión:", letravalorTot));
                        celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9d.Colspan = 1;

                        PdfPCell celd9e = new PdfPCell(new Phrase(sProfesion, letravalor));
                        celd9e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9e.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica:", letravalorTot));
                        celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9f.Colspan = 1;

                        PdfPCell celd9g = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));// txtDescSector.Text
                        celd9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9g.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal:", letravalorTot));
                        celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9j.Colspan = 1;

                        PdfPCell celd9k = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                        celd9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd11 = new PdfPCell(new Phrase("Domicilio:", letravalorTot));
                        celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd11.Colspan = 1;

                        PdfPCell celd11a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                        celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalorTot));
                        celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12.Colspan = 1;

                        PdfPCell celd12a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                        celd12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12a.Colspan = 1;

                        PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional:", letravalorTot));
                        celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12b.Colspan = 1;

                        PdfPCell celd12c = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["numero_telefono"].ToString(), letravalor));
                        celd12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12c.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12c.Colspan = 1;

                        PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalorTot));
                        celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12d.Colspan = 1;

                        PdfPCell celd12e = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString(), letravalor));//txtCelular.Text
                        celd12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12e.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12e.Colspan = 1;

                        PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda:", letravalorTot));
                        celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd30.Colspan = 1;

                        PdfPCell celd30a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));//ddlTipoReesidencia.SelectedItem.ToString()
                        celd30a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd30a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd30a.Colspan = 1;

                        PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia: ", letravalorTot));
                        celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31.Colspan = 1;

                        PdfPCell celd32 = new PdfPCell(new Phrase("Punto Georeferencial:", letravalorTot));
                        celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd32.Colspan = 1;

                        PdfPCell celd33 = new PdfPCell(new Phrase("Edad:", letravalorTot));
                        celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd33.Colspan = 1;

                        /*PdfPCell celd31b = new PdfPCell(new Phrase("Beneficiario en Caso de Muerte", letravalor));
                        celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31b.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd31b.Colspan = 1;

                        PdfPCell celd32b = new PdfPCell(new Phrase(dtSo.Tables[0].Rows[0]["BENEF_MUERTE"].ToString(), letravalor));
                        celd32b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32b.HorizontalAlignment = Element.ALIGN_LEFT;*/
                        tsolIng1.AddCell(celda0);
                        tsolIng1.AddCell(celda0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd0);
                        tsolIng1.AddCell(celd0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd4);
                        tsolIng1.AddCell(celd4a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd5);
                        tsolIng1.AddCell(celd5a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd6);
                        tsolIng1.AddCell(celd6a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd7);
                        tsolIng1.AddCell(celd7a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd8);
                        tsolIng1.AddCell(celd8a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9);
                        tsolIng1.AddCell(celd9a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9b);
                        tsolIng1.AddCell(celd9c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9d);
                        tsolIng1.AddCell(celd9e);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9f);
                        tsolIng1.AddCell(celd9g);
                        tsolIng1.AddCell(celdvacia);

                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1") ||
                            dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                        {
                            PdfPCell celd9h = new PdfPCell(new Phrase("Cargas Familiares: ", letravalorTot));
                            celd9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd9h.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd9h.Colspan = 1;

                            PdfPCell celd9i = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                            celd9i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd9i.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd9h);
                            tsolIng1.AddCell(celd9i);
                            tsolIng1.AddCell(celdvacia);
                        }

                        tsolIng1.AddCell(celd9j);
                        tsolIng1.AddCell(celd9k);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd11);
                        tsolIng1.AddCell(celd11a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12);
                        tsolIng1.AddCell(celd12a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12b);
                        tsolIng1.AddCell(celd12c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12d);
                        tsolIng1.AddCell(celd12e);
                        tsolIng1.AddCell(celdvacia);
                        //tsolIng1.AddCell(celd29);
                        //tsolIng1.AddCell(celd29a);
                        tsolIng1.AddCell(celd30);
                        tsolIng1.AddCell(celd30a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd31);

                        if (dtSo.Tables[5].Rows.Count != 0)
                        {
                            PdfPCell celd31a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSo.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                            celd31a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd31a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega el punto Georeferencial
                            string lat = dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim();
                            string lon = dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim();
                            tsolIng1.AddCell(celd32);
                            PdfPCell celd32a = new PdfPCell(new Phrase("Latitud " + lat + " / Longitud " + lon, letravalor));
                            celd32a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd32a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega Edad Socio
                            tsolIng1.AddCell(celd33);
                            PdfPCell celd33a = new PdfPCell(new Phrase(dtEdadSocio.Tables[0].Rows[0]["anios"].ToString() + " años " + dtEdadSocio.Tables[0].Rows[0]["meses"].ToString() + " meses", letravalor));
                            celd33a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd33a);
                            tsolIng1.AddCell(celdvacia);
                        }

                        //tsolIng1.AddCell(celd31b);
                        //tsolIng1.AddCell(celd32b);
                        //tsolIng1.AddCell(celdvacia);

                    }
                    else
                    {
                        PdfPCell celd9d = new PdfPCell(new Phrase("Profesión:", letravalorTot));
                        celd9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9d.Colspan = 1;

                        PdfPCell celd9e = new PdfPCell(new Phrase(sProfesion, letravalor));
                        celd9e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9e.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica:", letravalorTot));
                        celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9f.Colspan = 1;

                        PdfPCell celd9g = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));
                        celd9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9g.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico Personal:", letravalorTot));
                        celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd9j.Colspan = 1;

                        PdfPCell celd9k = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                        celd9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd11 = new PdfPCell(new Phrase("Domicilio:", letravalorTot));
                        celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd11.Colspan = 1;

                        PdfPCell celd11a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSo.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                        celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalorTot));
                        celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12.Colspan = 1;

                        PdfPCell celd12a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                        celd12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd12a.Colspan = 1;

                        PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono Convencional:", letravalorTot));
                        celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12b.Colspan = 1;

                        PdfPCell celd12c = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                        celd12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalorTot));
                        celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd12d.Colspan = 1;

                        PdfPCell celd12e = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString(), letravalor));
                        celd12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd30 = new PdfPCell(new Phrase("Tipo de Vivienda:", letravalorTot));
                        celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd30.Colspan = 1;

                        PdfPCell celd30a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["NOMBRE_RESIDENCIA"].ToString(), letravalor));
                        celd30a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd30a.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd31 = new PdfPCell(new Phrase("Tiempo de Residencia:", letravalorTot));
                        celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31.Colspan = 1;

                        PdfPCell celd32 = new PdfPCell(new Phrase("Punto Georeferencial:", letravalorTot));
                        celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd32.Colspan = 1;

                        PdfPCell celd33 = new PdfPCell(new Phrase("Edad:", letravalorTot));
                        celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd33.Colspan = 1;

                        tsolIng1.AddCell(celda0);
                        tsolIng1.AddCell(celda0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd0);
                        tsolIng1.AddCell(celd0a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd4);
                        tsolIng1.AddCell(celd4a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd5);
                        tsolIng1.AddCell(celd5a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd6);
                        tsolIng1.AddCell(celd6a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd7);
                        tsolIng1.AddCell(celd7a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd8);
                        tsolIng1.AddCell(celd8a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9);
                        tsolIng1.AddCell(celd9a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9b);
                        tsolIng1.AddCell(celd9c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9d);
                        tsolIng1.AddCell(celd9e);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd9f);
                        tsolIng1.AddCell(celd9g);
                        tsolIng1.AddCell(celdvacia);

                        if (dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1") ||
                            dtSo.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                        {
                            PdfPCell celd9h = new PdfPCell(new Phrase("Cargas Familiares:", letravalorTot));
                            celd9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd9h.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd9h.Colspan = 1;

                            PdfPCell celd9i = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                            celd9i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd9i.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd9h);
                            tsolIng1.AddCell(celd9i);
                            tsolIng1.AddCell(celdvacia);
                        }

                        tsolIng1.AddCell(celd9j);
                        tsolIng1.AddCell(celd9k);
                        tsolIng1.AddCell(celdvacia);

                        tsolIng1.AddCell(celd11);
                        tsolIng1.AddCell(celd11a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12);
                        tsolIng1.AddCell(celd12a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12b);
                        tsolIng1.AddCell(celd12c);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd12d);
                        tsolIng1.AddCell(celd12e);
                        tsolIng1.AddCell(celdvacia);
                        //tsolIng1.AddCell(celd29);
                        //tsolIng1.AddCell(celd29a);
                        tsolIng1.AddCell(celd30);
                        tsolIng1.AddCell(celd30a);
                        tsolIng1.AddCell(celdvacia);
                        tsolIng1.AddCell(celd31);

                        if (dtSo.Tables[5].Rows.Count != 0)
                        {
                            PdfPCell celd31a = new PdfPCell(new Phrase(dtSo.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSo.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                            celd31a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd31a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd31a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega el punto Georeferencial
                            string lat = dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_lat"].ToString().Trim();
                            string lon = dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim() == "" ? "0" : dtSo.Tables[5].Rows[0]["mcli_long"].ToString().Trim();
                            tsolIng1.AddCell(celd32);
                            PdfPCell celd32a = new PdfPCell(new Phrase("Latitud " + lat + " / Longitud " + lon, letravalor));
                            celd32a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd32a);
                            tsolIng1.AddCell(celdvacia);

                            //--Se agrega Edad Socio
                            tsolIng1.AddCell(celd33);
                            PdfPCell celd33a = new PdfPCell(new Phrase(dtEdadSocio.Tables[0].Rows[0]["anios"].ToString() + " años " + dtEdadSocio.Tables[0].Rows[0]["meses"].ToString() + " meses", letravalor));
                            celd33a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tsolIng1.AddCell(celd33a);
                            tsolIng1.AddCell(celdvacia);

                        }

                        //if (ddlEdadSocio.SelectedValue=="2")
                        //{
                        PdfPCell celd31b = new PdfPCell(new Phrase("Nombres Representante legal:", letravalorTot));
                        celd31b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31b.Colspan = 1;

                        PdfPCell celd31c = new PdfPCell(new Phrase(""/*+ txtApelPatConyuge.Text + " " + txtApelMatConyuge.Text + " " + txtNombreConyuge.Text*/, letravalor));
                        celd31c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd31c.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd31d = new PdfPCell(new Phrase("CI.: Representante Legal:", letravalorTot));
                        celd31d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31d.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd31d.Colspan = 1;

                        PdfPCell celd31e = new PdfPCell(new Phrase("" /*+ txtCedulaConyuge.Text*/, letravalor));
                        celd31e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd31e.HorizontalAlignment = Element.ALIGN_LEFT;

                        //tsolIng1.AddCell(celd31b);
                        //tsolIng1.AddCell(celd31c);
                        //tsolIng1.AddCell(celdvacia);
                        //tsolIng1.AddCell(celd31d);
                        tsolIng1.AddCell(celd31e);
                        tsolIng1.AddCell(celdvacia);

                    }

                    Doc.Add(tsolIng1);

                    celdDivisoria = new PdfPCell(new Phrase("\n\n", letravalor));
                    celdDivisoria.Border = Rectangle.BOTTOM_BORDER;
                    celdDivisoria.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdDivisoria.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celdDivisoria.Colspan = 2;

                    tcab3.AddCell(celdDivisoria);

                    PdfPCell cellcab3 = new PdfPCell(new Phrase("\nOCUPACIÓN DEL SOLICITANTE EN CASO DE SER EMPLEADO\n\n", letraTabla));
                    cellcab3.Border = Rectangle.NO_BORDER;
                    cellcab3.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab3.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellcab3.Colspan = 2;
                    tcab3.AddCell(cellcab3);

                    Doc.Add(tcab3);

                    PdfPCell celOcup1 = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalorTot));
                    celOcup1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup1.Colspan = 1;
                    tsolIng3.AddCell(celOcup1);

                    if (dtSo.Tables[6].Rows.Count != 0)
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["razon_social"].ToString(), letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    else
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase("", letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup3 = new PdfPCell(new Phrase("Cargo que desempeña:", letravalorTot));
                    celOcup3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup3.Colspan = 1;
                    tsolIng3.AddCell(celOcup3);

                    if (dtn.Tables[1].Rows.Count != 0)
                    {
                        PdfPCell celOcup4 = new PdfPCell(new Phrase(dtn.Tables[1].Rows[0]["cargo"].ToString(), letravalor));
                        celOcup4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup4.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup4);
                    }
                    else
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase("", letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup5 = new PdfPCell(new Phrase("Fecha de Ingreso:", letravalorTot));
                    celOcup5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup5.Colspan = 1;
                    tsolIng3.AddCell(celOcup5);

                    if (dtSo.Tables[6].Rows.Count != 0)
                    {
                        PdfPCell celOcup6 = new PdfPCell(new Phrase(Convert.ToDateTime(dtSo.Tables[6].Rows[0]["fecha_ingreso"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                        celOcup6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup6.HorizontalAlignment = Element.ALIGN_LEFT;
                        tsolIng3.AddCell(celOcup6);
                    }
                    else
                    {
                        PdfPCell celOcup2 = new PdfPCell(new Phrase("", letravalor));
                        celOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng3.AddCell(celOcup2);
                    }
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup7 = new PdfPCell(new Phrase("Ingresos:", letravalorTot));
                    celOcup7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup7.Colspan = 1;
                    tsolIng3.AddCell(celOcup7);

                    PdfPCell celOcup8 = new PdfPCell(new Phrase(dIngresos.ToString("###,##0.00"), letravalor));
                    celOcup8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup8);
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup9 = new PdfPCell(new Phrase("Actividad de la Empresa:", letravalorTot));
                    celOcup9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup9.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup9.Colspan = 1;
                    tsolIng3.AddCell(celOcup9);

                    PdfPCell celOcup10 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["observaciones"].ToString(), letravalor));
                    celOcup10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup10);
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup11 = new PdfPCell(new Phrase("Teléfono:", letravalorTot));
                    celOcup11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup11.Colspan = 1;
                    tsolIng3.AddCell(celOcup11);

                    PdfPCell celOcup12 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["telefono"].ToString(), letravalor));
                    celOcup12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup12.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup12);
                    tsolIng3.AddCell(celdvacia);

                    PdfPCell celOcup13 = new PdfPCell(new Phrase("Dirección:", letravalorTot));
                    celOcup13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celOcup13.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celOcup13.Colspan = 1;
                    tsolIng3.AddCell(celOcup13);

                    PdfPCell celOcup14 = new PdfPCell(new Phrase(dtSo.Tables[6].Rows[0]["direccion"].ToString(), letravalor));
                    celOcup14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celOcup14.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(celOcup14);
                    tsolIng3.AddCell(celdvacia);

                    Doc.Add(tsolIng3);

                }
                else if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))//juridica
                {
                    string sTipoIdenRepLegal = "";
                    //if (txtCedulaRepEmp1.Text.Trim().Length == 13)
                    //{
                    sTipoIdenRepLegal = "RUC";
                    //}
                    //if (txtCedulaRepEmp1.Text.Trim().Length == 10)
                    //{
                    //    sTipoIdenRepLegal = "CEDULA";
                    //}

                    PdfPCell celd0 = new PdfPCell(new Phrase("Código de Socio:", letravalor));
                    celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd0.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd0a = new PdfPCell(new Phrase(txtNroSocio.Text, letraTitulos));
                    celd0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd0a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd4 = new PdfPCell(new Phrase("Nombre o Razón Social:", letravalor));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd4a = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString(), letravalor));
                    celd4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd5 = new PdfPCell(new Phrase("RUC:", letravalor));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd5a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                    celd5a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd6 = new PdfPCell(new Phrase("Tipo identificación:", letravalor));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd6.Colspan = 1;

                    PdfPCell celd6a = new PdfPCell(new Phrase(sTipoIdentificacion, letravalor));
                    celd6a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6a.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd8 = new PdfPCell(new Phrase("País/Ciudad de la Empresa:", letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                    // celd8.Colspan = 2;

                    PdfPCell celd8a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["PAIS"].ToString() + " - " + dt.Tables[0].Rows[0]["CANTON"].ToString(), letravalor));
                    celd8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                    // celd8.Colspan = 2;

                    PdfPCell celd9f = new PdfPCell(new Phrase("Actividad Económica:", letravalor));
                    celd9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9f.Colspan = 1;

                    PdfPCell celd9g = new PdfPCell(new Phrase("" /*+ txtDescSectorJur.Text*/, letravalor));
                    celd9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9g.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell celd9j = new PdfPCell(new Phrase("Correo Electrónico:", letravalor));
                    celd9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd9j.Colspan = 1;

                    PdfPCell celd9k = new PdfPCell(new Phrase(dtj.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));//
                    celd9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9k.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd11 = new PdfPCell(new Phrase("Dirección Matriz:", letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd11.Colspan = 1;

                    PdfPCell celd11a = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_CALLE_PRIN"].ToString() + " " + dt.Tables[0].Rows[0]["SING_NUMEROCASA"].ToString() + " " + dt.Tables[0].Rows[0]["SING_CALLE_SECU"].ToString(), letravalor));
                    celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11a.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd12.Colspan = 1;

                    //PdfPCell celd12a = new PdfPCell(new Phrase(dtn.Tables[0].Rows[0]["PAIS"].ToString()
                    // + " / " + dtn.Tables[0].Rows[0]["CANTON"].ToString() + " / " + dtn.Tables[0].Rows[0]["PARROQUIA"].ToString(), letravalor));
                    //celd12a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd12a.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celd12a.Colspan = 4;

                    PdfPCell celd12b = new PdfPCell(new Phrase("Teléfono:", letravalor));
                    celd12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd12b.Colspan = 1;

                    PdfPCell celd12c = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                    celd12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalor));
                    celd12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd12d.Colspan = 1;

                    PdfPCell celd12e = new PdfPCell(new Phrase(" " /*+ txtCelular.Text*/, letravalor));
                    celd12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12e.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng1.AddCell(celd0);
                    tsolIng1.AddCell(celd0a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd4);
                    tsolIng1.AddCell(celd4a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd6);
                    tsolIng1.AddCell(celd6a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd5);
                    tsolIng1.AddCell(celd5a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd11);
                    tsolIng1.AddCell(celd11a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd8);
                    tsolIng1.AddCell(celd8a);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd12b);
                    tsolIng1.AddCell(celd12c);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd12d);
                    tsolIng1.AddCell(celd12e);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd9f);
                    tsolIng1.AddCell(celd9g);
                    tsolIng1.AddCell(celdvacia);
                    tsolIng1.AddCell(celd9j);
                    tsolIng1.AddCell(celd9k);
                    tsolIng1.AddCell(celdvacia);

                    Doc.Add(tsolIng1);

                    tcab3.AddCell(celdDivisoria);

                    PdfPCell cellRep1 = new PdfPCell(new Phrase("\nDATOS DEL REPRESENTANTE LEGAL\n\n", letraTabla));
                    cellRep1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellRep1.Colspan = 2;
                    tcab3.AddCell(cellRep1);

                    Doc.Add(tcab3);

                    PdfPCell cellRep1b = new PdfPCell(new Phrase("Nombres Completos:", letravalorTot));
                    cellRep1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1b.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1b.Colspan = 1;

                    string snombre = "", sFecha = "", sCedula = "";

                    if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2"))
                    {
                        snombre = " "; //txtApeRepEmp1.Text + " " + txtNomRepEmp1.Text;
                        sFecha = " "; //dpFechaNacRep1.Text;
                        sCedula = " "; //txtCedulaRepEmp1.Text;
                    }
                    else
                    {
                        snombre = " ";  //txtApeRepEmp3.Text + " " + txtNomRepEmp3.Text;
                        sFecha = " ";  //dpNacRep4.Text;
                        sCedula = " "; //txtCedulaRep3.Text;
                    }

                    PdfPCell cellRep1c = new PdfPCell(new Phrase(snombre, letravalor));
                    cellRep1c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1c.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellRep1d = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento:", letravalorTot));
                    cellRep1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1d.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1d.Colspan = 1;

                    PdfPCell cellRep1e = new PdfPCell(new Phrase(sFecha, letravalor));
                    cellRep1e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1e.HorizontalAlignment = Element.ALIGN_LEFT;


                    PdfPCell cellRep1f = new PdfPCell(new Phrase("Tipo de ID:", letravalorTot));
                    cellRep1f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1f.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1f.Colspan = 1;

                    PdfPCell cellRep1g = new PdfPCell(new Phrase(sTipoIdenRepLegal, letravalor));
                    cellRep1g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1g.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellRep1h = new PdfPCell(new Phrase("Nro :", letravalorTot));
                    cellRep1h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1h.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1h.Colspan = 1;

                    PdfPCell cellRep1i = new PdfPCell(new Phrase(sCedula, letravalor));
                    cellRep1i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1i.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell cellRep1j = new PdfPCell(new Phrase("Teléfono:", letravalorTot));
                    cellRep1j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1j.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1j.Colspan = 1;


                    PdfPCell cellRep1l = new PdfPCell(new Phrase("Dirección:", letravalorTot));
                    cellRep1l.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cellRep1l.HorizontalAlignment = Element.ALIGN_RIGHT;
                    cellRep1l.Colspan = 1;

                    PdfPCell cellRep1m = new PdfPCell(new Phrase(" " /*+ txtDirecComercialSocio2.Text*/, letravalor));
                    cellRep1m.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1m.HorizontalAlignment = Element.ALIGN_LEFT;

                    tsolIng3.AddCell(cellRep1b);
                    tsolIng3.AddCell(cellRep1c);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1d);
                    tsolIng3.AddCell(cellRep1e);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1f);
                    tsolIng3.AddCell(cellRep1g);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1h);
                    tsolIng3.AddCell(cellRep1i);
                    tsolIng3.AddCell(celdvacia);
                    tsolIng3.AddCell(cellRep1j);

                    //if (txtTelefono.Text.Trim().Length != 0)
                    //{
                    //    PdfPCell cellRep1k = new PdfPCell(new Phrase(txtTelefono.Text, letravalor));
                    //    cellRep1k.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //    cellRep1k.HorizontalAlignment = Element.ALIGN_LEFT;
                    //    tsolIng3.AddCell(cellRep1k);
                    //}
                    //else
                    //{
                    PdfPCell cellRep1k = new PdfPCell(new Phrase("SIN TELÉFONO", letravalor));
                    cellRep1k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellRep1k.HorizontalAlignment = Element.ALIGN_LEFT;
                    tsolIng3.AddCell(cellRep1k);
                    tsolIng3.AddCell(celdvacia);
                    //}

                    tsolIng3.AddCell(cellRep1l);
                    tsolIng3.AddCell(cellRep1m);
                    tsolIng3.AddCell(celdvacia);

                    Doc.Add(tsolIng3);
                    //////
                }

                Doc.NewPage();

                PdfPCell cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DEL SOCIO\n\n", letraTabla));

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("3"))//juridica
                {
                    cellcab6 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DE LA EMPRESA\n\n", letraTabla));

                }
                cellcab6.Border = Rectangle.NO_BORDER;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab6.Colspan = 2;
                tcab6.AddCell(cellcab6);

                Doc.Add(tcab6);

                //PATRIMONIO
                PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(dPatrimonio).ToString("###,##0.00"), letravalorTot)); cellPat.Border = Rectangle.NO_BORDER;
                PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(dPasivoPatrimonio).ToString("###,##0.00"), letravalorTot)); cellPasPat.Border = Rectangle.NO_BORDER;

                //INGRESOS-EGRESOS
                PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(dIngresos - dEgresos).ToString("###,##0.00"), letravalorTot)); cellIngEgr.Border = Rectangle.NO_BORDER;

                //ACTIVOS
                foreach (DataRow fila in dtFluFin.Tables[4].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letraTitulos));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf.AddCell(cellDetalle);
                    tfinf.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;

                }

                //PASIVOS 
                foreach (DataRow fila in dtFluFin.Tables[5].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letraTitulos));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf1.AddCell(cellDetalle);
                    tfinf1.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;

                }

                //INGRESOS
                foreach (DataRow fila in dtFluFin.Tables[2].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letravalor));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf2.AddCell(cellDetalle);
                    tfinf2.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;
                }

                //GASTOS
                foreach (DataRow fila in dtFluFin.Tables[3].Rows)
                {
                    PdfPCell cellDetalle = new PdfPCell(new Paragraph(fila[1].ToString(), letravalor));
                    cellDetalle.Border = Rectangle.NO_BORDER;
                    cellDetalle.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tfinf3.AddCell(cellDetalle);
                    tfinf3.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.BLACK;
                }

                PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letravalorTot));
                PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letravalorTot));

                PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", letravalorTot));
                PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", letravalorTot));

                cell.Border = Rectangle.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell1.Border = Rectangle.NO_BORDER;
                cell1.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell2.Border = Rectangle.NO_BORDER;
                cell2.HorizontalAlignment = Element.ALIGN_RIGHT;
                cell3.Border = Rectangle.NO_BORDER;
                cell3.HorizontalAlignment = Element.ALIGN_RIGHT;

                tfinf6.AddCell(cell);
                tfinf6.AddCell(celdvacia);
                tfinf6.AddCell(cell1);
                tfinf6.AddCell(celdvacia);

                PdfPCell celdDivisoria4 = new PdfPCell(new Phrase("", letravalor));
                celdDivisoria4.Border = Rectangle.TOP_BORDER;
                celdDivisoria4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDivisoria4.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdDivisoria4.Colspan = 4;
                tfinf7.AddCell(celdDivisoria4);

                tfinf7.AddCell(cell2);
                tfinf7.AddCell(celdvacia);
                tfinf7.AddCell(cell3);
                tfinf7.AddCell(celdvacia);
                tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celda = new PdfPCell((tfinf));
                celda.Border = Rectangle.NO_BORDER;
                celda.HorizontalAlignment = Element.ALIGN_LEFT;
                celda.Colspan = 2;
                tfinf6.AddCell(celda);

                PdfPCell celda1 = new PdfPCell((tfinf1));
                celda1.Border = Rectangle.NO_BORDER;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda1.Colspan = 2;
                tfinf6.AddCell(celda1);

                PdfPCell cellTotA = new PdfPCell(new Paragraph("TOTAL ACTIVOS", letravalorTot));
                cellTotA.Border = Rectangle.NO_BORDER;
                cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(cellTotA);
                cellTotA = new PdfPCell(new Paragraph(Convert.ToDecimal(dActivos).ToString("###,##0.00"), letravalorTot));
                cellTotA.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf6.AddCell(cellTotA);

                PdfPCell cellTotP = new PdfPCell(new Paragraph("TOTAL PASIVOS", letravalorTot));
                cellTotP.Border = Rectangle.NO_BORDER;
                cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf6.AddCell(cellTotP);
                cellTotP = new PdfPCell(new Paragraph(Convert.ToDecimal(dPasivos).ToString("###,##0.00"), letravalorTot));
                cellTotP.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf6.AddCell(cellTotP);

                PdfPCell celda2 = new PdfPCell((tfinf2));
                celda2.Border = Rectangle.NO_BORDER;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                celda2.Colspan = 2;
                tfinf7.AddCell(celda2);

                PdfPCell celda3 = new PdfPCell((tfinf3));
                celda3.Border = Rectangle.NO_BORDER;
                celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda3.Colspan = 2;
                tfinf7.AddCell(celda3);

                PdfPCell cellTotI = new PdfPCell(new Paragraph("TOTAL INGRESOS", letravalorTot));
                cellTotI.Border = Rectangle.NO_BORDER;
                cellTotI.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(cellTotI);
                cellTotI = new PdfPCell(new Paragraph(Convert.ToDecimal(dIngresos).ToString("###,##0.00"), letravalorTot));
                cellTotI.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf7.AddCell(cellTotI);

                PdfPCell cellTotG = new PdfPCell(new Paragraph("TOTAL EGRESOS", letravalorTot));
                cellTotG.Border = Rectangle.NO_BORDER;
                cellTotG.HorizontalAlignment = Element.ALIGN_RIGHT;
                tfinf7.AddCell(cellTotG);
                cellTotG = new PdfPCell(new Paragraph(Convert.ToDecimal(dEgresos).ToString("###,##0.00"), letravalorTot));
                cellTotG.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tfinf7.AddCell(cellTotG);

                Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);

                if (dti.Tables[0].Rows.Count > 0)
                {
                    PdfPCell cellcab7 = new PdfPCell(new Phrase("\nREFERENCIAS PERSONALES\n\n", letraTabla));
                    cellcab7.Border = Rectangle.TOP_BORDER;
                    cellcab7.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab7.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellcab7.Colspan = 2;
                    tcab7.AddCell(cellcab7);

                    Doc.Add(tcab7);

                    for (int i = 0; i < dti.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell celRefPer = new PdfPCell(new Phrase("Nombre:", letravalorTot));
                        celRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celRefPer.Colspan = 2;

                        PdfPCell celRefPer1 = new PdfPCell(new Phrase(dti.Tables[0].Rows[i]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                        celRefPer1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;


                        PdfPCell celRefPer2 = new PdfPCell(new Phrase("Dirección", letravalorTot));
                        celRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celRefPer4.Colspan = 2;

                        PdfPCell celRefPer3 = new PdfPCell(new Phrase(dti.Tables[0].Rows[i]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                        celRefPer3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalorTot));
                        celRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celRefPer4.HorizontalAlignment = Element.ALIGN_RIGHT;
                        //celRefPer8.Colspan = 2;

                        PdfPCell celRefPer5 = new PdfPCell(new Phrase(dti.Tables[0].Rows[i]["RPER_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
                        celRefPer5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celRefPer5.HorizontalAlignment = Element.ALIGN_LEFT;

                        tsolIng5b.AddCell(celRefPer);
                        tsolIng5b.AddCell(celRefPer1);
                        tsolIng5b.AddCell(celdvacia);
                        tsolIng5b.AddCell(celRefPer2);
                        tsolIng5b.AddCell(celRefPer3);
                        tsolIng5b.AddCell(celdvacia);
                        tsolIng5b.AddCell(celRefPer4);
                        tsolIng5b.AddCell(celRefPer5);
                        tsolIng5b.AddCell(celdvacia);
                    }
                }

                Doc.Add(tsolIng5b);
                #endregion


                #region Informacion Garantias
                if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Equals("S"))
                {
                    Doc.NewPage();

                    #region Consumo de datos
                    DataSet dtSoGar = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), objUse.SCodigoEmp, out Mensaje, out sError);
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO RECUPERAR");
                        return;
                    }

                    dtGar = (new clsInformacion(objGen)).p_obtiene_socios_gen(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), objUse.SCodigoEmp, out sError);
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR DATOS GENERALES GARANTE");
                        return;
                    }

                    dtiGar = (new clsInformacion(objGen)).p_obtiene_ref_personales(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), objUse.SCodigoEmp, out sError);
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR REFERENCIAS PERSONALES");
                        return;
                    }
                    ////// ESTADO CIVIL GARANTE
                    if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                    {
                        if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                        {
                            sEstadoCivilGar = "CASADO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("2"))
                        {
                            sEstadoCivilGar = "SOLTERO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("4"))
                        {
                            sEstadoCivilGar = "VIUDO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("3"))
                        {
                            sEstadoCivilGar = "DIVORCIADO(A)";
                        }
                        else
                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                        {
                            sEstadoCivilGar = "UNIÓN LIBRE";
                        }
                    }

                    //TIPO IDENTIFICACION GARANTE
                    if (dtGar.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("C"))
                    {
                        sTipoIdentificacionGar = "CÉDULA";
                    }
                    if (dtGar.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("P"))
                    {
                        sTipoIdentificacionGar = "PASAPORTE";
                    }
                    if (dtGar.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Trim().Equals("R"))
                    {
                        sTipoIdentificacionGar = "RUC";
                    }

                    dtnGar = (new clsInformacion(objGen)).p_bsolingre_natural(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), objUse.SCodigoEmp, out sError);
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO NATURAL GARANTE");
                        return;
                    }

                    ///// GENERO  GARANTE 
                    if (dtnGar.Tables[0].Rows[0]["SING_SEXO"].ToString().Trim().Equals("M"))
                    {
                        sGeneroGar = "MASCULINO";
                    }
                    else
                    {
                        sGeneroGar = "FEMENINO";
                    }

                    //LUGAR NACIMIENTO PROFESION GARANTE
                    if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                    {
                        DataSet d2Gar = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + dtnGar.Tables[0].Rows[0]["SING_LUGNACI"].ToString(), out sError));
                        if (d2Gar.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("Verificar el Lugar de Nacimiento  ", "Información");
                            return;
                        }
                        sLugarnacimientoGar = d2Gar.Tables[0].Rows[0]["descripcion"].ToString();

                        DataSet d3Gar = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtSoGar.Tables[0].Rows[0]["codigo_profesion"].ToString(), out sError));
                        if (d3Gar.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("Verificar la Profesion del Socio  ", "Información");
                            return;
                        }
                        sProfesionGar = d3Gar.Tables[0].Rows[0]["descripcion"].ToString();
                    }

                    ///FLUJO DE INFORMACION FINANCIERA DEL GARANTE
                    string sActivosGar, sPasivosGar, sPatrimonioGar, sIngresosGar, EgresosGar;
                    DataSet dtFluFinGar = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), out sActivosGar, out sPasivosGar,
                                                                             out sPatrimonioGar, out sIngresosGar, out EgresosGar, out sError);

                    decimal dActivosGar = 0, dPasivosGar = 0, dIngresosGar = 0, dEgresosGar = 0, dPatrimonioGar = 0, dSueldoPromedioGar = 0, dPasivoPatrimonioGar = 0;

                    for (int i = 0; i < dtFluFinGar.Tables[2].Rows.Count; i++)
                    {
                        dIngresosGar = dIngresosGar + Convert.ToDecimal(dtFluFinGar.Tables[2].Rows[i]["VALOR_INGRESO"].ToString());
                        if (dtFluFinGar.Tables[2].Rows[i]["CODIGO"].ToString() == "4.01")
                        {
                            dSueldoPromedioGar = Convert.ToDecimal(dtFluFinGar.Tables[2].Rows[i]["VALOR_INGRESO"].ToString());
                        }
                    }

                    for (int i = 0; i < dtFluFinGar.Tables[3].Rows.Count; i++)
                    {
                        dEgresosGar = dEgresosGar + Convert.ToDecimal(dtFluFinGar.Tables[3].Rows[i]["VALOR_EGRESO"].ToString());
                    }
                    for (int i = 0; i < dtFluFinGar.Tables[0].Rows.Count; i++)
                    {
                        dActivosGar = dActivosGar + Convert.ToDecimal(dtFluFinGar.Tables[0].Rows[i]["VALOR"].ToString());
                    }
                    for (int p = 0; p < dtFluFinGar.Tables[1].Rows.Count; p++)
                    {
                        dPasivosGar = dPasivosGar + Convert.ToDecimal(dtFluFinGar.Tables[1].Rows[p]["VALOR"].ToString());
                    }
                    dPatrimonioGar = dActivosGar - dPasivosGar;
                    dPasivoPatrimonioGar = dPasivos + dPatrimonio;

                    dtipcGar = ((new clsInformacion(objGen)).CargarDatosSql("select tipo_firm_codigo, cuen_numero_cuenta, "
                                                                                + "(select tipo_firm_descripcion from cred_tipos_firmantes "
                                                                                + "where tipo_firm_codigo=cs.tipo_firm_codigo) as tipo_cuenta "
                                                                                + "from capta_cuentas_socios cs "
                                                                                + "where cs.codigo_socio=" + dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString()
                                                                                + " and codigo_producto in (1,9,10,12) and rownum=1", out sError));

                    if (dtipcGar.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("El socio aun no tiene Cuentas Asignadas  ", "Informacion");
                        return;
                    }

                    dtfirmanteGar = ((new clsAsignacionCuentas(objGen)).CargarDatosCuentasFirmantes(dtipcGar.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString(), "1", "1", "1",
                                                                                              "1", out sError));

                    #endregion

                    PdfPCell celgvacia = new PdfPCell(new Phrase("", letravalor));
                    celgvacia.Border = Rectangle.NO_BORDER;
                    celgvacia.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celgvacia.Colspan = 1;

                    PdfPCell celgDivisoria = new PdfPCell(new Phrase("", letravalor));
                    try
                    {
                        PdfPTable tGarTCred = new PdfPTable(2);
                        tGarTCred.WidthPercentage = 100;
                        tGarTCred.TotalWidth = page.Width;
                        tGarTCred.LockedWidth = true;
                        tGarTCred.HorizontalAlignment = 0;
                        float[] widthstGarTCred = new float[] { .5f, .1f };
                        tGarTCred.SetWidths(widthstGarTCred);

                        PdfPTable tGarTC = new PdfPTable(3);
                        tGarTC.WidthPercentage = 100;
                        tGarTC.TotalWidth = page.Width;
                        tGarTC.HorizontalAlignment = 0;
                        float[] widthstGarTC = new float[] { .3f, .4f, .3f };
                        tGarTC.SetWidths(widthstGarTC);
                        //tGarTC.SpacingBefore = 10f;

                        if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                        {
                            cellcab1 = new PdfPCell(new Phrase("\nINFORMACIÓN DEL GARANTE\n\n", letraTabla));
                        }

                        cellcab1.Border = Rectangle.NO_BORDER;
                        cellcab1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        cellcab1.HorizontalAlignment = Element.ALIGN_CENTER;
                        cellcab1.Colspan = 3;
                        tGarTCred.AddCell(cellcab1);

                        Doc.Add(tGarTCred);

                        if (dtGar.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                        {
                            PdfPCell celga0 = new PdfPCell(new Phrase("Número Solicitud:", letravalorTot));
                            celga0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celga0.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celga0);

                            PdfPCell celga0a = new PdfPCell(new Phrase(txtNroSolicitud.Text, letraTitulos));
                            celga0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celga0a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celga0a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg0 = new PdfPCell(new Phrase("Código de Garante:", letravalorTot));
                            celg0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg0.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg0);

                            PdfPCell celg0a = new PdfPCell(new Phrase(dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), letraTitulos));
                            celg0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg0a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg0a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg4 = new PdfPCell(new Phrase("Nombres Completos:", letravalorTot));
                            celg4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg4.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg4);

                            PdfPCell celg4a = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString(), letravalor));
                            celg4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg4a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg4a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg5 = new PdfPCell(new Phrase("Nro. Cédula:", letravalorTot));
                            celg5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg5.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg5);

                            PdfPCell celg5a = new PdfPCell(new Phrase(dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letravalor));
                            celg5a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg5a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg5a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg6 = new PdfPCell(new Phrase("Tipo identificación:", letravalorTot));
                            celg6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg6.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg6.Colspan = 1;
                            tGarTC.AddCell(celg6);

                            PdfPCell celg6a = new PdfPCell(new Phrase(sTipoIdentificacionGar, letravalor));
                            celg6a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg6a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg6a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg7 = new PdfPCell(new Phrase("Lugar y Fecha de Nacimiento:", letravalorTot));
                            celg7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg7.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg7.Colspan = 1;
                            tGarTC.AddCell(celg7);

                            PdfPCell celg7a = new PdfPCell(new Phrase(sLugarnacimientoGar + " " + Convert.ToDateTime(dtnGar.Tables[0].Rows[0]["SING_FECNACI"].ToString()).ToLongDateString(), letravalor));
                            celg7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg7a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg7a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg8 = new PdfPCell(new Phrase("Nacionalidad:", letravalorTot));
                            celg8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg8.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg8);

                            PdfPCell celg8a = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["PAIS"].ToString(), letravalor));
                            celg8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg8a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg8a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg9 = new PdfPCell(new Phrase("Estado Civil:", letravalorTot));
                            celg9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tGarTC.AddCell(celg9);

                            PdfPCell celg9a = new PdfPCell(new Phrase(sEstadoCivilGar, letravalor));
                            celg9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg9b = new PdfPCell(new Phrase("Género:", letravalorTot));
                            celg9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9b.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg9b.Colspan = 1;
                            tGarTC.AddCell(celg9b);

                            PdfPCell celg9c = new PdfPCell(new Phrase(sGeneroGar, letravalor));
                            celg9c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9c.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9c);
                            tGarTC.AddCell(celgvacia);

                            //if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
                            //{
                            PdfPCell celg9d = new PdfPCell(new Phrase("Profesión:", letravalorTot));
                            celg9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9d.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg9d.Colspan = 1;
                            tGarTC.AddCell(celg9d);

                            PdfPCell celg9e = new PdfPCell(new Phrase(sProfesionGar, letravalor));
                            celg9e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9e.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9e);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg9f = new PdfPCell(new Phrase("Actividad Económica:", letravalorTot));
                            celg9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9f.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg9f.Colspan = 1;
                            tGarTC.AddCell(celg9f);

                            PdfPCell celg9g = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["nombre_sector"].ToString(), letravalor));
                            celg9g.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9g.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9g);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg9j = new PdfPCell(new Phrase("Correo Electrónico Personal:", letravalorTot));
                            celg9j.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg9j.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg9j.Colspan = 1;
                            tGarTC.AddCell(celg9j);

                            PdfPCell celg9k = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["EMAIL"].ToString(), letravalor));
                            celg9k.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg9k.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg9k);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg11 = new PdfPCell(new Phrase("Domicilio:", letravalorTot));
                            celg11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg11.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg11.Colspan = 1;
                            tGarTC.AddCell(celg11);

                            PdfPCell celg11a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["mcli_calle_prin"].ToString() + " " + dtSoGar.Tables[5].Rows[0]["mcli_numerocasa"].ToString() + " " + dtSoGar.Tables[5].Rows[0]["mcli_calle_secu"].ToString(), letravalor));
                            celg11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg11a.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC.AddCell(celg11a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg12 = new PdfPCell(new Phrase("Pais/Canton/Ciudad:", letravalorTot));
                            celg12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg12.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg12.Colspan = 1;
                            tGarTC.AddCell(celg12);

                            PdfPCell celg12a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["PAIS_CANT_PARR_LUGAR_DIR"].ToString(), letravalor));
                            celg12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg12a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celg12a.Colspan = 1;
                            tGarTC.AddCell(celg12a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg12b = new PdfPCell(new Phrase("Teléfono Convencional:", letravalorTot));
                            celg12b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg12b.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg12b.Colspan = 1;
                            tGarTC.AddCell(celg12b);

                            PdfPCell celg12c = new PdfPCell(new Phrase(dtGar.Tables[0].Rows[0]["SING_TELEFONOS"].ToString(), letravalor));
                            celg12c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg12c.HorizontalAlignment = Element.ALIGN_LEFT;
                            celg12c.Colspan = 1;
                            tGarTC.AddCell(celg12c);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg12d = new PdfPCell(new Phrase("Teléfono Celular:", letravalorTot));
                            celg12d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg12d.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg12d.Colspan = 1;
                            tGarTC.AddCell(celg12d);

                            PdfPCell celg12e = new PdfPCell(new Phrase(dtGar.Tables[0].Rows[0]["SING_TELEFONO_CELULAR"].ToString(), letravalor));
                            celg12e.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg12e.HorizontalAlignment = Element.ALIGN_LEFT;
                            celg12e.Colspan = 1;
                            tGarTC.AddCell(celg12e);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg30 = new PdfPCell(new Phrase("Tipo de Vivienda:", letravalorTot));
                            celg30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg30.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg30.Colspan = 1;
                            tGarTC.AddCell(celg30);

                            PdfPCell celg30a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["Nombre_residencia"].ToString(), letravalor));
                            celg30a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celg30a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celg30a.Colspan = 1;
                            tGarTC.AddCell(celg30a);
                            tGarTC.AddCell(celgvacia);

                            PdfPCell celg31 = new PdfPCell(new Phrase("Tiempo de Residencia: ", letravalorTot));
                            celg31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celg31.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celg31.Colspan = 1;
                            tGarTC.AddCell(celg31);

                            if (dtSoGar.Tables[5].Rows.Count != 0)
                            {
                                PdfPCell celg31a = new PdfPCell(new Phrase(dtSoGar.Tables[5].Rows[0]["tiempo_residencia"].ToString() + " - " + dtSoGar.Tables[5].Rows[0]["nomtipo_tiempo"].ToString(), letravalor));
                                celg31a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg31a.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC.AddCell(celg31a);
                            }
                            tGarTC.AddCell(celgvacia);

                            if (dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1") ||
                                dtSoGar.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
                            {
                                PdfPCell celg9h = new PdfPCell(new Phrase("Cargas Familiares: ", letravalorTot));
                                celg9h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celg9h.HorizontalAlignment = Element.ALIGN_RIGHT;
                                celg9h.Colspan = 1;
                                tGarTC.AddCell(celg9h);

                                PdfPCell celg9i = new PdfPCell(new Phrase(dtnGar.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString(), letravalor));
                                celg9i.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celg9i.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC.AddCell(celg9i);
                                tGarTC.AddCell(celgvacia);
                            }
                            //}

                            Doc.Add(tGarTC);

                            PdfPTable tGarTC1 = new PdfPTable(2);
                            tGarTC1.WidthPercentage = 100;
                            tGarTC1.TotalWidth = page.Width;
                            tGarTC1.HorizontalAlignment = 0;
                            tGarTC1.LockedWidth = true;
                            float[] widthstGarTC1 = new float[] { .5f, .1f };
                            tGarTC1.SetWidths(widthstGarTC1);

                            celgDivisoria = new PdfPCell(new Phrase("\n\n", letravalor));
                            celgDivisoria.Border = Rectangle.BOTTOM_BORDER;
                            celgDivisoria.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgDivisoria.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgDivisoria.Colspan = 2;

                            tGarTC1.AddCell(celgDivisoria);

                            PdfPCell cellcab3 = new PdfPCell(new Phrase("\nOCUPACIÓN DEL GARANTE EN CASO DE SER EMPLEADO\n\n", letraTabla));
                            cellcab3.Border = Rectangle.NO_BORDER;
                            cellcab3.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            cellcab3.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellcab3.Colspan = 2;
                            tGarTC1.AddCell(cellcab3);

                            Doc.Add(tGarTC1);


                            PdfPTable tGarTC2 = new PdfPTable(3);
                            tGarTC2.WidthPercentage = 100;
                            tGarTC2.TotalWidth = page.Width;
                            tGarTC2.HorizontalAlignment = 0;
                            float[] widthstGarTC2 = new float[] { .3f, .4f, .3f };
                            tGarTC2.SetWidths(widthstGarTC2);

                            PdfPCell celgOcup1 = new PdfPCell(new Phrase("Nombre de la Institución donde labora", letravalorTot));
                            celgOcup1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup1.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup1.Colspan = 1;
                            tGarTC2.AddCell(celgOcup1);

                            if (dtSoGar.Tables[6].Rows.Count != 0)
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["razon_social"].ToString(), letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC2.AddCell(celgOcup2);
                            }
                            else
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase("", letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup2);
                            }
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup3 = new PdfPCell(new Phrase("Cargo que desempeña:", letravalorTot));
                            celgOcup3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup3.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup3.Colspan = 1;
                            tGarTC2.AddCell(celgOcup3);

                            if (dtnGar.Tables[1].Rows.Count != 0)
                            {
                                PdfPCell celgOcup4 = new PdfPCell(new Phrase(dtnGar.Tables[1].Rows[0]["cargo"].ToString(), letravalor));
                                celgOcup4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup4.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup4);
                            }
                            else
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase("", letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup2);
                            }
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup5 = new PdfPCell(new Phrase("Fecha de Ingreso:", letravalorTot));
                            celgOcup5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup5.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup5.Colspan = 1;
                            tGarTC2.AddCell(celgOcup5);

                            if (dtSoGar.Tables[6].Rows.Count != 0)
                            {
                                PdfPCell celgOcup6 = new PdfPCell(new Phrase(Convert.ToDateTime(dtSoGar.Tables[6].Rows[0]["fecha_ingreso"].ToString()).ToString("dd/MMMM/yyyy"), letravalor));
                                celgOcup6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup6.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTC2.AddCell(celgOcup6);
                            }
                            else
                            {
                                PdfPCell celgOcup2 = new PdfPCell(new Phrase("", letravalor));
                                celgOcup2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgOcup2.HorizontalAlignment = Element.ALIGN_LEFT;

                                tGarTC2.AddCell(celgOcup2);
                            }
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup7 = new PdfPCell(new Phrase("Sueldo:", letravalorTot));
                            celgOcup7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup7.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup7.Colspan = 1;
                            tGarTC2.AddCell(celgOcup7);

                            PdfPCell celgOcup8 = new PdfPCell(new Phrase(dSueldoPromedioGar.ToString("###,##0.00"), letravalor));
                            celgOcup8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup8.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup8);
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup9 = new PdfPCell(new Phrase("Actividad de la Empresa:", letravalorTot));
                            celgOcup9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup9.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup9.Colspan = 1;
                            tGarTC2.AddCell(celgOcup9);

                            PdfPCell celgOcup10 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["observaciones"].ToString(), letravalor));
                            celgOcup10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup10.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup10);
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup11 = new PdfPCell(new Phrase("Teléfono:", letravalorTot));
                            celgOcup11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup11.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup11.Colspan = 1;
                            tGarTC2.AddCell(celgOcup11);

                            PdfPCell celgOcup12 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["telefono"].ToString(), letravalor));
                            celgOcup12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup12.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup12);
                            tGarTC2.AddCell(celgvacia);

                            PdfPCell celgOcup13 = new PdfPCell(new Phrase("Dirección:", letravalorTot));
                            celgOcup13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celgOcup13.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celgOcup13.Colspan = 1;
                            tGarTC2.AddCell(celgOcup13);

                            PdfPCell celgOcup14 = new PdfPCell(new Phrase(dtSoGar.Tables[6].Rows[0]["direccion"].ToString(), letravalor));
                            celgOcup14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celgOcup14.HorizontalAlignment = Element.ALIGN_LEFT;
                            tGarTC2.AddCell(celgOcup14);
                            tGarTC2.AddCell(celgvacia);

                            Doc.Add(tGarTC2);

                        }

                        Doc.NewPage();

                        //------------------------SITUACION FINANCIERA ECONOMICA DEL GARANTE-----------------------
                        PdfPTable tInfoFinanGarante = new PdfPTable(4);
                        tInfoFinanGarante.WidthPercentage = 100;
                        tInfoFinanGarante.TotalWidth = page.Width - 90;
                        tInfoFinanGarante.HorizontalAlignment = 0;
                        float[] widthsInfoFinanGarante = new float[] { .1f, .1f, .1f, .1f };
                        tInfoFinanGarante.SetWidths(widthsInfoFinanGarante);

                        try
                        {
                            PdfPTable tInfoActivosGar = new PdfPTable(2);
                            tInfoActivosGar.WidthPercentage = 100;
                            tInfoActivosGar.TotalWidth = page.Width - 90;
                            tInfoActivosGar.HorizontalAlignment = 0;
                            float[] widthsActivosGar = new float[] { .3f, .1f };
                            tInfoActivosGar.SetWidths(widthsActivosGar);

                            PdfPTable tInfoPasivosGar = new PdfPTable(2);
                            tInfoPasivosGar.WidthPercentage = 100;
                            tInfoPasivosGar.TotalWidth = page.Width - 90;
                            tInfoPasivosGar.HorizontalAlignment = 0;
                            float[] widthsPasivosGar = new float[] { .3f, .1f };
                            tInfoPasivosGar.SetWidths(widthsPasivosGar);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("INFORMACIÓN FINANCIERA DEL GARANTE\n\n", letravalorTot));
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG1.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celdG1.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG1.Colspan = 4;
                            tInfoFinanGarante.AddCell(celdG1);

                            //---------------------------------------ACTIVOS Y PASIVOS-------------------

                            PdfPCell celdG2 = new PdfPCell(new Phrase("ACTIVOS", letraTitulos));
                            celdG2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG2.BackgroundColor = new BaseColor(198, 224, 180);
                            celdG2.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG2.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG2);

                            PdfPCell celdG3 = new PdfPCell(new Phrase("PASIVOS", letraTitulos));
                            celdG3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdG3.BackgroundColor = new BaseColor(198, 224, 180);
                            celdG3.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG3.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG3);

                            //*****ACTIVOS
                            for (int a = 0; a < dtFluFinGar.Tables[0].Rows.Count; a++)
                            {
                                PdfPCell celdA1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[0].Rows[a]["DESCRIPCION"].ToString(), letravalor));
                                celdA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdA1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoActivosGar.AddCell(celdA1);

                                PdfPCell celdA2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[0].Rows[a]["VALOR"].ToString()).ToString("###,##0.00"), letravalor));
                                celdA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdA2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoActivosGar.AddCell(celdA2);
                            }


                            PdfPCell celda4 = new PdfPCell((tInfoActivosGar));
                            celda4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda4.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda4.Colspan = 2;
                            celda4.PaddingRight = 10;
                            celda4.PaddingLeft = 10f;
                            celda4.PaddingTop = 10f;
                            celda4.PaddingBottom = 10f;
                            tInfoFinanGarante.AddCell(celda4);

                            //*****PASIVOS
                            for (int p = 0; p < dtFluFinGar.Tables[1].Rows.Count; p++)
                            {
                                PdfPCell celdP1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[1].Rows[p]["DESCRIPCION"].ToString(), letravalor));
                                celdP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdP1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoPasivosGar.AddCell(celdP1);

                                PdfPCell celdP2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[1].Rows[p]["VALOR"].ToString()).ToString("###,##0.00"), letravalor));
                                celdP2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdP2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoPasivosGar.AddCell(celdP2);
                            }

                            PdfPCell celda5 = new PdfPCell((tInfoPasivosGar));
                            celda5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda5.PaddingRight = 10;
                            celda5.Colspan = 2;
                            celda5.PaddingLeft = 10f;
                            celda5.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celda5);

                            //------------------------------
                            PdfPCell celd26 = new PdfPCell(new Phrase("" + "TOTAL ACTIVOS", letravalorTot));
                            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd26.UseVariableBorders = true;
                            celd26.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd26.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd26.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd26.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd26);

                            PdfPCell celd27 = new PdfPCell(new Phrase("" + Convert.ToDecimal(dActivosGar).ToString("###,##0.00"), letravalorTot));
                            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd27.UseVariableBorders = true;
                            celd27.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd27.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd27.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd27.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd27);

                            PdfPCell celd28 = new PdfPCell(new Phrase("TOTAL PASIVOS", letravalorTot));
                            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd28.UseVariableBorders = true;
                            celd28.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd28.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd28.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd28.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd28);

                            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(dPasivosGar).ToString("###,##0.00"), letravalorTot));
                            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd29.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd29.UseVariableBorders = true;
                            celd29.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd29.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd29.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd29.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd29);

                            //-----------------------------------------
                            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
                            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd30.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd30.UseVariableBorders = true;
                            celd30.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd30.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd30.Colspan = 2;
                            tInfoFinanGarante.AddCell(celd30);

                            PdfPCell celd30a = new PdfPCell(new Phrase("PATRIMONIO(Activos - Pasivos) $", letravalorTot));
                            celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd30a.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd30a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd30a.UseVariableBorders = true;
                            celd30a.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd30a.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd30a);

                            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(dPatrimonioGar).ToString("###,##0.00"), letravalorTot));
                            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd31.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd31.UseVariableBorders = true;
                            celd31.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd31.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd31);

                            PdfPCell celd32 = new PdfPCell(new Phrase(" ", letraTitulos));
                            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd32.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd32.UseVariableBorders = true;
                            celd32.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd32.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd32.Colspan = 2;
                            tInfoFinanGarante.AddCell(celd32);

                            PdfPCell celd32a = new PdfPCell(new Phrase("TOTAL PASIVO + PATRIMONIO $", letravalorTot));
                            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd32a.UseVariableBorders = true;
                            celd32a.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd32a.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd32a);

                            PdfPCell celd38 = new PdfPCell(new Phrase(Convert.ToDecimal(dPasivoPatrimonioGar).ToString("###,##0.00"), letravalorTot));
                            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd38.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd38.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd38.UseVariableBorders = true;
                            celd38.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd38.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd38);


                            //-------------------------------INGRESOS ESGRESOS GARANTE---------------------------------

                            PdfPTable tInfoIngresosGar = new PdfPTable(2);
                            tInfoIngresosGar.WidthPercentage = 100;
                            tInfoIngresosGar.TotalWidth = page.Width - 90;
                            tInfoIngresosGar.HorizontalAlignment = 0;
                            float[] widthsIngresosGar = new float[] { .3f, .1f };
                            tInfoIngresosGar.SetWidths(widthsIngresosGar);

                            PdfPTable tInfoEgresosGar = new PdfPTable(2);
                            tInfoEgresosGar.WidthPercentage = 100;
                            tInfoEgresosGar.TotalWidth = page.Width - 90;
                            tInfoEgresosGar.HorizontalAlignment = 0;
                            float[] widthsEgresosGar = new float[] { .3f, .1f };
                            tInfoEgresosGar.SetWidths(widthsEgresosGar);

                            PdfPCell celdGI = new PdfPCell(new Phrase("INGRESOS", letravalorTot));
                            celdGI.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdGI.BackgroundColor = new BaseColor(198, 224, 180);
                            celdGI.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdGI.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdGI);

                            PdfPCell celdGE = new PdfPCell(new Phrase("EGRESOS", letravalorTot));
                            celdGE.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdGE.BackgroundColor = new BaseColor(198, 224, 180);
                            celdGE.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdGE.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdGE);


                            //*****INGRESOS
                            for (int g = 0; g < dtFluFinGar.Tables[2].Rows.Count; g++)
                            {
                                PdfPCell celdIG1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[2].Rows[g]["DESCRIPCION"].ToString(), letravalor));
                                celdIG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdIG1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoIngresosGar.AddCell(celdIG1);

                                PdfPCell celdIG2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[2].Rows[g]["VALOR_INGRESO"].ToString()).ToString("###,##0.00"), letravalor));
                                celdIG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdIG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoIngresosGar.AddCell(celdIG2);
                            }

                            PdfPCell celdaIGI1 = new PdfPCell((tInfoIngresosGar));
                            celdaIGI1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdaIGI1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdaIGI1.UseVariableBorders = true;
                            celdaIGI1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celdaIGI1.PaddingRight = 10;
                            celdaIGI1.Colspan = 2;
                            celdaIGI1.PaddingLeft = 10f;
                            celdaIGI1.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celdaIGI1);

                            //*****EGRESOS
                            for (int eg = 0; eg < dtFluFinGar.Tables[3].Rows.Count; eg++)
                            {
                                PdfPCell celdEG1 = new PdfPCell(new Phrase(dtFluFinGar.Tables[3].Rows[eg]["DESCRIPCION"].ToString(), letravalor));
                                celdEG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdEG1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoEgresosGar.AddCell(celdEG1);

                                PdfPCell celdEG2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinGar.Tables[3].Rows[eg]["VALOR_EGRESO"].ToString()).ToString("###,##0.00"), letravalor));
                                celdEG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdEG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoEgresosGar.AddCell(celdEG2);
                            }

                            PdfPCell celdaIGE1 = new PdfPCell((tInfoEgresosGar));
                            celdaIGE1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celdaIGE1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdaIGE1.UseVariableBorders = true;
                            celdaIGE1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celdaIGE1.Colspan = 2;
                            celdaIGE1.PaddingLeft = 10f;
                            celdaIGE1.PaddingRight = 10;
                            celdaIGE1.PaddingTop = 10f;
                            tInfoFinanGarante.AddCell(celdaIGE1);

                            //-----------------------------------------------

                            PdfPCell celd34 = new PdfPCell(new Phrase("TOTAL INGRESOS", letravalorTot));
                            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd34.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd34.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd34.UseVariableBorders = true;
                            celd34.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd34.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd34.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd34.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd34);

                            PdfPCell celd35 = new PdfPCell(new Phrase("" + Convert.ToDecimal(dIngresos).ToString("###,##0.00"), letravalorTot));
                            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd35.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd35.UseVariableBorders = true;
                            celd35.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd35.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd35.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd35.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd35);

                            PdfPCell celd36 = new PdfPCell(new Phrase("TOTAL EGRESOS", letravalorTot));
                            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd36.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd36.UseVariableBorders = true;
                            celd36.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd36.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd36.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd36.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd36);

                            PdfPCell celd37 = new PdfPCell(new Phrase("" + Convert.ToDecimal(dEgresos).ToString("###,##0.00"), letravalorTot));
                            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd37.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd37.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd37.UseVariableBorders = true;
                            celd37.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd37.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd37.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd37.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd37);

                            //----------------------------------------

                            PdfPCell celd39 = new PdfPCell(new Phrase(" ", letraTitulos));
                            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd39.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celd39.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd39.UseVariableBorders = true;
                            celd39.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd39.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd39.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd39.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                            celd39.Colspan = 2;
                            tInfoFinanGarante.AddCell(celd39);

                            PdfPCell celd40 = new PdfPCell(new Phrase("TOTAL INGRESOS - EGRESOS $", letravalorTot));
                            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd40.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd40.UseVariableBorders = true;
                            celd40.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd40.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd40.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            tInfoFinanGarante.AddCell(celd40);

                            PdfPCell celd41 = new PdfPCell(new Phrase(Convert.ToDecimal(dIngresosGar - dEgresosGar).ToString("###,##0.00"), letravalorTot));
                            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd41.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd41.UseVariableBorders = true;
                            celd41.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                            celd41.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                            celd41.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                            celd41.BorderColorTop = iTextSharp.text.BaseColor.WHITE;

                            tInfoFinanGarante.AddCell(celd41);
                        }
                        catch (Exception ex)
                        {

                        }

                        PdfPTable tInfoGarante = new PdfPTable(7);
                        tInfoGarante.WidthPercentage = 100;
                        tInfoGarante.TotalWidth = page.Width - 90;
                        tInfoGarante.HorizontalAlignment = 0;
                        float[] widthsInfoGarante = new float[] { .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                        tInfoGarante.SetWidths(widthsInfoGarante);

                        PdfPCell celd20 = new PdfPCell((tInfoFinanGarante));
                        celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd20.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd20.Colspan = 7;
                        tInfoGarante.AddCell(celd20);

                        Doc.Add(tInfoGarante);

                        PdfPTable tGarTCIF9 = new PdfPTable(2);
                        tGarTCIF9.WidthPercentage = 100;
                        tGarTCIF9.TotalWidth = page.Width;
                        tGarTCIF9.HorizontalAlignment = 0;
                        tGarTCIF9.LockedWidth = true;
                        float[] widthstGarTCIF9 = new float[] { .5f, .1f };
                        tGarTCIF9.SetWidths(widthstGarTCIF9);

                        PdfPTable tGarTCIF10 = new PdfPTable(3);
                        tGarTCIF10.WidthPercentage = 100;
                        tGarTCIF10.TotalWidth = page.Width;
                        tGarTCIF10.HorizontalAlignment = 0;
                        float[] widthstGarTCIF10 = new float[] { .3f, .4f, .3f };
                        tGarTCIF10.SetWidths(widthstGarTCIF10);

                        if (dtiGar.Tables[0].Rows.Count > 0)
                        {
                            PdfPCell celdag7 = new PdfPCell(new Phrase("\nREFERENCIAS PERSONALES GARANTE\n\n", letraTabla));
                            celdag7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdag7.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                            celdag7.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdag7.Colspan = 2;
                            tGarTCIF9.AddCell(celdag7);

                            Doc.Add(tGarTCIF9);

                            for (int i = 0; i < dtiGar.Tables[0].Rows.Count; i++)
                            {
                                PdfPCell celgRefPer = new PdfPCell(new Phrase("Nombre:", letravalorTot));
                                celgRefPer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celgRefPer.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tGarTCIF10.AddCell(celgRefPer);

                                PdfPCell celgRefPer1 = new PdfPCell(new Phrase(dtiGar.Tables[0].Rows[i]["RPER_NOMBRE"].ToString().Trim(), letravalor));
                                celgRefPer1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgRefPer1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTCIF10.AddCell(celgRefPer1);
                                tGarTCIF10.AddCell(celgvacia);

                                PdfPCell celgRefPer2 = new PdfPCell(new Phrase("Dirección", letravalorTot));
                                celgRefPer2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celgRefPer2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tGarTCIF10.AddCell(celgRefPer2);

                                PdfPCell celgRefPer3 = new PdfPCell(new Phrase(dtiGar.Tables[0].Rows[i]["RPER_DIRECCION"].ToString().Trim(), letravalor));
                                celgRefPer3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgRefPer3.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTCIF10.AddCell(celgRefPer3);
                                tGarTCIF10.AddCell(celgvacia);

                                PdfPCell celgRefPer4 = new PdfPCell(new Phrase("Teléfono", letravalorTot));
                                celgRefPer4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celgRefPer4.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tGarTCIF10.AddCell(celgRefPer4);

                                PdfPCell celgRefPer5 = new PdfPCell(new Phrase(dtiGar.Tables[0].Rows[i]["RPER_TELEFONO"].ToString().Trim() + "\n\n", letravalor));
                                celgRefPer5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celgRefPer5.HorizontalAlignment = Element.ALIGN_LEFT;
                                tGarTCIF10.AddCell(celgRefPer5);
                                tGarTCIF10.AddCell(celgvacia);
                            }
                        }

                        Doc.Add(tGarTCIF10);
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("Error: Revise los datos. " + ex, "Atención");
                        //Doc.Close();
                    }

                }
                #endregion

                Doc.NewPage();

                PdfPTable tGarTC10 = new PdfPTable(2);
                tGarTC10.WidthPercentage = 100;
                tGarTC10.TotalWidth = page.Width;
                tGarTC10.HorizontalAlignment = 0;
                float[] widthstGarTC10 = new float[] { .5f, .1f };
                tGarTC10.SetWidths(widthstGarTC10);

                PdfPCell cellcab11 = new PdfPCell(new Phrase("DECLARACIONES Y AUTORIZACIONES\n\n", letraTabla));
                cellcab11.Border = Rectangle.NO_BORDER;
                cellcab11.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab11.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab11.Colspan = 2;
                tGarTC10.AddCell(cellcab11);

                Doc.Add(tGarTC10);

                if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Trim().Equals("1"))
                {
                    if (dtn.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "2")
                    {
                        PdfPCell celMenor = new PdfPCell(new Phrase(" ‟ Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString()
                        + ",CC. " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + ", mayor de edad, domiciliado en la ciudad de "
                        + sCiudad + " en calidad de Tutor y/o Representante legal del menor " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString()
                        + " con C.I. Nro. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + ", titular de la cuenta Infanto-Juvenil Nro." + dtipc.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString()
                        + ", declaro expresamente que previo a suscribir la " +
                            "presente solicitud; he sido completamente instruida e informada de los planes de recompensa, servicios, costos, cargos, " +
                            "servicios adicionales, beneficios y los términos y condiciones respecto al uso, manejo y mantenimiento de la tarjeta de " +
                            "crédito emitida por la COOPERATIVA DE AHORRO Y CREDITO CREA LTDA.\n", letravalor));
                        celMenor.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celMenor.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        celMenor.Colspan = 2;
                        tsolIng5h.AddCell(celMenor);
                    }
                }

                PdfPCell celDecAut6 = new PdfPCell(new Phrase("Yo, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString()
                + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + " CC. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString()
                + ", declaro expresamente que previo a suscribir la " +
                "presente solicitud; he sido completamente instruida e informada de los planes de recompensa, servicios, costos, cargos, " +
                "servicios adicionales, beneficios y los términos y condiciones respecto al uso, manejo y mantenimiento de la tarjeta de " +
                "crédito emitida por la COOPERATIVA DE AHORRO Y CREDITO CREA LTDA.\n\n", letravalor));
                celDecAut6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut6.Colspan = 2;
                tsolIng5h.AddCell(celDecAut6);

                PdfPCell celDecAut7 = new PdfPCell(new Phrase("Declaro que conozco y acepto que, en caso de que requiera utilizar la tarjeta de crédito en el exterior de manera física deberé " +
                "solicitar una autorización a la Cooperativa y asumiré los costos de prestaciones en el exterior de tarjetas de crédito; valores que " +
                "deberán ajustarse al tarifario que me ha sido informado y entregado a la firma del contrato.\n\n", letravalor));
                celDecAut7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut7.Colspan = 2;
                tsolIng5h.AddCell(celDecAut7);

                PdfPCell celDecAut8 = new PdfPCell(new Phrase("Declaro que toda la información contenida en esta solicitud es verdadera y en caso de que se presenten inconsistencias de " +
                "cualquier tipo acudiré a la Cooperativa inmediatamente a modificar o regularizar conforme sea oportuno.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("Autorizo a la Cooperativa CREA a solicitar, recabar, acceder y obtener en cualquier momento, las veces que sean necesarias y, " +
                "a través de cualquier fuente, los datos e información personal que repose, este contenida, o pudiera ser prevista o brindada, " +
                "por el Sistema Nacional de Registros de Datos Públicos, burós de información de crédito, servicios de información " +
                "estadísticas, sociodemográfica, comportamiento e historial crediticio, información económica y/o financiera, y de " +
                "contabilidad y cualquier otra que se necesite o se encuentre en cualquier institución pública o privada y declara que se " +
                "somete al tratamiento de los datos establecidos e informados por la Cooperativa.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("El socio solicita y autoriza que en caso de requerir de cambio de clave de la tarjeta de crédito pueda realizar por medio del " +
                "servicio de Chatbot de la Cooperativa.La Cooperativa no será responsable del uso y manipulación que tenga el socio para " +
                "acceder y manipular este servicio por medio de su aplicativo de Whatsaap.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información transacciones y otras pérdidas causadas por fallos " +
                "en su computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es responsable por " +
                "daños ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, malware, hackers u otros daños " +
                "que puedan introducirse en su equipo en el transcurso de la interacción por internet.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("Al utilizar los servicios electrónicos, el SOCIO conoce que las interacciones por internet nunca serán totalmente privadas ni " +
                "seguras, y que el nivel de seguridad de su dispositivo es de su responsabilidad.Aunque la Cooperativa CREA interponga todas " +
                "las medidas de seguridad necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace " +
                "responsable por cualquier acceso por terceros o violaciones que se pudiera presentar en el transcurso de la manipulación de " +
                "los servicios electrónicos.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("El tarjetahabiente autoriza para que la Cooperativa por medio de su chatbot “Mari” así como por los demás canales " +
                "electrónicos oficiales de la Cooperativa CREA realice llamadas informativas, le envíe publicidad, por gestión de cobro, " +
                "promocionales, encuestas de servicios, o notificaciones, información de sus movimientos transaccionales o cualquier " +
                "información sobre su tarjeta a los números telefónicos y / o correo(s) electrónico(s) por mi registrados en la Cooperativa y, los " +
                "que se actualicen en el futuro.Así mismo, autorizo para que se utilice mi dirección de domicilio o laboral registrada para las " +
                "gestiones contenidas en esta cláusula.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);

                celDecAut8 = new PdfPCell(new Phrase("De conformidad con lo previsto en la Ley de Comercio Electrónico, Firmas y Mensajes de Datos, autorizo y doy expresamente " +
                "mi consentimiento a fin de que los documentos generados puedan ser materializados en cualquier momento a elección del " +
                "acreedor, para el uso que estime conveniente.\n\n", letravalor));
                celDecAut8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celDecAut8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celDecAut8.Colspan = 2;
                tsolIng5h.AddCell(celDecAut8);


                Doc.Add(tsolIng5h);

                Doc.NewPage();

                PdfPCell cellcab12 = new PdfPCell(new Phrase("REGISTRO DE FIRMAS\n\n", letraTabla));
                cellcab12.Border = Rectangle.NO_BORDER;
                cellcab12.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab12.HorizontalAlignment = Element.ALIGN_CENTER;
                cellcab12.Colspan = 2;
                tcab12.AddCell(cellcab12);

                Doc.Add(tcab12);
                string existeSocio = "N";
                try
                {
                    //--Esta validacion es solo para ciertos socios que generaron la solicitud desde la APP pero no tiene el documento impreso
                    DataSet dsFirma = ((new clsInformacion(objGen)).CargarDatosSql("select * from temp_tc_tarjetas_cam_fecha where codigo_socio = " + txtNroSocio.Text, out sError));
                    if (sError.Length == 0)
                    {
                        if (dsFirma.Tables[0].Rows.Count != 0)
                            existeSocio = "S";
                        else
                            existeSocio = "N";
                    }
                    else
                    {
                        existeSocio = "N";
                    }
                }
                catch (Exception ex)
                {
                    existeSocio = "N";
                }


                if (dtn.Tables[0].Rows.Count > 0)
                {
                    if (dtipc.Tables[0].Rows.Count > 0)
                    {
                        var phraseAux = new Phrase();
                        phraseAux.Add(new Chunk("Tipo de Cuenta : ", letravalorTot));
                        phraseAux.Add(new Chunk(dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString() + "  \n\n\n\n\n", letravalor));
                        PdfPCell celfirmas = new PdfPCell(phraseAux);
                        celfirmas.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celfirmas.HorizontalAlignment = Element.ALIGN_LEFT;
                        celfirmas.Colspan = 2;
                        tsolIng5i.AddCell(celfirmas);

                        if (dtn.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "1")//***VALIDA SI EL SOCIO ES MAYOR DE EDAD PARA LAS FIRMAS
                        {
                            if (dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                            {
                                if (dtfirmante.Tables[0].Rows.Count > 1)
                                {
                                    if (existeSocio == "N")
                                    {
                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                    else
                                    {
                                        char[] delimiterChars = { ' ' };
                                        string[] words = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(delimiterChars);

                                        PdfPCell celfirCU = new PdfPCell(new Phrase("" + words[0] + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + "\n\n", letravaItalic));
                                        celfirCU.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirCU.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirCU.Colspan = 2;
                                        tsolIng5i.AddCell(celfirCU);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                }
                                else
                                {
                                    if (existeSocio == "N")
                                    {
                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                    + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                    else
                                    {
                                        char[] delimiterChars = { ' ' };
                                        string[] words = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(delimiterChars);

                                        PdfPCell celfirCU = new PdfPCell(new Phrase("" + words[0] + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + "\n\n", letravaItalic));
                                        celfirCU.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirCU.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirCU.Colspan = 2;
                                        tsolIng5i.AddCell(celfirCU);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                }
                            }
                            else
                            {
                                if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL TITULAR MAS INTERDICTO
                                    PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Titular\n " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "CURADOR : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                    celfirmasa.Colspan = 2;
                                    tsolIng5i.AddCell(celfirmasa);
                                }

                                if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL TITULAR MAS APODERADO
                                    PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "APODERADO : " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                    celfirmasa.Colspan = 2;
                                    tsolIng5i.AddCell(celfirmasa);
                                }

                                if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                                {
                                    if (existeSocio == "N")
                                    {
                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                    + "Firma Titular \n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + " " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                    else
                                    {
                                        char[] delimiterChars = { ' ' };
                                        string[] words = dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Split(delimiterChars);

                                        PdfPCell celfirCU = new PdfPCell(new Phrase("" + words[0] + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + "\n\n", letravaItalic));
                                        celfirCU.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirCU.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirCU.Colspan = 2;
                                        tsolIng5i.AddCell(celfirCU);

                                        PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Titular\n" + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                        celfirmasa.Colspan = 2;
                                        tsolIng5i.AddCell(celfirmasa);
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                            {
                                //***FIRMAS DEL TITULAR MAS INTERDICTO
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                //+ "Firma Representante\n"
                                + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "CURADOR: " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }

                            if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                            {
                                //***FIRMAS DEL TITULAR MAS APODERADO
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                //+ "Firma Representante\n"
                                + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "APODERADO: " + dtn.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                + "C.I.: " + dtn.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }

                            if (dtn.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtn.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                            {
                                //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
                                PdfPCell celfirmasa = new PdfPCell(new Phrase("________________________________ \n\n"
                                //+ "Firma Representante\n"
                                + "Firma Titular \n" + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                + "R.L.: " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n"
                                + "C.I.: " + dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n\n", letravalorTot));
                                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celfirmasa.HorizontalAlignment = Element.ALIGN_CENTER;
                                celfirmasa.Colspan = 2;
                                tsolIng5i.AddCell(celfirmasa);
                            }
                        }


                        PdfPCell celFecSoli = new PdfPCell(new Phrase("Fecha de solicitud: " + sCiudad + ", " + Convert.ToDateTime(dstjc.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString()).ToString("dd/MMMM/yyyy") + "\n\n", letravalorTot));
                        celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFecSoli.Colspan = 2;
                        tsolIng5i.AddCell(celFecSoli);
                    }
                }
                else
                {

                    PdfPCell celfirmas0 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                    //+ "              Firma Representante 1\n"
                    + "Firma Titular \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                    + "RUC: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                    + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n\n", letravalorTot));
                    celfirmas0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas0.HorizontalAlignment = Element.ALIGN_CENTER;
                    tsolIng5i.AddCell(celfirmas0);

                    PdfPCell celfirmas01 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                    //+ "              Firma Representante 2\n"
                    + "Firma Titular \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                    + "RUC: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                    + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString() + "\n"
                    + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "  \n\n\n", letravalorTot));
                    celfirmas01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirmas01.HorizontalAlignment = Element.ALIGN_CENTER;
                    tsolIng5i.AddCell(celfirmas01);

                    PdfPCell celFecSoli = new PdfPCell(new Phrase("Fecha de la solicitud" + sCiudad + ", " + Convert.ToDateTime(dt.Tables[0].Rows[0]["SING_FECSOLI"].ToString()).ToString("dd/MMMM/yyyy") + "\n\n", letravalorTot));
                    celFecSoli.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFecSoli.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFecSoli.Colspan = 2;
                    tsolIng5i.AddCell(celFecSoli);

                    //  tsolIng5i.AddCell(celfirmasa);


                }

                Doc.Add(tsolIng5i);

                if (existeSocio == "N")
                {
                    #region Registro firma Garantes

                    PdfPTable tfirmasGarantes = new PdfPTable(2);
                    tfirmasGarantes.WidthPercentage = 100;
                    tfirmasGarantes.TotalWidth = page.Width - 90;
                    tfirmasGarantes.HorizontalAlignment = 0;
                    float[] widtfirmasGarantes = new float[] { .3f, .3f };
                    tfirmasGarantes.SetWidths(widtfirmasGarantes);

                    Font letraFirmas1 = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);

                    PdfPCell cfirmagrvacia = new PdfPCell(new Phrase("\n\n", letravalorTot));
                    cfirmagrvacia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cfirmagrvacia.HorizontalAlignment = Element.ALIGN_CENTER;
                    cfirmagrvacia.Colspan = 2;
                    tfirmasGarantes.AddCell(cfirmagrvacia);

                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Equals("S"))
                    {
                        if (dtnGar.Tables[0].Rows.Count > 0)
                        {
                            if (dtnGar.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "1")//***VALIDA SI EL SOCIO ES MAYOR DE EDAD PARA LAS FIRMAS GARANTES
                            {
                                if (dtipcGar.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipcGar.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                                {
                                    if (dtfirmante.Tables[0].Rows.Count > 1)
                                    {
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Garante\n" + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }
                                    else
                                    {
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________\n"
                                        + "Firma Garante\n" + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }

                                    //if (dtfirmanteGar.Tables[0].Rows.Count > 0)
                                    //{
                                    //    if (dtfirmanteGar.Tables[0].Rows.Count > 1)
                                    //    {
                                    //        for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                                    //        {
                                    //            if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                    //            {
                                    //                PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n"
                                    //                //+ "Firma Adicional \n"
                                    //                + "Firma Adicional Garante\n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    //                + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    //                + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                    //                + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                                    //                cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    //                cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                                    //                tfirmasGarantes.AddCell(cfirmagrb);
                                    //            }
                                    //        }

                                    //    }
                                    //    else
                                    //    {
                                    //        for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                                    //        {
                                    //            if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                                    //            {
                                    //                PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n"
                                    //                //+ "Firma Adicional \n"
                                    //                + "Firma Adicional Garante\n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    //                + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    //                + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                                    //                        + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                                    //                + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                                    //                cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    //                cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                                    //                tfirmasGarantes.AddCell(cfirmagrb);
                                    //            }
                                    //        }
                                    //    }

                                    //}
                                    //else
                                    //{
                                    //    OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                                    //    return;
                                    //}
                                }
                                else
                                {
                                    if (dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                                    {
                                        //***FIRMAS DEL Garante MAS INTERDICTO
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                        //+ "Firma Representante\n"
                                        + "Firma Garante\n " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                        + "CURADOR : " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                        + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }

                                    if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                                    {
                                        //***FIRMAS DEL Garante MAS APODERADO
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                        //+ "Firma Representante\n"
                                        + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                        + "APODERADO : " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                        + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;
                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }

                                    if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                                    {
                                        PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                        + "Firma Garante \n" + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                        + "C.I.: " + " " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n\n", letravalorTot));
                                        cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                        cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cfirmagr.Colspan = 2;

                                        tfirmasGarantes.AddCell(cfirmagr);
                                    }
                                }
                            }
                            else
                            {
                                if (dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL Garante MAS INTERDICTO
                                    PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "CURADOR: " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cfirmagr.Colspan = 2;
                                    tfirmasGarantes.AddCell(cfirmagr);
                                }

                                if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "1")
                                {
                                    //***FIRMAS DEL Garante MAS APODERADO
                                    PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "APODERADO: " + dtnGar.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n"
                                    + "C.I.: " + dtnGar.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n\n\n", letravalorTot));
                                    cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cfirmagr.Colspan = 2;
                                    tfirmasGarantes.AddCell(cfirmagr);
                                }

                                if (dtnGar.Tables[0].Rows[0]["COD_APODERADO"].ToString() == "0" && dtnGar.Tables[0].Rows[0]["COD_INTERDICTO"].ToString() == "0")
                                {
                                    //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
                                    PdfPCell cfirmagr = new PdfPCell(new Phrase("________________________________ \n\n"
                                    //+ "Firma Representante\n"
                                    + "Firma Garante \n" + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n"
                                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                                    + "R.L.: " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtnGar.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n"
                                    + "C.I.: " + dtnGar.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n\n", letravalorTot));
                                    cfirmagr.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    cfirmagr.HorizontalAlignment = Element.ALIGN_CENTER;
                                    cfirmagr.Colspan = 2;
                                    tfirmasGarantes.AddCell(cfirmagr);
                                }
                            }
                        }
                        else
                        {

                            PdfPCell cfirmagr0 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                            //+ "              Firma Representante 1\n"
                            + "Firma Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            + "RUC: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n"
                            + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n\n", letravalorTot));
                            cfirmagr0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cfirmagr0.HorizontalAlignment = Element.ALIGN_CENTER;
                            tfirmasGarantes.AddCell(cfirmagr0);

                            PdfPCell cfirmagr01 = new PdfPCell(new Phrase("\n\n________________________________\n\n"
                            //+ "              Firma Representante 2\n"
                            + "Firma Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            + "RUC: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            + "R.L.: " + dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2"].ToString() + "\n"
                            + "C.I.: " + dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "  \n\n\n", letravalorTot));
                            cfirmagr01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            cfirmagr01.HorizontalAlignment = Element.ALIGN_CENTER;
                            tfirmasGarantes.AddCell(cfirmagr01);

                            //if (dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("2") || dtipc.Tables[0].Rows[0]["tipo_firm_codigo"].ToString().Equals("1"))
                            //{

                            //    PdfPCell cfirmagr1 = new PdfPCell(new Phrase("Tipo de Cuenta :     " + dtipc.Tables[0].Rows[0]["tipo_cuenta"].ToString() + "  \n\n\n\n\n", letravalor));
                            //    cfirmagr1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //    cfirmagr1.HorizontalAlignment = Element.ALIGN_LEFT;
                            //    cfirmagr1.Colspan = 2;
                            //    tfirmasGarantes.AddCell(cfirmagr1);

                            //    if (dtfirmanteGar.Tables[0].Rows.Count > 0)
                            //    {
                            //        if (dtfirmanteGar.Tables[0].Rows.Count > 1)
                            //        {
                            //            for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                            //            {
                            //                if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                            //                {
                            //                    PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n\n"
                            //                    //+ "              Firma Adicional \n"
                            //                    + "Firma Adicional Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            //                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            //                    + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                            //                    + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                            //                    cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //                    cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                            //                    tfirmasGarantes.AddCell(cfirmagrb);
                            //                }
                            //            }

                            //        }
                            //        else
                            //        {
                            //            for (int i = 0; i < dtfirmanteGar.Tables[0].Rows.Count; i++)
                            //            {
                            //                if (dtfirmanteGar.Tables[0].Rows[i]["firm_principal"].ToString().Equals("ADICIONAL"))
                            //                {
                            //                    PdfPCell cfirmagrb = new PdfPCell(new Phrase("________________________________\n\n"
                            //                    //+ "              Firma Adicional \n"
                            //                    + "Firma Adicional Garante \n" + dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n"
                            //                    + "C.I.: " + dtGar.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n"
                            //                    + "ADICIONAL: " + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_pat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_apellido_mat"].ToString() + " "
                            //                          + dtfirmanteGar.Tables[0].Rows[i]["firm_nombres"].ToString() + "\n"
                            //                    + "C.I.: " + dtfirmanteGar.Tables[0].Rows[i]["firm_numero_id"].ToString() + "\n\n\n", letravalorTot));
                            //                    cfirmagrb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //                    cfirmagrb.HorizontalAlignment = Element.ALIGN_CENTER;
                            //                    tfirmasGarantes.AddCell(cfirmagrb);
                            //                }
                            //            }
                            //        }
                            //    }
                            //    else
                            //    {
                            //        OKMessageBox1.ShowMessage("Cuenta con Firmas Indistintas, Tiene que ingresar firmante adicional...  ", "Informacion");
                            //        return;
                            //    }
                            //}
                        }

                        Doc.Add(tfirmasGarantes);
                    }


                    #endregion

                    PdfPCell cellcab13 = new PdfPCell(new Phrase("\n\nPARA USO EXCLUSIVO DE LA COOPERATIVA", letraTabla));
                    cellcab13.Border = Rectangle.TOP_BORDER;
                    cellcab13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cellcab13.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                    cellcab13.HorizontalAlignment = Element.ALIGN_CENTER;
                    cellcab13.Colspan = 2;
                    tcab13.AddCell(cellcab13);

                    Doc.Add(tcab13);

                    DataSet dtCargoOf = null;

                    if (dstjc.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                    {
                        dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                                    + "from sifv_usuarios_sistema us, act_cargos ac "
                                                    + "where us.codigo_usuario=" + dstjc.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
                    }
                    else
                    {
                        dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                                    + "from sifv_usuarios_sistema us, act_cargos ac "
                                                    + "where us.codigo_usuario=" + dstjc.Tables[0].Rows[0]["codigo_usuario_ejecutivo"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));

                    }
                    string sCargoOf = "";
                    string sNombreUsr = "";

                    if (dtCargoOf.Tables[0].Rows.Count != 0)
                    {
                        sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                        sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
                    }


                    PdfPCell celUsoCoop = new PdfPCell(new Phrase("Declaro que se ha revisado la razonabilidad de la información proporcionada por la persona"
                    + " natural y que he verificado la documentación e información ortorgada.\n\n\n\n\n", letravalor));
                    celUsoCoop.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celUsoCoop.HorizontalAlignment = Element.ALIGN_LEFT;
                    celUsoCoop.Colspan = 2;

                    PdfPTable tfrmasUsr = new PdfPTable(2);
                    tfrmasUsr.WidthPercentage = 100;
                    tfrmasUsr.HorizontalAlignment = 0;
                    float[] widthstfrmasUsr = new float[] { .4f, .4f };
                    tfrmasUsr.SetWidths(widthstfrmasUsr);

                    PdfPCell celdFirUsr2 = new PdfPCell(new Phrase("-------------------------------------------------\n"
                    + "Nombre   :  " + sNombreUsr + "\n"
                    + "Cargo      :  " + sCargoOf, letravalorTot));
                    celdFirUsr2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdFirUsr2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tfrmasUsr.AddCell(celdFirUsr2);

                    string nombre = "";
                    if (txtNroSocio.Text == "2018")
                        nombre = "Caguana Vintimilla Jessica Gabriela";
                    else
                        nombre = dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString();

                    if (dstjc.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                    {
                        PdfPCell celdFirUsr3 = new PdfPCell(new Phrase("-------------------------------------------------\n"
                        + "Nombre   :  " + nombre + "\n"
                        + "Cargo      :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n\n\n", letravalorTot));
                        celdFirUsr3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdFirUsr3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tfrmasUsr.AddCell(celdFirUsr3);
                    }
                    else
                    {
                        DataSet dtCargoUsuario = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                    + "from sifv_usuarios_sistema us, act_cargos ac "
                                    + "where us.codigo_usuario= 16 and ac.codigo_cargo=us.codigo_cargo", out sError));
                        string sCargoUsuario = "";

                        string sNombreUsuario = "";

                        if (dtCargoOf.Tables[0].Rows.Count != 0)
                        {
                            sCargoUsuario = dtCargoUsuario.Tables[0].Rows[0]["descripcion"].ToString();
                            sNombreUsuario = dtCargoUsuario.Tables[0].Rows[0]["nombre"].ToString();
                        }

                        if (txtNroSocio.Text == "2018")
                        {
                            sNombreUsuario = "Caguana Vintimilla Jessica Gabriela";
                            sCargoUsuario = "Coordinador de Servicios Electrónicos";
                        }


                        PdfPCell celdFirUsr3 = new PdfPCell(new Phrase("-------------------------------------------------\n"
                        + "Nombre   :  " + sNombreUsuario + "\n"
                        + "Cargo      :  " + sCargoUsuario + "\n\n\n\n", letravalorTot));
                        celdFirUsr3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdFirUsr3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tfrmasUsr.AddCell(celdFirUsr3);
                    }

                    PdfPCell celUsoCoop2 = new PdfPCell(new Phrase("Fecha Impresión: " + DateTime.Now.ToString("dddd, dd MMMM/yyyy HH:mm:ss"), letravalorTot));
                    celUsoCoop2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celUsoCoop2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celUsoCoop2.Colspan = 2;
                    tfrmasUsr.AddCell(celUsoCoop2);

                    tsolIng5j.AddCell(celUsoCoop);

                    Doc.Add(tsolIng5j);
                    Doc.Add(tfrmasUsr);
                }



                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
                Doc.Close();
                string path = fic;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                    Response.TransmitFile(path);
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Error: Revise los datos. " + ex, "Atención");
                Doc.Close();
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error: Revise los datos. " + ex, "Atención");
        }

    }

    protected void btnInfoTecnico_Click(object sender, EventArgs e)
    {
        string sNombreDocumento = "";
        string sRutaArchivo = "";
        Decimal sValorTitular = 0;
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ActaTarjetaCred_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            sNombreDocumento = "ActaTarjetaCred_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";
            sRutaArchivo = fic;

            decimal sValorPeriodicidadTit = 1;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juan Carlos Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 30, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();


            //*********************TITULO******************
            try
            {
                Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLDITALIC, BaseColor.BLACK);
                Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLDITALIC, BaseColor.BLACK);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
                Font letraFO = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tTitCuadro = new PdfPTable(2);
                tTitCuadro.WidthPercentage = 100;
                tTitCuadro.HorizontalAlignment = 0;
                float[] widthsTitCuadro = new float[] { .2f, .5f };
                tTitCuadro.SetWidths(widthsTitCuadro);

                PdfPTable tTit1 = new PdfPTable(2);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .2f, .2f };
                tTit1.SetWidths(widthsTit1);

                PdfPCell celdT1 = new PdfPCell(new Phrase("\nACTA TÉCNICA DE CALIFICACIÓN DE TARJETA CRÉDITO\n", LetTitulo));
                celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdT1.UseVariableBorders = true;
                celdT1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdT1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celdT1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                celdT1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdT1.Colspan = 2;
                tTit1.AddCell(celdT1);

                celdT1 = new PdfPCell(new Phrase("FO-SE-010 V02 USO INTERNO", letraFO));
                celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celdT1.UseVariableBorders = true;
                celdT1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdT1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celdT1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdT1.Colspan = 2;
                tTit1.AddCell(celdT1);

                PdfPCell celda1 = new PdfPCell((tTit1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                celda1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celda1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celda1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                //tTitCuadro.AddCell(celda1);

                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                //imagen.BorderWidth = 0;
                //imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                //float percentage = 0.0f;
                //percentage = 100 / imagen.Width;
                //imagen.ScalePercent(percentage * 100);
                //imagen.ScaleAbsolute(150, 70);

                // iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogoCompleto.png");
                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //imagen.BorderColor = iTextSharp.text.BaseColor.YELLOW;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(75, 40);
                //imagen.ScaleAbsolute(140, 60);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
                celdaImg.UseVariableBorders = true;
                //celdaImg.BorderColor= iTextSharp.text.BaseColor.BLACK;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = 1f;
                tTitCuadro.AddCell(celdaImg);

                tTitCuadro.AddCell(celda1);
                Doc.Add(tTitCuadro);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : TITULO");
                return;
            }


            try
            {

                DataSet dsinfTec = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

                //sValorPeriodicidadTit = Convert.ToDecimal(dsinfTec.Tables[7].Rows[0]["VAL_PERIODICIDAD"].ToString());

                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
                string sGarante = " "; // dsinfTec.Tables[5].Rows.Count;

                PdfPTable tInfoBasica = new PdfPTable(6);
                tInfoBasica.WidthPercentage = 100;
                tInfoBasica.TotalWidth = page.Width - 100;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .2f, .1f, .1f, .2f, .1f, .1f };
                tInfoBasica.SetWidths(widthsInfoBasica);

                PdfPTable tCuadroInfBasic = new PdfPTable(1);
                tCuadroInfBasic.WidthPercentage = 100;
                tCuadroInfBasic.HorizontalAlignment = 0;
                float[] widthstCuadroInfBasic = new float[] { .5f };
                tCuadroInfBasic.SetWidths(widthstCuadroInfBasic);


                //----------------------------------

                PdfPCell celd2 = new PdfPCell(new Phrase("VINCULADO:  ", TipoLetraSubTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.BackgroundColor = new BaseColor(221, 235, 247);
                celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd2.Colspan = 3;
                tInfoBasica.AddCell(celd2);

                if (dsinfTec.Tables[0].Rows[0]["VINCULADO"].ToString().Trim().Equals("S"))
                {
                    PdfPCell celd3 = new PdfPCell(new Phrase("    SI ", letravalor));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.BackgroundColor = new BaseColor(221, 235, 247);
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3.Colspan = 3;
                    tInfoBasica.AddCell(celd3);
                }
                else
                {
                    PdfPCell celd3 = new PdfPCell(new Phrase("    NO ", letravalor));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.BackgroundColor = new BaseColor(221, 235, 247);
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3.Colspan = 3;
                    tInfoBasica.AddCell(celd3);
                }
                PdfPCell celd4 = new PdfPCell(new Phrase("EJECUTIVO: ", TipoLetraSubTitulo));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.BackgroundColor = new BaseColor(221, 235, 247);
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase(dsinfTec.Tables[0].Rows[0]["NOMBRE_USUARIO_EJECUTIVO"].ToString(), letravalor));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.BackgroundColor = new BaseColor(189, 215, 238);
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                celd5.Colspan = 2;
                tInfoBasica.AddCell(celd5);

                PdfPCell celdNC1 = new PdfPCell(new Phrase("FECHA:", TipoLetraSubTitulo));
                celdNC1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdNC1.BackgroundColor = new BaseColor(221, 235, 247);
                celdNC1.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celdNC1);

                if (dsinfTec.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                {
                    PdfPCell celdNC2 = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyyy"), letravalor));
                    celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC2.BackgroundColor = new BaseColor(189, 215, 238);
                    celdNC2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdNC2.Colspan = 2;
                    tInfoBasica.AddCell(celdNC2);
                }
                else
                {
                    PdfPCell celdNC2 = new PdfPCell(new Phrase(Convert.ToDateTime(dsinfTec.Tables[0].Rows[0]["fecha_solicitud"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                    celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC2.BackgroundColor = new BaseColor(189, 215, 238);
                    celdNC2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdNC2.Colspan = 2;
                    tInfoBasica.AddCell(celdNC2);
                }
                //--------------------------------

                PdfPCell celd6 = new PdfPCell(new Phrase("DEUDOR: ", TipoLetraSubTitulo));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.BackgroundColor = new BaseColor(221, 235, 247);
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase(dsinfTec.Tables[0].Rows[0]["NOMBRES"].ToString().Trim(), letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.BackgroundColor = new BaseColor(189, 215, 238);
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                celd7.Colspan = 2;
                tInfoBasica.AddCell(celd7);

                PdfPCell celd6h = new PdfPCell(new Phrase("HORA: ", TipoLetraSubTitulo));
                celd6h.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6h.BackgroundColor = new BaseColor(221, 235, 247);
                celd6h.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6h);

                if (dsinfTec.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                {
                    PdfPCell celd7h = new PdfPCell(new Phrase(System.DateTime.Now.ToString("hh:mm:ss"), letravalor));
                    celd7h.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7h.BackgroundColor = new BaseColor(189, 215, 238);
                    celd7h.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7h.Colspan = 2;
                    tInfoBasica.AddCell(celd7h);
                }
                else
                {
                    PdfPCell celd7h = new PdfPCell(new Phrase(Convert.ToDateTime(dsinfTec.Tables[0].Rows[0]["fecha_solicitud"].ToString()).ToString("hh:mm:ss"), letravalor));
                    celd7h.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd7h.BackgroundColor = new BaseColor(189, 215, 238);
                    celd7h.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7h.Colspan = 2;
                    tInfoBasica.AddCell(celd7h);
                }

                PdfPCell celd8 = new PdfPCell(new Phrase("GARANTE: ", TipoLetraSubTitulo));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.BackgroundColor = new BaseColor(221, 235, 247);
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd8);

                if (dsinfTec.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
                {
                    PdfPCell celd9 = new PdfPCell(new Phrase(dsinfTec.Tables[9].Rows[0]["NOMBRE_GARANTE"].ToString().Trim(), letravalor));
                    celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9.BackgroundColor = new BaseColor(189, 215, 238);
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9.Colspan = 2;
                    tInfoBasica.AddCell(celd9);
                }
                else
                {
                    PdfPCell celd9 = new PdfPCell(new Phrase("N/A ", letravalor));
                    celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9.BackgroundColor = new BaseColor(189, 215, 238);
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd9.Colspan = 2;
                    tInfoBasica.AddCell(celd9);
                }

                //PdfPCell celd9 = new PdfPCell(new Phrase(dsinfTec.Tables[5].Rows[0]["nombres"].ToString().Trim(), TipoLetraBold));
                //celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd9.Colspan = 3;
                //tInfoBasica.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase("AGENCIA: ", TipoLetraSubTitulo));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.BackgroundColor = new BaseColor(221, 235, 247);
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(objUse.SNomSuc, letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.BackgroundColor = new BaseColor(189, 215, 238);
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 2;
                tInfoBasica.AddCell(celd11);


                PdfPCell celda1 = new PdfPCell((tInfoBasica));
                celda1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celda1.BorderWidth = 1;
                //celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                //celda1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //celda1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                //celda1.BorderColorTop = iTextSharp.text.BaseColor.BLACK;

                tCuadroInfBasic.AddCell(celda1);
                Doc.Add(tCuadroInfBasic);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN BÁSICA");
                return;
            }
            //*********************FIN INFORMACIÓN BÁSICA********************


            //**********************CONDICIONES DEL TARJETA CREDITO*************************
            try
            {
                string sTieneGarante, sMensajeError, sEtiqueta;
                DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

                sValorTitular = Convert.ToDecimal(ds.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString());
                //sCodSectorTit = ""; //ds.Tables[2].Rows[0]["CODIGO_SECTOR_TIT"].ToString();

                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

                PdfPTable tCondiCred = new PdfPTable(6);
                tCondiCred.WidthPercentage = 100;
                tCondiCred.TotalWidth = page.Width - 90;
                tCondiCred.HorizontalAlignment = 0;
                float[] widthsCondiCred = new float[] { .2f, .1f, .1f, .2f, .1f, .1f };
                tCondiCred.SetWidths(widthsCondiCred);

                PdfPTable tCuadroCondicionCred = new PdfPTable(1);
                tCuadroCondicionCred.WidthPercentage = 100;
                tCuadroCondicionCred.HorizontalAlignment = 0;
                float[] widthstCuadroCondicionCred = new float[] { .5f };
                tCuadroCondicionCred.SetWidths(widthstCuadroCondicionCred);

                //--------------------------------

                PdfPCell celd1 = new PdfPCell(new Phrase("CUPO SOLICITADO: ", TipoLetraSubTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.BackgroundColor = new BaseColor(221, 235, 247);
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("$ " + Convert.ToDecimal(ds.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString()).ToString("##,##0.00"), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.BackgroundColor = new BaseColor(189, 215, 238);
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.Colspan = 2;
                tCondiCred.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("TIPO PAGO: ", TipoLetraSubTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.BackgroundColor = new BaseColor(221, 235, 247);
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_PAGO_DESCRIPCION"].ToString(), letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.BackgroundColor = new BaseColor(189, 215, 238);
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.Colspan = 2;
                tCondiCred.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("BIN: ", TipoLetraSubTitulo));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.BackgroundColor = new BaseColor(221, 235, 247);
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["BIN"].ToString(), letravalor));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.BackgroundColor = new BaseColor(189, 215, 238);
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                celd6.Colspan = 2;
                tCondiCred.AddCell(celd6);

                PdfPCell celd10 = new PdfPCell(new Phrase("TIPO DE COBRO: ", TipoLetraSubTitulo));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.BackgroundColor = new BaseColor(221, 235, 247);
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_COBRO_DESCRIPCION"].ToString(), letravalor));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.BackgroundColor = new BaseColor(189, 215, 238);
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11.Colspan = 2;
                tCondiCred.AddCell(celd11);

                PdfPCell celd11a = new PdfPCell(new Phrase("NUMERO SOLICITUD: ", TipoLetraSubTitulo));
                celd11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11a.BackgroundColor = new BaseColor(221, 235, 247);
                celd11a.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd11a);

                PdfPCell celd11b = new PdfPCell(new Phrase(txtNroSolicitud.Text, letravalor));
                celd11b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11b.BackgroundColor = new BaseColor(189, 215, 238);
                celd11b.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11b.Colspan = 2;
                tCondiCred.AddCell(celd11b);

                PdfPCell celbas = new PdfPCell(new Phrase("  ", TipoLetraSubTitulo));
                celbas.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celbas.BackgroundColor = new BaseColor(221, 235, 247);
                celbas.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celbas);

                PdfPCell celbas1 = new PdfPCell(new Phrase(" ", letravalor));
                celbas1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celbas1.BackgroundColor = new BaseColor(189, 215, 238);
                celbas1.HorizontalAlignment = Element.ALIGN_LEFT;
                celbas1.Colspan = 2;
                tCondiCred.AddCell(celbas1);

                if (ds.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
                {
                    PdfPCell celd13 = new PdfPCell(new Phrase("TIPO DE GARANTÍA: ", TipoLetraSubTitulo));
                    celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd13.BackgroundColor = new BaseColor(221, 235, 247);
                    celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCondiCred.AddCell(celd13);
                    //string sDescripcionGar = "";
                    //for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    //{
                    //    sDescripcionGar = sDescripcionGar + ds.Tables[1].Rows[i]["tiga_descripcion"].ToString() + "\n";
                    //}

                    PdfPCell celd14 = new PdfPCell(new Phrase(/*sDescripcionGar*/"", letravalor));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.BackgroundColor = new BaseColor(189, 215, 238);
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.Colspan = 2;
                    tCondiCred.AddCell(celd14);

                    PdfPCell celbas3 = new PdfPCell(new Phrase(" ", TipoLetraSubTitulo));
                    celbas3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celbas3.BackgroundColor = new BaseColor(221, 235, 247);
                    celbas3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCondiCred.AddCell(celbas3);

                    PdfPCell celbas4 = new PdfPCell(new Phrase(" ", letravalor));
                    celbas4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celbas4.BackgroundColor = new BaseColor(189, 215, 238);
                    celbas4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celbas4.Colspan = 2;
                    tCondiCred.AddCell(celbas4);
                }


                PdfPCell celd84 = new PdfPCell(new Phrase("CALIFICACIÓN EQUIFAX:", TipoLetraTitulo));
                celd84.BorderColor = new BaseColor(36, 113, 163);
                celd84.BackgroundColor = new BaseColor(36, 113, 163);
                celd84.HorizontalAlignment = Element.ALIGN_CENTER;
                celd84.Colspan = 6;
                tCondiCred.AddCell(celd84);

                PdfPCell celdEqx1 = new PdfPCell(new Phrase("Resultado Evaluación: ", TipoLetraSubTitulo));
                celdEqx1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdEqx1.BackgroundColor = new BaseColor(255, 242, 204);
                celdEqx1.HorizontalAlignment = Element.ALIGN_CENTER;
                celdEqx1.Colspan = 3;
                tCondiCred.AddCell(celdEqx1);

                if (ds.Tables[8].Rows[0]["SCORE_DEUDOR"].ToString().Trim().Length > 0)
                {
                    PdfPCell celdEqx2 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["SCORE_DEUDOR"].ToString(), letravalor));
                    celdEqx2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx2.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx2.Colspan = 3;
                    tCondiCred.AddCell(celdEqx2);
                }
                else
                {
                    PdfPCell celdEqx2 = new PdfPCell(new Phrase(" ", letravalor));
                    celdEqx2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx2.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx2.Colspan = 3;
                    tCondiCred.AddCell(celdEqx2);
                }

                /*PdfPCell celdEqx3 = new PdfPCell(new Phrase("Modelo: ", TipoLetraSubTitulo));
                celdEqx3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdEqx3.BackgroundColor = new BaseColor(255, 242, 204);
                celdEqx3.HorizontalAlignment = Element.ALIGN_CENTER;
                celdEqx3.Colspan = 3;
                tCondiCred.AddCell(celdEqx3);

                if (ds.Tables[8].Rows[0]["MODELO"].ToString().Trim().Length > 0)
                {
                    PdfPCell celdEqx4 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["MODELO"].ToString(), letravalor));
                    celdEqx4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx4.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx4.Colspan = 3;
                    tCondiCred.AddCell(celdEqx4);
                }
                else
                {
                    PdfPCell celdEqx4 = new PdfPCell(new Phrase(" ", letravalor));
                    celdEqx4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx4.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx4.Colspan = 3;
                    tCondiCred.AddCell(celdEqx4);
                }*/

                PdfPCell celdEqx5 = new PdfPCell(new Phrase("Segmentación: ", TipoLetraSubTitulo));
                celdEqx5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdEqx5.BackgroundColor = new BaseColor(255, 242, 204);
                celdEqx5.HorizontalAlignment = Element.ALIGN_CENTER;
                celdEqx5.Colspan = 3;
                tCondiCred.AddCell(celdEqx5);

                if (ds.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Length > 0)
                {
                    PdfPCell celdEqx6 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["SEGMENTACION"].ToString(), letravalor));
                    celdEqx6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx6.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx6.Colspan = 3;
                    tCondiCred.AddCell(celdEqx6);
                }
                else
                {
                    PdfPCell celdEqx6 = new PdfPCell(new Phrase(" ", letravalor));
                    celdEqx6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx6.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx6.Colspan = 3;
                    tCondiCred.AddCell(celdEqx6);
                }

                PdfPCell celdEqx13 = new PdfPCell(new Phrase("Tipo de Producto: ", TipoLetraSubTitulo));
                celdEqx13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdEqx13.BackgroundColor = new BaseColor(255, 242, 204);
                celdEqx13.HorizontalAlignment = Element.ALIGN_CENTER;
                celdEqx13.Colspan = 3;
                tCondiCred.AddCell(celdEqx13);

                if (ds.Tables[8].Rows[0]["MODELO_TARJETA"].ToString().Trim().Length > 0)
                {
                    PdfPCell celdEqx14 = new PdfPCell(new Phrase(ds.Tables[8].Rows[0]["MODELO_TARJETA"].ToString(), letravalor));
                    celdEqx14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx14.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx14.Colspan = 4;
                    tCondiCred.AddCell(celdEqx14);
                }
                else
                {
                    PdfPCell celdEqx14 = new PdfPCell(new Phrase(" ", letravalor));
                    celdEqx14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdEqx14.BackgroundColor = new BaseColor(255, 230, 153);
                    celdEqx14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdEqx14.Colspan = 4;
                    tCondiCred.AddCell(celdEqx14);
                }

                PdfPCell celda1b = new PdfPCell((tCondiCred));
                celda1b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celda1b.BorderWidth = 0;
                celda1b.UseVariableBorders = true;
                celda1b.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celda1b.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celda1b.BorderColorBottom = iTextSharp.text.BaseColor.BLACK; //new BaseColor(252, 228, 214);

                tCuadroCondicionCred.AddCell(celda1b);
                Doc.Add(tCuadroCondicionCred);

                //*********************FIN CONDICIONES DEL CRÉDITO******************************

                //********************  INICIO  CARACTER  ************************
                try
                {
                    PdfPTable tCuadroCaracter = new PdfPTable(1);
                    tCuadroCaracter.WidthPercentage = 100;
                    tCuadroCaracter.HorizontalAlignment = 0;
                    float[] widthstCuadroCaracter = new float[] { .5f };
                    tCuadroCaracter.SetWidths(widthstCuadroCaracter);

                    PdfPTable tTitCarac = new PdfPTable(1);
                    tTitCarac.WidthPercentage = 100;
                    tTitCarac.TotalWidth = page.Width - 90;
                    tTitCarac.HorizontalAlignment = 0;
                    float[] widthstTitCarac = new float[] { .2f, };
                    tTitCarac.SetWidths(widthstTitCarac);

                    PdfPTable tInfTecCarc = new PdfPTable(7);
                    tInfTecCarc.WidthPercentage = 100;
                    tInfTecCarc.HorizontalAlignment = 0;
                    tInfTecCarc.TotalWidth = page.Width - 90;
                    float[] widthstInfTecCarc = new float[] { .094f, .3f, .03f, .09f, .3f, .03f, .09f };
                    tInfTecCarc.SetWidths(widthstInfTecCarc);

                    decimal dPromAtrasoCrea = 0, dCuotaMayor = 0, dPromAtrasoCreaG = 0, dCuotaMayorG = 0, dNroCreditos = 0, dNroCreditosG = 0, dPromedio = 0, dPromedioG = 0, dCodigoGarrante, dCredAldia = 0, dCredAldiaG = 0;

                    DataSet dsGar = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

                    if (dsGar.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
                    {
                        DataSet dtFluFinGar = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

                        dCodigoGarrante = Convert.ToDecimal(dtFluFinGar.Tables[9].Rows[0]["codigo_socio_gar"].ToString());
                    }
                    else
                    {
                        dCodigoGarrante = 0;
                    }

                    #region titular 
                    DataSet dsCaracter1 = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select count(codigo_socio) as nro_creditos "
                                                                   + "from cred_creditos "
                                                                   + "where codigo_socio=" + txtNroSocio.Text + " and codigo_producto not in(15) and estado_cred in ('L','C')", out sError));

                    dNroCreditos = Convert.ToDecimal(dsCaracter1.Tables[0].Rows[0]["nro_creditos"].ToString());

                    DataSet dsSemaforizacionActa = (new clsSolicitudCredito((objGeneral)Session["servidor"])).SemaforizacionActaTecnica(txtNroSocio.Text, dCodigoGarrante.ToString(), out sPV_Error, out sError);

                    if (dsSemaforizacionActa.Tables[0].Rows.Count != 0)
                    {
                        dPromAtrasoCrea = Convert.ToDecimal(dsSemaforizacionActa.Tables[0].Rows[0]["atrasos_crea"].ToString());
                    }
                    else
                    {
                        dPromAtrasoCrea = 0;
                    }

                    if (dsSemaforizacionActa.Tables[1].Rows.Count != 0)
                    {
                        dCuotaMayor = Convert.ToDecimal(dsSemaforizacionActa.Tables[1].Rows[0]["cuota_mayor"].ToString());
                        dCredAldia = Convert.ToDecimal(dsSemaforizacionActa.Tables[1].Rows[0]["cred_aldia"].ToString());
                    }
                    else
                    {
                        dCuotaMayor = 0;
                    }
                    #endregion

                    #region garantia 
                    DataSet dsCaracterG = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select count(codigo_socio) as nro_creditos "
                                                                   + "from cred_creditos "
                                                                   + "where codigo_socio=" + dCodigoGarrante + " and codigo_producto not in(15) and estado_cred in ('L','C')", out sError));

                    dNroCreditosG = Convert.ToDecimal(dsCaracter1.Tables[0].Rows[0]["nro_creditos"].ToString());



                    if (dsSemaforizacionActa.Tables[3].Rows.Count != 0)
                    {
                        dPromAtrasoCreaG = Convert.ToDecimal(dsSemaforizacionActa.Tables[3].Rows[0]["atrasos_crea"].ToString());
                    }
                    else
                    {
                        dPromAtrasoCreaG = 0;
                    }

                    if (dsSemaforizacionActa.Tables[4].Rows.Count != 0)
                    {
                        dCuotaMayorG = Convert.ToDecimal(dsSemaforizacionActa.Tables[4].Rows[0]["cuota_mayor"].ToString());
                        dCredAldiaG = Convert.ToDecimal(dsSemaforizacionActa.Tables[4].Rows[0]["cred_aldia"].ToString());
                    }
                    else
                    {
                        dCuotaMayorG = 0;
                    }
                    #endregion

                    if (dsGar.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S")) // CON GARANTIAS >> TITULAR Y GARANTE
                    {
                        PdfPCell celtitCar = new PdfPCell(new Phrase(" ", letravalor));
                        celtitCar.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celtitCar.BackgroundColor = new BaseColor(36, 113, 163);
                        celtitCar.HorizontalAlignment = Element.ALIGN_CENTER;
                        tTitCarac.AddCell(celtitCar);

                        PdfPCell clCarac0 = new PdfPCell(new Phrase("ANALISIS DE LAS 5 C'S", TipoLetraTitulo));
                        clCarac0.BorderColor = new BaseColor(36, 113, 163);
                        clCarac0.BackgroundColor = new BaseColor(36, 113, 163);
                        clCarac0.HorizontalAlignment = Element.ALIGN_CENTER;
                        clCarac0.Colspan = 7;
                        tInfTecCarc.AddCell(clCarac0);

                        PdfPCell celCarac0 = new PdfPCell(new Phrase("Titular", letravalor));
                        celCarac0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCarac0.BackgroundColor = new BaseColor(226, 239, 218);
                        celCarac0.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        celCarac0.HorizontalAlignment = Element.ALIGN_CENTER;
                        celCarac0.Colspan = 4;
                        tInfTecCarc.AddCell(celCarac0);

                        PdfPCell celCarac0a = new PdfPCell(new Phrase("Garante", letravalor));
                        celCarac0a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCarac0a.BackgroundColor = new BaseColor(226, 239, 218);
                        celCarac0a.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                        celCarac0a.HorizontalAlignment = Element.ALIGN_CENTER;
                        celCarac0a.Colspan = 3;
                        tInfTecCarc.AddCell(celCarac0a);

                        PdfPCell celCarac = new PdfPCell(new Phrase("\n\n CARÁCTER  ", letravalor));
                        celCarac.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCarac.BackgroundColor = new BaseColor(226, 239, 218);
                        celCarac.VerticalAlignment = Element.ALIGN_CENTER;
                        //celCarac.Rotation = -270;
                        celCarac.Rowspan = 3;
                        tInfTecCarc.AddCell(celCarac);

                        ///NUMERO CREDITOS OTORGADOS TITULAR
                        PdfPCell celCarac8 = new PdfPCell(new Phrase("No. de Créditos Otorgados", letravalor));
                        celCarac8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCarac8.BackgroundColor = new BaseColor(226, 239, 218);
                        celCarac8.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCarac8.Colspan = 2;
                        tInfTecCarc.AddCell(celCarac8);


                        if (Convert.ToDecimal(dNroCreditos) == 0)
                        {
                            PdfPCell celCarac9 = new PdfPCell(new Phrase(" 0", letravalor));
                            celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCarac9.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCarac9);
                        }
                        else
                        {
                            PdfPCell celCarac9 = new PdfPCell(new Phrase(" " + dNroCreditos, letravalor));
                            celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCarac9.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCarac9);
                        }

                        ///NUMERO DE CREDITOS OTORGADOS GARANTE
                        PdfPCell celCaracA = new PdfPCell(new Phrase("No. de Créditos Otorgados", letravalor));
                        celCaracA.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracA.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracA.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracA.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracA);

                        if (Convert.ToDecimal(dNroCreditosG) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
                            {
                                PdfPCell celCaracB = new PdfPCell(new Phrase(" " + dNroCreditosG, letravalor));
                                celCaracB.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracB.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracB);
                            }
                            else
                            {
                                PdfPCell celCaracB = new PdfPCell(new Phrase(" ", letravalor));
                                celCaracB.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracB.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracB);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracB = new PdfPCell(new Phrase(" " + dNroCreditosG, letravalor));
                            celCaracB.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracB.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCaracB);
                        }
                        ///
                        ///PROMEDIO DE ATRASOS TITULAR
                        PdfPCell celCaracC = new PdfPCell(new Phrase("Promedio de Atrasos en CREA", letravalor));
                        celCaracC.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracC.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracC.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracC.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracC);


                        if (Convert.ToDecimal(dPromAtrasoCrea) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
                            {
                                PdfPCell celCaracD = new PdfPCell(new Phrase(" " + dPromAtrasoCrea, letravalor));
                                celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracD);
                            }
                            else
                            {
                                PdfPCell celCaracD = new PdfPCell(new Phrase(" 0", letravalor));
                                celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracD);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracD = new PdfPCell(new Phrase(" " + dPromAtrasoCrea, letravalor));
                            celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCaracD);
                        }

                        ///PROMEDIO DE ATRASOS GARANTE
                        PdfPCell celCaracE = new PdfPCell(new Phrase("Promedio de Atrasos en CREA", letravalor));
                        celCaracE.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracE.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracE.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracE.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracE);

                        if (Convert.ToDecimal(dPromAtrasoCreaG) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
                            {
                                PdfPCell celCaracF = new PdfPCell(new Phrase(" " + dPromAtrasoCreaG, letravalor));
                                celCaracF.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracF.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracF);
                            }
                            else
                            {
                                PdfPCell celCaracF = new PdfPCell(new Phrase(" 0", letravalor));
                                celCaracF.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracF.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracF);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracF = new PdfPCell(new Phrase(" " + dPromAtrasoCreaG, letravalor));
                            celCaracF.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracF.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCaracF);
                        }

                        ///CUOTA CON MAYOR MORA TITULAR
                        PdfPCell celCaracG = new PdfPCell(new Phrase("Cuota con mayor mora en días", letravalor));
                        celCaracG.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracG.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracG.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracG.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracG);

                        if (Convert.ToDecimal(dCuotaMayor) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
                            {
                                PdfPCell celCaracH = new PdfPCell(new Phrase(" " + dCuotaMayor, letravalor));
                                celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracH);
                            }
                            else
                            {
                                PdfPCell celCaracH = new PdfPCell(new Phrase(" 0", letravalor));
                                celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracH);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracH = new PdfPCell(new Phrase(" " + dCuotaMayor, letravalor));
                            celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCaracH);
                        }

                        ///CUOTA CON MAYOR MORA EN DIAS GARANTE
                        PdfPCell celCaracI = new PdfPCell(new Phrase("Cuota con mayor mora en días", letravalor));  //Garante
                        celCaracI.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracI.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracI.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracI.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracI);

                        if (Convert.ToDecimal(dCuotaMayorG) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldiaG) == 0 && Convert.ToDecimal(dNroCreditosG) >= 1)
                            {
                                PdfPCell celCaracJ = new PdfPCell(new Phrase(" " + dCuotaMayorG, letravalor));
                                celCaracJ.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracJ.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracJ);
                            }
                            else
                            {
                                PdfPCell celCaracJ = new PdfPCell(new Phrase(" 0", letravalor));
                                celCaracJ.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracJ.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfTecCarc.AddCell(celCaracJ);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracJ = new PdfPCell(new Phrase(" " + dCuotaMayorG, letravalor));
                            celCaracJ.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracJ.HorizontalAlignment = Element.ALIGN_LEFT;
                            tInfTecCarc.AddCell(celCaracJ);
                        }

                    }
                    else ////SIN GARANTIAS >> SOLO TITULAR
                    {
                        PdfPCell celtitCar = new PdfPCell(new Phrase(" ", letravalor));
                        celtitCar.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celtitCar.BackgroundColor = new BaseColor(36, 113, 163);
                        celtitCar.HorizontalAlignment = Element.ALIGN_CENTER;
                        tTitCarac.AddCell(celtitCar);

                        PdfPCell celCarac0 = new PdfPCell(new Phrase("ANALISIS DE LAS 5 C'S", TipoLetraTitulo));
                        celCarac0.BorderColor = new BaseColor(36, 113, 163);
                        celCarac0.BackgroundColor = new BaseColor(36, 113, 163);
                        celCarac0.HorizontalAlignment = Element.ALIGN_CENTER;
                        celCarac0.Colspan = 7;
                        tInfTecCarc.AddCell(celCarac0);

                        PdfPCell celCarac = new PdfPCell(new Phrase("\n\n CARÁCTER  ", letravalor));
                        celCarac.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCarac.BackgroundColor = new BaseColor(226, 239, 218);
                        celCarac.HorizontalAlignment = Element.ALIGN_CENTER;
                        //celCarac.Rotation = -270;
                        celCarac.Rowspan = 3;
                        tInfTecCarc.AddCell(celCarac);

                        PdfPCell celCarac1a = new PdfPCell(new Phrase("No. de Créditos Otorgados", letravalor));
                        celCarac1a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCarac1a.BackgroundColor = new BaseColor(226, 239, 218);
                        celCarac1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCarac1a.Colspan = 2;
                        tInfTecCarc.AddCell(celCarac1a);

                        if (Convert.ToDecimal(dNroCreditos) == 0)
                        {
                            PdfPCell celCarac9 = new PdfPCell(new Phrase(" 0", letravalor));
                            celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCarac9.HorizontalAlignment = Element.ALIGN_LEFT;
                            celCarac9.Colspan = 5;
                            tInfTecCarc.AddCell(celCarac9);
                        }
                        else
                        {
                            PdfPCell celCarac9 = new PdfPCell(new Phrase(" " + dNroCreditos, letravalor));
                            celCarac9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCarac9.HorizontalAlignment = Element.ALIGN_LEFT;
                            celCarac9.Colspan = 5;
                            tInfTecCarc.AddCell(celCarac9);
                        }

                        PdfPCell celCaracC = new PdfPCell(new Phrase("Promedio de Atrasos en CREA", letravalor));
                        celCaracC.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracC.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracC.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracC.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracC);

                        if (Convert.ToDecimal(dPromAtrasoCrea) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
                            {
                                PdfPCell celCaracD = new PdfPCell(new Phrase(" " + dPromAtrasoCrea, letravalor));
                                celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
                                celCaracD.Colspan = 5;
                                tInfTecCarc.AddCell(celCaracD);
                            }
                            else
                            {
                                PdfPCell celCaracD = new PdfPCell(new Phrase(" 0", letravalor));
                                celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
                                celCaracD.Colspan = 5;
                                tInfTecCarc.AddCell(celCaracD);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracD = new PdfPCell(new Phrase(" " + dPromAtrasoCrea, letravalor));
                            celCaracD.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracD.HorizontalAlignment = Element.ALIGN_LEFT;
                            celCaracD.Colspan = 5;
                            tInfTecCarc.AddCell(celCaracD);
                        }


                        PdfPCell celCaracG = new PdfPCell(new Phrase("Cuota con mayor mora en días", letravalor));
                        celCaracG.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celCaracG.BackgroundColor = new BaseColor(226, 239, 218);
                        celCaracG.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celCaracG.Colspan = 2;
                        tInfTecCarc.AddCell(celCaracG);


                        if (Convert.ToDecimal(dCuotaMayor) == 0)
                        {
                            if (Convert.ToDecimal(dCredAldia) == 0 && Convert.ToDecimal(dNroCreditos) >= 1)
                            {
                                PdfPCell celCaracH = new PdfPCell(new Phrase(" " + dCuotaMayor, letravalor));
                                celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
                                celCaracH.Colspan = 5;
                                tInfTecCarc.AddCell(celCaracH);
                            }
                            else
                            {
                                PdfPCell celCaracH = new PdfPCell(new Phrase(" 0", letravalor));
                                celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
                                celCaracH.Colspan = 5;
                                tInfTecCarc.AddCell(celCaracH);
                            }
                        }
                        else
                        {
                            PdfPCell celCaracH = new PdfPCell(new Phrase(" " + dCuotaMayor, letravalor));
                            celCaracH.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celCaracH.HorizontalAlignment = Element.ALIGN_LEFT;
                            celCaracH.Colspan = 5;
                            tInfTecCarc.AddCell(celCaracH);
                        }

                    }

                    PdfPCell celdaCar = new PdfPCell((tInfTecCarc));
                    celdaCar.BorderColor = new BaseColor(36, 113, 163);
                    celdaCar.UseVariableBorders = true;
                    celdaCar.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                    celdaCar.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celdaCar.BorderWidth = 0;

                    tCuadroCaracter.AddCell(celdaCar);
                    Doc.Add(tCuadroCaracter);
                }
                catch { }

                //********************   FIN CARCACTER   ************************

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ACTA CREDITO");
                return;
            }
            //****************************FIN INFORMACIÓN DEUDOR************************


            //***************************SITUACION FINANCIERA ECONIMICA*************

            /// **************************  COLATERAL *************************************

            string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;

            string sCodigoSocioGarante1, sCedulaGarante1, sTotalActivos1, sTotalPasivos1, sTotalIngresos = "", sTotalEgresos1, sTotalImgMenosGastos1, sPatrimonio1;
            string Mensaje;
            decimal sTotCasa = 0, dIngresos = 0, dEgresos = 0, sTotVehiculo = 0, sTotInversiones = 0, sTotTerreno = 0, sCompromisoCentralTit = 0, dPensionesAlimenticiasTitular = 0;


            DataSet dtFluFin = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

            for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
            {
                if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.05"))// || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
                {
                    sTotTerreno = sTotTerreno + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                }

                if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
                {
                    sTotCasa = sTotCasa + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                }

                if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.07"))
                {
                    sTotVehiculo = sTotVehiculo + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                }

                //1.01.02.001
                if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.05")//|| dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.06" || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.07")
                {
                    if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.06")
                    {
                        if (dtFluFin.Tables[4].Rows[i]["CUE_CODIGO"].ToString() != "1.02.07")
                        {
                            sTotInversiones = sTotInversiones + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                        }
                    }
                }
            }

            for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
            {
                if (dtFluFin.Tables[3].Rows[i]["CODIGO"].ToString().Equals("5.08"))// || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
                {
                    sCompromisoCentralTit = sCompromisoCentralTit + Convert.ToDecimal(dtFluFin.Tables[3].Rows[i]["VALOR"].ToString());
                }

                if (dtFluFin.Tables[3].Rows[i]["CODIGO"].ToString().Equals("5.12"))//--PENSIONES ALIMENTICIAS TITULAR
                {
                    dPensionesAlimenticiasTitular = Convert.ToDecimal(dtFluFin.Tables[3].Rows[i]["VALOR"].ToString());
                }
            }


            DataSet dsGar1 = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);

            decimal sTotCasaG = 0, sTotVehiculoG = 0, sTotInversionesG = 0, sTotTerrenoG = 0, sCompromisoCentralGar = 0;

            DataSet dtFluFinG = null;
            string sPatrimonioG1 = "", sIngresosG1 = "", sEgresosG1 = "", sActivosG1 = "", sPasivosG1 = "";

            if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
            {
                dtFluFinG = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, dtFluFin.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), out sActivosG1, out sPasivosG1,
                                                                       out sPatrimonioG1, out sIngresosG1, out sEgresosG1, out sError);

                for (int i = 0; i < dtFluFinG.Tables[0].Rows.Count; i++)
                {
                    if (dtFluFinG.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.05"))
                    {
                        sTotTerrenoG = sTotTerrenoG + Convert.ToDecimal(dtFluFinG.Tables[0].Rows[i]["VALOR"].ToString());
                    }

                    if (dtFluFinG.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
                    {
                        sTotCasaG = sTotCasaG + Convert.ToDecimal(dtFluFinG.Tables[0].Rows[i]["VALOR"].ToString());
                    }

                    if (dtFluFinG.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.07"))
                    {
                        sTotVehiculoG = sTotVehiculoG + Convert.ToDecimal(dtFluFinG.Tables[0].Rows[i]["VALOR"].ToString());
                    }

                    if (dtFluFinG.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.05")
                    {
                        if (dtFluFinG.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.06")
                        {
                            if (dtFluFinG.Tables[0].Rows[i]["CUE_CODIGO"].ToString() != "1.02.07")
                            {
                                sTotInversionesG = sTotInversionesG + Convert.ToDecimal(dtFluFinG.Tables[0].Rows[i]["VALOR"].ToString());
                            }
                        }
                    }
                }

                for (int i = 0; i < dtFluFinG.Tables[3].Rows.Count; i++)
                {
                    if (dtFluFinG.Tables[3].Rows[i]["CODIGO"].ToString().Equals("5.08"))// || dtFluFin.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Equals("1.02.06"))
                    {
                        sCompromisoCentralGar = sCompromisoCentralGar + Convert.ToDecimal(dtFluFinG.Tables[3].Rows[i]["VALOR_EGRESO"].ToString());
                    }
                }

            }
            Font letraColateral = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
            Font letraColateralRojo = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD, BaseColor.RED);

            PdfPTable tCuadroColateral = new PdfPTable(1);
            tCuadroColateral.WidthPercentage = 100;
            tCuadroColateral.HorizontalAlignment = 0;
            float[] widthstCuadroColateral = new float[] { .5f };
            tCuadroColateral.SetWidths(widthstCuadroColateral);

            PdfPTable tColateral = new PdfPTable(7);
            tColateral.WidthPercentage = 100;
            tColateral.TotalWidth = page.Width - 90;
            tColateral.HorizontalAlignment = 0;
            float[] widthstColateral = new float[] { .09f, .2f, .1f, .2f, .1f, .1f, .1f };
            tColateral.SetWidths(widthstColateral);

            PdfPCell celCol = new PdfPCell(new Phrase("\n\nCOLATERAL TITULAR", letraColateral));
            celCol.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol.BackgroundColor = new BaseColor(226, 239, 218);
            celCol.HorizontalAlignment = Element.ALIGN_CENTER;
            celCol.VerticalAlignment = Element.ALIGN_CENTER;
            celCol.Rowspan = 3;
            tColateral.AddCell(celCol);


            PdfPCell celCol1 = new PdfPCell(new Phrase("CASA : ", letraColateral));
            celCol1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol1.BackgroundColor = new BaseColor(226, 239, 218);
            celCol1.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol1);

            PdfPCell celCol2 = new PdfPCell(new Phrase("$  " + sTotCasa.ToString("###,##0.00"), letraColateral));
            celCol2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol2.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol2);

            PdfPCell celCol3 = new PdfPCell(new Phrase("OTRO: ", letraColateral));
            celCol3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol3.BackgroundColor = new BaseColor(226, 239, 218);
            celCol3.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol3);

            PdfPCell celCol4 = new PdfPCell(new Phrase("$  " + sTotInversiones.ToString("###,##0.00"), letraColateral));
            celCol4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol4.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol4);

            PdfPCell celCol5 = new PdfPCell(new Phrase(" ", letraColateral));
            celCol5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol5.BackgroundColor = new BaseColor(226, 239, 218);
            celCol5.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol5);

            PdfPCell celCol6 = new PdfPCell(new Phrase(" ", letraColateral));
            celCol6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol6.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol6);

            PdfPCell celCol7 = new PdfPCell(new Phrase("VEHICULO : ", letraColateral));
            celCol7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol7.BackgroundColor = new BaseColor(226, 239, 218);
            celCol7.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol7);

            PdfPCell celCol8 = new PdfPCell(new Phrase("$ " + sTotVehiculo.ToString("###,##0.00"), letraColateral));
            celCol8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol8.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol8);

            PdfPCell celCol9 = new PdfPCell(new Phrase("OTRO: ", letraColateral));
            celCol9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol9.BackgroundColor = new BaseColor(226, 239, 218);
            celCol9.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol9);

            PdfPCell celCol10 = new PdfPCell(new Phrase(" ", letraColateral));
            celCol10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol10.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol10);

            PdfPCell celCol11 = new PdfPCell(new Phrase(" ", letraColateral));
            celCol11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol11.BackgroundColor = new BaseColor(226, 239, 218);
            celCol11.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol11);

            PdfPCell celCol12 = new PdfPCell(new Phrase(" ", letraColateral));
            celCol12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol12.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol12);

            PdfPCell celCol7a = new PdfPCell(new Phrase("TERRENO : ", letraColateral));
            celCol7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol7a.BackgroundColor = new BaseColor(226, 239, 218);
            celCol7a.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol7a);

            PdfPCell celCol8a = new PdfPCell(new Phrase("$ " + sTotTerreno.ToString("###,##0.00"), letraColateral));
            celCol8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol8a.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol8a);

            PdfPCell celCol9a = new PdfPCell(new Phrase("OTRO: ", letraColateral));
            celCol9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol9a.BackgroundColor = new BaseColor(226, 239, 218);
            celCol9a.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol9a);

            PdfPCell celCol10a = new PdfPCell(new Phrase(" ", letraColateral));
            celCol10a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol10a.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol10a);

            PdfPCell celCol11a = new PdfPCell(new Phrase(" ", letraColateral));
            celCol11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCol11a.BackgroundColor = new BaseColor(226, 239, 218);
            celCol11.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCol11a);

            PdfPCell celCol12a = new PdfPCell(new Phrase(" ", letraColateral));
            celCol12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
            celCol12a.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCol12a);

            if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
            {

                PdfPCell celColG = new PdfPCell(new Phrase("\n\nCOLATERAL GARANTE", letraColateral));
                celColG.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG.BackgroundColor = new BaseColor(226, 239, 218);
                celColG.HorizontalAlignment = Element.ALIGN_CENTER;
                celColG.VerticalAlignment = Element.ALIGN_CENTER;
                celColG.Rowspan = 3;
                tColateral.AddCell(celColG);

                PdfPCell celColG1 = new PdfPCell(new Phrase("CASA : ", letraColateral));
                celColG1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG1.BackgroundColor = new BaseColor(226, 239, 218);
                celColG1.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG1);

                PdfPCell celColG2 = new PdfPCell(new Phrase("$  " + sTotCasaG.ToString("###,##0.00"), letraColateral));
                celColG2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG2.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG2);

                PdfPCell celColG3 = new PdfPCell(new Phrase("OTRO: ", letraColateral));
                celColG3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG3.BackgroundColor = new BaseColor(226, 239, 218);
                celColG3.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG3);

                PdfPCell celColG4 = new PdfPCell(new Phrase("$  " + sTotInversionesG.ToString("###,##0.00"), letraColateral));
                celColG4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG4.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG4);

                PdfPCell celColG5 = new PdfPCell(new Phrase(" ", letraColateral));
                celColG5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG5.BackgroundColor = new BaseColor(226, 239, 218);
                celColG5.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG5);

                PdfPCell celColG6 = new PdfPCell(new Phrase(" ", letraColateral));
                celColG6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG6.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG6);

                PdfPCell celColG7 = new PdfPCell(new Phrase("VEHICULO : ", letraColateral));
                celColG7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG7.BackgroundColor = new BaseColor(226, 239, 218);
                celColG7.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG7);

                PdfPCell celColG8 = new PdfPCell(new Phrase("$  " + sTotVehiculoG.ToString("###,##0.00"), letraColateral));
                celColG8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG8.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG8);

                PdfPCell celColG9 = new PdfPCell(new Phrase("OTRO: ", letraColateral));
                celColG9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG9.BackgroundColor = new BaseColor(226, 239, 218);
                celColG9.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG9);

                PdfPCell celColG10 = new PdfPCell(new Phrase(" ", letraColateral));
                celColG10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG10);

                PdfPCell celColG11 = new PdfPCell(new Phrase(" ", letraColateral));
                celColG11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG11.BackgroundColor = new BaseColor(226, 239, 218);
                celColG11.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG11);

                PdfPCell celColG12 = new PdfPCell(new Phrase(" ", letraColateral));
                celColG12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG12.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG12);

                PdfPCell celColG7a = new PdfPCell(new Phrase("TERRENO : ", letraColateral));
                celColG7a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG7a.BackgroundColor = new BaseColor(226, 239, 218);
                celColG7a.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG7a);

                PdfPCell celColG8a = new PdfPCell(new Phrase("$  " + sTotTerrenoG.ToString("###,##0.00"), letraColateral));
                celColG8a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG8a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG8a);

                PdfPCell celColG9a = new PdfPCell(new Phrase("OTRO: ", letraColateral));
                celColG9a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG9a.BackgroundColor = new BaseColor(226, 239, 218);
                celColG9a.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG9a);

                PdfPCell celColG10a = new PdfPCell(new Phrase(" ", letraColateral));
                celColG10a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG10a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG10a);

                PdfPCell celColG11a = new PdfPCell(new Phrase(" ", letraColateral));
                celColG11a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celColG11a.BackgroundColor = new BaseColor(226, 239, 218);
                celColG11a.HorizontalAlignment = Element.ALIGN_CENTER;
                tColateral.AddCell(celColG11a);

                PdfPCell celColG12a = new PdfPCell(new Phrase(" ", letraColateral));
                celColG12a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCol2.BackgroundColor = new BaseColor(226, 239, 218);
                celColG12a.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celColG12a);

            }


            PdfPCell celCap = new PdfPCell(new Phrase("\n\nCAPACIDAD", letraColateral));
            celCap.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap.BackgroundColor = new BaseColor(226, 239, 218);
            celCap.VerticalAlignment = Element.ALIGN_MIDDLE;
            celCap.VerticalAlignment = Element.ALIGN_CENTER;
            celCap.Rowspan = 4;
            tColateral.AddCell(celCap);

            PdfPCell celCap1 = new PdfPCell(new Phrase("TITULAR", letraColateral));
            celCap1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap1.BackgroundColor = new BaseColor(226, 239, 218);
            celCap1.Colspan = 2;
            celCap1.HorizontalAlignment = Element.ALIGN_CENTER;
            tColateral.AddCell(celCap1);

            if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
            {
                PdfPCell celCap2 = new PdfPCell(new Phrase("GARANTE", letraColateral));
                celCap2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap2.BackgroundColor = new BaseColor(226, 239, 218);
                celCap2.HorizontalAlignment = Element.ALIGN_CENTER;
                celCap2.Colspan = 2;
                tColateral.AddCell(celCap2);
            }
            else
            {
                PdfPCell celCap2 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap2.BackgroundColor = new BaseColor(226, 239, 218);
                celCap2.HorizontalAlignment = Element.ALIGN_CENTER;
                celCap2.Colspan = 2;
                tColateral.AddCell(celCap2);
            }

            PdfPCell celCap3 = new PdfPCell(new Phrase(" ", letraColateral));
            celCap3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap3.BackgroundColor = new BaseColor(226, 239, 218);
            celCap3.HorizontalAlignment = Element.ALIGN_CENTER;
            celCap3.Colspan = 2;
            tColateral.AddCell(celCap3);

            PdfPCell celCap4 = new PdfPCell(new Phrase("Ingresos:", letraColateral));
            celCap4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap4.BackgroundColor = new BaseColor(226, 239, 218);
            celCap4.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCap4);

            for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
            {
                dIngresos = dIngresos + Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
            }

            decimal IngresoXPeriodicidad = dIngresos * sValorPeriodicidadTit;
            PdfPCell celCap5 = new PdfPCell(new Phrase(Convert.ToDecimal(IngresoXPeriodicidad).ToString("###,##0.00"), letraColateral));
            celCap5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
            celCap5.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCap5);

            decimal IngresoXPeriodicidadGar = 0;

            if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
            {
                PdfPCell celCap6 = new PdfPCell(new Phrase("Ingresos:", letraColateral));
                celCap6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap6.BackgroundColor = new BaseColor(226, 239, 218);
                celCap6.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap6);

                IngresoXPeriodicidadGar = Convert.ToDecimal(sIngresosG1) * sValorPeriodicidadTit;
                PdfPCell celCap7 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(IngresoXPeriodicidadGar).ToString("###,##0.00"), letraColateral));
                celCap7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap7);
            }
            else
            {
                PdfPCell celCap6 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap6.BackgroundColor = new BaseColor(226, 239, 218);
                celCap6.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap6);

                PdfPCell celCap7 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap7);
            }

            decimal dDsiponibleTit = 0;
            string dPorcentajeTit = "", IngresosTit = "";
            decimal sValorCuotaCapacidadTit = 0;
            //IngresosTit = sIngresos;

            //IngresosTit = Convert.ToDecimal(Convert.ToDecimal(IngresoXPeriodicidad) - dPensionesAlimenticiasTitular).ToString();
            decimal dDsiponible1 = (dIngresos - sCompromisoCentralTit) / 2;
            sValorCuotaCapacidadTit = Convert.ToDecimal(dDsiponible1) - Convert.ToDecimal(sValorTitular);

            sCompromisoCentralTit = sCompromisoCentralTit * sValorPeriodicidadTit;


            if (sValorCuotaCapacidadTit > 0)
            {
                PdfPCell celCap8 = new PdfPCell(new Phrase("   "/*" TITULAR : " + sValorCuotaCapacidadTit*/, letraColateral));
                celCap8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap8.BackgroundColor = new BaseColor(226, 239, 218);
                celCap8.HorizontalAlignment = Element.ALIGN_LEFT;
                celCap8.Colspan = 2;
                tColateral.AddCell(celCap8);
            }
            else
            {
                PdfPCell celCap8 = new PdfPCell(new Phrase("    "/*"TITULAR : " + sValorCuotaCapacidadTit*/, letraColateralRojo));
                celCap8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap8.BackgroundColor = new BaseColor(226, 239, 218);
                celCap8.HorizontalAlignment = Element.ALIGN_LEFT;
                celCap8.Colspan = 2;
                tColateral.AddCell(celCap8);

            }

            //--COMPROMISO CENTRAL
            PdfPCell celCap9 = new PdfPCell(new Phrase("Compromiso Central:", letraColateral));
            celCap9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap9.BackgroundColor = new BaseColor(226, 239, 218);
            celCap9.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCap9);

            if (dtFluFin.Tables[3].Rows.Count != 0)
            {
                //sCompromisoCentralTit = sCompromisoCentralTit * sValorPeriodicidadTit;
                //PdfPCell celCap10 = new PdfPCell(new Phrase(dsEquifax1.Tables[0].Rows[0]["comp_central_titular"].ToString(), letraColateral));
                PdfPCell celCap10 = new PdfPCell(new Phrase(Convert.ToDecimal(sCompromisoCentralTit).ToString("###,##0.00"), letraColateral));
                celCap10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap10);
            }
            else
            {

                PdfPCell celCap10 = new PdfPCell(new Phrase("0", letraColateral));
                celCap10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap10);
            }

            if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
            {
                if (sCompromisoCentralGar > 0)
                {

                    PdfPCell celCap11 = new PdfPCell(new Phrase("Compromiso Central:", letraColateral));
                    celCap11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celCap11.BackgroundColor = new BaseColor(226, 239, 218);
                    celCap11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tColateral.AddCell(celCap11);
                    sCompromisoCentralGar = sCompromisoCentralGar * sValorPeriodicidadTit;
                    //PdfPCell celCap12 = new PdfPCell(new Phrase(dsEquifax1.Tables[0].Rows[0]["comp_central_garante"].ToString(), letraColateral));
                    PdfPCell celCap12 = new PdfPCell(new Phrase(Convert.ToDecimal(sCompromisoCentralGar).ToString("###,##0.00"), letraColateral));
                    celCap12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                    celCap12.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tColateral.AddCell(celCap12);
                }
                else
                {
                    PdfPCell celCap11 = new PdfPCell(new Phrase("Compromiso Central:", letraColateral));
                    celCap11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celCap11.BackgroundColor = new BaseColor(226, 239, 218);
                    celCap11.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tColateral.AddCell(celCap11);

                    PdfPCell celCap12 = new PdfPCell(new Phrase("0.00", letraColateral));
                    celCap12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                    celCap12.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tColateral.AddCell(celCap12);
                }
            }
            else
            {
                PdfPCell celCap11 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap11.BackgroundColor = new BaseColor(226, 239, 218);
                celCap11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap11);

                PdfPCell celCap12 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap12.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap12);
            }

            PdfPCell celCap13 = new PdfPCell(new Phrase(" ", letraColateralRojo));
            celCap13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap13.BackgroundColor = new BaseColor(226, 239, 218);
            celCap13.HorizontalAlignment = Element.ALIGN_LEFT;
            //celCap13.Colspan = 2;
            tColateral.AddCell(celCap13);

            PdfPCell celCap131 = new PdfPCell(new Phrase(" ", letraColateralRojo));
            celCap131.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap131.BackgroundColor = new BaseColor(226, 239, 218);
            celCap131.HorizontalAlignment = Element.ALIGN_LEFT;
            //celCap131.Colspan = 2;
            tColateral.AddCell(celCap131);

            //----DISPONIBLE TITULAR---

            PdfPCell celCap14 = new PdfPCell(new Phrase("Disponible:", letraColateral));
            celCap14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap14.BackgroundColor = new BaseColor(226, 239, 218);
            celCap14.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCap14);

            decimal dDsiponible = 0, dCompCentral = 0;
            string dPorcentaje = "0";
            string dPorcentajeG = "";

            sIngresos = Convert.ToDecimal(Convert.ToDecimal(IngresoXPeriodicidad) - dPensionesAlimenticiasTitular).ToString();
            if (dtFluFin.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Equals("RECHAZAR"))
            {
                dPorcentaje = "0.00";
            }
            if (dtFluFin.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Equals("ANALISTA SIN INFORMACION"))
            {
                dPorcentaje = "0.20";
            }
            if (dtFluFin.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Equals("ANALISTA"))
            {
                dPorcentaje = "0.25";
            }
            if (dtFluFin.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Equals("A"))
            {
                dPorcentaje = "0.30";
            }
            if (dtFluFin.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Equals("AA"))
            {
                dPorcentaje = "0.35";
            }
            if (dtFluFin.Tables[8].Rows[0]["SEGMENTACION"].ToString().Trim().Equals("AAA"))
            {
                dPorcentaje = "0.40";
            }

            dDsiponible = (Convert.ToDecimal(IngresoXPeriodicidad) - sCompromisoCentralTit) * Convert.ToDecimal(dPorcentaje);

            PdfPCell celCap15 = new PdfPCell(new Phrase("$  " + dDsiponible.ToString("###,##0.00"), letraColateral));
            celCap15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
            celCap15.HorizontalAlignment = Element.ALIGN_RIGHT;
            tColateral.AddCell(celCap15);
            //---------------

            if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))
            {
                decimal dDsiponibleG = 0, dCompCentralG = 0;
                //if (dsEquifax1.Tables[0].Rows.Count != 0)
                //{
                //    dCompCentralG = Convert.ToDecimal(dsEquifax1.Tables[0].Rows[0]["comp_central_garante"].ToString());
                //}

                //dDsiponibleG = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) / 2;

                PdfPCell celCap16 = new PdfPCell(new Phrase("Disponible:", letraColateral));
                celCap16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap16.BackgroundColor = new BaseColor(226, 239, 218);
                celCap16.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap16);

                //if (sCodSectorGar == "A01" || sCodSectorGar == "A02" || sCodSectorGar == "A03")//--Solo micro y ganaderia 80% actividad economica socios garantes
                //{
                //    dPorcentajeG = Convert.ToDecimal(0.8).ToString();
                //    dDsiponibleG = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) * Convert.ToDecimal(dPorcentajeG);
                //}
                //else//--60%
                //{
                //    dPorcentajeG = Convert.ToDecimal(0.6).ToString();
                //    dDsiponibleG = (Convert.ToDecimal(IngresoXPeriodicidadGar) - sCompromisoCentralGar) * Convert.ToDecimal(dPorcentajeG);
                //}

                PdfPCell celCap17 = new PdfPCell(new Phrase("$  " + dDsiponibleG.ToString("###,##0.00"), letraColateral));
                celCap17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap17.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap17);
            }
            else
            {
                PdfPCell celCap16 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celCap16.BackgroundColor = new BaseColor(226, 239, 218);
                celCap16.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap16);

                PdfPCell celCap17 = new PdfPCell(new Phrase(" ", letraColateral));
                celCap17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celCap5.BackgroundColor = new BaseColor(226, 239, 218);
                celCap17.HorizontalAlignment = Element.ALIGN_RIGHT;
                tColateral.AddCell(celCap17);
            }

            PdfPCell celCap18 = new PdfPCell(new Phrase("  ", letraColateral));
            celCap18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celCap18.BackgroundColor = new BaseColor(226, 239, 218);
            celCap18.HorizontalAlignment = Element.ALIGN_CENTER;
            celCap18.Colspan = 2;
            tColateral.AddCell(celCap18);

            PdfPCell celdaColateral = new PdfPCell((tColateral));
            celdaColateral.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdaColateral.UseVariableBorders = true;
            celdaColateral.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            celdaColateral.BorderWidth = 0;

            tCuadroColateral.AddCell(celdaColateral);
            Doc.Add(tCuadroColateral);
            /// *********************** FIN COLATERAL - CAPACIDAD  *********************************

            if (dtFluFin.Tables[4].Rows.Count != 0 || dtFluFin.Tables[5].Rows.Count != 0 || dtFluFin.Tables[2].Rows.Count != 0 || dtFluFin.Tables[3].Rows.Count != 0)
            {
                try
                {
                    PdfPTable tActPasTitular = new PdfPTable(4);
                    tActPasTitular.WidthPercentage = 100;
                    tActPasTitular.HorizontalAlignment = 0;
                    float[] widthstActPasTitular = new float[] { .3f, .3f, .3f, .3f };
                    tActPasTitular.SetWidths(widthstActPasTitular);

                    PdfPTable tCuadrofinf = new PdfPTable(1);
                    tCuadrofinf.WidthPercentage = 100;
                    tCuadrofinf.HorizontalAlignment = 0;
                    float[] widthstCuadrofinf = new float[] { .5f };
                    tCuadrofinf.SetWidths(widthstCuadrofinf);

                    PdfPTable tCuadrofinf1 = new PdfPTable(1);
                    tCuadrofinf1.WidthPercentage = 100;
                    tCuadrofinf1.HorizontalAlignment = 0;
                    float[] widthstCuadrofinf1 = new float[] { .5f };
                    tCuadrofinf1.SetWidths(widthstCuadrofinf);

                    PdfPTable tfinf = new PdfPTable(2);
                    tfinf.WidthPercentage = 17;
                    tfinf.HorizontalAlignment = 0;
                    float[] widths = new float[] { .2f, .1f };
                    tfinf.SetWidths(widths);

                    PdfPTable tfinf1 = new PdfPTable(2);
                    tfinf1.WidthPercentage = 17;
                    tfinf1.HorizontalAlignment = 1;
                    float[] widths1 = new float[] { .2f, .1f };
                    tfinf1.SetWidths(widths1);

                    PdfPTable tfinf2 = new PdfPTable(2);
                    tfinf2.WidthPercentage = 100;
                    tfinf2.TotalWidth = page.Width - 20;
                    tfinf2.HorizontalAlignment = 0;
                    float[] widths2 = new float[] { .3f, .1f };
                    tfinf2.SetWidths(widths2);

                    PdfPTable tfinf3 = new PdfPTable(2);
                    tfinf3.WidthPercentage = 100;
                    tfinf3.TotalWidth = page.Width - 20;
                    //tfinf3.LockedWidth = true;
                    tfinf3.HorizontalAlignment = 1;
                    float[] widths3 = new float[] { .3f, .1f };
                    tfinf3.SetWidths(widths3);

                    PdfPTable tfinf4 = new PdfPTable(2);
                    tfinf4.WidthPercentage = 100;
                    tfinf4.TotalWidth = page.Width - 90;
                    //tfinf3.LockedWidth = true;
                    tfinf4.HorizontalAlignment = 0;
                    float[] widths4 = new float[] { .2f, .2f };
                    tfinf4.SetWidths(widths4);
                    //tfinf4.SpacingAfter = 20f;


                    PdfPTable tfinf4a = new PdfPTable(1);
                    tfinf4a.WidthPercentage = 100;
                    tfinf4a.TotalWidth = page.Width - 330;
                    //tfinf3.LockedWidth = true;
                    tfinf4a.HorizontalAlignment = 1;
                    float[] widths4a = new float[] { .2f };
                    tfinf4a.SetWidths(widths4a);
                    //tfinf4a.SpacingAfter = 20f;

                    PdfPTable tfinf6 = new PdfPTable(4);
                    tfinf6.WidthPercentage = 100;
                    tfinf6.TotalWidth = page.Width - 90;
                    tfinf6.HorizontalAlignment = 0;
                    float[] widths6 = new float[] { .3f, .3f, .3f, .3f };
                    tfinf6.SetWidths(widths6);
                    //tfinf6.SpacingAfter = 20f;


                    PdfPTable tfinf7 = new PdfPTable(2);
                    tfinf7.WidthPercentage = 100;
                    tfinf7.TotalWidth = page.Width - 90;
                    tfinf7.HorizontalAlignment = 0;
                    float[] widths7 = new float[] { .3f, .3f };
                    tfinf7.SetWidths(widths7);
                    //tfinf7.SpacingBefore = 40f;
                    //tfinf7.SpacingAfter = 20f;


                    PdfPTable tfinf8 = new PdfPTable(4);
                    tfinf8.WidthPercentage = 100;
                    //tfinf8.TotalWidth = page.Width - 90;
                    tfinf8.HorizontalAlignment = 0;
                    float[] widths8 = new float[] { .3f, .3f, .3f, .3f };
                    tfinf8.SetWidths(widths8);
                    //tfinf8.SpacingAfter = 20f;

                    PdfPTable tfinf9 = new PdfPTable(2);
                    tfinf9.WidthPercentage = 100;
                    tfinf9.TotalWidth = page.Width - 90;
                    tfinf9.HorizontalAlignment = 0;
                    float[] widths9 = new float[] { .3f, .3f };
                    tfinf9.SetWidths(widths9);
                    // tfinf9.SpacingAfter = 20f;

                    PdfPTable tInfTec6 = new PdfPTable(2);
                    tInfTec6.WidthPercentage = 100;
                    tInfTec6.HorizontalAlignment = 0;
                    float[] widthstInfTec6 = new float[] { .1f, .1f };
                    tInfTec6.SetWidths(widthstInfTec6);


                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL);
                    Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 6, Font.BOLD);
                    Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD);
                    Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);


                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
                    {

                        PdfPCell celd84 = new PdfPCell(new Phrase("FLUJO DE INFORMACIÓN FINANCIERA TITULAR", TipoLetraTitulo));
                        celd84.BorderColor = new BaseColor(36, 113, 163);
                        celd84.BackgroundColor = new BaseColor(36, 113, 163);
                        celd84.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd84.UseVariableBorders = true;
                        //celd84.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        tInfTec6.AddCell(celd84);

                        PdfPCell celd85 = new PdfPCell(new Phrase("FLUJO DE INFORMACIÓN FINANCIERA GARANTE", TipoLetraTitulo));
                        celd85.BorderColor = new BaseColor(36, 113, 163);
                        celd85.BackgroundColor = new BaseColor(36, 113, 163);
                        celd85.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd85.UseVariableBorders = true;

                        tInfTec6.AddCell(celd85);
                    }
                    else
                    {
                        PdfPCell celd84 = new PdfPCell(new Phrase("FLUJO DE INFORMACIÓN FINANCIERA TITULAR", TipoLetraTitulo));
                        celd84.BorderColor = new BaseColor(36, 113, 163);
                        celd84.BackgroundColor = new BaseColor(36, 113, 163);
                        celd84.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd84.Colspan = 2;
                        tInfTec6.AddCell(celd84);
                    }
                    decimal dFtActivos = 0, dFtPasivos = 0, dFtPatrimonio = 0;

                    //string Mensaje;

                    decimal dFtIngresos = 0, dFtEgresos = 0;

                    for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                    {
                        dFtIngresos = dFtIngresos + Convert.ToDecimal(dtFluFin.Tables[2].Rows[i]["VALOR"].ToString());
                    }
                    for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                    {
                        dFtEgresos = dFtEgresos + Convert.ToDecimal(dtFluFin.Tables[3].Rows[i]["VALOR"].ToString());
                    }
                    for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                    {
                        dFtActivos = dFtActivos + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["VALOR"].ToString());
                    }
                    for (int p = 0; p < dtFluFin.Tables[5].Rows.Count; p++)
                    {
                        dFtPasivos = dFtPasivos + Convert.ToDecimal(dtFluFin.Tables[5].Rows[p]["VALOR"].ToString());
                    }

                    dFtPatrimonio = dFtActivos - dFtPasivos;

                    decimal dPasivoPatrimonio = dFtPasivos + dFtPatrimonio;
                    decimal sIngresosEgresos = dFtIngresos - dFtEgresos;

                    for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                    {
                        PdfPCell celdActivo1 = new PdfPCell(new Phrase(dtFluFin.Tables[4].Rows[i]["DESCRIPCION"].ToString(), letravalor));
                        celdActivo1.UseVariableBorders = true;
                        celdActivo1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        tfinf.AddCell(celdActivo1);

                        PdfPCell celdActivo2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFin.Tables[4].Rows[i]["valor"].ToString()).ToString("###,##0.00"), letravalor)); //fila[2].ToString()
                        celdActivo2.UseVariableBorders = true;
                        celdActivo2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celdActivo2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tfinf.AddCell(celdActivo2);
                    }

                    for (int x = 0; x < dtFluFin.Tables[5].Rows.Count; x++)
                    {
                        PdfPCell celdPasivo1 = new PdfPCell(new Phrase(dtFluFin.Tables[5].Rows[x]["DESCRIPCION"].ToString(), letravalor)); //fila[1].ToString()
                        celdPasivo1.UseVariableBorders = true;
                        celdPasivo1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        tfinf1.AddCell(celdPasivo1);

                        PdfPCell celdPasivo2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFin.Tables[5].Rows[x]["valor"].ToString()).ToString("###,##0.00"), letravalor)); //fila[2].ToString()
                        celdPasivo2.UseVariableBorders = true;
                        celdPasivo2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celdPasivo2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tfinf1.AddCell(celdPasivo2);

                    }

                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
                    {
                        PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
                        cell.UseVariableBorders = true;
                        cell.BackgroundColor = new BaseColor(198, 224, 180);
                        tfinf6.AddCell(cell);

                        PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTabla));
                        cell1.UseVariableBorders = true;
                        cell1.BackgroundColor = new BaseColor(198, 224, 180);
                        tfinf6.AddCell(cell1);

                        PdfPCell cell2 = new PdfPCell(new Phrase("ACTIVO", letraTabla));
                        cell2.UseVariableBorders = true;
                        cell2.BackgroundColor = new BaseColor(198, 224, 180);
                        tfinf6.AddCell(cell2);

                        PdfPCell cell3 = new PdfPCell(new Phrase("PASIVO", letraTabla));
                        cell3.UseVariableBorders = true;
                        cell3.BackgroundColor = new BaseColor(198, 224, 180);
                        tfinf6.AddCell(cell3);
                    }
                    else
                    {
                        PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", letraTabla));
                        cell.UseVariableBorders = true;
                        cell.BackgroundColor = new BaseColor(198, 224, 180);
                        cell.Colspan = 2;
                        tfinf6.AddCell(cell);

                        PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", letraTabla));
                        cell1.UseVariableBorders = true;
                        cell1.BackgroundColor = new BaseColor(198, 224, 180);
                        cell1.Colspan = 2;
                        tfinf6.AddCell(cell1);

                    }

                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES 
                    {
                        PdfPCell cellTotA = new PdfPCell(new Paragraph("           TOTAL ACTIVOS       " + Convert.ToDecimal(dFtActivos).ToString("###,##0.00"), letravalorTot));
                        cellTotA.BorderColor = new BaseColor(226, 239, 218);
                        cellTotA.BackgroundColor = new BaseColor(226, 239, 218);
                        cellTotA.UseVariableBorders = true;
                        cellTotA.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellTotA.BorderWidth = 2;
                        tfinf8.AddCell(cellTotA);

                        PdfPCell cellTotP = new PdfPCell(new Paragraph("            TOTAL PASIVOS       " + Convert.ToDecimal(dFtPasivos).ToString("###,##0.00"), letravalorTot));
                        cellTotP.BorderColor = new BaseColor(226, 239, 218);
                        cellTotP.BackgroundColor = new BaseColor(226, 239, 218);
                        cellTotP.UseVariableBorders = true;
                        cellTotP.BorderColorRight = new BaseColor(226, 239, 218);
                        cellTotA.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                        cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellTotP.BorderWidth = 1;
                        tfinf8.AddCell(cellTotP);

                    }
                    else
                    {
                        PdfPCell cellTotA = new PdfPCell(new Paragraph("     TOTAL ACTIVOS    " + Convert.ToDecimal(dFtActivos).ToString("###,##0.00"), letravalorTot));
                        cellTotA.BorderColor = new BaseColor(226, 239, 218);
                        cellTotA.BackgroundColor = new BaseColor(226, 239, 218);
                        cellTotA.UseVariableBorders = true;
                        cellTotA.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellTotA.Colspan = 2;
                        cellTotA.BorderColorLeft = new BaseColor(226, 239, 218);
                        cellTotA.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                        cellTotA.BorderWidth = 1;
                        tfinf8.AddCell(cellTotA);

                        PdfPCell cellTotP = new PdfPCell(new Paragraph("     TOTAL PASIVOS    " + Convert.ToDecimal(dFtPasivos).ToString("###,##0.00"), letravalorTot));
                        cellTotP.BorderColor = new BaseColor(226, 239, 218);
                        cellTotP.BackgroundColor = new BaseColor(226, 239, 218);
                        cellTotP.UseVariableBorders = true;
                        cellTotP.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellTotP.Colspan = 2;
                        cellTotP.BorderColorRight = new BaseColor(226, 239, 218);
                        cellTotA.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        cellTotP.BorderWidth = 1;
                        tfinf8.AddCell(cellTotP);
                    }

                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
                    {

                        //PATRIMONIO PORCENTAJE ut sPatrimonioG1, out sIngresosG1, out sEgresosG1 sActivosG1, out sPasivosG1,
                        decimal dPatrimonioPorcentaje = 0;
                        if (Convert.ToDecimal(sPatrimonioG1) == 0 || Convert.ToDecimal(sActivosG1) == 0)
                        {
                            dFtPatrimonio = 0;
                            dFtActivos = 0;
                            dPatrimonioPorcentaje = 0;
                        }
                        else
                        {
                            dPatrimonioPorcentaje = (Convert.ToDecimal(sPatrimonioG1) * 100) / Convert.ToDecimal(sActivosG1);
                        }

                        PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  $ " + Convert.ToDecimal(dFtPatrimonio).ToString("###,##0.00") + "        " + Convert.ToDecimal(dPatrimonioPorcentaje).ToString("###,##0.00") + " %", letravalorPat));
                        cellPat.BorderColor = new BaseColor(226, 239, 218);
                        cellPat.BackgroundColor = new BaseColor(226, 239, 218);
                        cellPat.UseVariableBorders = true;
                        cellPat.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        cellPat.BorderColorRight = new BaseColor(226, 239, 218);
                        cellPat.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        cellPat.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellPat.BorderWidth = 2;

                        PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(dFtPatrimonio).ToString("###,##0.00"), letravalorPat));
                        cellPasPat.BorderColor = new BaseColor(226, 239, 218);
                        cellPasPat.BackgroundColor = new BaseColor(226, 239, 218);
                        cellPasPat.UseVariableBorders = true;
                        cellPasPat.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        cellPasPat.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        cellPasPat.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        cellPasPat.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellPasPat.BorderWidth = 2;

                        tfinf4.AddCell(cellPat);
                    }
                    else
                    {

                        //PATRIMONIO PORCENTAJE
                        decimal dPatrimonioPorcentaje = (Convert.ToDecimal(dFtPatrimonio) * 100) / Convert.ToDecimal(dFtActivos);

                        PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  $ " + Convert.ToDecimal(dFtPatrimonio).ToString("###,##0.00") + "        " + Convert.ToDecimal(dPatrimonioPorcentaje).ToString("###,##0.00") + " %", letravalorPat));
                        cellPat.BorderColor = new BaseColor(226, 239, 218);
                        cellPat.BackgroundColor = new BaseColor(226, 239, 218);
                        cellPat.UseVariableBorders = true;
                        cellPat.Colspan = 2;
                        cellPat.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        cellPat.BorderColorRight = new BaseColor(226, 239, 218);
                        cellPat.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                        cellPat.BorderWidth = 1;

                        tfinf4.AddCell(cellPat);
                    }


                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
                    {
                        PdfPCell celda = new PdfPCell((tfinf));
                        celda.BorderColor = new BaseColor(226, 239, 218);
                        celda.UseVariableBorders = true;
                        celda.BorderColorLeft = new BaseColor(226, 239, 218);
                        celda.HorizontalAlignment = Element.ALIGN_LEFT;
                        tfinf6.AddCell(celda);

                        PdfPCell celda1a = new PdfPCell((tfinf1));
                        celda1a.BorderColor = new BaseColor(226, 239, 218);
                        celda1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celda1a.UseVariableBorders = true;
                        //celda1a.BorderWidth = 0;
                        celda1a.BorderColorRight = new BaseColor(226, 239, 218);
                        tfinf6.AddCell(celda1a);
                    }

                    ////////////////////// INFORMACION FINANCIER GARANTE  ////////////////////////////

                    if (dtFluFin.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
                    {


                        PdfPTable tfinf8G = new PdfPTable(2);
                        tfinf8G.WidthPercentage = 50;
                        tfinf8G.TotalWidth = page.Width - 90;
                        tfinf8G.HorizontalAlignment = 0;
                        float[] widths8G = new float[] { .3f, .3f };
                        tfinf8G.SetWidths(widths8G);


                        PdfPTable tInfoFinanGarante = new PdfPTable(4);
                        tInfoFinanGarante.WidthPercentage = 100;
                        tInfoFinanGarante.TotalWidth = page.Width - 90;
                        tInfoFinanGarante.HorizontalAlignment = 0;
                        float[] widthsInfoFinanGarante = new float[] { .1f, .1f, .1f, .1f };
                        tInfoFinanGarante.SetWidths(widthsInfoFinanGarante);


                        PdfPTable tInfoActivosGar = new PdfPTable(2);
                        tInfoActivosGar.WidthPercentage = 50;
                        tInfoActivosGar.TotalWidth = page.Width - 90;
                        tInfoActivosGar.HorizontalAlignment = 0;
                        float[] widthsActivosGar = new float[] { .2f, .1f };
                        tInfoActivosGar.SetWidths(widthsActivosGar);

                        PdfPTable tInfoPasivosGar = new PdfPTable(2);
                        tInfoPasivosGar.WidthPercentage = 50;
                        tInfoPasivosGar.TotalWidth = page.Width - 90;
                        tInfoPasivosGar.HorizontalAlignment = 0;
                        float[] widthsPasivosGar = new float[] { .2f, .1f };
                        tInfoPasivosGar.SetWidths(widthsPasivosGar);


                        Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                        Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                        for (int i = 0; i < dsGar1.Tables[0].Rows.Count; i++)
                        {

                            //string sCodSocioGarante = dsGar1.Tables[0].Rows[i]["codigo_socio_garante"].ToString();
                            //string sCedGarante = dsGar1.Tables[0].Rows[i]["numero_id"].ToString(); ;

                            PdfPCell celdG2 = new PdfPCell(new Phrase("ACTIVOS", TipoLetraSubTitulo));
                            celdG2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG2.BackgroundColor = new BaseColor(198, 224, 180);
                            celdG2.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG2.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG2);

                            PdfPCell celdG3 = new PdfPCell(new Phrase("PASIVOS", TipoLetraSubTitulo));
                            celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG3.BackgroundColor = new BaseColor(198, 224, 180);
                            celdG3.HorizontalAlignment = Element.ALIGN_CENTER;
                            celdG3.Colspan = 2;
                            tInfoFinanGarante.AddCell(celdG3);

                            //*****ACTIVOS  
                            for (int a = 0; a < dtFluFinG.Tables[0].Rows.Count; a++)
                            {
                                PdfPCell celdA1 = new PdfPCell(new Phrase(dtFluFinG.Tables[0].Rows[a]["DESCRIPCION"].ToString(), TipoLetraNormal));
                                celdA1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celdA1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoActivosGar.AddCell(celdA1);

                                PdfPCell celdA2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinG.Tables[0].Rows[a]["VALOR"].ToString()).ToString("###,##0.00"), TipoLetraNormal));
                                celdA2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celdA2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoActivosGar.AddCell(celdA2);
                            }


                            PdfPCell celda4 = new PdfPCell((tInfoActivosGar));
                            celda4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celda4.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda4.Colspan = 2;
                            celda4.PaddingRight = 10;
                            celda4.PaddingLeft = 10f;
                            celda4.PaddingTop = 10f;
                            celda4.PaddingBottom = 10f;
                            //  tInfoFinanGarante.AddCell(celda4);

                            //*****PASIVOS
                            for (int p = 0; p < dtFluFinG.Tables[1].Rows.Count; p++)
                            {
                                PdfPCell celdP1 = new PdfPCell(new Phrase(dtFluFinG.Tables[1].Rows[p]["DESCRIPCION"].ToString(), TipoLetraNormal));
                                celdP1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celdP1.HorizontalAlignment = Element.ALIGN_LEFT;
                                tInfoPasivosGar.AddCell(celdP1);

                                PdfPCell celdP2 = new PdfPCell(new Phrase("$  " + Convert.ToDecimal(dtFluFinG.Tables[1].Rows[p]["VALOR"].ToString()).ToString("###,##0.00"), TipoLetraNormal));
                                celdP2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                                celdP2.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tInfoPasivosGar.AddCell(celdP2);
                            }

                            PdfPCell celda5 = new PdfPCell((tInfoPasivosGar));
                            celda5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celda5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celda5.PaddingRight = 1;
                            celda5.Colspan = 2;
                            celda5.PaddingLeft = 10f;
                            celda5.PaddingTop = 10f;
                            // tInfoFinanGarante.AddCell(celda5);

                            //------------------------------


                            PdfPCell celd26 = new PdfPCell(new Phrase("TOTAL ACTIVOS   " + Convert.ToDecimal(sActivosG1).ToString("###,##0.00"), letravalorTot));
                            celd26.UseVariableBorders = true;
                            celd26.BorderColor = new BaseColor(226, 239, 218);
                            celd26.BackgroundColor = new BaseColor(226, 239, 218);
                            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd26.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            celd26.BorderColorRight = new BaseColor(226, 239, 218);
                            celd26.BorderColorBottom = new BaseColor(226, 239, 218);
                            tfinf8.AddCell(celd26);

                            //PdfPCell celd27 = new PdfPCell(new Phrase( sTotalActivos1, TipoLetraSubTitulo));
                            //celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //celd27.BackgroundColor = new BaseColor(198, 224, 180);
                            //celd27.HorizontalAlignment = Element.ALIGN_RIGHT;
                            //tInfoFinanGarante.AddCell(celd27);

                            PdfPCell celd28 = new PdfPCell(new Phrase("TOTAL PASIVOS  " + Convert.ToDecimal(sPasivosG1).ToString("###,##0.00"), letravalorTot));
                            celd28.BorderColor = new BaseColor(226, 239, 218);
                            celd28.BackgroundColor = new BaseColor(226, 239, 218);
                            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd28.UseVariableBorders = true;
                            celd28.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            celd28.BorderColorTop = new BaseColor(226, 239, 218);
                            tfinf8.AddCell(celd28);

                            //PdfPCell celd29 = new PdfPCell(new Phrase(sTotalPasivos1, TipoLetraSubTitulo));
                            //celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            //celd29.BackgroundColor = new BaseColor(198, 224, 180);
                            //celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                            //celd29.UseVariableBorders = true;
                            //celd29.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            //tInfoFinanGarante.AddCell(celd29);

                            //-----------------------------------------
                            ///Patrimonio con porcentaje
                            ///
                            decimal dPatrimonioPorcentajeGar = 0;

                            if (Convert.ToDecimal(sPatrimonioG1) == 0 || Convert.ToDecimal(sActivosG1) == 0)
                            {
                                sPatrimonio1 = "0";
                                sTotalActivos1 = "0";
                                dPatrimonioPorcentajeGar = 0;
                            }
                            else
                            {
                                dPatrimonioPorcentajeGar = (Convert.ToDecimal(sPatrimonioG1) * 100) / Convert.ToDecimal(sActivosG1);
                            }

                            PdfPCell celd30 = new PdfPCell(new Phrase("PATRIMONIO(Activos - Pasivos)  $ " + Convert.ToDecimal(sPatrimonioG1).ToString("###,##0.00") + "  " + Convert.ToDecimal(dPatrimonioPorcentajeGar).ToString("###,##0.00") + " %", TipoLetraSubTitulo));
                            celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd30.BackgroundColor = new BaseColor(226, 239, 218);
                            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd30.UseVariableBorders = true;
                            celd30.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            celd30.BorderColorTop = new BaseColor(226, 239, 218);
                            tfinf4.AddCell(celd30);


                            //tfinf4.AddCell(cellPasPat);

                            //tfinf4.AddCell(cellPat)

                            PdfPCell celd31 = new PdfPCell(new Phrase("\n" + "$ " + Convert.ToDecimal(sPatrimonioG1).ToString("###,##0.00"), TipoLetraSubTitulo));
                            celd31.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd31.BackgroundColor = new BaseColor(198, 224, 180);
                            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tInfoFinanGarante.AddCell(celd31);


                            PdfPCell celd32 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd32.UseVariableBorders = true;
                            celd32.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd32);

                            PdfPCell celd33 = new PdfPCell(new Phrase("", TipoLetraSubTitulo));
                            celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                            celd33.UseVariableBorders = true;
                            celd33.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                            tInfoFinanGarante.AddCell(celd33);

                        }


                        PdfPCell celda2 = new PdfPCell((tInfoActivosGar));
                        celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celda2.UseVariableBorders = true;
                        //celda2.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        celda2.BorderWidth = 2;
                        tfinf6.AddCell(celda2);

                        PdfPCell celda3 = new PdfPCell((tInfoPasivosGar));
                        celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celda3.UseVariableBorders = true;
                        celda3.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celda3.BorderWidth = 2;
                        tfinf6.AddCell(celda3);

                        PdfPCell celdaInfofin = new PdfPCell((tInfTec6));
                        celdaInfofin.UseVariableBorders = true;
                        celdaInfofin.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin.BorderColor = new BaseColor(36, 113, 163);
                        celdaInfofin.BorderWidth = 2;

                        tCuadrofinf.AddCell(celdaInfofin);

                        PdfPCell celdaInfofin1 = new PdfPCell((tfinf6));
                        celdaInfofin1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin1.UseVariableBorders = true;
                        //celdaInfofin1.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin1.BorderWidth = 2;
                        tCuadrofinf.AddCell(celdaInfofin1);

                        PdfPCell celdaInfofin2 = new PdfPCell((tfinf8));
                        celdaInfofin2.BorderColor = new BaseColor(226, 239, 218);
                        celdaInfofin2.UseVariableBorders = true;
                        celdaInfofin2.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin2.BorderColorTop = new BaseColor(226, 239, 218);
                        celdaInfofin2.BorderColorLeft = new BaseColor(226, 239, 218);
                        celdaInfofin2.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin2.BorderWidth = 2;
                        tCuadrofinf.AddCell(celdaInfofin2);

                        PdfPCell celdaInfofin3 = new PdfPCell((tfinf4));
                        celdaInfofin3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin3.UseVariableBorders = true;
                        celdaInfofin3.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin3.BorderColorTop = new BaseColor(226, 239, 218);
                        celdaInfofin3.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin3.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin3.BorderWidth = 2;
                        tCuadrofinf.AddCell(celdaInfofin3);

                        PdfPCell celdaInfofin4 = new PdfPCell((tfinf9));
                        celdaInfofin4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin4.UseVariableBorders = true;
                        celdaInfofin4.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin4.BorderWidth = 2;
                        tCuadrofinf.AddCell(celdaInfofin4);

                        Doc.Add(tCuadrofinf);

                        //Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf9); //Doc.Add(tfinf4a);
                        //Doc.Add(tInfoGarante);
                    }
                    else
                    {

                        PdfPCell celdb = new PdfPCell((tfinf));
                        celdb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdb.UseVariableBorders = true;
                        celdb.Colspan = 2;
                        celdb.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celdb.BorderWidth = 1;
                        celdb.HorizontalAlignment = Element.ALIGN_LEFT;
                        tfinf6.AddCell(celdb);

                        PdfPCell celda1c = new PdfPCell((tfinf1));
                        celda1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celda1c.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celda1c.UseVariableBorders = true;
                        celda1c.Colspan = 2;
                        celda1c.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                        celda1c.BorderWidth = 1;
                        tfinf6.AddCell(celda1c);

                        PdfPCell celdaInfofin = new PdfPCell((tInfTec6));
                        celdaInfofin.BorderColor = new BaseColor(36, 113, 163);
                        celdaInfofin.UseVariableBorders = true;
                        celdaInfofin.BorderColorBottom = new BaseColor(36, 113, 163);
                        celdaInfofin.BorderWidth = 1;
                        tCuadrofinf.AddCell(celdaInfofin);

                        PdfPCell celdaInfofin1 = new PdfPCell((tfinf6));
                        celdaInfofin1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin1.UseVariableBorders = true;
                        celdaInfofin1.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin1.BorderWidth = 1;
                        tCuadrofinf.AddCell(celdaInfofin1);

                        PdfPCell celdaInfofin2 = new PdfPCell((tfinf8));
                        celdaInfofin2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin2.UseVariableBorders = true;
                        celdaInfofin2.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin2.BorderWidth = 1;
                        tCuadrofinf.AddCell(celdaInfofin2);

                        PdfPCell celdaInfofin3 = new PdfPCell((tfinf4));
                        celdaInfofin3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celdaInfofin3.UseVariableBorders = true;
                        celdaInfofin3.BorderColorBottom = new BaseColor(226, 239, 218);
                        celdaInfofin3.BorderWidth = 1;
                        tCuadrofinf.AddCell(celdaInfofin3);

                        Doc.Add(tCuadrofinf);
                    }

                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : SITUACIÓN FINANCIERA ECONOMICA DEL DEUDOR");
                    return;
                }

            }
            //***************************FIN SITUACION FINANCIERA ECONIMICA*************


            //***************************INFORMACIÓN DEL GARANTE************************
            //DataSet dsGar = (new clsInformacionInSitu((objGeneral)Session["servidor"])).InformacionGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumCreditos.Text, out sPV_Error, out sError);

            if (dsGar1.Tables[0].Rows[0]["TIENE_GARANTE"].ToString().Trim().Equals("S"))//***VERIFICAMOS SI EXISTEN GARANTES
            {
                try
                {
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

                    Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
                    Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLACK);

                    Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                    Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                    PdfPTable tInfoGarante = new PdfPTable(7);
                    tInfoGarante.WidthPercentage = 100;
                    tInfoGarante.TotalWidth = page.Width - 90;
                    tInfoGarante.HorizontalAlignment = 0;
                    float[] widthsInfoGarante = new float[] { .2f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tInfoGarante.SetWidths(widthsInfoGarante);

                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN GARANTE");
                    return;
                }
            }
            //*******************************FIN INFORMACIÓN GARANTE**********************************

            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

                PdfPTable tObsMotivoOtorCred = new PdfPTable(2);
                tObsMotivoOtorCred.WidthPercentage = 100;
                tObsMotivoOtorCred.TotalWidth = page.Width - 90;
                tObsMotivoOtorCred.HorizontalAlignment = 0;
                float[] widthsObdMotivoOtorCred = new float[] { .06f, .6f };
                tObsMotivoOtorCred.SetWidths(widthsObdMotivoOtorCred);

                PdfPTable tObsMotivoOtorCred1 = new PdfPTable(1);
                tObsMotivoOtorCred1.WidthPercentage = 100;
                tObsMotivoOtorCred1.TotalWidth = page.Width - 90;
                tObsMotivoOtorCred1.HorizontalAlignment = 0;
                float[] widthsObdMotivoOtorCred1 = new float[] { 6 };
                tObsMotivoOtorCred1.SetWidths(widthsObdMotivoOtorCred1);

                PdfPCell celd0 = new PdfPCell(new Phrase("OBSERVACIONES Y ACLARATORIAS", TipoLetraTitulo));
                celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd0.BackgroundColor = new BaseColor(36, 113, 163);
                celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                celd0.Colspan = 2;
                tObsMotivoOtorCred.AddCell(celd0);
                //me quede aqui

                decimal v1 = 1, v2 = 0, v3 = 0;

                for (int i = 0; i < dsGar1.Tables[7].Rows.Count; i++)
                {
                    PdfPCell celd1 = new PdfPCell(new Phrase(v1 + ".-", TipoLetraNormal));
                    celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd1.BackgroundColor = new BaseColor(255, 242, 204);
                    celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tObsMotivoOtorCred.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(dsGar1.Tables[7].Rows[i]["OBSERVACIONES"].ToString(), TipoLetraNormal));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.VerticalAlignment = Element.ALIGN_MIDDLE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 3;
                    tObsMotivoOtorCred.AddCell(celd2);
                    try
                    {
                        v1 = v1 + 1;
                    }
                    catch { }

                }


                PdfPCell celdObs = new PdfPCell((tObsMotivoOtorCred));
                celdObs.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdObs.UseVariableBorders = true;
                celdObs.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celdObs.BorderColorTop = new BaseColor(36, 113, 163);
                celdObs.BorderWidth = 0;

                tObsMotivoOtorCred1.AddCell(celdObs);
                Doc.Add(tObsMotivoOtorCred1);

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : MOTIVO OTORGAMIENTO CRÉDITO");
                return;
            }

            //********************FIN OBSERVACIONES Y MOTIVO PARA OTORGAR EL CREDITO******************


            //**********************NOTA FINAL Y FIRMA***********************
            try
            {
                /*DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo "
                                                               + "from sifv_usuarios_sistema where codigo_sucursal = (case when " + objUse.SCodSuc + " = 18 then 9 when " + objUse.SCodSuc + " = 19 then 8 else " + objUse.SCodSuc + " end) "
                                                               + "and trim(usu_cargo)like '%Jefe de Agencia%' and estado = 'A'", out sError));*/
                DataSet dtJefeAge = null;
                //validacion necesaria solo para el caso de la sucursal Terminal Terrestre
                //toma los datos del jefe de agencia de la sucursal Totoracocha
                /*if (dsGar1.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString() == "18")
                {
                    dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                    "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                    "where v.codigo_ventanilla = 9 union " +
                                                                                    "select  9 codigo_ventanilla from dual )) and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                    "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = 9 ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                    "end and estado = 'A'", out sError));
                }
                else
                {*/

                dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                "where v.codigo_ventanilla = " + dsGar1.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " union " +
                                                                                "select  " + dsGar1.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dsGar1.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                "end and estado = 'A'", out sError));
                //}
                if (sError.Length == 0)
                {
                    if (dtJefeAge.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                                  "Sucursal: " + objUse.SCodSuc);
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }

                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 7, Font.BOLD, BaseColor.BLACK);


                PdfPTable tNotaFinFirma1 = new PdfPTable(3);
                tNotaFinFirma1.WidthPercentage = 100;
                tNotaFinFirma1.TotalWidth = page.Width - 90;
                tNotaFinFirma1.HorizontalAlignment = 0;
                float[] widthsNotaFinFirma1 = new float[] { .3f, .1f, .2f };
                tNotaFinFirma1.SetWidths(widthsNotaFinFirma1);

                PdfPTable tNotaFinFirma2 = new PdfPTable(1);
                tNotaFinFirma2.WidthPercentage = 100;
                tNotaFinFirma2.TotalWidth = page.Width - 90;
                tNotaFinFirma2.HorizontalAlignment = 0;
                float[] widthsNotaFinFirma2 = new float[] { 5f };
                tNotaFinFirma2.SetWidths(widthsNotaFinFirma2);

                PdfPCell celd1a = new PdfPCell(new Phrase("  ", TipoLetraTitulo));
                celd1a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1a.BackgroundColor = new BaseColor(36, 113, 163);
                celd1a.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1a.UseVariableBorders = true;
                celd1a.BorderColorBottom = new BaseColor(36, 113, 163);
                celd1a.Colspan = 3;
                tNotaFinFirma1.AddCell(celd1a);

                PdfPCell celdfirma = new PdfPCell((tNotaFinFirma1));
                celdfirma.BorderColor = new BaseColor(36, 113, 163);
                celdfirma.UseVariableBorders = true;
                celdfirma.BorderColorTop = new BaseColor(36, 113, 163);
                celdfirma.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celdfirma.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celdfirma.BorderWidth = 0;

                tNotaFinFirma2.AddCell(celdfirma);

                //  Doc.Add(tNotaFinFirma1);

                PdfPTable tNotaFinFirma = new PdfPTable(3);
                tNotaFinFirma.WidthPercentage = 100;
                tNotaFinFirma.TotalWidth = page.Width - 90;
                tNotaFinFirma.HorizontalAlignment = 0;
                float[] widthsNotaFinFirma = new float[] { .3f, .1f, .2f };
                tNotaFinFirma.SetWidths(widthsNotaFinFirma);


                PdfPCell celd1 = new PdfPCell(new Phrase("Declaro bajo juramento que la presente solicitud de tarjeta de crédito cumple con las políticas y " +
                                                         "nomartiva interna para la concesión de la tarjeta, mismo que responde a un análisis técnico y " +
                                                         "responsable por lo que recomiendo la aprobación del mismo, de no ser así me someto a lo que " +
                                                         "determina las leyes civiles y penales vigentes de la Republica de Ecuador.\n", TipoLetraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.BackgroundColor = new BaseColor(221, 235, 247);
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tNotaFinFirma.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\n\nFIRMA", TipoLetraTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.BackgroundColor = new BaseColor(189, 215, 238);
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                celd2.VerticalAlignment = Element.ALIGN_CENTER;
                tNotaFinFirma.AddCell(celd2);

                if (((objUsario)Session["usuarios"]).SCodigoUser == "866")
                {
                    PdfPCell celd3 = new PdfPCell(new Phrase("\n\n\n\n " + "Brigitte Estefania Espinoza Sánchez", TipoLetraTitulo));
                    celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tNotaFinFirma.AddCell(celd3);
                }
                else
                {

                    if (dsGar1.Tables[0].Rows[0]["carga_masiva"].ToString().Equals("0"))
                    {
                        PdfPCell celd3 = new PdfPCell(new Phrase("\n\n\n\n " + dtJefeAge.Tables[0].Rows[0]["nombre"].ToString(), TipoLetraTitulo));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                        tNotaFinFirma.AddCell(celd3);
                    }
                    else
                    {
                        DataSet dtCargoUsuario = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario= 16 and ac.codigo_cargo=us.codigo_cargo", out sError));

                        string sNombreUsuario = "";

                        if (dtCargoUsuario.Tables[0].Rows.Count != 0)
                        {
                            sNombreUsuario = dtCargoUsuario.Tables[0].Rows[0]["nombre"].ToString();
                        }

                        PdfPCell celd3 = new PdfPCell(new Phrase("\n\n\n\n " + sNombreUsuario, TipoLetraTitulo));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                        tNotaFinFirma.AddCell(celd3);
                    }
                }

                PdfPCell celd4 = new PdfPCell(new Phrase("APROBADO   [ X ]                 NEGADO  [  ]  ", TipoLetraTitulo));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.UseVariableBorders = true;
                celd4.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celd4.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd4.Colspan = 3;
                tNotaFinFirma.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\n                                                     \n"
                + "                   PRESIDENTE                                                                                       VOCAL                                                                ANALISTA ", TipoLetraTitulo));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                celd5.UseVariableBorders = true;
                celd5.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                celd5.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                celd5.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celd5.Colspan = 3;
                tNotaFinFirma.AddCell(celd5);

                //PdfPCell celd6 = new PdfPCell(new Phrase("\n\n\n\n\n", TipoLetraTitulo));
                //celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd6.UseVariableBorders = true;
                //celd6.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                //celd6.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //celd6.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                //celd6.Colspan = 3;
                //tNotaFinFirma.AddCell(celd6);


                PdfPCell celdfirma1 = new PdfPCell((tNotaFinFirma));
                celdfirma1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdfirma1.UseVariableBorders = true;
                celdfirma1.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                celdfirma1.BorderWidth = 0;

                tNotaFinFirma2.AddCell(celdfirma1);
                Doc.Add(tNotaFinFirma2);

                //Doc.Add(tNotaFinFirma);

                #region FIRMAS DIGITAL
                //PdfPTable tFirmaDigital = new PdfPTable(3);
                //tFirmaDigital.WidthPercentage = 100;
                //tFirmaDigital.TotalWidth = page.Width - 90;
                //tFirmaDigital.HorizontalAlignment = 0;
                //float[] widthstFirmaDigital = new float[] { .3f, .3f, .3f };
                //tFirmaDigital.SetWidths(widthstFirmaDigital);

                //PdfPCell FD1 = new PdfPCell(new Phrase("", TipoLetraTitulo));
                //FD1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //FD1.HorizontalAlignment = Element.ALIGN_LEFT;
                //tFirmaDigital.AddCell(FD1);

                //PdfPCell FD2 = new PdfPCell(new Phrase("Eco. Henry Morocho\n"
                //										+ "DIRECTOR DE NEGOCIOS", TipoLetraTitulo));
                //FD2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //FD2.HorizontalAlignment = Element.ALIGN_CENTER;
                //tFirmaDigital.AddCell(FD2);

                //PdfPCell FD3 = new PdfPCell(new Phrase(""
                //									 + "ANALISTA DE CRÉDITO", TipoLetraTitulo));
                //FD3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //FD3.HorizontalAlignment = Element.ALIGN_CENTER;
                //tFirmaDigital.AddCell(FD3);
                //Doc.Add(tFirmaDigital);
                #endregion

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "FIRMA INFORMACIÓN");
                return;
            }
            //**********************FIN NOTA FINAL Y FIRMA***********************


            Doc.Close();
            string path = fic;

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR PDF");
        }
    }

    protected void btnImpContrato_Click(object sender, EventArgs e)
    {
        try
        {
            char cValor = '0';
            string sIP = DateTime.Now.Ticks.ToString();// Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrTarjertaCred_" + sIP + "_" + txtNroSolicitud + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = null, dtSoGar = null;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new Document(PageSize.A4, 10f, 10f, 70f, 95f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter pdfWriter = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            pdfWriter.PageEvent = new HeaderFooterContrato();
            Doc.Open();
            try
            {
                //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD | Font.UNDERLINE);
                Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

                Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
                Font letraBold1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.NORMAL);

                Font letraBoldCurs = FontFactory.GetFont(FontFactory.TIMES_ITALIC, 8, Font.BOLD);
                Font letraNormalCurs = FontFactory.GetFont(FontFactory.TIMES_ITALIC, 8, Font.NORMAL);

                PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng.TotalWidth = page.Width - 80;                 //Le damos el tamaño de la tabla
                                                                      // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng.HorizontalAlignment = 0;
                float[] widthstsolIng = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


                PdfPTable tfinf8 = new PdfPTable(2);
                tfinf8.WidthPercentage = 100;
                tfinf8.TotalWidth = page.Width;
                tfinf8.HorizontalAlignment = 0;
                float[] widths8 = new float[] { .7f, .4f };
                tfinf8.SetWidths(widths8);
                tfinf8.SpacingAfter = 20f;


                PdfPTable tsolIng1 = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng1.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng1.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
                                                                       // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng1.HorizontalAlignment = 0;
                float[] widthstsolIng1 = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng1.SetWidths(widthstsolIng1);                            //Agregamos los anchos a nuestra tabla


                //string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
                //string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
                //string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

                ////----------------------------------------------------------------////

                sError = "";
                string sNombre, sID, sPVError, Mensaje;

                dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtNroSocio.Text, objUse.SCodigoEmp, out sError);

                string scodigo_sucursal_cuenta = "";

                DataSet dstjc = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtNroSocio.Text, txtNroSolicitud.Text, out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO TARJETA CREDITO");
                    return;
                }

                if (dstjc.Tables[9].Rows.Count != 0)
                {
                    dtSoGar = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(dstjc.Tables[9].Rows[0]["codigo_socio_gar"].ToString(), objUse.SCodigoEmp, out Mensaje, out sError);
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO RECUPERAR");
                        return;
                    }
                }

                DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
                string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
                DataSet dtJefeAge = null;

                /*if (dstjc.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() == "18")
                {
                    dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                      "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                      "where v.codigo_ventanilla = 9 union " +
                                                                      "select 9 codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                      "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = 9 ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                      "end and estado = 'A'", out sError));
                }
                else
                {
                */
                dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                    "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                    "where v.codigo_ventanilla = " + dstjc.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " union " +
                                                                    "select  " + dstjc.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                    "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dstjc.Tables[0].Rows[0]["codigo_suc_direcc"].ToString() + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                    "end and estado = 'A'", out sError));
                //}

                if (sError.Length == 0)
                {
                    if (dtJefeAge.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                                  "Sucursal: " + dstjc.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }


                #region //Cabecera Contrato
                PdfPTable tCabPerNat = new PdfPTable(7);
                tCabPerNat.WidthPercentage = 100;
                tCabPerNat.TotalWidth = page.Width;
                tCabPerNat.HorizontalAlignment = 0;
                float[] widtCabPerNat = new float[] { .2f, .08f, .05f, .08f, .05f, .1f, .1f };
                tCabPerNat.SetWidths(widtCabPerNat);
                tCabPerNat.SpacingAfter = 08f;
                tCabPerNat.SpacingAfter = 08f;

                PdfPCell cCabPN0a = new PdfPCell(new Phrase("“CONTRATO DE EMISIÓN Y USO DE LA TARJETA DE CRÉDITO COOPERATIVA CREA MASTERCARD”\n\n", letravalorPat));
                cCabPN0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cCabPN0a.HorizontalAlignment = Element.ALIGN_CENTER;
                cCabPN0a.Colspan = 7;
                tCabPerNat.AddCell(cCabPN0a);

                //PdfPCell cCabeceraDer = new PdfPCell(new Phrase("Número Solicitud : " + txtNroSolicitud.Text + "\n\n", letraBold));
                //cCabeceraDer.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //cCabeceraDer.HorizontalAlignment = Element.ALIGN_RIGHT;
                //cCabeceraDer.Colspan = 7;
                //tCabPerNat.AddCell(cCabeceraDer);

                Doc.Add(tCabPerNat);

                #endregion                

                PdfPTable tInfoCabecera = new PdfPTable(4);
                tInfoCabecera.WidthPercentage = 90;
                tInfoCabecera.TotalWidth = page.Width - 90;
                tInfoCabecera.HorizontalAlignment = 1;
                float[] widthsInfoCabecera = new float[] { .4f, .3f, .3f, .4f };
                tInfoCabecera.SetWidths(widthsInfoCabecera);

                PdfPCell celdInfo = new PdfPCell(new Phrase("  \n", letravalor));
                celdInfo.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdInfo.HorizontalAlignment = Element.ALIGN_LEFT;
                celdInfo.Colspan = 4;
                tInfoCabecera.AddCell(celdInfo);

                PdfPCell celd50 = new PdfPCell(new Phrase("Número Solicitud : " + txtNroSolicitud.Text + "\n\n", letraBold));
                celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd50.HorizontalAlignment = Element.ALIGN_LEFT;
                celd50.Colspan = 2;
                tInfoCabecera.AddCell(celd50);

                PdfPCell celd42 = new PdfPCell(new Phrase("FO-SE-009 V001", letraNormal));
                celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd42.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd42.Colspan = 2;
                tInfoCabecera.AddCell(celd42);



                Doc.Add(tInfoCabecera);












                var phrase0 = new Phrase();
                phrase0.Add(new Chunk("Primera.- Comparecientes.- ", letraBold));
                phrase0.Add(new Chunk(" La Cooperativa de Ahorro y Crédito CREA, a través de su delegado(o) en adelante la “Cooperativa o el Co-emisor” y, por otra parte comparece el(la) socio(a) señor(a)(ita) "
                + dstjc.Tables[0].Rows[0]["nombres"].ToString() + ", con cédula de ciudadanía número " + dstjc.Tables[0].Rows[0]["mcli_numero_id"].ToString() + " a quien en adelante se le denominará “el/la Tarjetahabiente o socio”, "
                + "legalmente capaces para contratar y obligarse declaran que se sujetarán íntegramente a las estipulaciones del presente contrato.\n\n", letraNormal));
                PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
                celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1a.Colspan = 2;
                tsolIng.AddCell(celd1a);


                var phrase1 = new Phrase();
                phrase1.Add(new Chunk("Segunda.- Objeto.- ", letraBold));
                phrase1.Add(new Chunk(" El Co-emisor se obliga con el/la Tarjetahabiente a otorgarle el servicio financiero de tarjeta de crédito, a través "
                + "de la emisión de la tarjeta Cooperativa CREA - Mastercard, en adelante “la tarjeta”, conforme a las regulaciones legales vigentes y "
                + "conforme a lo estipulado en el presente instrumento contractual.\n\n", letraNormal));
                PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd2.Colspan = 2;
                tsolIng.AddCell(celd2);


                var phrase2 = new Phrase();
                phrase2.Add(new Chunk("Tercera.- Derechos y obligaciones de las partes.- ", letraBold));
                phrase2.Add(new Chunk("Son derechos y obligaciones de las partes: \n\n", letraNormal));
                PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 2;
                tsolIng.AddCell(celd3);

                var phrase3 = new Phrase();
                phrase3.Add(new Chunk("1.- El/la Tarjetahabiente: ", letraBold));
                phrase3.Add(new Chunk(" 1) Utilizar los servicios y prestaciones que ofrece la tarjeta. 2) Suscribir las notas de cargo por los "
                + "consumos realizados cuando sea requerido por los establecimientos comerciales. 3) Utilizar y gozar de los demás servicios y "
                + "beneficios gratuitos o remunerados que se incorporen a la tarjeta. 4) Pagar al Co-emisor los consumos y los avances en efectivo "
                + "realizados, más los cargos en los plazos establecidos en el estado de cuenta. 5) Informar de manera inmediata al Co-emisor "
                + "cualquier inconveniente que genere el uso de la tarjeta. 6) El Tarjetahabiente tiene la obligación de actualizar su información "
                + "personal y financiera cuando sea requerido por el Co-emisor o, cuando haya modificado su dirección de domicilio laboral, correo "
                + "electrónico, número de teléfono u otros datos o información personal, comercial o financiera ya que, conoce y acepta que mientras no "
                + "actualice su información la Cooperativa entenderá que las notificaciones o comunicaciones así como cualquier otra gestión fue "
                + "receptada y aceptada por el Tarjetahabiente por medio de los canales físicos o electrónicos registrados.\n\n", letraNormal));
                PdfPCell celd4 = new PdfPCell(new Phrase(phrase3));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd4.Colspan = 2;
                tsolIng.AddCell(celd4);


                var phrase4 = new Phrase();
                phrase4.Add(new Chunk("2.- El Co-emisor: ", letraBold));
                phrase4.Add(new Chunk(" 1) Cobrar los consumos, cargos, honorarios y otras retribuciones generados por el uso de la tarjeta y percibir "
                + "intereses en estricto cumplimiento de la normativa legal vigente. 2) No cobrar valores superiores a las obligaciones pendientes de pago. "
                + "3) Establecer un servicio telefónico o cualquier otro medio electrónico de funcionamiento permanente y verificable que permita a el/ la "
                + "Tarjetahabiente realizar consultas o reclamos y notificar la pérdida, sustracción o hurto de la tarjeta. 4) Entregar al Tarjetahabiente una "
                + "copia del presente contrato.\n\n", letraNormal));
                PdfPCell celd5 = new PdfPCell(new Phrase(phrase4));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd5.Colspan = 2;
                tsolIng.AddCell(celd5);

                PdfPCell celdex = new PdfPCell(new Phrase("Exclusión de responsabilidad de la Cooperativa:\n\n", letraBold1));
                celdex.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdex.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdex.Colspan = 2;
                tsolIng.AddCell(celdex);

                PdfPCell celdex1 = new PdfPCell(new Phrase("LA COOPERATIVA Y/O CO-EMISOR en ningún caso será responsable ni responderá por los defectos de calidad, cantidad u otras "
                + "condiciones y características de los bienes y/o servicios que el TARJETAHABIENTE adquiera mediante la utilización de la "
                + "TARJETA, ni por el incumplimiento de las obligaciones contractuales por parte del(los) establecimientos afiliados al sistema de la tarjeta "
                + "en el(los) que se realizó el respectivo consumo, por lo que todo reclamo al respecto deberá formularse directamente al(los) "
                + "establecimiento(s).\n\n"
                + "Las demás establecidas en este instrumento. \n\n", letraNormal));
                celdex1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdex1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdex1.Colspan = 2;
                tsolIng.AddCell(celdex1);

                var phrase6 = new Phrase();
                phrase6.Add(new Chunk("Cuarta.- Servicios y prestaciones.- ", letraBold));
                phrase6.Add(new Chunk(" 1.- Adquirir bienes o pagar servicios en todos los establecimientos afiliados a Mastercard "
                + "Internacional con cobertura a nivel nacional e internacional, bajo cualquiera de los sistemas de crédito rotativo o diferido por medios "
                + "presenciales o electrónicos. 2.- Realizar avances de efectivo hasta por el 80% del cupo disponible en las agencias del Co-emisor, a "
                + "través de los canales electrónicos oficialmente habilitados o, por medio de la red de cajeros automáticos de CREA hasta por el valor de "
                + "$600.00 diarios; por BANRED hasta por el valor de $300.00 diarios siempre y cuando se realice en transacciones de hasta $100.00 "
                + "cada una y; por CIRRUS lo definido por la red. 3.- Los servicios y beneficios gratuitos o remunerados, promociones y descuentos "
                + "en los establecimientos afiliados de acuerdo a las condiciones y restricciones establecidas. 4.- Emisión de tarjetas adicionales con "
                + "un porcentaje del cupo de crédito otorgada a él/la Tarjetahabiente. 5.- Los servicios y prestaciones que posteriormente ofreciere el "
                + "Co-emisor, serán puestos en conocimiento del/la Tarjetahabiente, quien expresará su aceptación mediante el uso de los servicios ofertados "
                + "o por cualquier otro medio legalmente aceptado.\n\n", letraNormal));
                phrase6.Add(new Chunk("4.1 Servicio Financiero con cargo diferenciado: ", letraBold));
                phrase6.Add(new Chunk(" Proceso operativo y de aprobación: Cuando un socio requiera un avance de "
               + "efectivo de su tarjeta de crédito, conforme los términos y condiciones descritos en el presente contrato, podrá utilizar los "
               + "siguientes medios: a) ATM: En este caso, el Socio se acerca a cualquier ATM y realiza el avance respectivo usando la tarjeta de "
               + "crédito física. b) Oficinas.- Balcón de servicios: En este caso, el Socio se presenta en el balcón de servicios en donde el co emisor "
               + "verifica la identidad del Socio y el cupo disponible para realizar el avance, informando los costos y opciones para diferido; "
               + "conforme las diposiciones del socio, el co emisor procede a registrar el avance en el sistema financiero. Finalmente, El co emisor "
               + "genera el documento Avance de Efectivo el cual será firmado por el socio. Finalmente, el avance se encuentrará acreditado en "
               + "la cuenta de ahorros anclada a la tarjeta del socio.\n\n", letraNormal));
                PdfPCell celd7 = new PdfPCell(new Phrase(phrase6));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd7.Colspan = 2;
                tsolIng.AddCell(celd7);


                /* var phrase6a = new Phrase();
                 phrase6a.Add(new Chunk("4.1 Servicio Financiero con cargo diferenciado: ", letraBold));
                 phrase6a.Add(new Chunk(" Proceso operativo y de aprobación: Cuando un socio requiera un avance de "
                 + "efectivo de su tarjeta de crédito, conforme los términos y condiciones descritos en el presente contrato, podrá utilizar los "
                 + "siguientes medios: a) ATM: En este caso, el Socio se acerca a cualquier ATM y realiza el avance respectivo usando la tarjeta de "
                 + "crédito física. b) Oficinas.- Balcón de servicios: En este caso, el Socio se presenta en el balcón de servicios en donde el co emisor "
                 + "verifica la identidad del Socio y el cupo disponible para realizar el avance, informando los costos y opciones para diferido; "
                 + "conforme las diposiciones del socio, el co emisor procede a registrar el avance en el sistema financiero. Finalmente, El co emisor "
                 + "genera el documento Avance de Efectivo el cual será firmado por el socio. Finalmente, el avance se encuentrará acreditado en "
                 + "la cuenta de ahorros anclada a la tarjeta del socio.\n\n", letraNormal));
                 PdfPCell celd7a = new PdfPCell(new Phrase(phrase6a));
                 celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                 celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                 celd7.Colspan = 2;
                 tsolIng.AddCell(celd7a);*/


                PdfPCell celdex3 = new PdfPCell(new Phrase("Quinta.- Términos y condiciones.-\n\n", letraBold));
                celdex3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdex3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdex3.Colspan = 2;
                tsolIng.AddCell(celdex3);

                var phrase7 = new Phrase();
                phrase7.Add(new Chunk("1.- Cancelación.- ", letraBold));
                phrase7.Add(new Chunk(" El/la Tarjetahabiente podrá solicitar la cancelación de la(s) tarjeta(s) en cualquier momento en las agencias de la "
                + "Cooperativa o, por medio de los canales telefónicos o electrónicos establecidos por el Co-emisor.La cancelación comprende la "
                + "desactivación definitiva de la(s) tarjetas(s) sin embargo, no da por terminado el presente contrato, el cual se mantendrá vigente "
                + "hasta que se hayan pagado todas las obligaciones económicas por parte del Tarjetahabiente. \n\n"
                + "En caso de que la cancelación sea temporal y se solicite la activación, la tarjeta se habilitará con el mismo número.\n\n", letraNormal));
                PdfPCell celd8 = new PdfPCell(new Phrase(phrase7));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd8.Colspan = 2;
                tsolIng.AddCell(celd8);

                var phrase8 = new Phrase();
                phrase8.Add(new Chunk("2.- Cuentas vinculadas.- ", letraBold));
                phrase8.Add(new Chunk(" El/la Tarjetahabiente solicita y autoriza al Co-emisor que sus consumos, avances en efectivo y pagos, "
                + "con sus respectivos cargos u otros sean vinculados a su cuenta de ahorros designada por el tarjetahabiente en la solicitud de la tarjeta de "
                + "crédito ya sea de manera física o electrónica, a fin de que el Co-emisor realice el débito automáticamente en las fechas previstas en el "
                + "estado de cuenta, dependiendo si es el pago mínimo o total.\n", letraNormal));
                PdfPCell celd9 = new PdfPCell(new Phrase(phrase8));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd9.Colspan = 2;
                tsolIng.AddCell(celd9);


                PdfPCell celd10 = new PdfPCell(new Phrase("El tarjetahabiente autoriza al Co-emisor a debitar y cobrar los saldos pendientes, así como, los intereses respectivos de su cuenta de "
                + "ahorros registrada en la solicitud de la tarjeta.\n\n", letraNormal));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd10.Colspan = 2;
                tsolIng.AddCell(celd10);

                var phrase9 = new Phrase();
                phrase9.Add(new Chunk("3.- Cupo de crédito.- ", letraBold));
                phrase9.Add(new Chunk(" a) El cupo de crédito es el monto máximo con el cual el/la Tarjetahabiente podrá realizar sus consumos o "
                + "avances en efectivo, será comunicado a él/la Tarjetahabiente al momento de aprobación de su solicitud, además constará en el estado "
                + "de cuenta el cupo utilizado y disponible. b) El cupo de crédito será fijado por el Co-emisor en función del análisis de la capacidad de "
                + "pago, consumos regulares de el/la Tarjetahabiente, de su calificación y registros crediticios. c) El Co-emisor podrá reajustar o modificar "
                + "el cupo de crédito, aumentando o disminuyendo; éstas modificaciones serán notificadas a él/la Tarjetahabiente en su estado de "
                + "cuenta. De igual forma, el cupo de crédito se podrá reajustar con la petición del tarjetahabiente y la aprobación del Co emisor.\n\n", letraNormal));
                PdfPCell celd11 = new PdfPCell(new Phrase(phrase9));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11.Colspan = 2;
                tsolIng.AddCell(celd11);


                var phrase10 = new Phrase();
                phrase10.Add(new Chunk("4.- Suspensión  de la tarjeta de crédito. - El socio expresamente autoriza a CREA proceder con la suspensión " +
                    "de la tarjeta de crédito en los siguientes casos:.- ", letraBold));
                phrase10.Add(new Chunk(" a) En caso de detectarse intentos de fraude o uso indebido de la tarjeta, el Co-emisor podrá "
                + "suspender el uso a fin de proteger los intereses del/la Tarjetahabiente, del Co-emisor y/o terceros; esta suspensión no acarreará ningún "
                + "tipo de cargo. La suspensión será notificada a través de los medios físicos o electrónicos registrados por el tarjetahabiente, "
                + "no obstante, el Co-emisor no será responsable por los consumos, pagos efectuados ni las acciones que se desprendan del uso "
                + "indebido. b) En caso de que el socio no cancele al menos el pago mínimo dentro de los diez días posteriores "
                + "a la fecha máxima de pago, CREA procederá con la suspensión inmediata de la tarjeta. c) Por solicitud del socio.\n\n", letraNormal));
                PdfPCell celd12 = new PdfPCell(new Phrase(phrase10));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd12.Colspan = 2;
                tsolIng.AddCell(celd12);

                var phrase11 = new Phrase();
                phrase11.Add(new Chunk("5.- Clave de seguridad.- ", letraBold));
                phrase11.Add(new Chunk(" La tarjeta de crédito estará activada al momento de la entrega al tarjetahabiente. El Co-emisor asignará un "
                + "número secreto o clave individual provisional para cada tarjeta emitida, la cual deberá de ser modificada inmediatamente por el "
                + "tarjetahabiente, siendo de su entera responsabilidad y seguridad el cambio de la misma. "
                + "La tarjeta habilitará al tarjetahabiente a realizar avances en efectivo, compras de bienes y/o servicios por medios físicos o "
                + "electrónicos, incluyendo expresamente cualquier otro medio que no requiera o no quede constancia de la firma del/la "
                + "Tarjetahabiente, quien expresa su aceptación respecto de la utilización de la Tarjeta en este sentido, asumiendo total "
                + "responsabilidad sobre el riesgo que pueda derivarse de la misma. El tarjetahabiente conoce y acepta la responsabilidad y "
                + "consecuencias del uso de la tarjeta por tanto, se obliga a mantener la misma en un lugar seguro, en su custodio la clave y no entregar "
                + "o prestar la tarjeta a ninguna persona. De igual forma, el tarjetahabiente será el responsable de los datos registrados en las compras, "
                + "consumos o transacciones por medios físicos o electrónicos y su consecuencia como robo de claves, hacker, virus o cualquier otro "
                + "incidente de seguridad.\n\n" +

                "El tarjetahabiente solicita y autoriza para que, en caso de requerir el cambio de clave de la tarjeta de crédito, pueda realizar por medio del "
                + "servicio de Chatbot “Mari” de la Cooperativa. La Cooperativa no será responsable del uso y manipulación que tenga el socio para "
                + "acceder a este servicio por medio de su aplicativo de WhatsApp.\n\n" +
                "Al utilizar los servicios electrónicos, el tarjetahabiente conoce que las interacciones por internet nunca serán totalmente privadas ni "
                + "seguras y, que el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las "
                + "medidas de seguridad necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace responsable por "
                + "cualquier virus o daño informático o tecnológico que se pudiera presentar en el transcurso de la manipulación de los servicios "
                + "electrónicos. \n" +
                "El socio será el único responsable por la compatibilidad del equipo que use para ingresar a los servicios electrónicos, así como por los "
                + "gastos asociados con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas de igual forma, se responsabiliza "
                + "sobre el proveedor de internet y la disponibilidad del mismo.\n\n", letraNormal));

                PdfPCell celd13 = new PdfPCell(new Phrase(phrase11));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd13.Colspan = 2;
                tsolIng.AddCell(celd13);

                var phrase11b = new Phrase();
                phrase11b.Add(new Chunk("6.- Autorización salida del país.- ", letraBold));
                phrase11b.Add(new Chunk(" El tarjeta habiente conoce y acepta que para que la tarjeta esté habilitada en caso de salida del "
                + "país, deberá notificar previamente a la Cooperativa ya sea por medio del Contact Center 07 5005500, físicamente en cualquiera de las "
                + "agencias de la Cooperativa en los horarios y días de atención habilitados o, podrá realizar directamente el tarjetahabiente por medio de la "
                + "APP o WEB de la Institución; de esta forma la tarjeta estará habilitada para que el Tarjetahabiente pueda utilizar en territorio internacional.\n\n", letraNormal));
                PdfPCell celd13a = new PdfPCell(new Phrase(phrase11b));
                celd13a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd13a.Colspan = 2;
                tsolIng.AddCell(celd13a);

                var phrase11c = new Phrase();
                phrase11c.Add(new Chunk("7.-Plan de Recompensa.- ", letraBold));
                phrase11c.Add(new Chunk(" La Cooperativa manejará el plan de recompensa para el tarjetahabiente a través de acumulación de "
                + "puntos por compras realizadas en cualquier establecimiento afiliado y, conforme los términos y condiciones que se aplicarán "
                + "únicamente si el socio autoriza afiliarse al mismo. \n\n", letraNormal));
                PdfPCell celd13b = new PdfPCell(new Phrase(phrase11c));
                celd13b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd13b.Colspan = 2;
                tsolIng.AddCell(celd13b);

                var phrase12 = new Phrase();
                phrase12.Add(new Chunk("Sexta.- Propiedad e intrasferibilidad de la tarjeta.- ", letraBold));
                phrase12.Add(new Chunk(" El Co emisor es el propietario exclusivo de la tarjeta por lo que, si "
                + "el/la Tarjetahabiente incumpliere cualquiera de las obligaciones contenidas en este contrato, el Co-emisor se reserva el derecho de retirar, "
                + "cancelar o suspender en cualquier momento, lo cual será debidamente comunicado a el/la Tarjetahabiente indicando las causas. \n\n" +
                "2.- El/la Tarjetahabiente se obliga a devolver la tarjeta inmediatamente después de ser notificado; si continuara utilizando, será responsable "
                + "por el uso no autorizado y pagará todas las obligaciones económicas o perjuicios legales generados por el uso no autorizado de la tarjeta. \n" +
                "3.- La tarjeta y la clave de seguridad son de uso personal e intransferible de su titular, siendo responsable por su incorrecta "
                + "utilización, quedando expresamente prohibido entregar la tarjeta o clave de seguridad a otra persona que no sea el titular para su uso, "
                + "en este caso el tarjetahabiente será el único responsable de las transacciones realizadas y del pago. \n" +
                "Así mismo, el tarjetahabiente conoce su obligación de mantener la tarjeta en un lugar seguro y, de conservar su clave en estricta reserva "
                + "a fin de evitar perjuicios en su patrimonio; por lo que, el tarjetahabiente conoce y acepta que será el único responsable civil, penal y "
                + "legalmente por su correcta utilización.\n\n", letraNormal));
                PdfPCell celd14 = new PdfPCell(new Phrase(phrase12));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd14.Colspan = 2;
                tsolIng.AddCell(celd14);

                var phrase13 = new Phrase();
                phrase13.Add(new Chunk("Séptima.- Anexos.- ", letraBold));
                phrase13.Add(new Chunk(" Las partes aceptan y reconocen que constituyen parte de este contrato los anexos con las especificaciones que "
                + "se detallan a continuación:\n\n" +
                "Anexo 1: Tarifario de tarjetas de crédito. - Este tarifario contiene las especificaciones de tasas de interés, intereses de financiamiento, "
                + "cargos, cobros, mora, costos de planes de recompensa y demás rubros que el tarjetahabiente declara que han sido revisados y "
                + "aceptados íntegramente por él. \n" +
                "Anexo 2: Comprobante de la entrega de la tarjeta de crédito. \n" +
                "Anexo 3: Plan de recompensa\n\n", letraNormal));
                PdfPCell celd15 = new PdfPCell(new Phrase(phrase13));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd15.Colspan = 2;
                tsolIng.AddCell(celd15);

                Doc.Add(tsolIng);

                var phrase17 = new Phrase();
                phrase17.Add(new Chunk("1.- Fecha de corte y fecha máxima de pago. - ", letraBold));
                phrase17.Add(new Chunk(" La fecha de corte para la facturación de los consumos efectuados más los cargos " +
                "generados será el día 18 de cada mes y la fecha máxima de pago será el día 5 de cada mes.\n\n", letraNormal));
                PdfPCell celd22 = new PdfPCell(new Phrase(phrase17));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd22.Colspan = 2;
                tsolIng1.AddCell(celd22);


                var phrase18 = new Phrase();
                phrase18.Add(new Chunk("Octava.- Plazo, renovación y terminación del contrato y cancelación de tarjetas.- ", letraBold));
                phrase18.Add(new Chunk(" 1.- El plazo de vigencia del presente contrato es indefinido y será exigible a partir de su suscripción. 2.- La renovación será de manera "
                + "automática y en las mismas condiciones, salvo que cualquiera de las partes manifieste su voluntad de no renovarlo, con treinta días de "
                + "anticipación a su vencimiento. 3.- La tarjeta tendrá una vigencia de 5 años y la fecha de caducidad constará grabada en la misma, "
                + "se entenderá que las partes desean renovar si no han manifestado su voluntad de cancelarla con al menos treinta días de anticipación a "
                + "la fecha señalada. 4.- Los cargos que se generen por renovación serán incluidos dentro del estado de cuenta del mes en que se genera "
                + "la renovación. 5.- Las partes, en cualquier tiempo, podrán dar por terminado este contrato; el Co-emisor podrá dar por terminado "
                + "unilateralmente cuando el/la Tarjetahabiente haya incumplido cualquiera de las obligaciones establecidas en el presente contrato para "
                + "lo cual, el/la Tarjetahabiente deberá proceder con la devolución de la(s) tarjeta(s) al Co-emisor y realizar el pago de todas las obligaciones "
                + "adquiridas por el uso de la tarjeta 6.- En caso de terminación anticipada del contrato, los valores cobrados con anticipación de haberlos, "
                + "serán devueltos de manera proporcional por el tiempo de utilización o prestación no devengadas, siempre y cuando se verifique "
                + "previamente el pago total de las obligaciones económicas del/la Tarjetahabiente.\n\n", letraNormal));
                PdfPCell celd23 = new PdfPCell(new Phrase(phrase18));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd23.Colspan = 2;
                tsolIng1.AddCell(celd23);

                var phrase19 = new Phrase();
                phrase19.Add(new Chunk("Novena.- Estado de cuenta, inconformidad y errores de facturación: ", letraBold));
                phrase19.Add(new Chunk(" 1.- El estado de cuenta se emitirá y enviará de "
                + "manera mensual. 2.- El envío se realizará al correo electrónico que haya registrado el/la Tarjetahabiente en la solicitud de la tarjeta; en "
                + "caso de que el correo electrónico esté desactualizado o tenga errores, es responsabilidad del tarjetahabiente actualizar "
                + "inmediatamente. 3.- El estado de cuenta contendrá todos los consumos, avances en efectivo generados en el mes "
                + "correspondiente y los vigentes, cargos y otras retribuciones inherentes al servicio. 4.- Si el/la Tarjetahabiente no recibiere su estado "
                + "de cuenta, deberá consultar su saldo en las agencias del Co-emisor o por los canales electrónicos legalmente habilitados; el/la "
                + "Tarjetahabiente acepta que no podrá invocar como causa para el no pago de los valores adeudados al Co-emisor, el retardo o falta de "
                + "recepción del estado de cuenta. 5.- El/la Tarjetahabiente en caso de inconformidad en el estado de cuenta mensual, sea por consumos "
                + "o errores en la facturación, deberá presentar su reclamo dentro de los 15 días siguientes contados a partir de su emisión; en caso de no "
                + "hacerlo se considerará la aceptación, facultando al Emisor a exigir el pago. 6.- El reclamo deberá ser presentado por escrito, indicando "
                + "expresamente los consumos que acepta y los que niega, con las justificaciones o documentos que lo sustente; el Co-emisor podrá solicitar "
                + "otros documentos para determinar la procedencia del reclamo. 7.- La presentación del reclamo no impide que el tarjetahabiente realice "
                + "el pago y generen los intereses legales y de mora, los que se reversarán en caso de que se aceptaré el reclamo. 8.- En caso de mora en "
                + "el pago de cualquiera de los pagos mensuales, El/la Tarjetahabiente se obliga a pagar el interés estipulado con el recargo legal por "
                + "mora que se calculará de conformidad con la Ley vigente y, los gastos administrativos, judiciales y honorarios profesionales que se "
                + "generen para la gestión del referido cobro. \n" +
                "9.- Por tanto, en caso de que el Tarjetahabiente incurra en mora en el pago de cualquiera de sus obligaciones derivadas del uso de la "
                + "tarjeta, la Cooperativa podrá declarar de plazo vencido todas las obligaciones de forma anticipada y acelerar los pagos.\n\n", letraNormal));
                PdfPCell celd24 = new PdfPCell(new Phrase(phrase19));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd24.Colspan = 2;
                tsolIng1.AddCell(celd24);

                var phrase20 = new Phrase();
                phrase20.Add(new Chunk("Décima.- Del pago, metodología del mínimo a pagar y periodo de gracia.- ", letraBold));
                phrase20.Add(new Chunk(" 1.- El/la Tarjetahabiente podrá realizar sus "
                + "pagos en cualquier agencia del Co-emisor, medios físicos o canales electrónicos establecidos por éste, hasta la fecha máxima de pago. "
                + "2.- El/la Tarjetahabiente podrá realizar el pago mínimo, el pago parcial o el pago total. 3.El/la tarjetahabiente cubrirá su obligación en "
                + "moneda de curso legal. 4.- El orden de pago aplicable será el siguiente: impuestos, prima de seguro de desgravamen en caso de que "
                + "el tarjeta habiente hubiere autorizado, interés de mora, intereses de financiamiento, cuotas de los consumos diferidos, porcentaje de "
                + "capital del saldo rotativo (% considerado en la metodología de pago mínimo), cargos, consumos corrientes correspondientes al mes "
                + "de facturación en su orden desde el más antiguo y en caso de que exista un sobrante de pago se aplicará al saldo rotativo " +
                "5.- El pago mínimo corresponde al 5% del capital rotativo, es decir del saldo de sus consumos de cada mes, más los respectivos intereses "
                + "de financiamiento, cuotas mensuales de los planes de crédito diferido, cuotas de afiliación o renovación, valor total de cuotas vencidas si "
                + "las tuviere, impuestos establecidos por ley, cargos de transacciones por: utilización de cajero automático, comisión avances en efectivo, "
                + "gestiones de cobranza, emisión de estado de cuenta y demás valores generados. 6.- El factor antes referido podrá variar de acuerdo "
                + "a las políticas del Co-emisor, en cuyo caso será oportunamente dado a conocer a él/la Tarjetahabiente, a través del estado de "
                + "cuenta, en ningún caso podrá superar el interés legal vigente. 7.- El período de gracia de pago es el lapso durante el cual el pago total "
                + "de los consumos realizados no genera interés o cargos financieros, la fecha límite estará indicada en el estado de cuenta identificado como "
                + "fecha \"máxima de pago\".\n\n", letraNormal));
                PdfPCell celd25 = new PdfPCell(new Phrase(phrase20));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd25.Colspan = 2;
                tsolIng1.AddCell(celd25);

                var phrase21 = new Phrase();
                phrase21.Add(new Chunk("Décimo primera.- Pérdida, sustracción o deterioro de la tarjeta.- ", letraBold));
                phrase21.Add(new Chunk(" 1.- En caso de pérdida, sustracción, robo, hurto o "
                + "deterioro de la tarjeta o vulneración de la seguridad de la clave personal o PIN, el/la Tarjetahabiente debidamente identificado por "
                + "sus nombres completos, número de cédula de identidad o ciudadanía, deberá notificar inmediatamente al Co-emisor, por escrito, vía "
                + "telefónica o por cualquier otro canal electrónico. 2.- El/la Tarjetahabiente no será responsable a partir del momento de notificación de los "
                + "consumos que se hagan con cargo a la tarjeta reportada. 3.- En caso de notificación telefónica, el mensaje magnetofónico constituirá "
                + "medio de prueba, de acuerdo a la ley vigente. 4.- En caso de omitirse la notificación, el/la Tarjetahabiente será responsable de "
                + "todos los consumos realizados hasta la fecha de aviso. 5.- Si la Tarjeta retorna al poder del/la Tarjetahabiente, éste se obliga a no usarla "
                + "y a devolverla inmediatamente al Co-emisor.\n\n", letraNormal));
                PdfPCell celd26 = new PdfPCell(new Phrase(phrase21));
                celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd26.Colspan = 2;
                tsolIng1.AddCell(celd26);

                var phrase22 = new Phrase();
                phrase22.Add(new Chunk("Décima segunda.- Seguro de desgravámen y aceptación de condiciones.- \n\n", letraBold));
                phrase22.Add(new Chunk(" 1.- El/la Tarjetahabiente conoce que en caso de requerir seguro de desgravamen podrá solicitar a la Cooperativa, a fin de que, el "
                + "tarjetahabiente suscriba los documentos de la aseguradora, la aceptación de los términos, condiciones y autorizaciones de débito "
                + "de los valores establecidos por la misma.\n", letraNormal));
                PdfPCell celd27 = new PdfPCell(new Phrase(phrase22));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd27.Colspan = 2;
                tsolIng1.AddCell(celd27);

                PdfPCell celd29 = new PdfPCell(new Phrase("El socio declara que ha sido informado sobre las consecuencias legales que se pudieran generar en caso de "
                + "no contar con el seguro de desgravamen, así como, conoce que en cualquier tiempo podrá solicitar el mismo.\n\n", letraNormal));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd29.Colspan = 2;
                tsolIng1.AddCell(celd29);

                PdfPCell celd33 = new PdfPCell(new Phrase("Décima tercera.- Declaración:", letraBold));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd33.Colspan = 2;
                tsolIng1.AddCell(celd33);

                var phrase23 = new Phrase();
                phrase23.Add(new Chunk("Licitud de fondos.- ", letraBold));
                phrase23.Add(new Chunk(" El/la Tarjetahabiente declara que todos los consumos que realice con la(s) tarjeta(s) serán para actividades " +
                "lícitas al igual que los valores para el pago, por lo que autoriza al Co-emisor a realizar el análisis y verificaciones que considere " +
                "expresamente necesarios y se obliga suscribir los documentos que requiera el Co-emisor para este fin. También autoriza al Co-emisor " +
                "a reportar a las autoridades competentes en caso de llegar a determinar la existencia de operaciones y/o transacciones inusuales e " +
                "injustificadas. En virtud de lo autorizado, renuncia a instaurar cualquier tipo de acción civil, penal o administrativa en contra del Co-emisor " +
                "por esta causa.\n\n"
                + "El tarjetahabiente declara que la Cooperativa le explicó y le entregó este contrato, así como los anexos para su revisión y aceptación, por "
                + "tanto, declara que entiende y se sujetará a todas las cláusulas de este instrumento.\n\n", letraNormal));
                PdfPCell celd34 = new PdfPCell(new Phrase(phrase23));
                celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd34.Colspan = 2;
                tsolIng1.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("Décima cuarta.- Autorizaciones.-", letraBold));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd35.Colspan = 2;
                tsolIng1.AddCell(celd35);

                var phrase24 = new Phrase();
                phrase24.Add(new Chunk("l.- Consulta y uso de información.- ", letraBold));
                phrase24.Add(new Chunk(" El/la Tarjetahabiente autoriza al Co-emisor para que, cuantas veces crea necesario, obtenga "
                + "de cualquier organismo público o privado referencias e información personal relativas a su acompañamiento crediticio, cumplimiento "
                + "de obligaciones, manejo de tarjetas de crédito y en general cualquier información personal relevante para conocer y / o evaluar su "
                + "desempeño como deudor, la capacidad de pago, riesgo futuro o validación de información. Así mismo, autoriza a transferir procesar, "
                + "reportar y suministrar cualquier información de carácter financiero y comercial en cualquier entidad de registro crediticio debidamente "
                + "constituida. El/la tarjetahabiente autoriza al Co-emisor a utilizar su información personal ya sea teléfonos, dirección domiciliar, laboral o "
                + "datos personales en general para validar los mismos, para realizar cualquier control que la entidad estime oportuna y para gestionar "
                + "la cobranza judicial o extrajudicial en caso de ser oportuno.\n\n"
                + "El tarjetahabiente autoriza que se le envié publicidad o información comercial de manera física o electrónica a sus contactos registrados.\n" +
                "El tarjetahabiente autoriza para que la Cooperativa por medio de su chatbot “Mari” así como por los demás canales electrónicos "
                + "oficiales de la Cooperativa le envíe publicidad, notificaciones, información de sus movimientos transaccionales o cualquier "
                + "información sobre su tarjeta.\n\n" +
                "El tarjetahabiente autoriza al Co-emisor para que en caso de no pago de los valores de la tarjeta se proceda a bloquear, descontar o "
                + "cobrar los valores pendientes de la cuenta de ahorros principal de su titularidad registrada en la solicitud de la tarjeta, previo a iniciar "
                + "una acción legal.\n\n", letraNormal));
                PdfPCell celd36 = new PdfPCell(new Phrase(phrase24));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd36.Colspan = 2;
                tsolIng1.AddCell(celd36);


                var phrase25 = new Phrase();
                phrase25.Add(new Chunk("2.-Pagos vencidos.- ", letraBold));
                phrase25.Add(new Chunk(" El/la Tarjetahabiente autoriza que, en caso de vencimiento de los pagos mensuales reflejados en el estado "
                + "de cuenta, El Emisor está facultado a debitar y cobrar automáticamente de la cuenta de ahorros designada por el tarjetahabiente en la "
                + "solicitud de la tarjeta.\n\n", letraNormal));
                PdfPCell celd37 = new PdfPCell(new Phrase(phrase25));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd37.Colspan = 2;
                tsolIng1.AddCell(celd37);

                var phrase26 = new Phrase();
                phrase26.Add(new Chunk("Décima quinta.- Solución de controversias, competencia y jurisdicción. - ", letraBold));
                phrase26.Add(new Chunk(" 1.- Las controversias derivadas de la aplicación o ejecución del presente contrato, serán resueltas de manera directa en las Agencias de "
                + "la Cooperativa de forma directa con el Tarjetahabiente. 2.- En caso de persistir las controversias o que las mismas sean imposibles de acordar, las "
                + "partes renuncian fuero y domicilio y expresan que se someterán a los jueces competentes de la ciudad de Cuenca, provincia del Azuay "
                + "y al procedimiento establecido en la ley.\n\n", letraNormal));
                PdfPCell celd38 = new PdfPCell(new Phrase(phrase26));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd38.Colspan = 2;
                tsolIng1.AddCell(celd38);

                var phrase27 = new Phrase();
                phrase27.Add(new Chunk("Décima sexta.- Aceptación. – \n", letraBold));
                phrase27.Add(new Chunk(" Las partes declaran que conocen y aceptan todas las obligaciones que adquieren mediante la suscripción del presente contrato.\n\n", letraNormal));
                PdfPCell celd39 = new PdfPCell(new Phrase(phrase27));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd39.Colspan = 2;
                tsolIng1.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("En constancia y en fe de aceptación lo suscriben en la ciudad de, " + sCiudad + ", " + Convert.ToDateTime(dstjc.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString()).ToString("dd / MMMM / yyyy") + ".\n\n\n", letraNormal));
                //PdfPCell celd40 = new PdfPCell(new Phrase("En constancia y en fe de aceptación lo suscriben en ______________________, " + Convert.ToDateTime(dstjc.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString()).ToString("dd/MMMM/yyyy") + ".\n\n\n", letraNormal));
                celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd40.Colspan = 2;
                tsolIng1.AddCell(celd40);


                Doc.Add(tsolIng1);

                PdfPTable tInfoBasica = new PdfPTable(4);
                tInfoBasica.WidthPercentage = 90;
                tInfoBasica.TotalWidth = page.Width - 90;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .4f, .3f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);

                PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA2.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA2);

                DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario=" + dstjc.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
                string sCargoOf = "";
                string sNombreUsr = "";

                if (dtCargoOf.Tables[0].Rows.Count != 0)
                {
                    sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                    sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
                }


                PdfPCell celd47 = new PdfPCell(new Phrase(
                    "________________________________________\n" +
                    "Firma: LA COOPERATIVA\n" +
                    dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString() + "\n" +
                    "AGENCIA: " + dstjc.Tables[0].Rows[0]["DIRECCION"].ToString(), letraBold));
                // "Diana" + "\n", letraBold));
                celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                celd47.Colspan = 2;
                tInfoBasica.AddCell(celd47);

                PdfPCell celd48 = new PdfPCell(new Phrase("________________________________________\n" +
                "Firma: El/La tarjeta habiente\n" + (dstjc.Tables[0].Rows[0]["NOMBRES"].ToString() + "\n" +
                "C.C. : " + dstjc.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n"), letraBold));
                celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                celd48.Colspan = 2;
                tInfoBasica.AddCell(celd48);

                var phrase27f = new Phrase();
                phrase27f.Add(new Chunk("Dirección: ", letraBold));
                phrase27f.Add(new Chunk(dstjc.Tables[0].Rows[0]["DIRECCION"].ToString() + "\n\n", letraNormal));
                PdfPCell celd50a = new PdfPCell(phrase27f);
                celd50a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd50a.HorizontalAlignment = Element.ALIGN_LEFT;
                celd50a.Colspan = 2;
                tInfoBasica.AddCell(celd50a);

                Doc.Add(tInfoBasica);

                if (dstjc.Tables[0].Rows[0]["TIENE_GARANTE"].ToString() == "S")
                {

                    Doc.NewPage();

                    #region Garantes

                    PdfPTable tGarantes = new PdfPTable(2);
                    tGarantes.WidthPercentage = 100;
                    tGarantes.TotalWidth = page.Width;
                    tGarantes.HorizontalAlignment = 1;
                    //tGarantes.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                    float[] widthtGarantes = new float[] { .7f, .7f };
                    tGarantes.SetWidths(widthtGarantes);
                    tGarantes.SpacingAfter = 20f;

                    var phrase28 = new Phrase();
                    phrase28.Add(new Chunk("GARANTE(S)  \n\n", letraBold));
                    phrase28.Add(new Chunk("Me constituyo en garante(s) de el/la Tarjetahabiente obligándome solidaria, indivisible e incondicionalmente a cumplir oportunamente "
                    + "todas las obligaciones que éste hubiere contraído a favor del Co-emisor, según las estipulaciones del presente Contrato y las "
                    + "modificaciones que se hicieren en el futuro, a las que expresamente me obligo. Me someto libre y voluntariamente, a la jurisdicción, "
                    + "competencia y trámite a los que se ha sometido mi garantizado, en los mismos términos y condiciones, y garantizando de igual "
                    + "manera el cumplimiento de todas las obligaciones pasadas, presente y futuras contraídas o por contraer, por el / la Tarjetahabiente "
                    + "que he garantizado.Conozco que en los contratos y/o instrumentos que hemos suscrito no aplica el beneficio de orden y exclusión "
                    + "para los fiadores, tanto por tratarse de garantías solidarias como por su expresa renuncia.\n\n", letraNormal));
                    PdfPCell celd41 = new PdfPCell(new Phrase(phrase28));
                    celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd41.Colspan = 2;
                    tGarantes.AddCell(celd41);

                    PdfPCell celGar1 = new PdfPCell(new Phrase("La garantía tendrá una vigencia indefinida. El/los garante(s) podrá(n), en cualquier tiempo, retirarla y no será(n) responsable(s) por "
                    + "los consumos que se efectúen, a partir de la fecha de notificación del particular al Emisor.\n\n", letraNormal));
                    celGar1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celGar1.Colspan = 2;
                    tGarantes.AddCell(celGar1);

                    PdfPCell celGar2 = new PdfPCell(new Phrase("Autorizo al Co-emisor para que, cuantas veces crea necesario, obtenga de cualquier organismo público o privado "
                    + "referencias e información personal relativas a mi comportamiento crediticio, para conocer y / o evaluar mi desempeño como deudor, mi capacidad "
                    + "de pago y / o riesgo futuro; así mismo, autorizo a transferir procesar, reportar y suministrar cualquier información de carácter financiero "
                    + "y comercial en cualquier entidad de registro crediticio debidamente constituida.\n\n", letraNormal));
                    celGar2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celGar2.Colspan = 2;
                    tGarantes.AddCell(celGar2);

                    PdfPCell celGar3 = new PdfPCell(new Phrase("Autorizo al Co-emisor para que en caso de no pago de mi garantizado se proceda a descontar o cobrar los valores pendientes de "
                    + "mi cuenta de ahorros previo a iniciar una acción legal; en caso de no cubrir renuncio fuero y domicilio y me sujeto a los jueces competentes "
                    + "del cantón Cuenca de la provincia del Azuay, así como al procedimiento establecido en la ley.\n\n", letraNormal));
                    celGar3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celGar3.Colspan = 2;
                    tGarantes.AddCell(celGar3);

                    var phrase45 = new Phrase();
                    phrase45.Add(new Chunk("GARANTE(S)  \n\n", letraBold));
                    PdfPCell celd41a = new PdfPCell(new Phrase(phrase45));
                    celd41a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd41a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd41a.Colspan = 2;
                    tGarantes.AddCell(celd41a);

                    if (dtSoGar.Tables[0].Rows.Count >= 0)
                    {
                        PdfPCell celGar4 = new PdfPCell(new Phrase("\n\n\n\nFirma: ____________________________________________\n\n"
                        + "            " + dtSoGar.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " "
                        + dtSoGar.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " "
                        + dtSoGar.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString() + "\n"
                        + "C.C. :  " + dtSoGar.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n\n", letraBold));
                        celGar4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celGar4.HorizontalAlignment = Element.ALIGN_LEFT;
                        tGarantes.AddCell(celGar4);


                        PdfPCell celGar5 = new PdfPCell(new Phrase("\n\n\n\nFirma: ____________________________________________\n\n"
                        + "  \n"
                        + "C.C. : \n\n", letraBold));
                        celGar5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celGar5.HorizontalAlignment = Element.ALIGN_LEFT;
                        tGarantes.AddCell(celGar5);

                        string sFechaActual = System.DateTime.Now.ToString();

                        Doc.Add(tGarantes);
                    }
                    #endregion
                }

                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
            }
            catch (Exception ex)
            {
                Doc.Close();
                throw ex;
            }
            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                Response.TransmitFile(path);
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

            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados: Contrato Tarjetas de Creaditos...." + "<br>" +
                                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                                  "Número Línea: " + linea + "<br>" +
                                                  "Nombre del Archivo: " + fileName, "Exception : VERIFICA DATOS");
            return;
        }
    }
    #endregion

    #region IMP
    r2d2 r = new r2d2();
    #endregion

    private void validaCupo(string cupo, Decimal valorInicial, Decimal valorFinal, out string mensajeError, out string etiqueta)
    {
        Decimal residuo = 0;

        etiqueta = "";
        mensajeError = "";

        try
        {
            if (cupo.Length != 0)
            {
                if (Convert.ToDecimal(cupo) > 0)
                {
                    if (Convert.ToDecimal(cupo) < valorInicial || Convert.ToDecimal(cupo) > valorFinal)
                    {
                        etiqueta = "MENSAJE";
                        mensajeError = "El rango del cupo es de " + valorInicial + " hasta " + valorFinal + "";
                        return;
                    }
                }
                else
                {
                    etiqueta = "MENSAJE";
                    mensajeError = "El cupo solicitado tiene que ser mayor a cero";
                    return;
                }
            }
            else
            {
                etiqueta = "MENSAJE";
                mensajeError = "Tiene que ingresar el cupo solicitado.";
                return;
            }

            residuo = Convert.ToDecimal(cupo) % 100;
            if (residuo != 0)
            {
                etiqueta = "MENSAJE";
                mensajeError = "El valor ingresaso no es valido.";
                return;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: CUPO";
            mensajeError = "El valor ingresaso no es valido.";
            return;
        }
    }
    protected void btnValidaCupo_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        validaCupo(txtCupoSolicitado.Text, 500, 15000, out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            txtCupoSolicitado.Text = "00";
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
        }
    }

    protected void btnDigitalizacion_Click(object sender, EventArgs e)
    {
        string sActiva = "", sElimina = "", sNumeroImagenOut = "";
        if (txtNroSolicitud.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el numero de solicitud.");
            return;
        }

        if (cmbEstado.SelectedValue == "N")//cmbEstado.SelectedValue == "L" || 
            sActiva = "I";
        else
            sActiva = "A";


        #region FLUJO TARJETAS
        if (cmbEstado.SelectedValue == "A" || cmbEstado.SelectedValue == "E")//cmbEstado.SelectedValue == "L" || 
            sElimina = "N";
        else
            sElimina = "S";
        #endregion

        byte[] sDocumento = getObtienePdfDigitalizacion(txtNorIdentificacion.Text);

        DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ObtenerPdfExiste("3", "5", txtNroSolicitud.Text, out sError);
        if (sError.Length != 0)
        {

        }
        else
        {
            if (ds.Tables[0].Rows[0]["existe"].ToString().Equals("0"))
            {
                (new clsDocumentologia((objGeneral)Session["servidor"])).GuardarDocumentos(CODIGO_OPCION, sSubCodigo,
                                                                         "3", "5", txtNroSocio.Text, txtNroSolicitud.Text,
                                                                         sDocumento, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                         "SolMasivo_" + txtNroSolicitud.Text + ".pdf", "GRABAR", DateTime.Now.ToString("dd-MM-yyyy"), "", "0",
                                                                         "", out sNumeroImagenOut, out sPV_Error, out sError);
            }

        }





        IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + CODIGO_OPCION + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtNroSocio.Text + "&NUMERO_OPERACION=" + txtNroSolicitud.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
        ModalPopupExtender_DOCUFIN.Show();
    }

    protected void btnEnvBanAnalista_Click(object sender, EventArgs e)
    {
        guardaActualizaSolicitud("S");

    }

    protected void btnCargaEstado_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVA PASOS", "activaPasos('" + cmbEstado.SelectedValue + "');", true);
    }

    #region GARANTES
    protected void chkGarante_CheckedChanged(object sender, EventArgs e)
    {
        txtCodigoSocioGar.Text = "";
        txtNombreSocioGar.Text = "";

        divDatosGarante.Visible = false;

        if (chkGarante.Checked == true)
            divDatosGarante.Visible = true;
    }

    protected void chkseguroM_CheckedChanged(object sender, EventArgs e)
    {
        txtCodigoSocioGar.Text = "";
        txtNombreSocioGar.Text = "";

        divDatosGarante.Visible = false;

        if (chkGarante.Checked == true)
            divDatosGarante.Visible = true;
    }

    protected void chkGestionTarjeta_CheckedChanged(object sender, EventArgs e)
    {
        //--Valida Roles que tiene acceso a la Gestión TC
        objUsario objUser = (objUsario)Session["usuarios"];

        if (objUser.SCodigoRol == "DIR_SER_EL" || objUser.SCodigoRol == "COOR_SE" || objUser.SCodigoUser == "866" ||
            objUser.SCodigoRol == "PRG" || objUser.SCodigoRol == "PRG_TICS")
        {
            divTarjetaGestion.Visible = false;
            divCheckGestionTC.Visible = false;

            //--ACTIVA O DESACTIVA VER COMENTARIOS GESTIÓN TC
            if (txtNroSolicitud.Text.Length > 0)
            {
                DataSet infoGestionTC = new DataSet();
                getComentariosGestionTC(out infoGestionTC);
                if (infoGestionTC.Tables[0].Rows.Count == 0)
                {
                    btnVerComentariosGestionTC.Enabled = false;
                }
                else
                {
                    chkGestionTarjeta.Checked = true;
                    btnVerComentariosGestionTC.Enabled = true;
                }
            }

            if (txtNroSolicitud.Text.Length > 0)
                divCheckGestionTC.Visible = true;

            if (chkGestionTarjeta.Checked == true)
                divTarjetaGestion.Visible = true;
        }
        else
        {
            divCheckGestionTC.Visible = false;
            chkGestionTarjeta.Checked = false;
            divTarjetaGestion.Visible = false;

        }
    }

    protected void btnGuardarGestionTC_Click(object sender, EventArgs e)
    {
        objUsario usuario = (objUsario)Session["usuarios"];
        clsProcedimientosTarjetasCredito clsprocedureTC = new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]);

        if (txtComentarioGestionTC.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el comentario de la gestión", "Información");
            return;
        }

        try
        {
            if (clsprocedureTC.guardaComentariosGestionTC(usuario.SCodigoUser, "1", txtNroSolicitud.Text, txtComentarioGestionTC.Text, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Su comentario fue guardado correctamente.!", "Información");
                    txtComentarioGestionTC.Text = "";
                    //--ACTIVA O DESACTIVA VER COMENTARIOS GESTIÓN TC
                    DataSet infoGestionTC = null;
                    getComentariosGestionTC(out infoGestionTC);
                    if (infoGestionTC.Tables[0].Rows.Count == 0)
                    {
                        btnVerComentariosGestionTC.Enabled = false;
                    }
                    else
                    {
                        btnVerComentariosGestionTC.Enabled = true;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR BD: GUARDAR DATOS GESTIÓN TC", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR BD: GUARDAR DATOS GESTIÓN TC");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR DATOS GESTIÓN TC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR DATOS GESTIÓN TC");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception:  GUARDAR DATOS GESTIÓN TC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR DATOS GESTIÓN TC");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void getComentariosGestionTC(out DataSet dsInfoGestionTC)
    {
        dsInfoGestionTC = null;
        try
        {
            clsProcedimientosTarjetasCredito clsprocedureTC = new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]);
            dsInfoGestionTC = clsprocedureTC.listarComentariosGestionTC(txtNroSolicitud.Text, "1", out sPVError, out sError);
            if (sPVError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR BD: DATOS GESTIÓN TC", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR BD: DATOS GESTIÓN TC");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception:  DATOS GESTIÓN TC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS GESTIÓN TC");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ViewDataGestionTC(object sender, EventArgs e)
    {
        DataSet infoGestionTC = null;
        getComentariosGestionTC(out infoGestionTC);

        grdComentariosGestionTC.DataSource = infoGestionTC.Tables[0];
        grdComentariosGestionTC.DataBind();

        if (infoGestionTC.Tables[0].Rows.Count > 0)
        {
            ModalPopupExtenderComentariosGestionTC.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se encontraron resultados", "Información");
        }
    }

    protected void btnDatosSocioGarante_Click(object sender, EventArgs e)
    {
        try
        {
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocioGar.Text);
            txtCodigoSocioGar.Text = L[0].ToString();

            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_nombre_socio(" + txtCodigoSocioGar.Text + ") nombre_socio from dual", out sError));
            if (sError.Length == 0)
            {
                txtNombreSocioGar.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS GARANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS GARANTE");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS GARANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS GARANTE");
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

    #region RECUPERAR SOLICITUD
    protected void btnRecuperarSoli_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNroSocio.Text.Trim().Length == 0 || txtNroSolicitud.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la información para generar el procesos de recuperación.");
                return;
            }

            if (cmbEstado.SelectedValue != "N")
            {
                OKMessageBox1.ShowMessage("Solo se puede generar el proceso cuando una solicitud esta negada.");
                return;
            }

            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).regresarPendiente(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, txtNroSolicitud.Text, cmbEstado.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    recuperaDatos();
                    OKMessageBox1.ShowMessage("El proceso se realizo exitosamente.");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: RECUPERAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: RECUPERAR SOLICITUD");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR SOLICITUD");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: RECUPERAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: RECUPERAR SOLICITUD");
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

    #region NEGAR SOLICITUD
    protected void btnNegarSolicitud_Click(object sender, EventArgs e)
    {
        string url = "TCAprobacionTarjetaCredito.aspx?codigoSocio=" + txtNroSocio.Text + "&codigoSolicitud=" + txtNroSolicitud.Text + "&estadoSolicitud=P" + "&modulo=SO";
        Iframe5.Attributes["src"] = url;
        ModalPopupExtenderConozca.OnCancelScript = "Cancelari()";
        ModalPopupExtenderConozca.OnOkScript = "Cancelari()";
        ModalPopupExtenderConozca.Show();
    }
    #endregion


    protected void mostrarLugaresEntrega(out bool flagAllOptions)
    {
        flagAllOptions = false;
        DataSet dsAgenciasCuenca = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).AgenciasCuenca("1", out sError);
        if (sError.Length > 0)
        {
            OKMessageBox1.ShowMessage("Ha ocurrido un inconveniente al obtener las agencias", "Lugar Entrega");
            return;
        }

        int ageUsuario = int.Parse(((objUsario)Session["usuarios"]).SCodSuc);
        for (int a = 0; a < dsAgenciasCuenca.Tables[0].Rows.Count; a++)
        {
            int age = int.Parse(dsAgenciasCuenca.Tables[0].Rows[a]["CODIGO_SUCURSAL"].ToString());

            if (ageUsuario == age)
            {
                flagAllOptions = true;
                break;
            }
        }
    }

    #region METODOS PARA USAR EL MODELO DE TC


    //Metodos parar realizar la cosultar por el modelo 
    private void validarSocioModelo(out string mensajeError, out string etiqueta)
    {

        // listarCuentasModelo();

        string Respuestas, encripUsr, encriptClave, encriptTkn, outMensajeria, outContinuar;
        clsRespuestasJSON respuestaSalida = null;
        etiqueta = "";
        mensajeError = "";

        objUsario objSessionUsuario = (objUsario)Session["usuarios"];
        string sDispositivo = objSessionUsuario.SNombreMaquina;

        string codigoEncr = clsEncryptAES.EncryptStringAESMovil(txtNroSocio.Text);

        try
        {
            bool cumple = false;

            // BuscarSocioModelo();

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "OCULTARACORDEON", "ocultarAcordeon();", true);
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTARMODELO", "mostrarAcorMode();", true);
            getTokenUsrApp(out encriptTkn);

            if (encriptTkn == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            #region VINCULADOS RIESGOS
            mensajeria(out outMensajeria, out outContinuar, out mensajeError, out etiqueta);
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
            #endregion

            #region -- PRIMER PASO DONDE SE REALIZA LA VALIDACIÓN DE REQUISITOS Y EL SOCIO APRUEBA

            string primerPasoURL = callApi.getURL("SolicitudTCService.svc/verificaRequisitosSolicitudTC");

            string parametros = "{\"codigoSocio\":" + "\"" + txtNroSocio.Text + "\"" +
                                ",\"codigoProducto\":" + "\"105\"" +
                                ",\"montoSolicitado\":" + "\"0\"" +
                                ",\"sucursalUsuario\":" + "\"" + ((objUsario)Session["usuarios"]).SCodSuc + "\"" +
                                ",\"usuario\":" + "\"" + ((objUsario)Session["usuarios"]).SCodigoUser + "\"" +
                                ",\"canal\":" + "\"4\"" + "}";

            clsModeloSolicitudTC validaReq = callApi.ConsultMethodPostv2<clsModeloSolicitudTC>(encriptTkn, primerPasoURL, parametros, txtNroSocio.Text, out respuestaSalida);

            if (validaReq.sPayload == null)
            {
                if (validaReq.sRespuesta.CodigoError.Equals("10"))
                {
                    OKMessageBox1.ShowMessage(validaReq.sRespuesta.DescripcionError, validaReq.sRespuesta.TipoError);
                    return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "SOLICITUD NO PROCESADA", "" + validaReq.sRespuesta.DescripcionError + " " + txtNroSocio.Text, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "SOLICITUD NO PROCESADA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            #endregion -- FIN DE VALIDACION


            if (validaReq.sPayload.Continua.Equals("1"))
            {
                cumple = validaReq.sPayload.CumpleRequisitos;

                #region -- SE CONSULTA LA INFORMACIÓN DEL SOCIO PARA MOSTRAR EN EL FRONT Y CONSULTAR DATOS A EQUIFAX

                string datosSocioURL = callApi.getURL("Service.svc/InfoSocio");
                string datosEquifax360URL = callApi.getURL("Equifax360Service.svc/ConsultaEquifax360");

                string paramDatoSocio = "{\"sCodSocio\":" + "\"" + codigoEncr + "\"" + "}";

                InfoSocioModTC datosSocio = callApi.ConsultMethodPostv2<InfoSocioModTC>(encriptTkn, datosSocioURL, paramDatoSocio, txtNroSocio.Text, out respuestaSalida);

                txtcelularM.Text = datosSocio.InfoSocioResult.Celular;
                txtMailM.Text = datosSocio.InfoSocioResult.Email;


                string paramEquifax360 = "{\"codigoSocio\":" + "\"" + txtNroSocio.Text + "\"" +
                           ",\"cedula\":" + "\"" + datosSocio.InfoSocioResult.Id + "\"" +
                           ",\"tipoDocumento\":" + "\"C\"" +
                           ",\"canal\": 1" +
                           ",\"codigoUsuario\": 3" +
                           ",\"esSocio\": 1" +
                           ",\"codigoProducto\": 105" +
                           ",\"nombreDispositivo\":" + "\"" + sDispositivo + "\"" +
                           ",\"complete\": true" + "}";

                clsEquifax360 datosEquifax = callApi.ConsultMethodPostv2<clsEquifax360>(encriptTkn, datosEquifax360URL, paramEquifax360, txtNroSocio.Text, out respuestaSalida);

                if (datosEquifax.sRespuesta.CodigoError != "0")
                {
                    OKMessageBox1.ShowMessage(datosEquifax.sRespuesta.DescripcionError, "SOLICITUD NO PUEDE REALIZARSE - EQUIFAX");
                    return;
                }

                string codigoEquifax = datosEquifax.sRespuesta.CodigoError;
                //Preguntar que pasa si sale error en la consulta de equifax

                #endregion

                #region --VERIFICA POLITICAS SI SE CUMPLEN 
                string verificarReqURL = callApi.getURL("SolicitudTCService.svc/verificaPoliticasSolicitudTC");

                string paramVeredicto = "{\"codigoSocio\":" + "\"" + txtNroSocio.Text + "\"" +
                            ",\"codigoProducto\": 105" +
                            ",\"montoSolicitado\": 0" +
                            ",\"paso\": 2" +
                            ",\"canal\": 4" +
                            ",\"idConsulta\":" + "\"" + validaReq.sPayload.idConsulta + "\"" +
                            ",\"sucursalUsuario\":" + "\"" + ((objUsario)Session["usuarios"]).SCodSuc + "\"" +
                            ",\"usuario\":" + "\"" + ((objUsario)Session["usuarios"]).SCodigoUser + "\"" +
                            ",\"terminal\":" + "\"" + sDispositivo + "\"" + "}";

                bool cumplePoliticas = false;

                clsVeredictoPolitica verificaPoliticas = callApi.ConsultMethodPostv2<clsVeredictoPolitica>(encriptTkn, verificarReqURL, paramVeredicto, txtNroSocio.Text, out respuestaSalida);

                if (verificaPoliticas.sPayload == null)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "SOLICITUD NO PROCESADA", "" + verificaPoliticas.sRespuesta.DescripcionError + " " + txtNroSocio.Text, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "SOLICITUD NO PROCESADA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                cumplePoliticas = verificaPoliticas.sPayload.CumpleRequisitos;

                txtCupoPreM.Text = verificaPoliticas.sPayload.MontoAsignado.ToString();

                #endregion

                if (cumple)
                {
                    if (cumplePoliticas)
                    {
                        #region  CREACION DE SOLICITUD Y MOSTRAR TARJETA APROBADA
                        //esto se coloca cuando todo este OK

                        txtTAprobarModelo.Text = "1";
                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MOSTRARMODELO", "mostrarAcorMode();", true);
                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);

                        obtenerDatosDrop();

                        BuscarSocioModelo();

                        ModalPopupExtenderTC.Show();

                        #endregion
                    }
                    else
                    {
                        #region -- SOCIO NO CUMPLE CON TODAS LAS POLITICAS 
                        string codigoError = validaReq.sRespuesta.CodigoError;

                        OKMessageBox1.ShowMessage("SOLICITUD DE TARJETA DE CRÉDITO NEGADA, DEBE REALIZAR EL PROCESO DE FORMA MANUAL", "TARJETA NEGADA POR MODELO");

                        /* if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]).GuardaSoliNegadas(txtNroSocio.Text,
                                                                                         "1", "NM", "4", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                         "M", "X", out sPVError, out sError)))
                         {
                             OKMessageBox1.ShowMessage("SOLICITUD DE TARJETA DE CRÉDITO NEGADA, DEBE REALIZAR EL PROCESO DE FORMA MANUAL", "TARJETA NEGADA POR MODELO");
                             return;
                         }*/
                        #endregion
                    }
                }
                else
                {
                    #region -- SOCIO NO CUMPLE CON TODAS LOS REQUISITOS 
                    string codigoError = validaReq.sRespuesta.CodigoError;

                    if (codigoError.Equals("10"))
                    {
                        OKMessageBox1.ShowMessage(validaReq.sRespuesta.DescripcionError, "SOLICITUD NO PUEDE REALIZARSE");
                        return;
                    }
                    //NO SE VA POR EL PROCESO MANUAL YA QUE NO CUMPLE CON LOS REQUISITOS NECESARIOS PARA DAR UNA TC

                    OKMessageBox1.ShowMessage("SOLICITUD DE TARJETA DE CRÉDITO NEGADA, DEBE REALIZAR EL PROCESO DE FORMA MANUAL", "TARJETA NEGADA POR MODELO");
                    /*if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]).GuardaSoliNegadas(txtNroSocio.Text,
                                                                                     "1", "NM", "4", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                     "M", "X", out sPVError, out sError)))
                     {
                         OKMessageBox1.ShowMessage("SOLICITUD DE TARJETA DE CRÉDITO NEGADA, DEBE REALIZAR EL PROCESO DE FORMA MANUAL", "TARJETA NEGADA POR MODELO");
                         return;

                     }*/
                    #endregion
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(validaReq.sRespuesta.DescripcionError, "NO SE PUEDE PROCEDER SOLICITUD");
                return;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: VERIFICAR REQUISITOS PARA EL MODELO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: VERIFICAR REQUISITOS PARA EL MODELO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void obtenerDatosDrop()
    {
        try
        {
            string encriptTkn;
            clsRespuestasJSON respuestaSalida = null;

            getTokenUsrApp(out encriptTkn);

            if (encriptTkn == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            string datosSolicitudURL = callApi.getURL("SolicitudTCService.svc/DatosSolicitud");
            string paramDatoSoli = "{\"codigoSocio\":" + "\"" + txtNroSocio.Text + "\"" + "}";

            clsInfoSolicitudTC infoDatosSol = callApi.ConsultMethodPostv2<clsInfoSolicitudTC>(encriptTkn, datosSolicitudURL, paramDatoSoli, txtNroSocio.Text, out respuestaSalida);

            log.Info("Datos para las listas desplegables con el socio: " + txtNroSocio.Text);
            log.Info("Datos para las listas desplegables " + infoDatosSol.sRespuesta.CodigoError + " con el socio: " + txtNroSocio.Text);
            log.Info("Datos para las listas desplegables " + infoDatosSol.sPayload.formasPagos.Count + " con el socio: " + txtNroSocio.Text);
            log.Info("Datos para las listas desplegables " + infoDatosSol.sPayload.Cuentas.Count + " con el socio: " + txtNroSocio.Text);

            if (infoDatosSol.sRespuesta.CodigoError == "0")
            {
                ddlTipoCobroM.DataValueField = "ID";
                ddlTipoCobroM.DataTextField = "DESCRIPCION";

                ddlTipoCobroM.DataSource = infoDatosSol.sPayload.formasPagos;
                ddlTipoCobroM.DataBind();

                ddlTipoPagoM.DataValueField = "ID";
                ddlTipoPagoM.DataTextField = "DESCRIPCION";

                ddlTipoPagoM.DataSource = infoDatosSol.sPayload.tipoPagos;
                ddlTipoPagoM.DataBind();
            }

            string nomPlasticoURL = callApi.getURL("SolicitudTCService.svc/listarNombresPlastico");

            clsNomPlastico nomPlastico = callApi.ConsultMethodPostv2<clsNomPlastico>(encriptTkn, nomPlasticoURL, paramDatoSoli, txtNroSocio.Text, out respuestaSalida);


            if (infoDatosSol.sRespuesta.CodigoError == "0")
            {

                ddlNombrePlasticoM.DataValueField = "ID";
                ddlNombrePlasticoM.DataTextField = "NOMBRE";

                ddlNombrePlasticoM.DataSource = nomPlastico.sPayload;
                ddlNombrePlasticoM.DataBind();

            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: VERIFICAR REQUISITOS PARA EL MODELO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: VERIFICAR REQUISITOS PARA EL MODELO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdIngresosM_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        int rowNum = int.Parse(e.CommandArgument.ToString());
        dtCtas.Tables["dtIngresosTC"].Rows.RemoveAt(rowNum);
        Session["dtCtasEITC"] = dtCtas;
        grdIngresosM.DataSource = dtCtas.Tables["dtIngresosTC"];
        grdIngresosM.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtIngresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresosTC"].Rows[i]["valor"].ToString());
        lblTotalIngresosM.Text = dSuma.ToString();

        lblSaldoNetoM.Text = (Convert.ToDecimal(lblTotalIngresosM.Text) - Convert.ToDecimal(lblTotalGastosM.Text)).ToString();

        try
        {
            lblTotalIngresosGeneralM.Text = (Convert.ToDecimal(lblUtilidadNetaM.Text) + Convert.ToDecimal(lblTotalIngresosM.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneralM.Text = "0";
        }
    }

    protected void grdEgresosM_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        int rowNum = int.Parse(e.CommandArgument.ToString());
        dtCtas.Tables["dtEgresosTC"].Rows.RemoveAt(rowNum);
        Session["dtCtasEITC"] = dtCtas;
        grdEgresosM.DataSource = dtCtas.Tables["dtEgresosTC"];
        grdEgresosM.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtEgresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresosTC"].Rows[i]["valor"].ToString());
        lblTotalGastosM.Text = dSuma.ToString();

        lblSaldoNetoM.Text = (Convert.ToDecimal(lblTotalIngresosM.Text) - Convert.ToDecimal(lblTotalGastosM.Text)).ToString();

        try
        {
            lblTotalIngresosGeneralM.Text = (Convert.ToDecimal(lblUtilidadNetaM.Text) + Convert.ToDecimal(lblTotalIngresosM.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneralM.Text = "0";
        }
    }

    protected void cmdRefrescarInfFinancieraM_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasTC"];
        grdActivosM.DataSource = dtCtas.Tables["dtActivosTC"];
        grdActivosM.DataBind();
        grdPasivosM.DataSource = dtCtas.Tables["dtPasivosTC"];
        grdPasivosM.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtActivosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivosTC"].Rows[i]["valor"].ToString());
        lblTotalActivosM.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtPasivosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivosTC"].Rows[i]["valor"].ToString());
        lblTotalPasivosM.Text = dSuma.ToString();

        lblTotalPatrimonioM.Text = (Convert.ToDecimal(lblTotalActivosM.Text) - Convert.ToDecimal(lblTotalPasivosM.Text)).ToString();

    }

    protected void cmdRefrescarM_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEITC"];
        grdIngresosM.DataSource = dtCtas.Tables["dtIngresosTC"];
        grdIngresosM.DataBind();
        grdEgresosM.DataSource = dtCtas.Tables["dtEgresosTC"];
        grdEgresosM.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtIngresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresosTC"].Rows[i]["valor"].ToString());
        lblTotalIngresosM.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtEgresosTC"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresosTC"].Rows[i]["valor"].ToString());
        lblTotalGastosM.Text = dSuma.ToString();

        lblSaldoNetoM.Text = (Convert.ToDecimal(lblTotalIngresosM.Text) - Convert.ToDecimal(lblTotalGastosM.Text)).ToString();

        try
        {
            lblTotalIngresosGeneralM.Text = (Convert.ToDecimal(lblUtilidadNetaM.Text) + Convert.ToDecimal(lblTotalIngresosM.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneralM.Text = "0";
        }
    }
    private void BuscarSocioModelo()
    {
        int aux = 1;
        List<string> nombrePlastico = new List<string>();
        Session["infoDireccionSocio"] = null;
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosSocioSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    rblSocioVinculadoM.SelectedValue = ds.Tables[0].Rows[0]["es_vinculado"].ToString();
                    txtBINM.Text = ds.Tables[0].Rows[0]["BIN"].ToString();
                    txtNorIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();

                    //--DATOS DIRECCION SOCIO
                    txtLatitudM.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                    txtLongitudM.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                    InfoSocio infoDireccion = new InfoSocio();
                    infoDireccion.lalitud = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                    infoDireccion.longitud = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                    infoDireccion.callePrin = ds.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString();
                    infoDireccion.calleSecu = ds.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString();
                    infoDireccion.numeroCasa = ds.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString();
                    infoDireccion.nombresCompletos = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                    Session.Add("infoDireccionSocio", infoDireccion);

                    grdDetalleCuentasM.DataSource = ds.Tables[1];
                    grdDetalleCuentasM.DataBind();
                    //--DATOS DIRECCION SOCIO

                    //---Cuentas de socio
                    grdDetalleCuentasM.DataSource = ds.Tables[1];
                    grdDetalleCuentasM.DataBind();

                    for (int i = 0; i < grdDetalleCuentasM.Rows.Count; i++)
                    {
                        if (((TextBox)grdDetalleCuentasM.Rows[i].FindControl("txtCodigoProductoM")).Text == "1")
                        {
                            ((RadioButton)grdDetalleCuentasM.Rows[i].FindControl("opSeleccionaM")).Checked = true;
                            break;
                        }
                    }



                    DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                    ViewState["P_NEGOCIO"] = dt1;
                    SetInitialRow();

                    /*char[] delimiterChars = { ' ' };
                    string[] words = txtNombreSocio.Text.Split(delimiterChars);*/


                    //--DATOS FLUJO DE CAJA
                    DataTable dtIngresos = null, dtEgresos = null;
                    DataSet dtCtas = null;
                    dtIngresos = CrearTablaTemporalIngresosEgresos();
                    dtEgresos = CrearTablaTemporalIngresosEgresos();
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        if (ds.Tables[2].Rows[i]["codigo"].ToString() != "4.02")
                            dtIngresos.Rows.Add(ds.Tables[2].Rows[i]["codigo"].ToString(), ds.Tables[2].Rows[i]["descripcion"].ToString(), ds.Tables[2].Rows[i]["valor"].ToString(), ds.Tables[2].Rows[i]["observacion"].ToString());
                    }

                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        dtEgresos.Rows.Add(ds.Tables[3].Rows[i]["codigo"].ToString(), ds.Tables[3].Rows[i]["descripcion"].ToString(), ds.Tables[3].Rows[i]["valor"].ToString(), ds.Tables[3].Rows[i]["observacion"].ToString());
                    }

                    dtCtas = new DataSet();
                    dtCtas.Tables.Add(dtIngresos);
                    dtCtas.Tables[0].TableName = "dtIngresosTC";
                    dtCtas.Tables.Add(dtEgresos);
                    dtCtas.Tables[1].TableName = "dtEgresosTC";
                    Session["dtCtasEITC"] = dtCtas;

                    grdIngresosM.DataSource = dtCtas.Tables[0];
                    grdIngresosM.DataBind();
                    grdEgresosM.DataSource = dtCtas.Tables[1];
                    grdEgresosM.DataBind();


                    cmdRefrescarM_Click(null, null);

                    DataTable dtActivos = null, dtPasivos = null;
                    dtActivos = CrearTablaTemporalIngresosEgresos();
                    dtPasivos = CrearTablaTemporalIngresosEgresos();
                    for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                    {
                        dtActivos.Rows.Add(ds.Tables[4].Rows[i]["cue_codigo"].ToString(), ds.Tables[4].Rows[i]["descripcion"].ToString(), ds.Tables[4].Rows[i]["valor"].ToString(), ds.Tables[4].Rows[i]["observacion"].ToString());
                    }

                    for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                    {
                        dtPasivos.Rows.Add(ds.Tables[5].Rows[i]["cue_codigo"].ToString(), ds.Tables[5].Rows[i]["descripcion"].ToString(), ds.Tables[5].Rows[i]["valor"].ToString(), ds.Tables[5].Rows[i]["observacion"].ToString());
                    }



                    dtCtas = new DataSet();
                    dtCtas.Tables.Add(dtActivos);
                    dtCtas.Tables[0].TableName = "dtActivosTC";
                    dtCtas.Tables.Add(dtPasivos);
                    dtCtas.Tables[1].TableName = "dtPasivosTC";
                    Session["dtCtasTC"] = dtCtas;

                    grdActivosM.DataSource = dtCtas.Tables[0];
                    grdActivosM.DataBind();
                    grdPasivosM.DataSource = dtCtas.Tables[1];
                    grdPasivosM.DataBind();
                    cmdRefrescarInfFinancieraM_Click(null, null);

                    //--Para el usuario de Brigitte Espinoza Ejecutivo de Servicios Electrónicos y Agencias de Cuenca, se muestra todas las opciones




                    bool flagAllOptions = false;
                    mostrarLugaresEntrega(out flagAllOptions);
                    if (((objUsario)Session["usuarios"]).SCodigoUser == "866" || flagAllOptions)
                    {
                        grdLugarEntregaM.DataSource = ds.Tables[6];
                        grdLugarEntregaM.DataBind();
                    }
                    else
                    {
                        //--Para el resto de Usuarios solo se muestra AGENCIA como lugar de Entrega
                        int[] indexRemoveArray = new int[2];
                        for (int i = 0; i < ds.Tables[6].Rows.Count; i++)
                        {
                            if (ds.Tables[6].Rows[i]["lugar_entrega"].ToString() == "DOMICILIO" || ds.Tables[6].Rows[i]["lugar_entrega"].ToString() == "TRABAJO")
                            {
                                indexRemoveArray[i] = i;
                            }
                        }

                        foreach (int index in indexRemoveArray)
                        {
                            ds.Tables[6].Rows[index].Delete();
                        }

                        grdLugarEntregaM.DataSource = ds.Tables[6];
                        grdLugarEntregaM.DataBind();
                    }

                    for (int i = 0; i < grdLugarEntregaM.Rows.Count; i++)
                    {
                        if (((objUsario)Session["usuarios"]).SCodigoUser == "866")
                        {
                            if (((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text == "TRABAJO")
                            {
                                grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.Yellow;

                                ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue = ((objUsario)Session["usuarios"]).SNomAge;

                                lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text;
                                lblDireccionM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblDireccionMGRDLUGENT")).Text;
                            }
                        }
                        else
                        {
                            if (((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text == "AGENCIA")
                            {
                                grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.Yellow;

                                ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue = ((objUsario)Session["usuarios"]).SNomAge;

                                lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text;
                                lblDireccionM.Text = ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue;
                                lblNomAgenciaM.Text = ((objUsario)Session["usuarios"]).SNomAge;
                            }
                        }
                    }


                    btnGuardar.Enabled = true;

                    txtCodigoSocioAux.Text = txtNroSocio.Text;



                    /* if (ds.Tables[0].Rows[0]["mensaje_informativo"].ToString().Length != 0)
                     {
                         OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0]["mensaje_informativo"].ToString());
                     }*/
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO MODELO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO MODELO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS SOCIO MODELO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS SOCIO MODELO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    public void listarCuentasModelo()
    {
        try
        {
            Session["infoDireccionSocio"] = null;
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosSocioModelo(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, out sError);

            if (sError.Length == 0)
            {

                rblSocioVinculadoM.SelectedValue = ds.Tables[0].Rows[0]["es_vinculado"].ToString();
                txtBINM.Text = ds.Tables[0].Rows[0]["BIN"].ToString();

                //--DATOS DIRECCION SOCIO
                txtLatitudM.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                txtLongitudM.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                InfoSocio infoDireccion = new InfoSocio();
                infoDireccion.lalitud = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                infoDireccion.longitud = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                infoDireccion.callePrin = ds.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString();
                infoDireccion.calleSecu = ds.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString();
                infoDireccion.numeroCasa = ds.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString();
                infoDireccion.nombresCompletos = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                Session.Add("infoDireccionSocio", infoDireccion);

                grdDetalleCuentasM.DataSource = ds.Tables[1];
                grdDetalleCuentasM.DataBind();

                for (int i = 0; i < grdDetalleCuentasM.Rows.Count; i++)
                {
                    if (((TextBox)grdDetalleCuentasM.Rows[i].FindControl("txtCodigoProductoM")).Text == "1")
                    {
                        ((RadioButton)grdDetalleCuentasM.Rows[i].FindControl("opSeleccionaM")).Checked = true;
                        break;
                    }
                }

                //for (int i = 0; i < grdDetalleCuentasM.Rows.Count; i++)
                //{
                //    ((CheckBox)grdDetalleCuentasM.Rows[i].FindControl("chkCalculaSaldoM")).Checked = true;
                //}




                //--Para el usuario de Brigitte Espinoza Ejecutivo de Servicios Electrónicos y Agencias de Cuenca, se muestra todas las opciones
                /*
                bool flagAllOptions = false;
                    mostrarLugaresEntrega(out flagAllOptions);
                if (((objUsario)Session["usuarios"]).SCodigoUser == "866" || flagAllOptions)
                {
                    grdLugarEntregaM.DataSource = ds.Tables[2];
                    grdLugarEntregaM.DataBind();
                }
                else
                {
                    //--Para el resto de Usuarios solo se muestra AGENCIA como lugar de Entrega
                    int[] indexRemoveArray = new int[2];
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        if (ds.Tables[2].Rows[i]["lugar_entrega"].ToString() == "DOMICILIO" || ds.Tables[2].Rows[i]["lugar_entrega"].ToString() == "TRABAJO")
                        {
                            indexRemoveArray[i] = i;
                        }
                    }

                    foreach (int index in indexRemoveArray)
                    {
                        ds.Tables[2].Rows[index].Delete();
                    }

                    grdLugarEntregaM.DataSource = ds.Tables[2];
                    grdLugarEntregaM.DataBind();
                }

                for (int i = 0; i < grdLugarEntregaM.Rows.Count; i++)
                {
                    if (((objUsario)Session["usuarios"]).SCodigoUser == "866")
                    {
                        if (((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text == "TRABAJO")
                        {
                            grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.Yellow;

                            ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue = ((objUsario)Session["usuarios"]).SNomAge;

                            lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text;
                            lblDireccionM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblDireccionMGRDLUGENT")).Text;
                        }
                    }
                    else
                    {
                        if (((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text == "AGENCIA") 
                        {
                            grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.Yellow;

                            ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue = ((objUsario)Session["usuarios"]).SNomAge;

                            lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text;
                            lblDireccionM.Text = ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue;
                            lblNomAgenciaM.Text = ((objUsario)Session["usuarios"]).SNomAge;
                        }
                    }
                }
                */

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO MODELO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS SOCIO MODELO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    public void getTokenUsrApp(out string encriptToken)
    {
        string usuario = System.Configuration.ConfigurationManager.AppSettings["usrAppApiCrea"];
        string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];

        encriptToken = callApi.getTokenUsrApplication(usuario, rol);
    }

    #region LUGAR DE ENTREGA - CARGA SUCURSALES
    protected void grdLugarEntregaM_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblLugarEntregaMGRDLUGENT")).Text == "AGENCIA")
            {
                if (((objUsario)Session["usuarios"]).SCodigoUser == "866")
                    ((DropDownList)e.Row.FindControl("ddlDireccionSucursalM")).Enabled = true;
                else
                    ((DropDownList)e.Row.FindControl("ddlDireccionSucursalM")).Enabled = false;

                ((DropDownList)e.Row.FindControl("ddlDireccionSucursalM")).Visible = true;
                ((Label)e.Row.FindControl("lblDireccionMGRDLUGENT")).Visible = false;

                DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDireccionSucursalM");
                        DropDownList1.DataSource = dt.Tables[0];
                        DropDownList1.DataTextField = "descripcion";
                        DropDownList1.DataValueField = "descripcion";
                        //DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCriterioAutorizacion")).Text;
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA AUTORIZA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA AUTORIZA");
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
                ((DropDownList)e.Row.FindControl("ddlDireccionSucursalM")).Visible = false;
                ((Label)e.Row.FindControl("lblDireccionMGRDLUGENT")).Visible = true;
            }
        }
    }
    protected void ddlDireccionSucursalM_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdLugarEntregaM.Rows.Count; i++)
            {
                if (((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text == "AGENCIA")
                {
                    lblDireccionM.Text = ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR SUCURSAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR SUCURSAL");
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
    protected void grdLugarEntregaM_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdLugarEntregaM.Rows.Count; i++)
                    grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdLugarEntregaM.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[rowNum].FindControl("lblLugarEntregaMGRDLUGENT")).Text;

                if (lblLugarEntregaM.Text != "AGENCIA")
                    lblDireccionM.Text = ((Label)grdLugarEntregaM.Rows[rowNum].FindControl("lblDireccionMGRDLUGENT")).Text;
                else
                    lblDireccionM.Text = ((DropDownList)grdLugarEntregaM.Rows[rowNum].FindControl("ddlDireccionSucursalM")).SelectedItem.ToString();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR LUGAR ENTREGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR LUGAR ENTREGA");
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
    protected void guardaSolicitudModelo(string enviaBandejaAnalista = "N")
    {
        try
        {

            string Respuestas, encripUsr, encriptClave, encriptTkn, cuenNumeroCuenta = "", codigoLugar = "", codigoSucursal, direccionEntrega;
            objGeneral objGen = (objGeneral)Session["servidor"];
            clsRespuestasJSON respuestaSalida = null;

            objUsario objSessionUsuario = (objUsario)Session["usuarios"];
            string sDispositivo = objSessionUsuario.SNombreMaquina;

            string sIP = objSessionUsuario.SIP;

            if (chkSelecSeguro.Checked != true)
            {
                OKMessageBox1.ShowMessage("Tiene que aceptar el seguro de desgravamen.");
                return;
            }

            if (txtcupoSoliM.Text == "")
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar cupo solicitado.");
                return;
            }

            getTokenUsrApp(out encriptTkn);

            if (encriptTkn == null)
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            string primerPasoURL = callApi.getURL("SolicitudTCService.svc/consultarDireccionSocio");

            string parametros = "{\"codigoSocio\":" + "\"" + txtNroSocio.Text + "\"" +
                                ",\"tipoDireccion\":" + "\"01\"" + "}";

            clsDireccionSocio direccionSocio = callApi.ConsultMethodPostv2<clsDireccionSocio>(encriptTkn, primerPasoURL, parametros, txtNroSocio.Text, out respuestaSalida);


            for (int i = 0; i < grdDetalleCuentasM.Rows.Count; i++)
            {
                if (((RadioButton)grdDetalleCuentasM.Rows[i].FindControl("opSeleccionaM")).Checked)
                {
                    cuenNumeroCuenta = ((Label)grdDetalleCuentasM.Rows[i].FindControl("lblCUEN_NUMERO_CUENTAM")).Text;
                    break;
                }
            }


            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT '1' as CODIGO_AGENCIA, " +
                "        (select ag.codigo_agencia from table(VIMACOOP.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) as codigo_sucursal," +
                "        (select pd.codigo_pais || pd.codigo_provincia || pd.codigo_ciudad || pd.codigo_parroquia" +
                "        from VIMACOOP.pers_direcciones pd where pd.codigo_persona = p.codigo_persona" +
                "        and pd.numero_registro = (select max(numero_registro)from VIMACOOP.pers_direcciones" +
                "                                    where codigo_persona = p.codigo_persona )) as mcli_lugar_dir" +
                " FROM VIMACOOP.pers_personas p WHERE p.codigo_persona " + txtNroSocio.Text, out sError));
            //    string email = Convert.ToString(ds.Tables[0].Rows[0][0]);

            if (lblLugarEntregaM.Text.Equals("DOMICILIO"))
            {
                codigoLugar = Convert.ToString(ds.Tables[0].Rows[0]["MCLI_LUGAR_DIR"].ToString());
                direccionEntrega = "01";
            }
            else
            {
                if (lblLugarEntregaM.Text.Equals("AGENCIA"))
                {
                    //((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue
                    //lblDireccionM
                    DataSet Sucursalds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT CODIGO_SUCURSAL from sifv_sucursales su WHERE su.DESCRIPCION = '" + lblDireccionM.Text + "'", out sError));
                    string sucursal = Convert.ToString(Sucursalds.Tables[0].Rows[0][0]);


                    codigoLugar = sucursal;
                    direccionEntrega = "0";
                }
                else
                {
                    codigoLugar = "0";
                    direccionEntrega = "02";
                }
            }

            codigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;

            string generarURL = callApi.getURL("SolicitudTCService.svc/generaSolicitudTC");

            /*   DatosCrearTCJSON sParametrosJSON = new DatosCrearTCJSON
               {
                   codigoSocio = txtNroSocio.Text,
                   cedulaSocio = txtNorIdentificacion.Text,
                   codigoSucursal = codigoSucursal,
                   tipoPago = ddlTipoCobroM.SelectedValue.ToString(),
                   formaPago = ddlTipoPagoM.SelectedValue.ToString(),
                   direccionEntrega = direccionEntrega,
                   nombrePlastico = ddlNombrePlasticoM.SelectedItem.ToString(),
                   cupoAsignado = int.Parse(txtcupoSoliM.Text),
                   ctaAhorroSocio = cuenNumeroCuenta,
                   nombreDispositivo = sDispositivo,
                   codigoLugar = codigoLugar, //DOMICILIO: MCLI_LUGAR_DIR. AGENCIA: CODGIO_SUCURSAL. TRABAJO: "0"
                   callePrin = direccionSocio.sPayload.sCallePrincipal.Trim(),
                   numeroCasa = direccionSocio.sPayload.sNumeracion.Trim(),
                   calleSec = direccionSocio.sPayload.sCalleSecundaria.Trim(),
                   referencia = direccionSocio.sPayload.sReferencia.Trim(),
                   tipoLugarEntrega = lblLugarEntrega.Text, //Indica si es DOMICILIO, TRABAJO o AGENCIA
                   email = txtMailM.Text,
                   canal = "4",
                   tipoSolicitud = "M",
                   estadoSolicitud = "R",
                   ipOrigen = ((objUsario)Session["usuarios"]).SIP,
                   imei = "",
                   sistemaoperativo = "FINANCIERO",
                   codigoUsuario = ((objUsario)Session["usuarios"]).SCodigoUser
               };*/

            string paramSolicitud = "{\"codigoSocio\":" + "\"" + txtNroSocio.Text + "\"" +
                            ",\"cedulaSocio\":" + "\"" + txtNorIdentificacion.Text + "\"" +
                            ",\"codigoSucursal\":" + "\"" + codigoSucursal + "\"" +
                            ",\"tipoPago\":" + "\"" + ddlTipoPagoM.SelectedValue.ToString() + "\"" +
                            ",\"formaPago\":" + "\"" + ddlTipoCobroM.SelectedValue.ToString() + "\"" +
                            ",\"direccionEntrega\":" + "\"" + direccionEntrega + "\"" +
                            ",\"nombrePlastico\":" + "\"" + ddlNombrePlasticoM.SelectedItem.ToString() + "\"" +
                            ",\"cupoAsignado\":" + "\"" + txtcupoSoliM.Text + "\"" +
                            ",\"ctaAhorroSocio\":" + "\"" + cuenNumeroCuenta + "\"" +
                            ",\"nombreDispositivo\":" + "\"" + sDispositivo + "\"" +
                            ",\"codigoLugar\":" + "\"" + codigoLugar + "\"" +
                            ",\"callePrin\":" + "\"" + direccionSocio.sPayload.sCallePrincipal.Trim() + "\"" +
                            ",\"numeroCasa\":" + "\"" + direccionSocio.sPayload.sNumeracion.Trim() + "\"" +
                            ",\"calleSec\":" + "\"" + direccionSocio.sPayload.sCalleSecundaria.Trim() + "\"" +
                            ",\"referencia\":" + "\"" + direccionSocio.sPayload.sReferencia.Trim() + "\"" +
                            ",\"tipoLugarEntrega\":" + "\"" + lblLugarEntregaM.Text + "\"" +
                            ",\"estadoSolicitud\":" + "\"R\"" +
                            ",\"email\":" + "\"" + txtMailM.Text + "\"" +
                            ",\"canal\":" + "\"4\"" +
                            ",\"tipoSolicitud\":" + "\"M\"" +
                             ",\"ipOrigen\":" + "\"" + sIP + "\"" +
                             ",\"codigoUsuario\":" + "\"" + ((objUsario)Session["usuarios"]).SCodigoUser + "\"" +
                              ",\"imei\":" + "\"\"" +
                            ",\"sistemaoperativo\":" + "\"VENTANILLA\"" + "}";
            //  var sJsonParametros = new JavaScriptSerializer().Serialize(sParametrosJSON);

            clsRespCreacionTCSocio respuestaSolicitud = callApi.ConsultMethodPostv2<clsRespCreacionTCSocio>(encriptTkn, generarURL, paramSolicitud, txtNroSocio.Text, out respuestaSalida);

            if (respuestaSolicitud.sPayload != null)
            {
                if (respuestaSolicitud.sRespuesta.CodigoError == "0")
                {
                    txtNroSolicitud.Text = respuestaSolicitud.sPayload.sNumeroSolicitud;
                    recuperaDatosModelo();
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage(respuestaSolicitud.sRespuesta.DescripcionError, "SOLICITUD TC CREADA EXITOSAMENTE");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "WS: GUARDAR SOLICITUD MODELO", respuestaSolicitud.sRespuesta.DescripcionError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR SOLICITUD TARJETA MODELO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "WS: GUARDAR SOLICITUD MODELO", respuestaSolicitud.sRespuesta.DescripcionError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR SOLICITUD TARJETA MODELO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR SOLICITUD MODELO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR SOLICITUD TARJETA MODELO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnVerSeguro_Click(object sender, EventArgs e)
    {
        string nombreArchivo = "SeguroDesgravameTC";
        string rutaArchivo = "/home/marcaciones-relojes/reporte/modeloTC/";

        IframeDOCU.Attributes["src"] = "../Documentologia/CompartirDocumento.aspx?ARCHIVO=" + nombreArchivo + "&RUTA=" + rutaArchivo + "&GUARDAR=NO"
                                            + "&CODIGOSOCIO=" + txtNroSocio.Text + "&USARBASE=NO" + "&COMPARTIR=SI" + "&CODIGODOC=notificacion_segurosdesgravamen2" + "&CEDULA=\"\"";
        ModalPopupExtender_DOCU.Show();
    }
    protected void btnValidaCupoM_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        decimal preaprobado = Convert.ToDecimal(txtCupoPreM.Text.ToString());
        decimal solicitado = Convert.ToDecimal(txtcupoSoliM.Text.ToString());

        validaCupo(txtcupoSoliM.Text, 500, 15000, out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            txtcupoSoliM.Text = "00";
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
        }

        if (solicitado > preaprobado)
        {
            OKMessageBox1.ShowMessage("El valor solicitado no puede ser mayor al preaprobado por el modelo", "ADVERTENCIA");
        }
    }
    private byte[] getObtienePdfDigitalizacion(string cedula)
    {
        Byte[] byteArray = null;
        clsCallApiCrea callApi = new clsCallApiCrea();
        clsRespuestasMicroJSON respuestaSalida = null;

        string sMensajeError, sEtiqueta;

        try
        {
            //cedula = "0100744150";
            string parametros = "{\"header\":" +
                                    "{\"NOMBRE_REPORTE\":" + "\"reporteEquifaxTC\"" +
                                     ",\"NOMBRE_PDF\":" + "\"reporteEquifaxTC\"" +
                                     ",\"DIRECTORIO_REPORTE\":" + "\"/home/marcaciones-relojes/reporte/modeloTC/\"" +
                                     ",\"GUARDAR_PDF\":" + "\"NO\"" +
                                     ",\"DIRECTORIO_GUARDAR_PDF\":" + "\"/home/marcaciones-relojes/reporte/modeloTC/\"" +
                                     ",\"RETORNAR_BASE64\":" + "\"SI\"" +
                                      ",\"USAR_BASE\":" + "\"SI\"" +
                                    "}," +
                                  "\"body\":" +
                                       "{\"IDENTIFICACION\":" + cedula + "}" +
                               "}";

            string extremeUrl = callApi.getURLMicroServicios("pdfgeneration/generation");

            clsRespuestasMicroJSON movimiento = callApi.ConsultMethodPostMicro(extremeUrl, parametros, out respuestaSalida);

            string valor = movimiento.data.PDF_BASE64;
            byteArray = System.Convert.FromBase64String(valor);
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

            sEtiqueta = "Exception : CONSUMIR REPORTE DE TC PREAPROBADAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

        }
        return byteArray;
    }
    private void recuperaDatosModelo()
    {
        int aux = 1;
        List<string> nombrePlastico = new List<string>();
        Session["infoDireccionSocio"] = null;
        btnEnvBanAnalista.Enabled = false;
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            pnlImpresiones.Enabled = true;
            btnGuardar.Visible = true;
            txtNroSocio.Text = txtCodigoSocioAux.Text;
            btnImpresionSolicitud.Enabled = false;

            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, txtNroSolicitud.Text, out sError);
            if (sError.Length == 0)
            {
                obtenerDatosDrop();
                if (ddlTipoPagoM.Items.Count == 0 || ddlNombrePlasticoM.Items.Count == 0)
                    obtenerDatosDrop();

                log.Info("El tipo de pago es: " + ds.Tables[0].Rows[0]["ESTADO_CRED"].ToString() + "codigoSocio " + txtNroSocio.Text);

                DataSet cel = ((new clsInformacion(objGen)).CargarDatosSql("select NUMERO_TELEFONO_1 from COOPCREA.TC_SOLICITUD ts WHERE ts.CODIGO_SOCIO = " + txtNroSocio.Text + " AND rownum = 1", out sError));
                string celular = Convert.ToString(cel.Tables[0].Rows[0][0]);

                txtNorIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                txtMailM.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                txtcelularM.Text = celular;
                rblSocioVinculadoM.SelectedValue = ds.Tables[0].Rows[0]["VINCULADO"].ToString();
                cmbEstado.SelectedValue = ds.Tables[0].Rows[0]["ESTADO_CRED"].ToString();
                txtFecha.Text = ds.Tables[0].Rows[0]["FECHA_SOLICITUD"].ToString();
                txtBINM.Text = ds.Tables[0].Rows[0]["BIN"].ToString();
                txtcupoSoliM.Text = ds.Tables[0].Rows[0]["CUPO_SOLICITADO"].ToString();
                txtCupoPreM.Text = ds.Tables[0].Rows[0]["CUPO_APROBADO"].ToString();
                ddlTipoPagoM.SelectedValue = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                ddlTipoCobroM.SelectedValue = ds.Tables[0].Rows[0]["TIPO_COBRO"].ToString();
                txtNombreCanal.Text = ds.Tables[0].Rows[0]["CANAL"].ToString();
                txtLatitudM.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                txtLongitudM.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                lblCodigoUsuarioEjecutivo.Text = ds.Tables[0].Rows[0]["CODIGO_USUARIO_EJECUTIVO"].ToString();
                lblTipoTransaccion.Text = "MODELO";

                InfoSocio infoDireccion = new InfoSocio();
                infoDireccion.lalitud = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                infoDireccion.longitud = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                infoDireccion.callePrin = ds.Tables[0].Rows[0]["MCLI_CALLE_PRIN"].ToString();
                infoDireccion.calleSecu = ds.Tables[0].Rows[0]["MCLI_CALLE_SECU"].ToString();
                infoDireccion.numeroCasa = ds.Tables[0].Rows[0]["MCLI_NUMEROCASA"].ToString();
                infoDireccion.nombresCompletos = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                Session.Add("infoDireccionSocio", infoDireccion);

                DataSet dat = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosSocioSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, out sError);
                if (sError.Length == 0)
                {
                    //---Cuentas de socio
                    grdDetalleCuentasM.DataSource = dat.Tables[1];
                    grdDetalleCuentasM.DataBind();
                    //---

                    //--Direccion
                    bool flagAllOptions = false;
                    mostrarLugaresEntrega(out flagAllOptions);
                    if (((objUsario)Session["usuarios"]).SCodigoUser == "866" || flagAllOptions)
                    {
                        grdLugarEntregaM.DataSource = dat.Tables[6];
                        grdLugarEntregaM.DataBind();

                        for (int i = 0; i < grdLugarEntregaM.Rows.Count; i++)
                        {
                            for (int j = 0; j < ds.Tables[6].Rows.Count; j++)
                            {
                                if (ds.Tables[6].Rows[j]["LUGAR_ENTREGA"].ToString() == ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text)
                                {
                                    grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.Yellow;
                                    lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text;
                                    lblDireccionM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblDireccionMGRDLUGENT")).Text;

                                    if (lblLugarEntregaM.Text == "AGENCIA")
                                    {
                                        ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue = ds.Tables[6].Rows[0]["DIRECCION"].ToString();
                                        lblNomAgenciaM.Text = ds.Tables[6].Rows[j]["DIRECCION"].ToString();
                                    }
                                    break;
                                }
                            }
                        }
                        //log.Info("|LUGAR_ENTREGA: " + lblLugarEntrega.Text + "|DIRECCION: " + lblDireccion.Text + "|NOMBRE_AGENCIA: " + lblNomAgencia.Text);
                    }
                    else //--Otros Usuarios, solo se muestra la direccion de entrega de acuerado al seleccionado por el Ejecutivo
                    {
                        grdLugarEntregaM.DataSource = dat.Tables[6];
                        grdLugarEntregaM.DataBind();
                        for (int i = 0; i < grdLugarEntregaM.Rows.Count; i++)
                        {
                            for (int j = 0; j < ds.Tables[6].Rows.Count; j++)
                            {
                                if (ds.Tables[6].Rows[j]["LUGAR_ENTREGA"].ToString() == ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text)
                                {
                                    grdLugarEntregaM.Rows[i].BackColor = System.Drawing.Color.Yellow;
                                    lblLugarEntregaM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblLugarEntregaMGRDLUGENT")).Text;
                                    lblDireccionM.Text = ((Label)grdLugarEntregaM.Rows[i].FindControl("lblDireccionMGRDLUGENT")).Text;

                                    if (lblLugarEntregaM.Text == "AGENCIA")
                                    {
                                        ((DropDownList)grdLugarEntregaM.Rows[i].FindControl("ddlDireccionSucursalM")).SelectedValue = ds.Tables[6].Rows[0]["DIRECCION"].ToString();
                                        lblNomAgenciaM.Text = ds.Tables[6].Rows[j]["DIRECCION"].ToString();
                                    }
                                    break;
                                }
                                else
                                {
                                    dat.Tables[6].Rows[i].Delete();
                                }
                            }
                        }

                        grdLugarEntregaM.DataBind();
                        if (lblLugarEntregaM.Text == "AGENCIA")
                        {
                            ((DropDownList)grdLugarEntregaM.Rows[0].FindControl("ddlDireccionSucursalM")).SelectedValue = ds.Tables[6].Rows[0]["DIRECCION"].ToString();
                        }
                        //log.Info("|LUGAR_ENTREGA: " + lblLugarEntrega.Text + "|DIRECCION: " + lblDireccion.Text + "|NOMBRE_AGENCIA: " + lblNomAgencia.Text);
                        grdLugarEntregaM.Rows[0].BackColor = System.Drawing.Color.Yellow;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR: DATOS CUENTAS");
                    return;
                }

                for (int i = 0; i < grdDetalleCuentasM.Rows.Count; i++)
                {
                    if (ds.Tables[1].Rows[0]["CUEN_NUMERO_CUENTA"].ToString() == ((Label)grdDetalleCuentasM.Rows[i].FindControl("lblCUEN_NUMERO_CUENTAM")).Text)
                    {
                        grdDetalleCuentasM.Rows[i].BackColor = System.Drawing.Color.Yellow;
                        ((RadioButton)grdDetalleCuentasM.Rows[i].FindControl("opSeleccionaM")).Checked = true;
                        break;
                    }
                }

                try
                {
                    ddlNombrePlasticoM.SelectedValue = ds.Tables[0].Rows[0]["NOMBRE_PLASTICO"].ToString();
                }
                catch (Exception ex)
                { }

                //--DATOS FLUJO DE CAJA
                DataTable dtIngresos = null, dtEgresos = null;
                DataSet dtCtas = null;
                dtIngresos = CrearTablaTemporalIngresosEgresos();
                dtEgresos = CrearTablaTemporalIngresosEgresos();
                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    dtIngresos.Rows.Add(ds.Tables[2].Rows[i]["codigo"].ToString(), ds.Tables[2].Rows[i]["descripcion"].ToString(), ds.Tables[2].Rows[i]["valor"].ToString(), ds.Tables[2].Rows[i]["observacion"].ToString());
                }

                for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                {
                    dtEgresos.Rows.Add(ds.Tables[3].Rows[i]["codigo"].ToString(), ds.Tables[3].Rows[i]["descripcion"].ToString(), ds.Tables[3].Rows[i]["valor"].ToString(), ds.Tables[3].Rows[i]["observacion"].ToString());
                }

                dtCtas = new DataSet();
                dtCtas.Tables.Add(dtIngresos);
                dtCtas.Tables[0].TableName = "dtIngresosTC";
                dtCtas.Tables.Add(dtEgresos);
                dtCtas.Tables[1].TableName = "dtEgresosTC";
                Session["dtCtasEITC"] = dtCtas;

                grdIngresosM.DataSource = dtCtas.Tables[0];
                grdIngresosM.DataBind();
                grdEgresosM.DataSource = dtCtas.Tables[1];
                grdEgresosM.DataBind();

                cmdRefrescarM_Click(null, null);

                DataTable dtActivos = null, dtPasivos = null;
                dtActivos = CrearTablaTemporalIngresosEgresos();
                dtPasivos = CrearTablaTemporalIngresosEgresos();
                for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                {
                    dtActivos.Rows.Add(ds.Tables[4].Rows[i]["cue_codigo"].ToString(), ds.Tables[4].Rows[i]["descripcion"].ToString(), ds.Tables[4].Rows[i]["valor"].ToString(), ds.Tables[4].Rows[i]["observacion"].ToString());
                }

                for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                {
                    dtPasivos.Rows.Add(ds.Tables[5].Rows[i]["cue_codigo"].ToString(), ds.Tables[5].Rows[i]["descripcion"].ToString(), ds.Tables[5].Rows[i]["valor"].ToString(), ds.Tables[5].Rows[i]["observacion"].ToString());
                }


                dtCtas = new DataSet();
                dtCtas.Tables.Add(dtActivos);
                dtCtas.Tables[0].TableName = "dtActivosTC";
                dtCtas.Tables.Add(dtPasivos);
                dtCtas.Tables[1].TableName = "dtPasivosTC";
                Session["dtCtasTC"] = dtCtas;

                grdActivosM.DataSource = dtCtas.Tables[0];
                grdActivosM.DataBind();
                grdPasivosM.DataSource = dtCtas.Tables[1];
                grdPasivosM.DataBind();
                cmdRefrescarInfFinancieraM_Click(null, null);

                btnGuardar.Enabled = false;
                btnDigitalizacion.Enabled = true;

                //pnlImpresiones.Enabled = true;

                //if (cmbEstado.SelectedValue == "E")//cmbEstado.SelectedValue == "A" || 
                //{
                //    btnImpContrato.Enabled = true;
                //    btnGuardar.Enabled = false;
                //}
                //else
                //{
                //    btnImpContrato.Enabled = false;
                //}

                if (cmbEstado.SelectedValue == "D")
                {
                    OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0]["observaciones_solicitud"].ToString(), "MENSAJE DEVOLUCIÓN");

                    //Boton Enviar Bandeja Analista de TC
                    if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN" || ((objUsario)Session["usuarios"]).SCodigoUser == "866")
                    {
                        btnEnvBanAnalista.Enabled = true;
                    }
                    else
                    {
                        btnEnvBanAnalista.Enabled = false;
                    }
                    //return;
                }

                if (cmbEstado.SelectedValue == "N")
                {
                    btnGuardar.Visible = false;
                    pnlImpresiones.Enabled = false;
                }

                //if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT" || ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN")
                //{
                //    if (((objUsario)Session["usuarios"]).SCodigoUser == "585")
                //        btnGuardar.Enabled = true;
                //    else
                //        btnGuardar.Enabled = false;
                //}

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACTIVA PASOS", "activaPasos('" + cmbEstado.SelectedValue + " E');", true);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO RECUPERAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO RECUPERAR");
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
            //OKMessageBox1.ShowMessage("" + ex);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: RECUPERAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: RECUPERAR DATOS");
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


public class HeaderFooterContrato : PdfPageEventHelper
{

    r2d2 r = new r2d2();

    // This is the contentbyte object of the writer
    PdfContentByte cb;

    // we will put the final number of pages in a template
    PdfTemplate headerTemplate, footerTemplate;

    // this is the BaseFont we are going to use for the header / footer
    BaseFont bf = null;

    //BaseFont bfNumber = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

    // This keeps track of the creation time
    DateTime PrintTime = DateTime.Now;


    #region Fields
    private string _header;
    #endregion

    #region Properties
    public string Header
    {
        get { return _header; }
        set { _header = value; }
    }
    #endregion


    public override void OnOpenDocument(PdfWriter writer, Document document)
    {
        try
        {
            PrintTime = DateTime.Now;
            bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            cb = writer.DirectContent;
            headerTemplate = cb.CreateTemplate(100, 100);
            footerTemplate = cb.CreateTemplate(50, 50);
        }
        catch (DocumentException de)
        {
            //handle exception here
        }
        catch (System.IO.IOException ioe)
        {
            //handle exception here
        }
    }

    public override void OnEndPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
    {
        base.OnEndPage(writer, document);

        iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

        iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);

        PdfPTable tablaCabecera = new PdfPTable(1); //2
        tablaCabecera.WidthPercentage = 100;
        tablaCabecera.TotalWidth = document.PageSize.Width;
        tablaCabecera.HorizontalAlignment = 0;


        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\cabeceraContrato.png");
        imagen.BorderWidth = 0;
        imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
        imagen.UseVariableBorders = true;
        imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        float percentage = 0.0f;
        percentage = 100 / imagen.Width;
        // imagen.ScalePercent(percentage * 100);

        // A gregar tabla para titulo
        /*
            PdfPTable tTitIni = new PdfPTable(1);
            tTitIni.WidthPercentage = 100;
            tTitIni.TotalWidth = document.PageSize.Width - 90;
            tTitIni.HorizontalAlignment = 0;
            float[] widthstTitIni = new float[] { .5f };
            tTitIni.SetWidths(widthstTitIni);

            PdfPCell celd = new PdfPCell(new Phrase("FORMATO ENTREGA DE PLÁSTICO\n\n", baseFontBig));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitIni.AddCell(celd);
        
            PdfPCell celdaImg1 = new PdfPCell((tTitIni));
            celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaImg1.UseVariableBorders = true;
            celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.PaddingTop = 0f;
            celdaImg1.PaddingBottom = 0f;
            celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tablaCabecera.AddCell(celdaImg1);
        */

        PdfPCell celdaImg = new PdfPCell((imagen));
        celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
        celdaImg.UseVariableBorders = true;
        celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImg.PaddingTop = 0f;
        // celdaImg.PaddingBottom = 0f;
        celdaImg.PaddingLeft = 0f;
        celdaImg.PaddingRight = 0f;
        celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaCabecera.AddCell(celdaImg);

        //String text = "Pagina " + writer.PageNumber + " de ";
        // String text = " " + writer.PageNumber + " ";
        /*  
          //Add paging to header
          {
              cb.BeginText();
              cb.SetFontAndSize(bf, 12);
              cb.SetTextMatrix(document.PageSize.GetRight(200), document.PageSize.GetTop(45));
              cb.ShowText(text);
              cb.EndText();
              float len = bf.GetWidthPoint(text, 12);
              //Adds "12" in Page 1 of 12
              cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len, document.PageSize.GetTop(45));
          }*/
        //Add paging to footer
        /* {
             cb.BeginText();
             cb.SetFontAndSize(bf, 10);
             cb.SetTextMatrix(document.PageSize.GetRight(300), document.PageSize.GetBottom(30));
             cb.ShowText(text);
             cb.EndText();
             float len = bf.GetWidthPoint(text, 10);
             cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(5));
         }*/


        //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
        //first param is start row. -1 indicates there is no end row and all the rows to be included to write
        //Third and fourth param is x and y position to start writing
        tablaCabecera.WriteSelectedRows(0, -1, 0, document.PageSize.Height, writer.DirectContent);


        PdfPTable tablaFooter = new PdfPTable(1); //2
        tablaFooter.WidthPercentage = 100;
        tablaFooter.TotalWidth = document.PageSize.Width;
        tablaFooter.HorizontalAlignment = 0;


        iTextSharp.text.Image imagenFooter = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\pieContrato.png");
        imagenFooter.BorderWidth = 0;
        imagenFooter.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
        imagenFooter.UseVariableBorders = true;
        imagenFooter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

        PdfPCell celdaImgFootter = new PdfPCell((imagenFooter));
        celdaImgFootter.HorizontalAlignment = Element.ALIGN_RIGHT;
        celdaImgFootter.UseVariableBorders = true;
        celdaImgFootter.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        //celdaImgFootter.PaddingTop = 0f;
        celdaImgFootter.PaddingBottom = 0f;
        celdaImgFootter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaFooter.AddCell(celdaImgFootter);

        tablaFooter.WriteSelectedRows(0, -1, 0, document.PageSize.GetBottom(90), writer.DirectContent);
    }

    public override void OnCloseDocument(PdfWriter writer, Document document)
    {
        base.OnCloseDocument(writer, document);

        headerTemplate.BeginText();
        headerTemplate.SetFontAndSize(bf, 12);
        headerTemplate.SetTextMatrix(0, 0);
        headerTemplate.ShowText((writer.PageNumber - 1).ToString());
        headerTemplate.EndText();

        footerTemplate.BeginText();
        footerTemplate.SetFontAndSize(bf, 12);
        footerTemplate.SetTextMatrix(0, 0);
        footerTemplate.ShowText((writer.PageNumber - 1).ToString());
        footerTemplate.EndText();

    }

}


public class HeaderFooterSolicitud : PdfPageEventHelper
{

    r2d2 r = new r2d2();

    // This is the contentbyte object of the writer
    PdfContentByte cb;

    // we will put the final number of pages in a template
    PdfTemplate template;

    // we will put the final number of pages in a template
    PdfTemplate headerTemplate, footerTemplate;

    // this is the BaseFont we are going to use for the header / footer
    BaseFont bf = null;

    // This keeps track of the creation time
    DateTime PrintTime = DateTime.Now;


    #region Fields
    private string _header;
    #endregion

    #region Properties
    public string Header
    {
        get { return _header; }
        set { _header = value; }
    }
    #endregion


    public override void OnOpenDocument(PdfWriter writer, Document document)
    {
        try
        {
            PrintTime = DateTime.Now;
            bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            cb = writer.DirectContent;
            headerTemplate = cb.CreateTemplate(100, 100);
            footerTemplate = cb.CreateTemplate(50, 50);
        }
        catch (DocumentException de)
        {
            //handle exception here
        }
        catch (System.IO.IOException ioe)
        {
            //handle exception here
        }
    }

    public override void OnStartPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
    {
        base.OnEndPage(writer, document);

        iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

        iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD | Font.UNDERLINE, iTextSharp.text.BaseColor.BLACK);

        iTextSharp.text.Font baseFO = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

        PdfPTable tablaCabecera = new PdfPTable(2);
        tablaCabecera.WidthPercentage = 100;
        tablaCabecera.TotalWidth = document.PageSize.Width;
        tablaCabecera.HorizontalAlignment = 0;
        float[] widthstablaCabecera = new float[] { .2f, .5f };
        tablaCabecera.SetWidths(widthstablaCabecera);

        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\AvanDifBloc_cab.jpg");
        imagen.BorderWidth = 0;
        imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
        imagen.UseVariableBorders = true;
        imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        float percentage = 0.0f;
        percentage = 100 / imagen.Width;
        imagen.ScalePercent(percentage * 100);

        PdfPCell celdaImg = new PdfPCell((imagen));
        celdaImg.HorizontalAlignment = Element.ALIGN_LEFT;
        celdaImg.UseVariableBorders = true;
        celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImg.PaddingTop = 10f;
        celdaImg.PaddingBottom = 0f;
        celdaImg.PaddingLeft = 10f;
        celdaImg.PaddingRight = 10f;
        celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaCabecera.AddCell(celdaImg);

        // A gregar tabla para titulo

        PdfPTable tTitIni = new PdfPTable(1);
        tTitIni.WidthPercentage = 100;
        tTitIni.TotalWidth = document.PageSize.Width - 90;
        tTitIni.HorizontalAlignment = 0;
        float[] widthstTitIni = new float[] { .5f };
        tTitIni.SetWidths(widthstTitIni);

        PdfPCell celd = new PdfPCell(new Phrase("SOLICITUD DE TARJETA DE CRÉDITO MASTERCARD\n", baseFontBig));
        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celd.HorizontalAlignment = Element.ALIGN_CENTER;
        celd.VerticalAlignment = Element.ALIGN_BOTTOM;
        tTitIni.AddCell(celd);

        celd = new PdfPCell(new Phrase("FO-SE-008 V02 USO INTERNO", baseFO));
        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celd.HorizontalAlignment = Element.ALIGN_CENTER;
        celd.VerticalAlignment = Element.ALIGN_BOTTOM;
        tTitIni.AddCell(celd);

        PdfPCell celdaImg1 = new PdfPCell((tTitIni));
        celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
        celdaImg1.UseVariableBorders = true;
        celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImg1.PaddingTop = 0f;
        celdaImg1.PaddingBottom = 0f;
        celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaCabecera.AddCell(celdaImg1);

        String text = " " + writer.PageNumber + " ";

        //Add paging to header
        /*{
            cb.BeginText();
            cb.SetFontAndSize(bf, 12);
            cb.SetTextMatrix(document.PageSize.GetRight(200), document.PageSize.GetTop(45));
            cb.ShowText(text);
            cb.EndText();
            float len = bf.GetWidthPoint(text, 12);
            //Adds "12" in Page 1 of 12
            cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len, document.PageSize.GetTop(45));
        }*/
        //Add paging to footer
        {
            cb.BeginText();
            cb.SetFontAndSize(bf, 10);
            cb.SetTextMatrix(document.PageSize.GetRight(30), document.PageSize.GetBottom(200));
            cb.ShowText(text);
            cb.EndText();
            float len = bf.GetWidthPoint(text, 10);
            cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
        }


        //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
        //first param is start row. -1 indicates there is no end row and all the rows to be included to write
        //Third and fourth param is x and y position to start writing
        tablaCabecera.WriteSelectedRows(0, -1, 0, document.PageSize.Height - 10, writer.DirectContent);


        PdfPTable tablaFooter = new PdfPTable(1); //2
        tablaFooter.WidthPercentage = 100;
        tablaFooter.TotalWidth = document.PageSize.Width;
        tablaFooter.HorizontalAlignment = 0;


        iTextSharp.text.Image imagenFooter = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\EntregaTC_footer.png");
        imagenFooter.BorderWidth = 0;
        imagenFooter.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
        imagenFooter.UseVariableBorders = true;
        imagenFooter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

        PdfPCell celdaImgFootter = new PdfPCell((imagenFooter));
        celdaImgFootter.HorizontalAlignment = Element.ALIGN_RIGHT;
        celdaImgFootter.UseVariableBorders = true;
        celdaImgFootter.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.PaddingTop = 0f;
        celdaImgFootter.PaddingBottom = 0f;
        celdaImgFootter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaFooter.AddCell(celdaImgFootter);

        tablaFooter.WriteSelectedRows(0, -1, 0, document.PageSize.GetBottom(200), writer.DirectContent);
    }

    public override void OnCloseDocument(PdfWriter writer, Document document)
    {
        base.OnCloseDocument(writer, document);

        headerTemplate.BeginText();
        headerTemplate.SetFontAndSize(bf, 12);
        headerTemplate.SetTextMatrix(0, 0);
        headerTemplate.ShowText((writer.PageNumber - 1).ToString());
        headerTemplate.EndText();

        footerTemplate.BeginText();
        footerTemplate.SetFontAndSize(bf, 12);
        footerTemplate.SetTextMatrix(0, 0);
        footerTemplate.ShowText((writer.PageNumber - 1).ToString());
        footerTemplate.EndText();

    }

}
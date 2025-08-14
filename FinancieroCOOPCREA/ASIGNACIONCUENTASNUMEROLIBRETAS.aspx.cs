using CapaConsumoWS;
using CapaCorreos;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCaja;
using CapaDeDatosCommons;
using CapaDeDatosCommons.Models;
using CapaDeValidacion;
using CapaWebServicesREGCIVIL;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default3 : System.Web.UI.Page
{
    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C14_F_CAJ12_AC";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            divFirmantesCuenta.Visible = false;
            divCuentasAPPWEB.Visible = false;
            btnAsignacionAutomatica.Visible = false;
            ddlCanalAuto.Visible = false;
            lblCanalAuto.Visible = false;

            //--Se obtiene URL de API REST SEND MAIL
            int ambiente = 1; //1=Produccion, 0=Desarrollo
            this.ObtenerUrlNotificacionCrea(ambiente);

            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "codigo_moneda";
            cmbMoneda.DataSource = dt1.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtMoneda.Text = "1";
            txtMoneda_TextChanged(null, null);

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarProducto_estcue(((objUsario)Session["usuarios"]).SCodigoUser, txtMoneda.Text, "1",
                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbProducto.DataTextField = "descripcion";
            cmbProducto.DataValueField = "codigo_producto";
            cmbProducto.DataSource = dt.Tables[0];
            cmbProducto.DataBind();

            dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosFirmantes(out sError);
            cmbFirmantes.DataTextField = "tipo_firm_descripcion";
            cmbFirmantes.DataValueField = "tipo_firm_codigo";
            cmbFirmantes.DataSource = dt.Tables[0];
            cmbFirmantes.DataBind();

            cmdNuevo.Style.Add("display", "none");
            btnImprimirContarato.Style.Add("display", "none");
            cmdNuevoFirm.Style.Add("display", "none");
            txtMoneda.Focus();

            try
            {
                if (Page.Request.QueryString["codigoSocio"] != null && !IsPostBack)
                {
                    txtSocio.Text = Request.QueryString["codigoSocio"];
                    Button1_Click(null, null);
                }
            }
            catch (Exception ex)
            { }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string sNombre, sID, sPVError, canal;
        if (txtSocio.Text.Trim().Length == 0)
        {
            txtCedula.Text = "";
            cmdNuevo.Style.Add("display", "none");
            btnImprimirContarato.Style.Add("display", "none");
            txtCliente.Text = "";
        }
        try
        {

            //DataSet dTipoEdad = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM SOCIOS_SOLISOC_PERS_NATURAL WHERE CODIGO_SOCIO = " + txtSocio.Text, out sError));
            DataSet dTipoEdad = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT f_calcula_edad(" + txtSocio.Text + ") as edad_socio FROM dual", out sError));
            if (dTipoEdad.Tables[0].Rows.Count != 0)
            {
                //lblTipoEdadSocio.Text = dTipoEdad.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString();
                lblTipoEdadSocio.Text = dTipoEdad.Tables[0].Rows[0]["EDAD_SOCIO"].ToString();

                //if (dTipoEdad.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "2")
                //{
                //	OKMessageBox1.ShowMessage(txtSocio.Text + " Es menor de Edad, tiene que asignar cuentas con su Representante Legal..");
                //	txtSocio.Text = "";
                //	return;
                //}
            }

            imgFoto.ImageUrl = null;
            imgFirma.ImageUrl = null;

            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                                txtSocio.Text, out sNombre, out sID, out sPVError, out sError);

            txtCedula.Text = sID;
            txtCliente.Text = sNombre;
            cmdNuevo.Style.Add("display", "");
            btnImprimirContarato.Style.Add("display", "");

            if (dt.Tables[0].Rows.Count != 0)
            {
                //lblDescripcionCanal.Text = "";
                //--Verificamos el socio tiene cuentas
                //--en caso de no tener se habilita el boton para realizar la asignacion automatica.
                if (int.Parse(dt.Tables[0].Rows[0]["existe_cuentas"].ToString()) == 0)
                {
                    //canal = dt.Tables[0].Rows[0]["CANAL"].ToString() == "T" ? "TRADICIONAL" : "ELECTRONICO";
                    divCuentasSocios.Visible = false;
                    ddlCanal.Visible = true;
                    btnAsignacionAutomatica.Visible = true;
                    //lblDescripcionCanal.Text = "El tipo de canal para la creación de las cuentas es: " + canal;
                    lblCanalAuto.Visible = true;
                    ddlCanalAuto.Visible = true;
                    ddlCanalAuto.SelectedIndex = 0;
                    return;
                }
                else
                {
                    divCuentasSocios.Visible = true;
                    btnAsignacionAutomatica.Visible = false;
                    //ddlCanal.Visible = false;
                    lblCanalAuto.Visible = false;
                    lblCanalAuto.Visible = false;
                    ddlCanalAuto.Visible = false;
                }

                if (dt.Tables[0].Rows[0]["imagen_socio"].ToString().Length != 0)
                {
                    /*Byte[] bytes = ((byte[])(dt.Tables[0].Rows[0]["imagen_socio"]));
                    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    imgFoto.ImageUrl = "data:image/png;base64," + base64String;*/

                    //string idArchivo = dt.Tables[0].Rows[0]["imagen_socio"].ToString();
                    //byte[] imagen;
                    //string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    //imagen = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);

                    //Byte[] bytes = imagen;
                    //string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    //imgFoto.ImageUrl = "data:image/png;base64," + base64String;
                }
                else
                    imgFoto.ImageUrl = null;


                if (dt.Tables[0].Rows[0]["imagen_firma"].ToString().Length != 0)
                {
                    /*Byte[] bytes1 = ((byte[])(dt.Tables[0].Rows[0]["imagen_firma"]));
                    string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                    imgFirma.ImageUrl = "data:image/png;base64," + base64String1;*/

                    //string idArchivo = dt.Tables[0].Rows[0]["imagen_firma"].ToString();
                    //byte[] imagen;
                    //string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    //imagen = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);

                    //Byte[] bytes = imagen;
                    //string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    //imgFirma.ImageUrl = "data:image/png;base64," + base64String;

                }
                else
                    imgFirma.ImageUrl = null;


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToDecimal(dt.Tables[0].Rows[i]["codigo_producto"]) == 1 /*&&  dt.Tables[0].Rows[i]["tipo_cuenta"].Equals("PR")*/)
                    {
                        lblCuentaAhorro.Text = dt.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString();
                        lblFechaApertura.Text = dt.Tables[0].Rows[i]["cuen_fecha_apertura"].ToString();
                    }
                }

            }


            grdCuentas.DataSource = dt.Tables[0];
            grdCuentas.DataBind();
            cmdNuevoFirm.Style.Add("display", "none");

            // consultarSentinel();
        }
        catch (Exception ee)
        {
            txtCedula.Text = "";
            cmdNuevo.Style.Add("display", "none");
            btnImprimirContarato.Style.Add("display", "none");
            txtCliente.Text = ee.Message;
        }
    }

    public void consultarSentinel()
    {

        try
        {

            string nombreCampo = "", datoCampo = "", tipoPersona = "", url = "";

            clsSentinel clsSentinel = new clsSentinel();

            //DataSet sTipoPersona = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT s.SING_TIPOPERSONA FROM COOPCREA.SOCIOS s WHERE s.CODIGO_SOCIO = " + txtSocio.Text, out sError));
            DataSet sTipoPersona = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vds.sing_tipopersona FROM v_datos_socios vds where codigo_socio =" + txtSocio.Text, out sError));

            if (sTipoPersona.Tables[0].Rows.Count != 0)
                tipoPersona = sTipoPersona.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();



            clsSentinel.riskMatrixId = Convert.ToInt32(ConfigurationManager.AppSettings["idCoopCreaSentinel"]);
            clsSentinel.objectiveId = txtSocio.Text;
            clsSentinel.classificationId = tipoPersona;

            List<factors> listFactor = new List<factors>();

            DataTable table1 = new DataTable("factores");
            table1.Columns.Add("factor");
            table1.Columns.Add("value");

            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).datosSentine(txtSocio.Text, out sError, out sError);
            if (ds.Tables[0].Rows.Count != 0)
            {

                table1.Rows.Add("mary", 1);


                foreach (DataColumn columna in ds.Tables[0].Columns)
                {
                    nombreCampo = columna.ColumnName;
                    // string sdf = columna.
                    //Console.WriteLine(nombreColumna);
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        datoCampo = row[nombreCampo].ToString();

                        factors f = new factors
                        {
                            factor = nombreCampo,
                            value = datoCampo
                        };

                        listFactor.Add(f);
                    }
                }
            }
            clsSentinel.factors = listFactor;

            var sDatosTransaccion = new JavaScriptSerializer().Serialize(clsSentinel);

            string ambiente = ConfigurationManager.AppSettings["ambiente"];

            DataSet sDatos = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM COOPCREA.PRODUCTOS_CREDENCIALES s WHERE s.ID_PRODUCTO = 1 AND s.AMBIENTE = " + ambiente, out sError));

            if (sDatos.Tables[0].Rows.Count != 0)
                url = sDatos.Tables[0].Rows[0]["URL"].ToString();

            RespuestaSentinel respuestaPago = new ConsumoPost().getObjectPost<RespuestaSentinel>(clsSentinel, url);

            if (respuestaPago.statusCode == 0)
            {
                txtValorRiesgo.Text = respuestaPago.score.ToString();
                txtDesRiesgo.Text = respuestaPago.riskLevel;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : LISTA CUENTAS APP WEB", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pudo consumir RIESGOS EN LINEA", "INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage("No se pudo consumir RIESGOS EN LINEA", "INFORMACIÓN");
                return;
            }
        }
    }

    public static object dataSetToJSON(DataSet ds)
    {
        ArrayList root = new ArrayList();
        List<Dictionary<string, object>> table;
        Dictionary<string, object> data;

        foreach (DataTable dt in ds.Tables)
        {
            table = new List<Dictionary<string, object>>();
            foreach (DataRow dr in dt.Rows)
            {
                data = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    data.Add(col.ColumnName, dr[col]);
                }
                table.Add(data);
            }
            root.Add(table);
        }
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        return serializer.Serialize(root);
    }


    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMenMoneda.Text = "";
            txtSocio.Focus();
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda.Focus();
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
    }
    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        divFirmantesCuenta.Visible = false;
        divCuentasAPPWEB.Visible = false;
        lblMensaje.Text = "";

        if (e.CommandName == "cuentasAPPWEB")
        {
            try
            {
                divCuentasAPPWEB.Visible = true;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
                string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
                txtCodigoProductoCuentasAPP.Text = sCodigoProd;
                txtNumCuentasAPP.Text = sNumCuenta;
                DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).ListaCuentasAPPWEB(sNumCuenta, sCodigoProd, txtMoneda.Text, "1",
                                                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    grdCuentasAPPWEB.DataSource = dt.Tables[0];
                    grdCuentasAPPWEB.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA CUENTAS APP WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA CUENTAS APP WEB");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : LISTA CUENTAS APP WEB", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA CUENTAS APP WEB");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "verfirmantes")
        {
            divFirmantesCuenta.Visible = true;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            txtCodProdEditInfFirm.Text = sCodigoProd;
            txtNumCuentEditInfoFirm.Text = sNumCuenta;
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentasFirmantes(sNumCuenta, sCodigoProd, txtMoneda.Text, "1",
                                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            grdFirmantes.DataSource = dt.Tables[0];
            grdFirmantes.DataBind();
            cmdNuevoFirm.Style.Add("display", "");
        }
        if (e.CommandName == "asignumcuentas")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            txtCodProdAsigLib.Text = sCodigoProd;
            txtNumCuentaAsigLib.Text = sNumCuenta;
            ModalPopupExtender2.Show();

            txtNumLibreta.Text = "";
            lblMensaje2.Text = "";


        }
        if (e.CommandName == "editar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            CargarDatosNEWEDITARInfo(sCodigoProd, sNumCuenta);
            ModalPopupExtender3.Show();
        }
    }
    protected void grdFirmantes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPVError;

        if (e.CommandName == "editar")
        {
            divNuevoCta.Visible = false;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            string sCedulaFirmante = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtCedFirmante")).Text;
            CargarDatosNEWEDITARInfoFirmantes(sCodigoProd, sNumCuenta, sCedulaFirmante);
            ModalPopupExtender4.Show();
        }

        if (e.CommandName == "eliminar")
        {
            divNuevoCta.Visible = false;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            string sCodigoProd = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            string sCedulaFirmante = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtCedFirmante")).Text;

            if (((objUsario)Session["usuarios"]).SCodigoRol != "JEF_AGEN" && ((objUsario)Session["usuarios"]).SCodigoRol != "SUP_VENT")
            {
                OKMessageBox1.ShowMessage("Estimado usuario no tiene los privilegios para eliminar a los firmantes.");
                return;
            }

            if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).EliminarFirmantes(sCedulaFirmante, sCodigoProd, sNumCuenta,
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentasFirmantes(sNumCuenta, sCodigoProd, txtMoneda.Text, "1",
                                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                    if (sError.Length == 0)
                    {
                        grdFirmantes.DataSource = dt.Tables[0];
                        grdFirmantes.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA FIRMANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA FIRMANTES");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    OKMessageBox1.ShowMessage("El firmante se eliminó exitosamente.");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR CUENTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR CUENTA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR CUENTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR CUENTA");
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

    protected void grdFirmantes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN" || ((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT")
                    e.Row.Cells[8].Visible = true;
                else
                    e.Row.Cells[8].Visible = false;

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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR FIRMANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR FIRMANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    public void sendMailIncompleto()
    {
        string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");
        string templateMail = CapaCorreos.Correos.getTemplateGenericoMailCrea();
        if (templateMail != null)
        {
            string htmlBodyPV = @"<div style='padding:0 5% 0 5%'> 
                                    <p align = 'justify'>Estimados compañeros de cumplimiento se les informa que el día [fechaActual] se realizó una 
                                    creación de una cuenta con información incompleta del socio [nombreSocio] con id [idSocio] por el usuario [usuarioCrea] 
                                    en la agencia [agenciaCrea]</p>
                                    </div>";

            //---Reemplazo los datos en el cuerpo del mensaje 
            //***Datos Cuerpo
            htmlBodyPV = htmlBodyPV.Replace("[fechaActual]", fechaActual);
            htmlBodyPV = htmlBodyPV.Replace("[nombreSocio]", txtCliente.Text);
            htmlBodyPV = htmlBodyPV.Replace("[idSocio]", txtCedula.Text);
            htmlBodyPV = htmlBodyPV.Replace("[usuarioCrea]", ((objUsario)Session["usuarios"]).SNomEmp);
            htmlBodyPV = htmlBodyPV.Replace("[agenciaCrea]", ((objUsario)Session["usuarios"]).SNomAge);

            //---Remplazo [title] y [body] de la plantilla generica
            templateMail = templateMail.Replace("[title]", "<b>CUENTA CREADA DATOS INCOMPLETOS</b>");
            templateMail = templateMail.Replace("[body]", htmlBodyPV);


            string toEmail = ConfigurationManager.AppSettings["mailNotificarRiesgos"].ToString();
            string Subject = "CUENTA CREADA DATOS INCOMPLETOS";
            string Title = "CUENTA CREADA DATOS INCOMPLETOS";
            string Body = templateMail;
            string nombre = "PROCESO CUMPLIMIENTO";
            CapaCorreos.Correos.sendEmailBackgroundOnlyMail(toEmail, Subject, Title, Body, nombre);

        }
    }

    public void sendMailRiego()
    {
        string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");

        string templateMail = CapaCorreos.Correos.getTemplateGenericoMailCrea();
        if (templateMail != null)
        {
            string htmlBodyPV = @"<div style='padding:0 5% 0 5%'> 
                                <p align = 'justify' >Estimados compañeros de cumplimiento se les informa que el día [fechaActual] 
                                se realizó una creación de una cuenta del socio [nombreSocio] con id [idSocio] con un nivel de riesgo [nivelRiego]
                                por el usuario [usuarioCrea] en la agencia [agenciaCrea] </p>
                                </div>";

            //---Reemplazo los datos en el cuerpo del mensaje 
            //***Datos Cuerpo
            htmlBodyPV = htmlBodyPV.Replace("[fechaActual]", fechaActual);
            htmlBodyPV = htmlBodyPV.Replace("[nombreSocio]", txtCliente.Text);
            htmlBodyPV = htmlBodyPV.Replace("[idSocio]", txtCedula.Text);
            htmlBodyPV = htmlBodyPV.Replace("[nivelRiego]", txtDesRiesgo.Text);
            htmlBodyPV = htmlBodyPV.Replace("[usuarioCrea]", ((objUsario)Session["usuarios"]).SNomEmp);
            htmlBodyPV = htmlBodyPV.Replace("[agenciaCrea]", ((objUsario)Session["usuarios"]).SNomAge);

            //---Remplazo [title] y [body] de la plantilla generica
            templateMail = templateMail.Replace("[title]", "<b>CUENTA CREADA RIESGO</b>");
            templateMail = templateMail.Replace("[body]", htmlBodyPV);


            string toEmail = ConfigurationManager.AppSettings["mailNotificarRiesgos"].ToString();
            string Subject = "CUENTA CREADA RIEGO";
            string Title = "CUENTA CREADA RIESGO";
            string Body = templateMail;
            string nombre = "PROCESO CUMPLIMIENTO";
            CapaCorreos.Correos.sendEmailBackgroundOnlyMail(toEmail, Subject, Title, Body, nombre);

        }
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        CargarDatosNEWEDITARInfo("NEW", "NEW");
        cmbProducto.SelectedIndex = 0;
        cmbProducto_SelectedIndexChanged(null, null);
        ModalPopupExtender3.Show();
    }
    protected void cmdNuevoFirm_Click(object sender, EventArgs e)
    {

        CargarDatosNEWEDITARInfoFirmantes("NEW", "NEW", "NEW");
        ModalPopupExtender4.Show();
    }

    void CargarDatosNEWEDITARInfo(string sCodigoProd, string sNumCuenta)
    {
        try
        {
            txtCodProdEditInf.Text = sCodigoProd;
            txtNumCuentEditInfo.Text = sNumCuenta;
            lblMensaje.Text = "";

            if (sCodigoProd.Equals("NEW"))
            {
                lblInfo.Text = "Creando";
                cmbProducto.SelectedIndex = 0;
                cmbProducto_SelectedIndexChanged(null, null);
                txtSinonimoCuenta.Text = "";
                txtCedulaBeneficiario.Text = "";
                txtNombreBeneficiario.Text = "";
                cmbFirmantes.SelectedIndex = 0;
                rblMotivo.SelectedValue = "NORMAL";
                ddlCanal.SelectedIndex = 0;
            }
            else
            {
                lblInfo.Text = "Editando";
                DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosP_CUENTA_SELECCION(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                txtMoneda.Text, txtSocio.Text, sNumCuenta, sCodigoProd, out sError);
                cmbProducto.SelectedValue = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
                cmbProducto_SelectedIndexChanged(null, null);
                if (dt.Tables[0].Rows[0]["tipo_cuenta"].ToString().Length > 0)
                {
                    if (dt.Tables[0].Rows[0]["tipo_cuenta"].ToString() == "ME" || dt.Tables[0].Rows[0]["tipo_cuenta"].ToString() == "RP")
                    {
                        ddlTipoCuenta.SelectedValue = dt.Tables[0].Rows[0]["tipo_cuenta"].ToString();
                        ddlTipoCuenta_TextChanged(null, null);
                        ddlTipoCuenta.Enabled = false;
                    }
                    else
                    {
                        ddlTipoCuenta.SelectedValue = dt.Tables[0].Rows[0]["tipo_cuenta"].ToString();
                        ddlTipoCuenta_TextChanged(null, null);
                        ddlTipoCuenta.Enabled = true;
                    }
                }
                else
                {
                    ddlTipoCuenta.Enabled = true;
                    lblMensaje.Text = "Por favor actualice el tipo de cuenta.";
                }

                txtSinonimoCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
                txtCedulaBeneficiario.Text = dt.Tables[0].Rows[0]["cuen_cedula_bene"].ToString();
                txtNombreBeneficiario.Text = dt.Tables[0].Rows[0]["cuen_nombre_bene"].ToString();
                cmbFirmantes.SelectedValue = dt.Tables[0].Rows[0]["tipo_firm_codigo"].ToString();
                lblCodMenorEdad.Text = dt.Tables[0].Rows[0]["cod_menor_edad"].ToString();

                if (dt.Tables[0].Rows[0]["canal"].ToString().Length != 0)
                    ddlCanal.SelectedValue = dt.Tables[0].Rows[0]["canal"].ToString();
                else
                    ddlCanal.SelectedIndex = 0;

            }
        }
        catch
        {

        }
    }
    void CargarDatosNEWEDITARInfoFirmantes(string sCodigoProd, string sNumCuenta, string sCedulafirmante)
    {
        lblMensaje0.Text = "";
        txtCedulaAntFirm.Text = sCedulafirmante;
        lblMensaje.Text = "";
        if (sCodigoProd.Equals("NEW"))
        {
            rblEsSocioCuentas.SelectedValue = "S";
            txtcodigoSocioCta.Text = "";
            txtEmailCta.Text = "";
            lblInfoFirm.Text = "Creando";
            cmbTipoCedula.SelectedIndex = 0;
            txtCedulaFirm.Text = "";
            txtApellidoPF.Text = "";
            txtApellidoMF.Text = "";
            txtNombres.Text = "";
            txtDireccion.Text = "";
            txtNombreDireccionCta.Text = "";
            txtCallePrincipal.Text = "";
            txtNumeroCasa.Text = "";
            txtCalleSegundaria.Text = "";
            txtSector.Text = "";
            txtTelefonos.Text = "";
            optSexo.SelectedValue = "M";
            optTipoFirmante.SelectedValue = "0";
        }
        else
        {
            lblInfoFirm.Text = "Editando";
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosP_FIRMANTES_SELECCION(sNumCuenta, sCodigoProd, sCedulafirmante, txtMoneda.Text, "1",
                                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            rblEsSocioCuentas.SelectedValue = dt.Tables[0].Rows[0]["es_socio"].ToString();
            txtcodigoSocioCta.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            cmbTipoCedula.SelectedValue = dt.Tables[0].Rows[0]["iden_codigo"].ToString();
            txtCedulaFirm.Text = dt.Tables[0].Rows[0]["firm_numero_id"].ToString();
            txtApellidoPF.Text = dt.Tables[0].Rows[0]["firm_apellido_pat"].ToString();
            txtApellidoMF.Text = dt.Tables[0].Rows[0]["firm_apellido_mat"].ToString();
            txtNombres.Text = dt.Tables[0].Rows[0]["firm_nombres"].ToString();
            txtDireccion.Text = dt.Tables[0].Rows[0]["firm_lugar_dir"].ToString();
            txtNombreDireccionCta.Text = dt.Tables[0].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
            txtCallePrincipal.Text = dt.Tables[0].Rows[0]["firm_calle_prin"].ToString();
            txtNumeroCasa.Text = dt.Tables[0].Rows[0]["firm_numerocasa"].ToString();
            txtCalleSegundaria.Text = dt.Tables[0].Rows[0]["firm_calle_secu"].ToString();
            txtSector.Text = dt.Tables[0].Rows[0]["firm_sector"].ToString();
            txtTelefonos.Text = dt.Tables[0].Rows[0]["firm_telefonos"].ToString();
            txtEmailCta.Text = dt.Tables[0].Rows[0]["e_mail"].ToString();
            optSexo.SelectedValue = dt.Tables[0].Rows[0]["firm_sexo"].ToString();
            optTipoFirmante.SelectedValue = dt.Tables[0].Rows[0]["firm_principal"].ToString();

        }
    }
    protected void bntOk11_Click(object sender, EventArgs e)
    {
        string sPVError;
        if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).GrabarAsignarNumeroLibreta(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                        txtMoneda.Text, "1", "1", txtCodProdAsigLib.Text, txtSocio.Text, txtNumCuentaAsigLib.Text,
                                                        txtNumLibreta.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                ModalPopupExtender2.Hide();
                Button1_Click(null, null);
            }
            else
            {
                //lblMensaje2.Text = "Base Datos: " + sPVError;
                ModalPopupExtender2.Show();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ASIGNAR CUENTAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje2.Text = "ERROR : ASIGNAR CUENTAS<br>" + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje2.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                    return;
                }
            }
        }
        else
        {
            //lblMensaje2.Text = "Error: " + sError;
            ModalPopupExtender2.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ASIGNAR CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje2.Text = "ERROR : ASIGNAR CUENTAS<br>" + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensaje2.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                return;
            }
        }
    }
    protected void btnOk22_Click(object sender, EventArgs e)
    {
        string sEjecutar = "", sPVError;
        lblMensaje0.Text = "";

        try
        {
            if (ddlTipoCuenta.SelectedValue == "OT" || ddlTipoCuenta.SelectedValue == "RP" || ddlTipoCuenta.SelectedValue == "PR")
            {
                lblCodMenorEdad.Text = "0";
            }

            if (txtCodProdEditInf.Text.Trim().Equals("NEW"))
            {
                sEjecutar = "NEW";
                txtNumCuentEditInfo.Text = "0";
            }
            else
                sEjecutar = "GRABAR";


            if (lblCodMenorEdad.Text.Length == 0)
            {
                lblMensaje.Text = "No se ha seleccionado a ningun menor de edad...";
                ModalPopupExtender3.Show();
                return;
            }

            if (ddlTipoCuenta.SelectedValue.Length == 0)
            {
                lblMensaje.Text = "No existe el tipo de cuenta, por favor verifique la información.";
                ModalPopupExtender3.Show();
                return;
            }
            if (txtCedula.Text.Trim().Length == 13)
            {
                lblTipoEdadSocio.Text = "3";
            }

            if (Convert.ToDecimal(lblTipoEdadSocio.Text) == 2)
            {
                /*if (grdCuentas.Rows.Count >= 3)
                {
                    lblMensaje.Text = "No puede agregar más de 3 cuentas de Ahorro..";
                    ModalPopupExtender3.Show();
                    return;
                }*/
                for (int i = 0; i < grdCuentas.Rows.Count; i++)
                {
                    int iNroChecks = 0;
                    if (((TextBox)grdCuentas.Rows[i].FindControl("txtCodProducto")).Text == "1")
                    {
                        iNroChecks = iNroChecks + 1;
                    }

                    if (iNroChecks > 3)
                    {
                        lblMensaje.Text = "No puede agregar más de 3 cuentas de Ahorro..";
                        ModalPopupExtender3.Show();
                        return;
                    }
                }
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GrabarAsignarCuentas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                    txtMoneda.Text, "1", "1", txtProducto.Text, txtSocio.Text, txtNumCuentEditInfo.Text,
                                                                    txtSinonimoCuenta.Text, txtCedulaBeneficiario.Text, txtNombreBeneficiario.Text,
                                                                    cmbFirmantes.SelectedValue.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, sEjecutar, ddlTipoCuenta.SelectedValue,
                                                                    lblCodMenorEdad.Text, ((objUsario)Session["usuarios"]).SCodSuc, rblMotivo.SelectedValue, ddlCanal.SelectedValue, out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                {
                    //string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");
                    //if (txtDesRiesgo.Text.Length == 0)
                    //{
                    //    sendMailIncompleto();
                    //}
                    //else
                    //{
                    //    if(txtValorRiesgo.Text.Length != 0)
                    //    {
                    //        txtValorRiesgo.Text.Replace(",", ".");
                    //        if (Convert.ToDouble(txtValorRiesgo.Text) >= 3.5)
                    //        {
                    //            sendMailRiego();
                    //        }
                    //    }

                    //}

                    ModalPopupExtender3.Hide();
                    Button1_Click(null, null);
                }
                else
                {
                    if (sPVError == "No se puede aperturar cuentas de Certificados a socios que son menores de edad.")
                        lblMensaje.Text = "Información: " + sPVError;
                    ModalPopupExtender3.Show();

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ASIGNAR CUENTAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje.Text = "MENSAJE_BD : ASIGNAR CUENTAS 1<br>" + sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        lblMensaje.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                        return;
                    }
                }
            }
            else
            {
                lblMensaje.Text = "Error: " + sError;
                //ModalPopupExtender3.Show();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ASIGNAR CUENTAS 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "ERROR : ASIGNAR CUENTAS 1<br>" + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            lblMensaje.Text = "Error: " + sError;
            //ModalPopupExtender3.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNAR CUENTAS 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "Exception : ASIGNAR CUENTAS 1<br>" + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensaje.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                return;
            }
        }
    }
    protected void btnOkay33_Click(object sender, EventArgs e)
    {
        string sEjecutar = "", sPVError, sMensajeError;

        try
        {
            if (txtCedulaAntFirm.Text.Trim().Equals("NEW"))
                sEjecutar = "NEW";
            else
                sEjecutar = "GRABAR";

            lblMensaje0.ForeColor = System.Drawing.Color.DarkRed;
            if (cmbTipoCedula.SelectedValue.ToString() != "P")
            {

                string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaFirm.Text, (objGeneral)Session["servidor"], out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    ModalPopupExtender4.Show();
                    lblMensaje0.Text = sMensajeError;
                    return;
                }
            }

            //string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmailCta.Text, out sMensajeError);
            //if (sMensajeError.Length != 0)
            //{
            //    ModalPopupExtender4.Show();
            //    lblMensaje0.Text = sMensajeError;
            //    return;
            //}

            if (rblEsSocioCuentas.SelectedValue == "N")
                txtcodigoSocioCta.Text = "0";


            if (rblEsSocioCuentas.SelectedValue == "S")
            {
                if (txtcodigoSocioCta.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio...");
                    return;
                }
            }

            if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).GrabarAsignarFirmantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                    "1", "1", txtCodProdEditInfFirm.Text, txtNumCuentEditInfoFirm.Text,
                                                                                    cmbTipoCedula.SelectedValue.ToString(), txtCedulaFirm.Text, txtCedulaAntFirm.Text,
                                                                                    txtApellidoMF.Text, txtApellidoPF.Text, txtNombres.Text, txtDireccion.Text,
                                                                                    txtCallePrincipal.Text, txtCalleSegundaria.Text, txtSector.Text, txtNumeroCasa.Text,
                                                                                    txtTelefonos.Text, optTipoFirmante.SelectedValue.ToString(),
                                                                                    optSexo.SelectedValue.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, rblEsSocioCuentas.SelectedValue,
                                                                                    txtcodigoSocioCta.Text, txtEmailCta.Text, sEjecutar, out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                {
                    lblMensaje0.ForeColor = System.Drawing.Color.DarkGreen;
                    lblMensaje0.Text = "La Información se guardo exitosamente...";
                    ModalPopupExtender4.Show();

                    DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentasFirmantes(txtNumCuentEditInfoFirm.Text, txtCodProdEditInfFirm.Text,
                                                                                                            txtMoneda.Text, "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                    grdFirmantes.DataSource = dt.Tables[0];
                    grdFirmantes.DataBind();
                    cmdNuevoFirm.Style.Add("display", "");
                }
                else
                {
                    //lblMensaje0.Text = "Base Datos: " + sPVError;
                    ModalPopupExtender4.Show();

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ASIGNAR FIRMANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje0.Text = "MENSAJE_BD : ASIGNAR FIRMANTES<br>" + sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        lblMensaje0.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                        return;
                    }
                }
            }
            else
            {
                //lblMensaje0.Text = "Error: " + sError;
                ModalPopupExtender4.Show();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ASIGNAR FIRMANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje0.Text = "ERROR : ASIGNAR FIRMANTES<br>" + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje0.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender4.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNAR FIRMANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje0.Text = "Exception : ASIGNAR FIRMANTES<br>" + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensaje0.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                return;
            }
        }
    }

    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue;
        ModalPopupExtender3.Show();
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
        }
        catch
        {
            cmbProducto.SelectedIndex = 0;
            txtProducto_TextChanged(null, null);
        }
        ModalPopupExtender3.Show();
    }

    private void NuevaCuentasAPP()
    {
        ddlTipoCedula.SelectedIndex = 0;
        txtNumeroCedulaCtaAPP.Text = null;
        txtApellidoMatCtaAPP.Text = null;
        txtApellidoPatCtaAPP.Text = null;
        txtNombresCtaAPP.Text = null;
        txtLugarDireccionCtaAPP.Text = null;
        txtNombreLugarCtaAPP.Text = null;
        txtCallePrincipalCtaAPP.Text = null;
        txtCalleSecundariaCtaAPP.Text = null;
        txtSectorCtaAPP.Text = null;
        txtNumeroCasaCtaAPP.Text = null;
        txtTelefonoCtaAPP.Text = null;
        rblSexoCtaAPP.SelectedValue = "M";
        lblMensajeErrorCtaAPP.Text = null;
        txtCodSocioAPPWEB.Text = null;
        rblEsSocioAPPWEB.SelectedValue = "S";
        rblEsSocioAPPWEB_SelectedIndexChanged(null, null);
        txtEmailAPPWEB.Text = null;
        txtUsuarioWeb.Text = null;
        txtUsuarioWebEnmascarado = null;
        txtClaveWeb.Text = null;
        ddlTipoUsuario.SelectedValue = "N";
        ddlTipoUsuario_SelectedIndexChanged(null, null);
        btnGuardarCtaAPPWEB.Enabled = true;
    }

    protected void btnNewCuentasAPPWEB_Click(object sender, EventArgs e)
    {
        divbtnNuevaCuenta.Visible = true;
        NuevaCuentasAPP();
        txtCedualAntCuentaAPP.Text = "-1";
        lblCrearEditarCuentasAPP.Text = "Creando";
        ImgFotoSocio.ImageUrl = null;
        ImgFotoFirma.ImageUrl = null;
        ddlTipoUsuario_SelectedIndexChanged(null, null);
        lnkBtnGenerarClave.Text = "Generar";
        lblAuxTipoUsuario.Text = null;
        lnkBtnOlvidoUsuario.Visible = false;
        ModalPopupExtender5.Show();
    }

    protected void btnGuardarCtaAPPWEB_Click(object sender, EventArgs e)
    {
        string sEjecutar = "", sPVError = "", sMensajeError = "";

        try
        {
            if (lblCrearEditarCuentasAPP.Text == "Creando")
                sEjecutar = "NEW";
            else
                sEjecutar = "EDIT";

            lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;

            if (ddlTipoCedula.SelectedValue.ToString() != "P")
            {
                string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtNumeroCedulaCtaAPP.Text, (objGeneral)Session["servidor"], out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    ModalPopupExtender5.Show();
                    lblMensajeErrorCtaAPP.Text = sMensajeError;
                    return;
                }
            }

            if (txtTelefonoCtaAPP.Text.Length < 10)
            {
                ModalPopupExtender5.Show();
                lblMensajeErrorCtaAPP.Text = "El número de celular ingresado es incorrecto...";
                return;
            }

            if (rblEsSocioAPPWEB.SelectedValue == "S")
            {
                if (txtCodSocioAPPWEB.Text.Length == 0)
                {
                    ModalPopupExtender5.Show();
                    lblMensajeErrorCtaAPP.Text = "Tiene que ingresar el codigo del socio...";
                    return;
                }
            }
            else
            {
                txtCodSocioAPPWEB.Text = "0";
            }

            //string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmailAPPWEB.Text, out sMensajeError);
            //if (sMensajeError.Length != 0)
            //{
            //    ModalPopupExtender5.Show();
            //    lblMensajeErrorCtaAPP.Text = sMensajeError;
            //    return;
            //}

            if (ddlTipoUsuario.SelectedValue != "N")
            {
                if (txtClaveWeb.Text.Length == 0 || txtUsuarioWeb.Text.Length == 0)
                {
                    ModalPopupExtender5.Show();
                    lblMensajeErrorCtaAPP.Text = "Tiene que generar las credenciales del usuario.";
                    return;
                }
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GrabarCuentasAPPWEB(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                            "1", "1", txtCodigoProductoCuentasAPP.Text, txtNumCuentasAPP.Text, ddlTipoCedula.SelectedValue,
                                                                            txtNumeroCedulaCtaAPP.Text, txtCedualAntCuentaAPP.Text, txtApellidoMatCtaAPP.Text, txtApellidoPatCtaAPP.Text,
                                                                            txtNombresCtaAPP.Text, txtLugarDireccionCtaAPP.Text, txtCallePrincipalCtaAPP.Text,
                                                                            txtCalleSecundariaCtaAPP.Text, txtSectorCtaAPP.Text, txtNumeroCasaCtaAPP.Text,
                                                                            txtTelefonoCtaAPP.Text, "1", rblSexoCtaAPP.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, rblEsSocioAPPWEB.SelectedValue, txtCodSocioAPPWEB.Text,
                                                                            txtEmailAPPWEB.Text, txtSocio.Text, sEjecutar, ddlTipoUsuario.SelectedValue, txtUsuarioWeb.Text, txtClaveWeb.Text,
                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ddlEstadoUsuWeb.SelectedValue,
                                                                            out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                {
                    #region Se notifica la clave Temporal al usuario
                    sError = "";
                    ResetUsuarioClaveWeb resetPassword = new ResetUsuarioClaveWeb((objGeneral)Session["servidor"]);

                    string claveCifrada = resetPassword.CifrarCadena(txtClaveWeb.Text, out sError);
                    if (sError.Length != 0)
                    {
                        ModalPopupExtender5.Show();
                        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
                        lblMensajeErrorCtaAPP.Text = sError;
                        ModalPopupExtender5.Show();
                        return;
                    }

                    resetPassword = new ResetUsuarioClaveWeb((objGeneral)Session["servidor"]);
                    bool insertClaveTemporal = resetPassword.InsertClaveTemporal(txtCodSocioAPPWEB.Text, txtSocio.Text, txtNumeroCedulaCtaAPP.Text, ddlTipoUsuario.SelectedValue, txtUsuarioWeb.Text, claveCifrada, 1, out sError);

                    if (insertClaveTemporal)
                    {
                        if (sError.Length == 0)
                        {
                            try
                            {
                                //--Se envia notificion Reset Clave
                                SendMailNewNotificationCrea sendMail = new SendMailNewNotificationCrea();

                                string templateMail = sendMail.GetTemplateGenericoMailCrea();
                                CultureInfo cultures = new CultureInfo("en-US");

                                if (templateMail != null)
                                {
                                    string htmlBodyPV = @"<div style='overflow-x: auto;'>
                                                        <div style='text-align: center;'>
                                                            <p>COOPERATIVA CREA notifica que el <b>[fecha]</b> Ud. ha solicitado el envío de una contraseña para acceder a Crea Virtual:</p>
                                                        </div>
                                                        <div style='text-align: center; margin-top: 3%;'>
                                                            <p>Contraseña Temporal: <b>[clave]</b></p>
                                                        </div>
                                                        <div style='text-align: justify; margin-top: 3%;'>
                                                            <p>Si Ud. no ha realizado la solicitud, comuníquese inmediatamente a nuestro Contact Center <b>07500 - 5500.</b></p>
                                                        </div>
                                                    </div>";

                                    //***Datos Body
                                    htmlBodyPV = htmlBodyPV.Replace("[clave]", txtClaveWeb.Text);
                                    htmlBodyPV = htmlBodyPV.Replace("[terminal]", ((objUsario)Session["usuarios"]).SNombreMaquina);
                                    htmlBodyPV = htmlBodyPV.Replace("[fecha]", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                                    //---Remplazo [title] y [body] de la plantilla generica
                                    string socio = String.Format("{0} {1} {2}", txtApellidoPatCtaAPP.Text, txtApellidoMatCtaAPP.Text, txtNombresCtaAPP.Text);
                                    templateMail = templateMail.Replace("[title]", String.Format("Estimado(a) socio(a): <b>{0}</b>", socio));
                                    templateMail = templateMail.Replace("[body]", htmlBodyPV);
                                }
                                else
                                {
                                    log.Error("FORMA: " + CODIGO_OPCION + "ERROR: Ocurrio un error al obtener la Plantilla Generica (CreaGenericoTemplateMail.html). OPCION: OLVIDO CONTRASEÑA \n");
                                }

                                RequestNewNotificacionSendMail requestMail = new RequestNewNotificacionSendMail()
                                {
                                    usar_plantilla = false,
                                    codigo_canal = 4,
                                    terminal = ((objUsario)Session["usuarios"]).SNombreMaquina,
                                    email_destino = new List<listEmail>() { new listEmail() { email = txtEmailAPPWEB.Text } },
                                    attachments = new List<Attachments>() { },
                                    asunto = "OLVIDO DE CONTRASEÑA",
                                    email_remitente = "creavirtual@crea.fin.ec",
                                    titulo = "COOPERATIVA CREA",
                                    html = templateMail
                                };

                                string jsonRequest = new JavaScriptSerializer().Serialize(requestMail);
                                var notificationMail = sendMail.SendMail(lblUrlSendMail.Text, jsonRequest);

                                if (!notificationMail.success)
                                {
                                    ModalPopupExtender5.Show();
                                    lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
                                    lblMensajeErrorCtaAPP.Text = "Ha ocurrido un error al enviar notificacion recuperar clave...";
                                    return;
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex + "\n");
                                ModalPopupExtender5.Show();
                                lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
                                lblMensajeErrorCtaAPP.Text = "Exception: Ha ocurrido un error al enviar notificacion recuperar clave...";
                                return;
                            }
                        }
                    }
                    else
                    {
                        ModalPopupExtender5.Show();
                        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
                        lblMensajeErrorCtaAPP.Text = sError;
                        return;
                    }
                    #endregion

                    DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).ListaCuentasAPPWEB(txtNumCuentasAPP.Text, txtCodigoProductoCuentasAPP.Text,
                                                                                                            txtMoneda.Text, "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                    if (sError.Length == 0)
                    {
                        grdCuentasAPPWEB.DataSource = dt.Tables[0];
                        grdCuentasAPPWEB.DataBind();

                        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.DarkGreen;
                        lblMensajeErrorCtaAPP.Text = "La Información se ha guardado exitosamente...";
                        btnGuardarCtaAPPWEB.Enabled = false;
                    }
                    else
                    {
                        //lblMensajeErrorCtaAPP.Text = "ERROR : LISTAR CUENTAS APP WEB" + "<br>" + sError;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CUENTAS APP WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensaje0.Text = "ERROR : LISTAR CUENTAS APP WEB<br>" + sMensajeAUDI;
                            //return;
                        }
                        else
                        {
                            lblMensaje0.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                            //return;
                        }
                    }
                    ModalPopupExtender5.Show();
                }
                else
                {
                    //lblMensajeErrorCtaAPP.Text = "MENSAJE_BD : GUARDAR CUENTAS APP WEB <br>" + sPVError;
                    ModalPopupExtender5.Show();

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CUENTAS APP WEB ", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeErrorCtaAPP.Text = "MENSAJE_BD : GUARDAR CUENTAS APP WEB <br>" + sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        lblMensajeErrorCtaAPP.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                        return;
                    }
                }
            }
            else
            {
                //lblMensajeErrorCtaAPP.Text = "ERROR : GUARDAR CUENTAS APP WEB <br>" + sError;
                ModalPopupExtender5.Show();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CUENTAS APP WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje0.Text = "ERROR : GUARDAR CUENTAS APP WEB<br>" + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensaje0.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : GUARDAR CUENTA APP WEB", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CUENTA APP WEB");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevCtaAPPWEB_Click(object sender, EventArgs e)
    {
        ModalPopupExtender5.Show();
        NuevaCuentasAPP();
    }

    //Editar Usuario Administrador Empresas
    protected void grdCuentasAPPWEB_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPVError;

        if (e.CommandName == "editar")
        {
            divbtnNuevaCuenta.Visible = false;
            lblMensajeErrorCtaAPP.Text = null;
            lblCrearEditarCuentasAPP.Text = "Editando";
            try
            {
                lnkBtnOlvidoUsuario.Visible = true;
                int rowNum = int.Parse(e.CommandArgument.ToString());

                rblEsSocioAPPWEB.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblEsSocioGRDCUENAPPWEB")).Text;
                rblEsSocioAPPWEB_SelectedIndexChanged(null, null);
                lblAuxTipoUsuario.Text = null;
                txtCodSocioAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoSocioGRDCUENAPPWEB")).Text;
                txtEmailAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblEmailGRDCUENAPPWEB")).Text;
                txtCodigoProductoCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCodProductoGRDCUENAPPWEB")).Text;
                txtNumCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtNumCuentaGRDCUENAPPWEB")).Text;
                txtCedualAntCuentaAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCedFirmanteGRDCUENAPPWEB")).Text;

                ddlTipoCedula.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoIdenGRDCUENAPPWEB")).Text;
                txtNumeroCedulaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNumeroIdenGRDCUENAPPWEB")).Text;
                txtApellidoPatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblApellidoPaternoGRDCUENAPPWEB")).Text;
                txtApellidoMatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblApellidoMaternoGRDCUENAPPWEB")).Text;
                txtNombresCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNombresGRDCUENAPPWEB")).Text;
                txtLugarDireccionCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblLugarDireccionGRDCUENAPPWEB")).Text;
                txtNombreLugarCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNombreLugarGRDCUENAPPWEB")).Text;
                txtCallePrincipalCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCallePrincipalGRDCUENAPPWEB")).Text;
                txtNumeroCasaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNumeroCasaGRDCUENAPPWEB")).Text;
                txtCalleSecundariaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCalleSecundariaGRDCUENAPPWEB")).Text;
                txtSectorCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblSectorGRDCUENAPPWEB")).Text;
                txtTelefonoCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblTelefonoGRDCUENAPPWEB")).Text;
                rblSexoCtaAPP.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblSexoGRDCUENAPPWEB")).Text;

                lblAuxTipoUsuario.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblTIpoUsauarioGRDCUENAPPWEB")).Text;
                ddlTipoUsuario.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblTIpoUsauarioGRDCUENAPPWEB")).Text;
                ddlTipoUsuario_SelectedIndexChanged(null, null);
                txtUsuarioWeb.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblUsuarioGRDCUENAPPWEB")).Text;
                txtUsuarioWebEnmascarado.Text = this.EnmascararUsuarioWeb(((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblUsuarioGRDCUENAPPWEB")).Text);
                txtClaveWeb.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblClaveGRDCUENAPPWEB")).Text;

                ddlEstadoUsuWeb.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblEstadoGRDCUENAPPWEB")).Text;
                lnkBtnGenerarClave.Text = "Resetear";

                btnGuardarCtaAPPWEB.Enabled = true;

                string sPV_Error;
                DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(txtNumeroCedulaCtaAPP.Text, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                            ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                            Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                            string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                            ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                        }
                        else
                        {
                            lblMensajeRegCivil.Text = "No existe informacion.";
                        }
                    }
                    else
                    {
                        //lblMensajeRegCivil.Text = "MENSAJE_BD : DATOS REGISTRO CIVIL " + sPV_Error;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS REGISTRO CIVIL ", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajeRegCivil.Text = "MENSAJE_BD : DATOS REGISTRO CIVIL <br>" + sMensajeAUDI;
                            //return;
                        }
                        else
                        {
                            lblMensajeRegCivil.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                            //return;
                        }
                    }
                }
                else
                {
                    //lblMensajeRegCivil.Text = "ERROR : DATOS REGISTRO CIVIL " + sError;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS REGISTRO CIVIL ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeRegCivil.Text = "ERROR : DATOS REGISTRO CIVIL <br>" + sMensajeAUDI;
                        //return;
                    }
                    else
                    {
                        lblMensajeRegCivil.Text = sMensajeErrorAUDI + "<br>" + sMensajeAUDI;
                        //return;
                    }
                }

                ModalPopupExtender5.Show();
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

                ModalPopupExtender5.Show();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : DATOS REGISTRO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeRegCivil.Text = "Exception : DATOS REGISTRO CIVIL " + sMensajeAUDI;
                    //OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS REGISTRO CIVIL");
                    return;
                }
                else
                {
                    lblMensajeRegCivil.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                    //OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            string sEjecutar = "", sCodigoSocio, sCodigoSocioTitular;

            sEjecutar = "DELETE";

            int rowNum = int.Parse(e.CommandArgument.ToString());
            txtNumCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtNumCuentaGRDCUENAPPWEB")).Text;
            txtCodigoProductoCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCodProductoGRDCUENAPPWEB")).Text;
            txtCedualAntCuentaAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCedFirmanteGRDCUENAPPWEB")).Text;
            sCodigoSocio = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoSocioGRDCUENAPPWEB")).Text;
            sCodigoSocioTitular = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoSocioTitularGRDCUENAPPWEB")).Text;
            try
            {
                if ((new clsCaja((objGeneral)Session["servidor"])).GrabarCuentasAPPWEB(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                            "1", "1", txtCodigoProductoCuentasAPP.Text, txtNumCuentasAPP.Text, "",
                                                                            "", txtCedualAntCuentaAPP.Text, "", "", "", "", "", "", "", "", "", "1", "",
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            "S", sCodigoSocio, "", sCodigoSocioTitular, sEjecutar, ddlTipoUsuario.SelectedValue,
                                                                            txtUsuarioWeb.Text, txtClaveWeb.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ddlEstadoUsuWeb.SelectedValue,
                                                                            out sPVError, out sError))
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).ListaCuentasAPPWEB(txtNumCuentasAPP.Text, txtCodigoProductoCuentasAPP.Text,
                                                                                                                txtMoneda.Text, "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                        if (sError.Length == 0)
                        {
                            grdCuentasAPPWEB.DataSource = dt.Tables[0];
                            grdCuentasAPPWEB.DataBind();

                            OKMessageBox1.ShowMessage("La Cuenta se ha eliminado exitosamente...");
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CUENTAS APP WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CUENTAS APP WEB");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR CUENTAS APP WEB", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR CUENTAS APP WEB");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR CUENTAS APP WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR CUENTAS APP WEB");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : ELIMINAR CUENTA APP WEB", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR CUENTA APP WEB");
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

    protected void btnBuscaLugarNaci_Click(object sender, EventArgs e)
    {
        txtAux.Text = null;
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender6.OnCancelScript = "CancelarLG()";
        ModalPopupExtender6.OnOkScript = "NewExpanseOkayLG('CTA')";
        ModalPopupExtender6.Show();

        ModalPopupExtender5.Show();
    }

    protected void rblEsSocioAPPWEB_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlTipoCedula.SelectedIndex = 0;
        txtNumeroCedulaCtaAPP.Text = null;
        txtApellidoMatCtaAPP.Text = null;
        txtApellidoPatCtaAPP.Text = null;
        txtNombresCtaAPP.Text = null;
        txtLugarDireccionCtaAPP.Text = null;
        txtNombreLugarCtaAPP.Text = null;
        txtCallePrincipalCtaAPP.Text = null;
        txtCalleSecundariaCtaAPP.Text = null;
        txtSectorCtaAPP.Text = null;
        txtNumeroCasaCtaAPP.Text = null;
        txtTelefonoCtaAPP.Text = null;
        rblSexoCtaAPP.SelectedValue = "M";
        lblMensajeErrorCtaAPP.Text = null;
        txtCodSocioAPPWEB.Text = null;
        txtEmailAPPWEB.Text = null;

        if (rblEsSocioAPPWEB.SelectedValue == "S")
            divCodigoSocio.Visible = true;
        else
            divCodigoSocio.Visible = false;

        ModalPopupExtender5.Show();
    }

    protected void btnBuscaDatosSocioAPPWEB_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            lblMensajeErrorCtaAPP.Text = null;
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodSocioAPPWEB.Text);
            txtCodSocioAPPWEB.Text = L[0].ToString();


            DataSet ds = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).DatosSocioCuentas(txtCodSocioAPPWEB.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlTipoCedula.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    txtNumeroCedulaCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    txtApellidoPatCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    txtApellidoMatCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    txtNombresCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    txtLugarDireccionCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_lugar_dir"].ToString();
                    txtNombreLugarCtaAPP.Text = ds.Tables[0].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
                    txtCallePrincipalCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString();
                    txtNumeroCasaCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString();
                    txtCalleSecundariaCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    txtSectorCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_sector"].ToString();
                    txtTelefonoCtaAPP.Text = ds.Tables[0].Rows[0]["numero_celular"].ToString();
                    txtEmailAPPWEB.Text = ds.Tables[0].Rows[0]["email"].ToString();
                    rblSexoCtaAPP.SelectedValue = ds.Tables[0].Rows[0]["mcli_sexo"].ToString();
                }
                else
                {
                    ddlTipoCedula.SelectedIndex = 0;
                    txtNumeroCedulaCtaAPP.Text = null;
                    txtApellidoMatCtaAPP.Text = null;
                    txtApellidoPatCtaAPP.Text = null;
                    txtNombresCtaAPP.Text = null;
                    txtLugarDireccionCtaAPP.Text = null;
                    txtNombreLugarCtaAPP.Text = null;
                    txtCallePrincipalCtaAPP.Text = null;
                    txtCalleSecundariaCtaAPP.Text = null;
                    txtSectorCtaAPP.Text = null;
                    txtNumeroCasaCtaAPP.Text = null;
                    txtTelefonoCtaAPP.Text = null;
                    rblSexoCtaAPP.SelectedValue = "M";
                    lblMensajeErrorCtaAPP.Text = null;
                    txtEmailAPPWEB.Text = null;

                    lblMensajeErrorCtaAPP.Text = "No se ha encontrado la información del socio.<br>" +
                                                 "Puede ser que el código este incorrecto o <br> que la información del socio no este actualizada.";
                }

                ModalPopupExtender5.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO APP WEB", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO APP WEB");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : DATOS SOCIO APP WEB", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO APP WEB");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaDatosSocioCta_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensaje0.ForeColor = System.Drawing.Color.Red;
            lblMensaje0.Text = null;
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtcodigoSocioCta.Text);
            txtcodigoSocioCta.Text = L[0].ToString();


            DataSet ds = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).DatosSocioCuentas(txtcodigoSocioCta.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    cmbTipoCedula.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    txtCedulaFirm.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    txtApellidoPF.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    txtApellidoMF.Text = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    txtNombres.Text = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    txtDireccion.Text = ds.Tables[0].Rows[0]["mcli_lugar_dir"].ToString();
                    txtNombreDireccionCta.Text = ds.Tables[0].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
                    txtCallePrincipal.Text = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString();
                    txtNumeroCasa.Text = ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString();
                    txtCalleSegundaria.Text = ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    txtSector.Text = ds.Tables[0].Rows[0]["mcli_sector"].ToString();
                    txtTelefonos.Text = ds.Tables[0].Rows[0]["numero_celular"].ToString();
                    txtEmailCta.Text = ds.Tables[0].Rows[0]["email"].ToString();
                    optSexo.SelectedValue = ds.Tables[0].Rows[0]["mcli_sexo"].ToString();
                }
                else
                {
                    txtEmailCta.Text = "";
                    cmbTipoCedula.SelectedIndex = 0;
                    txtCedulaFirm.Text = "";
                    txtApellidoPF.Text = "";
                    txtApellidoMF.Text = "";
                    txtNombres.Text = "";
                    txtDireccion.Text = "";
                    txtNombreDireccionCta.Text = "";
                    txtCallePrincipal.Text = "";
                    txtNumeroCasa.Text = "";
                    txtCalleSegundaria.Text = "";
                    txtSector.Text = "";
                    txtTelefonos.Text = "";
                    optSexo.SelectedValue = "M";
                    optTipoFirmante.SelectedValue = "0";


                    lblMensaje0.Text = "No se ha encontrado la información del socio.<br>" +
                                                 "Puede ser que el código este incorrecto o <br> que la información del socio no este actualizada.";
                }

                ModalPopupExtender4.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : DATOS SOCIO CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaSocioCta_Click(object sender, EventArgs e)
    {
        txtAux.Text = "1";
        ModalPopupExtender4.Show();
        ModalPopupExtender7.Show();
    }

    protected void btnBuscaLugarSocioCta_Click(object sender, EventArgs e)
    {
        txtAux.Text = null;
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLCta&nombre=hidNomLCta");
        ModalPopupExtender6.OnCancelScript = "CancelarLG()";
        ModalPopupExtender6.OnOkScript = "NewExpanseOkayLG('CUENTA')";
        ModalPopupExtender6.Show();

        ModalPopupExtender4.Show();
    }

    protected void rblEsSocioCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtcodigoSocioCta.Text = "";
        txtEmailCta.Text = "";
        cmbTipoCedula.SelectedIndex = 0;
        txtCedulaFirm.Text = "";
        txtApellidoPF.Text = "";
        txtApellidoMF.Text = "";
        txtNombres.Text = "";
        txtDireccion.Text = "";
        txtNombreDireccionCta.Text = "";
        txtCallePrincipal.Text = "";
        txtNumeroCasa.Text = "";
        txtCalleSegundaria.Text = "";
        txtSector.Text = "";
        txtTelefonos.Text = "";
        optSexo.SelectedValue = "M";
        optTipoFirmante.SelectedValue = "0";

        if (rblEsSocioCuentas.SelectedValue == "S")
            divCodigoSocioCuentas.Visible = true;
        else
            divCodigoSocioCuentas.Visible = false;

        ModalPopupExtender4.Show();
    }

    protected void btnNuevoCta_Click(object sender, EventArgs e)
    {
        divNuevoCta.Visible = true;
        rblEsSocioCuentas_SelectedIndexChanged(null, null);

        ModalPopupExtender4.Show();
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        txtAux.Text = "2";
        ModalPopupExtender5.Show();
        ModalPopupExtender7.Show();
    }

    protected void btnRegistroCivil_Click(object sender, EventArgs e)
    {
        lblMensajeRC.Text = "";
        txtCedualRucRC.Text = "";
        txtCodigoDactilarRC.Text = "";
        chkCodigoDactilar.Checked = true;
        chkCodigoDactilar_CheckedChanged(null, null);

        //ModalPopupExtender8.Show();
    }

    protected void chkCodigoDactilar_CheckedChanged(object sender, EventArgs e)
    {

        txtCodigoDactilarRC.Text = "";
        if (chkCodigoDactilar.Checked == true)
            txtCodigoDactilarRC.Enabled = true;
        else
            txtCodigoDactilarRC.Enabled = false;

        //ModalPopupExtender8.Show();
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sExiste, sMensajeConsulta;

        try
        {
            lblMensajeRC.Text = "";

            DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtCedualRucRC.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
            {
                if (sExiste == "S")
                {
                    SINOMessageBox3.ShowMessage(sMensajeConsulta + "<br>" + "¿Desea realizar la consulta nuevamente?");
                }
                else
                {
                    ConsultaRegistroCivil();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : VERIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ConsultaRegistroCivil()
    {
        try
        {
            string sPV_Error, sMensajeError, sEtiqueta;

            string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                   sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                   sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

            byte[] sFirma, sFotografia;

            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (txtCedualRucRC.Text.Length == 0)
                    {
                        ModalPopupExtender1.Show();
                        lblMensajeRC.Text = "Tiene que ingresar el Número de Cédula o RUC.";
                        return;
                    }


                    if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                       ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                    {
                        lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                        return;
                    }

                    if (chkCodigoDactilar.Checked == true)//---RECUPERA LA INFORMACION POR EL NUMERO DE CEDULA Y CODIGO DACTILAR
                    {
                        if (txtCodigoDactilarRC.Text.Length == 0)
                        {
                            ModalPopupExtender1.Show();
                            lblMensajeRC.Text = "Tiene que Ingresar el Codigo Dactilar.";
                            return;
                        }

                        ClaseRegistroCIVIL.BusquedaPorNUIIndividual(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                    ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text, txtCodigoDactilarRC.Text,

                                                                    out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                    out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                    out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                    out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                    out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                    out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                        if (sErrorCapa.Length == 0)
                        {
                            if (sCodigoError == "000")
                            {
                                if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                          txtCedualRucRC.Text, txtCodigoDactilarRC.Text, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                          sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                          sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                          out sPV_Error, out sError))
                                {
                                    if (sPV_Error.Length == 0)
                                    {
                                        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length != 0)
                                        {
                                            ModalPopupExtender1.Show();
                                            /*lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                            return;*/

                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeAUDI;
                                                return;
                                            }
                                            else
                                            {
                                                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                                return;
                                            }
                                        }

                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "Consulta realizada con Exito...";
                                    }
                                    else
                                    {
                                        ModalPopupExtender1.Show();
                                        //lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;

                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                            return;
                                        }
                                        else
                                        {
                                            lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    ModalPopupExtender1.Show();
                                    //lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;

                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                        return;
                                    }
                                    else
                                    {
                                        lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ModalPopupExtender1.Show();
                                lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            }
                        }
                        else
                        {
                            ModalPopupExtender1.Show();
                            //lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : CAPA clsRegistroCivil", sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sMensajeAUDI;
                                return;
                            }
                            else
                            {
                                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                return;
                            }
                        }

                    }
                    else//----RECUPERA LA INFORAMCION POR EL NUMERO DE CEDULA
                    {
                        ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                    ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text,

                                                                    out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                    out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                    out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                    out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                    out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                    out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                        if (sErrorCapa.Length == 0)
                        {
                            if (sCodigoError == "000")
                            {
                                if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                          txtCedualRucRC.Text, txtCodigoDactilarRC.Text, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                          sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                          sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                          out sPV_Error, out sError))
                                {
                                    if (sPV_Error.Length == 0)
                                    {
                                        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length != 0)
                                        {
                                            ModalPopupExtender1.Show();
                                            /*lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                            return;*/

                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeAUDI;
                                                return;
                                            }
                                            else
                                            {
                                                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                                return;
                                            }
                                        }

                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "Consulta realizada con Exito...";
                                    }
                                    else
                                    {
                                        ModalPopupExtender1.Show();
                                        //lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;

                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            lblMensajeRC.Text = "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                            return;
                                        }
                                        else
                                        {
                                            lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    ModalPopupExtender1.Show();
                                    //lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;

                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sMensajeAUDI;
                                        return;
                                    }
                                    else
                                    {
                                        lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ModalPopupExtender1.Show();
                                lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            }
                        }
                        else
                        {
                            ModalPopupExtender1.Show();
                            //lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : CAPA clsRegistroCivil", sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sMensajeAUDI;
                                return;
                            }
                            else
                            {
                                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                                return;
                            }
                        }
                    }
                }
                else
                {
                    ModalPopupExtender1.Show();
                    //lblMensajeRC.Text = "MENSAJE_BD : OBTENER DATOS ACCESO<br>" + sPV_Error;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER DATOS ACCESO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeRC.Text = "MENSAJE_BD : OBTENER DATOS ACCESO<br>" + sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                        return;
                    }
                }
            }
            else
            {
                ModalPopupExtender1.Show();
                lblMensajeRC.Text = "ERROR : OBTENER DATOS ACCESO<br>" + sError;
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender1.Show();

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : REGISTRO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeRC.Text = "Exception : REGISTRO CIVIL<br>" + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensajeRC.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                return;
            }
        }
    }

    private void DatosRegistroCivil(string sNumeroCedula, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(sNumeroCedula, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {

                    ImgFotoFirma.ImageUrl = "";
                    ImgFotoSocio.ImageUrl = "";
                    if (chkCodigoDactilar.Checked == true)
                    {
                        Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                        Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                        string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                        ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR DATOS REGISTRO CIVIL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS REGISTRO CIVIL";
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

            sEtiqueta = "Exception :CARGAR DATOS REGISTRO CIVIL";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del Registro Civil..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        ConsultaRegistroCivil();
    }

    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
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


    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {

        for (int i = 0; i < grdCuentasAPPWEB.Rows.Count; i++)
        {
            //string sValor = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblValor")).Text;

            if (((CheckBox)grdCuentasAPPWEB.Rows[i].FindControl("chkSelec")).Checked)
            {

                txtCodSocioAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCodigoSocioGRDCUENAPPWEB")).Text;
                txtEmailAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblEmailGRDCUENAPPWEB")).Text;
                txtCodigoProductoCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[i].FindControl("txtCodProductoGRDCUENAPPWEB")).Text;
                txtNumCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[i].FindControl("txtNumCuentaGRDCUENAPPWEB")).Text;
                txtCedualAntCuentaAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[i].FindControl("txtCedFirmanteGRDCUENAPPWEB")).Text;

                ddlTipoCedula.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCodigoIdenGRDCUENAPPWEB")).Text;
                txtNumeroCedulaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNumeroIdenGRDCUENAPPWEB")).Text;
                txtApellidoPatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblApellidoPaternoGRDCUENAPPWEB")).Text;
                txtApellidoMatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblApellidoMaternoGRDCUENAPPWEB")).Text;
                txtNombresCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNombresGRDCUENAPPWEB")).Text;
                txtLugarDireccionCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblLugarDireccionGRDCUENAPPWEB")).Text;
                txtNombreLugarCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNombreLugarGRDCUENAPPWEB")).Text;
                txtCallePrincipalCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCallePrincipalGRDCUENAPPWEB")).Text;
                txtNumeroCasaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNumeroCasaGRDCUENAPPWEB")).Text;
                txtCalleSecundariaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCalleSecundariaGRDCUENAPPWEB")).Text;
                txtSectorCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblSectorGRDCUENAPPWEB")).Text;
                txtTelefonoCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblTelefonoGRDCUENAPPWEB")).Text;
                rblSexoCtaAPP.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblSexoGRDCUENAPPWEB")).Text;

            }
        }
    }

    protected void btnImprimirContarato_Click(object sender, EventArgs e)
    {
        try
        {
            int iNroChecks = 0;
            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                if (((CheckBox)grdCuentas.Rows[i].FindControl("chkSelecImp")).Checked)
                {
                    iNroChecks = iNroChecks + 1;
                }
            }

            if (iNroChecks > 1)
            {
                iNroChecks = 0;
                OKMessageBox1.ShowMessage("Solo se puede seleccionar una cuenta a la vez para Imprimir");
                return;
            }

            int iValor = 0;

            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                if (((CheckBox)grdCuentas.Rows[i].FindControl("chkSelecImp")).Checked)
                {
                    iValor = iValor + 1;
                    lblCodProdAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCodProducto")).Text;
                    lblCuentaAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtNumCuenta")).Text;
                    lblTipoCuenta.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text;
                    lblCuenNombre.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenNombre")).Text;
                    lblCuenCedulaBene.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenCedulaBene")).Text;
                    lblCuenNombreBene.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenNombreBene")).Text;
                    lblFechaApertura.Text = Convert.ToDateTime(((TextBox)grdCuentas.Rows[i].FindControl("txtFechaApertura")).Text).ToShortDateString();

                    lblApoderado.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtApoderado")).Text;
                    lblInterdicto.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtInterdicto")).Text;
                    lblIdApodIterdicto.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtApodInterdictoID")).Text;
                    lblNombApodIterdicto.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtApodInterdictoNOM")).Text;


                    if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text == "PR")
                    {
                        if (txtCedula.Text.Length <= 12)
                        {

                            if (lblApoderado.Text != "0" || lblInterdicto.Text != "0")
                            {
                                ImprimirContratoApodInterdicto(((TextBox)grdCuentas.Rows[i].FindControl("txtApoderado")).Text,
                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtInterdicto")).Text,
                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtApodInterdictoID")).Text,
                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtApodInterdictoNOM")).Text,
                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtCanalGRD")).Text,

                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtCodSucApertura")).Text,
                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtNomUsuApertura")).Text,
                                                                ((TextBox)grdCuentas.Rows[i].FindControl("txtUsuImpCargo")).Text
                                                                );

                            }
                            else
                            {
                                ImprimirContratoIngresoNat(((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text, 
                                                           ((TextBox)grdCuentas.Rows[i].FindControl("txtCanalGRD")).Text,

                                                           ((TextBox)grdCuentas.Rows[i].FindControl("txtCodSucApertura")).Text,
                                                           ((TextBox)grdCuentas.Rows[i].FindControl("txtNomUsuApertura")).Text,
                                                           ((TextBox)grdCuentas.Rows[i].FindControl("txtUsuImpCargo")).Text);
                            }

                        }

                        if (txtCedula.Text.Length == 13)
                        {
                            ImprimirContratoIngresoJur(((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text, 
                                                       ((TextBox)grdCuentas.Rows[i].FindControl("txtCanalGRD")).Text,

                                                       ((TextBox)grdCuentas.Rows[i].FindControl("txtCodSucApertura")).Text,
                                                       ((TextBox)grdCuentas.Rows[i].FindControl("txtNomUsuApertura")).Text,
                                                       ((TextBox)grdCuentas.Rows[i].FindControl("txtUsuImpCargo")).Text);
                            
                        }
                    }

                    if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text == "RP" ||
                        ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text == "ME")
                    {
                        if (txtCedula.Text.Length <= 12)
                        {
                            ImprimirContratoIngresoMenor(((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text,
                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenCedulaBene")).Text,
                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtCanalGRD")).Text,
                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtCodMenor")).Text,
                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoFirmCod")).Text,

                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtCodSucApertura")).Text,
                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtNomUsuApertura")).Text,
                                                         ((TextBox)grdCuentas.Rows[i].FindControl("txtUsuImpCargo")).Text);
                        }
                    }

                    if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text.Length == 0)
                    {
                        if (txtCedula.Text.Length <= 12)
                        {
                            ImprimirContratoIngresoNat("0", ((TextBox)grdCuentas.Rows[i].FindControl("txtCanalGRD")).Text,

                                                            ((TextBox)grdCuentas.Rows[i].FindControl("txtCodSucApertura")).Text,
                                                            ((TextBox)grdCuentas.Rows[i].FindControl("txtNomUsuApertura")).Text,
                                                            ((TextBox)grdCuentas.Rows[i].FindControl("txtUsuImpCargo")).Text);
                        }

                        if (txtCedula.Text.Length == 13)
                        {
                            ImprimirContratoIngresoJur("0", ((TextBox)grdCuentas.Rows[i].FindControl("txtCanalGRD")).Text,

                                                             ((TextBox)grdCuentas.Rows[i].FindControl("txtCodSucApertura")).Text,
                                                             ((TextBox)grdCuentas.Rows[i].FindControl("txtNomUsuApertura")).Text,
                                                             ((TextBox)grdCuentas.Rows[i].FindControl("txtUsuImpCargo")).Text);
                        }
                    }

                    //if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text == "ME")
                    //{
                    //    ImprimirContratoIngresoNat(((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text);
                    //}

                }
            }



            if (iValor == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una cuenta para poder imprimir..");
                return;
            }


        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CONTRATO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CONTRATO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    private void ImprimirContratoApodInterdicto(string Apoderado, string Interdicto, string IdApodInterdicto, string NombApodInterdico, string sCanal, string codigoSucursal, string nombreUsuImprime, string usuImpCargo)
    {
        try
        {
            r2d2 r = new r2d2();
            char cValor = '0';
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrApertCtaApodInterd_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtj;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraBoldN = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraBold1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);


            PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 100;
            tfinf8.HorizontalAlignment = 0;
            float[] widths8 = new float[] { .7f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfirm = new PdfPTable(2);
            tfirm.WidthPercentage = 100;
            tfirm.TotalWidth = page.Width - 100;
            tfirm.HorizontalAlignment = 1;
            //tfirm.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            float[] widthtfirm = new float[] { .7f, .7f };
            tfirm.SetWidths(widthtfirm);
            tfirm.SpacingAfter = 20f;


            string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
            string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
            string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

            ////----------------------------------------------------------------////

            sError = "";

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);

            string scodigo_sucursal_cuenta = "";

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad , zona from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));

            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
            string sProvincia = d1.Tables[0].Rows[0]["zona"].ToString();

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);

            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
            //                                                                + "from sifv_usuarios_sistema where codigo_sucursal = " + dt.Tables[0].Rows[0]["sucursal_origen"].ToString()
            //                                                                + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                "where v.codigo_ventanilla = " + codigoSucursal + " union " +
                                                                "select  " + codigoSucursal + " codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + codigoSucursal + " ) > 0 then  '%JEFE DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                "end and estado = 'A'", out sError));

            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                              "Sucursal: " + codigoSucursal);
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sNombre, sID, sPVError;
            DataSet dtInfCtas = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                    txtSocio.Text, out sNombre, out sID, out sPVError, out sError);

            #region //Cabecera Contrato Apoderado Interdicto
            PdfPTable tCabPerNat = new PdfPTable(7);
            tCabPerNat.WidthPercentage = 100;
            tCabPerNat.TotalWidth = page.Width - 100;
            tCabPerNat.HorizontalAlignment = 0;
            float[] widtCabPerNat = new float[] { .2f, .08f, .05f, .08f, .05f, .1f, .1f };
            tCabPerNat.SetWidths(widtCabPerNat);
            tCabPerNat.SpacingAfter = 08f;
            tCabPerNat.SpacingAfter = 08f;

            PdfPCell cCabPN0a = new PdfPCell(new Phrase("CONTRATO DE APERTURA DE CUENTA DE AHORROS COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.\n", letravalorPat));
            cCabPN0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cCabPN0a.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0a.Colspan = 7;
            tCabPerNat.AddCell(cCabPN0a);


            PdfPCell cCabPN = new PdfPCell(new Phrase("PRODUCTO", letraBold));
            cCabPN.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN.HorizontalAlignment = Element.ALIGN_CENTER;
            tCabPerNat.AddCell(cCabPN);

            PdfPCell cCabPN0 = new PdfPCell(new Phrase("TIPO SOCIO", letraBold));
            cCabPN0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN0.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0.Colspan = 4;
            tCabPerNat.AddCell(cCabPN0);

            PdfPCell cCabPN1 = new PdfPCell(new Phrase("CONDICIÓN DE FIRMA", letraBold));
            cCabPN1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN1.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN1.Colspan = 2;
            tCabPerNat.AddCell(cCabPN1);

            PdfPCell cCabPN2 = new PdfPCell(new Phrase("AHORROS VISTA", letraNormal));
            cCabPN2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN2.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN2);

            PdfPCell cCabPN3 = new PdfPCell(new Phrase("PERSONA NATURAL", letraNormal));
            cCabPN3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN3.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN3);

            PdfPCell cCabPN4 = new PdfPCell(new Phrase("   X ", letravalorPat));
            cCabPN4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN4.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN4);

            PdfPCell cCabPN5 = new PdfPCell(new Phrase("PERSONA JURÍDICA", letraNormal));
            cCabPN5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN5.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN5);

            PdfPCell cCabPN6 = new PdfPCell(new Phrase(" ", letraNormal));
            cCabPN6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN6.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN6);

            PdfPCell cCabPN7 = new PdfPCell(new Phrase("INDIVIDUAL", letraNormal));
            cCabPN7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN7.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN7);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 3)
            {
                PdfPCell cCabPN8 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN8);
            }
            else
            {
                PdfPCell cCabPN8 = new PdfPCell(new Phrase(" ", letraNormal));
                cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN8);
            }

            PdfPCell cCabPN9 = new PdfPCell(new Phrase("NOMBRES Y APELLIDOS O RAZON SOCIAL", letraNormal));
            cCabPN9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN9.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN9);

            PdfPCell cCabPN10 = new PdfPCell(new Phrase(txtCliente.Text, letraNormal));
            cCabPN10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN10.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN10.Colspan = 4;
            tCabPerNat.AddCell(cCabPN10);

            PdfPCell cCabPN11 = new PdfPCell(new Phrase("INDISTINTA", letraNormal));
            cCabPN11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN11.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN11);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 2)
            {
                PdfPCell cCabPN12 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN12);
            }
            else
            {
                PdfPCell cCabPN12 = new PdfPCell(new Phrase("  ", letraNormal));
                cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN12);
            }

            PdfPCell cCabPN13 = new PdfPCell(new Phrase("NÚMERO DE CUENTA", letraNormal));
            cCabPN13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN13.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN13);

            PdfPCell cCabPN14 = new PdfPCell(new Phrase(lblCuentaAhorro.Text, letraNormal));
            cCabPN14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN14.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN14.Colspan = 4;
            tCabPerNat.AddCell(cCabPN14);

            PdfPCell cCabPN15 = new PdfPCell(new Phrase("CONJUNTA", letraNormal));
            cCabPN15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN15.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN15);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 1)
            {
                PdfPCell cCabPN16 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN16);
            }
            else
            {
                PdfPCell cCabPN16 = new PdfPCell(new Phrase("  ", letraNormal));
                cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN16);
            }

            PdfPCell cCabPN17 = new PdfPCell(new Phrase("TIPO DE CUENTA", letraNormal));
            cCabPN17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN17.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN17);

            if (lblTipoCuenta.Text.Equals("PR"))
            {
                PdfPCell cCabPN18 = new PdfPCell(new Phrase("PRINCIPAL", letraNormal));
                cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN18.Colspan = 4;
                tCabPerNat.AddCell(cCabPN18);
            }
            else
            {
                if (lblTipoCuenta.Text.Equals("ME"))
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("MENOR", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
                else
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("OTRO", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
            }

            PdfPCell cCabPN19 = new PdfPCell(new Phrase("FIRMA DE REPRESENTANTE", letraNormal));
            cCabPN19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN19.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN19.Rowspan = 2;
            tCabPerNat.AddCell(cCabPN19);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 4)
            {
                PdfPCell cCabPN20 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN20.Rowspan = 2;
                tCabPerNat.AddCell(cCabPN20);
            }
            else
            {
                PdfPCell cCabPN20 = new PdfPCell(new Phrase(" ", letraNormal));
                cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN20.Rowspan = 2;
                tCabPerNat.AddCell(cCabPN20);
            }

            PdfPCell cCabPN21 = new PdfPCell(new Phrase("CANAL", letraNormal));
            cCabPN21.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN21.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN21);

            PdfPCell cCabPN22 = new PdfPCell(new Phrase(sCanal, letraNormal));
            cCabPN22.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN22.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN22.Colspan = 4;
            tCabPerNat.AddCell(cCabPN22);

            PdfPCell cCabPN23 = new PdfPCell(new Phrase(" ", letraNormal));
            cCabPN23.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN23.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN19);

            Doc.Add(tCabPerNat);
            #endregion

            if (Apoderado == "3")
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de "
                + "ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante “La Cooperativa o CREA” , debidamente representada por el "
                + "funcionario autorizado que comparece a suscribir este instrumento; y, por otra parte, comparece " + NombApodInterdico
                + " con cédula de ciudadanía número " + IdApodInterdicto + " por medio de su apoderado y mandatario el señor(a) " + txtCliente.Text
                + " con RUC " + txtCedula.Text + " en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser denominadas como “Las partes” quienes libre "
                + "y voluntariamente suscriben el presente contrato y aceptan las condiciones que este instrumento contiene al tenor de las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }

            if (Interdicto == "2")
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de "
                + "ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante “La Cooperativa o CREA” , debidamente representada por el "
                + "funcionario autorizado que comparece a suscribir este instrumento; y, por otra parte, comparece " + NombApodInterdico
                + " con cédula de ciudadanía número " + IdApodInterdicto + " en su calidad de curador de " + txtCliente.Text
                + " con cédula de ciudadanía número " + txtCedula.Text + " en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser denominadas como “Las partes” quienes libre "
                + "y voluntariamente suscriben el presente contrato y aceptan las condiciones que este instrumento contiene al tenor de las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }

            var phrase0 = new Phrase();
            phrase0.Add(new Chunk("PRIMERA: APERTURA DE LA CUENTA DE AHORROS: ", letraBold));
            phrase0.Add(new Chunk("El SOCIO después de cumplir con todos los requisitos legales exigidos por la normativa vigente,  solicita a CREA la apertura de una cuenta de ahorros " + sCanal + " por lo que, "
            + "la Cooperativa después de verificar que los requisitos sean cumplidos y con la información entregada por el socio procede aperturar la cuenta de ahorros No."
            + codigoSucursal.PadLeft(3, cValor) + "-" + lblCodProdAhorro.Text.PadLeft(3, cValor) + "-" + lblCuentaAhorro.Text
            + ", en dólares americanos moneda legalmente establecida en el Ecuador a nombre del “SOCIO TITULAR”. En el supuesto de que "
            + " el SOCIO solicite la apertura de una cuenta adicional conoce y acepta que se sujetará a las mismas condiciones "
            + "y términos de este instrumento.\n\n", letraNormal));
            PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1a.Colspan = 2;
            tsolIng.AddCell(celd1a);


            var phrase1 = new Phrase();
            phrase1.Add(new Chunk("SEGUNDA: OBLIGACIONES DEL TITULAR: ", letraBold));
            phrase1.Add(new Chunk("Es obligación del Socio, titular de la cuenta de ahorros cumplir con todos los términos del presente contrato de apertura de cuenta, "
            + "así como las condiciones y uso de la misma; por tanto, no podrá alegar falta de conocimiento o consentimiento en caso de existir reclamos posteriores.\n\n", letraNormal));
            PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 2;
            tsolIng.AddCell(celd2);


            var phrase2 = new Phrase();
            phrase2.Add(new Chunk("TERCERA: OBLIGACIONES DE LA COOPERATIVA: ", letraBold));
            phrase2.Add(new Chunk("Son obligaciones de la Cooperativa las siguientes: ", letraNormal));
            PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("3.1.", letraBold1));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Tener disponibilidad inmediata de los valores depositados en la cuenta del SOCIO, excepto si los valores se encuentran "
            + "bloqueados por orden de la autoridad competente o del socio titular. Así mismo en caso de estar en horarios extendidos, diferidos o feriados el socio conoce "
            + "y acepta que se sujetará a las condiciones de montos máximos de retiros establecidos por la Cooperativa. ", letraNormal));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("3.2.", letraBold1));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("En caso de existencia de billetes falsificados, el SOCIO debe, obligatoriamente, llenar el respectivo formulario de "
            + "especies falsificadas emitido por el Banco Central del Ecuador; por lo que, solo podrá tener disponibilidad de aquellos billetes que sean ratificados como "
            + "legítimos. El socio conoce y acepta que en caso de ser detectado falso un billete no será devuelto.", letraNormal));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("3.3.", letraBold1));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Dar atención al SOCIO por medio de sus oficinas de acuerdo con los horarios que la Cooperativa CREA mantiene publicados físicamente "
            + "en sus agencias o por medio de sus canales electrónicos. El socio conoce que los horarios pueden ser sujetos a modificaciones en caso de "
            + "feriados o días festivos, sin embargo, podrá informarse en la página oficial de la Cooperativa o por medio de sus redes sociales.", letraNormal));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("3.4.", letraBold1));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("La Cooperativa se reserva el derecho de establecer montos máximos para retiros en los horarios diferidos o extendidos. De igual forma, "
            + "todas las transacciones, tanto de depósitos como de retiros, se contabilizarán y registrarán, para todos los efectos, con la fecha que se dispone "
            + "en las Resoluciones emitidas por la Junta de Regulación y Política Monetaria y Financiera; y, además, por la Superintendencia de Economía Popular y Solidaria.", letraNormal));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11);

            PdfPCell celd10a = new PdfPCell(new Phrase("3.5.", letraBold1));
            celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10a);

            PdfPCell celd11a = new PdfPCell(new Phrase("La tasa de interés para los depósitos de ahorro será fijada por la Administración de la Cooperativa, de acuerdo con las disposiciones de la "
            + "ley y las regulaciones de los Órganos de control. Las tasas de interés vigentes que la Cooperativa pagará a sus socios serán difundidas por "
            + "medios de sus canales electrónicos oficiales o por medio del personal que se encuentra en las oficinas, por lo que, el socio con la firma del "
            + "presente contrato declara que fueron informadas y aceptadas.\n\n", letraNormal));
            celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11a);

            PdfPCell celd12 = new PdfPCell(new Phrase("CUARTA: COSTOS DE SERVICIOS:", letraBold));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("4.1.", letraBold1));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones y políticas establecidas, según el caso, el valor de los servicios "
            + "que se derivan de este instrumento, los mismos que serán informados al socio.  El SOCIO conoce y autoriza que la Cooperativa proceda a "
            + "debitar automáticamente de su cuenta los valores de los servicios o productos que sean legales y determinados por la ley ecuatoriana.", letraNormal));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("4.2.", letraBold1));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("En aquellos casos en que así lo establezca la normativa vigente, el Socio podrá informarse de las modificaciones y establecimientos de "
            + "nuevas tasas de interés, de las nuevas tarifas por servicios y en general de cualquier otro costo asociado al servicio de la cuenta de ahorros a "
            + "través de la publicación de la Cooperativa por medio de su página web www.crea.fin.ec, medios digitales o directamente en sus oficinas.", letraNormal));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd16);

            PdfPCell celd19 = new PdfPCell(new Phrase("4.3.", letraBold1));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("El socio conoce que las tarifas divulgadas por la Cooperativa serán de inmediata aplicación en las operaciones derivadas de sus peticiones.", letraNormal));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("4.4.", letraBold1));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase("Todas las notificaciones y comunicaciones que la Cooperativa entregue al SOCIO en virtud y ejecución del presente contrato podrán "
            + "efectuarse por cualquier medio que sea considerado válido, incluido entre otros la información pública que consta en la página web "
            + "www.crea.fin.ec, o mediante el envío de mensajes al correo electrónico designado como principal por el socio, por telefonía celular, por call "
            + "center, agencias o redes sociales oficiales de la Entidad.  Para este efecto el socio conoce y autoriza que se considere su domicilio, dirección "
            + "de correo electrónico y teléfono celular registrados en la Cooperativa como válidos hasta que, la Cooperativa no haya recibido instrucciones "
            + "del socio indicando la modificación o actualización de datos personales como domicilio, teléfono o dirección de correo electrónico.\n\n", letraNormal));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("QUINTA: AUTORIZACIONES EXPRESAS QUE RIGEN ESTE CONTRATO:", letraBold));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;
            tsolIng.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase("5.1.", letraBold1));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa CREA a debitar de forma automática de su cuenta de ahorros la cantidad que, por concepto de cualquier "
            + "tipo de obligaciones crediticias directas o indirectas, vencidas o declaradas de plazo vencido, tenga o llegare a contraer con la Cooperativa, "
            + "debiendo la Cooperativa presentar los documentos de respaldo de las cantidades debitadas y adeudadas.", letraNormal));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase("5.2.", letraBold1));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("El SOCIO autoriza a la Cooperativa CREA a realizar llamadas o visitas en su domicilio para fines comerciales, financieros, publicitarios, "
            + "cobros y todo cuanto requiera, por lo que el SOCIO registra sus datos personales y consiente para que la Cooperativa pueda usar los mismos "
            + "ya sea de forma directa o por medio de su call center.", letraNormal));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("5.3.", letraBold1));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("EL SOCIO autoriza para que, en caso de ser deudor directo o indirecto, la Cooperativa CREA pueda realizar la gestión de cobranza en su "
            + "domicilio o lugar de trabajo a fin de que sea notificado con el requerimiento de pago de la obligación.", letraNormal));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase("5.4.", letraBold1));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("El SOCIO autoriza y conoce que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como "
            + "movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica.", letraNormal));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31);

            PdfPCell celd30a = new PdfPCell(new Phrase("5.5.", letraBold1));
            celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30a);

            PdfPCell celd31a = new PdfPCell(new Phrase("Las demás que se establecen en este contrato.\n\n", letraNormal));
            celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31a);

            PdfPCell celd32 = new PdfPCell(new Phrase("SEXTA: USO DE APLICATIVO MÓVIL Y WEB:", letraBold));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tsolIng.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase("6.1.", letraBold1));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd33);

            PdfPCell celd34 = new PdfPCell(new Phrase("El SOCIO al momento de iniciar sus actividades e interacciones financieras con la Cooperativa CREA adquiere todos los beneficios que "
            + "esta presta, uno de ellos es el beneficio del uso de la aplicación móvil y web transaccional, por lo que, el SOCIO conoce y acepta que es "
            + "única y exclusiva responsabilidad del titular de la cuenta mantener las seguridades adecuadas para el uso y manipulación de los mismos.", letraNormal));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd34);

            PdfPCell celd35 = new PdfPCell(new Phrase("6.2.", letraBold1));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd35);

            PdfPCell celd36 = new PdfPCell(new Phrase("El SOCIO declara que todos los actos realizados desde la Web transaccional o App móvil será de su absoluta responsabilidad debiendo "
            + "custodiar y cuidar el acceso de sus contraseñas, así como teléfono celular y correo electrónico.", letraNormal));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("6.3.", letraBold1));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase("El SOCIO declara que tanto el número de celular, así como el correo electrónico registrados en la Cooperativa son de su titularidad y declara "
            + "que utiliza, revisa y monitorea, por lo tanto, toda orden que sea aceptada por estos medios se entenderá que fue realizada por el SOCIO directamente.", letraNormal));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd38);

            PdfPCell celd39 = new PdfPCell(new Phrase("6.4.", letraBold1));
            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd39);

            PdfPCell celd40 = new PdfPCell(new Phrase("En caso de que el SOCIO mantenga una cuenta conjunta y descargue los aplicativos móviles o web, conoce y declara que toda transacción "
            + "o acción realizada será responsabilidad de la persona quien descargue el aplicativo; por lo tanto, EL SOCIO será el único responsable de "
            + "administrar o bloquear los ingresos electrónicos; en virtud de eso, libera a la Cooperativa CREA de cualquier responsabilidad legal.", letraNormal));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd40);

            PdfPCell celd41 = new PdfPCell(new Phrase("6.5.", letraBold1));
            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd41);

            PdfPCell celd42 = new PdfPCell(new Phrase("El SOCIO declara que, en caso de que la cuenta sea de un menor de edad, es responsabilidad del representante legal el uso y manipulación "
            + "de los canales electrónicos, así como será responsable de los efectos que esta interacción u ordenes genere.", letraNormal));
            celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd42);

            PdfPCell celd43 = new PdfPCell(new Phrase("6.6", letraBold1));
            celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd43);

            PdfPCell celd44 = new PdfPCell(new Phrase("Al utilizar los servicios electrónicos, el SOCIO conoce que las interacciones por internet nunca serán totalmente privadas ni seguras, y que "
            + "el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las medidas de seguridad "
            + "necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace responsable por cualquier virus o daño "
            + "informático o tecnológico que se pudiera presentar en el transcurso de la manipulación de los servicios electrónicos.", letraNormal));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd44);

            PdfPCell celd47 = new PdfPCell(new Phrase("6.7.", letraBold1));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("CREA no se responsabiliza por la compatibilidad del equipo que use el SOCIO para ingresar a los servicios electrónicos, ni por los gastos "
            + "asociados con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas, así como tampoco se responsabiliza sobre el "
            + "proveedor de internet ni la disponibilidad del mismo.", letraNormal));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("6.8.", letraBold1));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd49);

            PdfPCell celd50 = new PdfPCell(new Phrase("CREA no será responsable directa, indirectamente ni aun solidariamente por la información, las instrucciones, configuraciones y registros "
            + "incorrectos que el SOCIO entregue o realice.", letraNormal));
            celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd50);

            PdfPCell celd51 = new PdfPCell(new Phrase("6.9.", letraBold1));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd51);

            PdfPCell celd52 = new PdfPCell(new Phrase("El SOCIO acepta y comprende que la Cooperativa CREA depende de la información que el SOCIO de a conocer, por lo que autoriza a "
            + "tomar acción a partir de toda instrucción que provenga del usuario y contraseña registrado en sus aplicaciones virtuales como web o aplicación móvil.", letraNormal));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd52);

            PdfPCell celd53 = new PdfPCell(new Phrase("6.10.", letraBold1));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd53);

            PdfPCell celd54 = new PdfPCell(new Phrase("Es obligación del SOCIO tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraNormal));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd54);

            PdfPCell celd55 = new PdfPCell(new Phrase("6.11.", letraBold1));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd55);

            PdfPCell celd56 = new PdfPCell(new Phrase("El SOCIO debe cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraNormal));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd56);

            PdfPCell celd57 = new PdfPCell(new Phrase("6.12.", letraBold1));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd57);

            PdfPCell celd58 = new PdfPCell(new Phrase("El SOCIO debe custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o token, que permitan el "
            + "acceso y uso de los servicios electrónicos; siendo de exclusiva responsabilidad del SOCIO los efectos que puedan ocasionar el acceso a su "
            + "usuario, contraseña, clave y o código de seguridad por parte de terceros.", letraNormal));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd58);

            PdfPCell celd59 = new PdfPCell(new Phrase("6.13.", letraBold1));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59);

            PdfPCell celd60 = new PdfPCell(new Phrase("El SOCIO debe informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados en los canales electrónicos "
            + "fueron o pudieron estar comprometidos, extraviados, sustraídos o vulnerados. De la misma manera, en caso de pérdida o hurto de la "
            + "contraseña EL SOCIO tiene la obligación de informar inmediatamente a CREA de forma escrita o directamente en las oficinas que su ID y "
            + "o contraseña ha sido usada indebidamente, hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación "
            + "suspenderá, sin responsabilidad de ningún tipo, cualquier instrucción o transacción que haya recibido con el usuario del ID y contraseñas "
            + "reportadas.", letraNormal));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60);

            PdfPCell celd59a = new PdfPCell(new Phrase("6.14.", letraBold1));
            celd59a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59a);

            PdfPCell celd60a = new PdfPCell(new Phrase("En caso de que el SOCIO necesite asesoría relacionada con reclamos o servicios electrónicos deberá comunicarse al call center 075005500 "
            + "para que le transfieran con un técnico inmediatamente; caso contrario, podrá acercarse a cualquiera de las oficinas de CREA para superar "
            + "cualquier consulta o inconveniente.", letraNormal));
            celd60a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60a);

            PdfPCell celd59b = new PdfPCell(new Phrase("6.15.", letraBold1));
            celd59b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59b);

            PdfPCell celd60b = new PdfPCell(new Phrase("Para información adicional sobre CREA, el SOCIO puede acercarse a cualquiera de sus oficinas o interactuar por medio de la página web: "
            + "www.crea.fin.ec, así como sus canales oficiales.\n\n", letraNormal));
            celd60b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60b);

            PdfPCell celd61 = new PdfPCell(new Phrase("SÉPTIMA: ACEPTACIÓN Y CONDICIONES:", letraBold));
            celd61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
            celd61.Colspan = 2;
            tsolIng.AddCell(celd61);

            PdfPCell celd62 = new PdfPCell(new Phrase("7.1.", letraBold1));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd62);

            PdfPCell celd63 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de contacto, el SOCIO acepta que tiene la "
            + "obligación de notificar a CREA inmediatamente. En caso de que no actualice sus datos o registre cambios, el SOCIO entiende y acepta que "
            + "las comunicaciones y notificaciones enviadas por CREA serán consideradas como enviadas directamente al SOCIO bajo su estricta responsabilidad.", letraNormal));
            celd63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd63);

            PdfPCell celd64 = new PdfPCell(new Phrase("7.2.", letraBold1));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd64);

            PdfPCell celd65 = new PdfPCell(new Phrase("El SOCIO declara que la información proporcionada en la solicitud de apertura de cuenta de ahorros es correcta y verdadera; y, autoriza a "
            + "la Cooperativa para que verifique y valide en cualquier momento.", letraNormal));
            celd65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd65);

            PdfPCell celd66 = new PdfPCell(new Phrase("7.3.", letraBold1));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd66);

            PdfPCell celd67 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa a proceder con el cierre de la(s) cuenta (s) en caso de que su información sea falsa o carezca de "
            + "requisito legal, por lo que, conoce que la Cooperativa podrá iniciar las acciones legales pertinentes sin responsabilidad de la información proporcionada por el SOCIO.", letraNormal));
            celd67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd67);

            PdfPCell celd68 = new PdfPCell(new Phrase("7.4.", letraBold1));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd68);

            PdfPCell celd69 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa para que efectúe todas las indagaciones que  deba  realizar para comprobar el origen de  los fondos "
            + "que mantenga el SOCIO en depósito, inversión o cualquier transacción; así como también, el destino dado a los financiamientos "
            + "obtenidos de la Cooperativa; además autoriza a las autoridades de la Cooperativa a realizar el análisis y verificación que consideren "
            + "pertinentes e informar de manera inmediata y documentada a la UAFE, Superintendencia de Economía Popular y Solidaria o a cualquier "
            + "autoridad competente en casos de investigación o cuando se detectare sobre las transacciones financieras, depósitos, captaciones, etc., que "
            + "efectúe, movimientos inusuales o sospechosos.", letraNormal));
            celd69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd69);

            PdfPCell celd70 = new PdfPCell(new Phrase("7.5.", letraBold1));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd70);

            PdfPCell celd71 = new PdfPCell(new Phrase("EL SOCIO autoriza a CREA o al funcionario (s) que la Cooperativa designe para que se proceda a comprobar la información "
            + "proporcionada y valide cuantas veces sea oportuno por los canales que considere adecuados.", letraNormal));
            celd71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd71.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase("7.6.", letraBold1));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72);

            PdfPCell celd73 = new PdfPCell(new Phrase("EL SOCIO autoriza a consultar las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, a fin de conocer "
            + "acerca de su desempeño como deudor.", letraNormal));
            celd73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73);

            PdfPCell celd72a = new PdfPCell(new Phrase("7.7.", letraBold1));
            celd72a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72a);

            PdfPCell celd73a = new PdfPCell(new Phrase("EL SOCIO autoriza a realizar un análisis y la verificación que sea pertinente sobre su información personal o "
            + "financiera registrada en la Cooperativa.", letraNormal));
            celd73a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73a);

            PdfPCell celd72b = new PdfPCell(new Phrase("7.8.", letraBold1));
            celd72b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72b);

            PdfPCell celd73b = new PdfPCell(new Phrase("El SOCIO conoce que la Cooperativa mantiene un valor de cupo para realizar transacciones en las plataformas digitales, sin embargo, en "
            + "caso de necesitar ampliar el cupo transaccional EL SOCIO deberá realizar una solicitud en cualquiera de las agencias de CREA.", letraNormal));
            celd73b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73b);

            PdfPCell celd72c = new PdfPCell(new Phrase("7.9.", letraBold1));
            celd72c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72c);

            PdfPCell celd73c = new PdfPCell(new Phrase("En caso de que el SOCIO solicite una cuenta adicional, conoce y acepta que las condiciones de la apertura de cuenta principal serán las "
            + "mismas que se apliquen a la cuenta adicional.", letraNormal));
            celd73c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73c);

            PdfPCell celd72sep = new PdfPCell(new Phrase("7.10.", letraBold1));
            celd72sep.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep);

            PdfPCell celd72sep1 = new PdfPCell(new Phrase("El socio conoce y acepta que, en caso de fallecimiento, la cooperativa entregará los haberes que le correspondan, por cualquier concepto, "
            + "a sus herederos de conformidad con lo dispuesto en el Código Civil y cumpliendo la asignación efectuada por autoridad competente o podrá "
            + "aceptar que sea sustituido por uno de los herederos conforme los requisitos estatutarios de la Cooperativa CREA, mismos que el socio declara conocer. \n\n", letraNormal));
            celd72sep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep1);

            PdfPCell celd74 = new PdfPCell(new Phrase("OCTAVA: RESPONSABILIDADES DEL SOCIO.-", letraBold));
            celd74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 2;
            tsolIng.AddCell(celd74);

            PdfPCell celd75 = new PdfPCell(new Phrase("8.1.", letraBold1));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd75);

            PdfPCell celd76 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que están diseñados siguiendo los parámetros e instrucciones establecidos.", letraNormal));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd76);

            PdfPCell celd77 = new PdfPCell(new Phrase("8.2.", letraBold1));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd77);

            PdfPCell celd78 = new PdfPCell(new Phrase("Poner en conocimiento de CREA la dirección de correo electrónico y el número de teléfono celular, que declara y acepta serán los únicos "
            + "medios autorizados para recibir notificaciones, cambios de contraseña, códigos token y todas las demás alertas que se desprendan de la "
            + "utilización de los servicios electrónicos. En caso de cambiar el correo electrónico o el número de teléfono celular que ha sido "
            + "proporcionado a CREA, el SOCIO es responsable de acercarse a las agencias de CREA para notificar los cambios.", letraNormal));
            celd78.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd78);

            PdfPCell celd79 = new PdfPCell(new Phrase("8.3.", letraBold1));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd79);

            PdfPCell celd80 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos o físicos por los menores de edad sin la autorización de "
            + "los padres, representantes, tutores legales o quien ejerza la patria potestad o custodia del menor, pues el SOCIO acepta que es su "
            + "responsabilidad velar por los intereses de los menores de edad.", letraNormal));
            celd80.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd80);

            PdfPCell celd81 = new PdfPCell(new Phrase("8.4.", letraBold1));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd81);

            PdfPCell celd82 = new PdfPCell(new Phrase("CREA no se responsabiliza de la información o acciones ejecutadas por los representantes de las personas naturales o jurídicas.", letraNormal));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd82);

            PdfPCell celd83 = new PdfPCell(new Phrase("8.5.", letraBold1));
            celd83.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83);

            PdfPCell celd84 = new PdfPCell(new Phrase("El SOCIO es el único responsable de entregar la información correcta a CREA entendiendo de que en caso de ser falsa la información, CREA "
            + "está en su pleno derecho de anular y cerrar la cuenta de ahorros.", letraNormal));
            celd84.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84);

            PdfPCell celd83a = new PdfPCell(new Phrase("8.6.", letraBold1));
            celd83a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83a);

            PdfPCell celd84a = new PdfPCell(new Phrase("El SOCIO es el único responsable del manejo de la cuenta de ahorros aperturada, sin embargo, autoriza a CREA para que ejecute todas las "
            + "acciones de diligencia debida que sean necesarias para validar la misma.", letraNormal));
            celd84a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84a);

            PdfPCell celd83b = new PdfPCell(new Phrase("8.7.", letraBold1));
            celd83b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83b);

            PdfPCell celd84b = new PdfPCell(new Phrase("El socio es el único responsable de las autorizaciones que entregue a terceros para realizar actos o solicitudes en su cuenta.", letraNormal));
            celd84b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84b);

            PdfPCell celd83c = new PdfPCell(new Phrase("8.8.", letraBold1));
            celd83c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83c);

            PdfPCell celd84c = new PdfPCell(new Phrase("En caso de registrar firmas indistintas o conjuntas el SOCIO conoce y acepta que es de responsabilidad exclusiva de los socios el manejo y "
            + "buen uso de los productos financieros, aplicativos electrónicos y móviles por lo que, el socio acepta que la COOPERATIVA no será "
            + "responsable por los movimientos o instrucciones que realicen.\n\n", letraNormal));
            celd84c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84c);

            PdfPCell celd85 = new PdfPCell(new Phrase("NOVENA: DERECHOS DE CREA", letraBold));
            celd85.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd85.HorizontalAlignment = Element.ALIGN_LEFT;
            celd85.Colspan = 2;
            tsolIng.AddCell(celd85);

            PdfPCell celd86 = new PdfPCell(new Phrase("9.1.", letraBold1));
            celd86.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd86.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd86);

            PdfPCell celd87 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas.", letraNormal));
            celd87.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd87.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd87);

            PdfPCell celd88 = new PdfPCell(new Phrase("9.2.", letraBold1));
            celd88.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd88.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd88);

            PdfPCell celd89 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el SOCIO pueda realizar por día.\n\n", letraNormal));
            celd89.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd89);

            PdfPCell celd90 = new PdfPCell(new Phrase("DÉCIMA: OBLIGACIONES DE CREA", letraBold));
            celd90.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd90.HorizontalAlignment = Element.ALIGN_LEFT;
            celd90.Colspan = 2;
            tsolIng.AddCell(celd90);

            PdfPCell celd91 = new PdfPCell(new Phrase("10.1.", letraBold1));
            celd91.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd91.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd91);

            PdfPCell celd92 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución de aquellas instrucciones que el SOCIO efectúe con el "
            + "cumplimiento de los requerimientos establecidos en el sistema salvo que, por razones de seguridad y causas ajenas de CREA, no puedan realizarse.", letraNormal));
            celd92.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd92.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd92);

            PdfPCell celd93 = new PdfPCell(new Phrase("10.2.", letraBold1));
            celd93.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd93);

            PdfPCell celd94 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del SOCIO cuando sea por: a) Solicitud del titular. b) Petición de la autoridad judicial "
            + "competente, c) Para completar las transferencias, d) Si el SOCIO autoriza a un tercero o e) Cuando la Cooperativa requiera a fin de iniciar "
            + "trámites judiciales y para gestiones de cobranza.", letraNormal));
            celd94.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd94);

            PdfPCell celd95 = new PdfPCell(new Phrase("10.3.", letraBold1));
            celd95.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd95);

            PdfPCell celd96 = new PdfPCell(new Phrase("Mantendrá todas las medidas de seguridad que sean necesarias para reducir los riesgos de la manipulación de los servicios electrónicos.\n\n", letraNormal));
            celd96.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd96);

            PdfPCell celd99 = new PdfPCell(new Phrase("DÉCIMA PRIMERA: DE LAS TRANSFERENCIAS.-", letraBold));
            celd99.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd99.HorizontalAlignment = Element.ALIGN_LEFT;
            celd99.Colspan = 2;
            tsolIng.AddCell(celd99);

            PdfPCell celd100 = new PdfPCell(new Phrase("11.1.", letraBold1));
            celd100.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd100.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd100);

            PdfPCell celd101 = new PdfPCell(new Phrase("Se entiende como fondos disponibles aquellos que no están sujetos a retención.", letraNormal));
            celd101.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd101);

            PdfPCell celd102 = new PdfPCell(new Phrase("11.2.", letraBold1));
            celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd102);

            PdfPCell celd103 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información, transacciones y otras pérdidas causadas por fallos en su "
            + "computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es responsable por daños "
            + "ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, malware, hackers u otros daños que puedan "
            + "introducirse en su equipo en el transcurso de la interacción por internet.", letraNormal));
            celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd103);

            PdfPCell celd104 = new PdfPCell(new Phrase("11.3.", letraBold1));
            celd104.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104);

            PdfPCell celd105 = new PdfPCell(new Phrase("Las transferencias realizadas con el ID. y contraseña registrados por el SOCIO serán consideradas válidas y realizadas por él /ella. En caso "
            + "de que hayan sido vulneradas y dichas acciones no hayan sido realizadas por el SOCIO deberá cambiar la contraseña inmediatamente y en "
            + "caso de requerir ayuda con el bloqueo de los servicios electrónicos deberá comunicarse con CREA por medio de sus canales oficiales "
            + "determinados en su página web www.crea.fin.ec o al call center 075005500.", letraNormal));
            celd105.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105);

            PdfPCell celd104a = new PdfPCell(new Phrase("11.4.", letraBold1));
            celd104a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104a);

            PdfPCell celd105ab = new PdfPCell(new Phrase("Las transferencias recibidas o enviadas a otras instituciones se procesarán en la medida en que funcionen la operatividad de CREA "
            + "y de las otras Entidad Financieras.\n\n", letraNormal));
            celd105ab.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105ab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105ab);

            PdfPCell celd105a = new PdfPCell(new Phrase("DÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE.-", letraBold));
            celd105a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd105a.Colspan = 2;
            tsolIng.AddCell(celd105a);

            PdfPCell celd106 = new PdfPCell(new Phrase("12.1.", letraBold1));
            celd106.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd106);

            PdfPCell celd107 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el SOCIO, si estos son el resultado de interrupciones de los servicios financieros, de electricidad, mala "
            + "manipulación, uso indebido y las demás que se establezcan en este acuerdo.", letraNormal));
            celd107.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd107.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd107);

            PdfPCell celd108 = new PdfPCell(new Phrase("12.2.", letraBold1));
            celd108.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd108.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd108);

            PdfPCell celd109 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraNormal));
            celd109.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd109.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd109);

            PdfPCell celd110 = new PdfPCell(new Phrase("12.3.", letraBold1));
            celd110.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd110.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd110);

            PdfPCell celd111 = new PdfPCell(new Phrase("Por la información que solicite las autoridades competentes; ", letraNormal));
            celd111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd111);

            PdfPCell celd112 = new PdfPCell(new Phrase("12.4.", letraBold1));
            celd112.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd112);

            PdfPCell celd113 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones del SOCIO que hayan sido procesadas basadas en datos "
            + "incorrectos incompletos, errados o que de alguna forma resulten equívocos."
            + "forma resulten equívocos.", letraNormal));
            celd113.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd113.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd113);

            PdfPCell celd114 = new PdfPCell(new Phrase("12.5.", letraBold1));
            celd114.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd114.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd114);

            PdfPCell celd115 = new PdfPCell(new Phrase("Por uso indebido de la ID y/o contraseñas de personas no autorizadas.", letraNormal));
            celd115.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd115);

            PdfPCell celd116 = new PdfPCell(new Phrase("12.6.", letraBold1));
            celd116.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd116);

            PdfPCell celd117 = new PdfPCell(new Phrase("Por pérdida, daño o por mala manipulación de los servicios electrónicos.", letraNormal));
            celd117.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd117);

            PdfPCell celd118 = new PdfPCell(new Phrase("12.7.", letraBold1));
            celd118.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd118);

            PdfPCell celd119 = new PdfPCell(new Phrase("Por daños en los sistemas de otras entidades o instituciones financieras para la realización de transferencias.", letraNormal));
            celd119.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd119.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd119);

            PdfPCell celd120 = new PdfPCell(new Phrase("12.8.", letraBold1));
            celd120.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd120.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd120);

            PdfPCell celd121 = new PdfPCell(new Phrase("Por las demás causas estipuladas en este contrato.\n\n", letraNormal));
            celd121.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd121);

            PdfPCell celd121a = new PdfPCell(new Phrase("DÉCIMA TERCERA: ACUERDO DE LAS PARTES.-", letraBold));
            celd121a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd121a.Colspan = 2;
            tsolIng.AddCell(celd121a);

            PdfPCell celd122 = new PdfPCell(new Phrase("13.1.", letraBold1));
            celd122.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd122);

            PdfPCell celd123 = new PdfPCell(new Phrase("El SOCIO se compromete a hacer uso correcto del sistema de web transaccional y App, para así disminuir los riesgos de interacciones "
            + "ilegítima, ilegales o fraudulentas.", letraNormal));
            celd123.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd123);

            PdfPCell celd124 = new PdfPCell(new Phrase("13.2.", letraBold1));
            celd124.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd124);

            PdfPCell celd125 = new PdfPCell(new Phrase("El SOCIO reconoce que CREA no tiene la obligación de investigar sobre la manipulación de contraseñas o usuarios realizados con la ID, "
            + "usuario o contraseña del el /ella, tampoco sobre transacciones u operaciones realizadas.", letraNormal));
            celd125.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd125);

            PdfPCell celd126 = new PdfPCell(new Phrase("13.3.", letraBold1));
            celd126.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd126);

            PdfPCell celd127 = new PdfPCell(new Phrase("CREA se reserva el derecho a suspender el servicio electrónico en caso de que el SOCIO incumpla el presente acuerdo o manipule "
            + "fraudulentamente los canales electrónicos.", letraNormal));
            celd127.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd127.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd127);

            PdfPCell celd128 = new PdfPCell(new Phrase("13.4.", letraBold1));
            celd128.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd128.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd128);

            PdfPCell celd129 = new PdfPCell(new Phrase("El SOCIO asume la responsabilidad por las transacciones autorizadas previamente a la cancelación del uso de los servicios electrónicos."
            , letraNormal));
            celd129.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd129.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd129);

            PdfPCell celd130 = new PdfPCell(new Phrase("13.5.", letraBold1));
            celd130.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130);

            PdfPCell celd131 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes en caso de que el SOCIO incumpla el presente contrato o vulnere "
            + "los derechos de CREA.", letraNormal));
            celd131.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131);

            PdfPCell celd130a = new PdfPCell(new Phrase("13.6.", letraBold1));
            celd130a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130a);

            PdfPCell celd131a = new PdfPCell(new Phrase("EL SOCIO será el responsable del uso y manipulación de las tarjetas solicitadas, así como de su seguridad y custodio.", letraNormal));
            celd131a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131a);

            PdfPCell celd130b = new PdfPCell(new Phrase("13.7.", letraBold1));
            celd130b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130b);

            PdfPCell celd131b = new PdfPCell(new Phrase("El plazo de vigencia de este contrato es indefinido, sin embargo, las partes podrán dar por finalizado en cualquier momento. En caso de que "
            + "sea solicitado por el socio deberá presentar su solicitud de cierre de cuenta en la Cooperativa, quien procederá a verificar que no tenga "
            + "obligaciones pendientes y enviará dentro de los términos normados internamente para conocimiento y aprobación del Consejo de Administración.", letraNormal));
            celd131b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131b);

            PdfPCell celd130c = new PdfPCell(new Phrase("13.8.", letraBold1));
            celd130c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130c);

            PdfPCell celd131c = new PdfPCell(new Phrase("El SOCIO con la firma de este contrato conoce y acepta que es su responsabilidad el manejo de su cuenta, productos y servicios financieros "
            + "que brinda la Cooperativa, así como se obliga a sujetarse y cumplir con los términos y condiciones que con su firma acepta.\n\n", letraNormal));
            celd131c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131c);

            var phrase3 = new Phrase();
            phrase3.Add(new Chunk("DÉCIMA CUARTA.- DEL REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.-", letraBold));
            phrase3.Add(new Chunk("Las  transacciones  serán  registradas por CREA, en la medida que operen sus procesos.\n\n", letraNormal));
            PdfPCell celd2a = new PdfPCell(new Phrase(phrase3));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2a.Colspan = 2;
            tsolIng.AddCell(celd2a);

            var phrase4 = new Phrase();
            phrase4.Add(new Chunk("DÉCIMA QUINTA.- LAVADO DE ACTIVOS.- ", letraBold));
            phrase4.Add(new Chunk("El SOCIO declara que todas las operaciones, trasferencias, transacciones enviadas y "
            + "recibidas provienen de origen lícito y de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o "
            + "tráfico ilícito de sustancias estupefacientes psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran "
            + "tipificados en el Código Orgánico Integral Penal. El SOCIO declara que tiene pleno y claro conocimiento de la normativa vigente que regula el "
            + "sigilo y las responsabilidades civiles y penales que se deriven del Lavado de Activos.\n\n", letraNormal));
            PdfPCell celd2b = new PdfPCell(new Phrase(phrase4));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2b.Colspan = 2;
            tsolIng.AddCell(celd2b);

            var phrase5 = new Phrase();
            phrase5.Add(new Chunk("DÉCIMA SEXTA: JURISDICCIÓN Y COMPETENCIA: ", letraBold));
            phrase5.Add(new Chunk("En el caso de controversias en la ejecución de este contrato, las partes renuncian fuero y domicilio y se someterán "
            + "expresamente a los jueces y tribunales competentes de la ciudad de " + sCiudad + ", provincia del " + sProvincia + " y al trámite establecido en la ley.\n\n\n\n", letraNormal));
            PdfPCell celd2c = new PdfPCell(new Phrase(phrase5));
            celd2c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2c.Colspan = 2;
            tsolIng.AddCell(celd2c);

            Doc.Add(tsolIng);

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario=" + dt.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }

            #region FIRMA IMPRIME
            var phraseF1 = new Phrase();
            phraseF1.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF1.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF1.Add(new Chunk(nombreUsuImprime.ToUpper() + "\n", letraNormal));
            phraseF1.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF1.Add(new Chunk(usuImpCargo.ToUpper() + "\n\n", letraNormal));
            PdfPCell celd32ab = new PdfPCell(new Phrase(phraseF1));
            celd32ab.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32ab.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd32ab);
            #endregion

            if (Apoderado == "3")
			{
                var phraseF2 = new Phrase();
                phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF2.Add(new Chunk("TITULAR   :  ", letraBold));
                phraseF2.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.               :  \n", letraBold));
                phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("APODERADO   :  ", letraBold));
                phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.               :  \n", letraBold));
                phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n", letraNormal));
                PdfPCell celd33a = new PdfPCell(new Phrase(phraseF2));
				celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
				celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
				tfirm.AddCell(celd33a);
			}
			else
			{
				if (Interdicto == "2")
				{
                    var phraseF3 = new Phrase();
                    phraseF3.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                    phraseF3.Add(new Chunk("TITULAR   :  ", letraBold));
                    phraseF3.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
                    phraseF3.Add(new Chunk("C.I.               :  \n", letraBold));
                    phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
                    phraseF3.Add(new Chunk("CURADOR      :  ", letraBold));
                    phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n\n", letraNormal));
                    phraseF3.Add(new Chunk("C.I.               :  \n", letraBold));
                    phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n", letraNormal));
                    PdfPCell celd33a = new PdfPCell(new Phrase(phraseF3));
					celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
					tfirm.AddCell(celd33a);
				}
				else
				{
					PdfPCell celd33a = new PdfPCell(new Phrase("\n\n\n\n ", letraNormal));
					celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
					celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
					tfirm.AddCell(celd33a);
				}
			}

            #region FIRMA IMPRIME
            var phraseF4 = new Phrase();
            phraseF4.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF4.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF4.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n", letraNormal));
            phraseF4.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF4.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["cargo"].ToString().ToUpper() + "\n\n", letraNormal));
            PdfPCell celd32a = new PdfPCell(new Phrase(phraseF4));
            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32a.Colspan = 2;
            tfirm.AddCell(celd32a);
            #endregion

            var phrase6 = new Phrase();
            phrase6.Add(new Chunk("\n\nDECLARACIÓN DE REGISTRO DE FIRMA:  \n\n", letraBold));
            phrase6.Add(new Chunk("Yo " + txtCliente.Text + " que en esta fecha " + sCiudad + ", " + sDia + "/" + sMes + "/" + sAnio + " al haber presentado la solicitud de admisión "
            + "como socio de la Cooperativa de Ahorro y Crédito “CREA” Ltda., declaro que la firma y rúbrica que constan en la solicitud de apertura de cuenta "
            + "y la que consta en esta suscripción será la que utilizaré dentro de las transacciones de depósito y retiro de dinero y más documentos que la "
            + "Cooperativa requiera sea suscrito por el compareciente, por cuanto es la que uso tanto en mis actos y contratos privados y públicos, y es igual a "
            + "la que consta en mi cédula de ciudadanía.\n\n", letraNormal));
            PdfPCell celd2d = new PdfPCell(new Phrase(phrase6));
            celd2d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2d.Colspan = 2;
            tfirm.AddCell(celd2d);

            if (Apoderado == "3")
            {
                var phraseF2 = new Phrase();
                phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF2.Add(new Chunk("TITULAR   :  ", letraBold));
                phraseF2.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.               :  \n", letraBold));
                phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("APODERADO   :  ", letraBold));
                phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.               :  \n", letraBold));
                phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n", letraNormal));
                PdfPCell celfirma1 = new PdfPCell(new Phrase(phraseF2));
                celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
                celfirma1.Colspan = 2;
                tfirm.AddCell(celfirma1);
            }
            else
            {
                if (Interdicto == "2")
                {
                    var phraseF3 = new Phrase();
                    phraseF3.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                    phraseF3.Add(new Chunk("TITULAR   :  ", letraBold));
                    phraseF3.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
                    phraseF3.Add(new Chunk("C.I.               :  \n", letraBold));
                    phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
                    phraseF3.Add(new Chunk("CURADOR      :  ", letraBold));
                    phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["NOMBRES_APOD_INTERDICTO"].ToString() + "\n\n", letraNormal));
                    phraseF3.Add(new Chunk("C.I.               :  \n", letraBold));
                    phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["CI_APOD_INTERDICTO"].ToString() + "\n", letraNormal));
                    PdfPCell celfirma1 = new PdfPCell(new Phrase(phraseF3));
                    celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celfirma1.Colspan = 2;
                    tfirm.AddCell(celfirma1);
                }
                else
                {
                    PdfPCell celfirma1 = new PdfPCell(new Phrase("\n\n\n\n ", letraNormal));
                    celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celfirma1.Colspan = 2;
                    tfirm.AddCell(celfirma1);
                }
            }

            string sFechaActual = System.DateTime.Now.ToString();

            Doc.Add(tfirm);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION CONTRATO INTERDICTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION CONTRATO INTERDICTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImprimirContratoIngresoNat(string stipocuenta, string sCanal, string codigoSucursal, string nombreUsuImprime, string usuImpCargo)
    {
        try
        {
            r2d2 r = new r2d2();
            char cValor = '0';
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrAperturaCtaNat_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraBoldN = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraBold1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);


            PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 100;
            tfinf8.HorizontalAlignment = 0;
            float[] widths8 = new float[] { .7f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfirm = new PdfPTable(2);
            tfirm.WidthPercentage = 100;
            tfirm.TotalWidth = page.Width - 100;
            tfirm.HorizontalAlignment = 1;
            //tfirm.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            float[] widthtfirm = new float[] { .7f, .7f };
            tfirm.SetWidths(widthtfirm);
            tfirm.SpacingAfter = 20f;


            string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
            string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
            string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

            ////----------------------------------------------------------------////

            sError = "";
            string sNombre, sID, sPVError;

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: DATOS SOCIOS GEN");
                return;
            }
            string scodigo_sucursal_cuenta = "";

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad, zona from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            //DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select (select ciudad from vimacoop.vista_lugares vl " +
            //                                                                  "where trim(vl.codigo_lugar) = trim(ag.codigo_pais || '-' || ag.codigo_provincia || '-' || ag.codigo_ciudad || '-' || ag.codigo_parroquia)) as ciudad, " +
            //                                                                  "(select ciudad from vimacoop.vista_lugares vl " +
            //                                                                  "where trim(vl.codigo_lugar) = trim(ag.codigo_pais || '-' || ag.codigo_provincia || '-' || ag.codigo_ciudad || '-' || ag.codigo_parroquia)) as zona " +
            //                                              "from VIMACOOP.sifv_agencias ag " +
            //                                              "where ag.codigo_agencia = " + objUse.SCodSuc, out sError));

            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
            string sProvincia = d1.Tables[0].Rows[0]["zona"].ToString();

            if (stipocuenta == "ME") // MENOR
            {
                //DataSet SucCuenta = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_sucursal from socios where codigo_socio in ( " +
                //                                                                 "select cod_menor_Edad from capta_cuentas_socios where codigo_producto = " + lblCodProdAhorro.Text + " and cuen_numero_cuenta = " + lblCuentaAhorro.Text + ")", out sError));
                DataSet SucCuenta = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_sucursal from v_datos_socios where codigo_socio = " + txtSocio.Text, out sError));

                if (sError.Length == 0)
                {
                    if (SucCuenta.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe informacion del codigo del Menor de Edad.<br>" +
                                                  "Sucursal: " + SucCuenta.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                        return;
                    }
                    else
                    {
                        scodigo_sucursal_cuenta = SucCuenta.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError + " ERROR :  CUENTA" + lblCuentaAhorro.Text + " PRODUCTO ; " + lblCodProdAhorro.Text, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS MENOR DE EDAD");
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
                scodigo_sucursal_cuenta = codigoSucursal;
            }


            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
            //                                                                + "from sifv_usuarios_sistema where codigo_sucursal = " + dt.Tables[0].Rows[0]["sucursal_origen"].ToString()
            //                                                                + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                "where v.codigo_ventanilla = " + codigoSucursal + " union " +
                                                                "select  " + codigoSucursal + " codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + codigoSucursal + " ) > 0 then  '%JEFE DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                "end and estado = 'A'", out sError));

            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                              "Sucursal: " + codigoSucursal);
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : JEFE DE AGENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtInfCtas = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                    txtSocio.Text, out sNombre, out sID, out sPVError, out sError);

            #region //Cabecera Contrato Per.Natural
            PdfPTable tCabPerNat = new PdfPTable(7);
            tCabPerNat.WidthPercentage = 100;
            tCabPerNat.TotalWidth = page.Width - 100;
            tCabPerNat.HorizontalAlignment = 0;
            float[] widtCabPerNat = new float[] { .2f, .08f, .05f, .08f, .05f, .1f, .1f };
            tCabPerNat.SetWidths(widtCabPerNat);
            tCabPerNat.SpacingAfter = 08f;
            tCabPerNat.SpacingAfter = 08f;

            PdfPCell cCabPN0a = new PdfPCell(new Phrase("CONTRATO DE APERTURA DE CUENTA DE AHORROS COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.\n", letravalorPat));
            cCabPN0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cCabPN0a.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0a.Colspan = 7;
            tCabPerNat.AddCell(cCabPN0a);


            PdfPCell cCabPN = new PdfPCell(new Phrase("PRODUCTO", letraBold));
            cCabPN.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN.HorizontalAlignment = Element.ALIGN_CENTER;
            tCabPerNat.AddCell(cCabPN);

            PdfPCell cCabPN0 = new PdfPCell(new Phrase("TIPO SOCIO", letraBold));
            cCabPN0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN0.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0.Colspan = 4;
            tCabPerNat.AddCell(cCabPN0);

            PdfPCell cCabPN1 = new PdfPCell(new Phrase("CONDICIÓN DE FIRMA", letraBold));
            cCabPN1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN1.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN1.Colspan = 2;
            tCabPerNat.AddCell(cCabPN1);

            PdfPCell cCabPN2 = new PdfPCell(new Phrase("AHORROS VISTA", letraNormal));
            cCabPN2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN2.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN2);

            PdfPCell cCabPN3 = new PdfPCell(new Phrase("PERSONA NATURAL", letraNormal));
            cCabPN3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN3.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN3);

            PdfPCell cCabPN4 = new PdfPCell(new Phrase("  X ", letravalorPat));
            cCabPN4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN4.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN4);

            PdfPCell cCabPN5 = new PdfPCell(new Phrase("PERSONA JURÍDICA", letraNormal));
            cCabPN5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN5.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN5);

            PdfPCell cCabPN6 = new PdfPCell(new Phrase(" ", letraNormal));
            cCabPN6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN6.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN6);

            PdfPCell cCabPN7 = new PdfPCell(new Phrase("INDIVIDUAL", letraNormal));
            cCabPN7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN7.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN7);

            for (int i = 0; i < dtInfCtas.Tables[0].Rows.Count; i++)
            {
                if (dtInfCtas.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString() == lblCuentaAhorro.Text && dtInfCtas.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == lblCodProdAhorro.Text)
                {
                    if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[i]["TIPO_FIRM_CODIGO"].ToString()) == 3)
                    {
                        PdfPCell cCabPN8 = new PdfPCell(new Phrase("            X ", letravalorPat));
                        cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabPerNat.AddCell(cCabPN8);
                    }
                    else
                    {
                        PdfPCell cCabPN8 = new PdfPCell(new Phrase(" ", letraNormal));
                        cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabPerNat.AddCell(cCabPN8);
                    }
                }
            }

            PdfPCell cCabPN9 = new PdfPCell(new Phrase("NOMBRES Y APELLIDOS O RAZON SOCIAL", letraNormal));
            cCabPN9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN9.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN9);

            PdfPCell cCabPN10 = new PdfPCell(new Phrase(txtCliente.Text, letraNormal));
            cCabPN10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN10.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN10.Colspan = 4;
            tCabPerNat.AddCell(cCabPN10);

            PdfPCell cCabPN11 = new PdfPCell(new Phrase("INDISTINTA", letraNormal));
            cCabPN11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN11.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN11);

            for (int i = 0; i < dtInfCtas.Tables[0].Rows.Count; i++)
            {
                if (dtInfCtas.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString() == lblCuentaAhorro.Text && dtInfCtas.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == lblCodProdAhorro.Text)
                {
                    if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[i]["TIPO_FIRM_CODIGO"].ToString()) == 2)
                    {
                        PdfPCell cCabPN12 = new PdfPCell(new Phrase("            X ", letravalorPat));
                        cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabPerNat.AddCell(cCabPN12);
                    }
                    else
                    {
                        PdfPCell cCabPN12 = new PdfPCell(new Phrase("  ", letraNormal));
                        cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabPerNat.AddCell(cCabPN12);
                    }
                }
            }

            PdfPCell cCabPN13 = new PdfPCell(new Phrase("NÚMERO DE CUENTA", letraNormal));
            cCabPN13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN13.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN13);

            PdfPCell cCabPN14 = new PdfPCell(new Phrase(lblCuentaAhorro.Text, letraNormal));
            cCabPN14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN14.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN14.Colspan = 4;
            tCabPerNat.AddCell(cCabPN14);

            PdfPCell cCabPN15 = new PdfPCell(new Phrase("CONJUNTA", letraNormal));
            cCabPN15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN15.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN15);

            for (int i = 0; i < dtInfCtas.Tables[0].Rows.Count; i++)
            {
                if (dtInfCtas.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString() == lblCuentaAhorro.Text && dtInfCtas.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == lblCodProdAhorro.Text)
                {
                    if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[i]["TIPO_FIRM_CODIGO"].ToString()) == 1)
                    {
                        PdfPCell cCabPN16 = new PdfPCell(new Phrase("            X ", letravalorPat));
                        cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabPerNat.AddCell(cCabPN16);
                    }
                    else
                    {
                        PdfPCell cCabPN16 = new PdfPCell(new Phrase("  ", letraNormal));
                        cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabPerNat.AddCell(cCabPN16);
                    }
                }
            }
            PdfPCell cCabPN17 = new PdfPCell(new Phrase("TIPO DE CUENTA", letraNormal));
            cCabPN17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN17.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN17);

            if (stipocuenta.Equals("PR"))
            {
                PdfPCell cCabPN18 = new PdfPCell(new Phrase("PRINCIPAL", letraNormal));
                cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN18.Colspan = 4;
                tCabPerNat.AddCell(cCabPN18);
            }
            else
            {
                if (stipocuenta.Equals("ME"))
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("MENOR", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
                else
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("OTRO", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
            }

            PdfPCell cCabPN19 = new PdfPCell(new Phrase("FIRMA DE REPRESENTANTE", letraNormal));
            cCabPN19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN19.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN19.Rowspan = 2;
            tCabPerNat.AddCell(cCabPN19);

            for (int i = 0; i < dtInfCtas.Tables[0].Rows.Count; i++)
            {
                if (dtInfCtas.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString() == lblCuentaAhorro.Text && dtInfCtas.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString() == lblCodProdAhorro.Text)
                {
                    if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[i]["TIPO_FIRM_CODIGO"].ToString()) == 4)
                    {
                        PdfPCell cCabPN20 = new PdfPCell(new Phrase(new Phrase("            X ", letravalorPat)));
                        cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                        cCabPN20.Rowspan = 2;
                        tCabPerNat.AddCell(cCabPN20);
                    }
                    else
                    {
                        PdfPCell cCabPN20 = new PdfPCell(new Phrase(" ", letraNormal));
                        cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                        cCabPN20.Rowspan = 2;
                        tCabPerNat.AddCell(cCabPN20);
                    }
                }
            }

            PdfPCell cCabPN21 = new PdfPCell(new Phrase("CANAL", letraNormal));
            cCabPN21.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN21.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN21);

            PdfPCell cCabPN22 = new PdfPCell(new Phrase(sCanal, letraNormal));
            cCabPN22.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN22.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN22.Colspan = 4;
            tCabPerNat.AddCell(cCabPN22);

            PdfPCell cCabPN23 = new PdfPCell(new Phrase(" ", letraNormal));
            cCabPN23.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN23.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN19);

            Doc.Add(tCabPerNat);
            #endregion


            if (lblTipoCuenta.Text.Equals("PR") || lblTipoCuenta.Text.Trim().Length == 0)
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio + ", comparecen a la celebración "
                + "del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante “La Cooperativa o CREA”, "
                + "debidamente representada por el funcionario autorizado que comparece a suscribir este instrumento; y, por otra parte, comparece " + txtCliente.Text
                + " con cédula de ciudadanía número " + txtCedula.Text + " en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser "
                + "denominadas como “Las partes” quienes libre y voluntariamente suscriben el presente contrato y aceptan las condiciones que este instrumento "
                + "contiene al tenor de las siguientes cláusulas:\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }
            else
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., "
                + "en adelante “La Cooperativa o CREA” , debidamente representado por el funcionario autorizado que comparece a suscribir este documento; y, por otra parte comparece " + txtCliente.Text
                + " con cédula de ciudadanía número " + txtCedula.Text + " en calidad de representante legal del menor de edad " + lblCuenNombreBene.Text + " conforme se justifica con la documentación que se adjunta, "
                + "quien en adelante se denominará como “El Socio”  o “Titular”. Los comparecientes  de forma conjunta podrán ser denominadas como “Las partes” "
                + "quienes libre y voluntariamente suscriben el presente contrato al tenor de las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }


            var phrase0 = new Phrase();
            phrase0.Add(new Chunk("PRIMERA: APERTURA DE LA CUENTA DE AHORROS: ", letraBold));
            phrase0.Add(new Chunk("El SOCIO después de cumplir con todos los requisitos legales exigidos por la normativa vigente,  solicita a CREA la apertura de una cuenta de ahorros " + sCanal + " por lo que, "
            + "la Cooperativa después de verificar que los requisitos sean cumplidos y con la información entregada por el socio procede aperturar la cuenta de ahorros No."
            + codigoSucursal.PadLeft(3, cValor) + "-" + lblCodProdAhorro.Text.PadLeft(3, cValor) + "-" + lblCuentaAhorro.Text
            + ", en dólares americanos moneda legalmente establecida en el Ecuador a nombre del “SOCIO TITULAR”. En el supuesto de que "
            + " el SOCIO solicite la apertura de una cuenta adicional conoce y acepta que se sujetará a las mismas condiciones "
            + "y términos de este instrumento.\n\n", letraNormal));
            PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1a.Colspan = 2;
            tsolIng.AddCell(celd1a);


            var phrase1 = new Phrase();
            phrase1.Add(new Chunk("SEGUNDA: OBLIGACIONES DEL TITULAR: ", letraBold));
            phrase1.Add(new Chunk("Es obligación del Socio, titular de la cuenta de ahorros cumplir con todos los términos del presente contrato de apertura de cuenta, "
            + "así como las condiciones y uso de la misma; por tanto, no podrá alegar falta de conocimiento o consentimiento en caso de existir reclamos posteriores.\n\n", letraNormal));
            PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 2;
            tsolIng.AddCell(celd2);


            var phrase2 = new Phrase();
            phrase2.Add(new Chunk("TERCERA: OBLIGACIONES DE LA COOPERATIVA: ", letraBold));
            phrase2.Add(new Chunk("Son obligaciones de la Cooperativa las siguientes: ", letraNormal));
            PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("3.1.", letraBold1));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Tener disponibilidad inmediata de los valores depositados en la cuenta del SOCIO, excepto si los valores se encuentran "
            + "bloqueados por orden de la autoridad competente o del socio titular. Así mismo en caso de estar en horarios extendidos, diferidos o feriados el socio conoce "
            + "y acepta que se sujetará a las condiciones de montos máximos de retiros establecidos por la Cooperativa. ", letraNormal));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("3.2.", letraBold1));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("En caso de existencia de billetes falsificados, el SOCIO debe, obligatoriamente, llenar el respectivo formulario de "
            + "especies falsificadas emitido por el Banco Central del Ecuador; por lo que, solo podrá tener disponibilidad de aquellos billetes que sean ratificados como "
            + "legítimos. El socio conoce y acepta que en caso de ser detectado falso un billete no será devuelto.", letraNormal));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("3.3.", letraBold1));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Dar atención al SOCIO por medio de sus oficinas de acuerdo con los horarios que la Cooperativa CREA mantiene publicados físicamente "
            + "en sus agencias o por medio de sus canales electrónicos. El socio conoce que los horarios pueden ser sujetos a modificaciones en caso de "
            + "feriados o días festivos, sin embargo, podrá informarse en la página oficial de la Cooperativa o por medio de sus redes sociales.", letraNormal));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("3.4.", letraBold1));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("La Cooperativa se reserva el derecho de establecer montos máximos para retiros en los horarios diferidos o extendidos. De igual forma, "
            + "todas las transacciones, tanto de depósitos como de retiros, se contabilizarán y registrarán, para todos los efectos, con la fecha que se dispone "
            + "en las Resoluciones emitidas por la Junta de Regulación y Política Monetaria y Financiera; y, además, por la Superintendencia de Economía Popular y Solidaria.", letraNormal));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11);

            PdfPCell celd10a = new PdfPCell(new Phrase("3.5.", letraBold1));
            celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10a);

            PdfPCell celd11a = new PdfPCell(new Phrase("La tasa de interés para los depósitos de ahorro será fijada por la Administración de la Cooperativa, de acuerdo con las disposiciones de la "
            + "ley y las regulaciones de los Órganos de control. Las tasas de interés vigentes que la Cooperativa pagará a sus socios serán difundidas por "
            + "medios de sus canales electrónicos oficiales o por medio del personal que se encuentra en las oficinas, por lo que, el socio con la firma del "
            + "presente contrato declara que fueron informadas y aceptadas.\n\n", letraNormal));
            celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11a);

            PdfPCell celd12 = new PdfPCell(new Phrase("CUARTA: COSTOS DE SERVICIOS:", letraBold));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("4.1.", letraBold1));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones y políticas establecidas, según el caso, el valor de los servicios "
            + "que se derivan de este instrumento, los mismos que serán informados al socio.  El SOCIO conoce y autoriza que la Cooperativa proceda a "
            + "debitar automáticamente de su cuenta los valores de los servicios o productos que sean legales y determinados por la ley ecuatoriana.", letraNormal));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("4.2.", letraBold1));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("En aquellos casos en que así lo establezca la normativa vigente, el Socio podrá informarse de las modificaciones y establecimientos de "
            + "nuevas tasas de interés, de las nuevas tarifas por servicios y en general de cualquier otro costo asociado al servicio de la cuenta de ahorros a "
            + "través de la publicación de la Cooperativa por medio de su página web www.crea.fin.ec, medios digitales o directamente en sus oficinas.", letraNormal));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd16);

            PdfPCell celd19 = new PdfPCell(new Phrase("4.3.", letraBold1));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("El socio conoce que las tarifas divulgadas por la Cooperativa serán de inmediata aplicación en las operaciones derivadas de sus peticiones.", letraNormal));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("4.4.", letraBold1));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase("Todas las notificaciones y comunicaciones que la Cooperativa entregue al SOCIO en virtud y ejecución del presente contrato podrán "
            + "efectuarse por cualquier medio que sea considerado válido, incluido entre otros la información pública que consta en la página web "
            + "www.crea.fin.ec, o mediante el envío de mensajes al correo electrónico designado como principal por el socio, por telefonía celular, por call "
            + "center, agencias o redes sociales oficiales de la Entidad.  Para este efecto el socio conoce y autoriza que se considere su domicilio, dirección "
            + "de correo electrónico y teléfono celular registrados en la Cooperativa como válidos hasta que, la Cooperativa no haya recibido instrucciones "
            + "del socio indicando la modificación o actualización de datos personales como domicilio, teléfono o dirección de correo electrónico.\n\n", letraNormal));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("QUINTA: AUTORIZACIONES EXPRESAS QUE RIGEN ESTE CONTRATO:", letraBold));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;
            tsolIng.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase("5.1.", letraBold1));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa CREA a debitar de forma automática de su cuenta de ahorros la cantidad que, por concepto de cualquier "
            + "tipo de obligaciones crediticias directas o indirectas, vencidas o declaradas de plazo vencido, tenga o llegare a contraer con la Cooperativa, "
            + "debiendo la Cooperativa presentar los documentos de respaldo de las cantidades debitadas y adeudadas.", letraNormal));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase("5.2.", letraBold1));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("El SOCIO autoriza a la Cooperativa CREA a realizar llamadas o visitas en su domicilio para fines comerciales, financieros, publicitarios, "
            + "cobros y todo cuanto requiera, por lo que el SOCIO registra sus datos personales y consiente para que la Cooperativa pueda usar los mismos "
            + "ya sea de forma directa o por medio de su call center.", letraNormal));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("5.3.", letraBold1));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("EL SOCIO autoriza para que, en caso de ser deudor directo o indirecto, la Cooperativa CREA pueda realizar la gestión de cobranza en su "
            + "domicilio o lugar de trabajo a fin de que sea notificado con el requerimiento de pago de la obligación.", letraNormal));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase("5.4.", letraBold1));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("El SOCIO autoriza y conoce que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como "
            + "movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica.", letraNormal));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31);

            PdfPCell celd30a = new PdfPCell(new Phrase("5.5.", letraBold1));
            celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30a);

            PdfPCell celd31a = new PdfPCell(new Phrase("Las demás que se establecen en este contrato.\n\n", letraNormal));
            celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31a);

            PdfPCell celd32 = new PdfPCell(new Phrase("SEXTA: USO DE APLICATIVO MÓVIL Y WEB:", letraBold));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tsolIng.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase("6.1.", letraBold1));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd33);

            PdfPCell celd34 = new PdfPCell(new Phrase("El SOCIO al momento de iniciar sus actividades e interacciones financieras con la Cooperativa CREA adquiere todos los beneficios que "
            + "esta presta, uno de ellos es el beneficio del uso de la aplicación móvil y web transaccional, por lo que, el SOCIO conoce y acepta que es "
            + "única y exclusiva responsabilidad del titular de la cuenta mantener las seguridades adecuadas para el uso y manipulación de los mismos.", letraNormal));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd34);

            PdfPCell celd35 = new PdfPCell(new Phrase("6.2.", letraBold1));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd35);

            PdfPCell celd36 = new PdfPCell(new Phrase("El SOCIO declara que todos los actos realizados desde la Web transaccional o App móvil será de su absoluta responsabilidad debiendo "
            + "custodiar y cuidar el acceso de sus contraseñas, así como teléfono celular y correo electrónico.", letraNormal));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("6.3.", letraBold1));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase("El SOCIO declara que tanto el número de celular, así como el correo electrónico registrados en la Cooperativa son de su titularidad y declara "
            + "que utiliza, revisa y monitorea, por lo tanto, toda orden que sea aceptada por estos medios se entenderá que fue realizada por el SOCIO directamente.", letraNormal));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd38);

            PdfPCell celd39 = new PdfPCell(new Phrase("6.4.", letraBold1));
            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd39);

            PdfPCell celd40 = new PdfPCell(new Phrase("En caso de que el SOCIO mantenga una cuenta conjunta y descargue los aplicativos móviles o web, conoce y declara que toda transacción "
            + "o acción realizada será responsabilidad de la persona quien descargue el aplicativo; por lo tanto, EL SOCIO será el único responsable de "
            + "administrar o bloquear los ingresos electrónicos; en virtud de eso, libera a la Cooperativa CREA de cualquier responsabilidad legal.", letraNormal));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd40);

            PdfPCell celd41 = new PdfPCell(new Phrase("6.5.", letraBold1));
            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd41);

            PdfPCell celd42 = new PdfPCell(new Phrase("El SOCIO declara que, en caso de que la cuenta sea de un menor de edad, es responsabilidad del representante legal el uso y manipulación "
            + "de los canales electrónicos, así como será responsable de los efectos que esta interacción u ordenes genere.", letraNormal));
            celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd42);

            PdfPCell celd43 = new PdfPCell(new Phrase("6.6", letraBold1));
            celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd43);

            PdfPCell celd44 = new PdfPCell(new Phrase("Al utilizar los servicios electrónicos, el SOCIO conoce que las interacciones por internet nunca serán totalmente privadas ni seguras, y que "
            + "el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las medidas de seguridad "
            + "necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace responsable por cualquier virus o daño "
            + "informático o tecnológico que se pudiera presentar en el transcurso de la manipulación de los servicios electrónicos.", letraNormal));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd44);

            PdfPCell celd47 = new PdfPCell(new Phrase("6.7.", letraBold1));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("CREA no se responsabiliza por la compatibilidad del equipo que use el SOCIO para ingresar a los servicios electrónicos, ni por los gastos "
            + "asociados con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas, así como tampoco se responsabiliza sobre el "
            + "proveedor de internet ni la disponibilidad del mismo.", letraNormal));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("6.8.", letraBold1));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd49);

            PdfPCell celd50 = new PdfPCell(new Phrase("CREA no será responsable directa, indirectamente ni aun solidariamente por la información, las instrucciones, configuraciones y registros "
            + "incorrectos que el SOCIO entregue o realice.", letraNormal));
            celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd50);

            PdfPCell celd51 = new PdfPCell(new Phrase("6.9.", letraBold1));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd51);

            PdfPCell celd52 = new PdfPCell(new Phrase("El SOCIO acepta y comprende que la Cooperativa CREA depende de la información que el SOCIO de a conocer, por lo que autoriza a "
            + "tomar acción a partir de toda instrucción que provenga del usuario y contraseña registrado en sus aplicaciones virtuales como web o aplicación móvil.", letraNormal));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd52);

            PdfPCell celd53 = new PdfPCell(new Phrase("6.10.", letraBold1));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd53);

            PdfPCell celd54 = new PdfPCell(new Phrase("Es obligación del SOCIO tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraNormal));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd54);

            PdfPCell celd55 = new PdfPCell(new Phrase("6.11.", letraBold1));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd55);

            PdfPCell celd56 = new PdfPCell(new Phrase("El SOCIO debe cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraNormal));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd56);

            PdfPCell celd57 = new PdfPCell(new Phrase("6.12.", letraBold1));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd57);

            PdfPCell celd58 = new PdfPCell(new Phrase("El SOCIO debe custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o token, que permitan el "
            + "acceso y uso de los servicios electrónicos; siendo de exclusiva responsabilidad del SOCIO los efectos que puedan ocasionar el acceso a su "
            + "usuario, contraseña, clave y o código de seguridad por parte de terceros.", letraNormal));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd58);

            PdfPCell celd59 = new PdfPCell(new Phrase("6.13.", letraBold1));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59);

            PdfPCell celd60 = new PdfPCell(new Phrase("El SOCIO debe informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados en los canales electrónicos "
            + "fueron o pudieron estar comprometidos, extraviados, sustraídos o vulnerados. De la misma manera, en caso de pérdida o hurto de la "
            + "contraseña EL SOCIO tiene la obligación de informar inmediatamente a CREA de forma escrita o directamente en las oficinas que su ID y "
            + "o contraseña ha sido usada indebidamente, hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación "
            + "suspenderá, sin responsabilidad de ningún tipo, cualquier instrucción o transacción que haya recibido con el usuario del ID y contraseñas "
            + "reportadas.", letraNormal));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60);

            PdfPCell celd59a = new PdfPCell(new Phrase("6.14.", letraBold1));
            celd59a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59a);

            PdfPCell celd60a = new PdfPCell(new Phrase("En caso de que el SOCIO necesite asesoría relacionada con reclamos o servicios electrónicos deberá comunicarse al call center 075005500 "
            + "para que le transfieran con un técnico inmediatamente; caso contrario, podrá acercarse a cualquiera de las oficinas de CREA para superar "
            + "cualquier consulta o inconveniente.", letraNormal));
            celd60a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60a);

            PdfPCell celd59b = new PdfPCell(new Phrase("6.15.", letraBold1));
            celd59b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59b);

            PdfPCell celd60b = new PdfPCell(new Phrase("Para información adicional sobre CREA, el SOCIO puede acercarse a cualquiera de sus oficinas o interactuar por medio de la página web: "
            + "www.crea.fin.ec, así como sus canales oficiales.\n\n", letraNormal));
            celd60b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60b);

            PdfPCell celd61 = new PdfPCell(new Phrase("SÉPTIMA: ACEPTACIÓN Y CONDICIONES:", letraBold));
            celd61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
            celd61.Colspan = 2;
            tsolIng.AddCell(celd61);

            PdfPCell celd62 = new PdfPCell(new Phrase("7.1.", letraBold1));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd62);

            PdfPCell celd63 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de contacto, el SOCIO acepta que tiene la "
            + "obligación de notificar a CREA inmediatamente. En caso de que no actualice sus datos o registre cambios, el SOCIO entiende y acepta que "
            + "las comunicaciones y notificaciones enviadas por CREA serán consideradas como enviadas directamente al SOCIO bajo su estricta responsabilidad.", letraNormal));
            celd63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd63);

            PdfPCell celd64 = new PdfPCell(new Phrase("7.2.", letraBold1));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd64);

            PdfPCell celd65 = new PdfPCell(new Phrase("El SOCIO declara que la información proporcionada en la solicitud de apertura de cuenta de ahorros es correcta y verdadera; y, autoriza a "
            + "la Cooperativa para que verifique y valide en cualquier momento.", letraNormal));
            celd65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd65);

            PdfPCell celd66 = new PdfPCell(new Phrase("7.3.", letraBold1));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd66);

            PdfPCell celd67 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa a proceder con el cierre de la(s) cuenta (s) en caso de que su información sea falsa o carezca de "
            + "requisito legal, por lo que, conoce que la Cooperativa podrá iniciar las acciones legales pertinentes sin responsabilidad de la información proporcionada por el SOCIO.", letraNormal));
            celd67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd67);

            PdfPCell celd68 = new PdfPCell(new Phrase("7.4.", letraBold1));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd68);

            PdfPCell celd69 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa para que efectúe todas las indagaciones que  deba  realizar para comprobar el origen de  los fondos "
            + "que mantenga el SOCIO en depósito, inversión o cualquier transacción; así como también, el destino dado a los financiamientos "
            + "obtenidos de la Cooperativa; además autoriza a las autoridades de la Cooperativa a realizar el análisis y verificación que consideren "
            + "pertinentes e informar de manera inmediata y documentada a la UAFE, Superintendencia de Economía Popular y Solidaria o a cualquier "
            + "autoridad competente en casos de investigación o cuando se detectare sobre las transacciones financieras, depósitos, captaciones, etc., que "
            + "efectúe, movimientos inusuales o sospechosos.", letraNormal));
            celd69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd69);

            PdfPCell celd70 = new PdfPCell(new Phrase("7.5.", letraBold1));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd70);

            PdfPCell celd71 = new PdfPCell(new Phrase("EL SOCIO autoriza a CREA o al funcionario (s) que la Cooperativa designe para que se proceda a comprobar la información "
            + "proporcionada y valide cuantas veces sea oportuno por los canales que considere adecuados.", letraNormal));
            celd71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd71.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase("7.6.", letraBold1));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72);

            PdfPCell celd73 = new PdfPCell(new Phrase("EL SOCIO autoriza a consultar las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, a fin de conocer "
            + "acerca de su desempeño como deudor.", letraNormal));
            celd73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73);

            PdfPCell celd72a = new PdfPCell(new Phrase("7.7.", letraBold1));
            celd72a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72a);

            PdfPCell celd73a = new PdfPCell(new Phrase("EL SOCIO autoriza a realizar un análisis y la verificación que sea pertinente sobre su información personal o "
            + "financiera registrada en la Cooperativa.", letraNormal));
            celd73a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73a);

            PdfPCell celd72b = new PdfPCell(new Phrase("7.8.", letraBold1));
            celd72b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72b);

            PdfPCell celd73b = new PdfPCell(new Phrase("El SOCIO conoce que la Cooperativa mantiene un valor de cupo para realizar transacciones en las plataformas digitales, sin embargo, en "
            + "caso de necesitar ampliar el cupo transaccional EL SOCIO deberá realizar una solicitud en cualquiera de las agencias de CREA.", letraNormal));
            celd73b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73b);

            PdfPCell celd72c = new PdfPCell(new Phrase("7.9.", letraBold1));
            celd72c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72c);

            PdfPCell celd73c = new PdfPCell(new Phrase("En caso de que el SOCIO solicite una cuenta adicional, conoce y acepta que las condiciones de la apertura de cuenta principal serán las "
            + "mismas que se apliquen a la cuenta adicional.", letraNormal));
            celd73c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73c);

            PdfPCell celd72sep = new PdfPCell(new Phrase("7.10.", letraBold1));
            celd72sep.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep);

            PdfPCell celd72sep1 = new PdfPCell(new Phrase("El socio conoce y acepta que, en caso de fallecimiento, la cooperativa entregará los haberes que le correspondan, por cualquier concepto, "
            + "a sus herederos de conformidad con lo dispuesto en el Código Civil y cumpliendo la asignación efectuada por autoridad competente o podrá "
            + "aceptar que sea sustituido por uno de los herederos conforme los requisitos estatutarios de la Cooperativa CREA, mismos que el socio declara conocer. \n\n", letraNormal));
            celd72sep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep1);

            PdfPCell celd74 = new PdfPCell(new Phrase("OCTAVA: RESPONSABILIDADES DEL SOCIO.-", letraBold));
            celd74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 2;
            tsolIng.AddCell(celd74);

            PdfPCell celd75 = new PdfPCell(new Phrase("8.1.", letraBold1));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd75);

            PdfPCell celd76 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que están diseñados siguiendo los parámetros e instrucciones establecidos.", letraNormal));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd76);

            PdfPCell celd77 = new PdfPCell(new Phrase("8.2.", letraBold1));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd77);

            PdfPCell celd78 = new PdfPCell(new Phrase("Poner en conocimiento de CREA la dirección de correo electrónico y el número de teléfono celular, que declara y acepta serán los únicos "
            + "medios autorizados para recibir notificaciones, cambios de contraseña, códigos token y todas las demás alertas que se desprendan de la "
            + "utilización de los servicios electrónicos. En caso de cambiar el correo electrónico o el número de teléfono celular que ha sido "
            + "proporcionado a CREA, el SOCIO es responsable de acercarse a las agencias de CREA para notificar los cambios.", letraNormal));
            celd78.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd78);

            PdfPCell celd79 = new PdfPCell(new Phrase("8.3.", letraBold1));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd79);

            PdfPCell celd80 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos o físicos por los menores de edad sin la autorización de "
            + "los padres, representantes, tutores legales o quien ejerza la patria potestad o custodia del menor, pues el SOCIO acepta que es su "
            + "responsabilidad velar por los intereses de los menores de edad.", letraNormal));
            celd80.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd80);

            PdfPCell celd81 = new PdfPCell(new Phrase("8.4.", letraBold1));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd81);

            PdfPCell celd82 = new PdfPCell(new Phrase("CREA no se responsabiliza de la información o acciones ejecutadas por los representantes de las personas naturales o jurídicas.", letraNormal));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd82);

            PdfPCell celd83 = new PdfPCell(new Phrase("8.5.", letraBold1));
            celd83.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83);

            PdfPCell celd84 = new PdfPCell(new Phrase("El SOCIO es el único responsable de entregar la información correcta a CREA entendiendo de que en caso de ser falsa la información, CREA "
            + "está en su pleno derecho de anular y cerrar la cuenta de ahorros.", letraNormal));
            celd84.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84);

            PdfPCell celd83a = new PdfPCell(new Phrase("8.6.", letraBold1));
            celd83a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83a);

            PdfPCell celd84a = new PdfPCell(new Phrase("El SOCIO es el único responsable del manejo de la cuenta de ahorros aperturada, sin embargo, autoriza a CREA para que ejecute todas las "
            + "acciones de diligencia debida que sean necesarias para validar la misma.", letraNormal));
            celd84a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84a);

            PdfPCell celd83b = new PdfPCell(new Phrase("8.7.", letraBold1));
            celd83b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83b);

            PdfPCell celd84b = new PdfPCell(new Phrase("El socio es el único responsable de las autorizaciones que entregue a terceros para realizar actos o solicitudes en su cuenta.", letraNormal));
            celd84b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84b);

            PdfPCell celd83c = new PdfPCell(new Phrase("8.8.", letraBold1));
            celd83c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83c);

            PdfPCell celd84c = new PdfPCell(new Phrase("En caso de registrar firmas indistintas o conjuntas el SOCIO conoce y acepta que es de responsabilidad exclusiva de los socios el manejo y "
            + "buen uso de los productos financieros, aplicativos electrónicos y móviles por lo que, el socio acepta que la COOPERATIVA no será "
            + "responsable por los movimientos o instrucciones que realicen.\n\n", letraNormal));
            celd84c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84c);

            PdfPCell celd85 = new PdfPCell(new Phrase("NOVENA: DERECHOS DE CREA", letraBold));
            celd85.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd85.HorizontalAlignment = Element.ALIGN_LEFT;
            celd85.Colspan = 2;
            tsolIng.AddCell(celd85);

            PdfPCell celd86 = new PdfPCell(new Phrase("9.1.", letraBold1));
            celd86.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd86.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd86);

            PdfPCell celd87 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas.", letraNormal));
            celd87.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd87.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd87);

            PdfPCell celd88 = new PdfPCell(new Phrase("9.2.", letraBold1));
            celd88.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd88.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd88);

            PdfPCell celd89 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el SOCIO pueda realizar por día.\n\n", letraNormal));
            celd89.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd89);

            PdfPCell celd90 = new PdfPCell(new Phrase("DÉCIMA: OBLIGACIONES DE CREA", letraBold));
            celd90.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd90.HorizontalAlignment = Element.ALIGN_LEFT;
            celd90.Colspan = 2;
            tsolIng.AddCell(celd90);

            PdfPCell celd91 = new PdfPCell(new Phrase("10.1.", letraBold1));
            celd91.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd91.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd91);

            PdfPCell celd92 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución de aquellas instrucciones que el SOCIO efectúe con el "
            + "cumplimiento de los requerimientos establecidos en el sistema salvo que, por razones de seguridad y causas ajenas de CREA, no puedan realizarse.", letraNormal));
            celd92.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd92.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd92);

            PdfPCell celd93 = new PdfPCell(new Phrase("10.2.", letraBold1));
            celd93.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd93);

            PdfPCell celd94 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del SOCIO cuando sea por: a) Solicitud del titular. b) Petición de la autoridad judicial "
            + "competente, c) Para completar las transferencias, d) Si el SOCIO autoriza a un tercero o e) Cuando la Cooperativa requiera a fin de iniciar "
            + "trámites judiciales y para gestiones de cobranza.", letraNormal));
            celd94.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd94);

            PdfPCell celd95 = new PdfPCell(new Phrase("10.3.", letraBold1));
            celd95.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd95);

            PdfPCell celd96 = new PdfPCell(new Phrase("Mantendrá todas las medidas de seguridad que sean necesarias para reducir los riesgos de la manipulación de los servicios electrónicos.\n\n", letraNormal));
            celd96.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd96);

            PdfPCell celd99 = new PdfPCell(new Phrase("DÉCIMA PRIMERA: DE LAS TRANSFERENCIAS.-", letraBold));
            celd99.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd99.HorizontalAlignment = Element.ALIGN_LEFT;
            celd99.Colspan = 2;
            tsolIng.AddCell(celd99);

            PdfPCell celd100 = new PdfPCell(new Phrase("11.1.", letraBold1));
            celd100.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd100.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd100);

            PdfPCell celd101 = new PdfPCell(new Phrase("Se entiende como fondos disponibles aquellos que no están sujetos a retención.", letraNormal));
            celd101.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd101);

            PdfPCell celd102 = new PdfPCell(new Phrase("11.2.", letraBold1));
            celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd102);

            PdfPCell celd103 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información, transacciones y otras pérdidas causadas por fallos en su "
            + "computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es responsable por daños "
            + "ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, malware, hackers u otros daños que puedan "
            + "introducirse en su equipo en el transcurso de la interacción por internet.", letraNormal));
            celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd103);

            PdfPCell celd104 = new PdfPCell(new Phrase("11.3.", letraBold1));
            celd104.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104);

            PdfPCell celd105 = new PdfPCell(new Phrase("Las transferencias realizadas con el ID. y contraseña registrados por el SOCIO serán consideradas válidas y realizadas por él /ella. En caso "
            + "de que hayan sido vulneradas y dichas acciones no hayan sido realizadas por el SOCIO deberá cambiar la contraseña inmediatamente y en "
            + "caso de requerir ayuda con el bloqueo de los servicios electrónicos deberá comunicarse con CREA por medio de sus canales oficiales "
            + "determinados en su página web www.crea.fin.ec o al call center 075005500.", letraNormal));
            celd105.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105);

            PdfPCell celd104a = new PdfPCell(new Phrase("11.4.", letraBold1));
            celd104a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104a);

            PdfPCell celd105ab = new PdfPCell(new Phrase("Las transferencias recibidas o enviadas a otras instituciones se procesarán en la medida en que funcionen la operatividad de CREA "
            + "y de las otras Entidad Financieras.\n\n", letraNormal));
            celd105ab.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105ab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105ab);

            PdfPCell celd105a = new PdfPCell(new Phrase("DÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE.-", letraBold));
            celd105a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd105a.Colspan = 2;
            tsolIng.AddCell(celd105a);

            PdfPCell celd106 = new PdfPCell(new Phrase("12.1.", letraBold1));
            celd106.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd106);

            PdfPCell celd107 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el SOCIO, si estos son el resultado de interrupciones de los servicios financieros, de electricidad, mala "
            + "manipulación, uso indebido y las demás que se establezcan en este acuerdo.", letraNormal));
            celd107.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd107.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd107);

            PdfPCell celd108 = new PdfPCell(new Phrase("12.2.", letraBold1));
            celd108.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd108.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd108);

            PdfPCell celd109 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraNormal));
            celd109.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd109.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd109);

            PdfPCell celd110 = new PdfPCell(new Phrase("12.3.", letraBold1));
            celd110.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd110.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd110);

            PdfPCell celd111 = new PdfPCell(new Phrase("Por la información que solicite las autoridades competentes; ", letraNormal));
            celd111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd111);

            PdfPCell celd112 = new PdfPCell(new Phrase("12.4.", letraBold1));
            celd112.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd112);

            PdfPCell celd113 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones del SOCIO que hayan sido procesadas basadas en datos "
            + "incorrectos incompletos, errados o que de alguna forma resulten equívocos."
            + "forma resulten equívocos.", letraNormal));
            celd113.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd113.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd113);

            PdfPCell celd114 = new PdfPCell(new Phrase("12.5.", letraBold1));
            celd114.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd114.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd114);

            PdfPCell celd115 = new PdfPCell(new Phrase("Por uso indebido de la ID y/o contraseñas de personas no autorizadas.", letraNormal));
            celd115.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd115);

            PdfPCell celd116 = new PdfPCell(new Phrase("12.6.", letraBold1));
            celd116.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd116);

            PdfPCell celd117 = new PdfPCell(new Phrase("Por pérdida, daño o por mala manipulación de los servicios electrónicos.", letraNormal));
            celd117.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd117);

            PdfPCell celd118 = new PdfPCell(new Phrase("12.7.", letraBold1));
            celd118.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd118);

            PdfPCell celd119 = new PdfPCell(new Phrase("Por daños en los sistemas de otras entidades o instituciones financieras para la realización de transferencias.", letraNormal));
            celd119.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd119.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd119);

            PdfPCell celd120 = new PdfPCell(new Phrase("12.8.", letraBold1));
            celd120.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd120.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd120);

            PdfPCell celd121 = new PdfPCell(new Phrase("Por las demás causas estipuladas en este contrato.\n\n", letraNormal));
            celd121.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd121);

            PdfPCell celd121a = new PdfPCell(new Phrase("DÉCIMA TERCERA: ACUERDO DE LAS PARTES.-", letraBold));
            celd121a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd121a.Colspan = 2;
            tsolIng.AddCell(celd121a);

            PdfPCell celd122 = new PdfPCell(new Phrase("13.1.", letraBold1));
            celd122.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd122);

            PdfPCell celd123 = new PdfPCell(new Phrase("El SOCIO se compromete a hacer uso correcto del sistema de web transaccional y App, para así disminuir los riesgos de interacciones "
            + "ilegítima, ilegales o fraudulentas.", letraNormal));
            celd123.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd123);

            PdfPCell celd124 = new PdfPCell(new Phrase("13.2.", letraBold1));
            celd124.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd124);

            PdfPCell celd125 = new PdfPCell(new Phrase("El SOCIO reconoce que CREA no tiene la obligación de investigar sobre la manipulación de contraseñas o usuarios realizados con la ID, "
            + "usuario o contraseña del el /ella, tampoco sobre transacciones u operaciones realizadas.", letraNormal));
            celd125.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd125);

            PdfPCell celd126 = new PdfPCell(new Phrase("13.3.", letraBold1));
            celd126.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd126);

            PdfPCell celd127 = new PdfPCell(new Phrase("CREA se reserva el derecho a suspender el servicio electrónico en caso de que el SOCIO incumpla el presente acuerdo o manipule "
            + "fraudulentamente los canales electrónicos.", letraNormal));
            celd127.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd127.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd127);

            PdfPCell celd128 = new PdfPCell(new Phrase("13.4.", letraBold1));
            celd128.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd128.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd128);

            PdfPCell celd129 = new PdfPCell(new Phrase("El SOCIO asume la responsabilidad por las transacciones autorizadas previamente a la cancelación del uso de los servicios electrónicos."
            , letraNormal));
            celd129.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd129.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd129);

            PdfPCell celd130 = new PdfPCell(new Phrase("13.5.", letraBold1));
            celd130.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130);

            PdfPCell celd131 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes en caso de que el SOCIO incumpla el presente contrato o vulnere "
            + "los derechos de CREA.", letraNormal));
            celd131.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131);

            PdfPCell celd130a = new PdfPCell(new Phrase("13.6.", letraBold1));
            celd130a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130a);

            PdfPCell celd131a = new PdfPCell(new Phrase("EL SOCIO será el responsable del uso y manipulación de las tarjetas solicitadas, así como de su seguridad y custodio.", letraNormal));
            celd131a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131a);

            PdfPCell celd130b = new PdfPCell(new Phrase("13.7.", letraBold1));
            celd130b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130b);

            PdfPCell celd131b = new PdfPCell(new Phrase("El plazo de vigencia de este contrato es indefinido, sin embargo, las partes podrán dar por finalizado en cualquier momento. En caso de que "
            + "sea solicitado por el socio deberá presentar su solicitud de cierre de cuenta en la Cooperativa, quien procederá a verificar que no tenga "
            + "obligaciones pendientes y enviará dentro de los términos normados internamente para conocimiento y aprobación del Consejo de Administración.", letraNormal));
            celd131b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131b);

            PdfPCell celd130c = new PdfPCell(new Phrase("13.8.", letraBold1));
            celd130c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130c);

            PdfPCell celd131c = new PdfPCell(new Phrase("El SOCIO con la firma de este contrato conoce y acepta que es su responsabilidad el manejo de su cuenta, productos y servicios financieros "
            + "que brinda la Cooperativa, así como se obliga a sujetarse y cumplir con los términos y condiciones que con su firma acepta.\n\n", letraNormal));
            celd131c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131c);

            var phrase3 = new Phrase();
            phrase3.Add(new Chunk("DÉCIMA CUARTA.- DEL REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.-", letraBold));
            phrase3.Add(new Chunk("Las  transacciones  serán  registradas por CREA, en la medida que operen sus procesos.\n\n", letraNormal));
            PdfPCell celd2a = new PdfPCell(new Phrase(phrase3));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2a.Colspan = 2;
            tsolIng.AddCell(celd2a);

            var phrase4 = new Phrase();
            phrase4.Add(new Chunk("DÉCIMA QUINTA.- LAVADO DE ACTIVOS.- ", letraBold));
            phrase4.Add(new Chunk("El SOCIO declara que todas las operaciones, trasferencias, transacciones enviadas y "
            + "recibidas provienen de origen lícito y de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o "
            + "tráfico ilícito de sustancias estupefacientes psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran "
            + "tipificados en el Código Orgánico Integral Penal. El SOCIO declara que tiene pleno y claro conocimiento de la normativa vigente que regula el "
            + "sigilo y las responsabilidades civiles y penales que se deriven del Lavado de Activos.\n\n", letraNormal));
            PdfPCell celd2b = new PdfPCell(new Phrase(phrase4));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2b.Colspan = 2;
            tsolIng.AddCell(celd2b);

            var phrase5 = new Phrase();
            phrase5.Add(new Chunk("DÉCIMA SEXTA: JURISDICCIÓN Y COMPETENCIA: ", letraBold));
            phrase5.Add(new Chunk("En el caso de controversias en la ejecución de este contrato, las partes renuncian fuero y domicilio y se someterán "
            + "expresamente a los jueces y tribunales competentes de la ciudad de " + sCiudad + ", provincia del " + sProvincia + " y al trámite establecido en la ley.\n\n\n\n", letraNormal));
            PdfPCell celd2c = new PdfPCell(new Phrase(phrase5));
            celd2c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2c.Colspan = 2;
            tsolIng.AddCell(celd2c);

            Doc.Add(tsolIng);

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario=" + dt.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError + " cod.Usu: " + dt.Tables[0].Rows[0]["codigo_usuario"].ToString(), "ERROR : CARGAR OFICIAL");
                return;
            }
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }

            #region FIRMA IMPRIME
            var phraseF1 = new Phrase();
            phraseF1.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF1.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF1.Add(new Chunk(nombreUsuImprime.ToUpper() + "\n", letraNormal));
            phraseF1.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF1.Add(new Chunk(usuImpCargo.ToUpper() + "\n\n", letraNormal));
            PdfPCell celd32ab = new PdfPCell(new Phrase(phraseF1));
            celd32ab.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32ab.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd32ab);
            #endregion

            var phraseF2 = new Phrase();
            phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF2.Add(new Chunk("TITULAR   :  ", letraBold));
            phraseF2.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
            phraseF2.Add(new Chunk("C.I.               :  ", letraBold));
            phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n", letraNormal));
            PdfPCell celd33a = new PdfPCell(new Phrase(phraseF2));
            celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd33a);

            #region FIRMA IMPRIME
            var phraseF3 = new Phrase();
            phraseF3.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF3.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF3.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n", letraNormal));
            phraseF3.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF3.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["cargo"].ToString().ToUpper() + "\n\n", letraNormal));
            PdfPCell celd32a = new PdfPCell(new Phrase(phraseF3));
            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32a.Colspan = 2;
            tfirm.AddCell(celd32a);
            #endregion

            var phrase6 = new Phrase();
            phrase6.Add(new Chunk("\n\nDECLARACIÓN DE REGISTRO DE FIRMA:  \n\n", letraBold));
            phrase6.Add(new Chunk("Yo " + txtCliente.Text + " que en esta fecha " + sCiudad + ", " + sDia + "/" + sMes + "/" + sAnio + " al haber presentado la solicitud de admisión "
            + "como socio de la Cooperativa de Ahorro y Crédito “CREA” Ltda., declaro que la firma y rúbrica que constan en la solicitud de apertura de cuenta "
            + "y la que consta en esta suscripción será la que utilizaré dentro de las transacciones de depósito y retiro de dinero y más documentos que la "
            + "Cooperativa requiera sea suscrito por el compareciente, por cuanto es la que uso tanto en mis actos y contratos privados y públicos, y es igual a "
            + "la que consta en mi cédula de ciudadanía.\n\n", letraNormal));
            PdfPCell celd2d = new PdfPCell(new Phrase(phrase6));
            celd2d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2d.Colspan = 2;
            tfirm.AddCell(celd2d);

            var phraseF4 = new Phrase();
            phraseF4.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF4.Add(new Chunk("TITULAR   :  ", letraBold));
            phraseF4.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
            phraseF4.Add(new Chunk("C.I.               :  ", letraBold));
            phraseF4.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n\n", letraNormal));
            PdfPCell celfirma1 = new PdfPCell(new Phrase(phraseF4));
            celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
            celfirma1.Colspan = 2;
            tfirm.AddCell(celfirma1);

            string sFechaActual = System.DateTime.Now.ToString();

            Doc.Add(tfirm);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION DATOS PERSONA NATURAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION DATOS PERSONA NATURAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImprimirContratoIngresoJur(string stipocuenta, string sCanal, string codigoSucursal, string nombreUsuImprime, string usuImpCargo)
    {
        try
        {
            r2d2 r = new r2d2();
            char cValor = '0';
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrAperturaCtaNat_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtj;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraBoldN = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraBold1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);


            PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 100;
            tfinf8.HorizontalAlignment = 0;
            float[] widths8 = new float[] { .7f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfirm = new PdfPTable(2);
            tfirm.WidthPercentage = 100;
            tfirm.TotalWidth = page.Width - 100;
            tfirm.HorizontalAlignment = 1;
            //tfirm.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            float[] widthtfirm = new float[] { .7f, .7f };
            tfirm.SetWidths(widthtfirm);
            tfirm.SpacingAfter = 20f;


            string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
            string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
            string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

            ////----------------------------------------------------------------////

            sError = "";

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);

            string scodigo_sucursal_cuenta = "";

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad, zona from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            //DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select (select ciudad from vimacoop.vista_lugares vl " +
            //                                                                  "where trim(vl.codigo_lugar) = trim(ag.codigo_pais || '-' || ag.codigo_provincia || '-' || ag.codigo_ciudad || '-' || ag.codigo_parroquia)) as ciudad, " +
            //                                                                  "(select ciudad from vimacoop.vista_lugares vl " +
            //                                                                  "where trim(vl.codigo_lugar) = trim(ag.codigo_pais || '-' || ag.codigo_provincia || '-' || ag.codigo_ciudad || '-' || ag.codigo_parroquia)) as zona " +
            //                                                          "from VIMACOOP.sifv_agencias ag " +
            //                                                          "where ag.codigo_agencia = " + objUse.SCodSuc, out sError));

            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
            string sProvincia = d1.Tables[0].Rows[0]["zona"].ToString();

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);
            dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtSocio.Text, out sError);

            if (dtj.Tables[0].Rows.Count != 0)
            {
                lblPersJuridica.Text = dtj.Tables[0].Rows[0]["sing_apellido_repres1"].ToString() + " " + dtj.Tables[0].Rows[0]["sing_nombre_repres1"].ToString();
                lblCuenCedulaBene.Text = dtj.Tables[0].Rows[0]["sing_cedula_rep1"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe los datos de Representante Persona Juridica.<br>");
            }

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                "where v.codigo_ventanilla = " + codigoSucursal + " union " +
                                                                "select  " + codigoSucursal + " codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + codigoSucursal + " ) > 0 then  '%JEFE DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                "end and estado = 'A'", out sError));

            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                              "Sucursal: " + codigoSucursal);
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : JEFE DE AGENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sNombre, sID, sPVError;
            DataSet dtInfCtas = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                    txtSocio.Text, out sNombre, out sID, out sPVError, out sError);

            #region //Cabecera Contrato Per.Juridica
            PdfPTable tCabPerNat = new PdfPTable(7);
            tCabPerNat.WidthPercentage = 100;
            tCabPerNat.TotalWidth = page.Width - 100;
            tCabPerNat.HorizontalAlignment = 0;
            float[] widtCabPerNat = new float[] { .2f, .08f, .05f, .08f, .05f, .1f, .1f };
            tCabPerNat.SetWidths(widtCabPerNat);
            tCabPerNat.SpacingAfter = 08f;
            tCabPerNat.SpacingAfter = 08f;

            PdfPCell cCabPN0a = new PdfPCell(new Phrase("CONTRATO DE APERTURA DE CUENTA DE AHORROS COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.\n", letravalorPat));
            cCabPN0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cCabPN0a.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0a.Colspan = 7;
            tCabPerNat.AddCell(cCabPN0a);


            PdfPCell cCabPN = new PdfPCell(new Phrase("PRODUCTO", letraBold));
            cCabPN.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN.HorizontalAlignment = Element.ALIGN_CENTER;
            tCabPerNat.AddCell(cCabPN);

            PdfPCell cCabPN0 = new PdfPCell(new Phrase("TIPO SOCIO", letraBold));
            cCabPN0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN0.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0.Colspan = 4;
            tCabPerNat.AddCell(cCabPN0);

            PdfPCell cCabPN1 = new PdfPCell(new Phrase("CONDICIÓN DE FIRMA", letraBold));
            cCabPN1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN1.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN1.Colspan = 2;
            tCabPerNat.AddCell(cCabPN1);

            PdfPCell cCabPN2 = new PdfPCell(new Phrase("AHORROS VISTA", letraNormal));
            cCabPN2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN2.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN2);

            PdfPCell cCabPN3 = new PdfPCell(new Phrase("PERSONA NATURAL", letraNormal));
            cCabPN3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN3.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN3);

            PdfPCell cCabPN4 = new PdfPCell(new Phrase("  ", letraNormal));
            cCabPN4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN4.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN4);

            PdfPCell cCabPN5 = new PdfPCell(new Phrase("PERSONA JURÍDICA", letraNormal));
            cCabPN5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN5.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN5);

            PdfPCell cCabPN6 = new PdfPCell(new Phrase("   X ", letravalorPat));
            cCabPN6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN6.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN6);

            PdfPCell cCabPN7 = new PdfPCell(new Phrase("INDIVIDUAL", letraNormal));
            cCabPN7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN7.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN7);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 3)
            {
                PdfPCell cCabPN8 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN8);
            }
            else
            {
                PdfPCell cCabPN8 = new PdfPCell(new Phrase(" ", letraNormal));
                cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN8);
            }

            PdfPCell cCabPN9 = new PdfPCell(new Phrase("NOMBRES Y APELLIDOS O RAZON SOCIAL", letraNormal));
            cCabPN9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN9.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN9);

            PdfPCell cCabPN10 = new PdfPCell(new Phrase(txtCliente.Text, letraNormal));
            cCabPN10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN10.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN10.Colspan = 4;
            tCabPerNat.AddCell(cCabPN10);

            PdfPCell cCabPN11 = new PdfPCell(new Phrase("INDISTINTA", letraNormal));
            cCabPN11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN11.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN11);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 2)
            {
                PdfPCell cCabPN12 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN12);
            }
            else
            {
                PdfPCell cCabPN12 = new PdfPCell(new Phrase("  ", letraNormal));
                cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN12);
            }

            PdfPCell cCabPN13 = new PdfPCell(new Phrase("NÚMERO DE CUENTA", letraNormal));
            cCabPN13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN13.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN13);

            PdfPCell cCabPN14 = new PdfPCell(new Phrase(lblCuentaAhorro.Text, letraNormal));
            cCabPN14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN14.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN14.Colspan = 4;
            tCabPerNat.AddCell(cCabPN14);

            PdfPCell cCabPN15 = new PdfPCell(new Phrase("CONJUNTA", letraNormal));
            cCabPN15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN15.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN15);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 1)
            {
                PdfPCell cCabPN16 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN16);
            }
            else
            {
                PdfPCell cCabPN16 = new PdfPCell(new Phrase("  ", letraNormal));
                cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN16);
            }

            PdfPCell cCabPN17 = new PdfPCell(new Phrase("TIPO DE CUENTA", letraNormal));
            cCabPN17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN17.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN17);

            if (stipocuenta.Equals("PR"))
            {
                PdfPCell cCabPN18 = new PdfPCell(new Phrase("PRINCIPAL", letraNormal));
                cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN18.Colspan = 4;
                tCabPerNat.AddCell(cCabPN18);
            }
            else
            {
                if (stipocuenta.Equals("ME"))
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("MENOR", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
                else
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("OTRO", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
            }

            PdfPCell cCabPN19 = new PdfPCell(new Phrase("FIRMA DE REPRESENTANTE", letraNormal));
            cCabPN19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN19.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN19.Rowspan = 2;
            tCabPerNat.AddCell(cCabPN19);

            if (Convert.ToDecimal(dtInfCtas.Tables[0].Rows[0]["TIPO_FIRM_CODIGO"].ToString()) == 4)
            {
                PdfPCell cCabPN20 = new PdfPCell(new Phrase(new Phrase("            X ", letravalorPat)));
                cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN20.Rowspan = 2;
                tCabPerNat.AddCell(cCabPN20);
            }
            else
            {
                PdfPCell cCabPN20 = new PdfPCell(new Phrase(" ", letraNormal));
                cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN20.Rowspan = 2;
                tCabPerNat.AddCell(cCabPN20);
            }

            PdfPCell cCabPN21 = new PdfPCell(new Phrase("CANAL", letraNormal));
            cCabPN21.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN21.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN21);

            PdfPCell cCabPN22 = new PdfPCell(new Phrase(sCanal, letraNormal));
            cCabPN22.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN22.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN22.Colspan = 4;
            tCabPerNat.AddCell(cCabPN22);

            PdfPCell cCabPN23 = new PdfPCell(new Phrase(" ", letraNormal));
            cCabPN23.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN23.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN19);

            Doc.Add(tCabPerNat);
            #endregion




            PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio
            + ", comparecen a la celebración del presente contrato de apertura de cuenta de "
            + "ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante “La Cooperativa o CREA” , debidamente representada por el "
            + "funcionario autorizado que comparece a suscribir este instrumento; y, por otra parte, comparece " + lblPersJuridica.Text
            + " con cédula de ciudadanía número " + lblCuenCedulaBene.Text + " en calidad de Representante Legal de " + txtCliente.Text
            + " con RUC " + txtCedula.Text + " en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser denominadas como “Las partes” quienes libre "
            + "y voluntariamente suscriben el presente contrato y aceptan las condiciones que este instrumento contiene al tenor de las siguientes cláusulas:\n\n", letraNormal));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1.Colspan = 2;
            tsolIng.AddCell(celd1);

            var phrase0 = new Phrase();
            phrase0.Add(new Chunk("PRIMERA: APERTURA DE LA CUENTA DE AHORROS: ", letraBold));
            phrase0.Add(new Chunk("El SOCIO después de cumplir con todos los requisitos legales exigidos por la normativa vigente,  solicita a CREA la apertura de una cuenta de ahorros " + sCanal + " por lo que, "
            + "la Cooperativa después de verificar que los requisitos sean cumplidos y con la información entregada por el socio procede aperturar la cuenta de ahorros No."
            + codigoSucursal.PadLeft(3, cValor) + "-" + lblCodProdAhorro.Text.PadLeft(3, cValor) + "-" + lblCuentaAhorro.Text
            + ", en dólares americanos moneda legalmente establecida en el Ecuador a nombre del “SOCIO TITULAR”. En el supuesto de que "
            + " el SOCIO solicite la apertura de una cuenta adicional conoce y acepta que se sujetará a las mismas condiciones "
            + "y términos de este instrumento.\n\n", letraNormal));
            PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1a.Colspan = 2;
            tsolIng.AddCell(celd1a);


            var phrase1 = new Phrase();
            phrase1.Add(new Chunk("SEGUNDA: OBLIGACIONES DEL TITULAR: ", letraBold));
            phrase1.Add(new Chunk("Es obligación del Socio, titular de la cuenta de ahorros cumplir con todos los términos del presente contrato de apertura de cuenta, "
            + "así como las condiciones y uso de la misma; por tanto, no podrá alegar falta de conocimiento o consentimiento en caso de existir reclamos posteriores.\n\n", letraNormal));
            PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 2;
            tsolIng.AddCell(celd2);


            var phrase2 = new Phrase();
            phrase2.Add(new Chunk("TERCERA: OBLIGACIONES DE LA COOPERATIVA: ", letraBold));
            phrase2.Add(new Chunk("Son obligaciones de la Cooperativa las siguientes: ", letraNormal));
            PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("3.1.", letraBold1));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Tener disponibilidad inmediata de los valores depositados en la cuenta del SOCIO, excepto si los valores se encuentran "
            + "bloqueados por orden de la autoridad competente o del socio titular. Así mismo en caso de estar en horarios extendidos, diferidos o feriados el socio conoce "
            + "y acepta que se sujetará a las condiciones de montos máximos de retiros establecidos por la Cooperativa. ", letraNormal));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("3.2.", letraBold1));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("En caso de existencia de billetes falsificados, el SOCIO debe, obligatoriamente, llenar el respectivo formulario de "
            + "especies falsificadas emitido por el Banco Central del Ecuador; por lo que, solo podrá tener disponibilidad de aquellos billetes que sean ratificados como "
            + "legítimos. El socio conoce y acepta que en caso de ser detectado falso un billete no será devuelto.", letraNormal));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("3.3.", letraBold1));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Dar atención al SOCIO por medio de sus oficinas de acuerdo con los horarios que la Cooperativa CREA mantiene publicados físicamente "
            + "en sus agencias o por medio de sus canales electrónicos. El socio conoce que los horarios pueden ser sujetos a modificaciones en caso de "
            + "feriados o días festivos, sin embargo, podrá informarse en la página oficial de la Cooperativa o por medio de sus redes sociales.", letraNormal));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("3.4.", letraBold1));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("La Cooperativa se reserva el derecho de establecer montos máximos para retiros en los horarios diferidos o extendidos. De igual forma, "
            + "todas las transacciones, tanto de depósitos como de retiros, se contabilizarán y registrarán, para todos los efectos, con la fecha que se dispone "
            + "en las Resoluciones emitidas por la Junta de Regulación y Política Monetaria y Financiera; y, además, por la Superintendencia de Economía Popular y Solidaria.", letraNormal));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11);

            PdfPCell celd10a = new PdfPCell(new Phrase("3.5.", letraBold1));
            celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10a);

            PdfPCell celd11a = new PdfPCell(new Phrase("La tasa de interés para los depósitos de ahorro será fijada por la Administración de la Cooperativa, de acuerdo con las disposiciones de la "
            + "ley y las regulaciones de los Órganos de control. Las tasas de interés vigentes que la Cooperativa pagará a sus socios serán difundidas por "
            + "medios de sus canales electrónicos oficiales o por medio del personal que se encuentra en las oficinas, por lo que, el socio con la firma del "
            + "presente contrato declara que fueron informadas y aceptadas.\n\n", letraNormal));
            celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11a);

            PdfPCell celd12 = new PdfPCell(new Phrase("CUARTA: COSTOS DE SERVICIOS:", letraBold));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("4.1.", letraBold1));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones y políticas establecidas, según el caso, el valor de los servicios "
            + "que se derivan de este instrumento, los mismos que serán informados al socio.  El SOCIO conoce y autoriza que la Cooperativa proceda a "
            + "debitar automáticamente de su cuenta los valores de los servicios o productos que sean legales y determinados por la ley ecuatoriana.", letraNormal));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("4.2.", letraBold1));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("En aquellos casos en que así lo establezca la normativa vigente, el Socio podrá informarse de las modificaciones y establecimientos de "
            + "nuevas tasas de interés, de las nuevas tarifas por servicios y en general de cualquier otro costo asociado al servicio de la cuenta de ahorros a "
            + "través de la publicación de la Cooperativa por medio de su página web www.crea.fin.ec, medios digitales o directamente en sus oficinas.", letraNormal));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd16);

            PdfPCell celd19 = new PdfPCell(new Phrase("4.3.", letraBold1));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("El socio conoce que las tarifas divulgadas por la Cooperativa serán de inmediata aplicación en las operaciones derivadas de sus peticiones.", letraNormal));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("4.4.", letraBold1));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase("Todas las notificaciones y comunicaciones que la Cooperativa entregue al SOCIO en virtud y ejecución del presente contrato podrán "
            + "efectuarse por cualquier medio que sea considerado válido, incluido entre otros la información pública que consta en la página web "
            + "www.crea.fin.ec, o mediante el envío de mensajes al correo electrónico designado como principal por el socio, por telefonía celular, por call "
            + "center, agencias o redes sociales oficiales de la Entidad.  Para este efecto el socio conoce y autoriza que se considere su domicilio, dirección "
            + "de correo electrónico y teléfono celular registrados en la Cooperativa como válidos hasta que, la Cooperativa no haya recibido instrucciones "
            + "del socio indicando la modificación o actualización de datos personales como domicilio, teléfono o dirección de correo electrónico.\n\n", letraNormal));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("QUINTA: AUTORIZACIONES EXPRESAS QUE RIGEN ESTE CONTRATO:", letraBold));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;
            tsolIng.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase("5.1.", letraBold1));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa CREA a debitar de forma automática de su cuenta de ahorros la cantidad que, por concepto de cualquier "
            + "tipo de obligaciones crediticias directas o indirectas, vencidas o declaradas de plazo vencido, tenga o llegare a contraer con la Cooperativa, "
            + "debiendo la Cooperativa presentar los documentos de respaldo de las cantidades debitadas y adeudadas.", letraNormal));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase("5.2.", letraBold1));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("El SOCIO autoriza a la Cooperativa CREA a realizar llamadas o visitas en su domicilio para fines comerciales, financieros, publicitarios, "
            + "cobros y todo cuanto requiera, por lo que el SOCIO registra sus datos personales y consiente para que la Cooperativa pueda usar los mismos "
            + "ya sea de forma directa o por medio de su call center.", letraNormal));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("5.3.", letraBold1));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("EL SOCIO autoriza para que, en caso de ser deudor directo o indirecto, la Cooperativa CREA pueda realizar la gestión de cobranza en su "
            + "domicilio o lugar de trabajo a fin de que sea notificado con el requerimiento de pago de la obligación.", letraNormal));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase("5.4.", letraBold1));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("El SOCIO autoriza y conoce que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como "
            + "movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica.", letraNormal));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31);

            PdfPCell celd30a = new PdfPCell(new Phrase("5.5.", letraBold1));
            celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30a);

            PdfPCell celd31a = new PdfPCell(new Phrase("Las demás que se establecen en este contrato.\n\n", letraNormal));
            celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31a);

            PdfPCell celd32 = new PdfPCell(new Phrase("SEXTA: USO DE APLICATIVO MÓVIL Y WEB:", letraBold));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tsolIng.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase("6.1.", letraBold1));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd33);

            PdfPCell celd34 = new PdfPCell(new Phrase("El SOCIO al momento de iniciar sus actividades e interacciones financieras con la Cooperativa CREA adquiere todos los beneficios que "
            + "esta presta, uno de ellos es el beneficio del uso de la aplicación móvil y web transaccional, por lo que, el SOCIO conoce y acepta que es "
            + "única y exclusiva responsabilidad del titular de la cuenta mantener las seguridades adecuadas para el uso y manipulación de los mismos.", letraNormal));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd34);

            PdfPCell celd35 = new PdfPCell(new Phrase("6.2.", letraBold1));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd35);

            PdfPCell celd36 = new PdfPCell(new Phrase("El SOCIO declara que todos los actos realizados desde la Web transaccional o App móvil será de su absoluta responsabilidad debiendo "
            + "custodiar y cuidar el acceso de sus contraseñas, así como teléfono celular y correo electrónico.", letraNormal));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("6.3.", letraBold1));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase("El SOCIO declara que tanto el número de celular, así como el correo electrónico registrados en la Cooperativa son de su titularidad y declara "
            + "que utiliza, revisa y monitorea, por lo tanto, toda orden que sea aceptada por estos medios se entenderá que fue realizada por el SOCIO directamente.", letraNormal));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd38);

            PdfPCell celd39 = new PdfPCell(new Phrase("6.4.", letraBold1));
            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd39);

            PdfPCell celd40 = new PdfPCell(new Phrase("En caso de que el SOCIO mantenga una cuenta conjunta y descargue los aplicativos móviles o web, conoce y declara que toda transacción "
            + "o acción realizada será responsabilidad de la persona quien descargue el aplicativo; por lo tanto, EL SOCIO será el único responsable de "
            + "administrar o bloquear los ingresos electrónicos; en virtud de eso, libera a la Cooperativa CREA de cualquier responsabilidad legal.", letraNormal));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd40);

            PdfPCell celd41 = new PdfPCell(new Phrase("6.5.", letraBold1));
            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd41);

            PdfPCell celd42 = new PdfPCell(new Phrase("El SOCIO declara que, en caso de que la cuenta sea de un menor de edad, es responsabilidad del representante legal el uso y manipulación "
            + "de los canales electrónicos, así como será responsable de los efectos que esta interacción u ordenes genere.", letraNormal));
            celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd42);

            PdfPCell celd43 = new PdfPCell(new Phrase("6.6", letraBold1));
            celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd43);

            PdfPCell celd44 = new PdfPCell(new Phrase("Al utilizar los servicios electrónicos, el SOCIO conoce que las interacciones por internet nunca serán totalmente privadas ni seguras, y que "
            + "el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las medidas de seguridad "
            + "necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace responsable por cualquier virus o daño "
            + "informático o tecnológico que se pudiera presentar en el transcurso de la manipulación de los servicios electrónicos.", letraNormal));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd44);

            PdfPCell celd47 = new PdfPCell(new Phrase("6.7.", letraBold1));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("CREA no se responsabiliza por la compatibilidad del equipo que use el SOCIO para ingresar a los servicios electrónicos, ni por los gastos "
            + "asociados con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas, así como tampoco se responsabiliza sobre el "
            + "proveedor de internet ni la disponibilidad del mismo.", letraNormal));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("6.8.", letraBold1));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd49);

            PdfPCell celd50 = new PdfPCell(new Phrase("CREA no será responsable directa, indirectamente ni aun solidariamente por la información, las instrucciones, configuraciones y registros "
            + "incorrectos que el SOCIO entregue o realice.", letraNormal));
            celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd50);

            PdfPCell celd51 = new PdfPCell(new Phrase("6.9.", letraBold1));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd51);

            PdfPCell celd52 = new PdfPCell(new Phrase("El SOCIO acepta y comprende que la Cooperativa CREA depende de la información que el SOCIO de a conocer, por lo que autoriza a "
            + "tomar acción a partir de toda instrucción que provenga del usuario y contraseña registrado en sus aplicaciones virtuales como web o aplicación móvil.", letraNormal));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd52);

            PdfPCell celd53 = new PdfPCell(new Phrase("6.10.", letraBold1));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd53);

            PdfPCell celd54 = new PdfPCell(new Phrase("Es obligación del SOCIO tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraNormal));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd54);

            PdfPCell celd55 = new PdfPCell(new Phrase("6.11.", letraBold1));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd55);

            PdfPCell celd56 = new PdfPCell(new Phrase("El SOCIO debe cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraNormal));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd56);

            PdfPCell celd57 = new PdfPCell(new Phrase("6.12.", letraBold1));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd57);

            PdfPCell celd58 = new PdfPCell(new Phrase("El SOCIO debe custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o token, que permitan el "
            + "acceso y uso de los servicios electrónicos; siendo de exclusiva responsabilidad del SOCIO los efectos que puedan ocasionar el acceso a su "
            + "usuario, contraseña, clave y o código de seguridad por parte de terceros.", letraNormal));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd58);

            PdfPCell celd59 = new PdfPCell(new Phrase("6.13.", letraBold1));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59);

            PdfPCell celd60 = new PdfPCell(new Phrase("El SOCIO debe informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados en los canales electrónicos "
            + "fueron o pudieron estar comprometidos, extraviados, sustraídos o vulnerados. De la misma manera, en caso de pérdida o hurto de la "
            + "contraseña EL SOCIO tiene la obligación de informar inmediatamente a CREA de forma escrita o directamente en las oficinas que su ID y "
            + "o contraseña ha sido usada indebidamente, hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación "
            + "suspenderá, sin responsabilidad de ningún tipo, cualquier instrucción o transacción que haya recibido con el usuario del ID y contraseñas "
            + "reportadas.", letraNormal));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60);

            PdfPCell celd59a = new PdfPCell(new Phrase("6.14.", letraBold1));
            celd59a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59a);

            PdfPCell celd60a = new PdfPCell(new Phrase("En caso de que el SOCIO necesite asesoría relacionada con reclamos o servicios electrónicos deberá comunicarse al call center 075005500 "
            + "para que le transfieran con un técnico inmediatamente; caso contrario, podrá acercarse a cualquiera de las oficinas de CREA para superar "
            + "cualquier consulta o inconveniente.", letraNormal));
            celd60a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60a);

            PdfPCell celd59b = new PdfPCell(new Phrase("6.15.", letraBold1));
            celd59b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59b);

            PdfPCell celd60b = new PdfPCell(new Phrase("Para información adicional sobre CREA, el SOCIO puede acercarse a cualquiera de sus oficinas o interactuar por medio de la página web: "
            + "www.crea.fin.ec, así como sus canales oficiales.\n\n", letraNormal));
            celd60b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60b);

            PdfPCell celd61 = new PdfPCell(new Phrase("SÉPTIMA: ACEPTACIÓN Y CONDICIONES:", letraBold));
            celd61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
            celd61.Colspan = 2;
            tsolIng.AddCell(celd61);

            PdfPCell celd62 = new PdfPCell(new Phrase("7.1.", letraBold1));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd62);

            PdfPCell celd63 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de contacto, el SOCIO acepta que tiene la "
            + "obligación de notificar a CREA inmediatamente. En caso de que no actualice sus datos o registre cambios, el SOCIO entiende y acepta que "
            + "las comunicaciones y notificaciones enviadas por CREA serán consideradas como enviadas directamente al SOCIO bajo su estricta responsabilidad.", letraNormal));
            celd63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd63);

            PdfPCell celd64 = new PdfPCell(new Phrase("7.2.", letraBold1));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd64);

            PdfPCell celd65 = new PdfPCell(new Phrase("El SOCIO declara que la información proporcionada en la solicitud de apertura de cuenta de ahorros es correcta y verdadera; y, autoriza a "
            + "la Cooperativa para que verifique y valide en cualquier momento.", letraNormal));
            celd65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd65);

            PdfPCell celd66 = new PdfPCell(new Phrase("7.3.", letraBold1));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd66);

            PdfPCell celd67 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa a proceder con el cierre de la(s) cuenta (s) en caso de que su información sea falsa o carezca de "
            + "requisito legal, por lo que, conoce que la Cooperativa podrá iniciar las acciones legales pertinentes sin responsabilidad de la información proporcionada por el SOCIO.", letraNormal));
            celd67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd67);

            PdfPCell celd68 = new PdfPCell(new Phrase("7.4.", letraBold1));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd68);

            PdfPCell celd69 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa para que efectúe todas las indagaciones que  deba  realizar para comprobar el origen de  los fondos "
            + "que mantenga el SOCIO en depósito, inversión o cualquier transacción; así como también, el destino dado a los financiamientos "
            + "obtenidos de la Cooperativa; además autoriza a las autoridades de la Cooperativa a realizar el análisis y verificación que consideren "
            + "pertinentes e informar de manera inmediata y documentada a la UAFE, Superintendencia de Economía Popular y Solidaria o a cualquier "
            + "autoridad competente en casos de investigación o cuando se detectare sobre las transacciones financieras, depósitos, captaciones, etc., que "
            + "efectúe, movimientos inusuales o sospechosos.", letraNormal));
            celd69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd69);

            PdfPCell celd70 = new PdfPCell(new Phrase("7.5.", letraBold1));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd70);

            PdfPCell celd71 = new PdfPCell(new Phrase("EL SOCIO autoriza a CREA o al funcionario (s) que la Cooperativa designe para que se proceda a comprobar la información "
            + "proporcionada y valide cuantas veces sea oportuno por los canales que considere adecuados.", letraNormal));
            celd71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd71.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase("7.6.", letraBold1));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72);

            PdfPCell celd73 = new PdfPCell(new Phrase("EL SOCIO autoriza a consultar las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, a fin de conocer "
            + "acerca de su desempeño como deudor.", letraNormal));
            celd73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73);

            PdfPCell celd72a = new PdfPCell(new Phrase("7.7.", letraBold1));
            celd72a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72a);

            PdfPCell celd73a = new PdfPCell(new Phrase("EL SOCIO autoriza a realizar un análisis y la verificación que sea pertinente sobre su información personal o "
            + "financiera registrada en la Cooperativa.", letraNormal));
            celd73a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73a);

            PdfPCell celd72b = new PdfPCell(new Phrase("7.8.", letraBold1));
            celd72b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72b);

            PdfPCell celd73b = new PdfPCell(new Phrase("El SOCIO conoce que la Cooperativa mantiene un valor de cupo para realizar transacciones en las plataformas digitales, sin embargo, en "
            + "caso de necesitar ampliar el cupo transaccional EL SOCIO deberá realizar una solicitud en cualquiera de las agencias de CREA.", letraNormal));
            celd73b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73b);

            PdfPCell celd72c = new PdfPCell(new Phrase("7.9.", letraBold1));
            celd72c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72c);

            PdfPCell celd73c = new PdfPCell(new Phrase("En caso de que el SOCIO solicite una cuenta adicional, conoce y acepta que las condiciones de la apertura de cuenta principal serán las "
            + "mismas que se apliquen a la cuenta adicional.", letraNormal));
            celd73c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73c);

            PdfPCell celd72sep = new PdfPCell(new Phrase("7.10.", letraBold1));
            celd72sep.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep);

            PdfPCell celd72sep1 = new PdfPCell(new Phrase("El socio conoce y acepta que, en caso de fallecimiento, la cooperativa entregará los haberes que le correspondan, por cualquier concepto, "
            + "a sus herederos de conformidad con lo dispuesto en el Código Civil y cumpliendo la asignación efectuada por autoridad competente o podrá "
            + "aceptar que sea sustituido por uno de los herederos conforme los requisitos estatutarios de la Cooperativa CREA, mismos que el socio declara conocer. \n\n", letraNormal));
            celd72sep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep1);

            PdfPCell celd74 = new PdfPCell(new Phrase("OCTAVA: RESPONSABILIDADES DEL SOCIO.-", letraBold));
            celd74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 2;
            tsolIng.AddCell(celd74);

            PdfPCell celd75 = new PdfPCell(new Phrase("8.1.", letraBold1));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd75);

            PdfPCell celd76 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que están diseñados siguiendo los parámetros e instrucciones establecidos.", letraNormal));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd76);

            PdfPCell celd77 = new PdfPCell(new Phrase("8.2.", letraBold1));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd77);

            PdfPCell celd78 = new PdfPCell(new Phrase("Poner en conocimiento de CREA la dirección de correo electrónico y el número de teléfono celular, que declara y acepta serán los únicos "
            + "medios autorizados para recibir notificaciones, cambios de contraseña, códigos token y todas las demás alertas que se desprendan de la "
            + "utilización de los servicios electrónicos. En caso de cambiar el correo electrónico o el número de teléfono celular que ha sido "
            + "proporcionado a CREA, el SOCIO es responsable de acercarse a las agencias de CREA para notificar los cambios.", letraNormal));
            celd78.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd78);

            PdfPCell celd79 = new PdfPCell(new Phrase("8.3.", letraBold1));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd79);

            PdfPCell celd80 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos o físicos por los menores de edad sin la autorización de "
            + "los padres, representantes, tutores legales o quien ejerza la patria potestad o custodia del menor, pues el SOCIO acepta que es su "
            + "responsabilidad velar por los intereses de los menores de edad.", letraNormal));
            celd80.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd80);

            PdfPCell celd81 = new PdfPCell(new Phrase("8.4.", letraBold1));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd81);

            PdfPCell celd82 = new PdfPCell(new Phrase("CREA no se responsabiliza de la información o acciones ejecutadas por los representantes de las personas naturales o jurídicas.", letraNormal));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd82);

            PdfPCell celd83 = new PdfPCell(new Phrase("8.5.", letraBold1));
            celd83.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83);

            PdfPCell celd84 = new PdfPCell(new Phrase("El SOCIO es el único responsable de entregar la información correcta a CREA entendiendo de que en caso de ser falsa la información, CREA "
            + "está en su pleno derecho de anular y cerrar la cuenta de ahorros.", letraNormal));
            celd84.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84);

            PdfPCell celd83a = new PdfPCell(new Phrase("8.6.", letraBold1));
            celd83a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83a);

            PdfPCell celd84a = new PdfPCell(new Phrase("El SOCIO es el único responsable del manejo de la cuenta de ahorros aperturada, sin embargo, autoriza a CREA para que ejecute todas las "
            + "acciones de diligencia debida que sean necesarias para validar la misma.", letraNormal));
            celd84a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84a);

            PdfPCell celd83b = new PdfPCell(new Phrase("8.7.", letraBold1));
            celd83b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83b);

            PdfPCell celd84b = new PdfPCell(new Phrase("El socio es el único responsable de las autorizaciones que entregue a terceros para realizar actos o solicitudes en su cuenta.", letraNormal));
            celd84b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84b);

            PdfPCell celd83c = new PdfPCell(new Phrase("8.8.", letraBold1));
            celd83c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83c);

            PdfPCell celd84c = new PdfPCell(new Phrase("En caso de registrar firmas indistintas o conjuntas el SOCIO conoce y acepta que es de responsabilidad exclusiva de los socios el manejo y "
            + "buen uso de los productos financieros, aplicativos electrónicos y móviles por lo que, el socio acepta que la COOPERATIVA no será "
            + "responsable por los movimientos o instrucciones que realicen.\n\n", letraNormal));
            celd84c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84c);

            PdfPCell celd85 = new PdfPCell(new Phrase("NOVENA: DERECHOS DE CREA", letraBold));
            celd85.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd85.HorizontalAlignment = Element.ALIGN_LEFT;
            celd85.Colspan = 2;
            tsolIng.AddCell(celd85);

            PdfPCell celd86 = new PdfPCell(new Phrase("9.1.", letraBold1));
            celd86.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd86.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd86);

            PdfPCell celd87 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas.", letraNormal));
            celd87.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd87.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd87);

            PdfPCell celd88 = new PdfPCell(new Phrase("9.2.", letraBold1));
            celd88.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd88.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd88);

            PdfPCell celd89 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el SOCIO pueda realizar por día.\n\n", letraNormal));
            celd89.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd89);

            PdfPCell celd90 = new PdfPCell(new Phrase("DÉCIMA: OBLIGACIONES DE CREA", letraBold));
            celd90.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd90.HorizontalAlignment = Element.ALIGN_LEFT;
            celd90.Colspan = 2;
            tsolIng.AddCell(celd90);

            PdfPCell celd91 = new PdfPCell(new Phrase("10.1.", letraBold1));
            celd91.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd91.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd91);

            PdfPCell celd92 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución de aquellas instrucciones que el SOCIO efectúe con el "
            + "cumplimiento de los requerimientos establecidos en el sistema salvo que, por razones de seguridad y causas ajenas de CREA, no puedan realizarse.", letraNormal));
            celd92.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd92.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd92);

            PdfPCell celd93 = new PdfPCell(new Phrase("10.2.", letraBold1));
            celd93.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd93);

            PdfPCell celd94 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del SOCIO cuando sea por: a) Solicitud del titular. b) Petición de la autoridad judicial "
            + "competente, c) Para completar las transferencias, d) Si el SOCIO autoriza a un tercero o e) Cuando la Cooperativa requiera a fin de iniciar "
            + "trámites judiciales y para gestiones de cobranza.", letraNormal));
            celd94.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd94);

            PdfPCell celd95 = new PdfPCell(new Phrase("10.3.", letraBold1));
            celd95.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd95);

            PdfPCell celd96 = new PdfPCell(new Phrase("Mantendrá todas las medidas de seguridad que sean necesarias para reducir los riesgos de la manipulación de los servicios electrónicos.\n\n", letraNormal));
            celd96.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd96);

            PdfPCell celd99 = new PdfPCell(new Phrase("DÉCIMA PRIMERA: DE LAS TRANSFERENCIAS.-", letraBold));
            celd99.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd99.HorizontalAlignment = Element.ALIGN_LEFT;
            celd99.Colspan = 2;
            tsolIng.AddCell(celd99);

            PdfPCell celd100 = new PdfPCell(new Phrase("11.1.", letraBold1));
            celd100.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd100.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd100);

            PdfPCell celd101 = new PdfPCell(new Phrase("Se entiende como fondos disponibles aquellos que no están sujetos a retención.", letraNormal));
            celd101.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd101);

            PdfPCell celd102 = new PdfPCell(new Phrase("11.2.", letraBold1));
            celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd102);

            PdfPCell celd103 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información, transacciones y otras pérdidas causadas por fallos en su "
            + "computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es responsable por daños "
            + "ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, malware, hackers u otros daños que puedan "
            + "introducirse en su equipo en el transcurso de la interacción por internet.", letraNormal));
            celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd103);

            PdfPCell celd104 = new PdfPCell(new Phrase("11.3.", letraBold1));
            celd104.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104);

            PdfPCell celd105 = new PdfPCell(new Phrase("Las transferencias realizadas con el ID. y contraseña registrados por el SOCIO serán consideradas válidas y realizadas por él /ella. En caso "
            + "de que hayan sido vulneradas y dichas acciones no hayan sido realizadas por el SOCIO deberá cambiar la contraseña inmediatamente y en "
            + "caso de requerir ayuda con el bloqueo de los servicios electrónicos deberá comunicarse con CREA por medio de sus canales oficiales "
            + "determinados en su página web www.crea.fin.ec o al call center 075005500.", letraNormal));
            celd105.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105);

            PdfPCell celd104a = new PdfPCell(new Phrase("11.4.", letraBold1));
            celd104a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104a);

            PdfPCell celd105ab = new PdfPCell(new Phrase("Las transferencias recibidas o enviadas a otras instituciones se procesarán en la medida en que funcionen la operatividad de CREA "
            + "y de las otras Entidad Financieras.\n\n", letraNormal));
            celd105ab.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105ab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105ab);

            PdfPCell celd105a = new PdfPCell(new Phrase("DÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE.-", letraBold));
            celd105a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd105a.Colspan = 2;
            tsolIng.AddCell(celd105a);

            PdfPCell celd106 = new PdfPCell(new Phrase("12.1.", letraBold1));
            celd106.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd106);

            PdfPCell celd107 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el SOCIO, si estos son el resultado de interrupciones de los servicios financieros, de electricidad, mala "
            + "manipulación, uso indebido y las demás que se establezcan en este acuerdo.", letraNormal));
            celd107.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd107.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd107);

            PdfPCell celd108 = new PdfPCell(new Phrase("12.2.", letraBold1));
            celd108.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd108.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd108);

            PdfPCell celd109 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraNormal));
            celd109.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd109.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd109);

            PdfPCell celd110 = new PdfPCell(new Phrase("12.3.", letraBold1));
            celd110.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd110.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd110);

            PdfPCell celd111 = new PdfPCell(new Phrase("Por la información que solicite las autoridades competentes; ", letraNormal));
            celd111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd111);

            PdfPCell celd112 = new PdfPCell(new Phrase("12.4.", letraBold1));
            celd112.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd112);

            PdfPCell celd113 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones del SOCIO que hayan sido procesadas basadas en datos "
            + "incorrectos incompletos, errados o que de alguna forma resulten equívocos."
            + "forma resulten equívocos.", letraNormal));
            celd113.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd113.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd113);

            PdfPCell celd114 = new PdfPCell(new Phrase("12.5.", letraBold1));
            celd114.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd114.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd114);

            PdfPCell celd115 = new PdfPCell(new Phrase("Por uso indebido de la ID y/o contraseñas de personas no autorizadas.", letraNormal));
            celd115.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd115);

            PdfPCell celd116 = new PdfPCell(new Phrase("12.6.", letraBold1));
            celd116.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd116);

            PdfPCell celd117 = new PdfPCell(new Phrase("Por pérdida, daño o por mala manipulación de los servicios electrónicos.", letraNormal));
            celd117.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd117);

            PdfPCell celd118 = new PdfPCell(new Phrase("12.7.", letraBold1));
            celd118.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd118);

            PdfPCell celd119 = new PdfPCell(new Phrase("Por daños en los sistemas de otras entidades o instituciones financieras para la realización de transferencias.", letraNormal));
            celd119.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd119.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd119);

            PdfPCell celd120 = new PdfPCell(new Phrase("12.8.", letraBold1));
            celd120.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd120.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd120);

            PdfPCell celd121 = new PdfPCell(new Phrase("Por las demás causas estipuladas en este contrato.\n\n", letraNormal));
            celd121.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd121);

            PdfPCell celd121a = new PdfPCell(new Phrase("DÉCIMA TERCERA: ACUERDO DE LAS PARTES.-", letraBold));
            celd121a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd121a.Colspan = 2;
            tsolIng.AddCell(celd121a);

            PdfPCell celd122 = new PdfPCell(new Phrase("13.1.", letraBold1));
            celd122.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd122);

            PdfPCell celd123 = new PdfPCell(new Phrase("El SOCIO se compromete a hacer uso correcto del sistema de web transaccional y App, para así disminuir los riesgos de interacciones "
            + "ilegítima, ilegales o fraudulentas.", letraNormal));
            celd123.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd123);

            PdfPCell celd124 = new PdfPCell(new Phrase("13.2.", letraBold1));
            celd124.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd124);

            PdfPCell celd125 = new PdfPCell(new Phrase("El SOCIO reconoce que CREA no tiene la obligación de investigar sobre la manipulación de contraseñas o usuarios realizados con la ID, "
            + "usuario o contraseña del el /ella, tampoco sobre transacciones u operaciones realizadas.", letraNormal));
            celd125.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd125);

            PdfPCell celd126 = new PdfPCell(new Phrase("13.3.", letraBold1));
            celd126.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd126);

            PdfPCell celd127 = new PdfPCell(new Phrase("CREA se reserva el derecho a suspender el servicio electrónico en caso de que el SOCIO incumpla el presente acuerdo o manipule "
            + "fraudulentamente los canales electrónicos.", letraNormal));
            celd127.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd127.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd127);

            PdfPCell celd128 = new PdfPCell(new Phrase("13.4.", letraBold1));
            celd128.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd128.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd128);

            PdfPCell celd129 = new PdfPCell(new Phrase("El SOCIO asume la responsabilidad por las transacciones autorizadas previamente a la cancelación del uso de los servicios electrónicos."
            , letraNormal));
            celd129.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd129.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd129);

            PdfPCell celd130 = new PdfPCell(new Phrase("13.5.", letraBold1));
            celd130.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130);

            PdfPCell celd131 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes en caso de que el SOCIO incumpla el presente contrato o vulnere "
            + "los derechos de CREA.", letraNormal));
            celd131.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131);

            PdfPCell celd130a = new PdfPCell(new Phrase("13.6.", letraBold1));
            celd130a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130a);

            PdfPCell celd131a = new PdfPCell(new Phrase("EL SOCIO será el responsable del uso y manipulación de las tarjetas solicitadas, así como de su seguridad y custodio.", letraNormal));
            celd131a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131a);

            PdfPCell celd130b = new PdfPCell(new Phrase("13.7.", letraBold1));
            celd130b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130b);

            PdfPCell celd131b = new PdfPCell(new Phrase("El plazo de vigencia de este contrato es indefinido, sin embargo, las partes podrán dar por finalizado en cualquier momento. En caso de que "
            + "sea solicitado por el socio deberá presentar su solicitud de cierre de cuenta en la Cooperativa, quien procederá a verificar que no tenga "
            + "obligaciones pendientes y enviará dentro de los términos normados internamente para conocimiento y aprobación del Consejo de Administración.", letraNormal));
            celd131b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131b);

            PdfPCell celd130c = new PdfPCell(new Phrase("13.8.", letraBold1));
            celd130c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130c);

            PdfPCell celd131c = new PdfPCell(new Phrase("El SOCIO con la firma de este contrato conoce y acepta que es su responsabilidad el manejo de su cuenta, productos y servicios financieros "
            + "que brinda la Cooperativa, así como se obliga a sujetarse y cumplir con los términos y condiciones que con su firma acepta.\n\n", letraNormal));
            celd131c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131c);

            var phrase3 = new Phrase();
            phrase3.Add(new Chunk("DÉCIMA CUARTA.- DEL REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.-", letraBold));
            phrase3.Add(new Chunk("Las  transacciones  serán  registradas por CREA, en la medida que operen sus procesos.\n\n", letraNormal));
            PdfPCell celd2a = new PdfPCell(new Phrase(phrase3));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2a.Colspan = 2;
            tsolIng.AddCell(celd2a);

            var phrase4 = new Phrase();
            phrase4.Add(new Chunk("DÉCIMA QUINTA.- LAVADO DE ACTIVOS.- ", letraBold));
            phrase4.Add(new Chunk("El SOCIO declara que todas las operaciones, trasferencias, transacciones enviadas y "
            + "recibidas provienen de origen lícito y de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o "
            + "tráfico ilícito de sustancias estupefacientes psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran "
            + "tipificados en el Código Orgánico Integral Penal. El SOCIO declara que tiene pleno y claro conocimiento de la normativa vigente que regula el "
            + "sigilo y las responsabilidades civiles y penales que se deriven del Lavado de Activos.\n\n", letraNormal));
            PdfPCell celd2b = new PdfPCell(new Phrase(phrase4));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2b.Colspan = 2;
            tsolIng.AddCell(celd2b);

            var phrase5 = new Phrase();
            phrase5.Add(new Chunk("DÉCIMA SEXTA: JURISDICCIÓN Y COMPETENCIA: ", letraBold));
            phrase5.Add(new Chunk("En el caso de controversias en la ejecución de este contrato, las partes renuncian fuero y domicilio y se someterán "
            + "expresamente a los jueces y tribunales competentes de la ciudad de " + sCiudad + ", provincia del " + sProvincia + " y al trámite establecido en la ley.\n\n\n\n", letraNormal));
            PdfPCell celd2c = new PdfPCell(new Phrase(phrase5));
            celd2c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2c.Colspan = 2;
            tsolIng.AddCell(celd2c);

            Doc.Add(tsolIng);

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario=" + dt.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }

            #region FIRMA IMPRIME
            var phraseF1 = new Phrase();
            phraseF1.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF1.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF1.Add(new Chunk(nombreUsuImprime.ToUpper() + "\n", letraNormal));
            phraseF1.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF1.Add(new Chunk(usuImpCargo.ToUpper() + "\n\n", letraNormal));
            PdfPCell celd32a = new PdfPCell(new Phrase(phraseF1));
            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd32a);
            #endregion

            var phraseF2 = new Phrase();
            phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF2.Add(new Chunk("TITULAR : ", letraBold));
            phraseF2.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n", letraNormal));
            phraseF2.Add(new Chunk("RUC          : ", letraBold));
            phraseF2.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
            phraseF2.Add(new Chunk("R.L.           : ", letraBold));
            phraseF2.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n", letraNormal));
            phraseF2.Add(new Chunk("C.I.            : ", letraBold));
            phraseF2.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n", letraNormal));
            PdfPCell celfirmas0 = new PdfPCell(new Phrase(phraseF2));
            celfirmas0.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celfirmas0.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celfirmas0);

            if (dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString().Length > 0 && dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString().Length > 0)
            {
                var phraseF3 = new Phrase();
                phraseF3.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF3.Add(new Chunk("TITULAR : ", letraBold));
                phraseF3.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n", letraNormal));
                phraseF3.Add(new Chunk("RUC          : ", letraBold));
                phraseF3.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
                phraseF3.Add(new Chunk("R.L.           : ", letraBold));
                phraseF3.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES2"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES2."].ToString() + "\n", letraNormal));
                phraseF3.Add(new Chunk("C.I.            : ", letraBold));
                phraseF3.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString() + "\n\n", letraNormal));
                PdfPCell celfirmas01 = new PdfPCell(new Phrase(phraseF3));
                celfirmas01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmas01.HorizontalAlignment = Element.ALIGN_LEFT;
                celfirmas01.Colspan = 2;
                tfirm.AddCell(celfirmas01);
            }

            #region FIRMA IMPRIME
            var phraseF4 = new Phrase();
            phraseF4.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF4.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF4.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n", letraNormal));
            phraseF4.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF4.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n", letraNormal));
            PdfPCell celd32b = new PdfPCell(new Phrase(phraseF4));
            celd32b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32b.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32b.Colspan = 2;
            tfirm.AddCell(celd32b);
            #endregion

            var phrase6 = new Phrase();
            phrase6.Add(new Chunk("\n\nDECLARACIÓN DE REGISTRO DE FIRMA:  \n\n", letraBold));
            phrase6.Add(new Chunk("Yo " + txtCliente.Text + " que en esta fecha " + sCiudad + ", " + sDia + "/" + sMes + "/" + sAnio + " al haber presentado la solicitud de admisión "
            + "como socio de la Cooperativa de Ahorro y Crédito “CREA” Ltda., declaro que la firma y rúbrica que constan en la solicitud de apertura de cuenta "
            + "y la que consta en esta suscripción será la que utilizaré dentro de las transacciones de depósito y retiro de dinero y más documentos que la "
            + "Cooperativa requiera sea suscrito por el compareciente, por cuanto es la que uso tanto en mis actos y contratos privados y públicos, y es igual a "
            + "la que consta en mi cédula de ciudadanía.\n\n", letraNormal));
            PdfPCell celd2d = new PdfPCell(new Phrase(phrase6));
            celd2d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2d.Colspan = 2;
            tfirm.AddCell(celd2d);

            var phraseF5 = new Phrase();
            phraseF5.Add(new Chunk("\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF5.Add(new Chunk("TITULAR : ", letraBold));
            phraseF5.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString() + "\n", letraNormal));
            phraseF5.Add(new Chunk("RUC          : ", letraBold));
            phraseF5.Add(new Chunk(dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString() + "\n", letraNormal));
            phraseF5.Add(new Chunk("R.L.           : ", letraBold));
            phraseF5.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dtj.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString() + "\n", letraNormal));
            phraseF5.Add(new Chunk("C.I.            : ", letraBold));
            phraseF5.Add(new Chunk(dtj.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString() + "\n\n", letraNormal));
            PdfPCell celfirma1 = new PdfPCell(new Phrase(phraseF5));
            celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
            celfirma1.Colspan = 2;
            tfirm.AddCell(celfirma1);

            string sFechaActual = System.DateTime.Now.ToString();

            Doc.Add(tfirm);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION DATOS PERSONA JURIDICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION DATOS PERSONA JURIDICA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImprimirContratoIngresoMenor(string stipocuenta, string sCedulaMenor, string sCanal, string sCodMenor, string sTipoFirmCod, string codigoSucursal, string nombreUsuImprime, string usuImpCargo)
    {
        try
        {
            r2d2 r = new r2d2();
            char cValor = '0';
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrAperturaCtaMenor_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraBold1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraBoldN = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);


            PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 100;
            tfinf8.HorizontalAlignment = 0;
            float[] widths8 = new float[] { .7f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfirm = new PdfPTable(2);
            tfirm.WidthPercentage = 100;
            tfirm.TotalWidth = page.Width - 100;
            tfirm.HorizontalAlignment = 1;
            //tfirm.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            float[] widthtfirm = new float[] { .7f, .7f };
            tfirm.SetWidths(widthtfirm);
            tfirm.SpacingAfter = 20f;


            string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
            string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
            string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

            ////----------------------------------------------------------------////

            sError = "";

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);

            string scodigo_sucursal_cuenta = "";

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad, zona from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            //DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select (select ciudad from vimacoop.vista_lugares vl " +
            //                                                                  "where trim(vl.codigo_lugar) = trim(ag.codigo_pais || '-' || ag.codigo_provincia || '-' || ag.codigo_ciudad || '-' || ag.codigo_parroquia)) as ciudad, " +
            //                                                                  "(select ciudad from vimacoop.vista_lugares vl " +
            //                                                                  "where trim(vl.codigo_lugar) = trim(ag.codigo_pais || '-' || ag.codigo_provincia || '-' || ag.codigo_ciudad || '-' || ag.codigo_parroquia)) as zona " +
            //                                                          "from VIMACOOP.sifv_agencias ag " +
            //                                                          "where ag.codigo_agencia = " + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
            string sProvincia = d1.Tables[0].Rows[0]["zona"].ToString();

            if (stipocuenta == "RP" || stipocuenta == "ME") // MENOR
            {
                DataSet SucCuenta = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_sucursal from v_datos_socios where codigo_socio in ( " +
                                                                                 "select cod_menor_Edad from capta_cuentas_socios where codigo_producto = " + lblCodProdAhorro.Text + " and cuen_numero_cuenta = " + lblCuentaAhorro.Text + ")", out sError));
                if (sError.Length == 0)
                {
                    if (SucCuenta.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe informacion del codigo del Menor de Edad.<br>" +
                                                  "Sucursal: " + SucCuenta.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                        return;
                    }
                    else
                    {
                        scodigo_sucursal_cuenta = SucCuenta.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS MENOR EDAD", sError + " ERROR :  CUENTA" + lblCuentaAhorro.Text + " PRODUCTO ; " + lblCodProdAhorro.Text, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS MENOR EDAD");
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
                scodigo_sucursal_cuenta = codigoSucursal;
            }


            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
            //                                                                + "from sifv_usuarios_sistema where codigo_sucursal = " + dt.Tables[0].Rows[0]["sucursal_origen"].ToString()
            //                                                                + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                "where v.codigo_ventanilla = " + codigoSucursal + " union " +
                                                                "select  " + codigoSucursal + " codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + codigoSucursal + " ) > 0 then  '%JEFE DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                "end and estado = 'A'", out sError));



            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                              "Sucursal: " + codigoSucursal);
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtn = (new clsInformacion(objGen)).p_bsolingre_natural(sCodMenor, objUse.SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR DATOS SOCIO NATURAL");
                return;
            }

            string sNombre, sID, sPVError;
            DataSet dtInfCtas = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                        txtSocio.Text, out sNombre, out sID, out sPVError, out sError);

            #region //Cabecera Contrato Menor de Edad
            PdfPTable tCabPerNat = new PdfPTable(7);
            tCabPerNat.WidthPercentage = 100;
            tCabPerNat.TotalWidth = page.Width - 100;
            tCabPerNat.HorizontalAlignment = 0;
            float[] widtCabPerNat = new float[] { .2f, .08f, .05f, .08f, .05f, .1f, .1f };
            tCabPerNat.SetWidths(widtCabPerNat);
            tCabPerNat.SpacingAfter = 08f;
            tCabPerNat.SpacingAfter = 08f;

            PdfPCell cCabPN0a = new PdfPCell(new Phrase("CONTRATO DE APERTURA DE CUENTA DE AHORROS COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.\n", letravalorPat));
            cCabPN0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            cCabPN0a.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0a.Colspan = 7;
            tCabPerNat.AddCell(cCabPN0a);


            PdfPCell cCabPN = new PdfPCell(new Phrase("PRODUCTO", letraBold));
            cCabPN.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN.HorizontalAlignment = Element.ALIGN_CENTER;
            tCabPerNat.AddCell(cCabPN);

            PdfPCell cCabPN0 = new PdfPCell(new Phrase("TIPO SOCIO", letraBold));
            cCabPN0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN0.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN0.Colspan = 4;
            tCabPerNat.AddCell(cCabPN0);

            PdfPCell cCabPN1 = new PdfPCell(new Phrase("CONDICIÓN DE FIRMA", letraBold));
            cCabPN1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN1.HorizontalAlignment = Element.ALIGN_CENTER;
            cCabPN1.Colspan = 2;
            tCabPerNat.AddCell(cCabPN1);

            PdfPCell cCabPN2 = new PdfPCell(new Phrase("AHORROS VISTA", letraNormal));
            cCabPN2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN2.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN2);

            PdfPCell cCabPN3 = new PdfPCell(new Phrase("PERSONA NATURAL", letraNormal));
            cCabPN3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN3.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN3);

            PdfPCell cCabPN4 = new PdfPCell(new Phrase("  X ", letravalorPat));
            cCabPN4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN4.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN4);

            PdfPCell cCabPN5 = new PdfPCell(new Phrase("PERSONA JURÍDICA", letraNormal));
            cCabPN5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN5.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN5);

            PdfPCell cCabPN6 = new PdfPCell(new Phrase("  ", letraNormal));
            cCabPN6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN6.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN6);

            PdfPCell cCabPN7 = new PdfPCell(new Phrase("INDIVIDUAL", letraNormal));
            cCabPN7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN7.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN7);

            if (sTipoFirmCod == "3")
            {
                PdfPCell cCabPN8 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN8);
            }
            else
            {
                PdfPCell cCabPN8 = new PdfPCell(new Phrase(" ", letraNormal));
                cCabPN8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN8.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN8);
            }

            PdfPCell cCabPN9 = new PdfPCell(new Phrase("NOMBRES Y APELLIDOS O RAZON SOCIAL", letraNormal));
            cCabPN9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN9.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN9);

            PdfPCell cCabPN10 = new PdfPCell(new Phrase(txtCliente.Text, letraNormal));
            cCabPN10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN10.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN10.Colspan = 4;
            tCabPerNat.AddCell(cCabPN10);

            PdfPCell cCabPN11 = new PdfPCell(new Phrase("INDISTINTA", letraNormal));
            cCabPN11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN11.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN11);

            if (sTipoFirmCod == "2")
            {
                PdfPCell cCabPN12 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN12);
            }
            else
            {
                PdfPCell cCabPN12 = new PdfPCell(new Phrase("  ", letraNormal));
                cCabPN12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN12.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN12);
            }

            PdfPCell cCabPN13 = new PdfPCell(new Phrase("NÚMERO DE CUENTA", letraNormal));
            cCabPN13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN13.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN13);

            PdfPCell cCabPN14 = new PdfPCell(new Phrase(lblCuentaAhorro.Text, letraNormal));
            cCabPN14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN14.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN14.Colspan = 4;
            tCabPerNat.AddCell(cCabPN14);

            PdfPCell cCabPN15 = new PdfPCell(new Phrase("CONJUNTA", letraNormal));
            cCabPN15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN15.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN15);

            if (sTipoFirmCod == "1")
            {
                PdfPCell cCabPN16 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN16);
            }
            else
            {
                PdfPCell cCabPN16 = new PdfPCell(new Phrase("  ", letraNormal));
                cCabPN16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN16.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabPerNat.AddCell(cCabPN16);
            }

            PdfPCell cCabPN17 = new PdfPCell(new Phrase("TIPO DE CUENTA", letraNormal));
            cCabPN17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN17.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN17);

            if (stipocuenta.Equals("PR") || stipocuenta.Equals("ME"))
            {
                PdfPCell cCabPN18 = new PdfPCell(new Phrase("PRINCIPAL", letraNormal));
                cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN18.Colspan = 4;
                tCabPerNat.AddCell(cCabPN18);
            }
            else
            {
                if (stipocuenta.Equals("RP") || stipocuenta.Equals("ME"))
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("MENOR", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
                else
                {
                    PdfPCell cCabPN18 = new PdfPCell(new Phrase("OTRO", letraNormal));
                    cCabPN18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cCabPN18.HorizontalAlignment = Element.ALIGN_LEFT;
                    cCabPN18.Colspan = 4;
                    tCabPerNat.AddCell(cCabPN18);
                }
            }

            PdfPCell cCabPN19 = new PdfPCell(new Phrase("FIRMA DE REPRESENTANTE", letraNormal));
            cCabPN19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN19.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN19.Rowspan = 2;
            tCabPerNat.AddCell(cCabPN19);

            if (sTipoFirmCod == "4")
            {
                PdfPCell cCabPN20 = new PdfPCell(new Phrase("            X ", letravalorPat));
                cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN20.Rowspan = 2;
                tCabPerNat.AddCell(cCabPN20);
            }
            else
            {
                PdfPCell cCabPN20 = new PdfPCell(new Phrase(" ", letraNormal));
                cCabPN20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cCabPN20.HorizontalAlignment = Element.ALIGN_LEFT;
                cCabPN20.Rowspan = 2;
                tCabPerNat.AddCell(cCabPN20);
            }

            PdfPCell cCabPN21 = new PdfPCell(new Phrase("CANAL", letraNormal));
            cCabPN21.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN21.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN21);

            PdfPCell cCabPN22 = new PdfPCell(new Phrase(sCanal, letraNormal));
            cCabPN22.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN22.HorizontalAlignment = Element.ALIGN_LEFT;
            cCabPN22.Colspan = 4;
            tCabPerNat.AddCell(cCabPN22);

            PdfPCell cCabPN23 = new PdfPCell(new Phrase(" ", letraNormal));
            cCabPN23.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cCabPN23.HorizontalAlignment = Element.ALIGN_LEFT;
            tCabPerNat.AddCell(cCabPN19);

            Doc.Add(tCabPerNat);
            #endregion


            if (lblTipoCuenta.Text.Equals("RP") || lblTipoCuenta.Text.Trim().Length == 0)
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante "
                + "“La Cooperativa o CREA” , debidamente representada por el funcionario autorizado que comparece a suscribir este instrumento; y, por otra parte, " + dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString()
                + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString()
                + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString()
                + " con cédula de ciudadanía número " + dtn.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + " en calidad de representante legal del menor de edad " + lblCuenNombreBene.Text
                + " con cédula de ciudadanía número " + sCedulaMenor + " en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser denominadas como "
                + "“Las partes” quienes libre y voluntariamente suscriben el presente contrato y aceptan las condiciones que este instrumento contiene al tenor de "
                + "las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);

            }
            else
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de " + sCiudad + ", a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., en adelante "
                + "“La Cooperativa o CREA” , debidamente representada por el funcionario autorizado que comparece a suscribir este instrumento; y, por otra parte, " + txtCliente.Text
                + " con cédula de ciudadanía número " + txtCedula.Text + " en calidad de representante legal del menor de edad " + lblCuenNombreBene.Text
                + " con cédula de ciudadanía número " + sCedulaMenor + " en adelante “El Socio” o “Titular”. Los comparecientes de forma conjunta podrán ser denominadas como "
                + "“Las partes” quienes libre y voluntariamente suscriben el presente contrato y aceptan las condiciones que este instrumento contiene al tenor de "
                + "las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }


            var phrase0 = new Phrase();
            phrase0.Add(new Chunk("PRIMERA: APERTURA DE LA CUENTA DE AHORROS: ", letraBold));
            phrase0.Add(new Chunk("El SOCIO después de cumplir con todos los requisitos legales exigidos por la normativa vigente,  solicita a CREA la apertura de una cuenta de ahorros " + sCanal + " por lo que, "
            + "la Cooperativa después de verificar que los requisitos sean cumplidos y con la información entregada por el socio procede aperturar la cuenta de ahorros No."
            + codigoSucursal.PadLeft(3, cValor) + "-" + lblCodProdAhorro.Text.PadLeft(3, cValor) + "-" + lblCuentaAhorro.Text
            + ", en dólares americanos moneda legalmente establecida en el Ecuador a nombre del “SOCIO TITULAR”. En el supuesto de que "
            + " el SOCIO solicite la apertura de una cuenta adicional conoce y acepta que se sujetará a las mismas condiciones "
            + "y términos de este instrumento.\n\n", letraNormal));
            PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1a.Colspan = 2;
            tsolIng.AddCell(celd1a);


            var phrase1 = new Phrase();
            phrase1.Add(new Chunk("SEGUNDA: OBLIGACIONES DEL TITULAR: ", letraBold));
            phrase1.Add(new Chunk("Es obligación del Socio, titular de la cuenta de ahorros cumplir con todos los términos del presente contrato de apertura de cuenta, "
            + "así como las condiciones y uso de la misma; por tanto, no podrá alegar falta de conocimiento o consentimiento en caso de existir reclamos posteriores.\n\n", letraNormal));
            PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 2;
            tsolIng.AddCell(celd2);


            var phrase2 = new Phrase();
            phrase2.Add(new Chunk("TERCERA: OBLIGACIONES DE LA COOPERATIVA: ", letraBold));
            phrase2.Add(new Chunk("Son obligaciones de la Cooperativa las siguientes: ", letraNormal));
            PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("3.1.", letraBold1));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Tener disponibilidad inmediata de los valores depositados en la cuenta del SOCIO, excepto si los valores se encuentran "
            + "bloqueados por orden de la autoridad competente o del socio titular. Así mismo en caso de estar en horarios extendidos, diferidos o feriados el socio conoce "
            + "y acepta que se sujetará a las condiciones de montos máximos de retiros establecidos por la Cooperativa. ", letraNormal));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("3.2.", letraBold1));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("En caso de existencia de billetes falsificados, el SOCIO debe, obligatoriamente, llenar el respectivo formulario de "
            + "especies falsificadas emitido por el Banco Central del Ecuador; por lo que, solo podrá tener disponibilidad de aquellos billetes que sean ratificados como "
            + "legítimos. El socio conoce y acepta que en caso de ser detectado falso un billete no será devuelto.", letraNormal));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("3.3.", letraBold1));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Dar atención al SOCIO por medio de sus oficinas de acuerdo con los horarios que la Cooperativa CREA mantiene publicados físicamente "
            + "en sus agencias o por medio de sus canales electrónicos. El socio conoce que los horarios pueden ser sujetos a modificaciones en caso de "
            + "feriados o días festivos, sin embargo, podrá informarse en la página oficial de la Cooperativa o por medio de sus redes sociales.", letraNormal));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("3.4.", letraBold1));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("La Cooperativa se reserva el derecho de establecer montos máximos para retiros en los horarios diferidos o extendidos. De igual forma, "
            + "todas las transacciones, tanto de depósitos como de retiros, se contabilizarán y registrarán, para todos los efectos, con la fecha que se dispone "
            + "en las Resoluciones emitidas por la Junta de Regulación y Política Monetaria y Financiera; y, además, por la Superintendencia de Economía Popular y Solidaria.", letraNormal));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11);

            PdfPCell celd10a = new PdfPCell(new Phrase("3.5.", letraBold1));
            celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10a);

            PdfPCell celd11a = new PdfPCell(new Phrase("La tasa de interés para los depósitos de ahorro será fijada por la Administración de la Cooperativa, de acuerdo con las disposiciones de la "
            + "ley y las regulaciones de los Órganos de control. Las tasas de interés vigentes que la Cooperativa pagará a sus socios serán difundidas por "
            + "medios de sus canales electrónicos oficiales o por medio del personal que se encuentra en las oficinas, por lo que, el socio con la firma del "
            + "presente contrato declara que fueron informadas y aceptadas.\n\n", letraNormal));
            celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11a);

            PdfPCell celd12 = new PdfPCell(new Phrase("CUARTA: COSTOS DE SERVICIOS:", letraBold));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("4.1.", letraBold1));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones y políticas establecidas, según el caso, el valor de los servicios "
            + "que se derivan de este instrumento, los mismos que serán informados al socio.  El SOCIO conoce y autoriza que la Cooperativa proceda a "
            + "debitar automáticamente de su cuenta los valores de los servicios o productos que sean legales y determinados por la ley ecuatoriana.", letraNormal));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("4.2.", letraBold1));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("En aquellos casos en que así lo establezca la normativa vigente, el Socio podrá informarse de las modificaciones y establecimientos de "
            + "nuevas tasas de interés, de las nuevas tarifas por servicios y en general de cualquier otro costo asociado al servicio de la cuenta de ahorros a "
            + "través de la publicación de la Cooperativa por medio de su página web www.crea.fin.ec, medios digitales o directamente en sus oficinas.", letraNormal));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd16);

            PdfPCell celd19 = new PdfPCell(new Phrase("4.3.", letraBold1));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("El socio conoce que las tarifas divulgadas por la Cooperativa serán de inmediata aplicación en las operaciones derivadas de sus peticiones.", letraNormal));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("4.4.", letraBold1));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase("Todas las notificaciones y comunicaciones que la Cooperativa entregue al SOCIO en virtud y ejecución del presente contrato podrán "
            + "efectuarse por cualquier medio que sea considerado válido, incluido entre otros la información pública que consta en la página web "
            + "www.crea.fin.ec, o mediante el envío de mensajes al correo electrónico designado como principal por el socio, por telefonía celular, por call "
            + "center, agencias o redes sociales oficiales de la Entidad.  Para este efecto el socio conoce y autoriza que se considere su domicilio, dirección "
            + "de correo electrónico y teléfono celular registrados en la Cooperativa como válidos hasta que, la Cooperativa no haya recibido instrucciones "
            + "del socio indicando la modificación o actualización de datos personales como domicilio, teléfono o dirección de correo electrónico.\n\n", letraNormal));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("QUINTA: AUTORIZACIONES EXPRESAS QUE RIGEN ESTE CONTRATO:", letraBold));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;
            tsolIng.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase("5.1.", letraBold1));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa CREA a debitar de forma automática de su cuenta de ahorros la cantidad que, por concepto de cualquier "
            + "tipo de obligaciones crediticias directas o indirectas, vencidas o declaradas de plazo vencido, tenga o llegare a contraer con la Cooperativa, "
            + "debiendo la Cooperativa presentar los documentos de respaldo de las cantidades debitadas y adeudadas.", letraNormal));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase("5.2.", letraBold1));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("El SOCIO autoriza a la Cooperativa CREA a realizar llamadas o visitas en su domicilio para fines comerciales, financieros, publicitarios, "
            + "cobros y todo cuanto requiera, por lo que el SOCIO registra sus datos personales y consiente para que la Cooperativa pueda usar los mismos "
            + "ya sea de forma directa o por medio de su call center.", letraNormal));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("5.3.", letraBold1));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("EL SOCIO autoriza para que, en caso de ser deudor directo o indirecto, la Cooperativa CREA pueda realizar la gestión de cobranza en su "
            + "domicilio o lugar de trabajo a fin de que sea notificado con el requerimiento de pago de la obligación.", letraNormal));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase("5.4.", letraBold1));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("El SOCIO autoriza y conoce que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como "
            + "movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica.", letraNormal));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31);

            PdfPCell celd30a = new PdfPCell(new Phrase("5.5.", letraBold1));
            celd30a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30a);

            PdfPCell celd31a = new PdfPCell(new Phrase("Las demás que se establecen en este contrato.\n\n", letraNormal));
            celd31a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31a);

            PdfPCell celd32 = new PdfPCell(new Phrase("SEXTA: USO DE APLICATIVO MÓVIL Y WEB:", letraBold));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tsolIng.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase("6.1.", letraBold1));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd33);

            PdfPCell celd34 = new PdfPCell(new Phrase("El SOCIO al momento de iniciar sus actividades e interacciones financieras con la Cooperativa CREA adquiere todos los beneficios que "
            + "esta presta, uno de ellos es el beneficio del uso de la aplicación móvil y web transaccional, por lo que, el SOCIO conoce y acepta que es "
            + "única y exclusiva responsabilidad del titular de la cuenta mantener las seguridades adecuadas para el uso y manipulación de los mismos.", letraNormal));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd34);

            PdfPCell celd35 = new PdfPCell(new Phrase("6.2.", letraBold1));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd35);

            PdfPCell celd36 = new PdfPCell(new Phrase("El SOCIO declara que todos los actos realizados desde la Web transaccional o App móvil será de su absoluta responsabilidad debiendo "
            + "custodiar y cuidar el acceso de sus contraseñas, así como teléfono celular y correo electrónico.", letraNormal));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("6.3.", letraBold1));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase("El SOCIO declara que tanto el número de celular, así como el correo electrónico registrados en la Cooperativa son de su titularidad y declara "
            + "que utiliza, revisa y monitorea, por lo tanto, toda orden que sea aceptada por estos medios se entenderá que fue realizada por el SOCIO directamente.", letraNormal));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd38);

            PdfPCell celd39 = new PdfPCell(new Phrase("6.4.", letraBold1));
            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd39);

            PdfPCell celd40 = new PdfPCell(new Phrase("En caso de que el SOCIO mantenga una cuenta conjunta y descargue los aplicativos móviles o web, conoce y declara que toda transacción "
            + "o acción realizada será responsabilidad de la persona quien descargue el aplicativo; por lo tanto, EL SOCIO será el único responsable de "
            + "administrar o bloquear los ingresos electrónicos; en virtud de eso, libera a la Cooperativa CREA de cualquier responsabilidad legal.", letraNormal));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd40);

            PdfPCell celd41 = new PdfPCell(new Phrase("6.5.", letraBold1));
            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd41);

            PdfPCell celd42 = new PdfPCell(new Phrase("El SOCIO declara que, en caso de que la cuenta sea de un menor de edad, es responsabilidad del representante legal el uso y manipulación "
            + "de los canales electrónicos, así como será responsable de los efectos que esta interacción u ordenes genere.", letraNormal));
            celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd42);

            PdfPCell celd43 = new PdfPCell(new Phrase("6.6", letraBold1));
            celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd43);

            PdfPCell celd44 = new PdfPCell(new Phrase("Al utilizar los servicios electrónicos, el SOCIO conoce que las interacciones por internet nunca serán totalmente privadas ni seguras, y que "
            + "el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las medidas de seguridad "
            + "necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace responsable por cualquier virus o daño "
            + "informático o tecnológico que se pudiera presentar en el transcurso de la manipulación de los servicios electrónicos.", letraNormal));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd44);

            PdfPCell celd47 = new PdfPCell(new Phrase("6.7.", letraBold1));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("CREA no se responsabiliza por la compatibilidad del equipo que use el SOCIO para ingresar a los servicios electrónicos, ni por los gastos "
            + "asociados con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas, así como tampoco se responsabiliza sobre el "
            + "proveedor de internet ni la disponibilidad del mismo.", letraNormal));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("6.8.", letraBold1));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd49);

            PdfPCell celd50 = new PdfPCell(new Phrase("CREA no será responsable directa, indirectamente ni aun solidariamente por la información, las instrucciones, configuraciones y registros "
            + "incorrectos que el SOCIO entregue o realice.", letraNormal));
            celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd50);

            PdfPCell celd51 = new PdfPCell(new Phrase("6.9.", letraBold1));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd51);

            PdfPCell celd52 = new PdfPCell(new Phrase("El SOCIO acepta y comprende que la Cooperativa CREA depende de la información que el SOCIO de a conocer, por lo que autoriza a "
            + "tomar acción a partir de toda instrucción que provenga del usuario y contraseña registrado en sus aplicaciones virtuales como web o aplicación móvil.", letraNormal));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd52);

            PdfPCell celd53 = new PdfPCell(new Phrase("6.10.", letraBold1));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd53);

            PdfPCell celd54 = new PdfPCell(new Phrase("Es obligación del SOCIO tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraNormal));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd54);

            PdfPCell celd55 = new PdfPCell(new Phrase("6.11.", letraBold1));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd55);

            PdfPCell celd56 = new PdfPCell(new Phrase("El SOCIO debe cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraNormal));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd56);

            PdfPCell celd57 = new PdfPCell(new Phrase("6.12.", letraBold1));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd57);

            PdfPCell celd58 = new PdfPCell(new Phrase("El SOCIO debe custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o token, que permitan el "
            + "acceso y uso de los servicios electrónicos; siendo de exclusiva responsabilidad del SOCIO los efectos que puedan ocasionar el acceso a su "
            + "usuario, contraseña, clave y o código de seguridad por parte de terceros.", letraNormal));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd58);

            PdfPCell celd59 = new PdfPCell(new Phrase("6.13.", letraBold1));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59);

            PdfPCell celd60 = new PdfPCell(new Phrase("El SOCIO debe informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados en los canales electrónicos "
            + "fueron o pudieron estar comprometidos, extraviados, sustraídos o vulnerados. De la misma manera, en caso de pérdida o hurto de la "
            + "contraseña EL SOCIO tiene la obligación de informar inmediatamente a CREA de forma escrita o directamente en las oficinas que su ID y "
            + "o contraseña ha sido usada indebidamente, hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación "
            + "suspenderá, sin responsabilidad de ningún tipo, cualquier instrucción o transacción que haya recibido con el usuario del ID y contraseñas "
            + "reportadas.", letraNormal));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60);

            PdfPCell celd59a = new PdfPCell(new Phrase("6.14.", letraBold1));
            celd59a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59a);

            PdfPCell celd60a = new PdfPCell(new Phrase("En caso de que el SOCIO necesite asesoría relacionada con reclamos o servicios electrónicos deberá comunicarse al call center 075005500 "
            + "para que le transfieran con un técnico inmediatamente; caso contrario, podrá acercarse a cualquiera de las oficinas de CREA para superar "
            + "cualquier consulta o inconveniente.", letraNormal));
            celd60a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60a);

            PdfPCell celd59b = new PdfPCell(new Phrase("6.15.", letraBold1));
            celd59b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59b);

            PdfPCell celd60b = new PdfPCell(new Phrase("Para información adicional sobre CREA, el SOCIO puede acercarse a cualquiera de sus oficinas o interactuar por medio de la página web: "
            + "www.crea.fin.ec, así como sus canales oficiales.\n\n", letraNormal));
            celd60b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60b);

            PdfPCell celd61 = new PdfPCell(new Phrase("SÉPTIMA: ACEPTACIÓN Y CONDICIONES:", letraBold));
            celd61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
            celd61.Colspan = 2;
            tsolIng.AddCell(celd61);

            PdfPCell celd62 = new PdfPCell(new Phrase("7.1.", letraBold1));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd62);

            PdfPCell celd63 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de contacto, el SOCIO acepta que tiene la "
            + "obligación de notificar a CREA inmediatamente. En caso de que no actualice sus datos o registre cambios, el SOCIO entiende y acepta que "
            + "las comunicaciones y notificaciones enviadas por CREA serán consideradas como enviadas directamente al SOCIO bajo su estricta responsabilidad.", letraNormal));
            celd63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd63);

            PdfPCell celd64 = new PdfPCell(new Phrase("7.2.", letraBold1));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd64);

            PdfPCell celd65 = new PdfPCell(new Phrase("El SOCIO declara que la información proporcionada en la solicitud de apertura de cuenta de ahorros es correcta y verdadera; y, autoriza a "
            + "la Cooperativa para que verifique y valide en cualquier momento.", letraNormal));
            celd65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd65);

            PdfPCell celd66 = new PdfPCell(new Phrase("7.3.", letraBold1));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd66);

            PdfPCell celd67 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa a proceder con el cierre de la(s) cuenta (s) en caso de que su información sea falsa o carezca de "
            + "requisito legal, por lo que, conoce que la Cooperativa podrá iniciar las acciones legales pertinentes sin responsabilidad de la información proporcionada por el SOCIO.", letraNormal));
            celd67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd67);

            PdfPCell celd68 = new PdfPCell(new Phrase("7.4.", letraBold1));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd68);

            PdfPCell celd69 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa para que efectúe todas las indagaciones que  deba  realizar para comprobar el origen de  los fondos "
            + "que mantenga el SOCIO en depósito, inversión o cualquier transacción; así como también, el destino dado a los financiamientos "
            + "obtenidos de la Cooperativa; además autoriza a las autoridades de la Cooperativa a realizar el análisis y verificación que consideren "
            + "pertinentes e informar de manera inmediata y documentada a la UAFE, Superintendencia de Economía Popular y Solidaria o a cualquier "
            + "autoridad competente en casos de investigación o cuando se detectare sobre las transacciones financieras, depósitos, captaciones, etc., que "
            + "efectúe, movimientos inusuales o sospechosos.", letraNormal));
            celd69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd69);

            PdfPCell celd70 = new PdfPCell(new Phrase("7.5.", letraBold1));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd70);

            PdfPCell celd71 = new PdfPCell(new Phrase("EL SOCIO autoriza a CREA o al funcionario (s) que la Cooperativa designe para que se proceda a comprobar la información "
            + "proporcionada y valide cuantas veces sea oportuno por los canales que considere adecuados.", letraNormal));
            celd71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd71.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase("7.6.", letraBold1));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72);

            PdfPCell celd73 = new PdfPCell(new Phrase("EL SOCIO autoriza a consultar las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, a fin de conocer "
            + "acerca de su desempeño como deudor.", letraNormal));
            celd73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73);

            PdfPCell celd72a = new PdfPCell(new Phrase("7.7.", letraBold1));
            celd72a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72a);

            PdfPCell celd73a = new PdfPCell(new Phrase("EL SOCIO autoriza a realizar un análisis y la verificación que sea pertinente sobre su información personal o "
            + "financiera registrada en la Cooperativa.", letraNormal));
            celd73a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73a);

            PdfPCell celd72b = new PdfPCell(new Phrase("7.8.", letraBold1));
            celd72b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72b);

            PdfPCell celd73b = new PdfPCell(new Phrase("El SOCIO conoce que la Cooperativa mantiene un valor de cupo para realizar transacciones en las plataformas digitales, sin embargo, en "
            + "caso de necesitar ampliar el cupo transaccional EL SOCIO deberá realizar una solicitud en cualquiera de las agencias de CREA.", letraNormal));
            celd73b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73b);

            PdfPCell celd72c = new PdfPCell(new Phrase("7.9.", letraBold1));
            celd72c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72c);

            PdfPCell celd73c = new PdfPCell(new Phrase("En caso de que el SOCIO solicite una cuenta adicional, conoce y acepta que las condiciones de la apertura de cuenta principal serán las "
            + "mismas que se apliquen a la cuenta adicional.", letraNormal));
            celd73c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73c);

            PdfPCell celd72sep = new PdfPCell(new Phrase("7.10.", letraBold1));
            celd72sep.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep);

            PdfPCell celd72sep1 = new PdfPCell(new Phrase("El socio conoce y acepta que, en caso de fallecimiento, la cooperativa entregará los haberes que le correspondan, por cualquier concepto, "
            + "a sus herederos de conformidad con lo dispuesto en el Código Civil y cumpliendo la asignación efectuada por autoridad competente o podrá "
            + "aceptar que sea sustituido por uno de los herederos conforme los requisitos estatutarios de la Cooperativa CREA, mismos que el socio declara conocer. \n\n", letraNormal));
            celd72sep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72sep1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72sep1);

            PdfPCell celd74 = new PdfPCell(new Phrase("OCTAVA: RESPONSABILIDADES DEL SOCIO.-", letraBold));
            celd74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 2;
            tsolIng.AddCell(celd74);

            PdfPCell celd75 = new PdfPCell(new Phrase("8.1.", letraBold1));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd75);

            PdfPCell celd76 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que están diseñados siguiendo los parámetros e instrucciones establecidos.", letraNormal));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd76);

            PdfPCell celd77 = new PdfPCell(new Phrase("8.2.", letraBold1));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd77);

            PdfPCell celd78 = new PdfPCell(new Phrase("Poner en conocimiento de CREA la dirección de correo electrónico y el número de teléfono celular, que declara y acepta serán los únicos "
            + "medios autorizados para recibir notificaciones, cambios de contraseña, códigos token y todas las demás alertas que se desprendan de la "
            + "utilización de los servicios electrónicos. En caso de cambiar el correo electrónico o el número de teléfono celular que ha sido "
            + "proporcionado a CREA, el SOCIO es responsable de acercarse a las agencias de CREA para notificar los cambios.", letraNormal));
            celd78.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd78);

            PdfPCell celd79 = new PdfPCell(new Phrase("8.3.", letraBold1));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd79);

            PdfPCell celd80 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos o físicos por los menores de edad sin la autorización de "
            + "los padres, representantes, tutores legales o quien ejerza la patria potestad o custodia del menor, pues el SOCIO acepta que es su "
            + "responsabilidad velar por los intereses de los menores de edad.", letraNormal));
            celd80.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd80);

            PdfPCell celd81 = new PdfPCell(new Phrase("8.4.", letraBold1));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd81);

            PdfPCell celd82 = new PdfPCell(new Phrase("CREA no se responsabiliza de la información o acciones ejecutadas por los representantes de las personas naturales o jurídicas.", letraNormal));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd82);

            PdfPCell celd83 = new PdfPCell(new Phrase("8.5.", letraBold1));
            celd83.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83);

            PdfPCell celd84 = new PdfPCell(new Phrase("El SOCIO es el único responsable de entregar la información correcta a CREA entendiendo de que en caso de ser falsa la información, CREA "
            + "está en su pleno derecho de anular y cerrar la cuenta de ahorros.", letraNormal));
            celd84.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84);

            PdfPCell celd83a = new PdfPCell(new Phrase("8.6.", letraBold1));
            celd83a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83a);

            PdfPCell celd84a = new PdfPCell(new Phrase("El SOCIO es el único responsable del manejo de la cuenta de ahorros aperturada, sin embargo, autoriza a CREA para que ejecute todas las "
            + "acciones de diligencia debida que sean necesarias para validar la misma.", letraNormal));
            celd84a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84a);

            PdfPCell celd83b = new PdfPCell(new Phrase("8.7.", letraBold1));
            celd83b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83b);

            PdfPCell celd84b = new PdfPCell(new Phrase("El socio es el único responsable de las autorizaciones que entregue a terceros para realizar actos o solicitudes en su cuenta.", letraNormal));
            celd84b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84b);

            PdfPCell celd83c = new PdfPCell(new Phrase("8.8.", letraBold1));
            celd83c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83c);

            PdfPCell celd84c = new PdfPCell(new Phrase("En caso de registrar firmas indistintas o conjuntas el SOCIO conoce y acepta que es de responsabilidad exclusiva de los socios el manejo y "
            + "buen uso de los productos financieros, aplicativos electrónicos y móviles por lo que, el socio acepta que la COOPERATIVA no será "
            + "responsable por los movimientos o instrucciones que realicen.\n\n", letraNormal));
            celd84c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84c);

            PdfPCell celd85 = new PdfPCell(new Phrase("NOVENA: DERECHOS DE CREA", letraBold));
            celd85.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd85.HorizontalAlignment = Element.ALIGN_LEFT;
            celd85.Colspan = 2;
            tsolIng.AddCell(celd85);

            PdfPCell celd86 = new PdfPCell(new Phrase("9.1.", letraBold1));
            celd86.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd86.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd86);

            PdfPCell celd87 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas.", letraNormal));
            celd87.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd87.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd87);

            PdfPCell celd88 = new PdfPCell(new Phrase("9.2.", letraBold1));
            celd88.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd88.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd88);

            PdfPCell celd89 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el SOCIO pueda realizar por día.\n\n", letraNormal));
            celd89.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd89);

            PdfPCell celd90 = new PdfPCell(new Phrase("DÉCIMA: OBLIGACIONES DE CREA", letraBold));
            celd90.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd90.HorizontalAlignment = Element.ALIGN_LEFT;
            celd90.Colspan = 2;
            tsolIng.AddCell(celd90);

            PdfPCell celd91 = new PdfPCell(new Phrase("10.1.", letraBold1));
            celd91.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd91.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd91);

            PdfPCell celd92 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución de aquellas instrucciones que el SOCIO efectúe con el "
            + "cumplimiento de los requerimientos establecidos en el sistema salvo que, por razones de seguridad y causas ajenas de CREA, no puedan realizarse.", letraNormal));
            celd92.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd92.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd92);

            PdfPCell celd93 = new PdfPCell(new Phrase("10.2.", letraBold1));
            celd93.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd93);

            PdfPCell celd94 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del SOCIO cuando sea por: a) Solicitud del titular. b) Petición de la autoridad judicial "
            + "competente, c) Para completar las transferencias, d) Si el SOCIO autoriza a un tercero o e) Cuando la Cooperativa requiera a fin de iniciar "
            + "trámites judiciales y para gestiones de cobranza.", letraNormal));
            celd94.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd94);

            PdfPCell celd95 = new PdfPCell(new Phrase("10.3.", letraBold1));
            celd95.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd95);

            PdfPCell celd96 = new PdfPCell(new Phrase("Mantendrá todas las medidas de seguridad que sean necesarias para reducir los riesgos de la manipulación de los servicios electrónicos.\n\n", letraNormal));
            celd96.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd96);

            PdfPCell celd99 = new PdfPCell(new Phrase("DÉCIMA PRIMERA: DE LAS TRANSFERENCIAS.-", letraBold));
            celd99.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd99.HorizontalAlignment = Element.ALIGN_LEFT;
            celd99.Colspan = 2;
            tsolIng.AddCell(celd99);

            PdfPCell celd100 = new PdfPCell(new Phrase("11.1.", letraBold1));
            celd100.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd100.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd100);

            PdfPCell celd101 = new PdfPCell(new Phrase("Se entiende como fondos disponibles aquellos que no están sujetos a retención.", letraNormal));
            celd101.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd101);

            PdfPCell celd102 = new PdfPCell(new Phrase("11.2.", letraBold1));
            celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd102);

            PdfPCell celd103 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información, transacciones y otras pérdidas causadas por fallos en su "
            + "computadora, dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que CREA no es responsable por daños "
            + "ocasionados a su equipo, su información o sus programas, causados por virus, troyanos, malware, hackers u otros daños que puedan "
            + "introducirse en su equipo en el transcurso de la interacción por internet.", letraNormal));
            celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd103);

            PdfPCell celd104 = new PdfPCell(new Phrase("11.3.", letraBold1));
            celd104.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104);

            PdfPCell celd105 = new PdfPCell(new Phrase("Las transferencias realizadas con el ID. y contraseña registrados por el SOCIO serán consideradas válidas y realizadas por él /ella. En caso "
            + "de que hayan sido vulneradas y dichas acciones no hayan sido realizadas por el SOCIO deberá cambiar la contraseña inmediatamente y en "
            + "caso de requerir ayuda con el bloqueo de los servicios electrónicos deberá comunicarse con CREA por medio de sus canales oficiales "
            + "determinados en su página web www.crea.fin.ec o al call center 075005500.", letraNormal));
            celd105.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105);

            PdfPCell celd104a = new PdfPCell(new Phrase("11.4.", letraBold1));
            celd104a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104a);

            PdfPCell celd105ab = new PdfPCell(new Phrase("Las transferencias recibidas o enviadas a otras instituciones se procesarán en la medida en que funcionen la operatividad de CREA "
            + "y de las otras Entidad Financieras.\n\n", letraNormal));
            celd105ab.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105ab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105ab);

            PdfPCell celd105a = new PdfPCell(new Phrase("DÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE.-", letraBold));
            celd105a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd105a.Colspan = 2;
            tsolIng.AddCell(celd105a);

            PdfPCell celd106 = new PdfPCell(new Phrase("12.1.", letraBold1));
            celd106.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd106);

            PdfPCell celd107 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el SOCIO, si estos son el resultado de interrupciones de los servicios financieros, de electricidad, mala "
            + "manipulación, uso indebido y las demás que se establezcan en este acuerdo.", letraNormal));
            celd107.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd107.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd107);

            PdfPCell celd108 = new PdfPCell(new Phrase("12.2.", letraBold1));
            celd108.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd108.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd108);

            PdfPCell celd109 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraNormal));
            celd109.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd109.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd109);

            PdfPCell celd110 = new PdfPCell(new Phrase("12.3.", letraBold1));
            celd110.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd110.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd110);

            PdfPCell celd111 = new PdfPCell(new Phrase("Por la información que solicite las autoridades competentes; ", letraNormal));
            celd111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd111);

            PdfPCell celd112 = new PdfPCell(new Phrase("12.4.", letraBold1));
            celd112.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd112);

            PdfPCell celd113 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones del SOCIO que hayan sido procesadas basadas en datos "
            + "incorrectos incompletos, errados o que de alguna forma resulten equívocos."
            + "forma resulten equívocos.", letraNormal));
            celd113.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd113.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd113);

            PdfPCell celd114 = new PdfPCell(new Phrase("12.5.", letraBold1));
            celd114.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd114.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd114);

            PdfPCell celd115 = new PdfPCell(new Phrase("Por uso indebido de la ID y/o contraseñas de personas no autorizadas.", letraNormal));
            celd115.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd115);

            PdfPCell celd116 = new PdfPCell(new Phrase("12.6.", letraBold1));
            celd116.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd116);

            PdfPCell celd117 = new PdfPCell(new Phrase("Por pérdida, daño o por mala manipulación de los servicios electrónicos.", letraNormal));
            celd117.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd117);

            PdfPCell celd118 = new PdfPCell(new Phrase("12.7.", letraBold1));
            celd118.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd118);

            PdfPCell celd119 = new PdfPCell(new Phrase("Por daños en los sistemas de otras entidades o instituciones financieras para la realización de transferencias.", letraNormal));
            celd119.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd119.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd119);

            PdfPCell celd120 = new PdfPCell(new Phrase("12.8.", letraBold1));
            celd120.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd120.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd120);

            PdfPCell celd121 = new PdfPCell(new Phrase("Por las demás causas estipuladas en este contrato.\n\n", letraNormal));
            celd121.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd121);

            PdfPCell celd121a = new PdfPCell(new Phrase("DÉCIMA TERCERA: ACUERDO DE LAS PARTES.-", letraBold));
            celd121a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd121a.Colspan = 2;
            tsolIng.AddCell(celd121a);

            PdfPCell celd122 = new PdfPCell(new Phrase("13.1.", letraBold1));
            celd122.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd122);

            PdfPCell celd123 = new PdfPCell(new Phrase("El SOCIO se compromete a hacer uso correcto del sistema de web transaccional y App, para así disminuir los riesgos de interacciones "
            + "ilegítima, ilegales o fraudulentas.", letraNormal));
            celd123.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd123);

            PdfPCell celd124 = new PdfPCell(new Phrase("13.2.", letraBold1));
            celd124.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd124);

            PdfPCell celd125 = new PdfPCell(new Phrase("El SOCIO reconoce que CREA no tiene la obligación de investigar sobre la manipulación de contraseñas o usuarios realizados con la ID, "
            + "usuario o contraseña del el /ella, tampoco sobre transacciones u operaciones realizadas.", letraNormal));
            celd125.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd125);

            PdfPCell celd126 = new PdfPCell(new Phrase("13.3.", letraBold1));
            celd126.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd126);

            PdfPCell celd127 = new PdfPCell(new Phrase("CREA se reserva el derecho a suspender el servicio electrónico en caso de que el SOCIO incumpla el presente acuerdo o manipule "
            + "fraudulentamente los canales electrónicos.", letraNormal));
            celd127.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd127.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd127);

            PdfPCell celd128 = new PdfPCell(new Phrase("13.4.", letraBold1));
            celd128.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd128.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd128);

            PdfPCell celd129 = new PdfPCell(new Phrase("El SOCIO asume la responsabilidad por las transacciones autorizadas previamente a la cancelación del uso de los servicios electrónicos."
            , letraNormal));
            celd129.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd129.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd129);

            PdfPCell celd130 = new PdfPCell(new Phrase("13.5.", letraBold1));
            celd130.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130);

            PdfPCell celd131 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes en caso de que el SOCIO incumpla el presente contrato o vulnere "
            + "los derechos de CREA.", letraNormal));
            celd131.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131);

            PdfPCell celd130a = new PdfPCell(new Phrase("13.6.", letraBold1));
            celd130a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130a);

            PdfPCell celd131a = new PdfPCell(new Phrase("EL SOCIO será el responsable del uso y manipulación de las tarjetas solicitadas, así como de su seguridad y custodio.", letraNormal));
            celd131a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131a);

            PdfPCell celd130b = new PdfPCell(new Phrase("13.7.", letraBold1));
            celd130b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130b);

            PdfPCell celd131b = new PdfPCell(new Phrase("El plazo de vigencia de este contrato es indefinido, sin embargo, las partes podrán dar por finalizado en cualquier momento. En caso de que "
            + "sea solicitado por el socio deberá presentar su solicitud de cierre de cuenta en la Cooperativa, quien procederá a verificar que no tenga "
            + "obligaciones pendientes y enviará dentro de los términos normados internamente para conocimiento y aprobación del Consejo de Administración.", letraNormal));
            celd131b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131b);

            PdfPCell celd130c = new PdfPCell(new Phrase("13.8.", letraBold1));
            celd130c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130c);

            PdfPCell celd131c = new PdfPCell(new Phrase("El SOCIO con la firma de este contrato conoce y acepta que es su responsabilidad el manejo de su cuenta, productos y servicios financieros "
            + "que brinda la Cooperativa, así como se obliga a sujetarse y cumplir con los términos y condiciones que con su firma acepta.\n\n", letraNormal));
            celd131c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131c);

            var phrase3 = new Phrase();
            phrase3.Add(new Chunk("DÉCIMA CUARTA.- DEL REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.-", letraBold));
            phrase3.Add(new Chunk("Las  transacciones  serán  registradas por CREA, en la medida que operen sus procesos.\n\n", letraNormal));
            PdfPCell celd2a = new PdfPCell(new Phrase(phrase3));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2a.Colspan = 2;
            tsolIng.AddCell(celd2a);

            var phrase4 = new Phrase();
            phrase4.Add(new Chunk("DÉCIMA QUINTA.- LAVADO DE ACTIVOS.- ", letraBold));
            phrase4.Add(new Chunk("El SOCIO declara que todas las operaciones, trasferencias, transacciones enviadas y "
            + "recibidas provienen de origen lícito y de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o "
            + "tráfico ilícito de sustancias estupefacientes psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran "
            + "tipificados en el Código Orgánico Integral Penal. El SOCIO declara que tiene pleno y claro conocimiento de la normativa vigente que regula el "
            + "sigilo y las responsabilidades civiles y penales que se deriven del Lavado de Activos.\n\n", letraNormal));
            PdfPCell celd2b = new PdfPCell(new Phrase(phrase4));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2b.Colspan = 2;
            tsolIng.AddCell(celd2b);

            var phrase5 = new Phrase();
            phrase5.Add(new Chunk("DÉCIMA SEXTA: JURISDICCIÓN Y COMPETENCIA: ", letraBold));
            phrase5.Add(new Chunk("En el caso de controversias en la ejecución de este contrato, las partes renuncian fuero y domicilio y se someterán "
            + "expresamente a los jueces y tribunales competentes de la ciudad de " + sCiudad + ", provincia del " + sProvincia + " y al trámite establecido en la ley.\n\n\n\n", letraNormal));
            PdfPCell celd2c = new PdfPCell(new Phrase(phrase5));
            celd2c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2c.Colspan = 2;
            tsolIng.AddCell(celd2c);

            Doc.Add(tsolIng);

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario=" + dt.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }

            #region FIRMA IMPRIME
            var phraseF1 = new Phrase();
            phraseF1.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF1.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF1.Add(new Chunk(nombreUsuImprime.ToUpper() + "\n", letraNormal));
            phraseF1.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF1.Add(new Chunk(usuImpCargo.ToUpper() + "\n\n", letraNormal));
            PdfPCell celd32a = new PdfPCell(new Phrase(phraseF1));
            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd32a);
            #endregion
            //***FIRMAS DEL REPRESENTANTE CUANDO EL SOCIO ES MENOS DE EDAD
            if (lblTipoCuenta.Text.Equals("RP") || lblTipoCuenta.Text.Trim().Length == 0)
            {
                var phraseF2 = new Phrase();
                phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF2.Add(new Chunk("TITULAR : ", letraBold));
                phraseF2.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(txtCedula.Text + "\n", letraNormal));
                phraseF2.Add(new Chunk("R.L.           : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n\n", letraNormal));
                PdfPCell celfirmasa = new PdfPCell(new Phrase(phraseF2));
                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                tfirm.AddCell(celfirmasa);
            }
            else
            {
                var phraseF2 = new Phrase();
                phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF2.Add(new Chunk("TITULAR : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("R.L.           : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n", letraNormal));
                PdfPCell celfirmasa = new PdfPCell(new Phrase(phraseF2));
                celfirmasa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirmasa.HorizontalAlignment = Element.ALIGN_LEFT;
                tfirm.AddCell(celfirmasa);
            }

            #region FIRMA IMPRIME
            var phraseF3 = new Phrase();
            phraseF3.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
            phraseF3.Add(new Chunk("NOMBRE   :  ", letraBold));
            phraseF3.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n", letraNormal));
            phraseF3.Add(new Chunk("CARGO      :  ", letraBold));
            phraseF3.Add(new Chunk(dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n", letraNormal));
            PdfPCell celd32b = new PdfPCell(new Phrase(phraseF3));
            celd32b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32b.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32b.Colspan = 2;
            tfirm.AddCell(celd32b);
            #endregion


            var phrase6 = new Phrase();
            phrase6.Add(new Chunk("\n\nDECLARACIÓN DE REGISTRO DE FIRMA:  \n\n", letraBold));
            phrase6.Add(new Chunk("Yo " + txtCliente.Text + " que en esta fecha " + sCiudad + ", " + sDia + "/" + sMes + "/" + sAnio + " al haber presentado la solicitud de admisión "
            + "como socio de la Cooperativa de Ahorro y Crédito “CREA” Ltda., declaro que la firma y rúbrica que constan en la solicitud de apertura de cuenta "
            + "y la que consta en esta suscripción será la que utilizaré dentro de las transacciones de depósito y retiro de dinero y más documentos que la "
            + "Cooperativa requiera sea suscrito por el compareciente, por cuanto es la que uso tanto en mis actos y contratos privados y públicos, y es igual a "
            + "la que consta en mi cédula de ciudadanía.\n\n", letraNormal));
            PdfPCell celd2d = new PdfPCell(new Phrase(phrase6));
            celd2d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2d.Colspan = 2;
            tfirm.AddCell(celd2d);

            if (lblTipoCuenta.Text.Equals("RP") || lblTipoCuenta.Text.Trim().Length == 0)
            {
                var phraseF2 = new Phrase();
                phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF2.Add(new Chunk("TITULAR : ", letraBold));
                phraseF2.Add(new Chunk(txtCliente.Text + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(txtCedula.Text + "\n", letraNormal));
                phraseF2.Add(new Chunk("R.L.           : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n\n", letraNormal));
                PdfPCell celfirma1 = new PdfPCell(new Phrase(phraseF2));
                celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
                celfirma1.Colspan = 2;
                tfirm.AddCell(celfirma1);
            }
            else
            {
                var phraseF2 = new Phrase();
                phraseF2.Add(new Chunk("\n\n\n\n____________________________________________" + "\n                                        FIRMA\n\n", letraBoldN));
                phraseF2.Add(new Chunk("TITULAR : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("R.L.           : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dtn.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString() + "\n", letraNormal));
                phraseF2.Add(new Chunk("C.I.            : ", letraBold));
                phraseF2.Add(new Chunk(dtn.Tables[0].Rows[0]["SING_CEDULA_REPRESENTANTE"].ToString() + "\n\n", letraNormal));
                PdfPCell celfirma1 = new PdfPCell(new Phrase(phraseF2));
                celfirma1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celfirma1.HorizontalAlignment = Element.ALIGN_LEFT;
                celfirma1.Colspan = 2;
                tfirm.AddCell(celfirma1);
            }
            string sFechaActual = System.DateTime.Now.ToString();

            Doc.Add(tfirm);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION DATOS MENOR EDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION DATOS MENOR EDAD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlTipoCuenta_TextChanged(object sender, EventArgs e)
    {
        /*if (ddlTipoCuenta.SelectedValue == "RP")
        {
            btnCargaMenoresEdad.Visible = true;
            ModalPopupExtender3.Show();

        }
        else
            btnCargaMenoresEdad.Visible = false;*/
        ModalPopupExtender3.Show();

    }

    protected void btnCargaMenoresEdad_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).DatosSocioMenoresEdad(txtSocio.Text, "1", out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    grdMenorEdad.DataSource = dt.Tables[0];
                    grdMenorEdad.DataBind();
                    ModalPopupExtender8.Show();
                }
                else
                {
                    lblMensaje.Text = "No existen menores de edad ingresados para este socio...";
                    ModalPopupExtender3.Show();
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MENOR EDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MENOR EDAD");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MENOR EDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MENOR EDAD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void txtCedulaMenor_TextChanged(object sender, EventArgs e)
    {

    }

    protected void grdMenorEdad_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCedMenorEdad = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblCiMenor")).Text;
                txtSinonimoCuenta.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblNombreMenor")).Text;
                txtCedulaBeneficiario.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblCiMenor")).Text;
                txtNombreBeneficiario.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblNombreMenor")).Text;
                lblCodMenorEdad.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblCodMenorEdad")).Text;
                ModalPopupExtender3.Show();
            }
            catch (Exception ex)
            { }
        }
    }


    protected void chkSelecImp_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdCuentas.Rows.Count; i++)
        {

            if (((CheckBox)grdCuentas.Rows[i].FindControl("chkSelecImp")).Checked)
            {
                lblCodProdAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCodProducto")).Text;
                lblCuentaAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtNumCuenta")).Text;
            }
        }
    }

    protected void ddlTipoUsuario_SelectedIndexChanged(object sender, EventArgs e)
    {
        divUsuarioClave.Visible = false;
        divEstado.Visible = false;

        if (lnkBtnGenerarClave.Text == "Generar")
        {
            txtUsuarioWeb.Text = "";
            txtClaveWeb.Text = "";
        }

        if (ddlTipoUsuario.SelectedValue != "N")
        {
            divUsuarioClave.Visible = true;
            divEstado.Visible = true;
        }

        ModalPopupExtender5.Show();
    }

    #region USUARIOS WEB
    protected void lnkBtnGenerarClave_Click(object sender, EventArgs e)
    {
        string sUsuarioWeb, sClaveWeb;

        try
        {

            #region Se valida que no tenga una clave temporal vigente
            //ResetUsuarioClaveWeb resetUser = new ResetUsuarioClaveWeb((objGeneral)Session["servidor"]);
            //bool passActive = resetUser.ValidaClaveTemporalVigente(txtNumeroCedulaCtaAPP.Text, txtCodSocioAPPWEB.Text, out sError);

            //if (sError.Length == 0)
            //{
            //    if (passActive)
            //    {
            //        ModalPopupExtender5.Show();
            //        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            //        lblMensajeErrorCtaAPP.Text = "Usuario tiene una clave temporal vigente.";
            //        return;
            //    }
            //}
            //else
            //{
            //    ModalPopupExtender5.Show();

            //if (sError.Length == 0)
            //{
            //    if (passActive)
            //    {
            //        ModalPopupExtender5.Show();
            //        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            //        lblMensajeErrorCtaAPP.Text = "Usuario tiene una clave temporal vigente.";
            //        return;
            //    }
            //}
            //else
            //{
            //    ModalPopupExtender5.Show();

            //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDAR GENERA NUEVA CLAVE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //    if (sMensajeErrorAUDI.Length == 0)
            //    {
            //        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            //        lblMensajeErrorCtaAPP.Text = "ERROR: VALIDAR GENERA NUEVA CLAVE <br>" + sMensajeAUDI;
            //        return;
            //    }
            //    else
            //    {
            //        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            //        lblMensajeErrorCtaAPP.Text = sEtiquetaAUDI + "<br>" + sMensajeErrorAUDI;
            //        return;
            //    }
            //}
            #endregion

            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).sGeneraClaveUsuario(txtSocio.Text, out sUsuarioWeb, out sClaveWeb, out sError);
            if (sError.Length == 0)
            {
                if (lnkBtnGenerarClave.Text == "Generar")
                    txtUsuarioWeb.Text = txtApellidoPatCtaAPP.Text.Substring(0, 1) + txtApellidoMatCtaAPP.Text + sUsuarioWeb;

                if (lblAuxTipoUsuario.Text == "N")
                    txtUsuarioWeb.Text = txtApellidoPatCtaAPP.Text.Substring(0, 1) + txtApellidoMatCtaAPP.Text + sUsuarioWeb;

                //--Enviar Clave por Correo
                txtClaveWeb.Text = sClaveWeb;
                txtClaveWeb.Visible = false;

                txtClaveWebAux.Text = this.EnmascararClaveWeb(sClaveWeb);
                txtClaveWebAux.Visible = true;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CLAVE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeErrorCtaAPP.Text = "ERROR: GENERAR CLAVE <br>" + sMensajeAUDI;
                    return;
                }
                else
                {
                    lblMensajeErrorCtaAPP.Text = sEtiquetaAUDI + "<br>" + sMensajeErrorAUDI;
                    return;
                }
            }

            ModalPopupExtender5.Show();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CLAVE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeErrorCtaAPP.Text = "Exception: GENERAR CLAVE <br>" + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensajeErrorCtaAPP.Text = sEtiquetaAUDI + "<br>" + sMensajeErrorAUDI;
                return;
            }
        }
    }
    #endregion

    #region ASIGNACION AUTOMATICA
    protected void btnAsignacionAutomatica_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlCanalAuto.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el Canal para continuar..");
                return;
            }
            if ((new clsInformacion((objGeneral)Session["servidor"])).Asignacion_Cuentas(txtSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodSuc, ddlCanalAuto.SelectedValue, out sError))
            {
                if (sError.Length == 0)
                {
                    string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");
                    txtValorRiesgo.Text.Replace(",", ".");

                    //if (txtDesRiesgo.Text.Length == 0)
                    //{
                    //    sendMailIncompleto();
                    //}
                    //else
                    //{
                    //    if (txtValorRiesgo.Text.Length != 0)
                    //    {
                    //        txtValorRiesgo.Text.Replace(",", ".");
                    //        if (Convert.ToDouble(txtValorRiesgo.Text) >= 3.5)
                    //        {
                    //            sendMailRiego();
                    //        }
                    //    }
                    //}

                    OKMessageBox1.ShowMessage("Las cuentas se crearon exitosamente");

                    Button1_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ASIGNACION CUENTAS AUTOMATICAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ASIGNACION CUENTAS AUTOMATICAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNACION CUENTAS AUTOMATICAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ASIGNACION CUENTAS AUTOMATICAS");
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

    #region Encriptar Usuario 
    protected string EnmascararUsuarioWeb(string user)
    {
        string userMascarade = "";
        try
        {
            //Variables Generales
            string userAux = user;
            int tamanioUserAux = user.Length;
            string startUser = "";
            string endUser = "";
            int tamanioMainUser = 0;
            string mainUser = "";

            if (tamanioUserAux > 4) //--OK
            {
                startUser = userAux.Substring(0, 2);
                endUser = userAux.Substring(userAux.Length - 1, 1);
                tamanioMainUser = tamanioUserAux - startUser.Length - endUser.Length;
            }

            for (int j = 0; j < tamanioMainUser; j++)
            {
                mainUser += "X";
            }

            userMascarade = startUser + mainUser + endUser;
        }
        catch (Exception ex)
        {
            log.Error("FORMA: " + CODIGO_OPCION + "DESCRIPCION: Error al enmascarar nombre del usuario" + "ERROR: " + ex.ToString() + "\n");
        }

        return userMascarade;
    }
    #endregion

    protected void lnkBtnOlvidoUsuario_Click(object sender, EventArgs e)
    {
        try
        {
            //--Se envia notificion Reset Clave
            SendMailNewNotificationCrea sendMail = new SendMailNewNotificationCrea();

            string templateMail = sendMail.GetTemplateGenericoMailCrea();
            CultureInfo cultures = new CultureInfo("en-US");
            string terminal = ((objUsario)Session["usuarios"]).SNombreMaquina;

            if (templateMail != null)
            {
                string htmlBodyPV = @"<div style='overflow-x: auto;'>
                                   <div style='text-align: center;'>
                                        <p>COOPERATIVA CREA notifica que el <b>[fecha]</b> Ud. ha solicitado el envío de su usuario para acceder a Crea Virtual:</p>
                                    </div>
                                    <div style='text-align: center; margin-top: 3%;'>
                                        <p>Usuario de empresas: <b>[usuarioEmpresa]</b></p>
                                    </div>
                                    <div style='text-align: justify; margin-top: 3%;'>
                                        <p>Si Ud. no ha realizado la solicitud, comuníquese inmediatamente a nuestro Contact Center <b>07500 - 5500.</b></p>
                                    </div>
                                </div>";

                //***Datos Body
                htmlBodyPV = htmlBodyPV.Replace("[usuarioEmpresa]", txtUsuarioWeb.Text);
                htmlBodyPV = htmlBodyPV.Replace("[terminal]", terminal);
                htmlBodyPV = htmlBodyPV.Replace("[fecha]", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));


                //---Remplazo [title] y [body] de la plantilla generica
                string socio = String.Format("{0} {1} {2}", txtApellidoPatCtaAPP.Text, txtApellidoMatCtaAPP.Text, txtNombresCtaAPP.Text);
                templateMail = templateMail.Replace("[title]", String.Format("Estimado(a) socio(a): <b>{0}</b>", socio));
                templateMail = templateMail.Replace("[body]", htmlBodyPV);
            }
            else
            {
                log.Error("FORMA: " + CODIGO_OPCION + "ERROR: Ocurrio un error al obtener la Plantilla Generica (CreaGenericoTemplateMail.html). OPCION: OLVIDO USUARIO \n");
            }

            RequestNewNotificacionSendMail requestMail = new RequestNewNotificacionSendMail()
            {
                usar_plantilla = false,
                codigo_canal = 4,
                terminal = terminal,
                email_destino = new List<listEmail>() { new listEmail() { email = txtEmailAPPWEB.Text } },
                attachments = new List<Attachments>() { },
                asunto = "OLVIDO DE USUARIO",
                email_remitente = "creavirtual@crea.fin.ec",
                titulo = "COOPERATIVA CREA",
                html = templateMail
            };

            string jsonRequest = new JavaScriptSerializer().Serialize(requestMail);
            var notificationMail = sendMail.SendMail(lblUrlSendMail.Text, jsonRequest);

            if (notificationMail.success)
            {
                ModalPopupExtender5.Show();
                //OKMessageBox1.ShowMessage("El nombre del usuario fue enviado a su correo electronico.", "Notificacion Usuario");
                //return;

                lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.DarkGreen;
                lblMensajeErrorCtaAPP.Text = "El nombre del usuario fue enviado a su correo electrónico.";

            }
            else
            {
                ModalPopupExtender5.Show();
                lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
                lblMensajeErrorCtaAPP.Text = "Ha ocurrido un error al enviar el correo electrónico con nombre del usuario.";

                //OKMessageBox1.ShowMessage(sError, "Notificacion Usuario");
                //return;
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender5.Show();
            log.Error(ex + "\n");
            lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            lblMensajeErrorCtaAPP.Text = "Exception: Ha ocurrido un error al enviar el correo electrónico con nombre del usuario.";
        }
    }

    #region Encriptar Clave 
    protected string EnmascararClaveWeb(string clave)
    {
        string userMascarade = "";
        try
        {
            //Variables Generales
            string passAux = clave;
            int tamanioPassAux = clave.Length;
            string mainPass = "";

            for (int j = 0; j < tamanioPassAux; j++)
            {
                mainPass += "*";
            }

            userMascarade = mainPass;
        }
        catch (Exception ex)
        {
            log.Error("FORMA: " + CODIGO_OPCION + "DESCRIPCION: Error al enmascarar clave del usuario" + "ERROR: " + ex.ToString() + "\n");
        }

        return userMascarade;
    }
    #endregion

    protected void ObtenerUrlNotificacionCrea(int ambiente)
    {
        string sError;
        ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
        CredencialesProducto credencialesApiSendMail = procCommons.GetCredencialesProducto(ambiente, 7, out sError);

        if (sError.Length != 0)
        {
            log.Error(String.Format(" ERROR URL APIREST SENDMAIL: {0}\n", sError));
            OKMessageBox1.ShowMessage("Ha ocurrido un error al obtener parametrización de URL.", "ERROR : PARAMETRIZACIÓN URL SENDMAIL");
            return;
        }

        lblUrlSendMail.Text = credencialesApiSendMail.Url;
    }
}
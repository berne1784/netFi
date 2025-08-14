using System;
using System.Web;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using CapaDeDatosColegios;
using System.IO;
using System.Net;
using System.Diagnostics;
using CapaDeDatosMantenimiento;
using System.Text.RegularExpressions;
using CapaDeDatosLDAP;
using CapaDeDatosSeguridades;
using System.Web.Script.Serialization;

public partial class login : System.Web.UI.Page

{

    string sError;

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_Ok1ButtonPressed);
        if (!IsPostBack)
        {
            try
            {

                lblMensaje.Text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                lblIpMaquina.Text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                string sUser, sPassword, sServidor;
                string sFile = "archivo.txt";//Request["p"].ToString() + ".txt";
                string sConfig = "configuracion.txt";
                sFile = Server.MapPath("~/archi/" + sFile);
                sConfig = Server.MapPath("~/archi/" + sConfig);
                //Label1.Text = sFile;
                if (File.Exists(sFile))
                {
                    // Read the file as one string.
                    StreamReader myFile = new StreamReader(sFile);
                    string myString = myFile.ReadToEnd();
                    myString = myString.Replace("\n", "");
                    myString = myString.Replace("\r", "");
                    myFile.Close();

                    ViewState.Add("archivo", myString);

                    if (File.Exists(sConfig))
                    {
                        StreamReader myConfig = new StreamReader(sConfig);
                        string sConfiguracion = myConfig.ReadToEnd();
                        sConfiguracion = sConfiguracion.Replace("\n", "");
                        sConfiguracion = sConfiguracion.Replace("\r", "");
                        myConfig.Close();

                        char[] delimiterChars = { '|' };
                        string[] words = sConfiguracion.Split(delimiterChars);

                        sUser = "COOPCREA";
                        sPassword = "a12345";
                        sServidor = "10.1.198.43/dbcore";

                        //sUser = clsEncryptAES.DecryptStringAES(words[0]);
                        //sPassword = clsEncryptAES.DecryptStringAES(words[1]);
                        //sServidor = "CREA";
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No se encuentra la configuración. Por favor informe a sistemas");
                        return;
                    }

                    objGeneral obj = new objGeneral(sUser, sPassword, sServidor);
                    Session.Add("servidor", obj);
                    try
                    {
                        DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosEmpresa(out sError);
                        cmbEmpresa.DataTextField = "nombre";
                        cmbEmpresa.DataValueField = "codigo_empresa";
                        cmbEmpresa.DataSource = dt.Tables[0];
                        cmbEmpresa.DataBind();
                        cmbEmpresa_SelectedIndexChanged(null, null);
                    }
                    catch (Exception ee)
                    {
                        lblMensaje.Text = sError + " " + ee.Message;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se puede acceder al sistema. Por favor informe a sistemas...");
                    ViewState.Add("archivo", "NO");
                    return;
                }

                Valida(false, true);//***ORIGINAL false, true
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Ha acurrido un error al momento de cargar la información del sistema..." + "" + ex.Message);
            }
        }
    }

    private void InformacionUsuario(out string sIpPublica, out string sUserHostAddres, out string sUserAgente,
                                    out string sUserHostName, out string sServerRemoto, out string sMensajeError, out string sEtiqueta)
    {
        sIpPublica = ""; sUserHostAddres = ""; sUserAgente = "";
        sUserHostName = ""; sServerRemoto = ""; sMensajeError = ""; sEtiqueta = "";
        try
        {
            String htmlIpPublica = String.Empty;

            // Solicitud Web:
            WebRequest solicitudWeb = WebRequest.Create("http://checkip.dyndns.org/");
            HttpRequest request = base.Request;
            try
            {
                // Recuperación de código HTML que contiene la dirección IP pública:
                using (WebResponse respuestaWeb = solicitudWeb.GetResponse())
                using (StreamReader stream = new StreamReader(respuestaWeb.GetResponseStream()))
                {
                    htmlIpPublica = stream.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                htmlIpPublica = request.ServerVariables["REMOTE_ADDR"];
            }

            // Expresión regular para una dirección IP:
            Regex regexIp = new Regex(@"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b");
            MatchCollection resultado = regexIp.Matches(htmlIpPublica);

            sIpPublica = resultado[0].ToString();

            sUserHostAddres = request.UserHostAddress;
            sUserAgente = request.UserAgent;
            sUserHostName = request.UserHostName;
            sServerRemoto = request.ServerVariables["REMOTE_ADDR"];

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

            sEtiqueta = "Exception : DATOS USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los datos del usuario..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    void omb_Ok1ButtonPressed(object senser, EventArgs e)
    {
        Response.Redirect("~/Default2.aspx");
    }

    void Valida(bool b, bool b1)
    {
        sNomEmp.Visible = b;
        sNomEmp1.Visible = b;
        sNomAgen.Visible = b;
        sNomAgen1.Visible = b;
        sNomSuc.Visible = b;
        sNomSuc1.Visible = b;
        sPeriodos.Visible = b;
        sPeridosAnt.Visible = b;
        sUser.Visible = b;
        sUser1.Visible = b;
        sContrasena.Visible = b;
        sConttrasena1.Visible = b;
        sBtnIngresar.Visible = b;

        srblSelec.Visible = b1;
        sPasswordFinanUni.Visible = b1;
    }

    public void MensajesUsuario(string sCodigoUsuario, out DataSet ds, out string sMensaje, out string sEtiqueta)
    {
        string sPv_Error;

        sMensaje = "";
        sEtiqueta = "";

        ds = null;

        try
        {
            ds = (new clsMantenimiento((objGeneral)Session["servidor"])).MensajesUsuarios(sCodigoUsuario, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : MENSAJES USUARIO";
                    sMensaje = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : MENSAJES USUARIO";
                sMensaje = sError;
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

            sEtiqueta = "Exception : MENSAJES USUARIO";
            sMensaje = "Ha ocurrido un error al momento de recuperar los mensajes del usuario..." + "<br>" +
                       "Mensaje de Error: " + ex.Message + "<br>" +
                       "Número Línea: " + linea;
        }
    }

    private void GuardarEstadoMensaje(string sCodigoUsuario, DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarEstadosMensajes(sCodigoUsuario, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR MENSAJE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR MENSAJE";
                sMensajeError = sPV_Error;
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

            sEtiqueta = "Exception : MENSAJES USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los mensajes del usuario..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;

        }
    }

    public void sDatosInstitucion(out string sMensaje, out string sEtiqueta, out string sCodigoInstitucion)
    {
        string sPv_Error = "";

        sMensaje = "";
        sEtiqueta = "";
        sCodigoInstitucion = "";

        try
        {
            string st = (new clsColegios((objGeneral)Session["servidor"])).ValidaInstituciones(txtClave.Text, out sCodigoInstitucion, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : DATOS INSTITUCIÓN";
                    sMensaje = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA DATOS INSTITUCIÓN";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : VALIDA DATOS INSTITUCIÓN";
            sMensaje = "" + ex + sPv_Error + sError;
        }
    }

    private void Acceso(out string sIPOUT, out string sHostNameDBOUT, out string sImpresoraOUT, out string sMensajeInfoOUT, out string sMensajeOUT, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sIPOUT = "";
        sHostNameDBOUT = "";
        sImpresoraOUT = "";
        sMensajeInfoOUT = "";
        sMensajeOUT = "";
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        string sArchivo = ViewState["archivo"].ToString();

        try
        {
            string sMensaje;
            string[] sArr = sArchivo.Split('|');
            string sCodigoE = cmbEmpresa.SelectedValue.ToString();
            string sCodigoS = cmbSucursal.SelectedValue.ToString();
            string sCodigoU = cmbUsuarios.SelectedValue.ToString();

            string HostName = sArr[2];
            string sIP = sArr[3];
            sIPOUT = sIP;

            string sHostNameDB, sImpresora, sMensajeInfo;

            string sIpPublica, sUserHostAddres, sUserAgente, sUserHostName, sServerRemoto;

            InformacionUsuario(out sIpPublica, out sUserHostAddres, out sUserAgente, out sUserHostName, out sServerRemoto,
                              out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            ds = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosValidaDatos(sCodigoU,
                                    sCodigoE, sCodigoS, lblCodAgencia.Text, txtPassword.Text, HostName.ToUpper(), sIpPublica, sUserHostAddres, sUserAgente,
                                    out sHostNameDB, out sImpresora, out sMensajeInfo, out sMensaje, out sError);
            if (sError.Length == 0)
            {
                sHostNameDBOUT = sHostNameDB;
                sImpresoraOUT = sImpresora;
                sMensajeOUT = sMensaje;
                sMensajeInfoOUT = sMensajeInfo;
            }
            else
            {
                sEtiqueta = "ERROR : DATOS ACCESO";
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

            sEtiqueta = "Exception : DATOS ACCESO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los datos del Acceso..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    protected void cmbEmpresa_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sCodigo = cmbEmpresa.SelectedValue.ToString();
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(sCodigo, out sError);
            cmbSucursal.DataTextField = "descripcion";
            cmbSucursal.DataValueField = "codigo_sucursal";
            cmbSucursal.DataSource = dt.Tables[0];
            cmbSucursal.DataBind();
            cmbSucursal_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensaje.Text = sError;
        }
    }

    protected void cmbSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sCodigoE = cmbEmpresa.SelectedValue.ToString();
            string sCodigoS = cmbSucursal.SelectedValue.ToString();
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosAgencia(sCodigoE, sCodigoS, lblCodigoIns.Text, out sError);
            lblAgencia.Text = dt.Tables[0].Rows[0]["DESCRIPCION"].ToString();
            lblCodAgencia.Text = dt.Tables[0].Rows[0]["codigo_agencia"].ToString();
            cmbUsuarios.DataTextField = "nombres";
            cmbUsuarios.DataValueField = "codigo_usuario";
            cmbUsuarios.DataSource = dt.Tables[1];
            cmbUsuarios.DataBind();

            dt = (new clsContabilidad((objGeneral)Session["servidor"])).CargaP_LISTAR_PERIODOS(sCodigoE, sCodigoS, out sError);
            lstPeriodos.DataTextField = "per_descripcion";
            lstPeriodos.DataValueField = "per_codigo";
            lstPeriodos.DataSource = dt.Tables[0];
            lstPeriodos.DataBind();
            lstPeriodos.SelectedIndex = 0;
        }
        catch
        {
            lblMensaje.Text = sError;
        }

    }
    protected void cmdAceptar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtPassword.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la contaseña.");
                return;
            }

            if (chkPerAnteriores.Checked == false)
            {
                string anio = System.DateTime.Now.Year.ToString();
                if (lstPeriodos.SelectedValue != anio)
                {
                    OKMessageBox1.ShowMessage("Seleccionar el Periodo Correcto...");
                    return;
                }
            }

            if (chkPerAnteriores.Checked == true)
            {
                int ianioactual = Convert.ToInt16(System.DateTime.Now.Year.ToString());
                int ianioperiodo = Convert.ToInt16(lstPeriodos.SelectedValue);


                if (ianioperiodo > ianioactual)
                {
                    OKMessageBox1.ShowMessage("Seleccionar el Periodo Correcto...");
                    return;
                }
            }

            string sMensajeErro, sEtiqueta;

            DataSet dt, ds;

            string sArchivo = ViewState["archivo"].ToString();
            if (!sArchivo.Equals("NO"))
            {
                string sDatos, sExceptionWS, sIPOUT, sHostNameDBOUT, sImpresoraOUT, sMensajeInfoOUT, sMensajeOUT;

                //(new clsLDAP()).sDatosUsuario((objGeneral)Session["servidor"], cmbUsuarios.SelectedValue,txtPassword.Text, out sDatos, out sExceptionWS);
                if (true)
                {
                    //var sDatosLDAP = new JavaScriptSerializer().Deserialize<clsJSON>(sDatos);

                    if (true)
                    {
                        Acceso(out sIPOUT, out sHostNameDBOUT, out sImpresoraOUT, out sMensajeInfoOUT, out sMensajeOUT, out dt, out sMensajeErro, out sEtiqueta);
                        if (sMensajeErro.Length == 0)
                        {
                            lblMensaje.Text = sMensajeOUT;

                            if (sMensajeOUT.Equals("V"))
                            {
                                //PASS_BD  codigo_usuario_bd

                                objGeneral objGen = new objGeneral(dt.Tables[0].Rows[0]["CODIGO_USUARIO_BD"].ToString(),
                                                                   "a12345",
                                                                   ((objGeneral)Session["servidor"]).SServidor);
                                Session["servidor"] = objGen;


                                objUsario objUser = new objUsario();
                                objUser.SCodigoEmp = dt.Tables[0].Rows[0]["codigo_empresa"].ToString();
                                objUser.SNomEmp = dt.Tables[0].Rows[0]["nombre"].ToString();
                                objUser.SCodSuc = dt.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                                objUser.SNomSuc = dt.Tables[0].Rows[0]["nombre_sucursal"].ToString();
                                objUser.SCodAge = dt.Tables[0].Rows[0]["codigo_agencia"].ToString();
                                objUser.SNomAge = dt.Tables[0].Rows[0]["nombre_agencia"].ToString();
                                objUser.SCodigoUser = dt.Tables[0].Rows[0]["codigo_usuario"].ToString();
                                objUser.SNomApe = dt.Tables[0].Rows[0]["nombres"].ToString();
                                objUser.SCodigoRol = dt.Tables[0].Rows[0]["codigo_rol"].ToString();
                                objUser.SCodigoPer = lstPeriodos.SelectedValue;
                                objUser.SNombrePeriodo = lstPeriodos.SelectedItem.Text;
                                objUser.SNombreMaquina = lblIpMaquina.Text + "_" + sHostNameDBOUT;
                                objUser.SIP = sIPOUT;
                                objUser.SImpresora = sImpresoraOUT;
                                objUser.STipoImpresora = dt.Tables[0].Rows[0]["salida_reporte"].ToString();

                                Session.Add("usuarios", objUser);

                                lblMensajeInformativo.Text = sMensajeInfoOUT;

                                MensajesUsuario(((objUsario)Session["usuarios"]).SCodigoUser, out ds, out sMensajeErro, out sEtiqueta);
                                if (sMensajeErro.Length == 0)
                                {
                                    if (ds.Tables[0].Rows.Count != 0)
                                    {
                                        grdMensaje.DataSource = ds.Tables[0];
                                        grdMensaje.DataBind();

                                        ModalPopupExtender9.Show();
                                    }
                                    else
                                    {
                                        if (sMensajeInfoOUT.Length != 0)
                                        {
                                            OKMessageBox2.ShowMessage(sMensajeInfoOUT);
                                        }
                                        else
                                        {
                                            //if (sDatosLDAP.error == "7")
                                            //{
                                            //    OKMessageBox2.ShowMessage(sDatosLDAP.error + " " + sDatosLDAP.mensaje);
                                            //}
                                            //else
                                            //{
                                            Response.Redirect("~/Default2.aspx");
                                            //}
                                        }
                                    }
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErro, sEtiqueta);
                                }
                            }
                            else
                            {
                                objGeneral objGef = (objGeneral)Session["servidor"];
                                OKMessageBox1.ShowMessage(sMensajeOUT);
                            }
                        }
                        else
                        {
                            objGeneral objGef = (objGeneral)Session["servidor"];
                            lblMensaje.Text = sMensajeErro + ". UsuarioBD:" + objGef.SUser + " Servidor:" + objGef.SServidor;
                            OKMessageBox1.ShowMessage(lblMensaje.Text);
                        }
                    }
                    else
                    {
                        Acceso(out sIPOUT, out sHostNameDBOUT, out sImpresoraOUT, out sMensajeInfoOUT, out sMensajeOUT, out dt, out sMensajeErro, out sEtiqueta);
                        if (sMensajeErro.Length == 0)
                        {
                            //OKMessageBox1.ShowMessage(sDatosLDAP.error + " " + sDatosLDAP.mensaje);
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErro, sEtiqueta);
                        }
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sExceptionWS);
                }
            }
            else
                lblMensaje.Text = "No Tiene Acceso";
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    protected void btnConfirmar_Click(object sender, EventArgs e)
    {
        string sMensaje, sEtiqueta, sCodigoInstitucion;
        sDatosInstitucion(out sMensaje, out sEtiqueta, out sCodigoInstitucion);
        if (sMensaje.Length == 0)
        {
            Valida(true, false);
            lblCodigoIns.Text = sCodigoInstitucion;
            cmbSucursal_SelectedIndexChanged(null, null);
        }
        else
        {
            Valida(false, true);
            OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
        }
    }

    protected void btnIngresar_Click(object sender, EventArgs e)
    {
        string sEstado = "", sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        DataColumn colum1 = dt.Columns.Add("Pn_codigo_mensaje");
        DataColumn colum2 = dt.Columns.Add("pv_estado");

        for (int i = 0; i < grdMensaje.Rows.Count; i++)
        {
            if (((CheckBox)grdMensaje.Rows[i].FindControl("chkSeleccionaGRDMEN")).Checked == true)
                sEstado = "L";
            else
                sEstado = "R";

            DataRow dr = dt.NewRow();
            dr["Pn_codigo_mensaje"] = ((Label)grdMensaje.Rows[i].FindControl("lblCodigoMensajeGRDMEN")).Text;
            dr["pv_estado"] = sEstado;

            dt.Rows.Add(dr);
        }

        GuardarEstadoMensaje(((objUsario)Session["usuarios"]).SCodigoUser, dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (lblMensajeInformativo.Text.Length == 0)
                Response.Redirect("~/Default2.aspx");
            else
                OKMessageBox2.ShowMessage(lblMensajeInformativo.Text);
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void chkSeleccionaGRDMEN_CheckedChanged(object sender, EventArgs e)
    {
        ModalPopupExtender9.Show();
    }
}


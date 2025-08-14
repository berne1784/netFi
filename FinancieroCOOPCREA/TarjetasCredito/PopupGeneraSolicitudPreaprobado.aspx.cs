using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GeneraSolicitudPreaprobado : System.Web.UI.Page
{
    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupGeneraSolicitudPreaprobado";
    clsCallApiCrea callApiCrea = new clsCallApiCrea();

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            lblCodigoSocio.Text = Request["codigoSocio"].ToString();
            lblCupoPreaprobado.Text = Request["cupoPreaprobado"].ToString();
            lblIdSolicitud.Text = Request["idSolicitud"].ToString();
            txtCupoPreM.Text = lblCupoPreaprobado.Text;
            DatosSocio();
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
                {
                    lblDireccion.Text = ((Label)grdLugarEntrega.Rows[rowNum].FindControl("lblDireccionGRDLUGENT")).Text;
                    lblCodDireccion.Text = ((Label)grdLugarEntrega.Rows[rowNum].FindControl("lblCodigoGRDLUGENT")).Text;
                }
                else
                {
                    lblDireccion.Text = ((DropDownList)grdLugarEntrega.Rows[rowNum].FindControl("ddlDireccionSucursal")).SelectedItem.ToString();
                    lblCodDireccion.Text = ((DropDownList)grdLugarEntrega.Rows[rowNum].FindControl("ddlDireccionSucursal")).SelectedValue.ToString();
                }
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
    protected void btnValidaCupoM_Click(object sender, EventArgs e)
    {
        if (!txtcupoSoliM.Text.ToString().Equals(""))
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
        else
            OKMessageBox1.ShowMessage("El valor solicitado no puede estar vacio", "ADVERTENCIA");
    }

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


    #region LUGAR DE ENTREGA - CARGA SUCURSALES
    protected void grdLugarEntrega_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.FindControl("lblLugarEntregaGRDLUGENT")).Text == "AGENCIA")
            {
                ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Enabled = true;
                ((DropDownList)e.Row.FindControl("ddlDireccionSucursal")).Visible = true;
                ((Label)e.Row.FindControl("lblDireccionGRDLUGENT")).Visible = false;

                //DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).getObtieneSucursalCiudad(ddlCiudades.SelectedItem.ToString(), out sError, out sPVError);
                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDireccionSucursal");
                        DropDownList1.DataSource = dt.Tables[0];
                        DropDownList1.DataTextField = "descripcion";
                        DropDownList1.DataValueField = "codigo_sucursal";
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
                    lblCodDireccion.Text = ((DropDownList)grdLugarEntrega.Rows[i].FindControl("ddlDireccionSucursal")).SelectedValue.ToString();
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

    private void DatosSocio()
    {
        //--Se obtiene las combinaciones del Nombre de plastico
        var clsApiCrea = new clsCallApiCrea();

        string token = this.GetTokenUsrApp();

        if (String.IsNullOrEmpty(token))
        {
            OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
            return;
        }

        string nomPlasticoURL = callApiCrea.getURL("SolicitudTCService.svc/listarNombresPlastico");

        string paramsJson = "{\"codigoSocio\":" + "\"" + lblCodigoSocio.Text + "\"" + "}";

        clsNomPlastico nomPlastico = callApiCrea.MethodPostGeneric<clsNomPlastico>(token, nomPlasticoURL, paramsJson, lblCodigoSocio.Text);

        if (nomPlastico.sRespuesta.CodigoError == "0")
        {

            ddlNombrePlastico.DataValueField = "NOMBRE";
            ddlNombrePlastico.DataTextField = "NOMBRE";

            ddlNombrePlastico.DataSource = nomPlastico.sPayload;
            ddlNombrePlastico.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage(nomPlastico.sRespuesta.DescripcionError, "WS CREA");
            return;
        }

        mostrarCiudadesAgencias();
        ddlCiudad_SelectedIndexChanged(null, null);
    }

    protected void mostrarLugaresEntrega(string sucursalSocio, out bool flagAllOptions)
    {
        flagAllOptions = false;
        DataSet dsAgenciasCuenca = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).AgenciasCuenca("1", out sError);
        if (sError.Length > 0)
        {
            OKMessageBox1.ShowMessage("Ha ocurrido un inconveniente al obtener las agencias", "Lugar Entrega");
            return;
        }

        int ageUsuario = int.Parse(sucursalSocio);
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

    protected void ddlCiudad_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).datosSocioSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSocio.Text, out sError);        
        if (sError.Length == 0)
        {
            int codigoCiudad = ddlCiudades.SelectedIndex;

            //--Socios con apertura de cta en Cuenca muestra todos los lugares de entrega (DOMICILIO, TRABAJO y AGENCIA)
            if (codigoCiudad == 2)
            {
                grdLugarEntrega.DataSource = ds.Tables[6];
                grdLugarEntrega.DataBind();
            }
            //--Para el resto de Socios solo se muestra AGENCIA como lugar de Entrega
            else
            {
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
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void mostrarCiudadesAgencias()
    {
        DataSet dsCiudades = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CiudadesAgencias(out sError);
        if (sError.Length > 0)
        {
            OKMessageBox1.ShowMessage("Ha ocurrido un inconveniente al obtener las ciudades", "Información");
            return;
        }

        ddlCiudades.DataValueField = "CODIGO";
        ddlCiudades.DataTextField = "CIUDAD";

        ddlCiudades.DataSource = dsCiudades.Tables[0];
        ddlCiudades.DataBind();        

        //string encriptTkn;
        //clsRespuestasJSON respuestaSalida = null;


        //clsCallApiCrea callApi = new clsCallApiCrea();

        //getTokenUsrApp(out encriptTkn);

        //if (encriptTkn == null)
        //{
        //    OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
        //    return;
        //}

        //string primerPasoURL = callApi.getURL("SolicitudTCService.svc/listarCiudades");

        //string parametros = "{\"codigoEmpresa\":" + "\"1\"" + "}";

        //List<Ciudades> direccionSocio = callApi.ConsultMethodPostv2<List<Ciudades>>(encriptTkn, primerPasoURL, parametros, "CIUDADES", out respuestaSalida);
    } 

    public string GetTokenUsrApp()
    {
        string usuario = System.Configuration.ConfigurationManager.AppSettings["usrAppApiCrea"];
        string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];

        return callApiCrea.getTokenUsrApplication(usuario, rol);
    }

    protected void btnGenerarSolicitud_Click(object sender, EventArgs e)
    {
        try
        {
            string sURL = "";
            string token = "";
            string codTipoDireccion;

            //---Validaciones
            if (lblLugarEntrega.Text.Length == 0 || lblDireccion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el lugar de entrega.");
                return;
            }

            if(txtCupoPreM.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el cupo solicitado.");
                return;
            }

            if (lblDireccion.Text.Trim() == "--seleccionar--")
            {
                if (lblNomAgencia.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar una de las sucursales.");
                    return;
                }
            }

            if (lblLugarEntrega.Text.Trim().Equals("AGENCIA"))
            {
                codTipoDireccion = "0";
            }
            else if (lblLugarEntrega.Text.Trim().Equals("DOMICILIO"))
            {
                codTipoDireccion = "01";
            }
            else
            {
                codTipoDireccion = "02";//TRABAJO
            }

            token = this.GetTokenUsrApp();
            if (String.IsNullOrEmpty(token))
            {
                OKMessageBox1.ShowMessage("Error al verificar el usuario de aplicación. Informe a Sistemas", "Información");
                return;
            }

            //--Obtengo datos del Socio para la Solicitud
            sURL = callApiCrea.getURL("SolicitudTCService.svc/DatosSolicitud");
            string jsonInfoSoli = "{\"codigoSocio\": \"" + lblCodigoSocio.Text + "\"}";
            var infoSolicitud = callApiCrea.MethodPostGeneric<clsInfoSolicitudTC>(token, sURL, jsonInfoSoli, lblCodigoSocio.Text);

            if (infoSolicitud.sRespuesta.CodigoError != "0")
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al obtner información del Socio.", "Información");
                return;
            }

            //Parametros para crear la TC
            DatosCrearTCJSON sParametrosJSON = new DatosCrearTCJSON
            {
                codigoSocio = lblCodigoSocio.Text,
                cedulaSocio = "",
                codigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc,
                tipoPago = Convert.ToString(infoSolicitud.sPayload.tipoPagos[0].id),
                formaPago = Convert.ToString(infoSolicitud.sPayload.formasPagos[0].id),
                direccionEntrega = codTipoDireccion,
                nombrePlastico = ddlNombrePlastico.Text,
                cupoAsignado = int.Parse(txtcupoSoliM.Text),
                ctaAhorroSocio = Convert.ToString(infoSolicitud.sPayload.Cuentas[0].sNumeroCuenta),
                nombreDispositivo = ((objUsario)Session["usuarios"]).SNombreMaquina,
                codigoLugar = lblCodDireccion.Text, //DOMICILIO: MCLI_LUGAR_DIR. AGENCIA: CODGIO_SUCURSAL. TRABAJO: "0"
                callePrin = "",
                numeroCasa = "",
                calleSec = "",
                referencia = "",
                tipoLugarEntrega = lblLugarEntrega.Text, //Indica si es DOMICILIO, TRABAJO o AGENCIA
                email = "",
                canal = "4",
                tipoSolicitud = "M",
                estadoSolicitud = "R",
                ipOrigen = ((objUsario)Session["usuarios"]).SIP,
                imei = "",
                sistemaoperativo = "FINANCIERO",
                codigoUsuario = ((objUsario)Session["usuarios"]).SCodigoUser
            };

            var sJsonParametros = new JavaScriptSerializer().Serialize(sParametrosJSON);
            sURL = callApiCrea.getURL("SolicitudTCService.svc/generaSolicitudTC");

            var jsonRespSolicitud = callApiCrea.MethodPostGeneric<clsRespCreacionTCSocio>(token, sURL, sJsonParametros, lblCodigoSocio.Text);

            if (jsonRespSolicitud == null)
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al procesar la Solicitud.", "Información");
                return;
            }

            if (jsonRespSolicitud.sRespuesta.CodigoError.Equals("0"))
            {
                clsProcedimientosTarjetasCredito procSol = new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]);
                Boolean updateSolicitud = procSol.ActualizaPreaprobadosSolCT("S", long.Parse(lblIdSolicitud.Text), lblCodigoSocio.Text, out sError);
                if (!updateSolicitud)
                {
                    OKMessageBox1.ShowMessage("Ha ocurrido un error al actualizar los datos de la Solicitud.", "Información");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(jsonRespSolicitud.sRespuesta.DescripcionError, "Información");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(jsonRespSolicitud.sRespuesta.DescripcionError, "Información");
                return;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GENERA SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GENERA SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CANCELAR", "cancelB();", true);
    }
}
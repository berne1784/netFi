using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosEMOV;
using System.Diagnostics;
using System.Web.Script.Serialization;
using CapaDeDatos;
using CapaDeDatosWSMunicipioCuenca;
using CapaDeValidacion;

public partial class EMOV_RevRecaudaciones : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string sCodigoIP = "5";
    const string sCodigoIPMCUE = "4";
    const string CODIGO_OPCION = "C_REG_PAGOS_EMOV";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sSucursal;
            lblMensajes.Text = "";
            ddlInstituciones_SelectedIndexChanged(null, null);
            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "JEF_AGEN" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_VENT")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            _ListaSucursales(out sMensajeError, out sEtiqueta);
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

            btnAnularPago.Visible = false;
            divSucursales.Visible = false;
            divTipoBusqueda.Visible = false;

            btnAnulaPagoMCUE.Visible = false;
            divScursalesMCUE.Visible = false;
            divTipoBusquedaMCUE.Visible = false;

            //--SUP_OPERA: Supervisor de Operaciones
            //--ASIS_OPE: Asistente de operaciones
            //--JA JEFEAG JEF_AGEN: Jefe de Agencia
            //--SUP_VENT Supervisor de Ventanilla

            if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_OPERA" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT")
            {
                btnAnularPago.Visible = true;
                btnAnulaPagoMCUE.Visible = true;

                ddlSucursales.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursales_SelectedIndexChanged(null, null);

                ddlSucursalesMCUE.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursalesMCUE_SelectedIndexChanged(null, null);
            }

            if (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE")
            {
                divTipoBusqueda.Visible = true;
                btnAnularPago.Visible = true;
                btnAnulaPagoMCUE.Visible = true;
                divSucursales.Visible = true;

                divScursalesMCUE.Visible = true;
                divTipoBusquedaMCUE.Visible = true;

                rblTipoBusqueda_SelectedIndexChanged(null, null);

                rblTipoBusquedaMCUE_SelectedIndexChanged(null, null);
            }
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void CargarCredenciales(out string sSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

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
                    if (((objUsario)Session["usuarios"]).SCodSuc != "0")
                    {
                        if (ds.Tables[0].Rows[0]["sucursal"].ToString() != "S")
                        {
                            sSucursal = ds.Tables[0].Rows[0]["sucursal"].ToString();
                            return;
                        }
                    }
                    else
                        sSucursal = "S";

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

    private void _ListaSucursales(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";
                ddlSucursales.DataSource = dt.Tables[0];
                ddlSucursales.DataBind();
                ddlSucursales_SelectedIndexChanged(null, null);

                ddlSucursalesMCUE.DataTextField = "descripcion";
                ddlSucursalesMCUE.DataValueField = "codigo_sucursal";
                ddlSucursalesMCUE.DataSource = dt.Tables[0];
                ddlSucursalesMCUE.DataBind();
                ddlSucursalesMCUE_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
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

            sEtiqueta = "Exception : SUCURSALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _ListaUsuarios(string sCodigoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).ListaUsuarios(((objUsario)Session["usuarios"]).SCodAge, sCodigoSucursal, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoRol, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarisoAgencias.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarisoAgencias.DataTextField = "NOMBRES";

                    ddlUsuarisoAgencias.DataSource = ds.Tables[0];
                    ddlUsuarisoAgencias.DataBind();

                    ddlUsuarisoAgencias_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA USUARIOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA USUARIOS";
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

            sEtiqueta = "Exception : LISTA USUARIOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener los usuarios." + "<br>" +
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

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).ListaPagosUsuarios(ddlUsuarisoAgencias.SelectedValue, ddlSucursales.SelectedValue,
                                                               ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoRol, rblTipoBusqueda.SelectedValue, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();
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

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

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
    }

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPago")
        {
            string sPVError, sError;
            lblMensajes.Text = "";
            try
            {
                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;
                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;
                lblSecuenciaConsulta.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaConsultaGRDREGPAG")).Text;

                lblCodigoTransaOTAnula.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoOTTransaGRDREGPAG")).Text;
                lblCodigoConceptoOTAnula.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoCocenptoOTGRDREGPAG")).Text;
                lblUsuarioTransaccion.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRDREGPAG")).Text;
                lblCodigoSucursalTransaccion.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoSucursalGRDREGPAG")).Text;
                lblCodigoAgenciaTransaccion.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoAgenciaGRDREGPAG")).Text;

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

                        grdSDTDATOS.DataSource = ds.Tables[0];
                        grdSDTDATOS.DataBind();

                        grdSDTCABSERV.DataSource = ds.Tables[1];
                        grdSDTCABSERV.DataBind();

                        divObservacionesReverso.Visible = true;
                        txtObservaciones.Text = null;

                        DataSet dsRM = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).DetalleRubrosManuales(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text, out sPVError, out sError));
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

                ModalPopupExtender12.Show();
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

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        string sPVError, sError, sCodigoError = "";
        lblMensajes.Text = "";
        try
        {
            string sOutDevFechaTN, sOutDevConcepTN, sOutDevNumeTransaccionTN, sOutDevFechaOT, sOutDevNumeTransaccionOT,
                    sMensajeError, sEtiqueta;

            clsSdtReverso sReverso = new clsSdtReverso();

            if (lblSecuenciaPago.Text.Length == 0)
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajes.Text = "No existe el código del pago. Verifique la información.";
                ModalPopupExtender12.Show();
                return;
            }

            sReverso.xKey = lblXKEY.Text;
            sReverso.xNroTransacc = lblSecuenciaPago.Text;
            sReverso.xUsuarioRec = ((objUsario)Session["usuarios"]).SCodigoUser;
            sReverso.xUsuarioApr = ((objUsario)Session["usuarios"]).SCodigoUser;

            var sDatosRequest = new JavaScriptSerializer().Serialize(sReverso);

            if (lblCodigoProdReverso.Text.Length == 0 || lblCodigoTransaReverso.Text.Length == 0 || lblCodigoConceptoReverso.Text.Length == 0)
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajes.Text = "No existe la configuración para realizar el reverso.";
                ModalPopupExtender12.Show();
                return;
            }

            if (txtObservaciones.Text.Length < 5)
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajes.Text = "Tiene que ingresar la observaciones del reverso.";
                ModalPopupExtender12.Show();
                return;
            }

            if (rblTipoPago.SelectedValue == "T")
            {
                if (lblCodigoTransaOTAnula.Text.Length == 0 || lblCodigoConceptoOTAnula.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe la información para anular el pago con tarjetas de crédito.");
                    return;
                }
            }
            else
            {
                lblCodigoTransaOTAnula.Text = "0";
                lblCodigoConceptoOTAnula.Text = "0";
            }

            if (lblUsuarioTransaccion.Text.Length == 0 || lblCodigoSucursalTransaccion.Text.Length == 0 || lblCodigoAgenciaTransaccion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar el reverso debido a que no existe la informacion del usuario.");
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
                                                                              txtObservaciones.Text, sCodigoIP, rblTipoPago.SelectedValue, "", "", "0",
                                                                              "", txtNumeroVaucher.Text, txtValorTarjetaCredito.Text, "N",

                                                                              //----DATOS CONTABILIZACION TARJETAS DE CREDITO
                                                                              "0", "0", "815", "0",
                                                                              "0", "0", "0", System.DateTime.Now.ToString("dd/MM/yyyy"), "815",

                                                                              //----DATOS ANULACION TARJETA
                                                                              lblCodigoTransaOTAnula.Text, lblCodigoConceptoOTAnula.Text,

                                                                              //---DATOS USUARIO TRANSACCION ANULACION
                                                                              lblUsuarioTransaccion.Text, lblCodigoSucursalTransaccion.Text, lblCodigoAgenciaTransaccion.Text,
                                                                              out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeError.Length == 0)
                    {
                        if (sCodigoError == "E000")
                        {
                            lblMensajes.ForeColor = System.Drawing.Color.DarkGreen;
                            lblMensajes.Text = "La Anulación se realizo exitosamente.";
                            btnAnularPago.Enabled = false;
                        }
                        else
                        {
                            DataTable dt = (DataTable)ViewState["mensajesError"];

                            DataRow[] resulta = dt.Select("CODIGO='" + sCodigoError + "'");

                            String sDescripcion = resulta[0]["DESCRIPCION"].ToString();

                            lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                           // lblMensajes.Text = sCodigoError + " " + sMensajeError + " " + sDescripcion;
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sCodigoError + " " + sMensajeError + " " + sDescripcion, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajes.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + sCodigoError + " " + sMensajeError + " " + sDescripcion;

                                return;
                            }
                            else
                            {

                                lblMensajes.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                return;
                            }
                        }
                    }
                    else
                    {
                        lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                       // lblMensajes.Text = sMensajeError;
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajes.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GUARDAR PAGO ";

                            return;
                        }
                        else
                        {

                            lblMensajes.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }

                    }
                }
                else
                {
                    lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                    //lblMensajes.Text = "MENSAJE BD : ANULAR PAGO <br>" + sPVError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajes.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : ANULAR PAGO " + sPVError;

                        return;
                    }
                    else
                    {

                        lblMensajes.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
               // lblMensajes.Text = "ERROR : ANULAR PAGO<br>" + sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajes.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : ANULAR PAGO " + sError;

                    return;
                }
                else
                {

                    lblMensajes.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }

            ListaTrasacciones(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
               // lblMensajes.Text = sEtiqueta + "<br>" + sMensajeError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajes.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + sEtiqueta + "<br>" + sMensajeError;

                    return;
                }
                else
                {

                    lblMensajes.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }

            ModalPopupExtender12.Show();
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

            lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
           /* lblMensajes.Text = "Exception : ANULAR PAGO <br>" + "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                               "Mensaje de Error: " + ex.Message + "<br>" +
                               "Número Línea: " + linea;*/

            ModalPopupExtender12.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex + " CODIGO: " + sCodigoError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajes.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : ANULAR PAGO "+ex.Message;

                return;
            }
            else
            {

                lblMensajes.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }


        }
    }

    protected void rblTipoPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNumeroVaucher.Visible = false;
        lblEtiquetaVaucher.Visible = false;
        lblEtiquetaValTarCred.Visible = false;
        txtValorTarjetaCredito.Visible = false;
        txtValorTarjetaCredito.Text = "0.00";
        txtNumeroVaucher.Text = "";
        txtValorRecibido.Text = "0.00";

        if (rblTipoPago.SelectedValue == "T")
        {
            lblEtiquetaVaucher.Visible = true;
            txtNumeroVaucher.Visible = true;
            lblEtiquetaValTarCred.Visible = true;
            txtValorTarjetaCredito.Visible = true;

            txtValorRecibido.Text = txtTotalPagar.Text;
            txtValorTarjetaCredito.Text = txtTotalRubros.Text;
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

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;

        _ListaUsuarios(ddlSucursales.SelectedValue, out sMensajeError, out sEtiqueta); ;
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

    protected void ddlUsuarisoAgencias_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuarioAgencia.Text = ddlUsuarisoAgencias.SelectedValue;
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursales.Enabled = false;
        ddlUsuarisoAgencias.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "S")
        {
            ddlSucursales.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "U")
        {
            ddlSucursales.Enabled = true;
            ddlUsuarisoAgencias.Enabled = true;
        }
    }

    #region REGISTRO DE PAGO MUNICIPIO DE CUENCA
    private void CredencialesWS(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        try
        {
            //--1 pruebas
            //--2 produccion
            DataSet ds = (new clsProcedimientosMCUE((objGeneral)Session["servidor"])).Credenciales(sCodigoIPMCUE, "2", "V", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["URL"].ToString().Length != 0 && ds.Tables[0].Rows[0]["ADQUIRIENTE"].ToString().Length != 0 &&
                           ds.Tables[0].Rows[0]["TERMINAL"].ToString().Length != 0)
                        {
                            lblURLMCUE.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                            lblAdquiriente.Text = ds.Tables[0].Rows[0]["ADQUIRIENTE"].ToString();
                            lblterminal.Text = ds.Tables[0].Rows[0]["TERMINAL"].ToString();

                            lblCuentaDepositoMCUE.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                            lblRucGAD.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                            /*lblCodigoProductoTN.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                            lblCodigoTransaccionTN.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                            lblCodigoConceptoTN.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();
                            
                            /*lblCodigoTransaccionOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                            lblCodigoConceptoOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();*/

                            lblCodigoProdReversoMCUE.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                            lblCodigoTransaReversoMCUE.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                            lblCodigoConceptoReversoMCUE.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();

                            /*txtValorComision.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                            lblValorComisionAUX.Text = ds.Tables[0].Rows[0]["VALOR_COMISION"].ToString();*/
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
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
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
    private void _ListaUsuariosMCUE(string sCodigoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).ListaUsuarios(((objUsario)Session["usuarios"]).SCodAge, sCodigoSucursal, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoRol, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarioMCUE.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarioMCUE.DataTextField = "NOMBRES";

                    ddlUsuarioMCUE.DataSource = ds.Tables[0];
                    ddlUsuarioMCUE.DataBind();

                    ddlUsuarioMCUE_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : LISTA USUARIOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA USUARIOS";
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

            sEtiqueta = "Exception : LISTA USUARIOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener los usuarios." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _listaTransaMCUE(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosMCUE(objGen))._listaTransacciones(((objUsario)Session["usuarios"]).SCodigoRol,ddlUsuarioMCUE.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp,ddlSucursalesMCUE.SelectedValue, rblTipoBusquedaMCUE.SelectedValue,out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagosMCUE.DataSource = ds.Tables[0];
                    grdRegistroPagosMCUE.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : TRANSACCIONES MCUE";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TRANSACCIONES MCUE";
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

            sEtiqueta = "Exception : TRANSACCIONES MCUE";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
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
                    sEtiqueta = "MENSAJE BD : GUARDAR TRAMA";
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

    protected void rblTipoBusquedaMCUE_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursalesMCUE.Enabled = false;
        ddlUsuarioMCUE.Enabled = false;

        if (rblTipoBusquedaMCUE.SelectedValue == "S")
        {
            ddlSucursalesMCUE.Enabled = true;
        }

        if (rblTipoBusquedaMCUE.SelectedValue == "U")
        {
            ddlSucursalesMCUE.Enabled = true;
            ddlUsuarioMCUE.Enabled = true;
        }
    }

    protected void ddlSucursalesMCUE_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursalMCUE.Text = ddlSucursales.SelectedValue;

        _ListaUsuariosMCUE(ddlSucursalesMCUE.SelectedValue, out sMensajeError, out sEtiqueta); ;
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
    }

    protected void ddlUsuarioMCUE_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuariosMCUE.Text = ddlUsuarioMCUE.SelectedValue;
    }

    protected void btnConsultarMCUE_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _listaTransaMCUE(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
    }

    protected void grdRegistroPagosMCUE_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPagoMCUE")
        {
            string sPVError, sError;
            lblMensajes.Text = "";
            try
            {
                for (int i = 0; i < grdRegistroPagosMCUE.Rows.Count; i++)
                    grdRegistroPagosMCUE.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagosMCUE.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaPagoMCUE.Text = ((Label)grdRegistroPagosMCUE.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDMCUE")).Text;
                lblCodigoTRXComisionOT.Text = ((Label)grdRegistroPagosMCUE.Rows[sNUMROW].FindControl("lblCodigoMovimientoOTGRDMCUE")).Text;
                lblCodigoUsuarioTrxMCUE.Text = ((Label)grdRegistroPagosMCUE.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRDMCUE")).Text;
                lblCodigoSucursalTrxMCUE.Text = ((Label)grdRegistroPagosMCUE.Rows[sNUMROW].FindControl("lblCodigoSucursalGRDMCUE")).Text;
                lblCodigoAgenciaTrxMCUE.Text = ((Label)grdRegistroPagosMCUE.Rows[sNUMROW].FindControl("lblCodigoAgenciaGRDMCUE")).Text;

                DataSet ds = ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).DatosImpresion(((Label)grdRegistroPagosMCUE.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDMCUE")).Text, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtIdentificacionMCUE.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblIdentificacionContribuyente.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblNombreContribuyente.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                        lblCodigoSocio.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                        ddlSocioMCUE.SelectedValue = ds.Tables[0].Rows[0]["es_socio"].ToString();
                        txtTelefonoMCUE.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                        txtEmailMCUE.Text = ds.Tables[0].Rows[0]["e_mail"].ToString();

                        txtIDPersonaRealiTRXMCUE.Text = ds.Tables[0].Rows[0]["cedula_realiza_transa"].ToString();
                        txtNombrePerRealTRXMCUE.Text = ds.Tables[0].Rows[0]["nombre_realiza_transa"].ToString();

                        txtTotalRubrosMCUE.Text = ds.Tables[0].Rows[0]["total_rubros"].ToString();
                        txtValorComisionMCUE.Text = ds.Tables[0].Rows[0]["comision"].ToString();
                        txtTotalPagarMCUE.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();
                        txtValorRecibidoMCUE.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();

                        grdDetallePagos.DataSource = ds.Tables[1];
                        grdDetallePagos.DataBind();

                        grdDetallePagos.Visible = true;
                        btnAnulaPagoMCUE.Visible = true;

                        txtObservaciones.Text = null;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : DETALLE");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DETALLE");
                    return;
                }

                ModalPopupExtender1.Show();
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error ver la información del pago." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : VER PAGO");
            }
        }
    }

    protected void btnAnulaPagoMCUE_Click(object sender, EventArgs e)
    {
        string sMensajeErrorFuncion, sMensajeError, sEtiqueta, sOutDevFechaTN, sOutDevConcepTN, sOutDevNumeTransaccionTN,
               sOutDevFechaOT, sOutDevNumeTransaccionOT, sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, sTipoID = "",
               sPVError, sError;

        try
        {
            CabTitulos sParametrosJSON = new CabTitulos();

            List<Titulo> sParametrosTitulos = new List<Titulo>();

            //---VERIFICAMOS LOS RUBROS SELECCIONADOS PARA EL PAGO
            sParametrosJSON.fechaHoraLocal = "";
            sParametrosJSON.fechaCompensacion = System.DateTime.Now.ToString("yyyyMMdd");
            sParametrosJSON.adquiriente = lblAdquiriente.Text;
            sParametrosJSON.secuencia = lblSecuenciaPagoMCUE.Text;
            sParametrosJSON.autorizacion = lblSecuenciaPagoMCUE.Text;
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
                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = "No existe el tipo de identificación del contribuyente.";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblCodigoProdReversoMCUE.Text.Length == 0 || lblCodigoTransaReversoMCUE.Text.Length == 0 || lblCodigoConceptoReversoMCUE.Text.Length == 0)
            {
                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = "No existe la configuración para realizar el reverso.";
                ModalPopupExtender1.Show();
                return;
            }

            if (txtObservacionesMCUE.Text.Length < 5)
            {
                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = "Tiene que ingresar la observaciones del reverso.";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblCodigoTRXComisionOT.Text.Length == 0)
            {
                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = "No existe el código para anular la transacción.";
                ModalPopupExtender1.Show();
                return;
            }

            //----GUARDAMOS LAS TRAMAS DE SALIDA
            GuardarTramas(sJsonPago, "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubrosMCUE.Text, "SR", lblSecuenciaPagoMCUE.Text, "", "", "", "", "", out sMensajeErrorFuncion, out sEtiqueta);
            if (sMensajeErrorFuncion.Length != 0)
            {
                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = sEtiqueta + "<br>" + sMensajeErrorFuncion;
                ModalPopupExtender1.Show();
                return;
            }
            //-----

            //--Datos Anulacion--
            if (lblCodigoUsuarioTrxMCUE.Text.Length == 0 || lblCodigoSucursalTrxMCUE.Text.Length == 0 || lblCodigoAgenciaTrxMCUE.Text.Length == 0)
            {
                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = "No existe los datos de usuario de la transacción.";
                ModalPopupExtender1.Show();
                return;
            }

            if ((new clsProcedimientosMCUE((objGeneral)Session["servidor"])).GuardarPagoGAD("REVERSO", ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                 lblCodigoProdReversoMCUE.Text, lblCodigoTransaReversoMCUE.Text, lblCodigoConceptoReversoMCUE.Text, "", lblCuentaDepositoMCUE.Text,
                                                                 lblRucGAD.Text, lblSecuenciaPagoMCUE.Text, txtTotalRubrosMCUE.Text, "0", "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Reverso: " + lblSecuenciaPagoMCUE.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, txtIDPersonaRealiTRXMCUE.Text, txtNombrePerRealTRXMCUE.Text, null, null,
                                                                 "0", out sOutDevFechaTN, out sOutDevConcepTN, out sOutDevNumeTransaccionTN,

                                                                 //----TRANSACCION COMISION--
                                                                 "-1", "0", "N", lblSecuenciaPagoMCUE.Text, txtValorComisionMCUE.Text,
                                                                 "0", "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Reverso: " + lblSecuenciaPagoMCUE.Text, ((objUsario)Session["usuarios"]).SCodSuc, lblCodigoTRXComisionOT.Text,
                                                                 null, out sOutDevFechaOT, out sOutDevNumeTransaccionOT,

                                                                 lblURLMCUE.Text + "/reverso", sJsonPago, out sAutorizacion,
                                                                 out sCodigoError, out sMensajeErrorOut, out sDescripcionError,

                                                                  //----DATOS TRANSACCIONES
                                                                  sTipoID, lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, ddlSocioMCUE.SelectedValue,
                                                                  lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text, "12", txtTotalRubrosMCUE.Text, txtTotalPagarMCUE.Text, "V",
                                                                  txtTelefonoMCUE.Text, txtEmailMCUE.Text, null, txtObservacionesMCUE.Text, lblSecuenciaPagoMCUE.Text, sCodigoIPMCUE,

                                                                  //----DATOS ANULACION
                                                                  lblCodigoUsuarioTrxMCUE.Text, lblCodigoSucursalTrxMCUE.Text, lblCodigoAgenciaTrxMCUE.Text,
                                                                 out sPVError, out sError))
            {
                //----
                GuardarTramas("", "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubrosMCUE.Text, "ER", lblSecuenciaPagoMCUE.Text,
                              sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, lblSecuenciaPagoMCUE.Text, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                    lblMensajeMCUE.Text = sEtiqueta + "<br>" + sMensajeErrorFuncion;
                    ModalPopupExtender1.Show();
                    return;
                }
                //-----

                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorOut.Length == 0 && sDescripcionError.Length == 0)
                    {
                        _listaTransaMCUE(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }
                        btnAnulaPagoMCUE.Enabled = false;
                        lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkGreen;
                        lblMensajeMCUE.Text = "El reverso se realizo exitosamente";
                        ModalPopupExtender1.Show();
                    }
                    else
                    {
                        lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                        lblMensajeMCUE.Text = sCodigoError + " - " + sMensajeErrorOut;
                        ModalPopupExtender1.Show();
                    }
                }
                else
                {
                    lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                    lblMensajeMCUE.Text = "MENSAJE BD : GUARDAR REVERSO" + "<br>" + sPVError;
                    ModalPopupExtender1.Show();
                }
            }
            else
            {
                //----
                GuardarTramas(sJsonPago, "0", lblIdentificacionContribuyente.Text, lblNombreContribuyente.Text, txtTotalRubrosMCUE.Text, "ER", lblSecuenciaPagoMCUE.Text, sAutorizacion, sCodigoError, sMensajeErrorOut, sDescripcionError, lblSecuenciaPago.Text, out sMensajeErrorFuncion, out sEtiqueta);
                if (sMensajeErrorFuncion.Length != 0)
                {
                    lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                    lblMensajeMCUE.Text = sEtiqueta + "<br>" + sMensajeErrorFuncion;
                    ModalPopupExtender1.Show();
                    return;
                }
                //-----

                lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeMCUE.Text = "ERROR : GUARDAR REVERSO" + "<br>" + sError;
                ModalPopupExtender1.Show();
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

            lblMensajeMCUE.ForeColor = System.Drawing.Color.DarkRed;
            lblMensajeMCUE.Text = "Exception : ANULAR PAGO <br> Ha ocurrido un error al momento de anular el pago." + "<br>" +
                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                  "Número Línea: " + linea;
            ModalPopupExtender1.Show();
        }
    }
    #endregion



    protected void ddlInstituciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        TabContainer1.Tabs[0].Visible = false;
        TabContainer1.Tabs[1].Visible = false;

        if (ddlInstituciones.SelectedValue == "EM")
            TabContainer1.Tabs[0].Visible = true;

        if (ddlInstituciones.SelectedValue == "GC")
            TabContainer1.Tabs[1].Visible = true;
    }
}
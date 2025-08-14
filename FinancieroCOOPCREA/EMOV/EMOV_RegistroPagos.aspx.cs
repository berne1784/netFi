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

public partial class EMOV_EMOV_RegistroPagos : System.Web.UI.Page
{
    const string sCodigoIP = "5";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sSucursal;
            lblMensajes.Text = "";

            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "JEF_AGEN")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            _ListaSucursales(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            CargarCredenciales(out sSucursal, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                if (sSucursal == "N")
                {
                    OKMessageBox2.ShowMessage("Sucursal no autorizada.");
                    return;
                }
            }

            btnAnularPago.Visible = false;
            divSucursales.Visible = false;
            divTipoBusqueda.Visible = false;

            //--SUP_OPERA: Supervisor de Operaciones
            //--ASIS_OPE: Asistente de operaciones
            //--JA JEFEAG JEF_AGEN: Jefe de Agencia

            if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_OPERA" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN")
            {
                btnAnularPago.Visible = true;

                ddlSucursales.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursales_SelectedIndexChanged(null, null);
            }

            if (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE")
            {
                divTipoBusqueda.Visible = true;
                btnAnularPago.Visible = true;
                divSucursales.Visible = true;

                rblTipoBusqueda_SelectedIndexChanged(null, null);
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
                    sEtiqueta = "MENSAJE BD : CREDENCIALES";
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

    private void ListaTrasacciones(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosEMOV(objGen)).ListaPagosUsuarios(ddlUsuarisoAgencias.SelectedValue,ddlSucursales.SelectedValue, 
                                                               ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoRol,rblTipoBusqueda.SelectedValue, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : TRANSACCIONES";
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
                    sEtiqueta = "MENSAJE BD : DATOS RUBROS";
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
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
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
                                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : DETALLE RUBROS MANUALES");
                                return;
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError, "ERROR : DETALLE RUBROS MANUALES");
                            return;
                        }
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error ver la información del pago." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : VER PAGO");
            }
        }
    }

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        string sPVError, sError;
        lblMensajes.Text = "";
        try
        {
            string sOutDevFechaTN, sOutDevConcepTN, sOutDevNumeTransaccionTN, sOutDevFechaOT, sOutDevNumeTransaccionOT,
                   sCodigoError, sMensajeError, sEtiqueta;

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
                                                                              "", txtNumeroVaucher.Text, txtValorTarjetaCredito.Text,"N",
                                                                              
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
                            lblMensajes.Text = sCodigoError + " " + sMensajeError + " " + sDescripcion;
                        }
                    }
                    else
                    {
                        lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                        lblMensajes.Text = sMensajeError;
                    }
                }
                else
                {
                    lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                    lblMensajes.Text = "MENSAJE BD : ANULAR PAGO <br>" + sPVError;
                }
            }
            else
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajes.Text = "ERROR : ANULAR PAGO<br>" + sError;
            }

            ListaTrasacciones(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                lblMensajes.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajes.Text = sEtiqueta + "<br>" + sMensajeError;
                return;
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
            lblMensajes.Text = "Exception : ANULAR PAGO <br>" + "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                               "Mensaje de Error: " + ex.Message + "<br>" +
                               "Número Línea: " + linea;

            ModalPopupExtender12.Show();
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
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : DETALLE");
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
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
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
}
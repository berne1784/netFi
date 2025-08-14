using CapaDatosExtremeMediator;
using CapaDatosExtremeMediator.Modelos;
using CapaDatosExtremeMediator.Modelos.MunicipioMacas;
using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeDatos;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReversoServicioTercero_reversos_rst : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "RST_Reversos_PA";
    string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    private string codigoIP = "105";

    string codRecargaPrepagoMovistar = ConfigurationManager.AppSettings["srvRECARGAPREPAGOMOVISTAR"];
    string codPrepagoMovistar = ConfigurationManager.AppSettings["srvPREPAGOMOVISTAR"];
    string codPrepagoClaro = ConfigurationManager.AppSettings["srvPREPAGOCLARO"];
    string codPrepagoCnt = ConfigurationManager.AppSettings["srvPREPAGOCNTEP"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sError, sEtiqueta, sAux;
            CargarUsuariosAgencias(out sMensajeError, out sError);

            cargarOpcionesBusqueda();

            ObtenerReversoDebitoCuenta(codigoIP, out sMensajeError, out sError);
                        
            aperturaCaja(out sMensajeError, out sEtiqueta, out sAux);
            if (sAux == "0")
            {
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError + "<br>" + "Debe de apertura la caja para realizar un reverso", sEtiqueta);
                    //SINOMessageBox2.ShowMessage(sMensajeError + "<br>" + "Debe de apertura la caja para realizar un reverso, ¿Desea Aperturar Caja?", sEtiqueta);
                    btnConsultar.Visible = false;
                    return;
                }
            }
        }
    }

    protected void ddlUsuarioReverso_SelectedIndexChanged(object sender, EventArgs e)
    {


    }

    void CargarUsuariosAgencias(out string sMensajeError, out string sError)
    {
        sError = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];


            DataSet dt = (new clsConsultaPagoServicios(objGen)).CargarUsuarioAgencia(objUse.SCodSuc, out sMensajeError, out sError);
            if (sError.Length == 0)
            {
                ddlUsuarioReverso.DataValueField = "codigo_usuario";
                ddlUsuarioReverso.DataTextField = "nombre_usuario";
                ddlUsuarioReverso.DataSource = dt.Tables[0];
                ddlUsuarioReverso.DataBind();
                ddlUsuarioReverso_SelectedIndexChanged(null, null);
            }
            else
            {
                sError = "ERROR: CARGAR USUARIO DE AGENCIAS";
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

            sError = "Exception : CARGAR CUENTAS";
            sError = "Exception : CARGAR CUENTAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar las cuentas de socio. " + ex.Message + " - " + linea;
        }
    }

    void cargarOpcionesBusqueda()
    {
        ListItem lst;
        lst= new ListItem("Placa","1");
        ddlBqdTransaccion.Items.Add(lst);
        lst = new ListItem("Cedula/Ruc","2");
        ddlBqdTransaccion.Items.Add(lst);
        lst = new ListItem("Codigo","3");
        ddlBqdTransaccion.Items.Add(lst);
    }

    protected void ddlBqdTransaccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtReferencia.Text = "";

        //grdSDTDATOS.DataSource = 0;
        /*
        if (ddlBqdTransaccion.SelectedItem.Text.ToUpper().Equals("RECARGAS"))
        {
            OKMessageBox1.ShowMessage("No se puede realizar reversos de recargas", "INFORMACION");
            btnConsultar.Visible = false;
        }
        else
        {
            btnConsultar.Visible = true;
        }
        */

    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtReferencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Codigo a buscar NO EXISTE","INFORMACIÓN");
                return;
            }
            string sMensajeError="", sError="";

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CargarRegistrosPagados(ddlUsuarioReverso.SelectedValue,txtReferencia.Text, ddlBqdTransaccion.SelectedValue.ToString(), out sMensajeError, out sError);

            if (dt.Tables[0].Rows.Count<=0 || dt.Tables.Count<=0)
            {
                OKMessageBox1.ShowMessage("NO EXISTE DATOS, según los parametros seleccionados", "INFORMACIÓN");
                return;
            }

            DataTable dtRegistros = new DataTable();
            dtRegistros.Columns.Add(new DataColumn("fecha", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("propietarioDeuda", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("codigoServicio", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("descripcionServicio", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("valorCancelado", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("entidad", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("secuenciaPago", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("idPropietario", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("servPagoAgil", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("tipoPago", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("numeroCuenta", typeof(string)));


            for (int i = 0; i<dt.Tables[0].Rows.Count; i++)
            {

                DataRow drow = dtRegistros.NewRow();

                if (dt.Tables[0].Rows[i]["solicitud_id"].ToString().Equals(codPrepagoClaro) ||
                    dt.Tables[0].Rows[i]["solicitud_id"].ToString().Equals(codPrepagoCnt) ||
                    dt.Tables[0].Rows[i]["solicitud_id"].ToString().Equals(codPrepagoMovistar) ||
                    dt.Tables[0].Rows[i]["solicitud_id"].ToString().Equals(codRecargaPrepagoMovistar))
                {
                    OKMessageBox1.ShowMessage("No se realiza REVERSOS DE RECARGAS de PAGO AGIL");
                    return;
                }

                drow["fecha"] = dt.Tables[0].Rows[i]["fecha_registro"].ToString();
                drow["propietarioDeuda"] = dt.Tables[0].Rows[i]["nombre_propietario"].ToString();
                drow["codigoServicio"] = dt.Tables[0].Rows[i]["referencia"].ToString();
                drow["descripcionServicio"] =  dt.Tables[0].Rows[i]["descripcion_servicio"].ToString();
                drow["valorCancelado"] = dt.Tables[0].Rows[i]["total_rubros"].ToString();
                drow["entidad"] = dt.Tables[0].Rows[i]["id_entidad"].ToString();
                drow["secuenciaPago"] = dt.Tables[0].Rows[i]["secuencia_pago"].ToString();
                drow["idPropietario"] = dt.Tables[0].Rows[i]["id_propietario"].ToString();
                drow["servPagoAgil"] = dt.Tables[0].Rows[i]["solicitud_id"].ToString();
                drow["tipoPago"] = dt.Tables[0].Rows[i]["tipo_pago"].ToString();
                drow["numeroCuenta"] = dt.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString();

                dtRegistros.Rows.Add(drow);

                grdSDTDATOS.DataSource = dtRegistros;
                grdSDTDATOS.DataBind();
            }


            //txtCodigoSocioEfectivo.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reversos");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSDTDATOS_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "reversar")
        {
            string sPVError, sError;
            string dtParametrosJson, sTipoID = "", sMsgErr, sRespCode, sRespuesta, sSecuencia, sRespuestaReverso, sMappedRespCode, sMensajeCore;
            string sEntidadId = "", sActionCode = "";

            int fila = int.Parse(e.CommandArgument.ToString());

            lblSecuenciaPago.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblSecuenciaPago")).Text;
            lblCodigoEntidad.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblEntidad")).Text;
            lblTotalPagar.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblValorCancelado")).Text;
            lblNombrePropietario.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblNombreTitular")).Text;
            lblIdentificacionPropietario.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblIdPropietario")).Text;
            lblTipoPago.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lbltppago")).Text;
            lblNroCuenta.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblNumeroCuenta")).Text;
            //lblReferebciaGRDDETPAG.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblClaveCatastralGRDDETPAG")).Text;

            ReversoMacas reveMacas = new ReversoMacas();
            try
            {
                objUsario objUsuario = (objUsario)Session["usuarios"];

                if (lblTipoPago.Text.Equals("D") && (objUsuario.SCodigoUser.Equals("979") || objUsuario.SCodigoUser.Equals("16"))) {
                
                }else if (lblTipoPago.Text.Equals("D") && (!objUsuario.SCodigoUser.Equals("979") || !objUsuario.SCodigoUser.Equals("16"))) //Unicamente puede realizar reversos de debito a la cuenta Jesscia Caguna o Magally Marquez
                {
                    OKMessageBox1.ShowMessage("Sin autorización para Reversar. Jesica Caguana o Magally Marquez lo puede realizar","INFORMACIÓN");
                    return;
                }

                DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(lblSecuenciaPago.Text, out sPVError, out sError));

                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtIdentificacion.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblIdentificacionContribuyente.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblNombreContribuyente.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                        lblCodigoSocio.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                        ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["es_socio"].ToString();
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

                        grdDetallePagos.Visible = true;
                        btnAnularPago.Visible = true;

                        txtObservaciones.Text = null;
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


                ModalPopupExtender.Show();
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                log.Error("Ha ocurrido un error ver la información del pago. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Integración de servicios pago agil.");
                /*OKMessageBox1.ShowMessage("Ha ocurrido un error ver la información del pago." + "<br>" +
                                          "INFORMAR AL SISTEMA: ", "Exception : VER PAGO");*/

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REVERSO DE PAGO");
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

    private void ObtenerReverso(string sEntidadId, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;
        try
        {
            DataSet ds = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).Contable(sEntidadId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "8")
                            {
                                lblCodigoProdReverso.Text = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                lblCodigoTransaReverso.Text = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE_BD";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }

            DataSet dsCuentas = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).Cuentas("2", sEntidadId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (dsCuentas.Tables[0].Rows.Count != 0)
                    {
                        lblCuentaDeposito.Text = dsCuentas.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }

    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        string sTipoID = "", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, dtParametrosJson, sMsgErr, sRespCode, sRespuesta, sSecuencia, sRespuestaReverso, sMappedRespCode, sMensajeCore, sActionCode, sMensajeError, sEtiqueta, sSecuenciaPagoTransa;
        ReversoMacas reveMacas = new ReversoMacas();
        try
        {
            if (lblTipoPago.Text.Equals("E"))
                ObtenerReverso(lblCodigoEntidad.Text, out sMensajeError, out sEtiqueta);
            else
                ObtenerReversoDebitoCuenta(lblCodigoEntidad.Text, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            if (txtObservaciones.Text.Length < 5)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "Tiene que ingresar la observaciones del reverso.";
                ModalPopupExtender.Show();
                return;
            }

            if (lblIdentificacionContribuyente.Text.Length == 10)
                sTipoID = "C";

            if (lblIdentificacionContribuyente.Text.Length == 13)
                sTipoID = "R";

            if (sTipoID.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe el tipo de identificación del contribuyente.";
                ModalPopupExtender.Show();
                return;
            }

            if (lblCodigoProdReverso.Text.Length == 0 || lblCodigoTransaReverso.Text.Length == 0 || lblCodigoConceptoReverso.Text.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe la configuración para realizar el reverso.";
                ModalPopupExtender.Show();
                return;
            }



            if (lblCodigoTransaReverso.Text.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe el código para anular la transacción.";
                ModalPopupExtender.Show();
                return;
            }
            //--Datos Anulacion--
            /*if (lblCodigoUsuarioTrx.Text.Length == 0 || lblCodigoSucursalTrx.Text.Length == 0 || lblCodigoAgenciaTrx.Text.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe los datos de usuario de la transacción.";
                ModalPopupExtender.Show();
                return;
            }*/

            GenerarSecuenciaPago(out sSecuenciaPagoTransa, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            //lblSecuenciaPago.Text = sSecuenciaPagoTransa;
            DatosTransaRevePago sdatosTransaRP = new DatosTransaRevePago();
            sdatosTransaRP.sAccion = "GRABAR";
            sdatosTransaRP.sCodigoEmpresa = ((objUsario)Session["usuarios"]).SCodigoEmp;
            sdatosTransaRP.sCodigoMoneda = "1";
            sdatosTransaRP.sCodigoTipoCliente = "1";
            sdatosTransaRP.sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosTransaRP.sCodigoAgencia = ((objUsario)Session["usuarios"]).SCodAge;
            if (lblTipoPago.Text.Equals("D"))//Afectación Cuenta del socio, ahorros vista
            {
                sdatosTransaRP.sCodigoProductoTN = lblCodigoProdReverso.Text;
                sdatosTransaRP.sCodigoTransaccionTN = lblCodigoTransaReverso.Text;
                sdatosTransaRP.sCodigoConceptoTN = lblCodigoConceptoReverso.Text;
            }
            else
            {
                sdatosTransaRP.sCodigoProductoTN = "0";
                sdatosTransaRP.sCodigoTransaccionTN = "0";
                sdatosTransaRP.sCodigoConceptoTN = "0";
            }
            sdatosTransaRP.sCuentaBancos = "";
            if (lblTipoPago.Equals("E"))
                sdatosTransaRP.sNumeroCuenta = lblCuentaDeposito.Text;
            else
                sdatosTransaRP.sNumeroCuenta = lblNroCuenta.Text;

            sdatosTransaRP.sIdentificacion = "";
            sdatosTransaRP.sNumeroComprobante = sSecuenciaPagoTransa;// lblSecuenciaPago.Text;
            sdatosTransaRP.sValorEfectivo = txtTotalPagar.Text; //txtTotalRubros.Text;
            sdatosTransaRP.sValorCheque = "0";
            sdatosTransaRP.sObservaciones = "Contribuyente: " + lblNombrePropietario.Text + " ID: " + lblIdentificacionPropietario.Text + " Secuencia Pago: " + lblCuentaDeposito.Text + " REF: " + lblReferebciaGRDDETPAG.Text + " CANAL: Ventanilla";
            sdatosTransaRP.sNombreMaquina = ((objUsario)Session["usuarios"]).SNombreMaquina;
            sdatosTransaRP.sCodigoUsuario = ((objUsario)Session["usuarios"]).SCodigoUser;
            sdatosTransaRP.sCedulaPersonaRealizaTransa = ((objUsario)Session["usuarios"]).SCodigoUser;// txtIDPersonaRealiTRX.Text;
            sdatosTransaRP.sNombrePersonaRealizaTransa = ((objUsario)Session["usuarios"]).SCodigoRol; // txtNombrePerRealTRX.Text;
            sdatosTransaRP.sValorTransaCodDesglose = "0";
            datosTransaRevePago = encriptarJson(sdatosTransaRP);

            DatosComision sdatosComision = new DatosComision();
            if (lblTipoPago.Text.Equals("E"))
            {
                sdatosComision.sCodigoOTTransaccionesOT = lblCodigoTransaReverso.Text;
                sdatosComision.sCodigoConceptoOT = lblCodigoConceptoReverso.Text;
            }
            else
            {
                sdatosComision.sCodigoOTTransaccionesOT = "0";
                sdatosComision.sCodigoConceptoOT = "0";
            }
            sdatosComision.sCuentaBancosOT = "N";
            sdatosComision.sNumeroComprobanteOT = lblSecuenciaPago.Text;
            sdatosComision.sValorEfectivoOT = lblTotalPagar.Text;
            sdatosComision.sValorChequeOT = "0";
            sdatosComision.sObservacionesOT = "Contribuyente: " + lblNombrePropietario.Text + " ID: " + lblIdentificacionPropietario.Text + " Secuencia Reverso: " + lblSecuenciaPago.Text + " REF: " + lblReferebciaGRDDETPAG.Text + " CANAL: Ventanilla";
            sdatosComision.sCodigoSucursalDestinoOT = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosComision.sCodTransaOTElimina = lblCodigoTRXComisionOT.Text;
            sdatosComision.dtDineroOT = null;
            if (lblTotalPagar.Text == "0.00")
                sdatosComision.sExclusivoComision = "1";
            else
                sdatosComision.sExclusivoComision = "0";
            datosComision = encriptarJson(sdatosComision);



            DatosTransaccion sdatosTransa = new DatosTransaccion();
            //  sdatosTransa.sParametrosJSON = dtParametrosJson;
            sdatosTransa.sTipoID = sTipoID;
            sdatosTransa.sIDContribuyente = lblIdentificacionPropietario.Text;
            sdatosTransa.sNombreContribuyente = lblNombrePropietario.Text;
            sdatosTransa.sEsSocio = ddlSocio.SelectedValue;
            sdatosTransa.sCodigoSocio = lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text;
            sdatosTransa.sPorcentajeIVA = "";
            sdatosTransa.sTotalRubros = txtTotalRubros.Text;// lblTotalPagar.Text;//txtTotalRubros.Text;
            sdatosTransa.sTotalPagar = txtTotalPagar.Text;
            sdatosTransa.sPlataforma = "V";
            sdatosTransa.sTelefonoContribuyente = txtTelefono.Text;
            sdatosTransa.sEmailContribuyente = txtEmail.Text;
            sdatosTransa.dsRubros = ""; //VERIFICAR QUE SE PONEEE
            sdatosTransa.sObservacionesAnula = txtObservaciones.Text;
            sdatosTransa.sSecuencia = lblSecuenciaPago.Text;
            sdatosTransa.sCodigoIP = lblCodigoEntidad.Text; //verificar
            if (lblTipoPago.Text.Equals("E"))
                sdatosTransa.sCanal = "2"; //verificar
            else
                sdatosTransa.sCanal = "4";
            sdatosTransa.sIDPropietario = lblIdentificacionContribuyente.Text;
            sdatosTransa.sNombrePropietario = lblNombreContribuyente.Text;
            datosTransaccion = encriptarJson(sdatosTransa);


            DatosReverso sdatosReverso = new DatosReverso();
            sdatosReverso.sCodigoUsuarioTransaccion = "0";
            sdatosReverso.sCodigoSucursalTransaccion = "0";
            sdatosReverso.sCodigoAgenciaTransaccion = "0";
            datosReverso = encriptarJson(sdatosReverso);

            List<rubrosReversar> sParametrosRubrosReve = new List<rubrosReversar>();


            sParametrosRubrosReve.Add(new rubrosReversar()
            {
                SolicitudId = lblReferebciaGRDDETPAG.Text,
                solicitudPago = lblSecuenciaPago.Text,
                Motivo = txtObservaciones.Text //"prueba de reverso pago agil"
            }); ;




            reveMacas.rubrosReve = sParametrosRubrosReve;
            dtParametrosJson = encriptarJson(reveMacas);

            if (lblTipoPago.Text.Equals("E"))
            {
                new clsPagosReverso((objGeneral)Session["servidor"]).pagoRevEntidadesHttps(maquinaIP, "10502", "2000",
                                                                        "3000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, "", "", "",
                                                                       dtParametrosJson, lblSecuenciaPago.Text, Convert.ToDouble(lblTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, lblSecuenciaPago.Text,
                                                                       out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuencia, out sRespuestaReverso, out sMsgErr, out sRespCode, out sMensajeCore);
            }
            else
            {
                //10500 - codServicio de Entidad
                //5000  - codigoReverso para el core-CREA
                //3000  - codigoReverso para proceso con Entidad(PagoAgil)
                new clsPagosReverso((objGeneral)Session["servidor"]).pagoRevEntidadesHttps(maquinaIP, "10502", "5000",
                                                                        "3000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, "", "", "",
                                                                       dtParametrosJson, lblSecuenciaPago.Text, Convert.ToDouble(lblTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, lblSecuenciaPago.Text,
                                                                       out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuencia, out sRespuestaReverso, out sMsgErr, out sRespCode, out sMensajeCore);
            }





            if (sRespCode == "0")
            {
                if (sMensajeCore == "TRANSACCION OK")
                {
                    OKMessageBox1.ShowMessage("El reverso se realizo exitosamente", "INFORMACION REVERSO");
                    Response.Redirect("reversos_rst.aspx");
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el reverso: " + sMsgErr + " Proyecto: ReversoPagoServiciosEM");
                    OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de registrar el reverso: " + sMsgErr + " Proyecto: ReversoPagoServiciosEM");
                OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de anular el pago. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
            /* lblMensaje.Text = "Exception : ANULAR PAGO <br> Ha ocurrido un error al momento de anular el pago." + "<br>" +
                                   "INFORMAR AL SISTEMA: ";*/
            ModalPopupExtender.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : ANULAR PAGO";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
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
            log.Error("Ha ocurrido un error al momento de generar la secuencia: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("reversos_rst.aspx");
    }

    private void ObtenerReversoDebitoCuenta(string sEntidadId, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;
        try
        {
            DataSet ds = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).ContabilidadWeb(sEntidadId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "22")
                            {
                                lblCodigoProdReverso.Text = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                lblCodigoTransaReverso.Text = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE_BD";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }

    public void aperturaCaja(out string sMensajeError, out string sEtiqueta, out string sAux)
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            sAux = "1";
            sEtiqueta = "Exception : APERTURA CAJA";
            sMensajeError = "INFORMAR AL SISTEMA";
            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: PagoAgil");
        }

    }
}

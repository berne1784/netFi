using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;
using CapaDatosWhatsApp;

public partial class ActivarCuentas : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C27_ACTIVA_CUENTAS";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarMoneda();
            CargarProducto();
            CargarTiposEstado();
        }
    }

    void CargarMoneda()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "codigo_moneda";
                cmbMoneda.DataSource = dt1.Tables[0];
                cmbMoneda.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MONEDA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarProducto()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsInformacion(objGen)).CargarProducto_estcue(objUse.SCodigoUser, txtMoneda.Text, "1", objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbProducto.DataTextField = "descripcion";
                cmbProducto.DataValueField = "codigo_producto";
                cmbProducto.DataSource = dt.Tables[0];
                cmbProducto.DataBind();

                cmbProducto_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarTiposEstado()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtSen = (new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM CAPTA_TIPOS_ESTADOS_CUENTAS where CODIGO_ESTADO<>2", out sError);
            if (sError.Length == 0)
            {
                ddlEstado.DataTextField = "descripcion";
                ddlEstado.DataValueField = "CODIGO_ESTADO";
                ddlEstado.DataSource = dtSen.Tables[0];
                ddlEstado.DataBind();

                ddlEstado_SelectedIndexChanged(null, null);
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPO ESTADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPO ESTADOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO ESTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO ESTADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    r2d2 r = new r2d2();
    private void CargarDatos()
    {
        try
        {
            string sMensajes, sMensajeria;

            txtNumeroCuenta.Style.Add("display", "none");
            lnkSocio.Style.Add("display", "none");
            DataSet dt = (new clsActivaCuentas((objGeneral)Session["servidor"])).CargarDatosSocios(
                        "1", txtMoneda.Text, "1", txtProducto.Text, txtNumeroCuenta.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sMensajeria, out sError);
            if (sError.Length == 0)
            {
                try
                {
                    if (dt.Tables[0].Rows.Count == 0)
                    {
                        sMensajes = "Socio no tiene asignado ningua cuenta del producto indicado.. ";
                    }
                    else
                    {
                        txtNombreCuenta.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
                        txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                        txtNombreSucursal.Text = dt.Tables[0].Rows[0]["DESC_SUCURSAL"].ToString();
                        txtCodigoAgencia.Text = dt.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                        txtNombreAgencia.Text = dt.Tables[0].Rows[0]["DESC_AGENCIA"].ToString();
                        try
                        {
                            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_INICIAL"].ToString());
                        }
                        catch { }
                        txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_FINAL"].ToString());
                        txtCodigoSocio.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                        txtNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                        txtCedulaSocio.Text = dt.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString();
                        txtNombreCuenta1.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
                        txtCedulaBeneficiario.Text = dt.Tables[0].Rows[0]["CUEN_CEDULA_BENE"].ToString();
                        txtNombreBeneficiario.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE_BENE"].ToString();
                        txtNumLibreta.Text = dt.Tables[0].Rows[0]["CUEN_NUMERO_LIBRETA"].ToString();
                        txtCodigoEstado.Text = dt.Tables[0].Rows[0]["CODIGO_ESTADO"].ToString();
                        txtNombreEstado.Text = dt.Tables[0].Rows[0]["DESC_ESTCTA"].ToString();
                        txtDisponible.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString(), ".");
                        txtBloqueado.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString(), ".");
                        txtSaldoTotal.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_TOTAL"].ToString(), ".");
                        txtTotalInicial.Text = "";
                    }
                }
                catch
                {
                    txtNombreCuenta.Text = "";
                    txtCodigoSucursal.Text = "";
                    txtNombreSucursal.Text = "";
                    txtCodigoAgencia.Text = "";
                    txtNombreAgencia.Text = "";
                    txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
                    txtFechaFinal_CalendarExtender.SelectedDate = DateTime.Today;
                    txtCodigoSocio.Text = "";
                    txtNombreSocio.Text = "";
                    txtCedulaSocio.Text = "";
                    txtNombreCuenta1.Text = "";
                    txtCedulaBeneficiario.Text = "";
                    txtNombreBeneficiario.Text = "";
                    txtNumLibreta.Text = "";
                    txtCodigoEstado.Text = "";
                    txtNombreEstado.Text = "";
                    txtDisponible.Text = "";
                    txtBloqueado.Text = "";
                    txtSaldoTotal.Text = "";
                    txtTotalInicial.Text = "";
                    ImageButton1.Visible = false;
                    lblEtiGrabar.Visible = false;
                }
                txtNumeroCuenta.Style.Add("display", "");
                lnkSocio.Style.Add("display", "");

                ImageButton1.Visible = true;
                lblEtiGrabar.Visible = true;
            }
            else
            {

                ImageButton1.Visible = false;
                lblEtiGrabar.Visible = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DEL SOCIO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBTENER SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : OBTENER SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarCambio()
    {
        try
        {
            string Mensajes, sError, PVError;
            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsActivaCuentas((objGeneral)Session["servidor"])).GuardarCambioEstado(((objUsario)Session["usuarios"]).SCodigoUser, "1", "1", "1",
                                                                                          txtProducto.Text, txtMoneda.Text, txtCodigoSocio.Text, txtNumeroCuenta.Text,
                                                                                          txtCodigoEstado.Text, /*txtCodEstado.Text,*/ ddlEstado.SelectedValue.ToString(), ((objUsario)Session["usuarios"]).SNombreMaquina, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("El cambio se Realizo Exitosamente...");

                        enviarsmsWhats(txtCodigoSocio.Text, "activacioncuenta");

                        CargarDatos();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CAMBIO", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR CAMBIO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMBIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR CAMBIO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMBIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR CAMBIO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CAMBIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR CAMBIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void enviarsmsWhats(string codigoSocio, string templateEnvio)
    {
        DataSet dtInfoSocio = null;
        DataSet dtInfoTemplate = null;
        String sMsgError, sEtiqueta, sMensajeError;
        string codSocioMari = codigoSocio;
        /// Variables para el proveedor
        List<clsVariablesWh> sVariablesProvee = new List<clsVariablesWh>();
        clsEjecutaProcedimientosMari ejecutaProcedimientosMari = new clsEjecutaProcedimientosMari();

        //Obtiene Datos del Socio
        dtInfoSocio = ejecutaProcedimientosMari.getDataSociosMari("CODIGO_SOCIO", codSocioMari, out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]);

        if (sMensajeError.Length == 0)
        {
            //Se envía Notificación MARI
            // new clsEnviaMensajeWhatsApp().sendNotificationMari("4", "notificacion_segurosdesgravamen2", codSocioMari, "COMPARTIR-DOCUMENTOS - "+ lblcodigoDocumento.Text, sVariablesProvee, out sEtiqueta, out sMensajeError);

            //Envio el mensaje WhatsApp
            string template = templateEnvio;
            string numCelular = dtInfoSocio.Tables[0].Rows[0]["celular"].ToString();
            string sRequest = "";
            string sResponse = "";
            clsRespuestaAPI respApi = new clsRespuestaAPI();
            (new clsEnviaMensajeWhatsApp()).enviaMensaje(template, numCelular, sVariablesProvee, out sMsgError, out sRequest, out sResponse, out respApi);

            if (sMsgError.Length != 0)
            {
                log.Info("Error al enviar el mensaje WhatsApp >>> " + sMsgError);
            }

            if (respApi.contacts == null)
            {
                if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, "DPF", "NE", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                else
                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);

            }
            else
            {
                if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, "DPF", "EN", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                else
                    log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
            }
        }
    }
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        GuardarCambio();
    }
    protected void ImbBtnNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/ActivarCuentas.aspx");
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue;
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {

    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue;
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {

    }
    protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodEstado.Text = ddlEstado.SelectedValue;
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
}
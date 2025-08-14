using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosMantenimiento;
using System.Data;
using CapaDatosObjetos;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Net;
using CapaDeDatos;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDeDatosCommons;
using Oracle.DataAccess.Client;

public partial class Mantenimiento_SolicitudServicios : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string Error, PVError;
    const string CODIGO_OPCION = "B41";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarServicios();
            //CargarProducto();

            txtFecActDet.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    void CargarDatos()
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodigoSocio.Text);
        txtCodigoSocio.Text = L[0].ToString();

        CargarSerContratados();
        CargarProducto();

    }

    void CargarProducto()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsInformacion(objGen)).CargarDatosSql("SELECT cuen_numero_cuenta, "
                                                                         + "cuen_numero_cuenta || ' ' || (SELECT descripcion "
                                                                         + "FROM CONF_PRODUCTOS "
                                                                         + "WHERE codigo_producto = ccs.codigo_producto "
                                                                         + "AND codigo_act_financiera = ccs.codigo_act_financiera "
                                                                         + "AND estado = 'A')||'^'|| codigo_producto as descripcion "
                                                                     + "FROM capta_cuentas_socios ccs "
                                                                     + "WHERE codigo_socio = " + txtCodigoSocio.Text
                                                                     + " AND codigo_estado in (1) "
                                                                     + "order by codigo_producto", out Error);
            if (Error.Length == 0)
            {
                ddlProducto.DataTextField = "descripcion";
                ddlProducto.DataValueField = "cuen_numero_cuenta";
                ddlProducto.DataSource = dt.Tables[0];
                ddlProducto.DataBind();

                //r2d2 rd = new r2d2();
                //List<string> L = rd.sith(ddlProducto.SelectedItem.Text);
                //txtNumCuentaDet.Text = L[1].ToString();

                ddlProducto_SelectedIndexChanged(null, null);
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTOS", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }



    void CargarServicios()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento(objGen)).CargarListaServicios(out Error, out PVError);
            if (Error.Length == 0)
            {
                if (PVError.Length == 0)
                {
                    grdServicios.DataSource = dt.Tables[0];
                    grdServicios.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR LISTADO SERVICIOS", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR LISTADO SERVICIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO SERVICIOS", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO SERVICIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarSerContratados()
    {
        try
        {
            string NombreSocio, sBloqueo, sMensajeError, sEtiqueta;

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento(objGen)).CargarServiciosContratados(txtCodigoSocio.Text, out NombreSocio, out Error, out PVError);
            if (Error.Length == 0)
            {
                if (PVError.Length == 0)
                {
                    txtNombreSocio.Text = NombreSocio;
                    grdServiciosContratados.DataSource = dt.Tables[0];
                    grdServiciosContratados.DataBind();

                    divBloqueDebloqueo.Attributes.Add("style", "background-color:#FFFFFF");

                    UsuarioBloqueo(out sBloqueo, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sBloqueo == "B")
                        {
                            lblEstadoUsuario.Text = "Usuario Bloqueado";
                            divBloqueDebloqueo.Attributes.Add("style", "background-color:#f16d6d");
                        }

                        if (sBloqueo == "N")
                        {
                            lblEstadoUsuario.Text = "Usuario Activado";
                            divBloqueDebloqueo.Attributes.Add("style", "background-color:#aff16d");
                        }

                        if (sBloqueo == "U")
                        {
                            lblEstadoUsuario.Text = "Usuario no Registrado";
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


                    Panel1.Visible = true;
                    Panel2.Visible = true;
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR SERVICIOS CONTRATADOS", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR SERVICIOS CONTRATADOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR SERVICIOS CONTRATADOS", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR SERVICIOS CONTRATADOS");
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
            txtNombreSocio.Text = null;
            Panel1.Visible = false;
            Panel2.Visible = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SERVICIOS CONTRATADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SERVICIOS CONTRATADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarDatosDetalle()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento(objGen)).CargarSerContratadosDetalle(txtCodigoSocio.Text, lblCodServicioContra.Text, out Error, out PVError);
            if (Error.Length == 0)
            {
                if (PVError.Length == 0)
                {
                    grdDetalleServicios.DataSource = dt.Tables[0];
                    grdDetalleServicios.DataBind();
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS DETALLE", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS DETALLE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DETALLE", Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DETALLE");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CargarCuentas()
    {

    }
    void GrabarEliminarServicios()
    {
        try
        {
            string Mensajes, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if (lblCodServico.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("DEBE SELECCIONAR UN SERVICIO CONTRATADOS PARA  GUARDAR - ELIMINAR  SERVICIOS...");
                return;
            }
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarServicioContratado(lblAccion.Text, lblCodServico.Text, txtCodigoSocio.Text, txtFechaIni.Text,
                                                                                                  txtFechaFin.Text, txtCupoMaximo.Text, ddlEstado.SelectedValue,
                                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                  ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoEmp, txtIdSocio.Text, txtMontoAnteriorCab.Text, txtConfNuevo.Text,
                                                                                                  out Mensajes, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(Mensajes);
                        CargarSerContratados();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR SERVICIOS", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR SERVICIOS");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR SERVICIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR SERVICIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR SERVICIO CONTRATADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR SERVICIO CONTRATADO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR SERVICIO CONTRATADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR SERVICIO CONTRATADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarEliminarServiciosDetalle()
    {
        try
        {
            string Mensajes, sError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarServicioDetalle(lblAccionDet.Text, txtCodSerDet.Text, txtCodigoSocio.Text,
                                                                                                txtCodProductoDet.Text, "1", txtNumCuentaDet.Text,
                                                                                                txtCupoMaxDet.Text, txtFecActDet.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, "1", txtIdSocio.Text, ((objUsario)Session["usuarios"]).SCodSuc, txtMontoAnteriorDet.Text, txtConfNuevo.Text,
                                                                                                out Mensajes, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(Mensajes);
                        CargarDatosDetalle();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR SERVICIO DETALLE", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR SERVICIO DETALLE");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR SERVICIO DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR SERVICIO DETALLE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR SERVICIO DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR SERVICIO DETALLE");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR SERVICIO DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR SERVICIO DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
        this.getInfoSocio(null, null);
    }
    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        Button1_Click(null, null);
    }
    protected void grdServicios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtConfNuevo.Text = null;
            grdServicios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodServico.Text = ((Label)grdServicios.SelectedRow.FindControl("lblCodigoServicioGRD")).Text;
            lblDescripSer.Text = ((Label)grdServicios.SelectedRow.FindControl("lblServiDescripGRD")).Text;

            btnGrabar.Enabled = true;
            btnEliminarSer.Enabled = false;

            txtFechaIni.Text = null;
            txtFechaFin.Text = null;
            txtCupoMaximo.Text = null;

            ddlEstado.SelectedValue = "A";

            txtCodProductoDet.Text = null;
            txtNumCuentaDet.Text = null;
            txtCupoMaxDet.Text = null;
            txtCodSerDet.Text = null;
            txtFecActDet.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIni.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFin.Text = System.DateTime.Now.AddYears(5).ToString("dd/MM/yyyy");
            ddlProducto.SelectedIndex = 0;
            ddlProducto_SelectedIndexChanged(null, null);

            Panel2.Visible = false;
            txtConfNuevo.Text = "NUEVO";
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdServiciosContratados_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblAccion.Text = null;
            grdServiciosContratados.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodServicioContra.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCodServicioGRD")).Text;

            lblCodServico.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCodServicioGRD")).Text;
            lblDescripSer.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblDescripcionGRD")).Text;
            txtFechaIni.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblFechaIniGRD")).Text;
            txtFechaFin.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblFechaFinGRD")).Text;
            txtCupoMaximo.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCupoMaximoGRD")).Text;
            ddlEstado.SelectedValue = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblEstadoGRD")).Text;
            txtCupoMaxDet.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCupoMaximoGRD")).Text;
            //lblCuenNumeroCta.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblNroCtaGRD")).Text;

            btnEliminarSer.Enabled = true;
            txtMontoAnteriorCab.Text = ((Label)grdServiciosContratados.SelectedRow.FindControl("lblCupoMaximoGRD")).Text;

            CargarDatosDetalle();
            CargarCuentas();

            txtCodSerDet.Text = lblCodServico.Text;

            Panel2.Visible = true;
            lblAccion.Text = "NUEVO";
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SERVICIOS CONTRATADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SERVICIOS CONTRATADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDetalleServicios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdDetalleServicios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            txtCodSerDet.Text = ((Label)grdDetalleServicios.SelectedRow.FindControl("lblServGRD")).Text;
            try
            {
                ddlProducto.SelectedValue = ((Label)grdDetalleServicios.SelectedRow.FindControl("lblCuenNumCuentaGRD")).Text;
                ddlProducto_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Cuenta no existe o se encuentra cerrada");
                return;
            }

            //txtNumCuentaDet.Text = ;
            txtCupoMaxDet.Text = ((Label)grdDetalleServicios.SelectedRow.FindControl("lblCupoMaxGRD")).Text;
            txtFecActDet.Text = ((Label)grdDetalleServicios.SelectedRow.FindControl("lblFecActuGRD")).Text;
            txtMontoAnteriorDet.Text = ((Label)grdDetalleServicios.SelectedRow.FindControl("lblCupoMaxGRD")).Text;

            btnEliminarSer.Enabled = true;
        }
        catch (Exception ex)
        {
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
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtConfNuevo.Text = null;
        txtFechaIni.Text = null;
        txtFechaFin.Text = null;
        txtCupoMaximo.Text = null;

        lblCodServico.Text = null;
        lblDescripSer.Text = null;

        ddlEstado.SelectedValue = "A";
        txtConfNuevo.Text = "NUEVO";
    }
    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0 && txtCupoMaximo.Text.Length != 0)
        {
            lblAccion.Text = "GRABAR";
            GrabarEliminarServicios();
            txtConfNuevo.Text = null;
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
        }
    }
    protected void btnNuevoDet_Click(object sender, EventArgs e)
    {
        txtConfNuevo.Text = null;
        txtCodProductoDet.Text = null;
        txtNumCuentaDet.Text = null;
        txtCupoMaxDet.Text = null;

        txtFecActDet.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        ddlProducto.SelectedIndex = 0;
        ddlProducto_SelectedIndexChanged(null, null);
        txtConfNuevo.Text = "NUEVO";
    }
    protected void btnGrabarDet_Click(object sender, EventArgs e)
    {
        lblAccionDet.Text = null;
        if (txtCodSerDet.Text.Length != 0 && txtCodProductoDet.Text.Length != 0 && txtNumCuentaDet.Text.Length != 0)
        {
            lblAccionDet.Text = "GRABAR";
            GrabarEliminarServiciosDetalle();
            txtConfNuevo.Text = null;
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
        }
    }
    protected void ddlProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNumCuentaDet.Text = ddlProducto.SelectedValue;
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(ddlProducto.SelectedItem.Text);
        txtCodProductoDet.Text = L[1].ToString();
        //txtNumCuentaDet.Text = L[1].ToString();
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccion.Text = null;
        if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0 && txtCupoMaximo.Text.Length != 0)
        {
            lblAccion.Text = "ELIMINAR";
            GrabarEliminarServicios();

            btnEliminarSer.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }
    protected void btnEliminarSer_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el Servicio...");
    }
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        lblAccionDet.Text = null;
        if (txtCodProductoDet.Text.Length != 0 && txtNumCuentaDet.Text.Length != 0)
        {
            lblAccionDet.Text = "ELIMINAR";
            GrabarEliminarServiciosDetalle();
            btnEliminarSerDet.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }
    protected void btnEliminarSerDet_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Esta Seguro de Eliminar el Detalle...");
    }
    protected void txtFechaIni_TextChanged(object sender, EventArgs e)
    {
        DateTime date;
        if (!DateTime.TryParseExact(txtFechaIni.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
        {
            txtFechaIni.Text = null;
            OKMessageBox1.ShowMessage("La Fecha Inicial No Tiene el Formato Correcto...(dd/MM/yyyy)");
        }
    }
    protected void txtFechaFin_TextChanged(object sender, EventArgs e)
    {
        DateTime date;
        if (!DateTime.TryParseExact(txtFechaFin.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
        {
            txtFechaFin.Text = null;
            OKMessageBox1.ShowMessage("La Fecha Final No Tiene el Formato Correcto...(dd/MM/yyyy)");
        }
    }

    protected void cmdImpContrato_Click(object sender, EventArgs e)
    {
        try
        {
            r2d2 r = new r2d2();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrServWeb_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtn, dtj, dti, dtc, dtb, dtgen, dtFluFin;

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
            //                                                                + "from sifv_usuarios_sistema where codigo_sucursal = " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString()
            //                                                                + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));

            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
            //                                                                 "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
            //                                                                 "where v.codigo_ventanilla = " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " union " +
            //                                                                 "select  " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " codigo_ventanilla from dual )) and trim(upper(usu_cargo))like case when(select count(v.codigo_sucursal) " +
            //                                                                 "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " ) > 0 then '%SUPERVISOR DE VENTANILLA%' else '%JEFE DE AGENCIA%' " +
            //                                                                 "end and estado = 'A'", out sError));

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("SELECT sus.usu_nombres||' '||sus.usu_apellidos as nombre, sus.usu_cargo cargo, sur.codigo_usuario, sur.codigo_rol " +
                                                                    "FROM COOPCREA.sifv_usuarios_sistema sus " +
                                                                    "inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                                                                    "where sur.codigo_sucursal = " + objUse.SCodSuc.ToString() +
                                                                    "AND sur.CODIGO_ROL in ('JEF_AGEN','SUP_VENT') and sus.estado='A' ", out sError));
            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                              "Sucursal: " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                    return;
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS JEFE AGENCIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .07f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tsolIng1 = new PdfPTable(4);
            tsolIng1.WidthPercentage = 100;
            tsolIng1.TotalWidth = page.Width - 90;
            tsolIng1.HorizontalAlignment = 0;
            float[] widthstsolIng1 = new float[] { .3f, .4f, .1f, .4f };
            tsolIng1.SetWidths(widthstsolIng1);
            tsolIng1.SpacingBefore = 10f;

            PdfPTable tsolIng2 = new PdfPTable(5);
            tsolIng2.WidthPercentage = 70;
            tsolIng2.HorizontalAlignment = 0;
            float[] widthstsolIng2 = new float[] { .3f, .1f, .1f, .1f, .1f };
            tsolIng2.SetWidths(widthstsolIng2);

            PdfPTable tsolIng3 = new PdfPTable(5);
            tsolIng3.WidthPercentage = 70;
            tsolIng3.HorizontalAlignment = 0;
            float[] widthstsolIng3 = new float[] { .3f, .1f, .1f, .1f, .1f };
            tsolIng3.SetWidths(widthstsolIng3);
            tsolIng3.SpacingAfter = 10f;

            PdfPTable tsolIng4 = new PdfPTable(3);
            tsolIng4.WidthPercentage = 100;
            tsolIng4.HorizontalAlignment = 0;
            float[] widthstsolIng4 = new float[] { .07f, .2f, .3f };
            tsolIng4.SetWidths(widthstsolIng4);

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


            ////---------------Tablas Flujo de Informacion Socios----------------////

            PdfPTable tfinf = new PdfPTable(3);
            tfinf.WidthPercentage = 20;
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f };
            tfinf.SetWidths(widths);
            //tfinf.SpacingBefore = 20f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tfinf1 = new PdfPTable(3);
            tfinf1.WidthPercentage = 20;
            tfinf1.HorizontalAlignment = 1;
            float[] widths1 = new float[] { .1f, .2f, .1f };
            tfinf1.SetWidths(widths1);

            PdfPTable tfinf2 = new PdfPTable(3);
            tfinf2.WidthPercentage = 100;
            tfinf2.TotalWidth = page.Width - 20;
            tfinf2.HorizontalAlignment = 0;
            float[] widths2 = new float[] { .1f, .2f, .1f };
            tfinf2.SetWidths(widths2);

            PdfPTable tfinf3 = new PdfPTable(3);
            tfinf3.WidthPercentage = 100;
            tfinf3.TotalWidth = page.Width - 20;
            //tfinf3.LockedWidth = true;
            tfinf3.HorizontalAlignment = 1;
            float[] widths3 = new float[] { .1f, .2f, .1f };
            tfinf3.SetWidths(widths3);

            PdfPTable tfinf4 = new PdfPTable(1);
            tfinf4.WidthPercentage = 100;
            tfinf4.TotalWidth = page.Width - 330;
            //tfinf3.LockedWidth = true;
            tfinf4.HorizontalAlignment = 1;
            float[] widths4 = new float[] { .2f };
            tfinf4.SetWidths(widths4);
            tfinf4.SpacingAfter = 20f;


            PdfPTable tfinf6 = new PdfPTable(2);
            tfinf6.WidthPercentage = 100;
            tfinf6.TotalWidth = page.Width - 90;
            tfinf6.HorizontalAlignment = 0;
            float[] widths6 = new float[] { .3f, .3f };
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


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.HorizontalAlignment = 2;
            float[] widths8 = new float[] { .4f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfinf9 = new PdfPTable(2);
            tfinf9.WidthPercentage = 100;
            tfinf9.TotalWidth = page.Width - 90;
            tfinf9.HorizontalAlignment = 2;
            float[] widths9 = new float[] { .3f, .3f };
            tfinf9.SetWidths(widths9);
            tfinf9.SpacingAfter = 20f;

            PdfPTable tfirm = new PdfPTable(2);
            tfirm.WidthPercentage = 100;
            tfirm.TotalWidth = page.Width - 100;
            tfirm.HorizontalAlignment = 1;
            //tfirm.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            float[] widthtfirm = new float[] { .7f, .7f };
            tfirm.SetWidths(widthtfirm);
            tfirm.SpacingAfter = 20f;


            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select  email, mcli_numero_id, codigo_usuario from socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select  email, mcli_numero_id, codigo_usuario from v_datos_socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                lblCedulaSocio.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                lblemailSocio.Text = dt1.Tables[0].Rows[0]["EMAIL"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string sFechaActual = System.DateTime.Now.ToString();

            PdfPCell celd = new PdfPCell(new Phrase("CONTRATO PARA UTILIZACIÓN DEL SERVICIO DE CONSULTAS, TRANSFERENCIAS Y SUS PLATAFORMAS VIRTUALES ( APP Y PAGINA WEB www.crea.fin.ec )\n", letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tsolIng.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Intervienen en la celebración del presente contrato por una parte la Cooperativa de Ahorro y Crédito CREA Ltda., "
            + "quien en adelante se la podrá denominar CREA; representada por el funcionario que suscribe este contrato en representación el Eco. "
            + "Eco. Patricia Pillacela C. Gerente General y Representante Legal de Cooperativa CREA; y por otra parte el (la) Sr.(a) " + txtNombreSocio.Text + " con C.I. " + lblCedulaSocio.Text + " "
            + "a quien en adelante se le podrá denominar el Socio (a), de forma conjunta se les denominará como las partes "
            + "mismas que suscriben el presente contrato al tenor de las siguientes cláusulas:\n\n", letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1.Colspan = 3;
            tsolIng.AddCell(celd1);

            PdfPCell celd3 = new PdfPCell(new Phrase("CLAUSULA PRIMERA: ANTECEDENTES.- ", letraTabla));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("-CREA, con el propósito de ofrecer sus servicios en plataformas virtuales que faciliten las transacciones de los socios, "
            + "ha implementado transacciones electrónicas, así como servicios adicionales mismos que contribuyen a la "
            + "mejora continua de CREA, para esto se ha utilizando diferentes canales tecnológicos de comunicación. "
            + "Los socios de CREA podrán acceder a las plataformas virtuales a través del internet y los movimientos realizados "
            + "afectarán únicamente en las cuentas en las que el socio actúa como titular o representante.\n\n", letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd4.Colspan = 3;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("CLAUSULA SEGUNDA: OBJETO.- ", letraTabla));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("Con los antecedentes anteriormente expuestos, las partes acuerdan suscribir el presente contrato con el fin de que el (la) socio (a) "
            + " pueda acceder a las plataformas virtuales y utilizar todos los servicios que se desprenden de la misma.\n\n"

            + "De la misma manera el socio realizará consultas y manipulará los servicios que presta CREA por medio de las plataformas virtuales "
            + "utilizando su clave personal que será de su uso exclusivo, así como de su responsabilidad.\n\n"

            + "Las partes acuerdan, en virtud que CREA; es propietaria del sitio de plataformas virtuales, podrá modificar parcial o totalmente cualquiera de los "
            + "servicios que mantiene en la misma sin mediar aviso alguno al socio (a), para ello CREA puede proceder "
            + "a la eliminación temporal o definitiva de los servicios expuestos en internet.\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd6.Colspan = 3;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("CLAUSULA TERCERA: DECLARACION.- ", letraTabla));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            celd7.Colspan = 3;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("El socio (a) declara que ha sido instruido sobre el manejo de los servicios que se encuentran expuestos en las "
            + "plataformas virtuales. Adicionalmente el (la) socio (a) pone de manifiesto que conoce de todas las seguridades que ofrece CREA al manipular dichas plataformas.\n\n"

            + "CREA declara mantener un sistema óptimo y confiable para brindar al socio seguridad en "
            + "el acceso, información y transaccionalidad de las cuentas que mantenga en la Institución Financiera.\n\n"

            + "El Socio (a) declara que el correo electrónico " + lblemailSocio.Text + " es de su propiedad y manejo exclusivo, facultando a CREA; "
            + "él envió de todas las notificaciones e información que considere apropiada al correo antes indicado.\n\n"

            + "El socio declara que los cambios realizados con el usuario y clave asignados son de su absoluta responsabilidad.\n\n"

            + "El Socio (a), acepta irrevocablemente y declara que todas las instrucciones impartidas a través de medios electrónicos y físicos, "
            + "bajo su identificación y clave proporcionada por CREA, son emitidos por él y de su exclusiva responsabilidad; "
            + "al tenor de lo dispuesto en la Ley de Comercio Electrónico, Firmas Electrónicas y Mensajes de datos en su respectivo reglamento, "
            + "el Código Orgánico Monetario y Financiero, el Código Civil, el Código de Comercio y La Ley de Prevención de Lavado de Activos.\n\n", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd8.Colspan = 3;
            tsolIng.AddCell(celd8);

            PdfPCell celd8a = new PdfPCell(new Phrase("El Socio (a) hace esta declaración, aunque los medios tecnológicos como correo electrónico, claves, "
            + "seguridades, códigos o aceptaciones a través del sistema de CREA bajo su identificación y clave proporcionada por la Cooperativa, "
            + "no guarden relación con la firma autógrafa del Socio (a) o la registrada en CREA.\n\n"

            + "El socio (a) declara que todas las operaciones y transferencias enviadas y recibidas proviene de origen lícito y de ninguna manera serán "
            + "utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o tráfico ilícito de sustancias "
            + "estupefacientes psicotrópicas o delitos tipificados en la Ley para reprimir el Lavado de Activos.\n\n"

            + "El socio (a) acepta, que las instrucciones impartidas por CREA, utilizando los medios mencionados en el párrafo anterior, "
            + "conllevan implícitamente, su voluntad y en consecuencia son válidas, íntegras, correctas, e irrevocables, de tal forma, que el Socio (a) autoriza "
            + "a CREA para que proceda según dichas instrucciones, sin que sea necesario por parte de CREA, confirmación o requisito adicional alguno."

            + "En el caso de pérdida o extravío de la clave del usuario, el socio (a) está obligado en salvaguarda de sus intereses a cambiar la clave "
            + "inmediatamente en el sistema, pero será responsable de las transacciones efectuadas hasta 48 horas posteriores a que CREA "
            + "haya tenido una comunicación escrita sobre el particular.\n\n", letravalor));
            celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd8a.Colspan = 3;
            tsolIng.AddCell(celd8a);

            PdfPCell celd9 = new PdfPCell(new Phrase("CLAUSULA CUARTA: PROPIEDAD.-", letraTabla));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            celd9.Colspan = 3;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("Se deja expresa constancia de que los servicios brindados por CREA, es de uso exclusivo de la Cooperativa "
            + "de Ahorro y Crédito  CREA y que la entrega al socio (a) se efectúa con la sola intención de prestar servicios "
            + "adicionales, teniendo CREA, la facultad de impedir la utilización del mismo cuando lo estime conveniente.\n\n", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd10.Colspan = 3;
            tsolIng.AddCell(celd10);


            PdfPCell celd9a = new PdfPCell(new Phrase("CLAUSULA QUINTA: REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.-", letraTabla));
            celd9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd9a.Colspan = 3;
            tsolIng.AddCell(celd9a);

            PdfPCell celd10a = new PdfPCell(new Phrase("Si bien el servicio de Consultas y Transferencias CREA;  se extenderá las 24 horas del día, "
            + "los siete días de la semana, los registros de las transacciones y consultas serán determinados por CREA, "
            + "de la forma que operen sus procesos al momento del registro y contabilización, para determinar la hora de apertura y cierres de sus procesos.\n\n", letravalor));
            celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd10a.Colspan = 3;
            tsolIng.AddCell(celd10a);

            PdfPCell celd11 = new PdfPCell(new Phrase("CLAUSULA SEXTA: AUTORIZACIÓN:", letraTabla));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            celd11.Colspan = 3;
            tsolIng.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase("El socio (a) declara que las cuentas detalladas a continuación son de su uso y acepta que fue su persona "
            + "quien solicito dichos servicios y cupos por lo que autoriza expresamente realizar las siguiente (s) acción (es) de la cuenta (s) que se detallan:\n\n\n\n", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd12.Colspan = 3;
            tsolIng.AddCell(celd12);

            Doc.Add(tsolIng);

            PdfPCell celd1Det = new PdfPCell(new Phrase("Descripcion", letravalor));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tsolIng2.AddCell(celd1Det);

            PdfPCell celd2Det = new PdfPCell(new Phrase("Fecha Inicio", letravalor));
            celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tsolIng2.AddCell(celd2Det);

            PdfPCell celd3Det = new PdfPCell(new Phrase("Fecha Fin", letravalor));
            celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tsolIng2.AddCell(celd3Det);

            PdfPCell celd4Det = new PdfPCell(new Phrase("Cupo Max.", letravalor));
            celd4Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tsolIng2.AddCell(celd4Det);

            PdfPCell celd5aDet = new PdfPCell(new Phrase("Nro.Cta.", letravalor));
            celd5aDet.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd5aDet.HorizontalAlignment = Element.ALIGN_CENTER;
            tsolIng2.AddCell(celd5aDet);

            Doc.Add(tsolIng2);

            //for (int i = 0; i < grdServiciosContratados.Rows.Count; i++)
            //{
            //    if (Convert.ToDecimal(((Label)grdServiciosContratados.Rows[i].FindControl("lblCupoMaximoGRD")).Text) > 0)
            //    {
            //        PdfPCell celd5Det = new PdfPCell(new Phrase(((Label)grdServiciosContratados.Rows[i].FindControl("lblDescripcionGRD")).Text, letravalor));
            //        celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd5Det.HorizontalAlignment = Element.ALIGN_LEFT;
            //        tsolIng3.AddCell(celd5Det);

            //        PdfPCell celd6Det = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdServiciosContratados.Rows[i].FindControl("lblFechaIniGRD")).Text).ToShortDateString(), letravalor));
            //        celd6Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd6Det.HorizontalAlignment = Element.ALIGN_LEFT;
            //        tsolIng3.AddCell(celd6Det);

            //        PdfPCell celd7Det = new PdfPCell(new Phrase(Convert.ToDateTime(((Label)grdServiciosContratados.Rows[i].FindControl("lblFechaFinGRD")).Text).ToShortDateString(), letravalor));
            //        celd7Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd7Det.HorizontalAlignment = Element.ALIGN_LEFT;
            //        tsolIng3.AddCell(celd7Det);

            //        PdfPCell celd8Det = new PdfPCell(new Phrase(Convert.ToDecimal(((Label)grdServiciosContratados.Rows[i].FindControl("lblCupoMaximoGRD")).Text).ToString("###,##0.00"), letravalor));
            //        celd8Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd8Det.HorizontalAlignment = Element.ALIGN_RIGHT;
            //        tsolIng3.AddCell(celd8Det);
            //        DataSet dtcuentas;
            //        dtcuentas = ((new clsInformacion(objGen)).CargarDatosSql("select nvl(cuen_numero_cuenta,0) cuen_numero_cuenta from SOCIOS_DET_SERV_CONTRATADOS where codigo_Socio=" + ((Label)grdServiciosContratados.Rows[i].FindControl("lblCodigoGRD")).Text + " and codigo_servicio =  " + ((Label)grdServiciosContratados.Rows[i].FindControl("lblCodServicioGRD")).Text, out sError));

            //        string snumcuenta = "";
            //        for (int h = 0; h < dtcuentas.Tables[0].Rows.Count; h++)
            //        {
            //            snumcuenta =  dtcuentas.Tables[0].Rows[h]["cuen_numero_cuenta"].ToString() + snumcuenta ;
            //        }
            //         PdfPCell celd9Det = new PdfPCell(new Phrase((snumcuenta), letravalor));
            //        celd9Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd9Det.HorizontalAlignment = Element.ALIGN_RIGHT;
            //        tsolIng3.AddCell(celd9Det);
            //    }
            //}

            //Doc.Add(tsolIng3);

            DataSet dtdetalleservicios;
            //dtdetalleservicios = ((new clsInformacion(objGen)).CargarDatosSql("select sc.codigo_socio, "+
            //                                                                    " (SELECT CASE WHEN CODIGO_IDENTIFICACION = 'C' THEN MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES ELSE  MCLI_RAZON_SOCIAL END FROM SOCIOS WHERE CODIGO_SOCIO = SC.CODIGO_SOCIO) NOMBRES_SOCIO,  "+
            //                                                                    " sc.codigo_servicio, TRIM(cs.descripcion)descripcion, fechaini, fechafin, ds.cupo_maximo,  estado, sc.codigo_usuario usuario_asigna, codigo_sucursal sucursal_asigna, "+
            //                                                                    " nvl(ds.cuen_numero_cuenta, 0)cuen_numero_cuenta from socios_servicios_contratados sc, CONF_SERVICIOS_EXTERNOS cs, SOCIOS_DET_SERV_CONTRATADOS DS , capta_cuentas_socios ccs   where sc.codigo_socio=" + txtCodigoSocio.Text  +
            //                                                                    " and ds.codigo_socio = sc.codigo_socio    and ds.codigo_socio = ccs.codigo_socio " +
            //                                                                    " and ds.cuen_numero_cuenta= ccs.cuen_numero_cuenta   and ccs.codigo_estado in (1,3) "+
            //                                                                    " and sc.codigo_servicio = cs.codigo_servicio  and sc.codigo_servicio = ds.codigo_servicio and sc.estado = 'A'  and ds.cupo_maximo > 0  and trunc(fechafin) >= trunc(sysdate) order by sc.codigo_servicio ", out sError));
            dtdetalleservicios = ((new clsInformacion(objGen)).CargarDatosSql("select sc.codigo_socio, " +
                                                                                " ( select nombres_socio from v_datos_socios where codigo_socio = sc.codigo_socio ) as nombres_socio, " +
                                                                                " sc.codigo_servicio, TRIM(cs.descripcion)descripcion, fechaini, fechafin, ds.cupo_maximo,  estado, sc.codigo_usuario usuario_asigna, sc.codigo_sucursal sucursal_asigna, " +
                                                                                " nvl(ds.cuen_numero_cuenta, 0)cuen_numero_cuenta from socios_servicios_contratados sc, CONF_SERVICIOS_EXTERNOS cs, SOCIOS_DET_SERV_CONTRATADOS DS , capta_cuentas_socios ccs   where sc.codigo_socio=" + txtCodigoSocio.Text +
                                                                                " and ds.codigo_socio = sc.codigo_socio    and ds.codigo_socio = ccs.codigo_socio " +
                                                                                " and ds.cuen_numero_cuenta= ccs.cuen_numero_cuenta   and ccs.codigo_estado in (1,3) " +
                                                                                " and sc.codigo_servicio = cs.codigo_servicio  and sc.codigo_servicio = ds.codigo_servicio and sc.estado = 'A'  and ds.cupo_maximo > 0  and trunc(fechafin) >= trunc(sysdate) order by sc.codigo_servicio ", out sError));

            if (sError.Length > 0)
            {
                OKMessageBox1.ShowMessage("Error al obtener detalle de servicios del socio " + txtCodigoSocio.Text);
                return;
            }
            string sPVError, sErrorIns;

            for (int i = 0; i < dtdetalleservicios.Tables[0].Rows.Count; i++)
            {
                PdfPCell celd5Det = new PdfPCell(new Phrase(dtdetalleservicios.Tables[0].Rows[i]["descripcion"].ToString(), letravalor));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng3.AddCell(celd5Det);

                PdfPCell celd6Det = new PdfPCell(new Phrase(Convert.ToDateTime(dtdetalleservicios.Tables[0].Rows[i]["fechaini"].ToString()).ToShortDateString(), letravalor));
                celd6Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng3.AddCell(celd6Det);

                PdfPCell celd7Det = new PdfPCell(new Phrase(Convert.ToDateTime(dtdetalleservicios.Tables[0].Rows[i]["fechafin"].ToString()).ToShortDateString(), letravalor));
                celd7Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tsolIng3.AddCell(celd7Det);

                PdfPCell celd8Det = new PdfPCell(new Phrase(Convert.ToDecimal(dtdetalleservicios.Tables[0].Rows[i]["cupo_maximo"].ToString()).ToString("###,##0.00"), letravalor));
                celd8Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng3.AddCell(celd8Det);

                PdfPCell celd9Det = new PdfPCell(new Phrase(dtdetalleservicios.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString(), letravalor));
                celd9Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd9Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tsolIng3.AddCell(celd9Det);

                (new clsInformacion((objGeneral)Session["servidor"])).insertImpServContratado(dtdetalleservicios.Tables[0].Rows[i]["codigo_servicio"].ToString(),
                                                                                            dtdetalleservicios.Tables[0].Rows[i]["codigo_socio"].ToString(),
                                                                                            "1", objUse.SCodigoUser, objUse.SCodSuc,
                                                                                            dtJefeAge.Tables[0].Rows[0]["codigo_usuario"].ToString(), dtJefeAge.Tables[0].Rows[0]["codigo_rol"].ToString(),
                                                                                            out sPVError, out sErrorIns);
            }

            Doc.Add(tsolIng3);

            PdfPCell celd13 = new PdfPCell(new Phrase("CLAUSULA SÉPTIMA: PLAZO.-", letraTabla));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            celd13.Colspan = 3;
            tsolIng4.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("Las partes que intervienen acuerdan que el presente contrato entrará en vigencia a partir de la fecha de suscripción. "
            + "El plazo de duración del mismo es indefinido; sin embargo, el socio (a) podrá dar por terminado unilateralmente el contrato, "
            + "bastando para tal efecto la sola notificación a CREA, por parte del Socio (a); por lo menos con treinta (30) días de anticipación.\n\n", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd14.Colspan = 3;
            tsolIng4.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("CLAUSULA OCTAVA: TARIFA.- ", letraTabla));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_LEFT;
            celd15.Colspan = 3;
            tsolIng4.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("En virtud que el servicio que brindará CREA; es optativo y será utilizado por el Socio(a), "
            + "CREA cobrará al socio(a) las tarifas que sean publicadas en los canales que se definan.\n\n", letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd16.Colspan = 3;
            tsolIng4.AddCell(celd16);


            PdfPCell celd17 = new PdfPCell(new Phrase("CLAUSULA NOVENA. -RESPONSABILIDAD.- ", letraTabla));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_LEFT;
            celd17.Colspan = 3;
            tsolIng4.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase("El Socio (a) es responsable de todas las transacciones o consultas que realice "
            + "mediante la utilización del servicio de Consultas y Transferencias CREA, con su usuario y claves, así como también por "
            + "los efectos que puedan ocasionar el uso de dichas claves, por parte de otra u otras personas y asume la obligación de custodiar "
            + "y mantener en absoluta reserva, con suma diligencia siendo responsable por todas las especies de culpa.\n\n"

            + "La Cooperativa de Ahorro y Crédito CREA Ltda.; no asume responsabilidad alguna cuando el socio (a) no pueda efectuar sus transacciones, "
            + "registros o consultas por desperfectos ocasionales o recurrentes de los equipos o por suspensión parcial o total del servicio.\n\n"

            + "El Socio (a); acepta que será el único responsable por daños o perjuicios que ocasioné la utilización inapropiada del servicio. "
            + "En caso de realizar acciones dolosas que perjudiquen el correcto funcionamiento del sistema, CREA podrá iniciar acciones legales que considere conveniente.\n\n", letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd18.Colspan = 3;
            tsolIng4.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase("CLAUSULA DECIMA: DOMICILIO, JURISDICCION Y COMPETENCIA.- ", letraTabla));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_LEFT;
            celd19.Colspan = 3;
            tsolIng4.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("Las partes renuncian fuero y domicilio y declaran que todas las desavenencias que se deriven de "
            + "este contrato, sea en su interpretación o ejecución serán resueltas por los Jueces Competentes de "
            + "la ciudad de Cuenca y opcionalmente las partes de manera voluntaria y jamás obligatoria podrán optar por "
            + "el centro de Arbitraje y Mediación de la cámara de producción del Azuay o ante la autoridad de arbitraje y mediación competente.\n\n\n"

            + "Para constancia de lo aquí estipulado firman las partes, en la ciudad de Cuenca, " + sFechaActual + "\n\n\n\n\n", letravalor));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd20.Colspan = 3;
            tsolIng4.AddCell(celd20);

            Doc.Add(tsolIng4);

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                    + "from sifv_usuarios_sistema us, act_cargos ac "
                    + "where us.codigo_usuario=" + dt1.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }


            PdfPCell celd27 = new PdfPCell(new Phrase("\n\nF.-_______________________________________\n\n"
            + txtNombreSocio.Text + "\n\n"
            + "SOCIO(A) / REPRESENTANTE\n\n"
            + "C.C.- " + lblCedulaSocio.Text + "\n\n\n", letraTabla));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd27);

            PdfPCell celd27a = new PdfPCell(new Phrase("\n\nF.-_______________________________________\n\n"
            + "Nombre   :  " + dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n"
            + "Cargo      :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n\n", letraTabla));
            celd27a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd27a);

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
            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados. " + ex, "Atención");
        }

    }

    private void UsuarioBloqueo(out string sBloqueo, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        sBloqueo = "";
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from SOCIOS_CLAVES_WEB where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    sBloqueo = ds.Tables[0].Rows[0]["ESTADO"].ToString();
                else
                    sBloqueo = "U";
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICAR BLOQUEO";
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

            sEtiqueta = "Exception : VERIFICAR BLOQUEO";
            sMensajeError = "Ha ocurrido un error al momento de verificar los datos." + "<br>" +
                            "Mensaje de Error: " + ex + sError + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnDesactivarUsuario_Click(object sender, EventArgs e)
    {
        try
        {
            string sError, sBloqueo, sMensajeError, sEtiqueta;

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            UsuarioBloqueo(out sBloqueo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sBloqueo == "B")
                {
                    if (sBloqueo == ddlBloqueo.SelectedValue)
                    {
                        OKMessageBox1.ShowMessage("Usuario ya se encuentra bloqueado");
                        return;
                    }
                }

                if (sBloqueo == "N")
                {
                    if (sBloqueo == ddlBloqueo.SelectedValue)
                    {
                        OKMessageBox1.ShowMessage("Usuario ya se encuentra activo");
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

            if (txtObservacionesActCta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
                return;
            }



            if ((new clsMantenimiento((objGeneral)Session["servidor"])).DesactivarUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text, ddlBloqueo.SelectedValue, txtObservacionesActCta.Text, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        if (ddlBloqueo.SelectedValue == "B")
                            OKMessageBox1.ShowMessage("El socio se ha bloqueado exitosamente.");
                        else
                            OKMessageBox1.ShowMessage("El socio se habilitó exitosamente.");

                        divBloqueDebloqueo.Attributes.Add("style", "background-color:#FFFFFF");

                        UsuarioBloqueo(out sBloqueo, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            if (sBloqueo == "B")
                            {
                                lblEstadoUsuario.Text = "Usuario Bloqueado";
                                divBloqueDebloqueo.Attributes.Add("style", "background-color:#f16d6d");
                            }

                            if (sBloqueo == "N")
                            {
                                lblEstadoUsuario.Text = "Usuario Activado";
                                divBloqueDebloqueo.Attributes.Add("style", "background-color:#aff16d");
                            }

                            if (sBloqueo == "U")
                            {
                                lblEstadoUsuario.Text = "Usuario no Registrado";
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
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BLOQUEAR USUARIOS", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BLOQUEAR USUARIOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BLOQUEAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BLOQUEAR USUARIOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BLOQUEAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BLOQUEAR USUARIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BLOQUEAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BLOQUEAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void getInfoSocio(object sender, EventArgs e)
    {
        #region Se verifica el tipo de Persona para consultar Scoring Crediticio
        try
        {
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            string sqlPersonas = @"SELECT
                                            p.codigo_tipo_persona,
                                            p.numero_identificacion,
                                            coopcrea.f_nombre_socio (p.codigo_persona) as socio
                                        FROM
                                                 vimacoop.pers_personas p
                                            LEFT JOIN vimacoop.pers_personas_naturales    pn ON pn.codigo_persona = p.codigo_persona
                                            LEFT JOIN vimacoop.pers_personas_no_naturales pj ON pj.codigo_persona = p.codigo_persona
                                        WHERE
                                            p.codigo_persona = :codigo_socio";

            OracleParameter[] parameters = new OracleParameter[]
            {
                    new OracleParameter(":codigo_socio", OracleDbType.Decimal) { Value = txtCodigoSocio.Text }
            };

            sError = "";
            DataSet dtPersona = procCommons.CargarDatosSql(sqlPersonas, parameters, out sError);

            if (sError.Length == 0)
            {
                txtIdSocio.Text = dtPersona.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Información Socio");
                return;
            }
        }
        catch (Exception ex)
        {
            log.Error(String.Format("EXCEPTION VERIFICAR TIPO PERSONA: {0}", ex.ToString()));
            OKMessageBox1.ShowMessage("Ha ocurrido un al verificar el tipo de persona", "Credito");
            return;
        }
        #endregion
    }
}
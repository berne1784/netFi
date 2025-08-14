using CapaDatosObjetos;
using CapaDeDatosLavadoActivos;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LavadoActivos_LARestriccionAcredSocios : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_RESTRIC_ACRED_SOCIOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFechaActa.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void datosSocio(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;
        etiqueta = "";
        mensajeError = "";

        try
        {
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            DataSet ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).datosSocioRestricAcred(txtCodigoSocio.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
                    txtIdentificacion.Text = ds.Tables[0].Rows[0]["numero_identificacion"].ToString();
                    txtAgenciaApertura.Text = ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: DATOS SOCIO";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: DATOS SOCIO";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: DATOS SOCIO";
            mensajeError = "" + ex;
        }
    }

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        datosSocio(out mensajeError, out etiqueta);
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
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("LARestriccionAcredSocios.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string outPutCodigoRestricAcred, sPV_Error, sError, mensajeError;

        try
        {
            if (txtCodigoSocio.Text.Length == 0 || txtNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la información del socio.");
                return;
            }

            if (txtActaNumero.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el numero de acta.");
                return;
            }

            if (txtFechaActa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la fecha del acta.");
                return;
            }

            (new clsValidacion()).ValidaFecha("1", txtFechaActa.Text, "", out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA ACTA");
                return;
            }

            if (txtResolucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la resolución.");
                return;
            }

            if (txtResolucion.Text.Length < 30)
            {
                OKMessageBox1.ShowMessage("El mínino de caracteres permitdo para la resolición es de 30.");
                return;
            }

            string patron = "^(?!.*\\s{2,}).*$";

            if (!Regex.IsMatch(txtResolucion.Text, patron))
            {
                OKMessageBox1.ShowMessage("No puede colocar espacios seguidos en la descripción de la resolución.");
                return;
            }

            string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
            string palabra = txtResolucion.Text;

            bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
            if (hayCoincidencias)
            {
                OKMessageBox1.ShowMessage("No puede colocar caracteres especiales en la resolución. ");
                return;
            }

            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).guardarSociosRestricAcred("GRABAR", txtCodigoSocio.Text, txtActaNumero.Text,
                                                                        txtFechaActa.Text, txtResolucion.Text, txtMonto.Text, ddlCupo.SelectedValue, "N",
                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodRestriccion.Text.Length == 0 ? "-1" : lblCodRestriccion.Text, 
                                                                        out outPutCodigoRestricAcred, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodRestriccion.Text = outPutCodigoRestricAcred;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                    return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError;

        try
        {
            (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA: FECHAS BUSQUEDA");
                return;
            }

            DataSet ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).busquedaSociosRestric("FE", "", "-1", TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSocioRestricciones.DataSource = ds.Tables[0];
                    grdSocioRestricciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BUSCAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BUSCAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: BUSCAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BUSCAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: BUSCAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSocioRestricciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdSocioRestricciones.Rows.Count; i++)
                    grdSocioRestricciones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSocioRestricciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodRestriccion.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblCodigoRestricGRD")).Text;
                txtCodigoSocio.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblCodigoPersonaGRD")).Text;
                txtNombreSocio.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblNombrePersonaGRD")).Text;
                txtIdentificacion.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblIdentificacionGRD")).Text;
                txtAgenciaApertura.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblSucursalGRD")).Text;
                txtActaNumero.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblActaNumeroGRD")).Text;
                txtFechaActa.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblFechaActaGRD")).Text;
                txtResolucion.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblResolucionGRD")).Text;
                txtMonto.Text = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblMontoGRD")).Text;
                ddlCupo.SelectedValue = ((Label)grdSocioRestricciones.Rows[rowNum].FindControl("lblTipoCupoGRD")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR");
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
}
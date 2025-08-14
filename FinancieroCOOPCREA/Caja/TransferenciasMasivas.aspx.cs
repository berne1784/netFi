using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosCaja;
using CapaDeValidacion;
using System.IO;
using SmartXLS;

public partial class Caja_TransferenciasMasivas : System.Web.UI.Page
{
    string sPV_Error, sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtNumeroCuentaOrigen.Enabled = false;

            lblNumeroRegistroCab.Text = "0";
            lblNumeroRegistroDet.Text = "0";

            lblCodigoSocio.Text = "10242";

            ProductosSocio(lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            DatosCabecera(lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    private void ProductosSocio(string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsTransferenciasMasivas((objGeneral)Session["servidor"])).CargarNumCuenta(sCodigoSocio,"T", out sError);
            if (sError.Length == 0)
            {
                ddlProductos.DataValueField = "CUEN_NUMERO_CUENTA";
                ddlProductos.DataTextField = "DESCRIPCION";
                ddlProductos.DataSource = ds.Tables[0];
                ddlProductos.DataBind();
                ddlProductos_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : CUENTAS SOCIO";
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

            sEtiqueta = "Exception : CUENTAS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar las cuentas del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ConfiguracionTransacciones(string sCodigoProductoOrigen, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sCodigoTransaccion = "", sCodigoConcepto = "";
        try
        {
            DataSet ds = (new clsTransferenciasMasivas((objGeneral)Session["servidor"])).ParametrosTransferMasivas(sCodigoProductoOrigen,
                                                                                         out sCodigoTransaccion,out sCodigoConcepto,out sError);
            if (sError.Length == 0)
            {
                lblCodigoTransaccion.Text = sCodigoTransaccion;
                lblCodigoConcepto.Text = sCodigoConcepto;
            }
            else
            {
                sEtiqueta = "ERROR : CONFIGURACIÓN TRANSACCIONES";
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

            sEtiqueta = "Exception : CONFIGURACIÓN TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la configuración de las transacciones." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void DatosCabecera(string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
           DataSet ds = (new clsTransferenciasMasivas((objGeneral)Session["servidor"])).DatosCabeceraTranMasiva(sCodigoSocio,out sError);
            if (sError.Length == 0)
            {
                grdCabecera.DataSource = ds.Tables[0];
                grdCabecera.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CABECERA";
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

            sEtiqueta = "Exception : DATOS CABECERA";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los datos de la cabecera." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void DatosDetalle(string sNumeroCarga, string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsTransferenciasMasivas((objGeneral)Session["servidor"])).DatosDetalleTranMasiva(sNumeroCarga,sCodigoSocio, out sError);
            if (sError.Length == 0)
            {
                grdDetalle.DataSource = ds.Tables[0];
                grdDetalle.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CABECERA";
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

            sEtiqueta = "Exception : DATOS DETALLE";
            sMensajeError = "Ha ocurrido un error al momento de recuperar el Detalle." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            if (lblNumeroCarga.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar la carga debido a que no exite el número...");
                return;
            }

            if (lblCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar la carga debido a que no existe el código del socio...");
                return;
            }

            if ((new clsTransferenciasMasivas((objGeneral)Session["servidor"])).EliminarCabDetTranMasivas(lblNumeroCarga.Text, lblCodigoSocio.Text,
                                                                                                          out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La carga se ha eliminado Exitosamente...");

                    DatosCabecera(lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    DatosDetalle(lblNumeroCarga.Text, lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    lblNumeroCarga.Text = null;
                    lblNumeroRegistroCab.Text = "0";
                    lblNumeroRegistroDet.Text = "0";
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ELIMINAR CARGA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : ELIMINAR CARGA");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de Eliminar la carga" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : ELIMINAR CARGA");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        lblNumeroCarga.Text = null;
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if ((new clsTransferenciasMasivas((objGeneral)Session["servidor"])).EliminarRegistro(lblNumeroCargaDet.Text,lblCodigoSocioOrigenDet.Text,
                                                                                txtNumeroCuentaOrigen.Text,lblCodigoSocioDestinoDet.Text,
                                                                                lblCuenNroCtaDestinoDet.Text,((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El registro se ha eliminado exitosamente...");
                    DatosDetalle(lblNumeroCargaDet.Text, lblCodigoSocioOrigenDet.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ELIMINAR REGISTRO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : ELIMINAR REGISTRO");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de Eliminar el registro" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : ELIMINAR REGISTRO");
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            if (Convert.ToDecimal(lblTotalCarga.Text) > Convert.ToDecimal(lblSaldoDisponible.Text))
            {
                OKMessageBox1.ShowMessage("No se puede realizar transfenrecia debido a que el total de la carga suepera el valor del saldo disponible.");
                return;
            }


            if (lblNumeroCarga.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la carga que desea realizar las transferencias...");
                return;
            }

            if ((new clsTransferenciasMasivas((objGeneral)Session["servidor"])).GeneraTransferenciasmasivas(lblNumeroCarga.Text, lblCodigoSocio.Text,
                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Transferencias se ha realizado exitosamente...");

                    DatosCabecera(lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    DatosDetalle(lblNumeroCarga.Text, lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    ProductosSocio(lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    ddlProductos.SelectedValue = lblCuentaOrigenAUX.Text;
                    txtNumeroCuentaOrigen.Text = lblCuentaOrigenAUX.Text;

                    string[] IDTransaIP = new string[3];

                    char[] delimiterChars = { ':' };
                    string[] words = ddlProductos.SelectedItem.Text.Split(delimiterChars);

                    lblCodigoProductoOrigen.Text = words[0];
                    lblSaldoDisponible.Text = words[2];
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GENERAR TRANSFERENCIAS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR TRANSFERENCIA");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de generar la transferencia..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : GENERAR TRANSFERENCIA");
        }
    }

    protected void ddlProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtNumeroCuentaOrigen.Text = ddlProductos.SelectedValue;
        lblCuentaOrigenAUX.Text = ddlProductos.SelectedValue;

        string[] IDTransaIP = new string[3];

        char[] delimiterChars = { ':' };
        string[] words = ddlProductos.SelectedItem.Text.Split(delimiterChars);

        lblCodigoProductoOrigen.Text = words[0];
        lblSaldoDisponible.Text = words[2];

        ConfiguracionTransacciones(lblCodigoProductoOrigen.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TransferenciasMasivas.aspx");
    }

    protected void btnCargarArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            string sNumeroCarga;
            decimal sSumaCarga = 0;
            string sMensajeError, sEtiqueta;
            DataTable dt = null;
            clsValidacion CargaArchivo = new clsValidacion();
            CargaArchivo.CargarArchivo(FileUploadArchivo, "xlsx", Server.MapPath("~/xlsx"), out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            if (lblCodigoTransaccion.Text.Length == 0 || lblCodigoConcepto.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar la carga debido a que no existe configurado las transacciones...");
                return;
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["C3"].ToString().Length != 0)
                    sSumaCarga += Convert.ToDecimal(dt.Rows[i]["C3"].ToString());
            }

            lblTotalCarga.Text = sSumaCarga.ToString();

            if ((new clsTransferenciasMasivas((objGeneral)Session["servidor"])).GuardarCabDetTranMasivas(dt, lblCodigoSocio.Text, lblCodigoProductoOrigen.Text,
                                                                                txtNumeroCuentaOrigen.Text,lblTotalCarga.Text,"P","T",lblCodigoTransaccion.Text,lblCodigoConcepto.Text,
                                                                                out sNumeroCarga,out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroCarga.Text = sNumeroCarga;
                    OKMessageBox1.ShowMessage("La Información se guardo exitosamente...");

                    DatosCabecera(lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    DatosDetalle(sNumeroCarga, lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    lblNumeroRegistroCab.Text = "0";
                    lblNumeroRegistroDet.Text = "0";
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GUARDRA CARGA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CARGA");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar el archivo" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : GUARDAR CARGA");
        }
    }

    protected void grdCabecera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar_carga")
        {
            string sMensajeError, sEtiqueta;
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCabecera.Rows[int.Parse(lblNumeroRegistroCab.Text)].BackColor = System.Drawing.Color.White;
                grdCabecera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegistroCab.Text = rowNum.ToString();

                lblNumeroCarga.Text = ((Label)grdCabecera.Rows[rowNum].FindControl("lblNumeroCargaGRDCAB")).Text;
                lblTotalCarga.Text = ((Label)grdCabecera.Rows[rowNum].FindControl("lblTotalCargaGRDCAB")).Text;
                lblCuentaOrigenAUX.Text = ((Label)grdCabecera.Rows[rowNum].FindControl("lblCuentaOrigenGRDCAB")).Text;

                DatosDetalle(((Label)grdCabecera.Rows[rowNum].FindControl("lblNumeroCargaGRDCAB")).Text,lblCodigoSocio.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar la carga para la elimiación." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName, "Exception : ELIMINAR CARGA");
            }
        }


        if (e.CommandName == "eliminar_carga")
        {
            lblNumeroCarga.Text = null;
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCabecera.Rows[int.Parse(lblNumeroRegistroCab.Text)].BackColor = System.Drawing.Color.White;
                grdCabecera.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumeroRegistroCab.Text = rowNum.ToString();

                lblNumeroCarga.Text = ((Label)grdCabecera.Rows[rowNum].FindControl("lblNumeroCargaGRDCAB")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de Elimiar la Carga?");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar la carga para la elimiación." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName, "Exception : ELIMINAR CARGA");
            }
        }
    }

    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar_carga_det")
        {
            lblNumeroCarga.Text = null;
            try
            {
                lblNumeroCargaDet.Text = null;
                lblCodigoSocioOrigenDet.Text = null;
                lblNumeroCuentaOrigenDet.Text = null;
                lblCodigoSocioDestinoDet.Text = null;
                lblCuenNroCtaDestinoDet.Text = null;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDetalle.Rows[int.Parse(lblNumeroRegistroDet.Text)].BackColor = System.Drawing.Color.White;
                grdDetalle.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumeroRegistroDet.Text = rowNum.ToString();

                lblNumeroCargaDet.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblNumeroCargaGRDDET")).Text;
                lblCodigoSocioOrigenDet.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblCodigoSocioOrigenGRDDET")).Text;
                lblNumeroCuentaOrigenDet.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblNumeroCuentaOrigenGRDDET")).Text;
                lblCodigoSocioDestinoDet.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblCodigoSocioDestinoGRDDET")).Text;
                lblCuenNroCtaDestinoDet.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblCuentaNumeroCtaDestinoGRDDET")).Text;

                SINOMessageBox2.ShowMessage("¿Esta seguro de Elimiar el registro?");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar la carga para la elimiación." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName, "Exception : ELIMINAR CARGA");
            }
        }
    }

    protected void btnConfirma_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("¿Esta seguro de realizar la transferencia?");
    }
}
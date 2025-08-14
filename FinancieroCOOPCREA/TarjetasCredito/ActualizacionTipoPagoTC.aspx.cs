using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_ActualizacionTipoPagoTC : System.Web.UI.Page
{
    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_CAMBIO_TIPO_PAGO";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            CargarCredenciales(out sMensajeError, out sEtiqueta);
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

            pnlDatosTipoPago.Visible = false;
        }

    }

    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        consultaInfoTCSocio();
    }

    protected void consultaInfoTCSocio()
    {
        limpiarFormulario();
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ObtenerDatosTipoPagoTCSocio(txtNroSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
                    txtNorIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    lblCodigoTipoPago.Text = ds.Tables[0].Rows[0]["CODIGO_TIPO_PAGO"].ToString();
                    lblCodigoTipoPagoAux.Text = ds.Tables[0].Rows[0]["CODIGO_TIPO_PAGO"].ToString();
                    lblEstadoTarjeta.Text = ds.Tables[0].Rows[0]["ESTADO_cRED"].ToString();

                    if (ds.Tables[0].Rows[0]["CODIGO_TIPO_PAGO"].ToString() == "1")
                        lblTipoPagoTCSocio.Text = "PAGO MÍNIMO";
                    else
                        lblTipoPagoTCSocio.Text = "PAGO TOTAL";

                    grdDatosSocio.DataSource = ds;
                    grdDatosSocio.DataBind();

                    divlblTipoPagoSocio.Attributes.Add("style", "display: flex; background-color:#aff16d; text-align: center; justify-content: center; align-items: center; width:200px; height: 30px;");
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se encontraron resultados para el filtro de búsqueda");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {

    }

    protected void grdListarSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "ConsultaTarjeta")
            {
                grdListaTarjetas.DataSource = null;
                grdListaTarjetas.DataBind();
                for (int i = 0; i < grdListaTarjetas.Rows.Count; i++)
                    grdListaTarjetas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                if (lblEstadoTarjeta.Text.Trim() == "A")
                {
                    OKMessageBox1.ShowMessage("Para actualizar el tipo de pago, la tarjeta tiene que estar entregada");
                    return;
                }

                consultaTarjetaCaptecSocio(((Label)grdDatosSocio.Rows[sNUMROW].FindControl("lblIdSocioGRDSOCIO")).Text);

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaTarjetas_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void consultaTarjetaCaptecSocio(string cedula)
    {
        string Respuestas, sMensajeError, sEtiqueta;
        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetas", "cedula", cedula, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                try
                {
                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage(Respuestas);
                    return;
                }

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_NUMERO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("CUEN_SALDO_DISP"));


                    for (int i = 0; i < words.Length; i++)
                    {
                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_numero_cuenta from tc_tarjetas_activas where id_numero_tarjeta = " + wordsChars[0], out sError));
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            DataSet dsSal = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarDatosSql("select cuen_saldo_disp from capta_cuentas_socios where codigo_socio = " + txtNroSocio.Text + " and cuen_numero_cuenta = " + ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString() + " and codigo_producto = 1", out sError));
                            if (sError.Length == 0)
                            {
                                dw["ID_TARJETA"] = wordsChars[0];
                                dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                                dw["ESTADO_CUENTA"] = wordsChars[2];
                                dw["ESTADO_PLASTICO"] = wordsChars[3];
                                dw["CUEN_NUMERO_CUENTA"] = ds.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                                if (dsSal.Tables[0].Rows.Count > 0)
                                    dw["CUEN_SALDO_DISP"] = dsSal.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
                                else
                                    dw["CUEN_SALDO_DISP"] = 0;

                                dataSDTDATOS.Rows.Add(dw);
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: SALDO SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SALDO SOCIO");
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
                            OKMessageBox1.ShowMessage("La tarjeta: " + wordsChars[0] + " no se encuentra registrado, por favor verifique la información.");
                        }
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();
                    pnlDatosTipoPago.Visible = true;
                }
                else
                {
                    OKMessageBox1.ShowMessage(Respuestas, "Tajetas de Crédito");
                }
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR TARJETAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTAR TARJETAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void limpiarFormulario()
    {
        txtNombreSocio.Text = "";
        txtNorIdentificacion.Text = "";
        grdListaTarjetas.DataSource = null;
        grdListaTarjetas.DataBind();
        pnlDatosTipoPago.Visible = false;
    }


    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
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

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        string tipoPago = lblCodigoTipoPago.Text;
        string modificaTipoPago;

        if (lblCodigoTipoPago.Text.Trim() == lblCodigoTipoPagoAux.Text.Trim())
        {
            OKMessageBox1.ShowMessage("No cambio el Tipo de Pago.");
            return;
        }

        if (lblCodigoTipoPago.Text.Trim() != lblCodigoTipoPagoAux.Text.Trim())
            modificaTipoPago = "1";
        else
            modificaTipoPago = "0";

        bool updateTipoPago = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).updateTipoPagoTCSocio(txtNroSocio.Text, tipoPago, ((objUsario)Session["usuarios"]).SNombreMaquina, "4", modificaTipoPago, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
        if (updateTipoPago)
        {
            OKMessageBox1.ShowMessage("CAMBIO REALIZADO CON ÉXITO");
            consultaInfoTCSocio();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: SALDO SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SALDO SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCambiaTipoPago_Click(object sender, EventArgs e)
    {
        if (lblCodigoTipoPago.Text == "1")
        {
            lblCodigoTipoPago.Text = "2";
            lblTipoPagoTCSocio.Text = "PAGO TOTAL";
        }
        else
        {
            lblCodigoTipoPago.Text = "1";
            lblTipoPagoTCSocio.Text = "PAGO MÍNIMO";
        }

    }
}
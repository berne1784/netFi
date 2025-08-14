using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosTarjetaDebito;
using Oracle.DataAccess.Client;

public partial class RenovacionTarjetaDebito : Page
{
    /// <summary>
    ///  TODO: Bandera para especificar si realiza o no update del estado de la tarjeta de debito al final de ejecutar el proceso
    /// </summary>
    private const bool RealizarUpdateAlFinal = true;

    private const decimal MinimoNecesarioEnCuenta = 1.57m;

    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    private bool SearchPerformed
    {
        get { return ViewState["SearchPerformed"] != null && (bool)ViewState["SearchPerformed"]; }
        set { ViewState["SearchPerformed"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        BotonConfirmaEjecutar.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(OnBotonConfirmaEjecutarSiPressed);
        BotonConfirmaEjecutar.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(OnBotonConfirmaEjecutarNoPressed);

        if (!IsPostBack)
        {
            InitializeFormulario();
            return;
        }

        // Manejar postback de limpiar
        string eventTarget = Request["__EVENTTARGET"];
        string eventArgument = Request["__EVENTARGUMENT"];

        if (eventArgument == "CLEAR")
        {
            LimpiarFormulario();
        }
    }

    private void OnBotonConfirmaEjecutarSiPressed(object sender, EventArgs e)
    {
        var error = "";
        try
        {
            var resultado = (new clsTarjetasDebito((objGeneral)Session["servidor"])).EjecutarPagoRenovacionUnico(((objUsario)Session["usuarios"]).SCodigoUser,
                NumeroCuentaSeleccionado.Text,
                TarjetaFormateadaSeleccionada.Text,
                CedulaSeleccionada.Text,
                ((objUsario)Session["usuarios"]).SNombreMaquina,
                RealizarUpdateAlFinal,
                out error
            );

            if (!resultado || error.Length != 0)
            {
                throw new Exception("<span style='text-align:center;font-size:16px;'>El procedimiento del pago de la tarjeta <b>" + TarjetaFormateadaSeleccionada.Text + "</b> no se pudo ejecutar.<br>Error: " + error + "</span>");
            }

            OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>✓ Proceso completado para la tarjeta <b>" + TarjetaFormateadaSeleccionada.Text + "</b></span>");
            LimpiarFormulario();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(string.IsNullOrEmpty(error) ? ex.Message : error);
            // Log del error para debugging
            Log.Info("Excepcion CobroRenovacionTarjetaDebito.GridViewResultados_RowCommand: " + ex.Message + "\n" + ex.StackTrace);
        }
    }

    private void OnBotonConfirmaEjecutarNoPressed(object sender, EventArgs e)
    {
        OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>No se ejecutó el proceso para la tarjeta <b>" + TarjetaFormateadaSeleccionada.Text + "</b>.</span>");
        ScriptManager.RegisterStartupScript(this, GetType(), "focusBusqueda", "document.getElementById('" + txtInputConsulta.ClientID + "').focus();", true);
    }

    private void InitializeFormulario()
    {
        txtInputConsulta.Text = "";
        gvResultados.DataSource = null;
        gvResultados.DataBind();
        SearchPerformed = false;
        ScriptManager.RegisterStartupScript(this, GetType(), "focusBusqueda", "document.getElementById('" + txtInputConsulta.ClientID + "').focus();", true);
    }

    private void LimpiarFormulario()
    {
        txtInputConsulta.Text = "";
        gvResultados.DataSource = null;
        gvResultados.DataBind();
        SearchPerformed = false;
        ScriptManager.RegisterStartupScript(this, GetType(), "focusBusqueda", "document.getElementById('" + txtInputConsulta.ClientID + "').focus();", true);
    }

    private bool ValidarBusquedaServidor(string busqueda)
    {
        if (string.IsNullOrWhiteSpace(busqueda))
        {
            return false;
        }

        busqueda = busqueda.Trim();

        // Validar que tenga exactamente 10 dígitos
        if (busqueda.Length < 4 || busqueda.Length > 13)
        {
            return false;
        }

        // Validar que solo contenga números
        return busqueda.All(char.IsDigit);
    }

    /// <summary>
    ///  Verificar si la cuenta tiene saldo disponible de al menos 1.57 USD
    /// </summary>
    /// <param name="numeroCuenta"> Número de cuenta a verificar </param>
    /// <returns> true si la cuenta tiene saldo disponible de al menos 1.57 USD, false en caso contrario </returns>
    protected bool TieneSaldoSuficiente(string numeroCuenta)
    {
        var error = "";
        try
        {
            var dtResultados = (new clsTarjetasDebito((objGeneral)Session["servidor"])).ObtenerSaldoDisponible(numeroCuenta, out error);
            if (error.Length != 0) throw new Exception(error);
            if (dtResultados.Tables[0].Rows.Count == 0 || dtResultados.Tables[0].Rows[0]["SALDO_DISPONIBLE"] == null) throw new Exception("Cuenta no encontrada.");
            var saldoDisponible = Convert.ToDecimal(dtResultados.Tables[0].Rows[0]["SALDO_DISPONIBLE"]);
            if (saldoDisponible < MinimoNecesarioEnCuenta) throw new Exception("La cuenta no tiene saldo disponible suficiente.");
            return true;
        }
        catch (Exception ex)
        {
            Log.Info("Excepcion CobroRenovacionTarjetaDebito.TieneSaldoSuficiente: " + ex.Message + "\n" + ex.StackTrace);
            return false;
        }
    }

    protected string GetEmptyDataText()
    {
        return SearchPerformed
            ? "<div class='empty-state'>No se encontraron resultados para la búsqueda realizada.<br/>Verifique que el número de cédula o código de socio sea correcto e intente nuevamente.</div>"
            : "";
    }

    protected void BuscarPorCedulaYCodigoSocio(object sender, EventArgs e)
    {
        try
        {
            var cedula = txtInputConsulta.Text.Trim();

            // Validación del lado servidor
            if (!ValidarBusquedaServidor(cedula))
            {
                OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>La cédula o código de socio debe tener entre 4 y 13 dígitos numéricos.</span>");
                ScriptManager.RegisterStartupScript(this, GetType(), "focusCedula", "document.getElementById('" + txtInputConsulta.ClientID + "').focus();", true);
                return;
            }

            SearchPerformed = true;

            var error = "";
            var dtResultados = (new clsTarjetasDebito((objGeneral)Session["servidor"])).CargarDatosTarjetaConDeuda(cedula, out error);

            if (error.Length == 0)
            {
                if (dtResultados.Tables[0].Rows.Count > 0)
                {
                    gvResultados.DataSource = dtResultados.Tables[0];
                    gvResultados.DataBind();
                    return;
                }

                gvResultados.DataSource = null;
                gvResultados.DataBind();
                OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>No se encontraron registros para <b>" + cedula + "</b>.<br>Verifique que el número de cédula o código de socio ingresado sea correcto.</span>");
                return;
            }

            OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>Error al ejecutar la consulta: " + error + "</span>");
            gvResultados.DataSource = null;
            gvResultados.DataBind();
        }
        catch (Exception ex)
        {
            SearchPerformed = true;
            OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>" + ex.Message + "</span>");
            Log.Info("Excepcion CobroRenovacionTarjetaDebito.BuscarPorCedulaYCodigoSocio: " + ex.Message + "\n" + ex.StackTrace);
            gvResultados.DataSource = null;
            gvResultados.DataBind();
        }
    }

    protected void GridViewResultados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "EjecutarTarjeta") return;

        var argumentos = e.CommandArgument.ToString().Split(',');

        if (argumentos.Length < 3)
        {
            OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>Error: Datos insuficientes para procesar la solicitud.</span>");
            return;
        }

        CedulaSeleccionada.Text = argumentos[0].Trim();
        TarjetaFormateadaSeleccionada.Text = argumentos[1].Trim();
        NumeroCuentaSeleccionado.Text = argumentos[2].Trim();

        // Validar datos antes de procesar
        if (string.IsNullOrEmpty(CedulaSeleccionada.Text) || string.IsNullOrEmpty(TarjetaFormateadaSeleccionada.Text) || string.IsNullOrEmpty(NumeroCuentaSeleccionado.Text))
        {
            OKMessageBox1.ShowMessage("<span style='text-align:center;font-size:16px;'>Error: La cédula, número de tarjeta o número de cuenta no son válidos.</span>");
            return;
        }

        if (!TieneSaldoSuficiente(NumeroCuentaSeleccionado.Text))
        {
            BotonConfirmaEjecutar.ShowMessage(
                @"<span style='text-align:center;font-size:16px;'>La cuenta <b>" + NumeroCuentaSeleccionado.Text + "</b> no tiene saldo mínimo disponible para debitar.<br>Al ejecutar el cobro se generará una notificación de saldo insuficiente y se <b>suspenderá</b> temporalmente.<br>¿Está seguro?<br><span style='font-style:italic;font-size:12px'>(El registro seguirá apareciendo en el listado ya que no se hizo el débito)</span></span>");
            return;
        }

        BotonConfirmaEjecutar.ShowMessage("<span style='text-align:center;font-size:16px;'>¿Está seguro de ejecutar el cobro de la tarjeta <b>" + TarjetaFormateadaSeleccionada.Text + "</b>?</span>");
    }

    protected void BtnLimpiar_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        SearchPerformed = false;
    }
}
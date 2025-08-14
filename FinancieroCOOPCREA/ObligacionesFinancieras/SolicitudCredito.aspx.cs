using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatosObligacionesFinancieras;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ObligacionesFinancieras_SolicitudCredito : System.Web.UI.Page
{
    string sPVError, sError, sEtiqueta, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "OBL_FINAN_SOLI_CRED";
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            lblNumCredito.Text = "NEW";
            lblEstadoCred.Text = "P";
            btnGrabarSolicitud.Enabled = false;
            btnEliminarSolicitud.Enabled = false;
            chkInteresFijo.Checked = true;
            chkMismoDia.Checked = false;

            CargarCmbMoneda(out sMensaje, out sEtiqueta);
            if (sMensaje.Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            DataSet dsPeriodicidad = null;
            CargarPeriodicidad(out sMensaje, out sEtiqueta, out dsPeriodicidad);
            if (sMensaje.Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            ViewState.Add("DTS_Periosidad", dsPeriodicidad.Tables[0]);
            txtDiasPlazo.Text = dsPeriodicidad.Tables[0].Rows[ddlPeriodicidad.SelectedIndex]["dias"].ToString();

            CargarInstituciones();

            CargarSolicitudes(out sMensaje, out sEtiqueta);
            if(sMensaje.Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            Cuentas(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    }

    private void Cuentas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsObligacionesFinancieras((objGeneral)Session["servidor"])).LisCuentasBancos(((objUsario)Session["usuarios"]).SCodigoEmp,out sError);
            if (sError.Length == 0)
            {
                ddlCuentasBancos.DataValueField = "CUE_CODIGO";
                ddlCuentasBancos.DataTextField = "DESCRIPCION";
                ddlCuentasBancos.DataSource = ds.Tables[0];
                ddlCuentasBancos.DataBind();

                ddlCuentasBancos_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO CUENTAS BANCOS";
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

            sEtiqueta = "Exception : LISTADO CUENTAS BANCOS";
            sMensajeError = "Ha ocurrido un error al momento de listar las cuentas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void CargarCmbMoneda(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];
            DataSet dt1 = (new clsSolicitudCredito(objGen)).CargaP_MONEDA(objUser.SCodigoEmp, out sError);

            if(sError.Length == 0)
            {
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "codigo_moneda";
                cmbMoneda.DataSource = dt1.Tables[0];
                cmbMoneda.DataBind();
                return;
            }
            else
            {
                sEtiqueta = "ERROR: LISTADO TIPO MONED";
                sMensaje = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTADO TIPO MONEDA";
            sMensaje = "Ha ocurrido un error al momento de listar los tipos de monedas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void CargarPeriodicidad(out string sMensaje, out string sEtiqueta, out DataSet dt1)
    {
        sMensaje = "";
        sEtiqueta = "";
        dt1 = null;
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];
            dt1 = (new clsSolicitudCredito(objGen)).CargaP_PERIODICIDAD(objUser.SCodigoEmp, "0",out sError);

            if (sError.Length == 0)
            {                
                ddlPeriodicidad.DataTextField = "descripcion";
                ddlPeriodicidad.DataValueField = "codigo";

                ddlPeriodicidad.DataSource = dt1.Tables[0];
                ddlPeriodicidad.DataBind();

                ddlPeriodicidad.SelectedIndex = 0;
                return;
            }
            else
            {
                sEtiqueta = "ERROR: CARGA COMBO PERIODICIDAD";
                sMensaje = sError;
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

            sEtiqueta = "Exception : LISTADO TIPO MONEDA";
            sMensaje = "Ha ocurrido un error al momento de listar los tipos de monedas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected DataTable ObtenerEstadosCredito()
    {
        var data = new DataTable();
        data.Columns.Add("ESTADO", typeof(string));
        data.Columns.Add("DESCRIPCION", typeof(string));

        data.Rows.Add("P", "PENDIENTE");
        data.Rows.Add("C", "CANCELADO");

        return data;
    }

    protected void BuscarInstitucion(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];
            DataSet ds = (new clsObligacionesFinancieras(objGen)).BuscarInstitucion(txtCodInstitucion.Text, out sError);

            if(sError.Length == 0)
            {
                if(ds.Tables[0].Rows.Count == 1)
                {
                    txtNombreInstitucion.Text = ds.Tables[0].Rows[0]["INS_NOMBRE"].ToString();
                } else
                {
                    txtNombreInstitucion.Text = "";
                    sMensaje = "No se ha podido encontrar la institucion..";
                }
            }
            else
            {
                sEtiqueta = "ERROR: BUSQUEDA INSTITUCION";
                sMensaje = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : BUSCAR INSTITUCION";
            sMensaje = "Ha ocurrido un error al momento de buscar la institucion..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void CargarInstituciones()
    {
        var objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsObligacionesFinancieras(objGen)).CargarInstFinancieras(out sError);
            if (sError.Length == 0)
            {
                grdBusquedaInstitucion.DataSource = ds.Tables[0];
                grdBusquedaInstitucion.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR INSTITUCIONES FINANCIERAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR INSTITUCIONES FINANCIERAS");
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

            string sEtiqueta = "Exception : Cargar Instituciones Financieras";
            sError = "Mensaje de Error: " + ex.Message + "<br>" +
                     "Número Línea: " + linea;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void CargarSolicitudes(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];
            DataSet ds = (new clsObligacionesFinancieras(objGen)).ListarSolicitudCred(objUser.SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                grdBusquedaSolicitud.DataSource = ds.Tables[0];
                grdBusquedaSolicitud.DataBind();
                return;
            }
            else
            {
                grdBusquedaSolicitud.DataSource = null;
                grdBusquedaSolicitud.DataBind();
                sEtiqueta = "ERROR: CARGA COMBO PERIODICIDAD";
                sMensaje = sError;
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

            sEtiqueta = "Exception : LISTADO TIPO MONEDA";
            sMensaje = "Ha ocurrido un error al momento de listar los tipos de monedas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void txtCodInstitucion_TextChanged(object sender, EventArgs e)
    {
        /*if(txtCodInstitucion.Text.Length != 0 && txtCodInstitucion.Text != null)
        {
            BuscarInstitucion(out sMensaje, out sEtiqueta);
            if(sMensaje.Length > 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
                return;
            }
        }*/
    }

    protected void grdBusquedaInstitucion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdBusquedaInstitucion.Rows.Count; i++)
                    grdBusquedaInstitucion.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtCodInstitucion.Text = ((Label)grdBusquedaInstitucion.Rows[rowNum].FindControl("lblCodInstGRDListaInst")).Text;
                txtNombreInstitucion.Text = ((Label)grdBusquedaInstitucion.Rows[rowNum].FindControl("lblNomInstGRDListaInst")).Text;

                ModalPopupExtender7.Hide();
            }
            catch (Exception ex)
            {                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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

    protected void GenerarTablaAmortizacion(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            if(!ValidarCamposIngreso(out sMensaje))
            {
                return;
            }


            string sMismoDia = chkMismoDia.Checked ? "S" : "N";

            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];
            DataSet ds = (new clsObligacionesFinancieras(objGen)).CargarTablaAmortizacion(
                objUser.SCodigoEmp,
                cmbMoneda.SelectedValue,
                objUser.SCodigoUser,
                txtTasa.Text,
                txtNumCuotas.Text,
                txtDiasPlazo.Text,
                txtPlazoMeses.Text,
                txtCantidadSolicita.Text,
                sMismoDia,
                "0",
                ddlTipoTablaAmort.SelectedValue,
                txtFechaInicialCred.Text,
                "0",
                out sError
            );

            if(sError.Length == 0)
            {
                grdTablaAmortizacion.DataSource = ds.Tables[0];
                grdTablaAmortizacion.DataBind();
                SumarTotales();
                TabContainer1.ActiveTab = TabPanel2;
                btnGrabarSolicitud.Enabled = true;                
            }
            else
            {
                sEtiqueta = "ERROR: GENERAR TABLA AMORTIZACION";
                sMensaje = sError;                
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : GENERAR TABLA DE AMORTIZACION";
            sMensaje = "Ha ocurrido un error al momento de generar la tabla de amortizacion..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected bool ValidarCamposIngreso(out string sMensaje)
    {
        sMensaje = "";

        if(txtCodInstitucion.Text.Length == 0 || txtNombreInstitucion.Text.Length == 0)
        {
            sMensaje = "No se ha cargado la Institucion";
            return false;
        }

        /*if (lblNumCredito.Text != "NEW")
        {
            sMensaje = "Tiene que ingresar una nueva solicitud";
            return false;
        }*/

        if (txtCantidadSolicita.Text.Length == 0)
        {
            sMensaje = "La cantidad solicitada es obligatoria";
            return false;
        }

        if(Convert.ToDecimal(txtCantidadSolicita.Text) <= 0)
        {
            sMensaje = "La cantidad solicitada debe ser mayor a cero";
            return false;
        }

        if (txtPlazoMeses.Text.Length == 0)
        {
            sMensaje = "El plazo en meses es obligatorio";
            return false;
        }

        if (Convert.ToDecimal(txtPlazoMeses.Text) <= 0)
        {
            sMensaje = "El plazo en meses debe ser mayor a cero";
            return false;
        }

        if (txtNumCuotas.Text.Length == 0)
        {
            sMensaje = "El numero de cuotas es obligatorio";
            return false;
        }

        if(Convert.ToDecimal(txtNumCuotas.Text) <= 0)
        {
            sMensaje = "El numero de cuotas debe ser mayor a cero";
            return false;
        }

        if (txtTasa.Text.Length == 0)
        {
            sMensaje = "La Tasa es obligatoria";
            return false;
        }

        if(Convert.ToDecimal(txtTasa.Text) <= 0)
        {
            sMensaje = "La tasa ingresada debe ser mayor a cero";
            return false;
        }

        if (txtObservaciones.Text.Length == 0)
        {
            sMensaje = "Las observaciones son obligatorias";
            return false;
        }

        if(txtNumOperacion.Text.Length == 0)
        {
            sMensaje = "El Numero de operacion es obligatorio";
            return false;
        }

        if (txtNumPagare.Text.Length == 0)
        {
            sMensaje = "El Numero de pagaré es obligatorio";
            return false;
        }

        if (Convert.ToDecimal(txtNumPagare.Text) <= 0)
        {
            sMensaje = "El Numero de pagaré debe ser mayor a cero";
            return false;
        }

        if (txtFechaInicialCred.Text.Length == 0)
        {
            sMensaje = "La Fecha Inicial del Credito es obligatoria";
            return false;
        }

        if (txtCodigoCuentaBancos.Text.Length == 0)
        {
            sMensaje = "No existe la cuenta del Banco. Revisar la Información.";
            return false;
        }


        return true;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblNumCredito.Text = "NEW";
        lblEstadoCred.Text = "P";
        btnGrabarSolicitud.Enabled = false;
        btnEliminarSolicitud.Enabled = false;
        btnGenerarTablaAmort.Enabled = true;
        btnLiquidarOperacion.Enabled = true;
        txtCodInstitucion.Text = null;
        txtPlazoMeses.Text = null;
        txtNombreInstitucion.Text = null;
        txtCantidadSolicita.Text = null;
        txtNumCuotas.Text = null;
        txtTasa.Text = null;
        txtObservaciones.Text = null;
        //chkInteresFijo.Checked = false;
        //chkMismoDia.Checked = false;
        txtCapital.Text = null;
        txtInteres.Text = null;
        txtPago.Text = null;
        txtTotal.Text = null;
        txtNumOperacion.Text = null;
        txtNumPagare.Text = null;
        txtFechaInicialCred.Text = null;


        cmbMoneda.Enabled = true;
        txtCantidadSolicita.Enabled = true;
        txtPlazoMeses.Enabled = true;
        ddlPeriodicidad.Enabled = true;
        txtNumCuotas.Enabled = true;
        txtTasa.Enabled = true;
        ddlTipoTablaAmort.Enabled = true;
        //chkInteresFijo.Enabled = true;
        //chkMismoDia.Enabled = true;
        txtObservaciones.Enabled = true;        

        grdTablaAmortizacion.DataSource = null;
        grdTablaAmortizacion.DataBind();

        ddlPeriodicidad_SelectedIndexChanged(null, null);

        CargarSolicitudes(out sMensaje, out sEtiqueta);
        CargarInstituciones();
    }

    protected void SumarTotales()
    {
        if (grdTablaAmortizacion.Rows.Count <= 0)
        {
            return;
        }

        decimal capital = 0, interes = 0, pago = 0, total = 0;
        for(int i=0; i<grdTablaAmortizacion.Rows.Count; i++)
        {
            capital += Convert.ToDecimal(((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblCapitalGRDTA")).Text);
            interes += Convert.ToDecimal(((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblInteresGRDTA")).Text);
            pago += Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblPagoGRDTA")).Text);
            total += Convert.ToDecimal(((Label)grdTablaAmortizacion.Rows[i].FindControl("lblTotalGRDTA")).Text);
        }

        txtCapital.Text = Convert.ToString(capital);
        txtInteres.Text = Convert.ToString(interes);
        txtPago.Text = Convert.ToString(pago);
        txtTotal.Text = Convert.ToString(total);
    }

    protected void SumarRubroTotalPagos()
    {
        if (grdTablaAmortizacion.Rows.Count <= 0)
        {
            return;
        }

        decimal capital = 0, interes = 0, pago = 0, rubros = 0, total= 0;

        for (int i = 0; i < grdTablaAmortizacion.Rows.Count; i++)
        {
            capital = Convert.ToDecimal(((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblCapitalGRDTA")).Text);
            interes = Convert.ToDecimal(((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblInteresGRDTA")).Text);
            rubros = Convert.ToDecimal(((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblRubrosGRDTA")).Text);
            pago = capital + interes;
            total = pago;

            ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblPagoGRDTA")).Text = Convert.ToString(pago);
            ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblTotalGRDTA")).Text = Convert.ToString(total);
        }
    }

    protected void lblCapitalGRDTA_TextChanged(object sender, EventArgs e)
    {
        SumarRubroTotalPagos();
        SumarTotales();
    }

    protected void lblInteresGRDTA_TextChanged(object sender, EventArgs e)
    {
        SumarRubroTotalPagos();
        SumarTotales();
    }

    protected void GrabarSolicitud(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            string NumCredOut = "";

            bool grabarSolicitud = (new clsObligacionesFinancieras(objGen)).GrabarSolicitud(
                objUser.SCodigoEmp,
                objUser.SCodigoUser,
                cmbMoneda.SelectedValue,
                lblNumCredito.Text,
                out NumCredOut,
                txtCodInstitucion.Text,
                ddlPeriodicidad.SelectedValue,
                txtCantidadSolicita.Text,
                txtNumCuotas.Text,
                txtPlazoMeses.Text,
                txtTasa.Text,
                ddlTipoTablaAmort.SelectedValue,
                "0",
                chkInteresFijo.Checked ? "S" : "N",
                chkMismoDia.Checked ? "S" : "N",
                txtObservaciones.Text,
                lblEstadoCred.Text,
                txtNumPagare.Text,
                txtNumOperacion.Text,
                txtFechaInicialCred.Text,
                txtCodigoCuentaBancos.Text,
                ObtenerDataSetTabAmortizacion(),
                out sPVError,
                out sError
            );

            if(sError.Length == 0 && grabarSolicitud)
            {
                if(sPVError.Length == 0)
                {                                        
                    sMensaje = lblNumCredito.Text == "NEW" ? "Solicitud Generada exitosamente." : "Datos Actualizados exitosamente.";
                    lblNumCredito.Text = NumCredOut;
                    btnGrabarSolicitud.Enabled = false;
                    btnGenerarTablaAmort.Enabled = false;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: GRABAR SOLICITUD";
                    sMensaje = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: GRABAR SOLICITUD";
                sMensaje = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : GRABAR SOLICITUD";
            sMensaje = "Ha ocurrido un error al momento de grabar la solicitud..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
        finally
        {
            string e, m;
            CargarSolicitudes(out e, out m);
        }
    }

    protected DataSet ObtenerDataSetTabAmortizacion()
    {
        if (grdTablaAmortizacion.Rows.Count <= 0)
            return null;

        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        dt.Columns.Add("ORDEN_CUOTA", typeof(string));
        dt.Columns.Add("FECHA_VENCE", typeof(string));
        dt.Columns.Add("SALDO", typeof(string));
        dt.Columns.Add("CAPITAL", typeof(string));
        dt.Columns.Add("INTERES", typeof(string));
        dt.Columns.Add("RUBROS", typeof(string));
        dt.Columns.Add("ESTADO", typeof(string));

        for (int i=0; i<grdTablaAmortizacion.Rows.Count; i++)
        {
            dt.Rows.Add(
                ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblOrdenCuotaGRDTA")).Text,
                ((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblFechaVenceGRDTA")).Text,
                ((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblSaldoGRDTA")).Text,
                ((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblCapitalGRDTA")).Text,
                ((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblInteresGRDTA")).Text,
                ((TextBox)grdTablaAmortizacion.Rows[i].FindControl("lblRubrosGRDTA")).Text,
                ((DropDownList)grdTablaAmortizacion.Rows[i].FindControl("ddlEstadoGRDTA")).SelectedValue
            );
        }

        ds.Tables.Add(dt);
        return ds;
    }

    protected void btnGrabarSolicitud_Click(object sender, EventArgs e)
    {
        if(!ValidarCamposIngreso(out sMensaje))
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ValidarCamposIngreso", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ValidarCamposIngreso");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        GrabarSolicitud(out sMensaje, out sEtiqueta);
        if (sMensaje == "Solicitud Generada exitosamente." || sMensaje == "Datos Actualizados exitosamente.")
        {
            OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnGenerarTablaAmort_Click(object sender, EventArgs e)
    {
        GenerarTablaAmortizacion(out sMensaje, out sEtiqueta);
        if(sMensaje.Length > 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void ddlPeriodicidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtP = (DataTable)ViewState["DTS_Periosidad"];
        txtDiasPlazo.Text = dtP.Rows[ddlPeriodicidad.SelectedIndex]["dias"].ToString();
    }

    protected void grdBusquedaSolicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdBusquedaSolicitud.Rows.Count; i++)
                    grdBusquedaSolicitud.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumCredito.Text = ((Label)grdBusquedaSolicitud.Rows[rowNum].FindControl("lblNumCredGRDListaSoli")).Text;

                try
                {
                    var objGen = (objGeneral)Session["servidor"];
                    var objUser = (objUsario)Session["usuarios"];
                    DataSet ds = (new clsObligacionesFinancieras(objGen)).ObtenerSolicitudCred(objUser.SCodigoEmp, lblNumCredito.Text, out sError);
                    if(sError.Length == 0)
                    {
                        txtCodInstitucion.Text = ds.Tables[0].Rows[0]["INS_CODIGO"].ToString();
                        txtNombreInstitucion.Text = ds.Tables[0].Rows[0]["institucion"].ToString();
                        cmbMoneda.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_MONEDA"].ToString();
                        txtCantidadSolicita.Text = ds.Tables[0].Rows[0]["CANT_SOLI"].ToString();
                        txtPlazoMeses.Text = ds.Tables[0].Rows[0]["PLAZO_MESES"].ToString();
                        ddlPeriodicidad.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_PERIOC"].ToString();
                        ddlPeriodicidad_SelectedIndexChanged(null, null);
                        txtNumCuotas.Text = ds.Tables[0].Rows[0]["NUM_CUOTAS"].ToString();
                        txtTasa.Text = ds.Tables[0].Rows[0]["TASA_INTERES"].ToString();
                        ddlTipoTablaAmort.SelectedValue = ds.Tables[0].Rows[0]["TAB_AMORTIZA"].ToString();
                        txtObservaciones.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();
                        chkInteresFijo.Checked = ds.Tables[0].Rows[0]["INTERES_FIJO"].ToString() == "S";
                        chkMismoDia.Checked = ds.Tables[0].Rows[0]["MISMODIA"].ToString() == "S";
                        txtNumPagare.Text = ds.Tables[0].Rows[0]["NUMERO_ORIGINAL_PAGARE"].ToString();
                        txtNumOperacion.Text = ds.Tables[0].Rows[0]["NUMERO_ORIGINAL_OPERACION"].ToString();
                        txtFechaInicialCred.Text = ds.Tables[0].Rows[0]["FECHA_CREDITO"].ToString();//ds.Tables[0].Rows[0]["FECINI"].ToString();

                        ddlCuentasBancos.SelectedValue = ds.Tables[0].Rows[0]["CUE_CODIGO_BANCO"].ToString();
                        ddlCuentasBancos_SelectedIndexChanged(null, null);

                        lblEstadoCred.Text = ds.Tables[0].Rows[0]["ESTADO_CRED"].ToString();
                        btnLiquidarOperacion.Enabled = lblEstadoCred.Text == "P";

                        grdTablaAmortizacion.DataSource = ds.Tables[1];
                        grdTablaAmortizacion.DataBind();

                        string estado = "";
                        for (int i=0; i< grdTablaAmortizacion.Rows.Count; i++)
                        {
                            estado = ((Label)grdTablaAmortizacion.Rows[i].FindControl("lblEstadoGRDTA")).Text;
                            ((DropDownList)grdTablaAmortizacion.Rows[i].FindControl("ddlEstadoGRDTA")).SelectedValue = estado;
                        }

                        SumarRubroTotalPagos();
                        SumarTotales();
                        btnEliminarSolicitud.Enabled = true;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR CREDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR CREDITO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                catch(Exception ex)
                {
                    StackTrace st = new StackTrace(ex, true);
                    StackFrame frame = st.GetFrame(st.FrameCount - 1);

                    string fileName = frame.GetFileName();
                    string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                    int linea = frame.GetFileLineNumber();
                    int columna = frame.GetFileColumnNumber();
                    int codigo = frame.GetHashCode();

                    sEtiqueta = "Exception : RECUPERAR CREDITO";
                    sMensaje = "Ha ocurrido un error al momento de recuperar el credito..." + "<br>" +
                                    "Mensaje de Error: " + ex.Message + "<br>" +
                                    "Número Línea: " + linea;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                btnGenerarTablaAmort.Enabled = false;
                btnGrabarSolicitud.Enabled = true;

                ModalPopupExtender1.Hide();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR CREDITO");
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

    protected void btnBuscarSolicitud_Click(object sender, EventArgs e)
    {
        CargarSolicitudes(out sMensaje, out sEtiqueta);
    }

    protected void btnEliminarSolicitud_Click(object sender, EventArgs e)
    {
        EliminarSolicitud(out sMensaje, out sEtiqueta);
        if(sMensaje.Length > 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            OKMessageBox1.ShowMessage("Solicitud eliminada satisfactoriamente.");
        }
    }

    protected void EliminarSolicitud(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            bool elimina = (new clsObligacionesFinancieras(objGen)).EliminarSolicitudCredito(objUser.SCodigoEmp, lblNumCredito.Text, out sError);
            if(elimina && sError.Length == 0)
            {
                btnNuevo_Click(null, null);
            }
            else
            {
                sEtiqueta = "ERROR: ELIMINAR SOLICITUD DE CREDIT";
                sMensaje = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : ELIMINAR SOLICITUD DE CREDITO";
            sMensaje = "Ha ocurrido un error al momento de eliminar el credito..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void LiquidarOperacion(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = ""; sEtiqueta = "";
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            bool liquida = (new clsObligacionesFinancieras(objGen)).LiquidarOperacion(objUser.SCodigoEmp, objUser.SCodigoUser, txtCodInstitucion.Text, lblNumCredito.Text, out sPVError, out sError);
            if(liquida && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    btnNuevo_Click(null, null);
                    sMensaje = "Operacion liquidada satisfactoriamente.";
                    return;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LIQUIDAR OPERACION";
                    sMensaje = sPVError;
                }              
            }
            else
            {
                sEtiqueta = "ERROR: LIQUIDAR OPERACION";
                sMensaje = sError;
            }

        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LIQUIDAR OPERACION";
            sMensaje = "Ha ocurrido un error al momento de liquidar..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnLiquidarOperacion_Click(object sender, EventArgs e)
    {
        if(!ValidarCamposIngreso(out sMensaje))
        {
            OKMessageBox1.ShowMessage(sMensaje);
            return;
        }

        LiquidarOperacion(out sMensaje, out sEtiqueta);
        if (sMensaje == "Operacion liquidada satisfactoriamente.")
            OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void ddlCuentasBancos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoCuentaBancos.Text = ddlCuentasBancos.SelectedValue;
    }
}
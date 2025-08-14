using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeDatosAdminContratosProv;
using CapaDeDatosCredito;
using CapaDeValidacion;

public partial class AdministracionContratosProv_MantenimientoIngresoContrato : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    string sCodigoOpcion = "tres";
    string sSubCodigo = "ADMINISTRACION_CONTRATOS_PROV";
    const string CODIGO_OPCION = "tres";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;

            TabContainer1.ActiveTabIndex = 0;

            txtFechaContrato.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaTerminaContrato.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIniGarantia.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinGarantia.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaInicialPago.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            CargarContratoGarantia(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlContrato.DataValueField = "CODIGO_TIPO_CONTRATO";
                ddlContrato.DataTextField = "DESCRIPCION";

                ddlContrato.DataSource = ds.Tables[0];
                ddlContrato.DataBind();

                ddlContrato_SelectedIndexChanged(null, null);

                ddlGarantia.DataValueField = "CODIGO_TIPO_GARANTIA";
                ddlGarantia.DataTextField = "DESCRIPCION";

                ddlGarantia.DataSource = ds.Tables[1];
                ddlGarantia.DataBind();

                ddlGarantia_SelectedIndexChanged(null, null);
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

            ListDepartamentos(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlDepartamento.DataValueField = "DEP_CODIGO";
                ddlDepartamento.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamento.DataSource = ds.Tables[0];
                ddlDepartamento.DataBind();

                ddlDepartamento_SelectedIndexChanged(null, null);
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

            Periodicidad(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlPeriodicidad.DataValueField = "CODIGO";
                ddlPeriodicidad.DataTextField = "DESCRIPCION";

                ddlPeriodicidad.DataSource = ds.Tables[0];
                ddlPeriodicidad.DataBind();

                ddlPeriodicidad_SelectedIndexChanged(null, null);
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

            dsAdministracionContrato.dtDetalleIngresoContratoDataTable dtDetalle = new dsAdministracionContrato.dtDetalleIngresoContratoDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalle.DataSource = dtDetalle;
            grdDetalle.DataBind();

            lblNEWDet.Text = "NEW";

            dsAdministracionContrato.dtDetalleFormasPagoDataTable dtDetalleFormaPago = new dsAdministracionContrato.dtDetalleFormasPagoDataTable();
            ViewState.Add("detalleFormaPago", dtDetalleFormaPago);
            grdFormasPago.DataSource = dtDetalleFormaPago;
            grdFormasPago.DataBind();

            lblNEWFORMAPAGO.Text = "NEW";
        }
    }

    private void CargarContratoGarantia(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        string sPVError;
        try
        {
            ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).ListaContratoGarantias(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CONTRATOS GARANTIAS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CONTRATOS GARANTIAS";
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

            sEtiqueta = "Exception :  LISTA CONTRATOS GARANTIAS";
            sMensajeError = "Ha ocurrido un error al momento de listar los tipos de contratos y garantias" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ListDepartamentos(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTAR DEPARTAMENTOS";
                sMensajeError = sError;
            }
            lblAbreviadoDep.Text = " ";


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

            sEtiqueta = "Exception :  LISTA DEPARTAMENTOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los departamentos" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Periodicidad(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PERIODICIDAD(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTA PERIODICIDAD";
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

            sEtiqueta = "Exception :  LISTA PERIODICIDAD";
            sMensajeError = "Ha ocurrido un error al momento de listar la Periodicidad" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void NuevoDetalle()
    {
        ddlGarantia.SelectedIndex = 0;
        ddlGarantia_SelectedIndexChanged(null, null);

        txtFechaIniGarantia.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinGarantia.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        txtValorDetalle.Text = null;
        txtObservacionesDetalle.Text = null;

        lblNEWDet.Text = "NEW";
    }

    private void BuscaContrato(string sOpcion,string sCodigoContratoSecuencia,out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).BusquedaCabDetContratos(sOpcion,sCodigoContratoSecuencia,
                                                                                     ((objUsario)Session["usuarios"]).SCodigoEmp,out sPVError, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : BUSCA CONTRATO";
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

            sEtiqueta = "Exception :  BUSCA CONTRATO";
            sMensajeError = "Ha ocurrido un error al momento de Buscar el contrato..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarEliminar(string sAccion, string sCodigoContratoSecuencia, string sProveedorCodigo, string sCodigoTipoContrato, 
                                 string sDescripcionContrato, string sCodigoDepartamento, string sFechaContrato, string sPeriodicidadPago, 
                                 string sFechaTerminaContrato, string sFormaPago, string sValorAnticipo, string sValorTotal, string sObservaciones,
                                 string sTiempoDuracion,string sNombreRepresentanteLegal, string sIdRerpesentante, string sIncluyeIVA, 
                                 string sAntcedente, string sObjeto, string sFechaIniPago,string sTiempoDuracionPeriodo, string sNumeroCuotas, 
                                 DataTable dtDetalle, DataTable dtDetalleFP, 
                                 out string sOutCodigoContratoSec,
                                 out string sOUTsAbreviado, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutCodigoContratoSec = "";
        sMensaje = "";
        sOUTsAbreviado = "";

        try
        {
            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).GuaradrIngresoContrato(sAccion, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                    sCodigoContratoSecuencia, sProveedorCodigo, sCodigoTipoContrato, 
                                                                                    sDescripcionContrato, ((objUsario)Session["usuarios"]).SCodSuc, 
                                                                                    sCodigoDepartamento, sFechaContrato, sPeriodicidadPago, sFechaTerminaContrato, 
                                                                                    sFormaPago, sValorAnticipo, sValorTotal, sObservaciones, 
                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, sTiempoDuracion,
                                                                                    sNombreRepresentanteLegal,sIdRerpesentante,sIncluyeIVA,sAntcedente,sObjeto,sFechaIniPago,
                                                                                    sTiempoDuracionPeriodo,sNumeroCuotas,dtDetalle,dtDetalleFP,
                                                                                    out sOutCodigoContratoSec,out sOUTsAbreviado,out sMensaje,out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR INGRESO CONTRATOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR INGRESO CONTRATOS";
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

            sEtiqueta = "Exception : GUARDAR INGRESO CONTRATOS";
            sMensajeError = "Ha ocurrido un error al momento de guardarel ingreso de los contratos..." + "<br>" +
                            "Mensaje de Error: " + ex + "<br>" + sError +" <br>" + sPVError +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOUTAbreviado, sOutCodigoContratoSec, sMensaje, sMensajeError, sEtiqueta;

        GuardarEliminar("ELIMINAR", lblCodigoIngreso.Text, txtCodigoProveedor.Text, txtCodigoContrato.Text, ddlContrato.SelectedItem.ToString(),
                        txtCodDep.Text, txtFechaContrato.Text, txtCodigoPeriodicidad.Text, txtFechaTerminaContrato.Text, "",
                        txtValroAnticipo.Text, txtValorTotal.Text, txtObservaciones.Text, "0",txtNombreRepresentanteLegal.Text,txtCedulaRucRepreLegal.Text,"N",
                        txtAntecedentes.Text,txtObjeto.Text,txtFechaInicialPago.Text,ddlTipoDuracion.SelectedValue,txtNumeroCuotas.Text,null,null,
                        out sOutCodigoContratoSec, out sOUTAbreviado,out sMensaje, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            btnGuardar.Enabled = false;
            btnEliminar.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :GUARDAR ELIMINAR", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR");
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

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    lblNombreProveedor.Text = ds.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                else
                {
                    OKMessageBox1.ShowMessage("No existe el proveedor con el código ingresado.");
                    return;
                }

                DataSet dsR = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).DatosRepresentateLegal(((objUsario)Session["usuarios"]).SCodigoEmp,txtCodigoProveedor.Text,out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtNombreRepresentanteLegal.Text = dsR.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();
                        txtCedulaRucRepreLegal.Text = dsR.Tables[0].Rows[0]["PROV_REPRESENTANTE_IDEN"].ToString();
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS REPRESENTANTE LEGAL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS REPRESENTANTE LEGAL");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS REPRESENTANTE LEGAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS REPRESENTANTE LEGAL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL PROVEEDOR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS DEL PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlContrato_SelectedIndexChanged(object sender, EventArgs e)
    {
        string[] IDTransaIP = new string[1];

        txtCodigoContrato.Text = ddlContrato.SelectedValue;

        char[] delimiterChars = { ':' };
        string[] words = ddlContrato.SelectedItem.Text.Split(delimiterChars);

        lblAbreviado.Text = words[0];


    }

    protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDep.Text = ddlDepartamento.SelectedValue;
    }

    protected void ddlPeriodicidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoPeriodicidad.Text = ddlPeriodicidad.SelectedValue;
    }

    protected void ddlGarantia_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoGarantia.Text = ddlGarantia.SelectedValue;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string sMensajeError;
        string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaIniGarantia.Text, txtFechaFinGarantia.Text, out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (txtCodigoTipoGarantia.Text.Length == 0 || txtValorDetalle.Text.Length == 0 || txtObservacionesDetalle.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información para el ingresar la Garantias...");
            return;
        }

        if (lblNEWDet.Text == "NEW")
        {
            try
            {
                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                dtDetalle.Rows.Add(txtCodigoTipoGarantia.Text,//--CODIGO_TIPO_GARANTIA
                                   ddlGarantia.SelectedItem,//--DESCRIPCION_TIPO_GARANTIA
                                   txtFechaIniGarantia.Text,//--FECHA_INICIO_GARANTIA
                                   txtFechaFinGarantia.Text,//--FECHA_FINAL_GARANTIA
                                   txtValorDetalle.Text,//--VALOR_GARANTIA
                                   txtObservacionesDetalle.Text//--OBSERVACIONES
                                   );
                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                NuevoDetalle();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR DETALLE");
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
            try
            {
                int rowNum = Convert.ToInt32(lblNEWDet.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalle"];

                dtdetalle.Rows[rowNum]["CODIGO_TIPO_GARANTIA"] = txtCodigoTipoGarantia.Text;
                dtdetalle.Rows[rowNum]["DESCRIPCION_TIPO_GARANTIA"] = ddlGarantia.SelectedItem;
                dtdetalle.Rows[rowNum]["FECHA_INICIO_GARANTIA"] = txtFechaIniGarantia.Text;
                dtdetalle.Rows[rowNum]["FECHA_FINAL_GARANTIA"] = txtFechaFinGarantia.Text;
                dtdetalle.Rows[rowNum]["VALOR_GARANTIA"] = txtValorDetalle.Text;
                dtdetalle.Rows[rowNum]["OBSERVACIONES"] = txtObservacionesDetalle.Text;

                ViewState["detalle"] = dtdetalle;
                grdDetalle.DataSource = dtdetalle;
                grdDetalle.DataBind();

                NuevoDetalle();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR DETALLE");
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

    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDetalle.Rows.Count; i++)
                    grdDetalle.Rows[i].BackColor = System.Drawing.Color.White;

                grdDetalle.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;
                
                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNEWDet.Text = rowNum.ToString();

                ddlGarantia.SelectedValue = ((Label)grdDetalle.Rows[rowNum].FindControl("lblCodigoTipoGarantiaGRDDET")).Text;
                ddlGarantia_SelectedIndexChanged(null, null);

                txtFechaIniGarantia.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblFechaIniGarantiaGRDDET")).Text;
                txtFechaFinGarantia.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblFechaFinGarantiaGRDDET")).Text;

                txtValorDetalle.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblValorGRDDET")).Text;
                txtObservacionesDetalle.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblObservacionesGRDDET")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                NuevoDetalle();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR DETALLE");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("MantenimientoIngresoContrato.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            string sOUTAbreviado, sOutCodigoContratoSec, sMensaje, sMensajeError, sEtiqueta;

            if (txtCodigoProveedor.Text.Length == 0 || txtCodigoContrato.Text.Length == 0 || txtCodDep.Text.Length == 0 ||
               txtFechaContrato.Text.Length == 0 || txtCodigoPeriodicidad.Text.Length == 0 || txtFechaTerminaContrato.Text.Length == 0 ||
               txtValroAnticipo.Text.Length == 0 || txtValorTotal.Text.Length == 0 || txtObservaciones.Text.Length == 0 || txtTiempoDuracion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información de la cabecera para guardar el contrato...");
                return;
            }

            string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtFechaContrato.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA CONTRATO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA CONTRATO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sValidaFecha1 = (new clsValidacion()).ValidaFecha("1", txtFechaTerminaContrato.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA TERMINO CONTRATO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA TERMINO CONTRATO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sValidaCedulaRUC = (new clsValidacion()).ValidaCedulaRUC(txtCedulaRucRepreLegal.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CEDULA RUC", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CEDULA RUC");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (grdDetalle.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el detalle para guardar el contrato...");
                return;
            }

            if (grdFormasPago.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el detalle de la Forma de Pago...");
                return;
            }

            string sValdaFecha = (new clsValidacion()).ValidaFecha("1", txtFechaInicialPago.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataTable dt = new DataTable("FORMA_PAGO");

            dt.Columns.Add("FECHA_PAGO");
            dt.Columns.Add("VALOR_PAGO");
            dt.Columns.Add("OBSERVACIONES");
            dt.Columns.Add("TIPO_DOCUMENTO_PAGO");

            for (int i = 0; i < grdFormasPago.Rows.Count; i++)
            {
                DataRow dtr = dt.NewRow();

                dtr["FECHA_PAGO"] = ((Label)grdFormasPago.Rows[i].FindControl("lblFechaGRDFORPAGO")).Text;
                dtr["VALOR_PAGO"] = ((TextBox)grdFormasPago.Rows[i].FindControl("txtValorGRDFORPAGO")).Text;
                dtr["OBSERVACIONES"] = ((TextBox)grdFormasPago.Rows[i].FindControl("txtObservacionesGRDFORPAGO")).Text;
                dtr["TIPO_DOCUMENTO_PAGO"] = ((DropDownList)grdFormasPago.Rows[i].FindControl("ddlTipoDumentosGRDFORPAGO")).SelectedValue;

                dt.Rows.Add(dtr);

            }

            GuardarEliminar("GRABAR", lblCodigoIngreso.Text, txtCodigoProveedor.Text, txtCodigoContrato.Text, ddlContrato.SelectedItem.ToString(),
                            txtCodDep.Text, txtFechaContrato.Text, txtCodigoPeriodicidad.Text, txtFechaTerminaContrato.Text, "",
                            txtValroAnticipo.Text, txtValorTotal.Text, txtObservaciones.Text, txtTiempoDuracion.Text,
                            txtNombreRepresentanteLegal.Text, txtCedulaRucRepreLegal.Text, chkIncluyeIva.Checked == true ? "S" : "N",
                            txtAntecedentes.Text, txtObjeto.Text, txtFechaInicialPago.Text, ddlTipoDuracion.SelectedValue, txtNumeroCuotas.Text,
                            (dsAdministracionContrato.dtDetalleIngresoContratoDataTable)ViewState["detalle"], dt,
                            out sOutCodigoContratoSec, out sOUTAbreviado, out sMensaje, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblAbreviado.Text = sOUTAbreviado;
                lblCodigoIngreso.Text = sOutCodigoContratoSec;
                txtCodigoIngreso.Text = sOutCodigoContratoSec;

                txtCodigoIngreso_TextChanged(null, null);
                OKMessageBox1.ShowMessage(sMensaje);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de ELIMINAR el contrato?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupBusquedaContratos.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtCodigoIngreso_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        lblCodigoIngreso.Text = txtCodigoIngreso.Text;
        BuscaContrato("C", lblCodigoIngreso.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            //--cabecera
            txtCodigoProveedor.Text = ds.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
            cmdBuscarProveedor_Click(null, null);
            txtNombreRepresentanteLegal.Text = ds.Tables[0].Rows[0]["NOMBRE_REPRESENTANTE_LEGAL"].ToString();
            txtCedulaRucRepreLegal.Text = ds.Tables[0].Rows[0]["ID_REPRESENTANTE_LEGAL"].ToString();

            if (ds.Tables[0].Rows[0]["INCLUYE_IVA"].ToString() == "S")
                chkIncluyeIva.Checked = true;
            else
                chkIncluyeIva.Checked = false;
            
            ddlContrato.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_TIPO_CONTRATO"].ToString();
            ddlContrato_SelectedIndexChanged(null, null);
            ddlDepartamento.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
            ddlDepartamento_SelectedIndexChanged(null, null);
            txtFechaContrato.Text = ds.Tables[0].Rows[0]["FECHA_CONTRATO"].ToString();
            ddlPeriodicidad.SelectedValue = ds.Tables[0].Rows[0]["PERIODICIDAD_PAGO"].ToString();
            ddlPeriodicidad_SelectedIndexChanged(null, null);
            txtFechaTerminaContrato.Text = ds.Tables[0].Rows[0]["FECHA_TERMINACION_CONTRATO"].ToString();
            txtTiempoDuracion.Text = ds.Tables[0].Rows[0]["TIEMPO_DURACION"].ToString();
            txtValroAnticipo.Text = ds.Tables[0].Rows[0]["VALOR_ANTICIPO_CONTRATO"].ToString();
            txtValorTotal.Text = ds.Tables[0].Rows[0]["VALOR_TOTAL_CONTRATO"].ToString();
            txtObservaciones.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

            txtAntecedentes.Text = ds.Tables[0].Rows[0]["ANTECEDENTES"].ToString();
            txtObjeto.Text = ds.Tables[0].Rows[0]["OBJETO"].ToString();
            txtFechaInicialPago.Text = ds.Tables[0].Rows[0]["FECINIPAGO"].ToString();
            txtNumeroCuotas.Text = ds.Tables[0].Rows[0]["NUMERO_CUOTAS"].ToString();
            ddlTipoDuracion.Text = ds.Tables[0].Rows[0]["TIEMPO_DURACION_PERIODICIDAD"].ToString();

            //----Detalle Formas de Pago--
            grdFormasPago.DataSource = ds.Tables[1];
            grdFormasPago.DataBind();

            //--Garantias
            dsAdministracionContrato.dtDetalleIngresoContratoDataTable dtDetalle = new dsAdministracionContrato.dtDetalleIngresoContratoDataTable();
            dtDetalle.Merge(ds.Tables[2], true, MissingSchemaAction.Ignore);
            ViewState.Add("detalle", dtDetalle);
            grdDetalle.DataSource = dtDetalle;
            grdDetalle.DataBind();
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

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        string sActiva = "A";

        if (txtCodigoProveedor.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el Código del Proveedor");
            return;
        }

        if (lblCodigoIngreso.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el Código de Contrato.");
            return;
        }

        IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoProveedor.Text + "&NUMERO_OPERACION=" + lblCodigoIngreso.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
        ModalPopupExtender_DOCUFIN.Show();

    }

    r2d2 r = new r2d2();

    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"AdministracionContratosProv\temp\Contratos_" + sIP + ".doc";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }

        sw.Close();

        if (q)
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "Application/msword";
                fic = "temp/" + "Contratos_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }

    protected void cmdImprContratos_Click(object sender, EventArgs e)
    {
        if (ddlTipoContrato.SelectedValue.Equals("1"))
        {
            ImpContrato1();
        }
        if (ddlTipoContrato.SelectedValue.Equals("2"))
        {
            ImpContrato2();
        }
        if (ddlTipoContrato.SelectedValue.Equals("3"))
        {
            ImpContrato3();
        }
        if (ddlTipoContrato.SelectedValue.Equals("4"))
        {
            ImpContrato4();
        }

        if (ddlTipoContrato.SelectedValue.Equals("5"))
        {
            ImpContrato5();
        }

    }



    private void ImpContrato1()
    {
        try
        {
            DateTime fechaActual = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"));
            string sfecha = Convert.ToDateTime(txtFechaContrato.Text).ToString("dddd") + ", " + Convert.ToDateTime(txtFechaContrato.Text).ToString("dd") + " de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("yyyy");

            DateTime fechaTerminaC = Convert.ToDateTime(txtFechaTerminaContrato.Text.ToString());
            string sfechaTerminaC = Convert.ToDateTime(fechaTerminaC).ToString("dddd") + ", " + Convert.ToDateTime(fechaTerminaC).ToString("dd") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("MMMM") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("yyyy");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select abreviado from ACT_DEPARTAMENTOS WHERE dep_codigo =" + txtCodDep.Text, out sError));

            string sAbreviadoDep = d1.Tables[0].Rows[0]["abreviado"].ToString();

            t.fTahoma("");
            t.derecha("");
            t.negrita("   Nro. Contrato: " + sAbreviadoDep + " : "+ lblCodigoIngreso.Text + "-" + Convert.ToDateTime(fechaActual).ToString("yyyy"));
            t.salto();
            t.salto();
            t.fTahoma("");
            t.centro("");
            t.grande("");
            t.negrita("CONTRATO DE SERVICIOS PROFESIONALES");
            t.salto();
            t.salto();

            t.bloque("En la Ciudad de Cuenca, a " +sfecha+ " comparecen a la celebración del presente contrato por una parte la COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp
            + ", legalmente representada por el CPA. María Eugenia León M., a quién para efectos del presente contrato se la denominará como EL CONTRATANTE; y por otra parte comparece "
            + lblNombreProveedor.Text + ", legalmente representada por el señor(a) " + txtNombreRepresentanteLegal.Text + "a quién se la denominará como EL PROFESIONAL; los comparecientes son ecuatorianos, "
            + "domiciliados en la ciudad de Cuenca hábiles para contratar de forma libre y voluntariamente con plena capacidad para obligarse suscriben el presente contrato de publicidad al tenor de las siguientes cláusulas:");

            t.negrita("PRIMERA: ANTECEDENTES.-");
            t.salto();
            t.normal("");
            t.bloque(txtAntecedentes.Text);

            t.negrita("SEGUNDA: OBJETO DEL CONTRATO.-");
            t.salto();
            t.normal("");
            t.bloque(txtObjeto.Text);

            t.negrita("TERCERA: DURACION Y PAUTAJE.- ");
            t.salto();
            t.normal("");
            t.bloque("El presente contrato tiene una duración de " + txtTiempoDuracion.Text + " dias, contados a partir de la suscripción del presente instrumento.");
            t.bloque("La Cooperativa CREA, facilitará a " + txtNombreRepresentanteLegal.Text + ", los spots y cuñas publicitarias elaborados, "
            + "para que sean transmitidos en la forma y espacio señalado en cláusula precedente.");

            t.negrita("CUARTA: VIGENCIA Y ENTREGA.- ");
            t.salto();
            t.normal("");
            t.bloque("Las partes que establecen el contrato tendra vigencia de la suscripcion del presente hasta la fecha de entrega de los "
            + "productos esto hasta el " + sfechaTerminaC + ".");

            t.negrita("QUINTA: HONORARIOS PROFESIONALES.- ");
            t.salto();
            t.normal("");
            t.bloque("La COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp + ", por intermedio de su Representante Legal el CPA. María Eugenia León M. cancelará a "
            + lblNombreProveedor.Text + ", por la publicidad materia del presente contrato el valor de " + txtValorTotal.Text + " dólares americanos, "
            + "valor que no incluye IVA, valor que será cancelado mensualmente contra presentación de factura a entera satisfacción de la cooperativa. ");

            t.negrita("SEXTA: CONTROL DE PAUTAJE.-");
            t.salto();
            t.normal("");
            t.bloque("Se cumplirá con la publicidad de manera estricta, únicamente por circunstancias de fuerza mayor podría "
            + "interrumpirse y tan solo por el tiempo que dure el imprevisto, si esto ocurre se recuperará la publicidad "
            + "en otros horarios u otros espacis radiales. La Cooperativa de Requerir grabaciones del cumplimiento del contrato, podrá solicitarlos cuando creyere conveniente.");


            t.negrita("SÉPTIMA: DECLARACIÓN.-");
            t.salto();
            t.normal("");
            t.bloque("Las partes declaran que el origen de los fondos objeto de este contrato, no proviene de actividades ilícitas, ni "
            + "serán utilizados para financiar actividades tipificadas como delitos en la Ley Orgánica de Prevención, Detección y Erradicación "
            + "de Delitos de Lavado de Activos ni del Financiamiento de Delitos y en el Código Integral Penal.");

            t.bloque("Presentes los comparecientes declaran que aceptan el presente contrato en todas sus partes por venir en seguridad de "
            + "sus respectivos intereses. Leído que fue por las partes contratantes el presente contrato y en aceptación a las cláusulas "
            + "que lo rigen, lo firman por triplicado, todo en el día y fecha antes anotados.\n\n\n");

            t.salto();
            t.negrita("     ___________________________          ___________________________");
            t.salto();
            t.normal("    CPA. María Eugenia León M.                    " + txtNombreRepresentanteLegal.Text);
            t.salto();
            t.normal("     COOPERATIVA CREA                                " + lblNombreProveedor.Text);
            t.salto();

            t.cierra();
            agregarTexto(t.L, false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  EJECUTAR IMPRESION DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  EJECUTAR IMPRESION DOCUMENTO " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImpContrato2()
    {

        try
        {
            DateTime fechaActual = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"));
            string sfecha = Convert.ToDateTime(txtFechaContrato.Text).ToString("dddd") + ", " + Convert.ToDateTime(txtFechaContrato.Text).ToString("dd") + " del mes de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("yyyy");

            DateTime fechaTerminaC = Convert.ToDateTime(txtFechaTerminaContrato.Text.ToString());
            string sfechaTerminaC = Convert.ToDateTime(fechaTerminaC).ToString("dddd") + ", " + Convert.ToDateTime(fechaTerminaC).ToString("dd") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("MMMM") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("yyyy");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet d1 = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select abreviado from ACT_DEPARTAMENTOS WHERE dep_codigo =" + txtCodDep.Text, out sError));

            string sAbreviadoDep = d1.Tables[0].Rows[0]["abreviado"].ToString();
            clsTexto t = new clsTexto();

            t.fTahoma("");
            t.derecha("");
            t.negrita("   Nro. Contrato: " +sAbreviadoDep+" : " + lblCodigoIngreso.Text + "-" + Convert.ToDateTime(fechaActual).ToString("yyyy"));
            t.salto();
            t.salto();
            t.fTahoma("");
            t.centro("");
            t.grande(""); t.negrita("CONTRATO DE OBRA ");
            t.salto();
            t.salto();

            t.bloque("En la ciudad de Cuenca, "+ sfecha + ", comparecen a la celebración del presente contrato, por una parte, la CPA. María Eugenia León M. en calidad de Gerente y Representante Legal "
            + "de la Cooperativa de Ahorro y Crédito " + objUse.SNomEmp + ", con domicilio en la ciudad de Cuenca, provincia del Azuay, en las calles Francisco Moscoso 2-56 y Luis Moreno Mora, a quien en adelante se le denominará como EL CONTRATANTE, "
            + "y por otra parte comparece " +txtNombreRepresentanteLegal.Text + " Representante Legal de " + lblNombreProveedor.Text + ", con RUC. N° " +txtCedulaRucRepreLegal.Text + ", "
            + "a quien para efectos del contrato se le denominará como EL CONTRATISTA.  Los comparecientes de forma conjunta serán denominados como LAS PARTES.");

            t.bloque("Las partes son mayores de edad, hábiles y capaces para contratar y obligarse quienes en forma libre "
            + "y voluntaria acuerdan celebrar el presente contrato al tenor de las siguientes cláusulas.");

            t.negrita("CLAUSULA PRIMERA.- ANTECEDENTES");
            t.salto();
            t.normal("");
            t.bloque(txtAntecedentes.Text);

            t.negrita("CLAUSULA SEGUNDA: OBJETO.-");
            t.salto();
            t.normal("");

            t.bloque(txtObjeto.Text);

            t.bloque("La COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp + ", para el cabal cumplimiento de este contrato, se compromete a brindar todas las "
            + "facilidades para la realización de mencionada obra, en más El CONTRATANTE declara que no existe, ni existirá ningún tipo de relación "
            + "bajo dependencia laboral con EL CONTRATISTA, ni con los obreros que ejecuten la adecuación de las nuevas instalaciones detallada en cláusula anterior, "
            + "ya que los mismos actuarán bajo entera responsabilidad y dependencia del CONTRATISTA.");

            t.negrita("CLAUSULA TERCERA: VALOR DE LA CONTRATACION.-");
            t.salto();
            t.normal("");
            t.bloque("Por la ejecución de la obra materia de este contrato, EL CONTRATANTE, pagará al CONTRATISTA, un valor total  "
            + txtValorTotal.Text + " DOLARES AMERICANOS CON …./100, incluido IVA, mismos que serán cancelados en dos dividendos.");

            t.negrita("CLAUSULA CUARTA: DE LA DURACION DEL CONTRATO.-");
            t.salto();
            t.normal("");
            t.bloque("El presente contrato tendrá una duración de " + txtTiempoDuracion.Text + " " + ddlTipoDuracion.SelectedItem.ToString()
            + "improrrogables, contados desde la fecha de suscripción del presente instrumento, comprometiéndose el CONTRATISTA a indemnizar al "
            + "CONTRATANTE con el . . . . . % por cada día que la obra no sea entregada conforme al tiempo estipulado por las partes en este contrato.");


            t.negrita("CLAUSULA QUINTA: INCUMPLIMIENTO.- ");
            t.salto();
            t.normal("");
            t.bloque("En caso de incumplimiento de lo estipulado en el presente contrato y a sus obligaciones inherentes, "
            + "las partes declaran que podrán dar por terminado el presente instrumento previo acuerdo y constancia escrita a contraparte.");

            t.negrita("CLAUSULA SEXTA: SOLUCIÓN DE CONFLICTOS.-");
            t.salto();
            t.normal("");
            t.bloque("En caso de suscitarse controversias en el desarrollo del presente contrato, las partes declaran que renuncian fuero "
            + "y domicilio y que se sujetan a los Jueces de la ciudad de Cuenca así como al trámite correspondiente.");


            t.negrita("CLAUSULA SEPTIMA: DECLARACIÓN.-");
            t.salto();
            t.normal("");
            t.bloque("Las partes declaran que el origen de los fondos objeto de este contrato, no proviene de actividades ilícitas, "
            + "ni serán utilizados para financiar actividades tipificadas como delitos en la Ley Orgánica de Prevención"
            + ", Detección y Erradicación de Delitos de Lavado de Activos ni del Financiamiento de Delitos y en el Código Integral Penal.");

            t.negrita("CLAUSULA OCTAVA: ACEPTACIÓN.- ");
            t.salto();
            t.normal("");
            t.bloque("Presentes los comparecientes declaran que aceptan el presente contrato en todas sus partes por venir en seguridad "
            + "de sus respectivos intereses.\n\n"

            + "Leído que fue por las partes contratantes el presente contrato y en aceptación "
            + "a las cláusulas que lo rigen, lo firman por triplicado.\n\n");

            t.salto();

            t.negrita("     ___________________________             ___________________________");
            t.salto();
            t.normal("   CPA. María Eugenia León M.                      " + txtNombreRepresentanteLegal.Text);
            t.salto();
            t.normal("     COOPERATIVA CREA                                EL CONTRATISTA");
            t.salto();

            t.cierra();
            agregarTexto(t.L, false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  EJECUTAR IMPRESION DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  EJECUTAR IMPRESION DOCUMENTO " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImpContrato3()
    {
        try
        {
            DateTime fechaActual = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"));
            string sfecha = Convert.ToDateTime(txtFechaContrato.Text).ToString("dddd") + ", " + Convert.ToDateTime(txtFechaContrato.Text).ToString("dd") + " del mes de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("yyyy");

            DateTime fechaTerminaC = Convert.ToDateTime(txtFechaTerminaContrato.Text.ToString());
            string sfechaTerminaC = Convert.ToDateTime(fechaTerminaC).ToString("dddd") + ", " + Convert.ToDateTime(fechaTerminaC).ToString("dd") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("MMMM") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("yyyy");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet d1 = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select abreviado from ACT_DEPARTAMENTOS WHERE dep_codigo =" + txtCodDep.Text, out sError));
            string sAbreviadoDep = d1.Tables[0].Rows[0]["abreviado"].ToString();

            clsTexto t = new clsTexto();

            t.fTahoma("");
            t.derecha("");
            t.negrita("   Nro. Contrato: "+sAbreviadoDep +" : " +lblCodigoIngreso.Text + "-" + Convert.ToDateTime(fechaActual).ToString("yyyy"));
            t.salto();
            t.salto();
            t.fTahoma("");
            t.centro("");
            t.grande(""); t.negrita("CONTRATO DE ARRENDAMIENTO");
            t.salto();
            t.salto();

            t.bloque("En la ciudad de Cuenca, " + sfecha + ", comparecen a la celebración del presente contrato, por una parte, " + " el Señor (a) "
            + "la CPA. María Eugenia León M. en calidad de Gerente y Representante Legal de la Cooperativa de Ahorro y Crédito  " + objUse.SNomEmp
            + ", con domicilio en la ciudad de Cuenca, provincia del Azuay, en las calles Francisco Moscoso 2-56 y Luis Moreno Mora, a quien en adelante se le denominará como  EL ARRENDATARIO, "
            + "y por otra parte comparece " + txtNombreRepresentanteLegal.Text + " con RUC. N° " + txtCedulaRucRepreLegal.Text + ", a quien para efectos del contrato se le denominará como  EL ARRENDADOR."
            + "Los comparecientes de forma conjunta serán denominados como LAS PARTES.");
            t.bloque("LAS PARTES son mayores de edad, hábiles y capaces para contratar y obligarse quienes en forma libre y voluntaria acuerdan celebrar el presente contrato al tenor de las siguientes cláusulas.");

            t.negrita("PRIMERA: ANTECEDENTES.-");
            t.salto();
            t.normal("");

            t.bloque(txtAntecedentes.Text);

            t.negrita("SEGUNDA: OBJETO Y ARRENDAMIENTO.- ");
            t.salto();
            t.normal("");

            t.bloque(txtObjeto.Text);


            t.negrita("CLÁUSULA TERCERA: DESTINO DE ARRIENDO. - ");
            t.salto();
            t.normal("");
            t.bloque("El local que por medio de este instrumento se da en arrendamiento solo podrá destinarse para cumplir con actos de intermediación financiera de la "
            + "COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", prohíbase a destinarlo a cualquier otro objeto que no sea lo expresamente determinado en esta cláusula.\n\n");

            t.negrita("CLÁUSULA CUARTA: CANON DE ARRENDAMIENTO. - ");
            t.salto();
            t.normal("");
            t.bloque("El canon de arrendamiento fijado de común acuerdo entre las partes es ( " + txtValorTotal.Text + "USD ) " + ddlPeriodicidad.SelectedItem.ToString()
            + " mas IVA, pagaderos por adelantado dentro de los cinco primeros días de cada mes.");
            t.bloque("Las partes acuerdan que el arrendatario cancelará al arrendador cada tres años el 10% de incremento en el canon de arrendamiento siempre y cuando las partes estén de acuerdo.");

            t.negrita("CLÁUSULA QUINTA: PAGO DE SERVICIO BÁSICOS.-");
            t.salto();
            t.normal("");
            t.bloque("Las partes de forma libre y voluntaria acuerdan que el Arrendador cancelará de forma mensual el pago del agua mientras que el Arrendatario " 
            + "cancelará de forma mensual el pago de la luz.  En caso que las partes decidieran a futuro renovar "
            + "el presente contrato, éstas deberán suscribir un nuevo contrato a la terminación del presente.");

            t.negrita("CLÁUSULA SEXTA: ACEPTACION. -");
            t.salto();
            t.normal("");
            t.bloque("El Arrendatario, por intermedio de su representante legal, CPA. María Eugenia León M. acepta el canon de arrendamiento "
             + "establecido y estipulado en cláusula precedente.");

            t.bloque("El Arrendatario, no podrá realizar obra alguna que altere o modifique la estructura del departamento o sus pertenencias. "
            + "Cualquier daño,destrucción o deterioro del inmueble y sus pertenencias, siempre y cuando fueren debidos al mal uso de los mismos, "
            + "estarán a cuenta y cargo del arrendatario y no serán responsablesdel daño causado por el paso del tiempo y el desgaste propio de los mismos.");

            t.bloque("Los daños que existieren en el inmueble arrendado  por defectos ya sea de fabricación o de razones ajenas al arrendatario y "
            + "que dificulten su buen vivir, deberán ser reparados de forma inmediata por la parte arrendadora.");

            t.negrita("CLÁUSULA SÉPTIMA: PLAZO Y VIGENCIA. -");
            t.salto();
            t.normal("");
            t.bloque("Las partes libre y voluntariamente estipulan que el plazo de duración del presente contrato de arrendamiento será de " + txtTiempoDuracion.Text
            + " " + ddlTipoDuracion.SelectedItem.ToString() + ", a partir de la fecha de suscripción del mismo.");

            t.negrita("CLÁUSULA OCTAVA: ESTADO DEL LOCAL, MEJORAS Y OTROS GASTOS. -");
            t.salto();
            t.normal("");
            t.bloque("El arrendatario declara que recibe la local materia de este contrato, en buenas condiciones, baterías sanitarias y todas sus instalaciones en buen estado.\n\n"
            + "En el inmueble existe un medidor de energía eléctrica, por lo tanto, por convenio entre las partes, el arrendatario, "
            + "asumirá el pago o la cancelación de los servicios de luz eléctrica y teléfono del inmueble en general.\n\n"
            
            + "El arrendatario podrá hacer modificaciones en el local arrendado previa autorización del arrendador, dicha autorización deberá efectuarse por escrito en constancia de los trabajos a ejecutarse.");


            t.negrita("CLÁUSULA NOVENA: PROHIBICIÓN DE SUBARRENDAMIENTO. -");
            t.salto();
            t.normal("");
            t.bloque("Prohíbase al arrendatario subarrendar o ceder a cualquier título los derechos que le corresponden por este contrato.");

            t.negrita("CLÁUSULA DÉCIMA: CAUSA DE TERMINACIÓN DEL CONTRATO ANTES DEL VENCIMIENTO DEL PLAZO. -");
            t.salto();
            t.normal("");
            t.bloque("El Arrendador podrá dar por terminado este contrato antes del vencimiento del plazo, por las siguientes razones: "
            + "a) Incurrir en mora en el pago de dos o más mensualidades conforme lo establecido en el presente instrumento; "
            + "b) subarrendar u otro modo de cesión de los derechos sobre el bien arrendado.");

            t.negrita("CLÁUSULA DÉCIMA PRIMERA: JURISDICCIÓN Y COMPETENCIA. -");
            t.salto();
            t.normal("");
            t.bloque("En caso de suscitarse alguna controversia en el cumplimiento de lo estipulado en el presente contrato las "
            + "partes declaran que renuncian fuero y domicilio y se sujetan a los Jueces competentes de la ciudad de Cuenca.");

            t.negrita("CLÁUSULA DÉCIMO SEGUNDA: DECLARACIÓN. -");
            t.salto();
            t.normal("");
            t.bloque("Las partes declaran que el origen de los fondos objeto de este contrato, no proviene de actividades ilícitas, "
            + "ni serán utilizados para financiar actividades tipificadas como delitos en la Ley Orgánica de Prevención, Detección y Erradicación "
            + "de Delitos de Lavado de Activos, ni del Financiamiento de Delitos tipificados en el Código Orgánico Integral Penal.");

            
            t.negrita("CLÁUSULA DÉCIMO TERCERA: ACEPTACIÓN. -");
            t.salto();
            t.normal("");
            t.bloque("Los comparecientes declaran que aceptan el presente contrato en todas sus partes por venir en seguridad de sus respectivos intereses.\n\n"
            + "Para constancia y aceptación de todas y cada una de las cláusulas constantes en el presente contrato los comparecientes firman por triplicado.\n\n\n");


            t.bloque("ARRENDADOR 		                     ARRENDATARIO,\n\n\n");
            t.salto();
            t.negrita("     ___________________________          ___________________________");
            t.salto();
            t.normal("       " + txtNombreRepresentanteLegal.Text + "       CPA. María Eugenia León M.");
            t.salto();
            t.normal("  PROPIETARIO                                          GERENTE DE COOPERATIVA CREA ");
            t.salto();
            t.normal("   Cc:   " + txtCedulaRucRepreLegal.Text);
            t.salto();

            t.cierra();
            agregarTexto(t.L, false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  EJECUTAR IMPRESION DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  EJECUTAR IMPRESION DOCUMENTO " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImpContrato4()
    {
        try
        {
            DateTime fechaActual = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"));
            string sfecha = Convert.ToDateTime(txtFechaContrato.Text).ToString("dddd") + ", " + Convert.ToDateTime(txtFechaContrato.Text).ToString("dd") + " de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("MMMM") + " del año " + Convert.ToDateTime(txtFechaContrato.Text).ToString("yyyy");

            DateTime fechaTerminaC = Convert.ToDateTime(txtFechaTerminaContrato.Text.ToString());
            string sfechaTerminaC = Convert.ToDateTime(fechaTerminaC).ToString("dddd") + ", " + Convert.ToDateTime(fechaTerminaC).ToString("dd") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("MMMM") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("yyyy");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet d1 = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select abreviado from ACT_DEPARTAMENTOS WHERE dep_codigo =" + txtCodDep.Text, out sError));
            string sAbreviadoDep = d1.Tables[0].Rows[0]["abreviado"].ToString();

            clsTexto t = new clsTexto();

            t.fTahoma("");
            t.derecha("");
            t.negrita("   Nro. Contrato: "+sAbreviadoDep+" : " + lblCodigoIngreso.Text + "-" + Convert.ToDateTime(fechaActual).ToString("yyyy"));
            t.salto();
            t.salto();
            t.fTahoma("");
            t.centro("");
            t.grande(""); t.negrita("CONTRATO DE PUBLICIDAD");
            t.salto();
            t.salto();

            t.bloque("En la ciudad de Cuenca, " + sfecha + ", comparecen por una parte, comparecen por una parte la COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp
            + ", legalmente representada por la CPA. María Eugenia León M., a quién para efectos del presente contrato se la denominará como "
            + "EL CONTRATANTE;  y por otra parte comparece la Señor (a) " + txtNombreRepresentanteLegal.Text + ", por sus propios derechos a quién "
            + "para efectos del presente contrato se la conocerá como EL CONTRATISTA; a los comparecientes de forma conjunta también se les denominará como LAS PARTES.");

            t.bloque("LAS PARTES son mayores de edad, hábiles y capaces para contratar y obligarse quienes de forma voluntaria suscriben el presente contrato al tenor de las siguientes cláusulas.");

            t.negrita("CLAUSULA PRIMERA.- ANTECEDENTES.-");
            t.salto();
            t.normal("");

            t.bloque(txtAntecedentes.Text);

            t.negrita("CLAUSULA SEGUNDA.- OBJETO DEL CONTRATO.-");
            t.salto();
            t.normal("");

            t.bloque(txtObjeto.Text);

            t.negrita("CLAUSULA TERCERA. PRECIO Y FORMA DE PAGO.-");
            t.salto();
            t.normal("");
            t.bloque("EL CONTRATANTE cancelará a EL CONTRATISTA por la publicidad materia del presente contrato el valor ( "+ txtValorTotal.Text + " USD ) "
            + ", valor que no incluye IVA, valor que será cancelado mensualmente contra presentación de factura a entera satisfacción de la cooperativa.");

            t.negrita("CLAUSULA CUARTA: VIGENCIA Y DURACIÓN.-");
            t.salto();
            t.normal("");
            t.bloque("El presente contrato tiene una duración de " + txtTiempoDuracion.Text + ", contados a partir de la suscripción del presente instrumento.");

            t.negrita("CLAUSULA QUINTA INCUMPLIMIENTO.-");
            t.salto();
            t.normal("");
            t.bloque("Se cumplirá con la publicidad de manera estricta, únicamente por circunstancias de fuerza mayor podría interrumpirse "
            + "y tan solo por el tiempo que dure el imprevisto, si esto ocurre se recuperará la publicidad en otros horarios u otros espacios publicitarios "
            + "bajo entera responsabilidad de LA CONTRATISTA. En caso de incumpimiento de una o parte de las cláusulas del presente contrato, "
            + "EL CONTRATISTA devolverá el dinero entregado por el CONTRATANTE y quedará sin efecto el presente contrato.");

            t.negrita("CLAUSULA SEXTA: CONTROVERSIAS, JURISDICCIÓN Y COMPETENCIA.-");
            t.salto();
            t.normal("");
            t.bloque("En caso de suscitarse discrepancias en la interpretación, cumplimiento o ejecución del presente contrato,las partes renuncian fuero "
            + "y domicilio y se sujetan a los Jueces de la ciudad de Cuenca así como a  las leyes  y trámite pertinentes.");


            t.negrita("CLAUSUAL SÉPTIMA: DECLARACIÓN.-");
            t.salto();
            t.normal("");
            t.bloque("Las partes declaran que el origen de los fondos objeto de este contrato, no proviene de actividades ilícitas, "
            + "ni serán utilizados para financiar actividades tipificadas como delitos en la Ley Orgánica de Prevención, Detección y "
            + "Erradicación de Delitos de Lavado de Activos, ni del Financiamiento de Delitos tipificados en el Código Integral Penal.");

            t.negrita("CLÁUSULA OCTAVA: ACEPTACIÓN.-");
            t.salto();
            t.normal("");
            t.bloque("Los comparecientes declaran que aceptan el presente contrato en todas sus partes por convenir a sus intereses. "
            + "Para constancia y aceptación de todas y cada una de las cláusulas constantes en el presente contrato los comparecientes firman por triplicado.\n\n\n");

            t.salto();
            t.negrita("     ___________________________          ___________________________");
            t.salto();
            t.normal("    CPA. María Eugenia León M.                 " + txtNombreRepresentanteLegal.Text);
            t.salto();
            t.normal("    COOPERATIVA CREA                              CONTRATISTA   ");
            t.salto();

            t.cierra();
            agregarTexto(t.L, false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  EJECUTAR IMPRESION DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  EJECUTAR IMPRESION DOCUMENTO " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ImpContrato5()
    {
        try
        {
            DateTime fechaActual = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy"));
            string sfecha = Convert.ToDateTime(txtFechaContrato.Text).ToString("dddd") + ", " + Convert.ToDateTime(txtFechaContrato.Text).ToString("dd") + " del mes de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaContrato.Text).ToString("yyyy");

            DateTime fechaTerminaC = Convert.ToDateTime(txtFechaTerminaContrato.Text.ToString());
            string sfechaTerminaC = Convert.ToDateTime(fechaTerminaC).ToString("dddd") + ", " + Convert.ToDateTime(fechaTerminaC).ToString("dd") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("MMMM") + " de " + Convert.ToDateTime(fechaTerminaC).ToString("yyyy");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet d1 = ((new clsSolicitudCredito(objGen)).CargarDatosSqlCredito("select abreviado from ACT_DEPARTAMENTOS WHERE dep_codigo =" + txtCodDep.Text, out sError));
            string sAbreviadoDep = d1.Tables[0].Rows[0]["abreviado"].ToString();

            clsTexto t = new clsTexto();

            t.fTahoma("");
            t.derecha("");
            t.negrita("   Nro. Contrato: "+sAbreviadoDep+" : " + lblCodigoIngreso.Text + "-" + Convert.ToDateTime(fechaActual).ToString("yyyy"));
            t.salto();
            t.salto();
            t.fTahoma("");
            t.centro("");
            t.grande("");
            t.negrita("CONTRATO DE ADQUISICION DE PRODUCTOS ENTRE LA COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Y "+ lblNombreProveedor.Text);
            t.salto();
            t.salto();

            t.bloque("En la Ciudad de Cuenca, " + sfecha + " comparecen a la celebración del presente contrato por una parte"
            + ", la CPA. María Eugenia León M., en calidad de Gerente y Representante Legal de la Cooperativa de Ahorro y Crédito " + objUse.SNomEmp
            + ", con domicilio en la ciudad de Cuenca, provincia del Azuay, en las calles Francisco Moscoso 2-56 y Luis Moreno Mora, "
            + "a quien en adelante se le denominará como EL CONTRATANTE, y por otra parte comparece " + txtNombreRepresentanteLegal.Text + " Representante Legal de "
            + lblNombreProveedor.Text + " con RUC. N° " + txtCedulaRucRepreLegal.Text + ", a quien para efectos del contrato se le denominará como EL CONTRATISTA."
            + "Los comparecientes de forma conjunta serán denominados como LAS PARTES.");
            t.bloque("Las partes son mayores de edad, hábiles y capaces para contratar y obligarse quienes en forma libre y voluntaria acuerdan celebrar el presente contrato al tenor de las siguientes cláusulas.");

            t.negrita("CLÁUSULA PRIMERA: ANTECEDENTES ");
            t.salto();
            t.normal("");
            t.bloque(txtAntecedentes.Text);

            t.negrita("CLÁUSULA SEGUNDA: OBJETO DEL CONTRATO");
            t.salto();
            t.normal("");
            t.bloque(txtObjeto.Text);


            t.negrita("TERCERA: PRECIO Y FORMA DE PAGO.-");
            t.salto();
            t.normal("");
            t.bloque("Las partes acuerdan que el valor total del contrato asciende a la suma de ( " + txtValorTotal.Text 
            + " USD ) dólares de los Estados Unidos de Norteamérica y la forma de pago será el 50% como anticipo "
            + "y el 50 % restante el día de la entrega de la totalidad del producto. ");

            t.negrita("CUARTA: VIGENCIA Y ENTREGA. -");
            t.salto();
            t.normal("");
            t.bloque("Las partes establecen que el contrato tendrá vigencia desde la suscripción hasta la fecha de entrega "
            + "final de los productos que será el " + sfechaTerminaC + ".");

            t.bloque("La primera entrega se realizará el día 10 de diciembre del 2018 con la cantidad de dos mil agendas, "
            + "después las entregas se harán de forma semanal hasta completar la totalidad con fecha de finalización el " 
            + sfechaTerminaC + "esto es los productos descargados con personal de su confianza  dentro del lugar de domicilio del CONTRATANTE. ");

            t.bloque("EL CONTRATISTA deberá entregar los productos por los cuales las partes se obligan en la Cooperativa de Ahorro y Crédito " + objUse.SNomEmp
            + ", ubicada en las calles Francisco Moscoso 2-56 y Luis Moreno Mora, de esta ciudad de Cuenca, en los términos descritos el líneas anteriores. "
            + "El CONTRATISTA se compromete a dejar los productos en el lugar señalado de forma íntegra, "
            + "esto es los productos descargados con personal de su confianza  dentro del lugar de domicilio del CONTRATANTE.");

            t.negrita("QUINTA. - INCUMPLIMIENTO: ");
            t.salto();
            t.normal("");
            t.bloque("En caso de incumplimiento de una o parte de las cláusulas del presente contrato, el CONTRATISTA devolverá el anticipo y "
            + "quedará sin efecto el presente contrato, además pagará una multa de forma inmediata al CONTRATANTE por incumplimiento.");

            t.negrita("SEXTA: CONTROVERSIAS. -");
            t.salto();
            t.normal("");
            t.bloque("En caso de suscitarse controversias en la interpretación, cumplimiento y ejecución del presente instrumento, "
            + "LAS PARTES renuncian fuero y domicilio y declaran que a partir de la suscripción del "
            + "presente contrato las partes quedan sujetas a los Jueces de la ciudad de Cuenca y al trámite legal correspondiente.");


            t.negrita("SÉPTIMA: DECLARACIÓN.-");
            t.salto();
            t.normal("");
            t.bloque("Las partes declaran que el origen de los fondos objeto de este contrato, no proviene de actividades ilícitas, ni "
            + "serán utilizados para financiar actividades tipificadas como delitos en la Ley Orgánica de Prevención, Detección y Erradicación "
            + "de Delitos de Lavado de Activos ni del Financiamiento de Delitos y en el Código Integral Penal.");

            t.negrita("OCTAVA: ACEPTACIÓN. -");
            t.salto();
            t.normal("");
            
            t.bloque("Las partes, luego de ser instruidos con el contenido y alcance del pesente contrato y por convernir a sus "
            + "intereses se ratifican en el mismo y firman en unidad de acto en tres ejemplares de igual contenido y valor.\n\n\n");

            t.salto();
            t.negrita("     ___________________________          ___________________________");
            t.salto();
            t.normal("    CPA. María Eugenia León M.                       " + txtNombreRepresentanteLegal.Text);
            t.salto();
            t.normal("     GERENTE GENERAL CREA                      REPRESENTANTE DE " + lblNombreProveedor.Text);
            t.salto();

            t.cierra();
            agregarTexto(t.L, false);
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  EJECUTAR IMPRESION DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  EJECUTAR IMPRESION DOCUMENTO " +ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnGenerarTabla_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError;

            if (txtCodigoPeriodicidad.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede generar la tabla porque no exite la periodicidad...");
                return;
            }

            if (txtNumeroCuotas.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de cuotas para generar la tabla de amortización.");
                return;
            }

            if (txtValorTotal.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tine que ingresar el valor total del contrato para genera la tabla de amortización");
                return;
            }

            string sValdaFecha = (new clsValidacion()).ValidaFecha("1",txtFechaInicialPago.Text,"",out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (txtFechaInicialPago.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la fecha incial de pago para generar la tabla de amortización.");
                return;
            }

            DataSet ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).GenerarTabla(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                            ((objUsario)Session["usuarios"]).SCodigoUser,txtCodigoPeriodicidad.Text,
                                                                                            txtNumeroCuotas.Text, txtValorTotal.Text,txtFechaInicialPago.Text, out sError);
            if (sError.Length == 0)
            {
                grdFormasPago.DataSource = ds.Tables[0];
                grdFormasPago.DataBind();

                TabContainer1.ActiveTabIndex = 1;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GENERAR TABLA DE AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GENERAR TABLA DE AMORTIZACIÓN");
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

      
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GENERAR TABLA DE AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GENERAR TABLA DE AMORTIZACIÓN");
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
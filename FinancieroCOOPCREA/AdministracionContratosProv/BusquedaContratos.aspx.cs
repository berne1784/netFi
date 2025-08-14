using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosAdminContratosProv;
using CapaDeValidacion;
using CapaDeDatosCompras;

public partial class AdministracionContratosProv_BusquedaContratos : System.Web.UI.Page
{
    string sPV_Error, sError;

    string sCodigoOpcion = "tres";
    string sSubCodigo = "ADMINISTRACION_CONTRATOS_PROV";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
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
                    sEtiqueta = "MENSAJE BD : LISTA CONTRATOS GARANTIAS";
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

    private void ListaContratos(string sTipoBusqueda, string sCodigo, string sFechaInicial, string sFechaFinal,
                                out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).BusquedaContratos(sTipoBusqueda, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigo, sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTA CONTRATOS";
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

            sEtiqueta = "Exception :  LISTA CONTRATOS";
            sMensajeError = "Ha ocurrido un error al momento de sacar el listado de los contratos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        pnlProveedor.Enabled = false;
        ddlContratoDepartemento.Enabled = false;
        pnlFechas.Enabled = true;
        txtCodigo.Enabled = false;

        txtCodigoProveedor.Text = null;
        lblProveedor.Text = null;
        txtCodigo.Text = null;
        lblProcesoContrato.Text = null;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "COD")
            txtCodigo.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "PROV")
            pnlProveedor.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "CON" || rblTipoBusqueda.SelectedValue == "DEP")
        {
            ddlContratoDepartemento.Enabled = true;

            if (rblTipoBusqueda.SelectedValue == "CON")
            {
                CargarContratoGarantia(out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlContratoDepartemento.DataValueField = "CODIGO_TIPO_CONTRATO";
                    ddlContratoDepartemento.DataTextField = "DESCRIPCION";

                    ddlContratoDepartemento.DataSource = ds.Tables[0];
                    ddlContratoDepartemento.DataBind();

                    lblProcesoContrato.Text = "Contrato";
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }
            else
            {
                ListDepartamentos(out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlContratoDepartemento.DataValueField = "DEP_CODIGO";
                    ddlContratoDepartemento.DataTextField = "DEP_DESCRIPCION";

                    ddlContratoDepartemento.DataSource = ds.Tables[0];
                    ddlContratoDepartemento.DataBind();

                    lblProcesoContrato.Text = "Proceso";
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }
        }
    }

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                lblProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS DEL PROVEEDOR");
            }
        }
        catch
        {
            lblProveedor.Text = "No Existe el Proveedor";
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sCodigo = "";
        DataSet ds;

        string sValidaFechas = (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
            return;
        }

        if (rblTipoBusqueda.SelectedValue == "COD")
            sCodigo = txtCodigo.Text;

        if (rblTipoBusqueda.SelectedValue == "CON" || rblTipoBusqueda.SelectedValue == "DEP")
            sCodigo = ddlContratoDepartemento.SelectedValue;

        ListaContratos(rblTipoBusqueda.SelectedValue, sCodigo, TxtFechaInicial.Text, txtFechaFinal.Text,
                       out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdContratos.DataSource = ds.Tables[0];
            grdContratos.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void grdContratos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdContratos.Rows.Count; i++)
                    grdContratos.Rows[i].BackColor = System.Drawing.Color.White;
                
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdContratos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdContratos.Rows[index];
                string sCodigoContrato = ((Label)grdContratos.Rows[rowNum].FindControl("lblCodigoContratoSecGRDCON")).Text;
                string sCodigoProveedor = ((Label)grdContratos.Rows[rowNum].FindControl("lblCodigoProveedorSecGRDCON")).Text;

                string sActiva = "I";

                if (sCodigoProveedor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el Código del Proveedor");
                    return;
                }

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoProveedor + "&NUMERO_OPERACION=" + sCodigoContrato + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
                ModalPopupExtender_DOCUFIN.Show();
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de verificar la digitalización..." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea, "Exception :  DIGITALIZACIÓN");
            }
        }
    }
}
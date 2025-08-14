using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosAdministracionTarjetas;
using CapaDeDatosCompras;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using ClosedXML.Excel;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceModel.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdministracionTarjetas_AdminCintasImpresion : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_CINT_IMP";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            TabContainer1.ActiveTabIndex = 0;

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            rblTipoBusquedaBus_SelectedIndexChanged(null, null);

            txtFechaIniInv.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinInv.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            sucursales(out mensajeError, out etiqueta);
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

            listaCintas(out mensajeError, out etiqueta);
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
    }

    #region INVENTARIO INICIAL
    private void listInvInicial(out string sMensajeError, out string sEtiqueta)
    {
        string sError, paramVarchar = "", sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (rblTipoBusqueda.SelectedValue == "PR")
                paramVarchar = txtCodigoProveedor.Text;

            if (rblTipoBusqueda.SelectedValue == "NF")
                paramVarchar = txtEstablecimiento.Text + "-" + txtPuntoEmision.Text + "-" + txtSecuencias.Text;

            DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).listaInvetarioIncial(rblTipoBusqueda.SelectedValue, txtFechaInicial.Text, txtFechaFinal.Text, paramVarchar, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdListaFacturas.DataSource = ds.Tables[0];
                    grdListaFacturas.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA INVENTARIO INICIAL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA INVENTARIO INICIAL";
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

            sEtiqueta = "Exception : LISTA INVENTARIO INICIAL";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        divNumFact.Visible = false;
        divProveedor.Visible = false;
        divFechas.Visible = false;

        txtEstablecimiento.Text = null;
        txtPuntoEmision.Text = null;
        txtSecuencias.Text = null;

        txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "NF")
            divNumFact.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "PR")
            divProveedor.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "FE")
            divFechas.Visible = true;
    }

    protected void txtSecuencias_TextChanged(object sender, EventArgs e)
    {
        txtSecuencias.Text = txtSecuencias.Text.PadLeft(9, '0');
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        listInvInicial(out mensajeError, out etiqueta);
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

    protected void btnCargaDatsoProv_Click(object sender, EventArgs e)
    {
        string sError;

        try
        {
            if (txtCodigoProveedor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del proveedor...");
                return;
            }


            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                lblNombreProveedor.Text = ds.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  NOMBRE PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  NOMBRE PROVEEDOR");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  NOMBRE PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  NOMBRE PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdListaFacturas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACT")).Text;
                string sCodigoProveedor = ((Label)grdListaFacturas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACT")).Text;
                string tipoFactura = ((Label)grdListaFacturas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACT")).Text;

                IframeDOCUPDF.Attributes["src"] = "../Compras/PopupPDFRIDE.aspx?sNumeroFactura=" + sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor + "&tipoFactura=" + tipoFactura;
                ModalPopupExtender_DOCUPDF.Show();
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE CONSULTAS");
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
    #endregion


    #region DISTRIBUCION DE CINTAS
    private void sucursales(out string mensajeError, out string etiqueta)
    {
        string sError = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";

                ddlSucursales.DataSource = ds.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);

                ddlSucursalesBus.DataTextField = "descripcion";
                ddlSucursalesBus.DataValueField = "codigo_sucursal";

                ddlSucursalesBus.DataSource = ds.Tables[0];
                ddlSucursalesBus.DataBind();
            }
            else
            {
                etiqueta = "ERROR: LISTA SUCURSALES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA SUCURSALES";
            mensajeError = "" + ex;
        }
    }

    private void listaCintas(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).tipoCintas(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                ddlTipoCinta.DataTextField = "prod_descripcion";
                ddlTipoCinta.DataValueField = "prod_codigo";

                ddlTipoCinta.DataSource = ds.Tables[0];
                ddlTipoCinta.DataBind();

                ddlTipoCinta_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR: LISTA SUCURSALES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA SUCURSALES";
            mensajeError = "" + ex;
        }
    }

    private void stockCintas(string prodCodigo, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).verificaStock(prodCodigo,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblStockCinta.Text = ds.Tables[0].Rows[0]["STOCK"].ToString();
                    }
                    else
                    {
                        etiqueta = "MENSAJE";
                        mensajeError = "No existe el stock del producto: " + prodCodigo;
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD: STOCK PRODUCTOS";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: STOCK PRODUCTOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: STOCK PRODUCTOS";
            mensajeError = "" + ex;
        }
    }

    private void usuariosDestino(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError = "";

        etiqueta = "";
        mensajeError = "";

        lblCodigoUsuDestino.Text = "";
        lblNombreUsuDestino.Text = "";

        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).obtieneJefeAgencia(ddlSucursales.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblCodigoUsuDestino.Text = ds.Tables[0].Rows[0]["codigo_usuario"].ToString();
                        lblNombreUsuDestino.Text = ds.Tables[0].Rows[0]["nombre_usuario"].ToString();
                    }
                    else
                    {
                        etiqueta = "MENSAJE";
                        mensajeError = "No existe el jefe de agencia de la sucursal: " + ddlSucursales.SelectedValue + " " + ddlSucursales.SelectedItem;
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD: STOCK PRODUCTOS";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: STOCK PRODUCTOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: STOCK PRODUCTOS";
            mensajeError = "" + ex;
        }
    }

    private void listaSolicitudesCintas(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buscaSoliCintasImp(rblTipoBusquedaBus.SelectedValue, ddlSucursalesBus.SelectedValue, txtFechaIniBus.Text, txtFechaFinBus.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDetalleSoliCintas.DataSource = ds.Tables[0];
                    grdDetalleSoliCintas.DataBind();

                    grdTotales.DataSource = ds.Tables[1];
                    grdTotales.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: BUSQUEDA SOLICIUDES CINTAS";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: BUSQUEDA SOLICIUDES CINTAS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: BUSQUEDA SOLICIUDES CINTAS";
            mensajeError = "" + ex;
        }
    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;

        if (txtCodigoSucursal.Text != "0")
        {
            usuariosDestino(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                if (etiqueta == "MENSAJE")
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                }
                else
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
        }
    }

    protected void ddlTipoCinta_SelectedIndexChanged(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        txtCodigoCinta.Text = ddlTipoCinta.SelectedValue;

        stockCintas(txtCodigoCinta.Text, out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            if (mensajeError == "MENSAJE")
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            }
            else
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
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        ddlSucursales.SelectedIndex = 0;
        ddlSucursales_SelectedIndexChanged(null, null);

        ddlTipoCinta.SelectedIndex = 0;
        ddlTipoCinta_SelectedIndexChanged(null, null);

        txtCantidadEntregar.Text = "";
        txtObservaciones.Text = "";

        lblCodigoUsuDestino.Text = "";
        lblNombreUsuDestino.Text = "";

        btnGuardar.Enabled = true;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPv_Error, sError, outPutSumCodigoSolicitud, outPutAdmTarCodigo;

        try
        {
            if (ddlSucursales.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la sucursal");
                return;
            }

            if (lblCodigoUsuDestino.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del usuario destino");
                return;
            }

            if (ddlTipoCinta.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del la cinta.");
                return;
            }

            if (ddlTipoCinta.SelectedValue == "-1")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un tipo de cinta.");
                return;
            }

            if (txtCantidadEntregar.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cantidad de entrega.");
                return;
            }

            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            if (lblStockCinta.Text.Length != 0)
            {
                if (Convert.ToDecimal(lblStockCinta.Text) < Convert.ToDecimal(txtCantidadEntregar.Text))
                {
                    OKMessageBox1.ShowMessage("No existe el stock para generar la solicitud.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe información del stock");
                return;
            }

            if ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).guardaSolicitudCintasImp("GRABAR", ddlSucursales.SelectedValue, lblCodigoUsuDestino.Text, ddlTipoCinta.SelectedValue, txtCantidadEntregar.Text,
                                                                                txtObservaciones.Text, "P", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,  "", "",
                                                                                out outPutSumCodigoSolicitud, out outPutAdmTarCodigo, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                    btnGuardar.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DISTIBUCIÓN CINTAS", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DISTIBUCIÓN CINTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DISTIBUCIÓN CINTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DISTIBUCIÓN CINTAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DISTIBUCIÓN CINTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DISTIBUCIÓN CINTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarConsultas_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        if (rblTipoBusquedaBus.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el tipo de busqueda.");
            return;
        }

        if (rblTipoBusquedaBus.SelectedValue == "SU")
        {
            if (ddlSucursalesBus.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la sucursal");
                return;
            }
        }

        (new clsValidacion()).ValidaFecha("2", txtFechaIniBus.Text, txtFechaFinBus.Text, out mensajeError);
        if (mensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHAS");
            return;
        }

        listaSolicitudesCintas(out mensajeError, out etiqueta);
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

    protected void rblTipoBusquedaBus_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursalesBus.SelectedIndex = 0;

        txtFechaIniBus.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinBus.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        ddlSucursalesBus.Enabled = false;

        if (rblTipoBusquedaBus.SelectedValue == "SU")
            ddlSucursalesBus.Enabled = true;
    }

    protected void btnGeneraExcel_Click(object sender, EventArgs e)
    {
        try
        {
            string mensajeError, sError, sPV_Error;

            if (rblTipoBusquedaBus.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el tipo de busqueda.");
                return;
            }

            if (rblTipoBusquedaBus.SelectedValue == "SU")
            {
                if (ddlSucursalesBus.SelectedValue.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código de la sucursal");
                    return;
                }
            }

            (new clsValidacion()).ValidaFecha("2", txtFechaIniBus.Text, txtFechaFinBus.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHAS");
                return;
            }

            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buscaSoliCintasImp(rblTipoBusquedaBus.SelectedValue, ddlSucursalesBus.SelectedValue, txtFechaIniBus.Text, txtFechaFinBus.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD: EXCEL SOLICIUDES CINTAS");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: EXCEL SOLICIUDES CINTAS");
                return;
            }


            string ruta = @"C:\tempRepCintas";

            string sFile = "Reporte_" + DateTime.Now.Ticks.ToString();

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("REPORTE CINTAS DE IMPRESION");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue("REPORTE CINTAS DE IMPRESIÓN").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "Q" + aux1).Merge();
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());

            aux1 = aux1 + ds.Tables[0].Rows.Count;
            aux1 = aux1 + 2;
            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[1].AsEnumerable());

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(@"" + ruta + "\\"+ sFile + ".xlsx");
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\"+ sFile + ".xlsx", false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaInventario_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).inventarioFinal(txtFechaIniInv.Text, txtFechaFinInv.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtTotCintas.Text = ds.Tables[0].Rows[0]["tot_cintas_distri"].ToString();
                    txtTotCintasCompras.Text = ds.Tables[0].Rows[0]["cintas_comprasdas"].ToString();
                    txtTotNumCintasStock.Text = ds.Tables[0].Rows[0]["cintas_stock"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD: BUSCAR INVENTARIO");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: BUSCAR INVENTARIO");
                return;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR INVENTARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INVENTARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion
}
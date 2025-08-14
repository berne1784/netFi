using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosCompras;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.Diagnostics;
using CapaDeDatos;
using CapaDeDatosAdministracionTarjetas;
using CapaDeDatosSqlServer;
using CapaDeDatosSqlServerConsultasTarjetas;
using System.Drawing.Printing;
using System.Text.RegularExpressions;
using System.Text;
using ClosedXML.Excel;
using System.IO;
using System.Security.Cryptography;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Net;

public partial class AdministracionTarjetas_AdminTarjetasDebito : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_TAR_DEB", CRED_CODIGO = "1";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            TabContainer1.ActiveTabIndex = 0;
            txtNumeroTarjetas.Text = "0";
            txtNumTarjetasLOGIKARD.Text = "0";

            txtFechaIniTranTar.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinTranTar.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaIniInvFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinInvFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaIniStockAg.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinStockAg.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            rblTipoBusqueda_SelectedIndexChanged(null, null);

            obtenerCredSql(out mensajeError, out etiqueta);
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

            listaSucursales(out mensajeError, out etiqueta);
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
    private void obtenerCredSql(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).datosCredenciales(CRED_CODIGO, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    clsSqlServerVarSession objSql = new clsSqlServerVarSession(ds.Tables[0].Rows[0]["cred_usuario"].ToString(),
                                                                               ds.Tables[0].Rows[0]["cred_password"].ToString(),
                                                                               ds.Tables[0].Rows[0]["cred_server"].ToString(),
                                                                               ds.Tables[0].Rows[0]["cre_bd"].ToString());
                    Session.Add("credSql", objSql);
                }
                else
                {
                    etiqueta = "MENSAJE_BD: CREDENCIALES BASE";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: CREDENCIALES BASE";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: CREDENCIALES BASE";
            mensajeError = "" + ex;
        }
    }
    private void listFactTarDeb(string tipoBusqueda, string fechaInicial, string fechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sError, paramVarchar = "", sPV_Error;

        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (tipoBusqueda == "PR")
                paramVarchar = txtCodigoProveedor.Text;

            if (tipoBusqueda == "NF")
                paramVarchar = txtEstablecimiento.Text + "-" + txtPuntoEmision.Text + "-" + txtSecuencias.Text;

            ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).listaFactTarjetasDebito(tipoBusqueda, fechaInicial, fechaFinal, paramVarchar, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA FACTURAS INVENTARIO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA FACTURAS INVENTARIO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA FACTURAS INVENTARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA FACTURAS INVENTARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void datosTarjetasFisicas(string fechaInicial, string fechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select ta.lote, COUNT(ta.lote) numero_tarjetas  
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..Tarjetas ta
                                                                                                                  with(nolock)
                                                                                                                  where ta.Proceso in ('R', 'M') 
                                                                                                                  and ta.Clase_Estado = '0'
                                                                                                                  and ta.FechaIngreso between '" + Convert.ToDateTime(fechaInicial).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(fechaFinal).ToString("yyyy-MM-dd") + @"'
                                                                                                                  and ta.NumIdentificacion != ''
                                                                                                                  GROUP  by ta.lote", out sError));
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTA LOTES";
                sMensajeError = sError;
            }


        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA LOTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA LOTES");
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
        DataSet ds = new DataSet();

        try
        {
            (new clsValidacion()).ValidaFecha("2", "01/01/1900", txtFechaFinal.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA INV.INI.");
                return;
            }

            listFactTarDeb(rblTipoBusqueda.SelectedValue, "01/01/1900", txtFechaFinal.Text, out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                txtNumTarjetasLOGIKARD.Text = "0";
                grdListaFacturas.DataSource = ds.Tables[0];
                grdListaFacturas.DataBind();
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

            ds = null;
            datosTarjetasFisicas(txtFechaInicial.Text, txtFechaFinal.Text, out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                grdTarFisicasCREA.DataSource = ds.Tables[0];
                grdTarFisicasCREA.DataBind();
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: BUSCA INVENTARIO INICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: BUSCA INVENTARIO INICIAL");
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

    protected void grdTarFisicasCREA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //txtNumeroTarjetas.Text = Convert.ToDecimal(Convert.ToDecimal(txtNumeroTarjetas.Text) + Convert.ToDecimal(((Label)e.Row.FindControl("lblNumeroTarGRDTARFI")).Text)).ToString();
        }
    }

    protected void grdListaFacturas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            txtNumeroTarjetas.Text = Convert.ToDecimal(Convert.ToDecimal(txtNumTarjetasLOGIKARD.Text) + Convert.ToDecimal(((Label)e.Row.FindControl("lblCantidadGRDFACT")).Text)).ToString();
            txtNumTarjetasLOGIKARD.Text = "0";// 
        }
    }
    #endregion

    #region TRANSFERENCIA TARJETAS
    private void buscaDatosSucursales(string tipoBusqueda, out DataSet ds, out DataSet ds1, out string sMensajeError, out string sEtiqueta)
    {
        string sError = "", nombreSucursales = "";
        ds = null;
        ds1 = null;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            nombreSucursales = Regex.Replace(ddlSucursales.SelectedItem.Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
            if (nombreSucursales == "Mall del Rio")
                nombreSucursales = "MALLRIO";

            if (nombreSucursales == "Huayna Capac")
                nombreSucursales = "HUAYNACAPAC";

            if (nombreSucursales == "Plataforma Financiera")
                nombreSucursales = "PLATAFORMA FINANCIER";

            if (nombreSucursales == "El Vergel")
                nombreSucursales = "VERGEL";

            if (tipoBusqueda == "-1")
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, lote, count(lote) numero_tarjetas 
                                                                                                                      from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis
                                                                                                                      with(nolock)
                                                                                                                      where FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniTranTar.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinTranTar.Text).ToString("yyyy-MM-dd") + @"'
                                                                                                                      and Tipo = 'Q'
                                                                                                                      group by OficinaDestino, lote
                                                                                                                      order by OficinaDestino", out sError));
            }
            else
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, lote, count(lote) numero_tarjetas 
                                                                                                                      from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis
                                                                                                                      with(nolock)
                                                                                                                      where FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniTranTar.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinTranTar.Text).ToString("yyyy-MM-dd") + @"'
                                                                                                                      and upper(OficinaDestino) = upper('" + nombreSucursales + @"')
                                                                                                                      and Tipo = 'Q'
                                                                                                                      group by OficinaDestino, lote
                                                                                                                      order by OficinaDestino", out sError));
            }

            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTA LOTES SUCURSALES";
                sMensajeError = sError;
                return;
            }

            if (tipoBusqueda == "-1")
            {
                ds1 = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas 
                                                                                                                       from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis
                                                                                                                       with(nolock)
                                                                                                                       where Tipo = 'Q'
                                                                                                                       and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniTranTar.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinTranTar.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                       group by OficinaDestino
                                                                                                                       order by OficinaDestino", out sError));
            }
            else
            {
                ds1 = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas 
                                                                                                                       from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis
                                                                                                                       with(nolock)
                                                                                                                       where Tipo = 'Q'
                                                                                                                       and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniTranTar.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinTranTar.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                       and upper(OficinaDestino) = upper('" + nombreSucursales + @"')
                                                                                                                       group by OficinaDestino
                                                                                                                       order by OficinaDestino", out sError));
            }
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : TOTAL LOTES SUCURSAL";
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

            sEtiqueta = "Exception : LISTA LOTES";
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

    private void listaSucursales(out string mensajeError, out string etiqueta)
    {
        string sError, sPV_Error;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).listaSucursales(((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlSucursales.DataTextField = "descripcion";
                    ddlSucursales.DataValueField = "codigo_sucursal";
                    ddlSucursales.DataSource = dt.Tables[0];
                    ddlSucursales.DataBind();

                    ddlSucursales_SelectedIndexChanged(null, null);

                    ddlSucursalesStock.DataTextField = "descripcion";
                    ddlSucursalesStock.DataValueField = "codigo_sucursal";
                    ddlSucursalesStock.DataSource = dt.Tables[0];
                    ddlSucursalesStock.DataBind();

                    ddlSucursalesStock_SelectedIndexChanged(null, null);
                }
                else
                {
                    etiqueta = "MENSAJE_BD: LISTA SUCURSALES";
                    mensajeError = sError;
                }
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

    protected void btnBuscarTransTar_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;
        DataSet ds, ds1;

        try
        {
            (new clsValidacion()).ValidaFecha("2", txtFechaIniTranTar.Text, txtFechaFinTranTar.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA");
                return;
            }

            buscaDatosSucursales(ddlSucursales.SelectedValue, out ds, out ds1, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                grdLotesSucursales.DataSource = ds.Tables[0];
                grdLotesSucursales.DataBind();

                grdTotalLotesSuc.DataSource = ds1.Tables[0];
                grdTotalLotesSuc.DataBind();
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA TARJETAS TRANSFER.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA TARJETAS TRANSFER.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string PV_Error, sError, mensajeError, etiqueta;
        DataSet ds, ds1;
        try
        {
            (new clsValidacion()).ValidaFecha("2", txtFechaIniTranTar.Text, txtFechaFinTranTar.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA");
                return;
            }

            buscaDatosSucursales(ddlSucursales.SelectedValue, out ds, out ds1, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                string ruta = @"C:\tempRepDesTC";

                string sFile = "Reporte_Transfer_TD_" + DateTime.Now.Ticks.ToString();

                Directory.CreateDirectory(ruta);

                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("DATOS");

                int aux1 = 1;

                worksheet.Cell("A" + aux1).SetValue("TRANSFERECIA DE TARJETAS A LAS AGENCIAS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                aux1++;

                worksheet.Cell("A" + aux1).SetValue("FECHA INICIAL: " + txtFechaIniTranTar.Text).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                aux1++;

                worksheet.Cell("A" + aux1).SetValue("FECHA FINAL: " + txtFechaFinTranTar.Text).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                aux1++;

                worksheet.Cell("A" + aux1).SetValue("SUCURSAL: " + ddlSucursales.SelectedItem).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                aux1++;

                worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
                worksheet.Columns().AdjustToContents();
                aux1++;
                aux1 = aux1 + ds.Tables[0].Rows.Count + 1;

                worksheet.Cell("A" + aux1).SetValue("TOTAL TARJETAS: ").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                aux1++;

                worksheet.Cell("A" + aux1).InsertTable(ds1.Tables[0].AsEnumerable());
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(@"" + ruta + "\\" + sFile + ".xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\" + sFile + ".xlsx", false);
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESCARGA EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESCARGA EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;
    }
    #endregion

    #region INVENTARIO FINAL
    private void buscaTotalTransferOfi(string fechaInicial, string fechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        string sError = "";
        ds = null;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            /*ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select COUNT(lote) lote
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis
                                                                                                                  where Tipo = 'Q'
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(fechaInicial).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(fechaFinal).ToString("yyyy-MM-dd") + "'", out sError));*/

            ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select COUNT(lote) lote 
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis
                                                                                                                  with(nolock)
                                                                                                                  where Tipo = 'Q'
                                                                                                                  and OficinaDestino <> 'FINANCIERO'
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(fechaInicial).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(fechaFinal).ToString("yyyy-MM-dd") + @"'", out sError));

            /*
             * 
             */

            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LOTE TOTAL";
                sMensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: LOTE TOTAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LOTE TOTAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarInvFinal_Click(object sender, EventArgs e)
    {
        DataSet ds;
        string mensajeError, etiqueta;
        double numTarCompradas = 0, numeroTarjetasFinan = 0, numeroTarjetasTrans = 0;
        try
        {
            (new clsValidacion()).ValidaFecha("2", "01/01/1900", txtFechaFinInvFinal.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA INV.FIN.");
                return;
            }

            listFactTarDeb("FE", "01/01/1900", txtFechaFinInvFinal.Text, out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    numTarCompradas += Convert.ToDouble(ds.Tables[0].Rows[i]["CANTIDAD"].ToString());


                txtNumTarCompradas.Text = numTarCompradas.ToString();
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

            /*datosTarjetasFisicas(txtFechaIniInvFinal.Text, txtFechaFinInvFinal.Text, out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    numTarCompradas += Convert.ToDouble(ds.Tables[0].Rows[i]["numero_tarjetas"].ToString());


                txtNumTarCompradas.Text = numTarCompradas.ToString();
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
            }*/

            numeroTarjetasFinan = 0;
            ds = null;
            listFactTarDeb("TF", txtFechaIniInvFinal.Text, txtFechaFinInvFinal.Text, out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    numeroTarjetasFinan += Convert.ToDouble(ds.Tables[0].Rows[i]["CANTIDAD"].ToString());


                txtNumTarFinanciero.Text = numeroTarjetasFinan.ToString();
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

            buscaTotalTransferOfi(txtFechaIniInvFinal.Text, txtFechaFinInvFinal.Text, out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    numeroTarjetasTrans += Convert.ToDouble(ds.Tables[0].Rows[i]["LOTE"].ToString());


                txtNumTarTransOficina.Text = numeroTarjetasTrans.ToString();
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

            txtSaldoTarjetas.Text = Convert.ToDouble(Convert.ToDouble(txtNumTarFinanciero.Text) - Convert.ToDouble(txtNumTarTransOficina.Text)).ToString();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: INVENTARIO FINAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: INVENTARIO FINAL");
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

    #region STOCK TARJEAS AGENCIAS
    protected void btnBuscarStock_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, nombreSucursales, nombreSucSql;

        try
        {
            DataTable dt = new DataTable("STOCK");

            dt.Columns.Add("SUCURSALES");
            dt.Columns.Add("STOCK");
            dt.Columns.Add("SOLICITADAS");
            dt.Columns.Add("ENTREGADAS");
            dt.Columns.Add("PEND_ENTREGAR");
            dt.Columns.Add("ANU_SIN_ENTREGAR");
            dt.Columns.Add("INV_FINAL");

            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).listaSucursales(((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA SUCURSALES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA SUCURSALES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA SUCURSALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //--Cargamos las sucursales
            if (ddlSucursalesStock.SelectedValue == "-1")
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[i]["codigo_sucursal"].ToString() != "-1")
                    {
                        DataRow dw = dt.NewRow();

                        dw["SUCURSALES"] = ds.Tables[0].Rows[i]["descripcion"].ToString();
                        dw["STOCK"] = "0";
                        dw["SOLICITADAS"] = "0";
                        dw["ENTREGADAS"] = "0";
                        dw["PEND_ENTREGAR"] = "0";
                        dw["ANU_SIN_ENTREGAR"] = "0";
                        dw["INV_FINAL"] = "0";

                        dt.Rows.Add(dw);
                    }
                }
            }
            else
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[i]["codigo_sucursal"].ToString() == ddlSucursalesStock.SelectedValue)
                    {
                        DataRow dw = dt.NewRow();

                        dw["SUCURSALES"] = ds.Tables[0].Rows[i]["descripcion"].ToString();
                        dw["STOCK"] = "0";
                        dw["SOLICITADAS"] = "0";
                        dw["ENTREGADAS"] = "0";
                        dw["PEND_ENTREGAR"] = "0";
                        dw["ANU_SIN_ENTREGAR"] = "0";
                        dw["INV_FINAL"] = "0";

                        dt.Rows.Add(dw);
                    }
                }
            }

            DataRow dwTot = dt.NewRow();

            dwTot["SUCURSALES"] = "TOTAL";
            dwTot["STOCK"] = "0";
            dwTot["SOLICITADAS"] = "0";
            dwTot["ENTREGADAS"] = "0";
            dwTot["PEND_ENTREGAR"] = "0";
            dwTot["ANU_SIN_ENTREGAR"] = "0";
            dwTot["INV_FINAL"] = "0";

            dt.Rows.Add(dwTot);

            grdStockSucursales.DataSource = dt;
            grdStockSucursales.DataBind();
            //--

            nombreSucSql = Regex.Replace(ddlSucursalesStock.SelectedItem.Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
            if (nombreSucSql == "Mall del Rio")
                nombreSucSql = "MALLRIO";

            if (nombreSucSql == "Huayna Capac")
                nombreSucSql = "HUAYNACAPAC";

            if (nombreSucSql == "Plataforma Financiera")
                nombreSucSql = "PLATAFORMA FINANCIER";

            if (nombreSucSql == "El Vergel")
                nombreSucSql = "VERGEL";

            #region STOCK
            if (ddlSucursalesStock.SelectedValue == "-1")
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas 
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..Tarjetas
                                                                                                                  where Proceso in ('R')
                                                                                                                  and Estado = '0'
                                                                                                                  group by OficinaDestino
                                                                                                                  order by OficinaDestino;", out sError));
            }
            else
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas 
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..Tarjetas
                                                                                                                  where Proceso in ('R')
                                                                                                                  and Estado = '0'
                                                                                                                  and upper(OficinaDestino) = upper('" + nombreSucSql + @"')
                                                                                                                  group by OficinaDestino
                                                                                                                  order by OficinaDestino;", out sError));
            }
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : STOCK SUCURSALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                nombreSucursales = Regex.Replace(((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
                if (nombreSucursales == "Mall del Rio")
                    nombreSucursales = "MALLRIO";

                if (nombreSucursales == "Huayna Capac")
                    nombreSucursales = "HUAYNACAPAC";

                if (nombreSucursales == "Plataforma Financiera")
                    nombreSucursales = "PLATAFORMA FINANCIER";

                if (nombreSucursales == "El Vergel")
                    nombreSucursales = "VERGEL";

                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    if (nombreSucursales.ToUpper() == ds.Tables[0].Rows[j]["OficinaDestino"].ToString().Trim())
                    {
                        ((Label)grdStockSucursales.Rows[i].FindControl("lblStockGRDSTOCK")).Text = ds.Tables[0].Rows[j]["numero_tarjetas"].ToString();
                    }
                }
            }
            #endregion

            #region SOLICITADAS
            if (ddlSucursalesStock.SelectedValue == "-1")
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis 
                                                                                                                  with(nolock)
                                                                                                                  where Proceso = 'R'  
                                                                                                                  and Tipo in ('P') 
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"'
                                                                                                                  group by OficinaDestino
                                                                                                                  order by OficinaDestino ASC", out sError));
            }
            else
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis 
                                                                                                                  with(nolock)
                                                                                                                  where Proceso = 'R'  
                                                                                                                  and Tipo in ('P') 
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"'
                                                                                                                  and upper(OficinaDestino) = upper('" + nombreSucSql + @"')
                                                                                                                  group by OficinaDestino
                                                                                                                  order by OficinaDestino ASC", out sError));
            }
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : STOCK SOLICITUDES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                nombreSucursales = Regex.Replace(((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
                if (nombreSucursales == "Mall del Rio")
                    nombreSucursales = "MALLRIO";

                if (nombreSucursales == "Huayna Capac")
                    nombreSucursales = "HUAYNACAPAC";

                if (nombreSucursales == "Plataforma Financiera")
                    nombreSucursales = "PLATAFORMA FINANCIER";

                if (nombreSucursales == "El Vergel")
                    nombreSucursales = "VERGEL";

                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    if (nombreSucursales.ToUpper() == ds.Tables[0].Rows[j]["OficinaDestino"].ToString().Trim())
                    {
                        ((Label)grdStockSucursales.Rows[i].FindControl("lblSolicitdasGRDSTOCK")).Text = ds.Tables[0].Rows[j]["numero_tarjetas"].ToString();
                    }
                }
            }
            #endregion

            #region ENTREGADAS
            if (ddlSucursalesStock.SelectedValue == "-1")
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis 
                                                                                                                  with(nolock)
                                                                                                                  where Tipo = 'K' 
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                  group by OficinaDestino
                                                                                                                  order by OficinaDestino ASC", out sError));
            }
            else
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis 
                                                                                                                  with(nolock)
                                                                                                                  where Tipo = 'K' 
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                  and upper(OficinaDestino) = upper('" + nombreSucSql + @"')
                                                                                                                  group by OficinaDestino
                                                                                                                  order by OficinaDestino ASC", out sError));
            }
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : STOCK ENTREGADAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                nombreSucursales = Regex.Replace(((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
                if (nombreSucursales == "Mall del Rio")
                    nombreSucursales = "MALLRIO";

                if (nombreSucursales == "Huayna Capac")
                    nombreSucursales = "HUAYNACAPAC";

                if (nombreSucursales == "Plataforma Financiera")
                    nombreSucursales = "PLATAFORMA FINANCIER";

                if (nombreSucursales == "El Vergel")
                    nombreSucursales = "VERGEL";

                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    if (nombreSucursales.ToUpper() == ds.Tables[0].Rows[j]["OficinaDestino"].ToString().Trim())
                    {
                        ((Label)grdStockSucursales.Rows[i].FindControl("lblEntregadasGRDSTOCK")).Text = ds.Tables[0].Rows[j]["numero_tarjetas"].ToString();
                    }
                }
            }
            #endregion

            #region PENDIENTES POR ENTREGAR
            if (ddlSucursalesStock.SelectedValue == "-1")
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..Tarjetas 
                                                                                                                  with(nolock)
                                                                                                                  where Proceso in ('R', 'M') 
                                                                                                                  and Clase_Estado = '0' 
                                                                                                                  and NumIdentificacion != ''
                                                                                                                  and FechaIngreso between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                  group by OficinaDestino", out sError));
            }
            else
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..Tarjetas 
                                                                                                                  with(nolock)
                                                                                                                  where Proceso in ('R', 'M') 
                                                                                                                  and Clase_Estado = '0' 
                                                                                                                  and NumIdentificacion != ''
                                                                                                                  and FechaIngreso between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                  and upper(OficinaDestino) = upper('" + nombreSucSql + @"')
                                                                                                                  group by OficinaDestino", out sError));
            }
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : STOCK PENDIENTES POR ENTREGAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : STOCK PENDIENTES POR ENTREGAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                nombreSucursales = Regex.Replace(((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
                if (nombreSucursales == "Mall del Rio")
                    nombreSucursales = "MALLRIO";

                if (nombreSucursales == "Huayna Capac")
                    nombreSucursales = "HUAYNACAPAC";

                if (nombreSucursales == "Plataforma Financiera")
                    nombreSucursales = "PLATAFORMA FINANCIER";

                if (nombreSucursales == "El Vergel")
                    nombreSucursales = "VERGEL";

                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    if (nombreSucursales.ToUpper() == ds.Tables[0].Rows[j]["OficinaDestino"].ToString().Trim())
                    {
                        ((Label)grdStockSucursales.Rows[i].FindControl("lblPendEntregaGRDSTOCK")).Text = ds.Tables[0].Rows[j]["numero_tarjetas"].ToString();
                    }
                }
            }
            #endregion

            #region ANULDAS SIN ENTREGAR
            if (ddlSucursalesStock.SelectedValue == "-1")
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis 
                                                                                                                  with(nolock)
                                                                                                                  where Tipo = 'S' 
                                                                                                                  and Proceso in ('R', 'M') 
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                  group by OficinaDestino;", out sError));
            }
            else
            {
                ds = ((new clsSqlServerConsultaTarjetas((clsSqlServerVarSession)Session["credSql"])).CargarDatosSql(@"select OficinaDestino, COUNT(lote) numero_tarjetas
                                                                                                                  from " + ((clsSqlServerVarSession)Session["credSql"]).baseSql + @"..TarjetasHis 
                                                                                                                  with(nolock)
                                                                                                                  where Tipo = 'S' 
                                                                                                                  and Proceso in ('R', 'M') 
                                                                                                                  and FechaIngresoSistema between '" + Convert.ToDateTime(txtFechaIniStockAg.Text).ToString("yyyy-MM-dd") + "' and '" + Convert.ToDateTime(txtFechaFinStockAg.Text).ToString("yyyy-MM-dd") + @"' 
                                                                                                                  and upper(OficinaDestino) = upper('" + nombreSucSql + @"')
                                                                                                                  group by OficinaDestino;", out sError));
            }
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : STOCK PENDIENTES POR ENTREGAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : STOCK PENDIENTES POR ENTREGAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                nombreSucursales = Regex.Replace(((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "");
                if (nombreSucursales == "Mall del Rio")
                    nombreSucursales = "MALLRIO";

                if (nombreSucursales == "Huayna Capac")
                    nombreSucursales = "HUAYNACAPAC";

                if (nombreSucursales == "Plataforma Financiera")
                    nombreSucursales = "PLATAFORMA FINANCIER";

                if (nombreSucursales == "El Vergel")
                    nombreSucursales = "VERGEL";

                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    if (nombreSucursales.ToUpper() == ds.Tables[0].Rows[j]["OficinaDestino"].ToString().Trim())
                    {
                        ((Label)grdStockSucursales.Rows[i].FindControl("lblAnuladasSinEntregaGRDSTOCK")).Text = ds.Tables[0].Rows[j]["numero_tarjetas"].ToString();
                    }
                }
            }
            #endregion

            #region INVENTARIO FINAL
            double entregadas = 0, numTraPendEntre = 0, anuladasSinEnt = 0, totInvFinal = 0,
                   stockTotal = 0, SoliTotal = 0, entreTotal = 0, pendEntregarTotal = 0, anuladasSinEntreTotal = 0, invFinalTotal = 0;
            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                entregadas = Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblEntregadasGRDSTOCK")).Text);
                numTraPendEntre = Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblPendEntregaGRDSTOCK")).Text);
                anuladasSinEnt = Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblAnuladasSinEntregaGRDSTOCK")).Text);

                totInvFinal = entregadas + numTraPendEntre + anuladasSinEnt;

                ((Label)grdStockSucursales.Rows[i].FindControl("lblInventarioFinalGRDSTOCK")).Text = totInvFinal.ToString();

                stockTotal = stockTotal + Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblStockGRDSTOCK")).Text);
                SoliTotal = SoliTotal + Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblSolicitdasGRDSTOCK")).Text);
                entreTotal = entreTotal + Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblEntregadasGRDSTOCK")).Text);
                pendEntregarTotal = pendEntregarTotal + Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblPendEntregaGRDSTOCK")).Text);
                anuladasSinEntreTotal = anuladasSinEntreTotal + Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblAnuladasSinEntregaGRDSTOCK")).Text);
                invFinalTotal = invFinalTotal + Convert.ToDouble(((Label)grdStockSucursales.Rows[i].FindControl("lblInventarioFinalGRDSTOCK")).Text);
            }

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                if (((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text == "TOTAL")
                {
                    ((Label)grdStockSucursales.Rows[i].FindControl("lblStockGRDSTOCK")).Text = stockTotal.ToString();
                    ((Label)grdStockSucursales.Rows[i].FindControl("lblSolicitdasGRDSTOCK")).Text = SoliTotal.ToString();
                    ((Label)grdStockSucursales.Rows[i].FindControl("lblEntregadasGRDSTOCK")).Text = entreTotal.ToString();
                    ((Label)grdStockSucursales.Rows[i].FindControl("lblPendEntregaGRDSTOCK")).Text = pendEntregarTotal.ToString();
                    ((Label)grdStockSucursales.Rows[i].FindControl("lblAnuladasSinEntregaGRDSTOCK")).Text = anuladasSinEntreTotal.ToString();
                    ((Label)grdStockSucursales.Rows[i].FindControl("lblInventarioFinalGRDSTOCK")).Text = invFinalTotal.ToString();
                }
            }
            #endregion
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : STOCK TARJETAS AGENCIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : STOCK TARJETAS AGENCIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlSucursalesStock_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucStock.Text = ddlSucursalesStock.SelectedValue;
    }

    protected void btnImpPDFStockSucursales_Click(object sender, EventArgs e)
    {
        try
        {
            string sucursales;
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = DateTime.Now.Ticks.ToString();
            string fic = r.pathTemp + @"temp\StockTarjetasAgencias_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            //writer.PageEvent = new PDFFooter();

            Doc.Open();

            #region CABECERA
            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
            Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            //**************DATOS CABECERA************************
            PdfPTable DatCab = new PdfPTable(1);
            DatCab.WidthPercentage = 100;
            DatCab.TotalWidth = page.Width - 90;
            DatCab.LockedWidth = true;
            DatCab.HorizontalAlignment = 0;
            float[] widthstDatCred = new float[] { .3f, };
            DatCab.SetWidths(widthstDatCred);
            DatCab.SpacingBefore = 10f;

            //---------------
            PdfPCell celd01 = new PdfPCell(new Phrase("STOCK TARJETAS EN AGENCIAS", LetTitulos));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_CENTER;
            DatCab.AddCell(celd01);
            //---

            //---
            celd01 = new PdfPCell(new Phrase("Fecha Inicial: " + txtFechaIniStockAg.Text, LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);
            //---

            //---
            celd01 = new PdfPCell(new Phrase(" Fecha Final: " + txtFechaFinStockAg.Text, LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);
            //---

            //---
            if (ddlSucursalesStock.SelectedValue == "-1")
                sucursales = "Sucursales: " + ddlSucursalesStock.SelectedItem;
            
            else
                sucursales = "Sucursal: " + ddlSucursalesStock.SelectedItem;


            celd01 = new PdfPCell(new Phrase(sucursales, LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);

            Doc.Add(DatCab);
            #endregion

            #region DETALLE CAB
            Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tDetCab = new PdfPTable(7);
            tDetCab.WidthPercentage = 100;
            tDetCab.TotalWidth = page.Width - 90;
            tDetCab.HorizontalAlignment = 0;
            float[] widthstDetComp = new float[] { .3f, .2f, .2f, .2f, .2f, .2f, .2f, };
            tDetCab.SetWidths(widthstDetComp);
            tDetCab.SpacingBefore = 10f;

            PdfPCell celd1Det = new PdfPCell(new Phrase("Agencias" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Stock" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Solicitadas" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Entregadas" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Nro. Tarjetas Pendientes por Entregar" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Anuladas sin Entrega" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Inv. Final" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            Doc.Add(tDetCab);
            #endregion

            #region DETALLE
            Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f };
            tRecuadro.SetWidths(widthstRecuadro);

            PdfPTable tDetInf = new PdfPTable(7);
            tDetInf.WidthPercentage = 100;
            tDetInf.TotalWidth = page.Width - 90;
            tDetInf.HorizontalAlignment = 0;
            float[] widthstDetInfComp = new float[] { .3f, .2f, .2f, .2f, .2f, .2f, .2f, };
            tDetInf.SetWidths(widthstDetInfComp);

            for (int i = 0; i < grdStockSucursales.Rows.Count; i++)
            {
                PdfPCell celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblAgenciasGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInf.AddCell(celdDet);

                celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblStockGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celdDet);

                celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblSolicitdasGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celdDet);

                celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblEntregadasGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celdDet);

                celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblPendEntregaGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celdDet);

                celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblAnuladasSinEntregaGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celdDet);

                celdDet = new PdfPCell(new Phrase(((Label)grdStockSucursales.Rows[i].FindControl("lblInventarioFinalGRDSTOCK")).Text, LetraContenido));
                celdDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDet.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celdDet);
            }

            PdfPCell celda = new PdfPCell((tDetInf));
            celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celda.HorizontalAlignment = Element.ALIGN_CENTER;
            celda.BorderWidth = 1f;
            tRecuadro.AddCell(celda);

            Doc.Add(tRecuadro);
            #endregion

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR STOCK TARJETAS AGENCIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR STOCK TARJETAS AGENCIAS");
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
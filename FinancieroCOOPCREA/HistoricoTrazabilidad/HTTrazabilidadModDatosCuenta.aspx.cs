using CapaDatosObjetos;
using CapaDeValidacion;
using CapaDeDatos;
using CapaDeDatosHistoTrazabilidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Runtime.Remoting;
using CapaDeDatosSuministros;
using ClosedXML.Excel;
using System.IO;

public partial class HistoricoTrazabilidad_HTTrazabilidadModDatosCuenta : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "HT_MOD_DAT_CTA";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;
            btnGuardarLitas.Enabled = false;
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        pnlFechas.Visible = false;

        ddlTipo.SelectedIndex = 0;
        txtFiltro.Text = "";
        divSocio.Visible = false;
        divGrdBusqueda.Visible = false;
        divListaSocios.Visible = false;

        grdBuscaSocio.DataSource = null;
        grdBuscaSocio.DataBind();

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "CODS")
        {
            divSocio.Visible = true;
            divGrdBusqueda.Visible = true;
        }

        if (rblTipoBusqueda.SelectedValue == "LSTS")
        {
            divListaSocios.Visible = true;
        }
    }

    #region BUSQUEDA DE SOCIOS
    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        string sError;

        if (txtFiltro.Text.Trim().Length > 0)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                if (rnom.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, "0", txtFiltro.Text.ToUpper(), "", ddlTipo.SelectedValue.ToString(), out sError);
                    if (sError.Length == 0)
                    {
                        grdBuscaSocio.DataSource = dt1.Tables[0];
                        grdBuscaSocio.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA SOCIOS NOMBRE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA SOCIOS NOMBRE");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }

                if (rcod.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, txtFiltro.Text, "", "", ddlTipo.SelectedValue.ToString(), out sError);
                    if (sError.Length == 0)
                    {
                        grdBuscaSocio.DataSource = dt1.Tables[0];
                        grdBuscaSocio.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA SOCIOS CODIGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA SOCIOS CODIGO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }

                if (rcedula.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, "0", "", txtFiltro.Text, ddlTipo.SelectedValue.ToString(), out sError);
                    if (sError.Length == 0)
                    {
                        grdBuscaSocio.DataSource = dt1.Tables[0];
                        grdBuscaSocio.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA SOCIOS CÉDULA");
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SOCIOS");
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
            OKMessageBox1.ShowMessage("Tiene que ingresar el nombre o código del socio...");
        }
    }

    protected void grdBuscaSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdBuscaSocio.Rows.Count; i++)
                    grdBuscaSocio.Rows[i].BackColor = System.Drawing.Color.White;

                int numROW = int.Parse(e.CommandArgument.ToString());

                grdBuscaSocio.Rows[numROW].BackColor = System.Drawing.Color.Yellow;


                lblCodigoSocio.Text = ((Label)grdBuscaSocio.Rows[numROW].FindControl("lblCodigoSocioGRDSOC")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SOCIOS");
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

    protected void btnBuscaListaSocios_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        if (txtFiltroBusquedaSocio.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la referencia de busqueda.");
            return;
        }

        listaSocio("BUS",out mensajeError, out etiqueta);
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

    protected void grdCabListaSocios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCabListaSocios.Rows.Count; i++)
                    grdCabListaSocios.Rows[i].BackColor = System.Drawing.Color.White;

                int numROW = int.Parse(e.CommandArgument.ToString());

                grdCabListaSocios.Rows[numROW].BackColor = System.Drawing.Color.Yellow;


                lblCodigoSocio.Text = ((Label)grdCabListaSocios.Rows[numROW].FindControl("lblNumeroListaGRDLSTSOC")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR LISTAS BUSQUEDAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR LISTAS BUSQUEDAS");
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

    protected void rblReporteInfoSocio_SelectedIndexChanged(object sender, EventArgs e)
    {
        rblAppWeb.SelectedValue = null;
        rblReporteAppWeb.SelectedValue = null;
        rblReporteTransferencias.SelectedValue = null;

        lblTipoReporte.Text = rblReporteInfoSocio.SelectedValue;
    }

    protected void rblAppWeb_SelectedIndexChanged(object sender, EventArgs e)
    {
        rblReporteInfoSocio.SelectedValue = null; 
        rblReporteTransferencias.SelectedValue = null;
    }

    protected void rblReporteAppWeb_SelectedIndexChanged(object sender, EventArgs e)
    {
        rblReporteInfoSocio.SelectedValue = null;
        rblReporteTransferencias.SelectedValue = null;

        lblTipoReporte.Text = rblReporteAppWeb.SelectedValue;
    }

    protected void rblReporteTransferencias_SelectedIndexChanged(object sender, EventArgs e)
    {
        rblReporteInfoSocio.SelectedValue = null;
        rblAppWeb.SelectedValue = null;
        rblReporteAppWeb.SelectedValue = null;

        lblTipoReporte.Text = rblReporteTransferencias.SelectedValue;
    }

    protected void brnExportarExcel_Click(object sender, EventArgs e)
    {
        string sPV_Error = "", sError = "";

        try
        {
            DataSet ds = (new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).reporteTrazabilidad(rblTipoBusqueda.SelectedValue,
                                                                                        lblTipoReporte.Text, rblAppWeb.SelectedValue, 
                                                                                        lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text, 
                                                                                        TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    string ruta = @"C:\tempReporteTrazabilidad";
                    string nombreArchivo = "ReporteTrazabilidad_" + DateTime.Now.Ticks;
                    string sFile = "";

                    Directory.CreateDirectory(ruta);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("REPORTE TRANZABILIDAD");

                    int aux1 = 1;

                    worksheet.Cell("A" + aux1).SetValue("REPORTE TRAZABILIDAD").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(@"" + ruta + "\\"+ nombreArchivo + ".xlsx");
                    sFile = @"" + ruta + "\\"+ nombreArchivo + ".xlsx";
                    
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\"+ nombreArchivo + ".xlsx", false);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EXPORTAR EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EXPORTAR EXCEL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EXPORTAR EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : EXPORTAR EXCEL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXPORTAR EXCEL", "" + ex + " MENSAJE_BD: " + sPV_Error + " ERROR: " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXPORTAR EXCEL");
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

    #region LISTA DE BUSQUEDAS
    private void listaSocio(string tabBusqueda, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError, parametroNumber = "0", parametroVarchar = "";
        etiqueta = "";
        mensajeError = "";


        if (tabBusqueda == "BUS")
        {
            try
            {
                if (rblListaBusqueda.SelectedValue == "DES")
                    parametroVarchar = txtFiltroBusquedaSocio.Text;

                if (rblListaBusqueda.SelectedValue == "COD")
                    parametroNumber = txtFiltroBusquedaSocio.Text;

                DataSet ds = (new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).listasSocios(rblListaBusqueda.SelectedValue, parametroNumber, parametroVarchar, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        grdCabListaSocios.DataSource = ds.Tables[0];
                        grdCabListaSocios.DataBind();
                    }
                    else
                    {
                        etiqueta = "MENSAJE_BD : BUSQUEDA LISTA SOCIOS";
                        mensajeError = sPV_Error;
                    }
                }
                else
                {
                    etiqueta = "ERROR : BUSQUEDA LISTA SOCIOS";
                    mensajeError = sError;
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

                etiqueta = "Exception : BUSQUEDA LISTA SOCIOS";
                mensajeError = "" + ex;
            }
        }
        else
        {
            try
            {
                if (rblTipoBusquedaListas.SelectedValue == "DES")
                    parametroVarchar = txtCodBusListas.Text;

                if (rblTipoBusquedaListas.SelectedValue == "COD")
                    parametroNumber = txtCodBusListas.Text;

                DataSet ds = (new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).listasSocios(rblTipoBusquedaListas.SelectedValue, parametroNumber, parametroVarchar, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        grdListaSocios.DataSource = ds.Tables[0];
                        grdListaSocios.DataBind();
                    }
                    else
                    {
                        etiqueta = "MENSAJE_BD : LISTA SOCIOS";
                        mensajeError = sPV_Error;
                    }
                }
                else
                {
                    etiqueta = "ERROR : LISTA SOCIOS";
                    mensajeError = sError;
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

                etiqueta = "Exception : LISTA SOCIOS";
                mensajeError = "" + ex;
            }
        }
    }

    private void listaDetalle(string numeroLista, out string mensajeError, out string etiqueta)
    {
        string sError, sPV_Error;

        etiqueta = "";
        mensajeError = "";
        
        try
        {
            DataSet ds = (new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).listasSocios("DET",numeroLista, "", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDetalleLista.DataSource = ds.Tables[0];
                    grdDetalleLista.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD : DETALLE LISTA";
                    mensajeError = sPV_Error;
                }
            }
            else
            {

                etiqueta = "ERROR : DETALLE LISTA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : DETALLE LISTA";
            mensajeError = "" + ex;
        }
    }

    protected void btnBuscaSocioLista_Click(object sender, EventArgs e)
    {
        string sError;

        if (txtFiltroPersona.Text.Trim().Length > 0)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                if (rbNombre.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, "0", txtFiltroPersona.Text.ToUpper(), "", ddlTipoPersona.SelectedValue.ToString(), out sError);
                    grdSociosBuscaLista.DataSource = dt1.Tables[0];
                    grdSociosBuscaLista.DataBind();
                }

                if (rbCodigo.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, txtFiltroPersona.Text, "", "", ddlTipoPersona.SelectedValue.ToString(), out sError);
                    grdSociosBuscaLista.DataSource = dt1.Tables[0];
                    grdSociosBuscaLista.DataBind();
                }

                if (rbCedula.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, "0", "", txtFiltroPersona.Text, ddlTipoPersona.SelectedValue.ToString(), out sError);
                    grdSociosBuscaLista.DataSource = dt1.Tables[0];
                    grdSociosBuscaLista.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA SOCIOS LISTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SOCIOS LISTA");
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
            OKMessageBox1.ShowMessage("Tiene que ingresar el nombre o código del socio...", "SOCIOS LISTA");
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void btnListaNueva_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            btnGuardarLitas.Enabled = true;
            DataSet ds = (new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).secuenciaLista(out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                        lblNumeroLista.Text = ds.Tables[0].Rows[0]["secuencia"].ToString();
                    else
                    {
                        btnGuardarLitas.Enabled = false;
                        OKMessageBox1.ShowMessage("No existe el número de lista");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : NUEVA LISTA SOCIOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : NUEVA LISTA SOCIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NUEVA LISTA SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NUEVA LISTA SOCIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NUEVA LISTA SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NUEVA LISTA SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarLitas_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError, etiqueta;
        DataTable dt = new DataTable();

        dt.Columns.Add("CODIGO_SOCIO");

        try
        {
            if (lblNumeroLista.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el numero lista");
                return;
            }

            if (txtDescripcionLista.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la descripcion de la lista");
                return;
            }

            for (int i = 0; i < grdSociosBuscaLista.Rows.Count; i++)
            {
                if (((CheckBox)grdSociosBuscaLista.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["CODIGO_SOCIO"] = ((Label)grdSociosBuscaLista.Rows[i].FindControl("lblNumCuentaGRDBUSSOLIST")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccinado ningun socio para la lista.");
                return;
            }

            if ((new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).guardarListaSocios("GRABAR", lblNumeroLista.Text, txtDescripcionLista.Text,((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La lista se guardo exitosamente");

                    listaDetalle(lblAuxNumeroSolicitud.Text.Length == 0 ? "-1" : lblAuxNumeroSolicitud.Text, out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(etiqueta, mensajeError);
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR LISTA SOCIOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR LISTA SOCIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR LISTA SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR LISTA SOCIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR LISTA SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR LISTA SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarListas_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        if (txtCodBusListas.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la referencia de busqueda.");
            return;
        }

        listaSocio("MANT",out mensajeError, out etiqueta);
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

    protected void grdListaSocios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string mensajeError, etiqueta;

            try
            {
                for (int i = 0; i < grdListaSocios.Rows.Count; i++)
                    grdListaSocios.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdListaSocios.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                lblNumeroLista.Text = ((Label)grdListaSocios.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text;
                lblAuxNumeroSolicitud.Text = ((Label)grdListaSocios.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text;

                txtDescripcionLista.Text = ((Label)grdListaSocios.Rows[numRow].FindControl("lblDescripcionGRDLSTSOC")).Text;

                btnGuardarLitas.Enabled = true;

                listaDetalle(((Label)grdListaSocios.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(etiqueta, mensajeError);
                    return;
                }

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA LISTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA LISTA");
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
            string sPV_Error, sError, mensajeError, etiqueta;

            DataTable dt = new DataTable();

            dt.Columns.Add("CODIGO_SOCIO");

            try
            {
                for (int i = 0; i < grdListaSocios.Rows.Count; i++)
                    grdListaSocios.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdListaSocios.Rows[numRow].BackColor = System.Drawing.Color.Red;

                DataRow dw = dt.NewRow();

                dw["CODIGO_SOCIO"] = "-1";

                dt.Rows.Add(dw);

                if ((new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).guardarListaSocios("ELIMINA_L", ((Label)grdListaSocios.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text, "", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, dt, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("El registro se elimino exitosamente");

                        listaDetalle(((Label)grdListaSocios.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text, out mensajeError, out etiqueta);
                        if (mensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(etiqueta, mensajeError);
                            return;
                        }

                        listaSocio("MANT",out mensajeError, out etiqueta);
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
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR REGISTRO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR REGISTRO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR REGISTRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR REGISTRO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR LISTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR LISTA");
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

    protected void grdDetalleLista_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            string sPV_Error, sError, etiqueta, mensajeError;
            DataTable dt = new DataTable();

            dt.Columns.Add("CODIGO_SOCIO");
            try
            {
                for (int i = 0; i < grdDetalleLista.Rows.Count; i++)
                    grdDetalleLista.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdDetalleLista.Rows[numRow].BackColor = System.Drawing.Color.Red;

                DataRow dw = dt.NewRow();

                dw["CODIGO_SOCIO"] = ((Label)grdDetalleLista.Rows[numRow].FindControl("lblCodigoSocioGRDLSTDET")).Text;

                dt.Rows.Add(dw);

                if ((new clsHistoricoTrazabilidad((objGeneral)Session["servidor"])).guardarListaSocios("ELIMINA_S", ((Label)grdDetalleLista.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text, "", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, dt, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("El registro se elimino exitosamente");

                        listaDetalle(((Label)grdDetalleLista.Rows[numRow].FindControl("lblNumeroListaGRDLSTSOC")).Text, out mensajeError, out etiqueta);
                        if (mensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(etiqueta, mensajeError);
                            return;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR REGISTRO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR REGISTRO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR REGISTRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR REGISTRO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR REGISTRO");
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
}
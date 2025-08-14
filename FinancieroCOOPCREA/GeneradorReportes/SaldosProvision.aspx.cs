using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using System.IO;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using CapaDeValidacion;

public partial class SaldosProvision : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SaldosProvision";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack && Request.QueryString["Dir"].ToString().Length != 0)
            {
                lblRuta.Text = null;
                lblRuta.Text = Request.QueryString["Dir"].ToString();

                pnlActivarCuentas.Visible = false;

                btnGuardarCambio.Enabled = false;
            }
        }
        catch (Exception ex)
        { }

        if (!IsPostBack)
        {
            CargarMoneda();
            CargarProducto();
            CargarTiposEstado();

            pnCuadreCartera.Visible = false;
        }
    }

    void CargarMoneda()
    {
        try
        {
            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda("1", out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "codigo_moneda";
                cmbMoneda.DataSource = dt1.Tables[0];
                cmbMoneda.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MONEDA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarProducto()
    {
        try
        {
            DataSet dt = (new CapaDeDatos.clsInformacion((objGeneral)Session["servidor"])).CargarProducto_estcue(((objUsario)Session["usuarios"]).SCodigoUser, txtMoneda.Text, "1", "1", out sError);
            if (sError.Length == 0)
            {
                cmbProducto.DataTextField = "descripcion";
                cmbProducto.DataValueField = "codigo_producto";
                cmbProducto.DataSource = dt.Tables[0];
                cmbProducto.DataBind();

                cmbProducto_SelectedIndexChanged(null, null);
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void CargarTiposEstado()
    {
        try
        {
            DataSet dtSen = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL("SELECT * FROM CAPTA_TIPOS_ESTADOS_CUENTAS where CODIGO_ESTADO<>2", out sError);
            if (sError.Length == 0)
            {
                ddlEstado.DataTextField = "descripcion";
                ddlEstado.DataValueField = "CODIGO_ESTADO";
                ddlEstado.DataSource = dtSen.Tables[0];
                ddlEstado.DataBind();

                ddlEstado_SelectedIndexChanged(null, null);
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPO ESTADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPO ESTADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO ESTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO ESTADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    r2d2 r = new r2d2();
    private void CargarDatos()
    {
        string sMensajes;

        txtNumeroCuenta.Style.Add("display", "none");
        lnkSocio.Style.Add("display", "none");
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSocios(
                    "1", txtMoneda.Text, "1", txtProducto.Text, txtNumeroCuenta.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sError);
        if (sError.Length == 0)
        {
            try
            {
                if (dt.Tables[0].Rows.Count == 0)
                {
                    sMensajes = "Socio no tiene asignado ningua cuenta del producto indicado.. ";
                }
                else
                {
                    txtNombreCuenta.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
                    txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                    txtNombreSucursal.Text = dt.Tables[0].Rows[0]["DESC_SUCURSAL"].ToString();
                    txtCodigoAgencia.Text = dt.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                    txtNombreAgencia.Text = dt.Tables[0].Rows[0]["DESC_AGENCIA"].ToString();
                    try
                    {
                        txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_INICIAL"].ToString());
                    }
                    catch { }
                    txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_FINAL"].ToString());
                    txtCodigoSocio.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                    txtNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                    txtCedulaSocio.Text = dt.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString();
                    txtNombreCuenta1.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
                    txtCedulaBeneficiario.Text = dt.Tables[0].Rows[0]["CUEN_CEDULA_BENE"].ToString();
                    txtNombreBeneficiario.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE_BENE"].ToString();
                    txtNumLibreta.Text = dt.Tables[0].Rows[0]["CUEN_NUMERO_LIBRETA"].ToString();
                    txtCodigoEstado.Text = dt.Tables[0].Rows[0]["CODIGO_ESTADO"].ToString();
                    txtNombreEstado.Text = dt.Tables[0].Rows[0]["DESC_ESTCTA"].ToString();
                    txtDisponible.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString(), ".");
                    txtBloqueado.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString(), ".");
                    txtSaldoTotal.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_TOTAL"].ToString(), ".");
                    txtTotalInicial.Text = "";
                }
            }
            catch
            {
                txtNombreCuenta.Text = "";
                txtCodigoSucursal.Text = "";
                txtNombreSucursal.Text = "";
                txtCodigoAgencia.Text = "";
                txtNombreAgencia.Text = "";
                txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
                txtFechaFinal_CalendarExtender.SelectedDate = DateTime.Today;
                txtCodigoSocio.Text = "";
                txtNombreSocio.Text = "";
                txtCedulaSocio.Text = "";
                txtNombreCuenta1.Text = "";
                txtCedulaBeneficiario.Text = "";
                txtNombreBeneficiario.Text = "";
                txtNumLibreta.Text = "";
                txtCodigoEstado.Text = "";
                txtNombreEstado.Text = "";
                txtDisponible.Text = "";
                txtBloqueado.Text = "";
                txtSaldoTotal.Text = "";
                txtTotalInicial.Text = "";
                btnGuardarCambio.Enabled = false;
            }
            txtNumeroCuenta.Style.Add("display", "");
            lnkSocio.Style.Add("display", "");

            btnGuardarCambio.Enabled = true;
        }
        else
        {

            btnGuardarCambio.Enabled = false;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarCambio()
    {
        try
        {
            string Mensajes, sError, PVError;
            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsInformacion((objGeneral)Session["servidor"])).GuardarCambioEstado(((objUsario)Session["usuarios"]).SCodigoUser, "1", "1", "1",
                                                                                          txtProducto.Text, txtMoneda.Text, txtCodigoSocio.Text, txtNumeroCuenta.Text,
                                                                                          txtCodigoEstado.Text, txtCodEstado.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("El cambio se Realizo Exitosamente...");
                        CargarDatos();
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CAMBIO", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CAMBIO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMBIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CAMBIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMBIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CAMBIO");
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
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR CAMBIO");

        }
    }

    void GenerarArchivoExcel()
    {
        try
        {
            string ruta = @"C:\ReporteSaldosProvision";//Nombre y ruta para crear la carpeta 

            Directory.CreateDirectory(ruta);//Crea la carpeta en la ruta especificada

            DataSet dt = new DataSet();

            dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosSaldosProvision(((objUsario)Session["usuarios"]).SCodigoUser, txtFechaIni.Text, txtFechaFin.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    var workbook = new XLWorkbook();
                    int NumTab = dt.Tables.Count - 1;
                    for (int i = 0; i < dt.Tables.Count - 1; i++)
                    {
                        var ws = workbook.Worksheets.Add("" + dt.Tables[NumTab].Rows[i]["TITULO_PAGINA"]);//Titulo para las hoja de Excel
                        ws.Cell("A1").SetValue(dt.Tables[NumTab].Rows[i]["TITULO_REP"]).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";//Titulo del reporte se coloca en la primera fila de la hoja de Excel
                        ws.Range("A1", "K1").Merge();
                        ws.Cell("A2").InsertTable(dt.Tables[i].AsEnumerable());//Para insertar los datos de las tablas en las hojas de excel Corespondientes
                        ws.Columns().AdjustToContents();
                    }

                    workbook.SaveAs(@"" + ruta + "\\ReportesSaldos.xlsx");
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\ReportesSaldos.xlsx", true);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SALDO PROVISIONAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SALDOS PROVISIONAL");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SALDOS PROVISIONAL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SALDOS PROVISIONAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EL ARCHIVO EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EL ARCHIVO EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarCuadreCartera()
    {
        try
        {
            DateTime date;
            if (!DateTime.TryParseExact(txtFechaCuadre.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                txtFechaFin.Text = null;
                OKMessageBox1.ShowMessage("La Fecha no Tiene el Formato Correcto...(dd/MM/yyyy)");
                return;
            }

            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = new DataSet();

            dt = (new clsReportes((objGeneral)Session["servidor"])).CuadreCartera(((objUsario)Session["usuarios"]).SCodigoUser, txtFechaCuadre.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCuadreCartera.DataSource = dt.Tables[0];
                    grdCuadreCartera.DataBind();
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  CUADRE CARTERA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  CUADRE CARTERA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CUADRE CARTERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CUADRE CARTERA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CUADRE CARTERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CUADRE CARTERA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ExcelCuadreCartera()
    {
        try
        {
            //var workbook = new XLWorkbook();
            //var worksheet = workbook.Worksheets.Add("DATOS");

            string ruta = @"C:\ReporteCuadreCartera";
            string sFile = "";

            DateTime date;
            if (!DateTime.TryParseExact(txtFechaCuadre.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                txtFechaFin.Text = null;
                OKMessageBox1.ShowMessage("La Fecha no Tiene el Formato Correcto...(dd/MM/yyyy)");
                return;
            }

            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = new DataSet();

            dt = (new clsReportes((objGeneral)Session["servidor"])).CuadreCartera(((objUsario)Session["usuarios"]).SCodigoUser, txtFechaCuadre.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    var workbook = new XLWorkbook();
                    int NumTab = dt.Tables.Count - dt.Tables.Count;
                    for (int i = 0; i < dt.Tables.Count - 1; i++)
                    {
                        var ws = workbook.Worksheets.Add("" + dt.Tables[NumTab].Rows[i]["TITULO_PAGINA"]);//Titulo para las hoja de Excel
                        ws.Cell("A1").SetValue(dt.Tables[NumTab].Rows[i]["TITULO_REP"]).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";//Titulo del reporte se coloca en la primera fila de la hoja de Excel
                        ws.Range("A1", "K1").Merge();
                        ws.Cell("A2").InsertTable(dt.Tables[i + 1].AsEnumerable());//Para insertar los datos de las tablas en las hojas de excel Corespondientes
                        ws.Columns().AdjustToContents();
                    }

                    workbook.SaveAs(@"" + ruta + "\\ReporteCuadreFinanciero.xlsx");
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\ReporteCuadreFinanciero.xlsx", true);
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXCEL CUADRE CARTERA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXCEL CUADRE CARTERA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXCEL CUADRE CARTERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXCEL CUADRE CARTERA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL CUADRE CARTERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXCEL CUADRE CARTERA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void NavigationMenu_MenuItemClick(object sender, MenuEventArgs e)
    {
        if (NavigationMenu.SelectedValue == "1")
        {
            pnlReporteProvision.Visible = true;
            pnlActivarCuentas.Visible = false;
            pnCuadreCartera.Visible = false;
            lblNomReporte.Text = NavigationMenu.SelectedItem.Text.ToString();
        }
        if (NavigationMenu.SelectedValue == "2")
        {
            pnlReporteProvision.Visible = false;
            pnCuadreCartera.Visible = false;
            pnlActivarCuentas.Visible = true;
        }

        if (NavigationMenu.SelectedValue == "3")
        {
            pnCuadreCartera.Visible = true;
            pnlActivarCuentas.Visible = false;
            pnlReporteProvision.Visible = false;
        }
    }
    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0)
        {
            DateTime date;
            if (!DateTime.TryParseExact(txtFechaIni.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                txtFechaIni.Text = null;
                OKMessageBox1.ShowMessage("La Fecha Inicial No Tiene el Formato Correcto...(dd/MM/yyyy)");
                return;
            }

            //DateTime date;
            if (!DateTime.TryParseExact(txtFechaFin.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                txtFechaFin.Text = null;
                OKMessageBox1.ShowMessage("La Fecha Final No Tiene el Formato Correcto...(dd/MM/yyyy)");
                return;
            }

            GenerarArchivoExcel();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Fecha Final...");
        }
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        Response.Redirect(lblRuta.Text);
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue;
    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue;
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {

    }
    protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodEstado.Text = ddlEstado.SelectedValue;
    }
    protected void btnGuardarCambio_Click(object sender, EventArgs e)
    {
        GuardarCambio();
    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SaldosProvision.aspx?Dir=" + lblRuta.Text);
    }
    protected void btnExcelCuaCar_Click(object sender, EventArgs e)
    {
        ExcelCuadreCartera();
    }
}
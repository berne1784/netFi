using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using ClosedXML.Excel;
using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_MarcacionRelojBiometrico : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_RELOJ_BIOMETRICO";
    clsCallApiCrea callApi = new clsCallApiCrea();
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    r2d2 r = new r2d2();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sAux;
            obtenerSucursales(out sMensajeError, out sEtiqueta, out sAux);
            if (sAux == "0")
            {
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError + "<br>" + "Existe un error al obtener la sucursal", sEtiqueta);
                    return;
                }
            }
        }

    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {

    }

    protected void Button2_Click(object sender, EventArgs e)
    {

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {

    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtFechaVigIni.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe seleccionar una fecha de inicio");
                return;
            }

            if (txtFechaVigFinal.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe seleccionar una fecha final");
                return;
            }

            DateTime dateDesde = DateTime.Parse(txtFechaVigIni.Text);
            DateTime dateHasta = DateTime.Parse(txtFechaVigFinal.Text);
            int resultadoFecha = DateTime.Compare(dateDesde, dateHasta);

            if (resultadoFecha > 0)
            {
                OKMessageBox1.ShowMessage("Fecha Hasta no puede ser mayor a la fecha de Inicio");
                return;
            }



            string sMensajeError = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsNomina(objGen)).listaMarcacionesRelojBiometrico(txtReferencia.Text, ddlSucursal.SelectedValue.ToString(), txtFechaVigIni.Text, txtFechaVigFinal.Text, out sMensajeError);

            if (dt.Tables[0].Rows.Count <= 0 || dt.Tables.Count <= 0)
            {
                OKMessageBox1.ShowMessage("NO EXISTE DATOS, según los parametros seleccionados", "INFORMACIÓN");
                grdSDTDATOS.DataSource = dt.Tables[0];
                grdSDTDATOS.DataBind();
                return;
            }

            DataTable dtRegistros = new DataTable();
            dtRegistros.Columns.Add(new DataColumn("Sucursal", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Cedula", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Apellidos", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Nombres", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("CodigoEmpleado", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("FechaMarcado", typeof(string)));

            dtRegistros.Columns.Add(new DataColumn("Entrada", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("EntradaReloj", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("SalidaAlmuerzo", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("SalidaAlmuerzoReloj", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("EntradaAlmuerzo", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("EntradaAlmuerzoReloj", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Salida", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("SalidaReloj", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion5", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion6", typeof(string)));
            /*dtRegistros.Columns.Add(new DataColumn("Marcacion7", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion8", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion9", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion10", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion11", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion12", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion13", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion14", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion15", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion16", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion17", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion18", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion19", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marcacion20", typeof(string)));*/


            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {

                DataRow drow = dtRegistros.NewRow();

                drow["Sucursal"] = dt.Tables[0].Rows[i]["NOMBRE_SUCURSAL"].ToString();
                drow["Cedula"] = dt.Tables[0].Rows[i]["CEDULA"].ToString();
                drow["Apellidos"] = dt.Tables[0].Rows[i]["APELLIDO"].ToString();
                drow["Nombres"] = dt.Tables[0].Rows[i]["NOMBRE"].ToString();
                drow["CodigoEmpleado"] = dt.Tables[0].Rows[i]["CODIGO_EMPLEADO"].ToString();
                drow["FechaMarcado"] = dt.Tables[0].Rows[i]["DIA"].ToString();

                drow["Entrada"] = dt.Tables[0].Rows[i]["ENTRADA"].ToString();
                drow["EntradaReloj"] = dt.Tables[0].Rows[i]["ENTRADA_RELOJ"].ToString();
                drow["SalidaAlmuerzo"] = dt.Tables[0].Rows[i]["SALIDA_ALMUERZO"].ToString();
                drow["SalidaAlmuerzoReloj"] = dt.Tables[0].Rows[i]["SALIDA_ALMUERZO_RELOJ"].ToString();
                drow["EntradaAlmuerzo"] = dt.Tables[0].Rows[i]["ENTRADA_ALMUERZO"].ToString();
                drow["EntradaAlmuerzoReloj"] = dt.Tables[0].Rows[i]["ENTRADA_ALMUERZO_RELOJ"].ToString();
                drow["Salida"] = dt.Tables[0].Rows[i]["SALIDA"].ToString();
                drow["SalidaReloj"] = dt.Tables[0].Rows[i]["SALIDA_RELOJ"].ToString();
                drow["marcacion5"] = dt.Tables[0].Rows[i]["MARCACION5"].ToString();
                drow["marcacion6"] = dt.Tables[0].Rows[i]["MARCACION6"].ToString();
                /*drow["marcacion7"] = dt.Tables[0].Rows[i]["MARCACION7"].ToString();
                drow["marcacion8"] = dt.Tables[0].Rows[i]["MARCACION8"].ToString();
                drow["marcacion9"] = dt.Tables[0].Rows[i]["MARCACION9"].ToString();
                drow["marcacion10"] = dt.Tables[0].Rows[i]["MARCACION10"].ToString();
                drow["marcacion11"] = dt.Tables[0].Rows[i]["MARCACION11"].ToString();
                drow["marcacion12"] = dt.Tables[0].Rows[i]["MARCACION12"].ToString();
                drow["marcacion13"] = dt.Tables[0].Rows[i]["MARCACION13"].ToString();
                drow["marcacion14"] = dt.Tables[0].Rows[i]["MARCACION14"].ToString();
                drow["marcacion15"] = dt.Tables[0].Rows[i]["MARCACION15"].ToString();
                drow["marcacion16"] = dt.Tables[0].Rows[i]["MARCACION16"].ToString();
                drow["marcacion17"] = dt.Tables[0].Rows[i]["MARCACION17"].ToString();
                drow["marcacion18"] = dt.Tables[0].Rows[i]["MARCACION18"].ToString();
                drow["marcacion19"] = dt.Tables[0].Rows[i]["MARCACION19"].ToString();
                drow["marcacion20"] = dt.Tables[0].Rows[i]["MARCACION20"].ToString();*/

                dtRegistros.Rows.Add(drow);

                grdSDTDATOS.DataSource = dtRegistros;
                grdSDTDATOS.DataBind();
            }


        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reloj Biometrico");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void obtenerSucursales(out string sMensajeError, out string sEtiqueta, out string sAux)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";
        sAux = "0";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsNomina(objGen)).listadoSucursales("1", out sMensajeError);

            if (sMensajeError.Length == 0)
            {
                ddlSucursal.DataValueField = "codigo_sucursal";
                ddlSucursal.DataTextField = "descripcion";
                ddlSucursal.DataSource = dt.Tables[0];
                ddlSucursal.DataBind();
                ddlSucursal_SelectedIndexChanged(null, null);
            }
            else
            {
                sError = "ERROR: CARGAR SUCURSALES";
                sMensajeError = sError;
            }


        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            sAux = "1";
            sEtiqueta = "Exception : APERTURA CAJA";
            sMensajeError = "INFORMAR AL SISTEMA";
            log.Error("Ha ocurrido un error al momento de recuperar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reloj Biometrico");
        }

    }

    protected void btnNuevo_Click1(object sender, EventArgs e)
    {
        Response.Redirect("MarcacionRelojBiometrico.aspx");
    }

    protected void grdSDTDATOS_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnExportPdf_Click(object sender, EventArgs e)
    {
        getObtienePdfMicroServicio();
    }

    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        DateTime dateDesde = DateTime.Parse(txtFechaVigIni.Text);
        DateTime dateHasta = DateTime.Parse(txtFechaVigFinal.Text);

        string cambioFechaInicio = dateDesde.ToString("yyyy-MM-dd");
        string cambioFechaFinal = dateHasta.ToString("yyyy-MM-dd");


        DataSet ds = new DataSet();
        try
        {
            string sMensajeError = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            ds = (new clsNomina(objGen)).listaMarcacionesRelojBiometrico(txtReferencia.Text, ddlSucursal.SelectedValue.ToString(), txtFechaVigIni.Text, txtFechaVigFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REPORTE MARCACIONES DE RELOJ BIOMETRICO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL I02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrincipal, am1;
            ZipFile zipArchivosMarcacion = new ZipFile();

            rutaPrincipal = @"C:\ReportesMarcaciones";
            Directory.CreateDirectory(rutaPrincipal);

            string subrutaMarcacion = @"" + rutaPrincipal + "\\RelojBiometricoExcel";
            Directory.CreateDirectory(subrutaMarcacion);

            var mprincipal = new XLWorkbook();
            mprincipal.Worksheets.Add(ds.Tables[0]);
            am1 = subrutaMarcacion + "\\reporte_" + cambioFechaFinal + ".xlsx";
            mprincipal.SaveAs(subrutaMarcacion + "\\reporte_" + cambioFechaFinal + ".xlsx");

            zipArchivosMarcacion.AddFile(am1, "");


            zipArchivosMarcacion.Save(subrutaMarcacion + ".zip");


            if (Directory.Exists(subrutaMarcacion))
            {
                Directory.Delete(subrutaMarcacion, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subrutaMarcacion + ".zip");


        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de genrar archivo EXCEL la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reloj Biometrico");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE MARCACIONES RELOJ BIOMETRICO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE MARCACIONES DE RELOJ BIOMETRICO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void getObtienePdfMicroServicio()
    {
        clsRespuestasMicroJSON respuestaSalida = null;

        DateTime dateDesde = DateTime.Parse(txtFechaVigIni.Text);
        DateTime dateHasta = DateTime.Parse(txtFechaVigFinal.Text);

        string cambioFechaInicio = dateDesde.ToString("yyyy-MM-dd");
        string cambioFechaFinal = dateHasta.ToString("yyyy-MM-dd");

        string retornDocumento = @"C:/tmpo/reporte_" + cambioFechaFinal + ".pdf";
        try
        {

            string parametros = "{\"header\":" +
                                    "{\"NOMBRE_REPORTE\":" + "\"HorasMarcaciones\"" +
                                     ",\"NOMBRE_PDF\":" + "\"HorasMarcaciones\"" +
                                     ",\"DIRECTORIO_REPORTE\":" + "\"/home/marcaciones-relojes/reporte/\"" +
                                     ",\"GUARDAR_PDF\":" + "NO" +
                                     ",\"DIRECTORIO_GUARDAR_PDF\":" + "\"/home/marcaciones-relojes/reporte/\"" +
                                     ",\"RETORNAR_BASE64\":" + "SI" +
                                    "}," +
                                  "\"body\":" +
                                       "{\"FECHA_INICIAL\":" + "\"" + cambioFechaInicio + "\"" +
                                       ",\"FECHA_FINAL\":" + "\"" + cambioFechaFinal + "\"" +
                                       ",\"CODIGO_MARCACION\":" + "\"%" + txtReferencia.Text + "%\"" +
                                       ",\"CODIGO_SUCURSAL\":" + "\"" + ddlSucursal.SelectedValue + "\"" +
                                      "}" +
                               "}";

            string extremeUrl = callApi.getURLMicroServicios("pdfgeneration/generation");

            clsRespuestasMicroJSON movimiento = callApi.ConsultMethodPostMicro(extremeUrl, parametros, out respuestaSalida);

            string valor = movimiento.data.PDF_BASE64;

            using (System.IO.FileStream stream = System.IO.File.Create(retornDocumento))
            {
                System.Byte[] byteArray = System.Convert.FromBase64String(valor);
                stream.Write(byteArray, 0, byteArray.Length);
            }


            ZipFile zipArchivosMarcacion = new ZipFile();

            string rutaPrincipal = @"C:\ReportesMarcaciones";
            Directory.CreateDirectory(rutaPrincipal);

            string subrutaMarcacion = @"" + rutaPrincipal + "\\RelojBiometricoPdf";
            Directory.CreateDirectory(subrutaMarcacion);

            zipArchivosMarcacion.AddFile(retornDocumento, "");


            zipArchivosMarcacion.Save(subrutaMarcacion + ".zip");


            if (Directory.Exists(subrutaMarcacion))
            {
                Directory.Delete(subrutaMarcacion, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subrutaMarcacion + ".zip");

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de genrar archivo PDF con microservicios. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reloj Biometrico");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE MARCACIONES RELOJ BIOMETRICO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE MARCACIONES DE RELOJ BIOMETRICO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSDTDATOS_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /*if (e.Row.RowType == DataControlRowType.DataRow) 
        {
            string valorHoraEntrada = DataBinder.Eval(e.Row.DataItem,"Entrada").ToString();
            string valorHoraRegistro = DataBinder.Eval(e.Row.DataItem, "EntradaReloj").ToString();

            string valorHoraAlmuerzo = DataBinder.Eval(e.Row.DataItem, "EntradaAlmuerzo").ToString();
            string valorHoraAlmerzoRegistro = DataBinder.Eval(e.Row.DataItem, "EntradaAlmuerzoReloj").ToString();

            if (valorHoraRegistro.CompareTo(valorHoraEntrada) > 0) 
            {
                e.Row.Cells[7].BackColor = System.Drawing.Color.Red;
            }
        }*/
    }
}
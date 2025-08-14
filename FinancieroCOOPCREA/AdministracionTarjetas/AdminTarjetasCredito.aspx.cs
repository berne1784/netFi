using CapaDeDatosAdministracionTarjetas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeValidacion;
using ClosedXML.Excel;
using System.IO;

public partial class AdministracionTarjetas_AdminTarjetasCredito : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_TAR_CRED";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtModelo.Text = "MASTERCARD";
        }
    }

    private void sucursales(out string mensajeError, out string etiqueta)
    {
        string PV_Error, sError = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            txtInvIncial.Text = "0";
            txtInvFinal.Text = "0";

            (new clsValidacion()).ValidaFecha("1", txtFechaFinal.Text, "", out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA");
                return;
            }

            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).distribucionTarjetasTC("01/04/2021", txtFechaFinal.Text, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    txtInvIncial.Text = ds.Tables[1].Rows[0]["inventario_inicial"].ToString();
                    txtInvFinal.Text = ds.Tables[1].Rows[0]["inventario_final"].ToString();

                    grdInventarioTC.DataSource = ds.Tables[0];
                    grdInventarioTC.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: CONSULTA INFORMACIÓN";
                    mensajeError = PV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: CONSULTA INFORMACIÓN";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: CONSULTA INFORMACIÓN";
            mensajeError = "" + ex;
        }
    }

    protected void btnConsultas_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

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
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string PV_Error, sError, mensajeError;

        try
        {
            (new clsValidacion()).ValidaFecha("1", txtFechaFinal.Text, "", out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA");
                return;
            }

            DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).distribucionTarjetasTC("01/01/1900", txtFechaFinal.Text, out PV_Error, out sError));
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    string ruta = @"C:\tempRepDesTC";

                    string sFile = "Reporte_Distribucion_TC_" + DateTime.Now.Ticks.ToString();

                    Directory.CreateDirectory(ruta);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("DATOS");

                    int aux1 = 1;

                    worksheet.Cell("A" + aux1).SetValue("DISTRIBUCION DE TARJETAS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("INVENTARIO INICIAL: " + ds.Tables[1].Rows[0]["inventario_inicial"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("INVENTARIO FINAL: " + ds.Tables[1].Rows[0]["inventario_final"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(@"" + ruta + "\\" + sFile + ".xlsx");

                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\" + sFile + ".xlsx", false);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DESCARGA EXCEL", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DESCARGA EXCEL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DESCARGA EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DESCARGA EXCEL");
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
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using SmartXLS;
using CapaDeDatosCompras;
using System.IO;
using ClosedXML.Excel;

public partial class Suministros_SumKardexSuministros : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_KARDEX";
    decimal grdTotalUnit = 0, grdTotalCostunit = 0, grdTotalCostTotal = 0, grdCantTotIng = 0, grdCostUnidIng = 0, grdTotIng = 0,
               grdCantEgres=0, grdCantTotEgres = 0, grdCostUnidEgres = 0, grdTotEgres = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtNombreSumiIni.Enabled = false;
            txtNombreSumiFin.Enabled = false;

            Sucursales(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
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
    }

    public void Sucursales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursalInicial.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursalInicial.DataTextField = "DESCRIPCION";

                ddlSucursalInicial.DataSource = ds.Tables[0];
                ddlSucursalInicial.DataBind();

                ddlSucursalFinal.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursalFinal.DataTextField = "DESCRIPCION";

                ddlSucursalFinal.DataSource = ds.Tables[0];
                ddlSucursalFinal.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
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

            sEtiqueta = "Exception : Exception SUCURSALES";
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void Kardex(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).KardexSuministros(txtSuministroIni.Text,txtSuministroFin.Text,
                                                                               ddlSucursalInicial.SelectedValue,ddlSucursalFinal.SelectedValue,
                                                                               TxtFechaInicial.Text,txtFechaFinal.Text,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ViewState.Add("grillaDet", ds.Tables[1]);
                    dtlKardex.DataSource = ds.Tables[0];
                    dtlKardex.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : INFORMACIÓN KARDEX";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : INFORMACIÓN KARDEX";
                sMensajeError = sError;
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

            sEtiqueta = "Exception :  INFORMACIÓN KARDEX";
           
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

    public void DatosProducto(string sCodigoProducto, out string sNonbreProducto,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sNonbreProducto = "";

        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).p_obtiene_producto(sCodigoProducto, "", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    sNonbreProducto = ds.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe ningun suministro con el código ingresado...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS PRODUCTO";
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

            sEtiqueta = "Exception : DATOS PRODUCTO";
           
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

    private void BindGrid(GridView GridView, int questionId)
    {
        DataTable dt = (DataTable)ViewState["grillaDet"];
        EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                             in dt.AsEnumerable()
                                                             where order.Field<decimal>("secuencia_cab") == questionId
                                                             select order;

        grdTotalUnit = 0;
        grdTotalCostunit = 0;
        grdTotalCostTotal = 0;
        //Ingresos
        grdCantTotIng = 0;
        grdCostUnidIng = 0;
        grdTotIng = 0;
        //Egresos
        grdCantEgres = 0;
        grdCostUnidEgres = 0;
        grdCantTotEgres = 0;

        DataView view = queryAllCustomers.AsDataView();
        GridView.DataSource = view;
        GridView.DataBind();
    }

    protected void btnBuscaSumiIni_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupSumListaSuministros.aspx?codigo=hidCodSI&nombre=hidNomSI");
        ModalPopupExtender1.OnCancelScript = "CancelarSUM()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkaySUM('SUMINI')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaSumiFin_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupSumListaSuministros.aspx?codigo=hidCodSF&nombre=hidNomSF");
        ModalPopupExtender1.OnCancelScript = "CancelarSUM()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkaySUM('SUMFIN')";
        ModalPopupExtender1.Show();
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (txtSuministroIni.Text.Length == 0 || txtSuministroFin.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene Ingresar el código del sumnistro inicial y final...");
            return;
        }

        if (ddlSucursalInicial.SelectedValue.Length == 0 || ddlSucursalFinal.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código de la sucursal inicial o final....");
            return;
        }

        string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
        if(sMensajeError.Length!=0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        Kardex(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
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

    protected void dtlKardex_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        GridView gridResponses = (GridView)e.Item.FindControl("grdKardexDet");
        BindGrid(gridResponses, int.Parse(((Label)e.Item.FindControl("lblSecuenciaDL")).Text));
    }

    protected void grdKardexDet_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Ingresos
            try
            {
                grdCantTotIng += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ing_cantidad"));
            }
            catch { }
            try
            {
                grdCostUnidIng += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ing_costo_unit"));
            }
            catch { }
            try
            {
                grdTotIng += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "ing_costo_total"));
            }
            catch { }
            //Egresos
            try
            {
                grdCantEgres += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "egr_cantidad"));
            }
            catch { }
            try
            {
                grdCostUnidEgres += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "egr_costo_unit"));
            }
            catch { }
            try
            {
                grdCantTotEgres += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "egr_costo_total"));
            }
            catch { }
            //Totales
            //try
            //{
            //    grdTotalUnit += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "sal_cantidad"));
            //}
            //catch { }
            //try
            //{
            //    grdTotalCostunit += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "sal_costo_unit"));
            //}
            //catch { }
            //try
            //{
            //    grdTotalCostTotal += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "sal_costo_total"));
            //}
            //catch { }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            //Ingresos
            ((Label)e.Row.FindControl("LblCantIngresos")).Text = grdCantTotIng.ToString();
            ((Label)e.Row.FindControl("LblCostIng")).Text = grdCostUnidIng.ToString();
            ((Label)e.Row.FindControl("LblTotIng")).Text = grdTotIng.ToString();
            //Egresos
            ((Label)e.Row.FindControl("LblCantEgresos")).Text = grdCantEgres.ToString();
            ((Label)e.Row.FindControl("LblCostoEgr")).Text = grdCostUnidEgres.ToString();
            ((Label)e.Row.FindControl("LblTotEgr")).Text = grdCantTotEgres.ToString();
            //Total
            //((Label)e.Row.FindControl("lblTotalCant")).Text = grdTotalUnit.ToString();
            //((Label)e.Row.FindControl("lblTotalCostUnit")).Text = grdTotalCostunit.ToString();
            //((Label)e.Row.FindControl("lblTotalCostTotalSal")).Text = grdTotalCostTotal.ToString();
        }
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        try
        {
            if (txtSuministroIni.Text.Length == 0 || txtSuministroFin.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene Ingresar el código del sumnistro inicial y final...");
                return;
            }

            if (ddlSucursalInicial.SelectedValue.Length == 0 || ddlSucursalFinal.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la sucursal inicial o final....");
                return;
            }

            string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).KardexSuministros(txtSuministroIni.Text, txtSuministroFin.Text,
                                                                               ddlSucursalInicial.SelectedValue, ddlSucursalFinal.SelectedValue,
                                                                               TxtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXCEL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXCEL");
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
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXCEL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataTable dtp = new DataTable();
            dtp.Columns.Add("# Transa.");
            dtp.Columns.Add("Fecha");
            dtp.Columns.Add("Descripción Movimiento");
            dtp.Columns.Add("Cant.Ing.");
            dtp.Columns.Add("Cost.Unit.Ing.");
            dtp.Columns.Add("Cost.Total.Ing.");
            dtp.Columns.Add("Cant.Erg.");
            dtp.Columns.Add("Cost.Unit.Erg.");
            dtp.Columns.Add("Cost.Total.Erg.");
            dtp.Columns.Add("Cant.Sal.");
            dtp.Columns.Add("Cost.Unit.Sal.");
            dtp.Columns.Add("Cost.Total.Sal.");

            DataRow dw = dtp.NewRow();

            dw["# Transa."] = "#0751C4";
            dw["Fecha"] = "#0751C4";
            dw["Descripción Movimiento"] = "#0751C4";
            dw["Cant.Ing."] = "#0099FF";
            dw["Cost.Unit.Ing."] = "#0099FF";
            dw["Cost.Total.Ing."] = "#0099FF";
            dw["Cant.Erg."] = "#FF9999";
            dw["Cost.Unit.Erg."] = "#FF9999";
            dw["Cost.Total.Erg."] = "#FF9999";
            dw["Cant.Sal."] = "#99FF66";
            dw["Cost.Unit.Sal."] = "#99FF66";
            dw["Cost.Total.Sal."] = "#99FF66";

            dtp.Rows.Add(dw);

            string ruta = @"C:\temKardexSuministros";
            string subruta = @"" + ruta + "\\Kardex";
            Directory.CreateDirectory(subruta);

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook(XLEventTracking.Disabled);
            var worksheet = workbook.Worksheets.Add("KARDEX");

            int aux1 = 1, aux2 = 0;

            worksheet.Cell("A" + aux1).SetValue("KARDEX DE SUMINISTROS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            aux1++;

            worksheet.Cell("A" + aux1).SetValue("Suministro Incial: " + txtSuministroIni.Text + " " + txtNombreSumiIni.Text).Style.Font.SetFontSize(10).Font.SetItalic(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            aux1++;

            worksheet.Cell("A" + aux1).SetValue("Suministro Final: " + txtSuministroFin.Text + " " + txtNombreSumiFin.Text ).Style.Font.SetFontSize(10).Font.SetItalic(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            aux1++;

            worksheet.Cell("A" + aux1).SetValue("Sucursal Inicial: " + ddlSucursalInicial.SelectedItem + "      Sucursal Final: " + ddlSucursalFinal.SelectedItem).Style.Font.SetFontSize(10).Font.SetItalic(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            aux1++;

            worksheet.Cell("A" + aux1).SetValue("Fecha Inicial: " + TxtFechaInicial.Text + "      Fecha Final: " + txtFechaFinal.Text).Style.Font.SetFontSize(10).Font.SetItalic(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            aux1++;
            aux1++;

            decimal dCant = 0, dCantUni = 0, dCantTotal = 0,
                    dCantE = 0, sCostoUniE = 0, dCostoTotE = 0;

            int sNumeroColumnaIniCab =1, sNumeroColumnaIniCab2=6, sNumeroColumnaIni = 1, sNumeroColumnaIniDet=1;
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string sNombreColumnaIniCab1 = (new clsValidacion().RetornaColumnNameExcel(sNumeroColumnaIniCab));

                worksheet.Cell(sNombreColumnaIniCab1 + aux1).SetValue("Producto: " + ds.Tables[0].Rows[i]["producto"].ToString()).Style.Font.SetFontSize(10).
                                                            Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);//--.Fill.BackgroundColor = XLColor.YellowProcess;

                aux1++;
                worksheet.Cell(sNombreColumnaIniCab1 + aux1).SetValue("Sucursal: " + ds.Tables[0].Rows[i]["sucursal"].ToString()).Style.Font.SetFontSize(10).
                                                            Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                aux1--;
                string sNombreColumnaIniCab2 = (new clsValidacion().RetornaColumnNameExcel(sNumeroColumnaIniCab2));

                worksheet.Cell(sNombreColumnaIniCab2 + aux1).SetValue("Saldo Cantidad: " + ds.Tables[0].Rows[i]["sal_cantidad"].ToString()).Style.Font.SetFontSize(10).
                                                            Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                aux1++;
                worksheet.Cell(sNombreColumnaIniCab2 + aux1).SetValue("Saldo Unitario: " + ds.Tables[0].Rows[i]["sal_costo_unit"].ToString()).Style.Font.SetFontSize(10).
                                                            Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                aux1++;
                worksheet.Cell(sNombreColumnaIniCab2 + aux1).SetValue("SALDO TOTAL: " + ds.Tables[0].Rows[i]["sal_costo_total"].ToString()).Style.Font.SetFontSize(10).
                                                            Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                aux1++;
                aux2 = aux1;
                for (int k = 0; k < dtp.Columns.Count; k++)
                {
                    string sNombreColumnaIni = (new clsValidacion().RetornaColumnNameExcel(sNumeroColumnaIni));
                    var Columnas = worksheet.Column(sNombreColumnaIni).Width = dtp.Columns[k].ToString().Length + 5;
                    worksheet.Cell(sNombreColumnaIni + aux1).SetValue(dtp.Columns[k].ToString()).Style.Font.SetFontSize(10).Font.SetFontColor(XLColor.White).
                                                            Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                                            Fill.BackgroundColor = XLColor.FromHtml(dtp.Rows[0][k].ToString());
                    sNumeroColumnaIni++;
                }
                sNumeroColumnaIni = 1;
                aux1++;


                int codigo = Convert.ToInt16(ds.Tables[0].Rows[i]["secuencia"].ToString());
                DataTable dt1 = ds.Tables[1];
                EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                            in dt1.AsEnumerable()
                                                                     where order.Field<decimal>("secuencia_cab") == codigo
                                                                     select order;

                dCant = 0;
                dCantUni = 0;
                dCantTotal = 0;

                dCantE = 0;
                sCostoUniE = 0;
                dCostoTotE = 0;

                DataView view = queryAllCustomers.AsDataView();

                DataTable dtpDet = new DataTable();
                dtpDet.Columns.Add("# Transa.");
                dtpDet.Columns.Add("Fecha");
                dtpDet.Columns.Add("Descripción Movimiento");
                dtpDet.Columns.Add("Cant.Ing.");
                dtpDet.Columns.Add("Cost.Unit.Ing.");
                dtpDet.Columns.Add("Cost.Total.Ing.");
                dtpDet.Columns.Add("Cant.Erg.");
                dtpDet.Columns.Add("Cost.Unit.Erg.");
                dtpDet.Columns.Add("Cost.Total.Erg.");
                dtpDet.Columns.Add("Cant.Sal.");
                dtpDet.Columns.Add("Cost.Unit.Sal.");
                dtpDet.Columns.Add("Cost.Total.Sal.");

                foreach (DataRowView drv in view)
                {
                    dCant += Convert.ToDecimal(drv["ing_cantidad"].ToString().Length == 0 ? "0" : drv["ing_cantidad"].ToString());
                    dCantUni += Convert.ToDecimal(drv["ing_costo_unit"].ToString().Length == 0 ? "0" : drv["ing_costo_unit"].ToString());
                    dCantTotal += Convert.ToDecimal(drv["ing_costo_total"].ToString().Length == 0 ? "0" : drv["ing_costo_total"].ToString());

                    dCantE += Convert.ToDecimal(drv["egr_cantidad"].ToString().Length == 0 ? "0" : drv["egr_cantidad"].ToString());
                    sCostoUniE += Convert.ToDecimal(drv["egr_costo_unit"].ToString().Length == 0 ? "0" : drv["egr_costo_unit"].ToString());
                    dCostoTotE += Convert.ToDecimal(drv["egr_costo_total"].ToString().Length == 0 ? "0" : drv["egr_costo_total"].ToString());

                    dtpDet.Rows.Add(drv["num_tran"].ToString(),
                                Convert.ToDateTime(drv["trans_fecha"].ToString()).ToShortDateString(),
                                 drv["descripcion"].ToString(),
                                 
                                 drv["ing_cantidad"].ToString(),
                                 drv["ing_costo_unit"].ToString(),
                                 drv["ing_costo_total"].ToString(),
                                 
                                 drv["egr_cantidad"].ToString(),
                                 drv["egr_costo_unit"].ToString(),
                                 drv["egr_costo_total"].ToString(),
                                 
                                 drv["sal_cantidad"].ToString(),
                                 drv["sal_costo_unit"].ToString(),
                                 drv["sal_costo_total"].ToString());
                }
                dtpDet.Rows.Add("", "", "TOTAL==>>", dCant, dCantUni, dCantTotal, dCantE, sCostoUniE, dCostoTotE, "", "", "");
                worksheet.Cell("A" + (aux1)).Value = dtpDet.AsEnumerable();
               
                aux1 = aux1 + dtpDet.Rows.Count;

                aux1++;
                aux1++;
                aux1++;
            }

            workbook.SaveAs(subruta + "\\Kardex.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\Kardex.xlsx");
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnCargaDescripProdIni_Click(object sender, EventArgs e)
    {
        string sNombreProducto, sMensajeError, sEtiqueta;
        
        DatosProducto(txtSuministroIni.Text, out sNombreProducto, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            txtNombreSumiIni.Text = sNombreProducto;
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

    protected void btnCargarDescripcionProdFin_Click(object sender, EventArgs e)
    {
        string sNombreProducto, sMensajeError, sEtiqueta;

        DatosProducto(txtSuministroFin.Text, out sNombreProducto, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            txtNombreSumiFin.Text = sNombreProducto;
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumKardexSuministros.aspx");
    }
}
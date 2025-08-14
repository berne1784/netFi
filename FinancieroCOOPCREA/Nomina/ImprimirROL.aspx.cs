using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using System.IO.Ports;
using CapaDeValidacion;

public partial class Nomina_ImprimirROL : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    string sCodigoForma = "VENT DOCU VENT";
    const string CODIGO_OPCION = "NOM_IMPRESION_ROL";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();

        if (!IsPostBack)
        {
            string sMensaje, sEtiqueta;

            ListarTiposRoles(out sMensaje, out sEtiqueta);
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

            rblTipoRol_SelectedIndexChanged(null, null);

            pnlImpresion.Visible = false;
        }
    }

    clsTexto t = new clsTexto();

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);


            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }
    r2d2 r = new r2d2();
    private void agregarTexto(List<string> L)
    {
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    //quitar comentario para probar en impresion texto..
    /*private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        //string fic = @"tmpo\gecla_" + sIP + ".txt";
        string fic = r.pathTemp + @"temp\ImpTab_" + sIP + ".txt";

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

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }*/


    public void ListarTiposRoles(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTiposRoles(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdTipoRol.DataSource = ds.Tables[0];
                grdTipoRol.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO TIPO ROL";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO TIPO ROL";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void ListadoRolEmpl(string rol)
    {

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTiposRolEmp(rol, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                grdTipoEmpleado.DataSource = ds.Tables[0];
                grdTipoEmpleado.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR ROL EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR ROL EMPLEADO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ROL EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ROL EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }
    protected void grdTipoRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTipoRol.Rows.Count; i++)
                    grdTipoRol.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string tipoRol = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblTipoRolGRDTIPOROL")).Text;

                txtFechaRol.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblFechaRolGeneraGRDTIPOROL")).Text;
                lblDias.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblDiasGRDTIPOROL")).Text;
                
                //int daysInJuly = System.DateTime.DaysInMonth(2019, 2);


                /*DateTime sFechaVencimiento;
                int NumDiasPlazo = int.Parse(lblDias.Text);
                string sFechaReg = Convert.ToDateTime(txtFechaRol.Text).ToString("dd/MM/yyyy");
                sFechaVencimiento = Convert.ToDateTime(sFechaReg).AddDays(NumDiasPlazo);

                txtFechaRol.Text = Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy");*/

                lblTipoRol.Text = tipoRol;

                ListadoRolEmpl(tipoRol);


                grdRubros.DataSource = null;
                grdRubros.DataBind();
            }
            catch (Exception ex)
            {
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO DE ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO DE ROL");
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

    public void ListadoRubrosXRol(string rol)
    {

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarRubrosXTipoRol(rol, out sError);

            if (sError.Length == 0)
            {
                grdRubros.DataSource = ds.Tables[0];
                grdRubros.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RUBROS POR ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR RUBROS POR ROL");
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
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RUBROS POR ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR RUBROS POR ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    //*****DESCARGAR A EXCEL E IMPRIME A MATRICIAL*** 
    void DatosROL()
    {
        try
        {
            if (rblTipoRol.SelectedValue == "G")
            {
                txtCodigoEmpInicial.Text = "0";
                txtCodigoEmpFinal.Text = "0";
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).RecuperaROLImprimir(lblTipoRol.Text, lblCodTipoEmpl.Text, txtFechaRol.Text,
                                                                                              rblTipoRol.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                              ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                              txtObservaciones.Text, lblNombreTablaROL.Text, txtCodigoEmpInicial.Text,txtCodigoEmpFinal.Text,out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    if (rblTipoRol.SelectedValue == "G")//************Imprime el ROL General
                    {
                        string ruta = @"C:\ImprimirROL";                        

                        string sFile = "";                        

                        Directory.CreateDirectory(ruta);

                        var workbook = new XLWorkbook();
                        var worksheet = workbook.Worksheets.Add("ROL");

                        int aux1 = 1;

                        worksheet.Cell("D" + aux1).SetValue("CREA LDTA").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                        worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                        aux1++;


                        worksheet.Cell("D" + aux1).SetValue("ROL DE PAGOS GENERAL").Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                        worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                        aux1++;

                        worksheet.Cell("D" + aux1).SetValue("Fecha: " + txtFechaRol.Text).Style.Font.SetFontSize(10).Font.SetBold(true).Font.FontName = "Arial";
                        worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                        aux1++;

                        worksheet.Cell("D" + aux1).SetValue("Observaciones: " + txtObservaciones.Text).Style.Font.SetFontSize(10).Font.SetBold(true).Font.FontName = "Arial";
                        worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                        aux1++;

                        int posTotal = (ds.Tables[1].Rows.Count + 1) + aux1;
                        int posSumaIni = aux1 + 1;
                        int possig = posSumaIni + 1;
                        int posSumaFin = ds.Tables[1].Rows.Count + aux1;

                        string ColumnWidth, ColumnName, sCelda, ColSumIni, Col2SumFin, ColumnaFinal;
                        int CW = 0;
                        int cab = 0;
                        int Columnas1 = ds.Tables[1].Columns.Count;

                        for (int k = 0; k < ds.Tables[1].Columns.Count; k++)
                        {
                            CW = k + 1;
                            ColumnWidth = RetornaColumnName(CW);
                            var Columnas = worksheet.Column(ColumnWidth).Width = ds.Tables[1].Columns[k].ToString().Length + 5;
                            //cabecera[cab] = tab2.Columns[k].ToString();
                            worksheet.Cell(aux1, 1 + k).SetValue(ds.Tables[1].Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                            cab++;
                        }

                        //***********************INSERTA LOS DATOS*************************************
                        worksheet.Cell("A" + (aux1 + 1)).Value = ds.Tables[1].AsEnumerable();


                        int aux3 = 1, ColSuma = 12;
                        int NumColumnas = ds.Tables[1].Columns.Count - 11;
                        for (int i = 0; i < NumColumnas; i++)
                        {
                            ColumnName = RetornaColumnName(ColSuma);

                            sCelda = ColumnName + posTotal;
                            ColSumIni = ColumnName + posSumaIni;
                            Col2SumFin = ColumnName + posSumaFin;
                            worksheet.Cell(sCelda).SetFormulaA1("=SUBTOTAL(9," + ColSumIni + ":" + Col2SumFin + ")").InsertCellsAfter(ColSuma);

                            aux3++;
                            ColSuma++;
                        }


                        ColumnaFinal = RetornaColumnName(ds.Tables[1].Columns.Count);
                        worksheet.Range("A" + posTotal, ColumnaFinal + posTotal).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetVertical(XLAlignmentVerticalValues.Justify).
                                                                                          Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                        worksheet.Cell(posTotal, 1).SetValue("TOTALES: ");

                        workbook.SaveAs(@"" + ruta + "\\ROL.xlsx");
                        sFile = @"" + ruta + "\\ROL.xlsx";

                        Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\ROL.xlsx", false);
                    }
                    else
                    {
                        objUsario obj = (objUsario)Session["usuarios"];

                        string s;
                        List<string> L = new List<string>();

                        try
                        {
                            string sNumeroIdentificacion;
                            int aux1 = 0;
                            sNumeroIdentificacion = ds.Tables[1].Rows[0]["numero_identificacion"].ToString();

                            for (int i = aux1; i < ds.Tables[1].Rows.Count; i++)
                            {
                                DataSet dsDE, dsD;
                                
                                try
                                {
                                    objGeneral objGen = (objGeneral)Session["servidor"];
                                    objUsario objUse = (objUsario)Session["usuarios"];

                                    dsDE = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                                    if (sError.Length != 0)
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN DE LA EMPRESA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN DE LA EMPRESA");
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
                             
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DE LA EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DE LA EMPRESA");
                                        return;
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                        return;
                                    }
                                }

                                string sLugar = "";

                                string sDireccionSucursal;
                                try
                                {
                                    objGeneral objGen = (objGeneral)Session["servidor"];
                                    objUsario objUse = (objUsario)Session["usuarios"];

                                    dsD = ((new clsInformacion(objGen)).CargarDatosSql("select max(direccion) direccion from sifv_sucursales where codigo_sucursal=" + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
                                    if (sError.Length == 0)
                                    {
                                        sDireccionSucursal = dsD.Tables[0].Rows[0]["direccion"].ToString();
                                    }
                                    else
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DIRECCION SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DIRECCION SUCURSAL");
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
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIRECCION SUCURSAL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIRECCION SUCURSAL");
                                        return;
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                        return;
                                    }
                                }

                                t.fConsolas("");
                                
                                string ESC = "0x1B"; //ESC byte in hex notation
                                string NewLine = "0x0A";

                                s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
                                L.Add(s);
                                s = ESC + "!" + "0x04"; //LETRA CONDENSADA
                                L.Add(s);

                                s = ESC + "0x6C"; //justificar texto
                                L.Add(s);

                                s = ("                          " + ((objUsario)Session["usuarios"]).SNomEmp);
                                L.Add(s);

                                s = ("                          " + "RUC: " + dsDE.Tables[0].Rows[0]["RUC"].ToString());
                                L.Add(s);

                                s = ("                            " + "ROL INDIVIDUAL");
                                L.Add(s);

                                s = ("Telefono: " + dsDE.Tables[0].Rows[0]["TELEFONO"].ToString());
                                L.Add(s);

                                s = ("Direccion: " + sDireccionSucursal.PadRight(50).PadRight(50));
                                L.Add(s);

                                s = ("CONTRIBUYENTE ESPECIAL Resolución " + dsDE.Tables[0].Rows[0]["resol_contrib_especial"].ToString());
                                L.Add(s);

                                s = ("Empleado:   " + ds.Tables[1].Rows[i]["empleado"].ToString() + "     CI/RUC: " + ds.Tables[1].Rows[i]["numero_identificacion"].ToString());
                                L.Add(s);

                                s = ("Fecha del Rol: " + txtFechaRol.Text);
                                L.Add(s);

                                s = ("                          DETALLE DEL ROL");
                                L.Add(s);

                                s = ("__________________________________________________________________");
                                L.Add(s);

                                s = ("|  RUB.COD.           DESCRIPCION                       VALOR    |");
                                L.Add(s);

                                s = ("|____________ ________________________________________ __________|");
                                L.Add(s);

                                for (int j = aux1; j < ds.Tables[1].Rows.Count; j++)
                                {
                                    if (ds.Tables[1].Rows[j]["numero_identificacion"].ToString() == sNumeroIdentificacion)
                                    {
                                        if (ds.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T" || ds.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                                        {
                                            s = "";
                                            L.Add(s);
                                        }


                                        s = "|";
                                        s += ds.Tables[1].Rows[j]["rub_codigo"].ToString().Length > (int)12 ? ds.Tables[1].Rows[j]["rub_codigo"].ToString().Substring(0, 12).PadRight(12) : ds.Tables[1].Rows[j]["rub_codigo"].ToString().PadRight(12);
                                        s += "|";
                                        s += ds.Tables[1].Rows[j]["rub_descripcion"].ToString().Length > (int)40 ? ds.Tables[1].Rows[j]["rub_descripcion"].ToString().Substring(0, 40).PadRight(40) : ds.Tables[1].Rows[j]["rub_descripcion"].ToString().PadRight(40);
                                        s += "|";
                                        string sValor = "";
                                        sValor = ds.Tables[1].Rows[j]["valor"].ToString();
                                        sValor = sValor.PadLeft(10, ' ');
                                        //s += ds.Tables[1].Rows[j]["valor"].ToString().Length > (int)10 ? ds.Tables[1].Rows[j]["valor"].ToString().Substring(0, 10).PadRight(10).PadLeft(10,'*') : ds.Tables[1].Rows[j]["valor"].ToString().PadRight(10).PadLeft(10,'*');
                                        s += sValor.Length > (int)10 ? sValor.Substring(0, 10).PadRight(10) : sValor.PadRight(10);
                                        s += "|";
                                        L.Add(s);

                                        if (ds.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T")
                                        {
                                            s = "                                                       __________";
                                            L.Add(s);
                                        }

                                        if (ds.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                                        {
                                            s = "                                                       ==========";
                                            L.Add(s);
                                        }

                                        if (ds.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T" || ds.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                                        {
                                            s = "";
                                            L.Add(s);
                                        }
                                    }
                                    else
                                    {
                                        sNumeroIdentificacion = ds.Tables[1].Rows[j]["numero_identificacion"].ToString();
                                        aux1 = j;
                                        i = j;
                                        break;
                                    }

                                    if (ds.Tables[1].Rows.Count - 1 == j)
                                    {
                                        aux1 = ds.Tables[1].Rows.Count;
                                        i = ds.Tables[1].Rows.Count - 1;
                                    }
                                }

                                

                                s = ("|____________ ________________________________________ __________|");
                                L.Add(s);

                                s = "";
                                L.Add(s);

                                s = "Observaciones: " + txtObservaciones.Text;
                                L.Add(s);

                                s = ("Fecha de Impresion: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
                                L.Add(s);

                                s = "";
                                L.Add(s);

                                s = "";
                                L.Add(s);

                                s = ("              __________________________");
                                L.Add(s);
                                s = ("                 RECIBI CONFORME");
                                L.Add(s);
                               
                                s = "";
                                L.Add(s);

                                s = ("    ");
                                L.Add(s);

                                s = ("    ");
                                L.Add(s);
                                s = "";
                                L.Add(s);

                                s = "0x0C"; //para expulsar la hoja.
                                L.Add(s);
                            }

                            agregarTexto(L);
                        }
                        catch (Exception ex)
                        {
                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR ROL INDIVIDUAL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR ROL INDIVIDUAL");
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
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS ROL", ds.Tables[0].Rows[0][0].ToString(), out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ROL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    void ROL_PDF()
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ROL_PAGOS" + (Directory.GetFiles(r.pathTemp + @"temp").Length + 1).ToString() + "_" +((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            DataSet ds, dsdatos;
            
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN DE LA EMPRESA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN DE LA EMPRESA");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DE LA EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            try
            {
                if (rblTipoRol.SelectedValue == "G")
                {
                    txtCodigoEmpInicial.Text = "0";
                    txtCodigoEmpFinal.Text = "0";
                }

                dsdatos = (new clsNomina((objGeneral)Session["servidor"])).RecuperaROLImprimir(lblTipoRol.Text, lblCodTipoEmpl.Text, txtFechaRol.Text,
                                                                                                  rblTipoRol.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                  txtObservaciones.Text, lblNombreTablaROL.Text, txtCodigoEmpInicial.Text, txtCodigoEmpFinal.Text, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ROL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            string sNumeroIdentificacion="";
            int aux1 = 0;
            sNumeroIdentificacion = dsdatos.Tables[1].Rows[0]["numero_identificacion"].ToString();

            for (int i = aux1; i < dsdatos.Tables[1].Rows.Count; i++)
            {
                //*****************DATOS DE LA EMPRESA**********************
                try
                {
                    Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                    PdfPTable tcab = new PdfPTable(2);
                    tcab.WidthPercentage = 100;
                    tcab.TotalWidth = page.Width - 120;
                    //tcab.LockedWidth = true;
                    tcab.HorizontalAlignment = 0;
                    float[] widthstcab = new float[] { .3f, .3f };
                    tcab.SetWidths(widthstcab);
                    tcab.SpacingBefore = 10f;


                    PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd.Colspan = 2;
                    tcab.AddCell(celd);

                    //-----------------------------------------

                    PdfPCell celd1 = new PdfPCell(new Phrase("RUC: " + ds.Tables[0].Rows[0]["RUC"].ToString(), TituloNomEmpresa));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1.Colspan = 2;
                    tcab.AddCell(celd1);

                    //-----------------------------------------

                    PdfPCell celdROL = new PdfPCell(new Phrase("ROL INDIVIDUAL", Subtitulo));
                    celdROL.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdROL.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdROL.Colspan = 2;
                    tcab.AddCell(celdROL);
                    //-----------------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Dirección: " + ds.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 2;
                    tcab.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Teléfono: " + ds.Tables[0].Rows[0]["TELEFONO"].ToString(), letravalor));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3.Colspan = 2;
                    tcab.AddCell(celd3);

                    Doc.Add(tcab);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ENCABEZADO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ENCABEZADO ROL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //*********************FIN DATOS DEL LA EMPRESA***********************************


                //*********************DATOS CABECERA DEL ROL********************
                try
                {
                    Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tCabComp = new PdfPTable(4);
                    tCabComp.WidthPercentage = 100;
                    tCabComp.TotalWidth = page.Width - 120;
                    //tCabComp.LockedWidth = true;
                    tCabComp.HorizontalAlignment = 0;
                    float[] widthstcabComp = new float[] { .2f, .2f, .2f, .3f };
                    tCabComp.SetWidths(widthstcabComp);
                    tCabComp.SpacingBefore = 10f;

                    PdfPCell celd2Cab = new PdfPCell(new Phrase("Empleado: ", Subtitulos));
                    celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd2Cab);

                    PdfPCell celd3Cab = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[i]["empleado"].ToString(), Subtitulos));
                    celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd3Cab);

                    PdfPCell celd4Cab = new PdfPCell(new Phrase("CI/RUC: ", Subtitulos));
                    celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd4Cab);

                    PdfPCell celd5Cab = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[i]["numero_identificacion"].ToString(), Subtitulos));
                    celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd5Cab);

                    //----------------------------------------------

                    PdfPCell celd6Cab = new PdfPCell(new Phrase("Fecha del Rol: ", Subtitulos));
                    celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd6Cab);

                    PdfPCell celd7Cab = new PdfPCell(new Phrase(txtFechaRol.Text + "\n\n", Subtitulos));
                    celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd7Cab);                    

                  
                    PdfPCell celd8Cab = new PdfPCell(new Phrase("", Subtitulos));
                    celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd8Cab);

                    PdfPCell celd9Cab = new PdfPCell(new Phrase("", Subtitulos));
                    celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd9Cab);                    

                    Doc.Add(tCabComp);
                }
                catch (Exception ex)
                {
                    Doc.Close();
                    OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CABECERA COMPRA");
                    return;
                }
                //*******************FIN DATOS CABECERA DEL ROL************************


                try
                {
                    Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                    PdfPTable tDetComp = new PdfPTable(3);
                    tDetComp.WidthPercentage = 100;
                    tDetComp.TotalWidth = page.Width - 90;
                    //tDetComp.LockedWidth = true;
                    tDetComp.HorizontalAlignment = 0;
                    float[] widthstDetComp = new float[] { .1f, .8f, .1f };
                    tDetComp.SetWidths(widthstDetComp);

                    PdfPCell celd1DetTit = new PdfPCell(new Phrase("DETALLE DEL ROL" + "\n", SubtitulosCabDet));
                    celd1DetTit.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd1DetTit.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1DetTit.Colspan = 12;
                    tDetComp.AddCell(celd1DetTit);                    

                    PdfPCell celd1Det = new PdfPCell(new Phrase("Rub.Cod." + "\n", SubtitulosCabDet));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetComp.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetComp.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase("Valor" + "\n", SubtitulosCabDet));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetComp.AddCell(celd3Det);

                    Doc.Add(tDetComp);

                }
                catch (Exception ex)
                {
                    Doc.Close();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE FORMA DE PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE FORMA DE PAGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                PdfPTable tRecuadro = new PdfPTable(3);
                tRecuadro.WidthPercentage = 100;
                tRecuadro.TotalWidth = page.Width - 90;
                float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
                tRecuadro.SetWidths(widthstRecuadro);

                try
                {
                    //**********************************INFORMACION DETALLE INVENTARIOS****************************
                    
                    Font LetraCambio = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                    Font LetraCambioTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);                    

                    PdfPTable tDetInfComp = new PdfPTable(3);
                    tDetInfComp.WidthPercentage = 100;
                    tDetInfComp.TotalWidth = page.Width - 90;
                    tDetInfComp.HorizontalAlignment = 0;
                    float[] widthstDetInfComp = new float[] { .1f, .8f, .1f };
                    tDetInfComp.SetWidths(widthstDetInfComp);

                    for (int j = aux1; j < dsdatos.Tables[1].Rows.Count; j++)
                    {
                        Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                        if (dsdatos.Tables[1].Rows[j]["numero_identificacion"].ToString() == sNumeroIdentificacion)
                        {
                            if (dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T" || dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                            {
                                PdfPCell celd1DetEsp1 = new PdfPCell(new Phrase(" ", LetraContenido));
                                celd1DetEsp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd1DetEsp1.HorizontalAlignment = Element.ALIGN_CENTER;
                                celd1DetEsp1.Colspan = 3;
                                tDetInfComp.AddCell(celd1DetEsp1);

                                if (dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T")
                                    LetraContenido = LetraCambio;
                                else
                                    LetraContenido = LetraCambioTot;
                            }

                            PdfPCell celd1Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[j]["rub_codigo"].ToString(), LetraContenido));
                            celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                            tDetInfComp.AddCell(celd1Det);

                            PdfPCell celd2Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[j]["rub_descripcion"].ToString(), LetraContenido));
                            celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                            tDetInfComp.AddCell(celd2Det);                            

                            PdfPCell celd3Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[j]["valor"].ToString(), LetraContenido));
                            celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetInfComp.AddCell(celd3Det);

                            if (dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T" || dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                            {
                                PdfPCell celd1DetEsp2 = new PdfPCell(new Phrase(" ", LetraContenido));
                                celd1DetEsp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd1DetEsp2.HorizontalAlignment = Element.ALIGN_CENTER;
                                celd1DetEsp2.Colspan = 3;
                                tDetInfComp.AddCell(celd1DetEsp2);
                            }
                        }
                        else
                        {
                            sNumeroIdentificacion = dsdatos.Tables[1].Rows[j]["numero_identificacion"].ToString();
                            aux1 = j;
                            i = j;
                            break;
                        }

                        if (dsdatos.Tables[1].Rows.Count - 1 == j)
                        {
                            aux1 = dsdatos.Tables[1].Rows.Count;
                            i = dsdatos.Tables[1].Rows.Count - 1;
                        }
                    }

                    PdfPCell celda = new PdfPCell((tDetInfComp));
                    celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda.BorderWidth = 1f;
                    celda.Colspan = 3;
                    tRecuadro.AddCell(celda);

                    Doc.Add(tRecuadro);

                    try
                    {
                        Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                        Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                        Font LetrObservaciones = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                        PdfPTable tFirmasComp = new PdfPTable(1);
                        tFirmasComp.WidthPercentage = 100;
                        tFirmasComp.TotalWidth = page.Width - 120;
                        //tTotComp.LockedWidth = true;
                        tFirmasComp.HorizontalAlignment = 0;
                        float[] widthstFirmasComp = new float[] { .2f, };
                        tFirmasComp.SetWidths(widthstFirmasComp);
                        tFirmasComp.SpacingBefore = 10f;

                        PdfPCell celd1Obs = new PdfPCell(new Phrase("\n" + "Observaciones: " + txtObservaciones.Text , LetrObservaciones));
                        celd1Obs.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1Obs.HorizontalAlignment = Element.ALIGN_LEFT;
                        tFirmasComp.AddCell(celd1Obs);


                        PdfPCell celd1FirComp = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n\n"
                                                                               + "Recibi Conforme: ", LetraFirmas));
                        celd1FirComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1FirComp.HorizontalAlignment = Element.ALIGN_LEFT;
                        tFirmasComp.AddCell(celd1FirComp);

                        PdfPCell celd1FirCompFec = new PdfPCell(new Phrase("Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetraFechas));
                        celd1FirCompFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1FirCompFec.HorizontalAlignment = Element.ALIGN_LEFT;
                        tFirmasComp.AddCell(celd1FirCompFec);

                        Doc.Add(tFirmasComp);
                    }
                    catch (Exception ex)
                    {
                        Doc.Close();
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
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
                    Doc.Close();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE FACTURA INVENTARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE FACTURA INVENTARIOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                Doc.NewPage();                
            }
            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));            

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
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    
    protected void grdTipoEmpleado_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTipoEmpleado.Rows.Count; i++)
                    grdTipoEmpleado.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoEmpleado.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodTipoEmpl.Text = ((Label)grdTipoEmpleado.Rows[rowNum].FindControl("lblTipoEmpleasoGRDTIPOEMP")).Text;

                ListadoRubrosXRol(lblTipoRol.Text);
            }
            catch (Exception ex)
            {
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO DE EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO DE EMPLEADO");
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

    protected void btnImprimirROL_Click(object sender, EventArgs e)
    {
        string sNombreTablaROL, sMensaje, PV_Error;
        try
        {
            if (lblTipoRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha Selecciona ningun Rol...");
                return;
            }

            if (lblCodTipoEmpl.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar un Tipo de Empleado...");
                return;
            }

            if (txtFechaRol.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la Fecha para Generar el Rol...");
                return;
            }

            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar las Observaciones...");
                return;
            }


            if (rblTipoRol.SelectedValue == "I")
            {
                if (txtCodigoEmpInicial.Text.Length == 0 || txtCodigoEmpFinal.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Código del Empleado Incial y Final...");
                    return;
                }
            }


            if ((new clsNomina((objGeneral)Session["servidor"])).ImprimirROL(lblTipoRol.Text, lblCodTipoEmpl.Text, txtFechaRol.Text,
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, txtObservaciones.Text,
                                                                            out sNombreTablaROL, out sMensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    lblNombreTablaROL.Text = sNombreTablaROL;
                    if (rblTipoRol.SelectedValue == "G")
                    {
                        DatosROL();                        
                    }
                    else
                    {
                        pnlImpresion.Visible = true;
                        OKMessageBox1.ShowMessage(sMensaje);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(PV_Error, "MENSAJE BD : IMPRIMIR ROL");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : IMPRIMIR ROL", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : IMPRIMIR ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : IMPRIMIR ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPRIMIR ROL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnBuscaEmpInicial_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListaEmpleados.aspx?codigo=hidCodI&nombre=hidNomI");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SI')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaEmpFinal_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListaEmpleados.aspx?codigo=hidCodF&nombre=hidNomF");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SF')";
        ModalPopupExtender1.Show();
    }

    protected void rblTipoRol_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlEmpleados.Enabled = false;

        if (rblTipoRol.SelectedValue == "I")
            pnlEmpleados.Enabled = true;
    }

    protected void btnImpresionDirecta_Click(object sender, EventArgs e)
    {
        DatosROL();
    }

    protected void btnDescargarPDF_Click(object sender, EventArgs e)
    {
        ROL_PDF();
    }

    protected void btnBuscaEmpleado_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select ne.mcli_apellido_pat || ' ' || ne.mcli_apellido_mat || ' ' || ne.mcli_nombres nombres from nom_empleados ne where ne.codigo_empleado = " + txtCodigoEmpInicial.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreEmpInicial.Text = ds.Tables[0].Rows[0]["nombres"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRES EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRES EMPLEADO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOMBRES EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOMBRES EMPLEADO " + ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaEmpleadoFinal_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select ne.mcli_apellido_pat || ' ' || ne.mcli_apellido_mat || ' ' || ne.mcli_nombres nombres from nom_empleados ne where ne.codigo_empleado = " + txtCodigoEmpFinal.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreEmpFinal.Text = ds.Tables[0].Rows[0]["nombres"].ToString();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRES EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRES EMPLEADO" );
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOMBRES EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOMBRES EMPLEADO "+ex.Message);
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
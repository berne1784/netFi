using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosActivosFijos;
using CapaDatosObjetos;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeDatosConsumoWSActivos;
using CapaDeDatos;
using System.Web.Script.Serialization;
using CapaDeValidacion;

public partial class ActivosFijos_ImpresionCodigoBarras : System.Web.UI.Page
{
    string PV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_IMP_COD_QR";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Sucursales();

            dsActivosFijos.dtDetalleActivosImpresionQRDataTable dtDetalle = new dsActivosFijos.dtDetalleActivosImpresionQRDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdBienesImprimir.DataSource = dtDetalle;
            grdBienesImprimir.DataBind();

            lblNewDetalle.Text = "NEW";
        }
    }

    public void ListaBienes(string sTipoBusqueda, string sCodigo, string sDescripcion, string sCodigoSucursal)
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaBienesImpresion(sTipoBusqueda, sCodigo, sDescripcion, sCodigoSucursal, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdBienes.DataSource = ds.Tables[0];
                    grdBienes.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES (TODOS)", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES (TODOS)");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES (TODOS)", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES (TODOS)");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES (TODOS)", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES (TODOS)");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void Sucursales()
    {
        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal("1", out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";
                ddlSucursales.DataSource = dt.Tables[0];
                ddlSucursales.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SUCURSALES");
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

           
          

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUCURSALES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ImprimirCodigoBarras()
    {
        try
        {
            int aux = 1;
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\AsigBienes_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize;

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            PdfContentByte cb = writer.DirectContent;
            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);

            PdfPTable DatCab = new PdfPTable(4);
            DatCab.WidthPercentage = 100;
            DatCab.TotalWidth = page.Width - 90;
            DatCab.LockedWidth = true;
            DatCab.HorizontalAlignment = 0;
            float[] widthstDatCred = new float[] { .3f, .3f, .3f, .3f };
            DatCab.SetWidths(widthstDatCred);
            DatCab.SpacingBefore = 10f;

            for (int i = 0; i < grdBienes.Rows.Count; i++)
            {
                if (((CheckBox)grdBienes.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    iTextSharp.text.Image barcode;
                    Barcode39 code = new Barcode39();
                    code.Code = ((Label)grdBienes.Rows[i].FindControl("lblCodigoBienGRD")).Text;
                    code.StartStopText = true;
                    code.GenerateChecksum = true;
                    code.Extended = true;
                    code.BarHeight = 60;
                    code.TextAlignment = Element.ALIGN_CENTER;
                    code.Size = 10;
                    code.AltText = ((Label)grdBienes.Rows[i].FindControl("lblCodigoBienGRD")).Text;
                    barcode = code.CreateImageWithBarcode(cb, null, null);

                    if (aux == 1)
                    {
                        PdfPCell celd01 = new PdfPCell(barcode);
                        celd01.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd01.PaddingTop = 5f;
                        celd01.PaddingBottom = 5f;
                        celd01.PaddingLeft = 3f;
                        celd01.PaddingRight = 3f;
                        DatCab.AddCell(celd01);
                    }

                    if (aux == 2)
                    {
                        PdfPCell celd02 = new PdfPCell(barcode);
                        celd02.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd02.PaddingTop = 5f;
                        celd02.PaddingBottom = 5f;
                        celd02.PaddingLeft = 3f;
                        celd02.PaddingRight = 3f;
                        DatCab.AddCell(celd02);
                    }

                    if (aux == 3)
                    {
                        PdfPCell celd03 = new PdfPCell(barcode);
                        celd03.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd03.PaddingTop = 5f;
                        celd03.PaddingBottom = 5f;
                        celd03.PaddingLeft = 3f;
                        celd03.PaddingRight = 3f;
                        DatCab.AddCell(celd03);
                    }

                    if (aux == 4)
                    {
                        PdfPCell celd04 = new PdfPCell(barcode);
                        celd04.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd04.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd04.PaddingTop = 5f;
                        celd04.PaddingBottom = 5f;
                        celd04.PaddingLeft = 3f;
                        celd04.PaddingRight = 3f;
                        DatCab.AddCell(celd04);
                        aux = 0;
                    }

                    aux++;
                }


            }
            Doc.Add(DatCab);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CÓDIGO DE BARRAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CÓDIGO DE BARRAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        ListaBienes(ddlFiltro.SelectedValue, txtFiltro.Text, txtFiltro.Text, ddlSucursales.SelectedValue);
    }

    protected void grdBienes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        int i = int.Parse(txtNumeroRegistro.Text);

        if (((CheckBox)grdBienes.Rows[i].FindControl("chkSelecciona")).Checked == true)
            grdBienes.Rows[i].BackColor = System.Drawing.Color.Yellow;
        else
            grdBienes.Rows[i].BackColor = System.Drawing.Color.White;
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sMensajeError = "", sDatos = "";

        clsJSON.Device sDevice = new clsJSON.Device();
        clsJSON.Root sRoot = new clsJSON.Root();

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from ACT_IMPRESORAS", out sError));
            if (sError.Length == 0)
            {
                if(ds.Tables[0].Rows.Count==0)
                {
                    OKMessageBox1.ShowMessage("No existe la configuración de la impresora. Informe a Sistemas");
                    return;
                }
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONFIGURACIÓN IMPRESORA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONFIGURACIÓN IMPRESORA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }

            sDevice.name = ds.Tables[0].Rows[0]["ACT_NAME"].ToString();//--"d5j201302705";
            sDevice.uid = ds.Tables[0].Rows[0]["ACT_UID"].ToString();//--"d5j201302705";
            sDevice.connection = ds.Tables[0].Rows[0]["CONNECTION"].ToString();//--"usb";
            sDevice.deviceType = ds.Tables[0].Rows[0]["DEVICETYPE"].ToString();//--"printer";
            sDevice.version = int.Parse(ds.Tables[0].Rows[0]["VERSION"].ToString());//--2;
            sDevice.provider = ds.Tables[0].Rows[0]["PROVIDER"].ToString();//--"com.zebra.ds.webdriver.desktop.provider.DefaultDeviceProvider";
            sDevice.manufacturer = ds.Tables[0].Rows[0]["MANUFACTURER"].ToString();//--"Zebra Technologies";

            sRoot.device = sDevice;

            if (grdBienesImprimir.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No exsiten activos para la impresión.");
                return;
            }

            for (int i = 0; i < grdBienesImprimir.Rows.Count; i++)
            {
                //sRoot.data = "^XA^FO0,90^A0B,30,30^FDCREA^FS^FO40,40^BQN,2,4,H,7^FD" + ((Label)grdBienes.Rows[i].FindControl("lblCodigoBienGRD")).Text + "^FS^FO40,185^A0,20,20^FD" + ((Label)grdBienes.Rows[i].FindControl("lblCodigoBienGRD")).Text + "^FS^XZ";
                sDatos = "^XA^FO0,70^A0B,30,30^FDCREA^FS^FO40,15^BQN,2,6,H,8^FD" + ((Label)grdBienesImprimir.Rows[i].FindControl("lblCodigoBienGRDIMP")).Text + "^FS^FO40,160^A0,20,20^FD" + ((Label)grdBienesImprimir.Rows[i].FindControl("lblCodigoBienGRDIMP")).Text + "^FS^XZ";
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMPRESION", "impresion('" + ds.Tables[0].Rows[0]["URL"].ToString() + "', '" + ds.Tables[0].Rows[0]["ACT_NAME"].ToString() + "', '" + ds.Tables[0].Rows[0]["ACT_UID"].ToString() + "', '" + ds.Tables[0].Rows[0]["CONNECTION"].ToString() + "', '" + ds.Tables[0].Rows[0]["DEVICETYPE"].ToString() + "', '" + ds.Tables[0].Rows[0]["PROVIDER"].ToString() + "', '" + ds.Tables[0].Rows[0]["MANUFACTURER"].ToString() + "', '" + sDatos + "');", true);

                /*var sDatosRequest = new JavaScriptSerializer().Serialize(sRoot);
                (new clsConsumoWSActivos()).ConsumirWSQR(@""+ ds.Tables[0].Rows[0]["URL"].ToString() + "", sDatosRequest, out sMensajeError);
                if (sMensajeError.Length != 0)
                    sMensajeError += "Codigo Bien: " + sMensajeError + "<br>";*/

            }
            if (sMensajeError.Length == 0)
                OKMessageBox1.ShowMessage("La impresión se realizo correctamente.");
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : IMPRESION", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPRESION");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CÓDIGO DE BARRAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CÓDIGO DE BARRAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaTodo_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSeleccionaTodo.Checked == true)
        {
            for (int i = 0; i < grdBienes.Rows.Count; i++)
            {
                ((CheckBox)grdBienes.Rows[i].FindControl("chkSelecciona")).Checked = true;
                grdBienes.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
        }
        else
        {
            for (int i = 0; i < grdBienes.Rows.Count; i++)
            {
                ((CheckBox)grdBienes.Rows[i].FindControl("chkSelecciona")).Checked = false;
                grdBienes.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    #region CAMBIOS ACTIVOS
    protected void grdBienes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                
                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                for (int i = 0; i < grdBienesImprimir.Rows.Count; i++)
                {
                    if (((Label)grdBienes.Rows[rowNum].FindControl("lblCodigoBienGRD")).Text == ((Label)grdBienesImprimir.Rows[i].FindControl("lblCodigoBienGRDIMP")).Text)
                    {
                        OKMessageBox1.ShowMessage("El activo " + ((Label)grdBienes.Rows[rowNum].FindControl("lblCodigoBienGRD")).Text + " ya se ingreso.");
                        return;
                    }
                }

                dtDetalle.Rows.Add(((Label)grdBienes.Rows[rowNum].FindControl("lblCodigoBienGRD")).Text,//--BIE_CODIGO
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblDescBienGRD")).Text,//--BIE_DESCRIPCION
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblASBienGRD")).Text,//--BIE_AS
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblVidaUtiliBienGRD")).Text,//--BIE_VIDAUTIL
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblFechaBienGRD")).Text,//--BIE_FECHA
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblUsuarioBienGRD")).Text,//--USU_CODIGO
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblValorBienGRD")).Text,//--BIE_VALOR
                                   ((Label)grdBienes.Rows[rowNum].FindControl("lblBajaBienGRD")).Text//--BIE_BAJA
                                   );

                ViewState["detalle"] = dtDetalle;
                grdBienesImprimir.DataSource = dtDetalle;
                grdBienesImprimir.DataBind();
            }
            catch(Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR BIENES");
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

    protected void grdBienesImprimir_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                
                grdBienesImprimir.DataSource = dtDetalle;
                grdBienesImprimir.DataBind();

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR BIENES");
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

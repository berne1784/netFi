using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosNomina;
using CapaDatosObjetos;
using CapaDeDatos;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;

public partial class Nomina_NominaEstadoCuenta : System.Web.UI.Page
{
    string sError;
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    void DatosEmpleado()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).BusquedaEmpleados(txtCodigoEmpleado.Text, "COD", out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    txtNombreEmpleado.Text = dt.Tables[1].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
                                             dt.Tables[1].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
                                             dt.Tables[1].Rows[0]["MCLI_NOMBRES"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage(dt.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : DATOS DEL EMPLEADO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS DEL EMPLEADO");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS DEL EMPLEADO");
        }
    }

    protected void btnBuscaEmpleado_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoEmpleadoPopUp.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodigoEmpleado_TextChanged(object sender, EventArgs e)
    {
        DatosEmpleado();
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodigoEmpleado.Text.Length == 0 || txtNombreEmpleado.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha recuperado ningun Empleado para la Impresión...");
                return;
            }

            if (grdEstadoCuenta.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay detalle del Estado de Cuenta para Imprimir");
                return;
            }

            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\EstadoCuenta_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";


            DataSet ds, ds1;

            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds1 = ((new clsInformacion(objGen)).CargarDatosSql("select * from sisgem.sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN DE LA EMPRESA");
                return;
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

            try
            {
                //*****************DATOS DE LA EMPRESA**********************

                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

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
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd.Colspan = 3;

                PdfPCell celd1 = new PdfPCell(new Phrase("RUC: " + ds1.Tables[0].Rows[0]["RUC"].ToString(), TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd2 = new PdfPCell(new Phrase("Dirección: " + ds1.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.Colspan = 2;

                PdfPCell celd3 = new PdfPCell(new Phrase("Teléfono: " + ds1.Tables[0].Rows[0]["TELEFONO"].ToString(), letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.Colspan = 2;

                tcab.AddCell(celd);
                tcab.AddCell(celd1);
                tcab.AddCell(celd2);
                tcab.AddCell(celd3);

                Doc.Add(tcab);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS DE LA EMRPESA");
                return;
            }
            //*********************FIN DATOS DEL LA EMPRESA***********************************


            //**************************TITULO****************
            try
            {
                Font Titulo = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                //tcab.LockedWidth = true;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;


                PdfPCell celd = new PdfPCell(new Phrase("ESTADO DE CUENTA", Titulo));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd);

                //------------------

                PdfPCell celd1 = new PdfPCell(new Phrase("Empleado: " + txtCodigoEmpleado.Text + " " + txtNombreEmpleado.Text, letravalor));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd1);

                //---------------------

                PdfPCell celd2 = new PdfPCell(new Phrase("Fecha Final :  " + txtFechaFinal.Text, letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd2);

                //---------------------

                PdfPCell celd3 = new PdfPCell(new Phrase("Fecha Final :  " + txtFechaFinal.Text + "\n\n", letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd3);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CABECERA");
                return;
            }
            //**************************FIN TITULO****************




            //*************************DETALLE ETIQUETAS*********************
            try
            {

                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetComp = new PdfPTable(8);
                tDetComp.WidthPercentage = 100;
                tDetComp.TotalWidth = page.Width - 90;
                //tDetComp.LockedWidth = true;
                tDetComp.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .1f, .2f, .1f, .2f, .3f, .1f, .1f, .2f };
                tDetComp.SetWidths(widthstDetComp);


                PdfPCell celd1Det = new PdfPCell(new Phrase("Nro.Cred." + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Fecha Crédito" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Valor" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3Det);

                PdfPCell celd3DetB = new PdfPCell(new Phrase("Fecha Pago" + "\n", SubtitulosCabDet));
                celd3DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3DetB);

                PdfPCell celd4DetB = new PdfPCell(new Phrase("Observaciones" + "\n", SubtitulosCabDet));
                celd4DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd4DetB);

                PdfPCell celd5Det = new PdfPCell(new Phrase("Crédito" + "\n", SubtitulosCabDet));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd5Det);

                PdfPCell celd6DetB = new PdfPCell(new Phrase("Débito" + "\n", SubtitulosCabDet));
                celd6DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd6DetB);

                PdfPCell celd7DetB = new PdfPCell(new Phrase("Saldo" + "\n", SubtitulosCabDet));
                celd7DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd7DetB);

                Doc.Add(tDetComp);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exceptio : DETALLE DE INVENTARIO ETIQUETAS");
                return;
            }
            //***************************


            //**********************************INFORMACION DETALLE****************************
            PdfPTable tRecuadro = new PdfPTable(3);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);

            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

                PdfPTable tDetInfComp = new PdfPTable(8);
                tDetInfComp.WidthPercentage = 100;
                tDetInfComp.TotalWidth = page.Width - 90;
                tDetInfComp.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .1f, .2f, .1f, .2f, .3f, .1f, .1f, .2f };
                tDetInfComp.SetWidths(widthstDetInfComp);

                for (int i = 0; i < grdEstadoCuenta.Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfComp.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd3Det);

                    PdfPCell celd3DetB = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd3DetB.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3DetB.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd3DetB);

                    PdfPCell celd4Det = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd4Det);

                    PdfPCell celd5Det = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd5Det);

                    PdfPCell celd6DetB = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd6DetB.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6DetB.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd6DetB);

                    PdfPCell celd7Det = new PdfPCell(new Phrase(((Label)grdEstadoCuenta.Rows[i].FindControl("")).Text, LetraContenido));
                    celd7Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd7Det);
                }

                PdfPCell celda = new PdfPCell((tDetInfComp));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 3;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DETALLE ESTADO CUENTA");
                return;
            }
            //**************************************FIN INGRESO DE DETALLE********************************************

            //******************************FIRMAS*************************
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFirmasComp = new PdfPTable(1);
                tFirmasComp.WidthPercentage = 100;
                tFirmasComp.TotalWidth = page.Width - 120;
                //tTotComp.LockedWidth = true;
                tFirmasComp.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, };
                tFirmasComp.SetWidths(widthstFirmasComp);
                tFirmasComp.SpacingBefore = 10f;

                PdfPCell celd1FirComp = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n\n"
                                                                       + "Elaborado por: " + ((objUsario)Session["usuarios"]).SNomApe, LetraFirmas));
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
                OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMAS");
                return;
            }
            //******************************FIN FIRMAS*************************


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
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR PDF ESTADO CUENTA");
        }

        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "postback", "PostBack();", true);
    }

    protected void btnGenera_Click(object sender, EventArgs e)
    {

    }
}
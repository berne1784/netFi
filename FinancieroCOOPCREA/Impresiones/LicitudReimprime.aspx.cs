using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using Microsoft.Reporting.WebForms;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using System.Web.UI.WebControls.WebParts;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Diagnostics;
using System.ComponentModel;
using System.Text;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Net;
using System.Data.SqlClient;
using System.Net;


public partial class rptImprConcep : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        if (!IsPostBack)
        {
            try
            {
                chkEfectivo.Enabled = false;
                chkCheque.Enabled = false;
                string sNumCuenta = Request["sNumC"].ToString();
                string sCodigoProducto = Request["sProd"].ToString();
                string Secuencia = Request["sSecuencia"].ToString();
//                lblDescripcion.Text = Request["sDescripcion"].ToString();
                string sMoviFechaImpresion = Request["sFechaImp"].ToString();
                string sSaldoTransa = Request["sSaldoTransa"].ToString();
                
                lblCuenNumCuenta.Text = sNumCuenta;

                lblFechaImp.Text = Convert.ToDateTime(sMoviFechaImpresion).ToString("dd/MM/yyyy");
                //lblFechaImp.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                DateTime fecha2 = Convert.ToDateTime(lblFechaImp.Text);
                txtsecuencia.Text = "";

                DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).DatosLicitudReimprime(sNumCuenta, sCodigoProducto,
                                                                                        "1", ((objUsario)Session["usuarios"]).SCodigoEmp, Secuencia, out sError);

                lblProducto.Text = dt.Tables[0].Rows[0]["PRODUCTO"].ToString();
                lblefectivocheque.Text = dt.Tables[0].Rows[0]["check_transa"].ToString();
                if(lblefectivocheque.Text=="X")
                {
                    
                    chkCheque.Checked = false;
                    chkEfectivo.Checked = true;
                }
                if (lblefectivocheque.Text == "Y")
                {
                    chkEfectivo.Checked = false;
                    chkCheque.Checked = true;
                }
                if (lblefectivocheque.Text == "Z")
                {
                    chkEfectivo.Checked = true;
                    chkCheque.Checked = true;
                }

                if (sError.Length == 0)
                {

                    DataSet dtk = (new clsInformacion((objGeneral)Session["servidor"])).devuelveProfesionesIngresoSocio("1", out sError);
                    ddlProfesionSocio2.DataSource = dtk.Tables[0];
                    ddlProfesionSocio2.DataTextField = "DESCRIPCION";
                    ddlProfesionSocio2.DataValueField = "CODIGO_PROFESION";
                    ddlProfesionSocio2.DataBind();
                    ddlProfesionSocio2_TextChanged(null, null);

                    DataSet dtk1 = (new clsInformacion((objGeneral)Session["servidor"])).devuelveProfesionesIngresoSocio("1", out sError);
                    ddlProfesionSocio3.DataSource = dtk1.Tables[0];
                    ddlProfesionSocio3.DataTextField = "DESCRIPCION";
                    ddlProfesionSocio3.DataValueField = "CODIGO_PROFESION";
                    ddlProfesionSocio3.DataBind();
                    ddlProfesionSocio3_TextChanged(null, null);

                    txtRazonSocial.Text = dt.Tables[0].Rows[0]["nombre"].ToString();
                    txtRuc.Text = dt.Tables[0].Rows[0]["cedula"].ToString();
                    txtCodSubActi.Text = dt.Tables[0].Rows[0]["CODIGO_OCUPACION_PRINCIPAL"].ToString();
                    txtRepresentanteLegal.Text = dt.Tables[0].Rows[0]["representante"].ToString();
                    txtCiudad.Text = dt.Tables[0].Rows[0]["ciudad"].ToString();
                    txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                    txtTelefono.Text = dt.Tables[0].Rows[0]["telefono"].ToString();
                    lblSecuencia.Text = dt.Tables[0].Rows[0]["SECUENCIA"].ToString();
                    txtLugTrabajo.Text = dt.Tables[0].Rows[0]["Nombre_Institucion"].ToString();
                    txtDireccTrabajo.Text = dt.Tables[0].Rows[0]["Direcc_empresa"].ToString();

                    ViewState["concep"] = dt.Tables[0];
                    lblOtros.Text = "Otros(Especificar SI LA CUENTA NO ES\"" + dt.Tables[0].Rows[0]["PRODUCTO"].ToString() + "\")";


                    txtsecuencia.Text = dt.Tables[0].Rows[0]["SECUENCIA"].ToString();

                    txtProfesionSocio1.Text = dt.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                    txtProfesionSocio1_TextChanged(null, null);

                    DataSet dsec = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, descripcion "
                                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                                                                                      + "where trim(codigo) = '" + txtCodSubActi.Text + "'" + " and rownum=1", out sError));
                    txtDescSector.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
                    //txtDescSectorReaTrans.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();

                    CargarDatos();
                }
                else
                {
                    lblmensaje.Text = "ERROR : CARGAR DATOS LICITUD FONDOS <br>" + sError;
                }


                //DataSet dReaTrans = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * "
                //                                  + "from capta_licitud_datos "
                //                                  + "where trunc(movi_fecha_impresion) = to_date('" + lblFechaImp.Text + "'" + ",'DD/MM/YYYY') "
                //                  + " and cuen_numero_cuenta=" + sNumCuenta + " and rownum=1", out sError));


                try {


                    //persona que realiza la transaccion
                    string sOrigen_fondos = "";
                    if(dt.Tables[0].Rows[0]["otros_origen"].ToString().Length>0)
                    {
                        sOrigen_fondos = dt.Tables[0].Rows[0]["origen_fondos"].ToString() + "." + dt.Tables[0].Rows[0]["otros_origen"].ToString();
                    }
                    else
                    {
                        sOrigen_fondos = dt.Tables[0].Rows[0]["origen_fondos"].ToString();
                    }
                    
                    txtOrigFondos.Text =sOrigen_fondos ;
                    string sUtiliza_fondos = "";
                    if (dt.Tables[0].Rows[0]["otros_origen"].ToString().Length > 0)
                    {
                        sUtiliza_fondos = dt.Tables[0].Rows[0]["utlizacion_fondos"].ToString() + "." + dt.Tables[0].Rows[0]["otros_destino"].ToString();
                    }
                    else
                    {
                        sUtiliza_fondos = dt.Tables[0].Rows[0]["utlizacion_fondos"].ToString();
                    }
                    txtUtilizFondOrg.Text = sUtiliza_fondos;

               

                    txtNombReaTrans.Text = dt.Tables[0].Rows[0]["nombres_orig_transf"].ToString();
                    txtCiReaTrans.Text = dt.Tables[0].Rows[0]["numero_id_orig_transf"].ToString();
                    txtCiudadReaTrans.Text = dt.Tables[0].Rows[0]["ciudad_orig_transf"].ToString();
                    txtDirecReaTrans.Text = dt.Tables[0].Rows[0]["direccion_orig_transf"].ToString();
                    txtTelfReaTrans.Text = dt.Tables[0].Rows[0]["telefono_orig_transf"].ToString();
                    txtCodSubActi2.Text = dt.Tables[0].Rows[0]["codigo_ocup_prinp_ORIG_TRANSF"].ToString();
                    //txtSudCod2.Text = dt.Tables[0].Rows[0]["codigo_ocup_prinp_ORIG_TRANSF"].ToString();
                    txtProfesionSocio2.Text = dt.Tables[0].Rows[0]["codigo_prof_orig_transf"].ToString();
                    txtProfesionSocio2_TextChanged(null, null);

               
                    

                    txtDirecTrabReaTrans.Text = dt.Tables[0].Rows[0]["Direcc_empresa_ORIG_TRANSF"].ToString(); // DIRECCION DE TRABAJO QUIEN REALIZA LA TRANSFERENCIA
                    txtNombEmpReaTransa.Text = dt.Tables[0].Rows[0]["Nombre_Institucion_orig_transf"].ToString(); //LUGAR DE TRABAJO QUIEN REALIZA LA TRANSFERENCIA


                    DataSet dsec2 = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, descripcion "
                                                                               + "from CONF_ACTIV_ECO_SOCIO "
                                                                               + "where trim(codigo) = '" + txtCodSubActi2.Text + "'" + " and rownum=1", out sError));
                    //txtDescSector.Text = dsec2.Tables[0].Rows[0]["descripcion"].ToString();
                    txtDescSectorReaTrans.Text = dsec2.Tables[0].Rows[0]["descripcion"].ToString();


                    CargarDatos1();


                }
                catch (Exception ex)
                {
                    lblmensaje.Text = "Exception : ERROR AL OBTENER DATOS PERSONA QUE REALIZA LA TRANSACCION <br>" + ex;
                }
            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : CARGAR DATOS LICITUD FONDOS <br>" + ex;
            }
        }
    }

    r2d2 r = new r2d2();
    private void preparaImpresionNeo()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);
            string sUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            //full path of the txt file to be printed
            string sIP = Request.UserHostAddress;
            string txtFilePath = r.pathTemp + @"temp\Licitud_" + sIP + ".doc";
            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);
            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            //cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);//para imp.matriciales
            cpj.PrintFile = file;//para todas
            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);
        }
    }
    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\Licitud_" + sIP + ".doc";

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

        if (q)
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "Application/doc";
                fic = "temp/" + "CertDep_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }




    private void CargarDatos()
    {
        try
        {
            // recuperaSector();
            DataSet dt2 = (new clsInformacion((objGeneral)Session["servidor"])).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
            ddlSubCodOcupaInd.DataSource = dt2.Tables[0];
            ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd.DataValueField = "CODIGO";
            ddlSubCodOcupaInd.DataBind();
            ddlSubCodOcupaInd_TextChanged(null, null);
            ddlSubCodOcupaInd.Focus();


        }
        catch (Exception ex)
        {
            lblmensaje.Text = ex + ": No existe la Actividad Económica..";
        }

    }

    private void CargarDatos1()
    {
        try
        {
            // recuperaSector();
            DataSet dt2 = (new clsInformacion((objGeneral)Session["servidor"])).devuelveSubSectorActividadIngresoSocio(txtCodSubActi2.Text, out sError);
            ddlSubCodOcupaInd2.DataSource = dt2.Tables[0];
            ddlSubCodOcupaInd2.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd2.DataValueField = "CODIGO";
            ddlSubCodOcupaInd2.DataBind();
            ddlSubCodOcupaInd2_TextChanged(null, null);
            ddlSubCodOcupaInd2.Focus();


        }
        catch (Exception ex)
        {
            lblmensaje.Text = ex + ": No existe la Actividad Económica..";
        }

    }

    protected void ddlProfesionSocio2_TextChanged(object sender, EventArgs e)
    {
        txtProfesionSocio1.Text = ddlProfesionSocio2.SelectedValue;
        
    }


    protected void txtProfesionSocio1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlProfesionSocio2.SelectedValue = txtProfesionSocio1.Text;
        }
        catch { }
    }


    protected void ddlSubCodOcupaInd_TextChanged(object sender, EventArgs e)
    {
        txtSubCod.Text = ddlSubCodOcupaInd.SelectedValue;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd.SelectedValue, out sError);
            ddlDesOcupaInd.DataSource = dtj.Tables[0];
            ddlDesOcupaInd.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd.DataBind();
        }
        catch { }
        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue;
    }
    protected void ddlDesOcupaInd_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }

    protected void txtProfesionSocio2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlProfesionSocio3.SelectedValue = txtProfesionSocio2.Text;
        }
        catch { }

    }
    protected void ddlProfesionSocio3_TextChanged(object sender, EventArgs e)
    {
        txtProfesionSocio2.Text = ddlProfesionSocio3.SelectedValue;
    }

    protected void ddlSubCodOcupaInd2_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddlDesOcupaInd2_SelectedIndexChanged(object sender, EventArgs e)
    {

        
    }
    protected void cmdReimprimir_Click(object sender, EventArgs e)
    {
        ImprimirLicitud();
    }

    private void ImprimirLicitud()
    {
        try
        {
            //CargarDatos();
            DataTable dt = (DataTable)ViewState["concep"];

            string sIP = Request.UserHostAddress;
            string fics = r.pathTemp + @"temp\Licitud_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(15.0f, 15.0f, 10.0f, 30);
            //Doc.SetMargins(25,30,05,30);

            PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));
            Doc.Open();

            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            //        Font times = new Font(bfTimes, 12, iTextSharp.text.Font.ITALIC, Color.RED);
            //       Font times2 = new Font(bfTimes, 12, iTextSharp.text.Font.NORMAL, Color.BLACK);


            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            /////////////////////////// LICITUD COOPCREA  ///////////////////////////////

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 18, Font.BOLDITALIC, BaseColor.BLUE);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLDITALIC, BaseColor.BLUE);
            Font letragrande = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD, BaseColor.BLACK);

            Font letraEtiquetas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLUE);
            Font letraTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
            Font letraSubtitulos = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL, BaseColor.WHITE);
            Font letraEtiTransa = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLUE);
            Font letraEtiTranDet = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLUE);

            try
            {
                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 90;
                tcab.HorizontalAlignment = 0;
                float[] widthsCab = new float[] { .2f, .2f };
                tcab.SetWidths(widthsCab);

                PdfPTable tTit1 = new PdfPTable(1);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .3f, };
                tTit1.SetWidths(widthsTit1);

                PdfPCell celdT1 = new PdfPCell(new Phrase("FORMULARIO", LetTitulo));
                celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT1.HorizontalAlignment = Element.ALIGN_LEFT;
                tTit1.AddCell(celdT1);

                PdfPCell celdT2 = new PdfPCell(new Phrase("DE DECLARACIÓN DE LICITUD DE FONDOS POR TRANSACCIONES IGUALES O MAYORES A $ 5.000 USD", letravalor));
                celdT2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tTit1.AddCell(celdT2);

                PdfPCell celda1 = new PdfPCell((tTit1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celda1);

                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET_RES\financiero\imagenes\CreaLogo.png");
                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png"); 
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(120, 30);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;

                tcab.AddCell(celdaImg);

                Doc.Add(tcab);
            }

            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : TITULOS <br>" + ex;
                return;
            }

            //Chunk Espacio1 = new Chunk("\n");
            //Paragraph pEspacio1 = new Paragraph();
            //pEspacio1.Alignment = Element.ALIGN_CENTER;
            //pEspacio1.Add(Espacio1);
            //Doc.Add(pEspacio1);

            try
            {
                PdfPTable tcabFecVal = new PdfPTable(4);
                tcabFecVal.WidthPercentage = 100;
                tcabFecVal.TotalWidth = page.Width - 90;
                tcabFecVal.HorizontalAlignment = 0;
                float[] widthsCabFecVal = new float[] { .1f, .1f, .1f, .1f };
                tcabFecVal.SetWidths(widthsCabFecVal);

                PdfPCell celdFV1 = new PdfPCell(new Phrase("Fecha: DD/MM/AAAA", letraEtiquetas));
                celdFV1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1);

                //PdfPCell celdFV2 = new PdfPCell(new Phrase(System.DateTime.Now.ToString("dd/MM/yyyy"), letraTexto));
                PdfPCell celdFV2 = new PdfPCell(new Phrase(dt.Rows[0]["movi_fecha_impresion"].ToString(), letraTexto));
                
                celdFV2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV2);

                PdfPCell celdFV3 = new PdfPCell(new Phrase("Valor total de la transacción:", letraEtiquetas));
                celdFV3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV3);

                PdfPCell celdFV4 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Rows[0]["monto"].ToString()).ToString("###,###.00")+"\n\n", letragrande));
                celdFV4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV4);

                Doc.Add(tcabFecVal);
            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : DETALLE (FECHA Y VALOR TOTAL TRANSACCIÓN) <br>" + ex;
                return;
            }


            //Chunk Espacio2 = new Chunk("\n");
            //Paragraph pEspacio2 = new Paragraph();
            //pEspacio2.Alignment = Element.ALIGN_CENTER;
            //pEspacio2.Add(Espacio2);
            //Doc.Add(pEspacio2);

            //**********************************************************************************
            //****************************INICIO DATOS DE TITULAR*******************************
            try
            {
                PdfPTable tDatTit = new PdfPTable(6);
                tDatTit.WidthPercentage = 100;
                tDatTit.HorizontalAlignment = 0;
                float[] widthsDatTit = new float[] { .04f, .05f, .03f, .04f, .03f, .02f };
                tDatTit.SetWidths(widthsDatTit);

                //*************************SUBTITULO*****************************
                PdfPCell celdDatTit1 = new PdfPCell(new Phrase("1. Identificación del titular/Beneficiario de la Transacción", letraSubtitulos));
                celdDatTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdDatTit1.Colspan = 6;
                celdDatTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit1);
                //*************************FIN SUBTITULO*****************************


                PdfPCell celdDatTit2 = new PdfPCell(new Phrase("Nombres Apellidos Titular/Razón Social:", letraEtiquetas));
                celdDatTit2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit2.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit2);

                PdfPCell celdDatTit3 = new PdfPCell(new Phrase(txtRazonSocial.Text, letraTexto));
                celdDatTit3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit3.Colspan = 2;
                celdDatTit3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit3);

                PdfPCell celdDatTit4 = new PdfPCell(new Phrase("C.I./Pasaporte/RUC/Otros", letraEtiquetas));
                celdDatTit4.BorderColor = iTextSharp.text.BaseColor.WHITE;

                celdDatTit4.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit4);

                PdfPCell celdDatTit5 = new PdfPCell(new Phrase(txtRuc.Text, letraTexto));
                celdDatTit5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit5.Colspan = 2;
                celdDatTit5.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit5);

                //****************************************************************

                PdfPCell celdDatTit6 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                celdDatTit6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit6.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit6);

                PdfPCell celdDatTit7 = new PdfPCell(new Phrase(txtDireccion.Text, letraTexto));
                celdDatTit7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit7.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit7);

                PdfPCell celdDatTit8 = new PdfPCell(new Phrase("Ciudad:", letraEtiquetas));
                celdDatTit8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit8.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit8);

                PdfPCell celdDatTit9 = new PdfPCell(new Phrase(txtCiudad.Text, letraTexto));
                celdDatTit9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit9.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit9);

                PdfPCell celdDatTit10 = new PdfPCell(new Phrase("Teléfonos:", letraEtiquetas));
                celdDatTit10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit10.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit10);

                PdfPCell celdDatTit11 = new PdfPCell(new Phrase(txtTelefono.Text, letraTexto));
                celdDatTit11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit11.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit11);

                //****************************************************************

                PdfPCell celdDatTit12 = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                celdDatTit12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit12.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit12);

                PdfPCell celdDatTit13 = new PdfPCell(new Phrase(txtDescSector.Text, letraTexto));
                celdDatTit13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit13.Colspan = 2;
                celdDatTit13.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit13);

                PdfPCell celdDatTit14 = new PdfPCell(new Phrase("Profesión", letraEtiquetas));
                celdDatTit14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit14.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit14);

                PdfPCell celdDatTit15 = new PdfPCell(new Phrase(ddlProfesionSocio2.SelectedItem.ToString(), letraTexto));
                celdDatTit15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit15.Colspan = 2;
                celdDatTit15.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit15);

                //**************************************************

                PdfPCell celdDatTit16 = new PdfPCell(new Phrase("Nombre de la Empresa o Lugar de Trabajo:", letraEtiquetas));
                celdDatTit16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit16.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit16);

                PdfPCell celdDatTit17 = new PdfPCell(new Phrase(txtLugTrabajo.Text, letraTexto));
                celdDatTit17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit17.Colspan = 2;
                celdDatTit17.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit17);

                PdfPCell celdDatTit18 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                celdDatTit18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit18.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit18);

                PdfPCell celdDatTit19 = new PdfPCell(new Phrase(txtDireccTrabajo.Text, letraTexto));
                celdDatTit19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit19.Colspan = 2;
                celdDatTit19.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit19);

                //******************************************************

                Doc.Add(tDatTit);
            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : DATOS DEL TITULAR <br>" + ex;
                return;
            }

            //****************************FIN DATOS DE TITULAR*******************************
            //**********************************************************************************

            Chunk Espacio3 = new Chunk("\n");
            Paragraph pEspacio3 = new Paragraph();
            pEspacio3.Alignment = Element.ALIGN_CENTER;
            pEspacio3.Add(Espacio3);
            Doc.Add(pEspacio3);

            //*************************************************************************************
            //****************************DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN***********
            try
            {
                PdfPTable tDatPerReaTransa = new PdfPTable(6);
                tDatPerReaTransa.WidthPercentage = 100;
                tDatPerReaTransa.HorizontalAlignment = 0;
                float[] widthsPerReaTransa = new float[] { .04f, .05f, .03f, .04f, .03f, .02f };
                tDatPerReaTransa.SetWidths(widthsPerReaTransa);

                //*************************SUBTITULO*****************************
                PdfPCell celdPerReTransa = new PdfPCell(new Phrase("2. Identidad de la persona que realiza la Transacción", letraSubtitulos));
                celdPerReTransa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdPerReTransa.Colspan = 6;
                celdPerReTransa.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa);
                //*************************FIN SUBTITULO*****************************


                //**********************************************************************
                PdfPCell celdPerReTransa1 = new PdfPCell(new Phrase("Nombres Completos:", letraEtiquetas));
                celdPerReTransa1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa1);

                PdfPCell celdPerReTransa2 = new PdfPCell(new Phrase(txtNombReaTrans.Text, letraTexto));
                celdPerReTransa2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa2.Colspan = 2;
                celdPerReTransa2.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa2);

                PdfPCell celdPerReTransa3 = new PdfPCell(new Phrase("C.I./Pasaporte/RUC/Otros", letraEtiquetas));
                celdPerReTransa3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa3);

                PdfPCell celdPerReTransa4 = new PdfPCell(new Phrase(txtCiReaTrans.Text, letraTexto));
                celdPerReTransa4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa4.Colspan = 2;
                celdPerReTransa4.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa4);

                //**********************************************************

                PdfPCell celdPerReTransa5 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                celdPerReTransa5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa5);

                PdfPCell celdPerReTransa6 = new PdfPCell(new Phrase(txtDirecReaTrans.Text, letraTexto));
                celdPerReTransa6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa6.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa6);

                PdfPCell celdPerReTransa7 = new PdfPCell(new Phrase("Ciudad:", letraEtiquetas));
                celdPerReTransa7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa7.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa7);

                PdfPCell celdPerReTransa8 = new PdfPCell(new Phrase(txtCiudadReaTrans.Text, letraTexto));
                celdPerReTransa8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa8.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa8);

                PdfPCell celdPerReTransa9 = new PdfPCell(new Phrase("Teléfonos:", letraEtiquetas));
                celdPerReTransa9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa9.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa9);

                PdfPCell celdPerReTransa10 = new PdfPCell(new Phrase(txtTelfReaTrans.Text, letraTexto));
                celdPerReTransa10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa10.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa10);

                //****************************************************************

                PdfPCell celdPerReTransa11 = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                celdPerReTransa11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa11.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa11);

                PdfPCell celdPerReTransa12 = new PdfPCell(new Phrase(txtDescSectorReaTrans.Text, letraTexto));
                celdPerReTransa12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa12.Colspan = 2;
                celdPerReTransa12.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa12);

                PdfPCell celdPerReTransa13 = new PdfPCell(new Phrase("Profesión", letraEtiquetas));
                celdPerReTransa13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa13.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa13);

                PdfPCell celdPerReTransa14 = new PdfPCell(new Phrase(ddlProfesionSocio3.SelectedItem.ToString(), letraTexto));
                celdPerReTransa14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa14.Colspan = 2;
                celdPerReTransa14.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa14);

                //**************************************************

                PdfPCell celdPerReTransa15 = new PdfPCell(new Phrase("Nombre de la Empresa o Lugar de Trabajo:", letraEtiquetas));
                celdPerReTransa15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa15.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa15);

                PdfPCell celdPerReTransa16 = new PdfPCell(new Phrase(txtNombEmpReaTransa.Text, letraTexto));
                celdPerReTransa16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa16.Colspan = 2;
                celdPerReTransa16.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa16);

                PdfPCell celdPerReTransa17 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                celdPerReTransa17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa17.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa17);

                PdfPCell celdPerReTransa18 = new PdfPCell(new Phrase(txtDirecTrabReaTrans.Text, letraTexto));
                celdPerReTransa18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa18.Colspan = 2;
                celdPerReTransa18.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa18);

                //******************************************************

                Doc.Add(tDatPerReaTransa);
            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN <br>" + ex;
                return;
            }

            //****************************FIN DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN***********
            //*************************************************************************************

            Chunk Espacio4 = new Chunk("\n");
            Paragraph pEspacio4 = new Paragraph();
            pEspacio4.Alignment = Element.ALIGN_CENTER;
            pEspacio4.Add(Espacio4);
            Doc.Add(pEspacio4);

            //*************************************************************************************
            //****************************INICIO IDENTIFICACION DE LA TRANSACCION***********
            try
            {
                PdfPTable tDatTransa = new PdfPTable(4);
                tDatTransa.WidthPercentage = 100;
                tDatTransa.HorizontalAlignment = 0;
                float[] widthsDatTransa = new float[] { .05f, .02f, .06f, .02f, };
                tDatTransa.SetWidths(widthsDatTransa);

                //*******************TABLA INTERNA*********************
                PdfPTable tDatTransaInt = new PdfPTable(4);
                tDatTransaInt.WidthPercentage = 100;
                tDatTransaInt.HorizontalAlignment = 0;
                float[] widthsDatTransaInt = new float[] { .03f, .03f, .04f, .05f, };
                tDatTransaInt.SetWidths(widthsDatTransaInt);
                //**********************************************************
                string sEfectivo = "", sCheque = "";
                if (lblefectivocheque.Text == "X")
                    sEfectivo = "X";
                sCheque = "";

                if (lblefectivocheque.Text == "Y")
                    sCheque = "X";
                sEfectivo = "";

                if (lblefectivocheque.Text == "Z")
                    sCheque = "X";
                sEfectivo = "X";

                //*************************SUBTITULO*****************************
                PdfPCell celdDatTransa = new PdfPCell(new Phrase("3. Identificación de la Transacción", letraSubtitulos));
                celdDatTransa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdDatTransa.Colspan = 4;
                celdDatTransa.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa);
                //*************************FIN SUBTITULO*****************************

                //***********************************************************************

                PdfPCell celdDatTransa1 = new PdfPCell(new Phrase("", letraEtiquetas));
                celdDatTransa1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa1);

                PdfPCell celdDatTransa2 = new PdfPCell(new Phrase("MONTO", letraEtiTransa));
                celdDatTransa2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa2);

                PdfPCell celdDatTransa3 = new PdfPCell(new Phrase("TIPO CUENTA EN LA QUE SE REALIZA EL DEPÓSITO", letraEtiTransa));
                celdDatTransa3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa3);

                PdfPCell celdDatTransa4 = new PdfPCell(new Phrase("NRO. CUENTA", letraEtiTransa));
                celdDatTransa4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa4);

                //***********************************************************************

                //********************INICIO DATOS DE LA TABLA INTERNA DE TRANSACCION******************
                //******TITULO***
                PdfPCell celdDatTransaInt1 = new PdfPCell(new Phrase("Tipo de Transacción", letraEtiTransa));
                celdDatTransaInt1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt1.Colspan = 4;
                celdDatTransaInt1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt1);
                //******FIN TITULO***

                //****SUBTITULOS***
                PdfPCell celdDatTransaInt2 = new PdfPCell(new Phrase("Depósito", letraEtiTransa));
                celdDatTransaInt2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt2);

                PdfPCell celdDatTransaInt3 = new PdfPCell(new Phrase("", letraEtiTransa));
                celdDatTransaInt3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt3);

                PdfPCell celdDatTransaInt4 = new PdfPCell(new Phrase("Plazo Fijo", letraEtiTransa));
                celdDatTransaInt4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt4);

                PdfPCell celdDatTransaInt5 = new PdfPCell(new Phrase("Transferencia", letraEtiTransa));
                celdDatTransaInt5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt5);
                //****FIN SUBTITULOS***

                //******INCIO INFORMACION***
                PdfPCell celdDatTransaInt6 = new PdfPCell(new Phrase("Efectivo:", letraEtiTranDet));
                celdDatTransaInt6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt6);

                PdfPCell celdDatTransaInt7 = new PdfPCell(new Phrase(sEfectivo, letraEtiTransa));
                celdDatTransaInt7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt7);

                PdfPCell celdDatTransaInt8 = new PdfPCell(new Phrase("", letraEtiTransa));
                celdDatTransaInt8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt8.Rowspan = 2;
                celdDatTransaInt8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt8);

                PdfPCell celdDatTransaInt9 = new PdfPCell(new Phrase("", letraEtiTransa));
                celdDatTransaInt9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt9.Rowspan = 2;
                celdDatTransaInt9.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt9);

                //**************************************
                PdfPCell celdDatTransaInt10 = new PdfPCell(new Phrase("Cheque:", letraEtiTranDet));
                celdDatTransaInt10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt10.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt10);

                PdfPCell celdDatTransaInt11 = new PdfPCell(new Phrase(sCheque, letraEtiTransa));
                celdDatTransaInt11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt11.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt11);

                PdfPCell celdDatTransaInt12 = new PdfPCell(new Phrase("", letraEtiTransa));
                celdDatTransaInt12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt12.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt12);

                PdfPCell celdDatTransaInt13 = new PdfPCell(new Phrase("", letraEtiTransa));
                celdDatTransaInt13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransaInt13.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransaInt.AddCell(celdDatTransaInt13);
                //******FIN INFORMACION***

                //********************FIN INICIO DATOS DE LA TABLA INTERNA DE TRANSACCION******************


                //*******CELDA EN LA QUE SE INGRESA LA TABLA INTERNA*******
                PdfPCell celdDatTransa5 = new PdfPCell((tDatTransaInt));
                celdDatTransa5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa5);
                //******************************************

                PdfPCell celdDatTransa6 = new PdfPCell(new Phrase(" \n" + Convert.ToDecimal(dt.Rows[0]["monto"].ToString()).ToString("###,###.00"), letragrande));
                celdDatTransa6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa6);

                PdfPCell celdDatTransa7 = new PdfPCell(new Phrase(" \n" + lblProducto.Text, letragrande));
                celdDatTransa7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa7);

                PdfPCell celdDatTransa8 = new PdfPCell(new Phrase(" \n" + lblCuenNumCuenta.Text, letragrande));
                celdDatTransa8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa8);

                //****************************************************************

                PdfPCell celdDatTransa9 = new PdfPCell(new Phrase("\n" + "Los fondos de la presente transacción provienen de: ", letraEtiquetas));
                celdDatTransa9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa9.UseVariableBorders = true;
                celdDatTransa9.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa9.Colspan = 2;
                celdDatTransa9.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa9);

                PdfPCell celdDatTransa10 = new PdfPCell(new Phrase("\n" + " " + txtOrigFondos.Text, letraTexto));
                celdDatTransa10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa10.UseVariableBorders = true;
                celdDatTransa10.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa10.Colspan = 2;
                celdDatTransa10.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa10);

                //****************************************

                PdfPCell celdDatTransa13 = new PdfPCell(new Phrase("\n" + "Los fondos de la presente seran utilizados en: ", letraEtiquetas));
                celdDatTransa13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa13.Colspan = 2;
                celdDatTransa13.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa13);

                PdfPCell celdDatTransa14 = new PdfPCell(new Phrase("\n" + " " + txtUtilizFondOrg.Text, letraTexto));
                celdDatTransa14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa14.Colspan = 2;
                celdDatTransa14.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa14);

                Doc.Add(tDatTransa);
            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : IDENTIFICACION DE LA TRANSACCIÓN <br>" + ex;
                return;
            }
            //****************************FIN IDENTIFICACION DE LA TRANSACCION***********
            //*************************************************************************************

            Chunk Espacio5 = new Chunk("\n");
            Paragraph pEspacio5 = new Paragraph();
            pEspacio5.Alignment = Element.ALIGN_CENTER;
            pEspacio5.Add(Espacio5);
            Doc.Add(pEspacio5);

            //*************************************************************************************
            //*****************************INICIO DE DECLARACION DE FONDOS*************************
            try
            {
                Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tDatDecFondos = new PdfPTable(1);
                tDatDecFondos.WidthPercentage = 100;
                tDatDecFondos.HorizontalAlignment = 0;
                float[] widthsDatDecFondos = new float[] { .1f };
                tDatDecFondos.SetWidths(widthsDatDecFondos);

                //*************************SUBTITULO*****************************
                PdfPCell celdDecFondos = new PdfPCell(new Phrase("4. Declaración de fondos:", letraSubtitulos));
                celdDecFondos.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdDecFondos.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatDecFondos.AddCell(celdDecFondos);
                //*************************FIN SUBTITULO*****************************

                PdfPCell celdDecFondos1 = new PdfPCell(new Phrase("RECEPCIÓN DE FONDOS", letraDeclaFondos));
                celdDecFondos1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatDecFondos.AddCell(celdDecFondos1);

                PdfPCell celdDecFondos2 = new PdfPCell(new Phrase("Declaro que los fondos entregados a la Cooperativa de Ahorro y Credito CREA.Ltda, no provienen de ninguna actividad ilícita, " +
                                                                  " ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la ley de Sustancias Estupefacientes Psicotropicas o " +
                                                                  "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Ativos y del Financiamiento de delitos. Igualmente que los " +
                                                                  "recursos que poseeo provienen de actividades que no se encuentran dentro de las contempladas por la Ley como ilícitas, por lo que eximo a la " +
                                                                  "Cooperativa de Ahorro y Credito CREA.Ltda., de toda responsabilidad, inclusive respecto a terceros, si esta información fuese falsa o erronea.", letraDecFonTexto));
                celdDecFondos2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatDecFondos.AddCell(celdDecFondos2);

                PdfPCell celdDecFondos3 = new PdfPCell(new Phrase("DESTINO DE FONDOS", letraDeclaFondos));
                celdDecFondos3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatDecFondos.AddCell(celdDecFondos3);

                PdfPCell celdDecFondos4 = new PdfPCell(new Phrase("Declaro que los fondos recibidos de la Cooperativa de Ahorro y Crédito CREA.Ltda. no seran destinados a ninguna actividad ilícita, " +
                                                                  "ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la Ley de Sustancias estupefacientes Psicotropicas o " +
                                                                  "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Activos y del Financiamiento de delitos.", letraDecFonTexto));
                celdDecFondos4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatDecFondos.AddCell(celdDecFondos4);

                Doc.Add(tDatDecFondos);
            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : DECLARACIÓN DE FONDOS <br>" + ex;
                return;
            }

            //*****************************FIN DE DECLARACION DE FONDOS*************************
            //*************************************************************************************

            Chunk Espacio6 = new Chunk("\n");
            Paragraph pEspacio6 = new Paragraph();
            pEspacio6.Alignment = Element.ALIGN_CENTER;
            pEspacio6.Add(Espacio5);
            Doc.Add(pEspacio5);

            //******************************************************************************************
            //*********************INICIO AUTORIZACIÓN*******************************************
            try
            {
                Font letraAutoriza = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tDatAutoriza2 = new PdfPTable(3);
                tDatAutoriza2.WidthPercentage = 100;
                tDatAutoriza2.HorizontalAlignment = 0;
                float[] widthsAutoriza2 = new float[] { .04f, .04f, .04f };
                tDatAutoriza2.SetWidths(widthsAutoriza2);


                PdfPTable tDatAutoriza1 = new PdfPTable(2);
                tDatAutoriza1.WidthPercentage = 100;
                tDatAutoriza1.HorizontalAlignment = 0;
                float[] widthstDatAutoriza1 = new float[] { .04f, .04f };
                tDatAutoriza1.SetWidths(widthstDatAutoriza1);



                //*************************SUBTITULO*****************************
                PdfPCell celdAutoiza = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                celdAutoiza.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdAutoiza.HorizontalAlignment = Element.ALIGN_LEFT;
                celdAutoiza.Colspan = 2;
                tDatAutoriza1.AddCell(celdAutoiza);


                PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("Conocedor(a) de las disposiciones de la ley para prevenir el Lavado de Activos, autorizo expresamente a la Cooperativa de Ahorro y Crédito CREA Ltda., " +
                                  "a realizar los análisis y verificaciones que considere necesarios; así como a las autoridades competentes en caso de llegar a determinar la existencia de operaciones " +
                                  "y/o transacciones inusuales e injustificadas.\n\n\n", letraDeclaFondos));
                celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdAutoiza1.Colspan = 2;
                tDatAutoriza1.AddCell(celdAutoiza1);

                PdfPCell celdAutoiza2 = new PdfPCell(new Phrase("___________________________________\n"
                    + "Firma del socio titular\n"
                    + txtRazonSocial.Text, letraDeclaFondos));
                celdAutoiza2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza2);

                PdfPCell celdAutoiza3 = new PdfPCell(new Phrase("___________________________________\n"
                + "Firma de la persona que realiza la transacción\n"
                + "cuando es distinta al socio directo/titular", letraDeclaFondos));
                celdAutoiza3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza3);




                PdfPCell celControlInt = new PdfPCell(new Phrase("6. Control Interno ", letraSubtitulos));
                celControlInt.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celControlInt.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celControlInt.HorizontalAlignment = Element.ALIGN_LEFT;
                celControlInt.Colspan = 3;
                tDatAutoriza2.AddCell(celControlInt);

                PdfPCell celdAutoiza4 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                + "Firma del funcionario que verifica la información", letraDeclaFondos));
                celdAutoiza4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza2.AddCell(celdAutoiza4);

                PdfPCell celdAutoiza5 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                + "Firma Jefe de Agencia y/o Supervisor de Ventanillas", letraDeclaFondos));
                celdAutoiza5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza2.AddCell(celdAutoiza5);

                PdfPCell celdAutoiza6 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                + "Firma del oficial de cumplimiento", letraDeclaFondos));
                celdAutoiza6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza2.AddCell(celdAutoiza6);


                Doc.Add(tDatAutoriza1);
                Doc.Add(tDatAutoriza2);

                //*************************FIN SUBTITULO*****************************

                //PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                //celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdAutoiza1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                //celdAutoiza1.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatAutoriza.AddCell(celdAutoiza1);

            }
            catch (Exception ex)
            {
                lblmensaje.Text = "Exception : AUTORIZACIÓN <br>" + ex;
                return;
            }

            Doc.Close();
            string path = fics;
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
            lblmensaje.Text = "Exception : LICITUD DE FONDOS <br>" + ex;
        }

    }
    protected void ddlSubCodOcupaInd2_TextChanged(object sender, EventArgs e)
    {
        txtSudCod2.Text = ddlSubCodOcupaInd2.SelectedValue;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd2.SelectedValue, out sError);
            ddlDesOcupaInd2.DataSource = dtj.Tables[0];
            ddlDesOcupaInd2.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd2.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd2.DataBind();
        }
        catch { }
        txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;
    }
    protected void ddlDesOcupaInd2_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;
    }
    protected void ddlDesOcupaInd_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue; 
    }
}

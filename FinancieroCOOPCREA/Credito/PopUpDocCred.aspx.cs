using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;
using CapaDeDatosCredito;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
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

public partial class Credito_PopUpDocCred : System.Web.UI.Page
{
    string sPV_Error, sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    int sGarante = 0;
    string sDiasVista = "";
    decimal sValorTitular = 0;
    decimal sValorGarante = 0;
    const string CODIGO_OPCION = "PopUpDocCred";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try { 
            lblNumeroCredito.Text = Request.QueryString["sNumeroCredito"].ToString();
            lblCodigoSocio.Text   = Request.QueryString["sCodigoSocio"].ToString();
            lblTipoDocumento.Text = Request.QueryString["sTipoDocumento"].ToString();
            lblNombreOficial.Text = Request.QueryString["sOficial"].ToString();
            lblProducto.Text = Request.QueryString["sProducto"].ToString();

            if (lblTipoDocumento.Text == "TA")
            { ImprimeTablaAmortizaconPDF(); }
            if (lblTipoDocumento.Text == "PG")
            { ImprimePagarePDF(lblNumeroCredito.Text, lblCodigoSocio.Text, "S"); }
            if (lblTipoDocumento.Text == "LQ")
            { ImprimeLiquidacionCreditoPDF(); }
            }
            catch(Exception ex)
            {
                OKMessageBox1.ShowMessage(""+ex);
                return;
            }
        }
    }

    //private void CargarPagare()
    //{
    //    ImpPagarePDF();

    //    //try
    //    //{
    //    //    objGeneral objGen = (objGeneral)Session["servidor"];
    //    //    DataSet ds = ((new clsComprasBandeja(objGen)).ListaPDFRIDE(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text, lblCodigoSocio.Text, out sPV_Error, out sError));


    //    //    if (sError.Length == 0)
    //    //    {
    //    //        if (sPV_Error.Length == 0)
    //    //        {
    //    //            string sNombreArchivoPDF = "001";
    //    //            string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
    //    //                                   sNombreDirectorio = "tmpCred", //****nombre de la carpeta en donde se va guardar los archivos.
    //    //                                   sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
    //    //            string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
    //    //            Directory.CreateDirectory(rutaPrin);

    //    //            byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[12]));
    //    //            string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

    //    //            File.Delete(sFile);//***Eliminamos el Archivo 

    //    //            FileStream fs = new FileStream(sFile, FileMode.Create);

    //    //            fs.Write(bits, 0, Convert.ToInt32(bits.Length));
    //    //            fs.Close();
    //    //            System.Diagnostics.Process obj = new System.Diagnostics.Process();
    //    //            obj.StartInfo.FileName = sFile;
    //    //            obj.Start();


    //    //            IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + sUnidad + "&NOMBRE_DIRECTORIO=" + sNombreDirectorio + "&NOMBRE_ARCHIVO=" + sNombreArchivo;
    //    //        }
    //    //        else
    //    //        {
    //    //            OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : VISUALIZAR PDF");
    //    //        }
    //    //    }
    //    //    else
    //    //    {
    //    //        OKMessageBox1.ShowMessage(sError, "ERROR : VISUALIZAR PDF");
    //    //    }
    //    //}
    //    //catch (Exception ex)
    //    //{
    //    //    StackTrace st = new StackTrace(ex, true);
    //    //    StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //    //    string fileName = frame.GetFileName();
    //    //    string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //    //    int linea = frame.GetFileLineNumber();
    //    //    int columna = frame.GetFileColumnNumber();
    //    //    int codigo = frame.GetHashCode();

    //    //    OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de visualizar el DOCUMENTO..." + "<br>" +
    //    //                              "Mensaje de Error: " + ex.Message + "<br>" +
    //    //                              "Número Línea: " + linea + "<br>" +
    //    //                              "Nombre del Archivo: " + fileName, "Exception : VISUALIZAR PDF POPUP");
    //    //}

    //}

    private void CargarLiquidacion()
    {
        ImprimeLiquidacionCreditoPDF();
        //try
        //{
        //    objGeneral objGen = (objGeneral)Session["servidor"];
        //    DataSet ds = ((new clsComprasBandeja(objGen)).ListaPDFRIDE(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text, lblCodigoSocio.Text, out sPV_Error, out sError));


        //    if (sError.Length == 0)
        //    {
        //        if (sPV_Error.Length == 0)
        //        {
        //            string sNombreArchivoPDF = "001";
        //            string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
        //                                   sNombreDirectorio = "tem_ride", //****nombre de la carpeta en donde se va guardar los archivos.
        //                                   sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
        //            string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
        //            Directory.CreateDirectory(rutaPrin);

        //            byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[12]));
        //            string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

        //            File.Delete(sFile);//***Eliminamos el Archivo 

        //            FileStream fs = new FileStream(sFile, FileMode.Create);

        //            fs.Write(bits, 0, Convert.ToInt32(bits.Length));
        //            fs.Close();
        //            System.Diagnostics.Process obj = new System.Diagnostics.Process();
        //            obj.StartInfo.FileName = sFile;
        //            obj.Start();


        //            IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + sUnidad + "&NOMBRE_DIRECTORIO=" + sNombreDirectorio + "&NOMBRE_ARCHIVO=" + sNombreArchivo;
        //        }
        //        else
        //        {
        //            OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : VISUALIZAR PDF");
        //        }
        //    }
        //    else
        //    {
        //        OKMessageBox1.ShowMessage(sError, "ERROR : VISUALIZAR PDF");
        //    }
        //}
        //catch (Exception ex)
        //{
        //    StackTrace st = new StackTrace(ex, true);
        //    StackFrame frame = st.GetFrame(st.FrameCount - 1);

        //    string fileName = frame.GetFileName();
        //    string nombreMetodo = frame.GetMethod().DeclaringType.Name;
        //    int linea = frame.GetFileLineNumber();
        //    int columna = frame.GetFileColumnNumber();
        //    int codigo = frame.GetHashCode();

        //    OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de visualizar el DOCUMENTO..." + "<br>" +
        //                              "Mensaje de Error: " + ex.Message + "<br>" +
        //                              "Número Línea: " + linea + "<br>" +
        //                              "Nombre del Archivo: " + fileName, "Exception : VISUALIZAR PDF POPUP");
        //}


    }

    //private void CargarTablaAmortizacion()
    //{
    //    try
    //    {
    //        objGeneral objGen = (objGeneral)Session["servidor"];
    //        DataSet ds = ((new clsComprasBandeja(objGen)).ListaPDFRIDE(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text, lblCodigoSocio.Text, out sPV_Error, out sError));


    //        if (sError.Length == 0)
    //        {
    //            if (sPV_Error.Length == 0)
    //            {
    //                string sNombreArchivoPDF = "001";
    //                string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
    //                                       sNombreDirectorio = "tem_ride", //****nombre de la carpeta en donde se va guardar los archivos.
    //                                       sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
    //                string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
    //                Directory.CreateDirectory(rutaPrin);

    //                byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[12]));
    //                string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

    //                File.Delete(sFile);//***Eliminamos el Archivo 

    //                FileStream fs = new FileStream(sFile, FileMode.Create);

    //                fs.Write(bits, 0, Convert.ToInt32(bits.Length));
    //                fs.Close();
    //                System.Diagnostics.Process obj = new System.Diagnostics.Process();
    //                obj.StartInfo.FileName = sFile;
    //                obj.Start();


    //                IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + sUnidad + "&NOMBRE_DIRECTORIO=" + sNombreDirectorio + "&NOMBRE_ARCHIVO=" + sNombreArchivo;
    //            }
    //            else
    //            {
    //                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VISUALIZAR PDF", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //                if (sMensajeErrorAUDI.Length == 0)
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VISUALIZAR PDF");
    //                    return;
    //                }
    //                else
    //                {
    //                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                    return;
    //                }
    //            }
    //        }
    //        else
    //        {
               
    //            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VISUALIZAR PDF", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //            if (sMensajeErrorAUDI.Length == 0)
    //            {
    //                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VISUALIZAR PDF");
    //                return;
    //            }
    //            else
    //            {
    //                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //                return;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

          
    //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR PDF POPUP", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //        if (sMensajeErrorAUDI.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR PDF POPUP");
    //            return;
    //        }
    //        else
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //            return;
    //        }
    //    }
    //}

    r2d2 r = new r2d2();
    private byte[] bits;

    private void ImpPagarePDF()
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Pagare_" + sIP + ".pdf";
            lblRutasArchivos.Text = fic;

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            //DATOS DEL CREDITO 
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + lblCodigoSocio.Text, out sError));

            //----DATOS SOCIOS PAGARE--
            DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(lblCodigoSocio.Text, lblNumeroCredito.Text, objUse.SCodigoEmp, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SOCIO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SOCIO PAGARE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet diasVista = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                     + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                     + "where t.numero_credito = c.numero_credito "
                     + "and   c.numero_credito = " + lblNumeroCredito.Text, out sError));
            if (diasVista.Tables[0].Rows.Count != 0)
            {
                sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
            }
            else
            {
                sDiasVista = "0";
            }


            //----DATOS DEL CRÉDITO PAGARE
            DataSet d1 = ((new clsSolicitudCredito(objGen)).DatosImpresionPagare(lblNumeroCredito.Text, lblCodigoSocio.Text, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CREDITO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CREDITO PAGARE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CREDITO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CREDITO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //-----DATOS GARANTES PAGARE---
            DataSet dsGar = (new clsSolicitudCredito((objGeneral)Session["servidor"])).DatosGarantesImpPag(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text,
                                                                                                         out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS GARANTES PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS GARANTES PAGARE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GARANTES PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GARANTES PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //----DATOS DEL CRÉDITO CODEUDOR
            DataSet dCod = ((new clsGarantias(objGen)).ComprobarCodeudor(lblNumeroCredito.Text, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CREDITO CODEUDOR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CREDITO CODEUDOR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CREDITO CODEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CREDITO CODEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet dtSuc = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_sucursales where codigo_sucursal = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SUCURSAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string porpagar = "";
            string NumCuotas = "";
            string fecha_credito = "";
            string ciudad = "";
            string sCiudad = "";
            string sTasaInteres = "";

            if (d1.Tables[0].Rows.Count != 0)
            {
                porpagar = d1.Tables[0].Rows[0]["MONTO_REAL"].ToString();
                NumCuotas = d1.Tables[0].Rows[0]["NUM_CUOTAS"].ToString();
                fecha_credito = d1.Tables[0].Rows[0]["fecha_credito"].ToString();
                ciudad = d1.Tables[0].Rows[0]["DESCRIPCION_DIR_SOCIO"].ToString().Trim();
                sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString().Trim();
                sTasaInteres = d1.Tables[0].Rows[0]["tasa_interes"].ToString().Trim();
            }

            /**************************PASAR DE NUMEROS A LETRAS*****************************/
            string sLec = "";
            string sTo = "";
            double dH = 0;

            dH = Convert.ToDouble(porpagar);

            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            /**************************FIN PASAR DE NUMEROS A LETRAS*****************************/



            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(30, 30, 35, 18); // izq, der  / arriba, abajo
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            PdfPTable tFirmasP = new PdfPTable(2);
            tFirmasP.WidthPercentage = 100;
            tFirmasP.TotalWidth = page.Width - 90;
            tFirmasP.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasP = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasP);

            PdfPTable tFirmasG = new PdfPTable(2);
            tFirmasG.WidthPercentage = 100;
            tFirmasG.TotalWidth = page.Width - 90;
            tFirmasG.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasG = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasG);

            PdfPTable tParrafos = new PdfPTable(3);
            tParrafos.WidthPercentage = 100;
            tParrafos.TotalWidth = page.Width - 90;
            tParrafos.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos = new float[] { .3f, .3f, .3f };
            tParrafos.SetWidths(widthstParrafos);


            PdfPTable tParrafos1 = new PdfPTable(3);
            tParrafos1.WidthPercentage = 100;
            tParrafos1.TotalWidth = page.Width - 90;
            tParrafos1.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos1 = new float[] { .3f, .3f, .3f };
            tParrafos1.SetWidths(widthstParrafos1);


            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalor1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font letraNroCred = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

            //------TITULO--------------

            /*PdfPCell celdaP = new PdfPCell(new Phrase("No.   " + sNumCreditox + "\n", letraNroCred));
            celdaP.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdaP.Colspan = 3;
            //tParrafos.AddCell(celdaP);
            PdfPCell celdaP1 = new PdfPCell(new Phrase("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de Cuenca o en el lugar que fuera demandado o solicitado a la orden de la "
            + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
            + "la misma que será cancelada mediante vencimientos sucesivos que tiene los plazos de vista que se adjunta en la tabla de amortización "
            + "al presente documento, en dinero en efectivo y a mí (nuestra) entera satisfacción.\n"

            + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mí(nuestra) cuenta "
            + "todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagaré(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta "
            + "obligación, calculando de acuerdo con lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor capital vencido y no pagado hasta la total "
            + "cancelación del crédito.\n"

            + "En caso de incurrir en mora en el pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los pagos no vencidos aún, por cuyo motivo "
            + "el acreedor unilateralmente y con su sola aseveración sin que medie notificación o formalidad alguna, podrá declarar de plazo vencido toda la obligación y entonces se consideran de plazo vencido "
            + "todas las obligaciones cuyos vencimientos se hubieran anticipado como consecuencia de la aplicación de esta cláusula de aceleración de pagos pactada.\n"

            + "Autorizo para que en este caso de mora disponga de los valores que en mí(nuestra) cuenta mantengo(mos) en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, "
            + "los gastos ocasionados por la mora, sin que deba para esto la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " dar aviso alguno ni reciba nueva autorización.\n"

            + "Así también me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no "
            + "podrá hacerse por partes ni aun por mis (nuestros) herederos o sucesores.\n"

            + "En caso de juicio, renuncio(amos) fuero, domicilio y, en todo lo relativo a este instrumento, expresamente quedo(amos) sometido(s) a los jueces competentes a elección del acreedor y, a la vía ejecutiva o procedimiento que corresponda, obligándome (nos), irrevocablemente, al fiel cumplimiento de lo aquí estipulado\n"

            + "Conforme lo que manda el artículo 55.1 del Código Orgánico General de Procesos, expresamente acepto que, para efectos de citación electrónica / telemática o notificación judicial o extrajudicial, se realice a mi correo electrónico "+ dtDatos.Tables[0].Rows[0]["email"].ToString() + ", el cual es de mi propiedad y titularidad por tanto, declaro que este medio será plenamente válido\n"

            + "Sin protesto, eximiendo a la Cooperativa acreedora de presentación para el pago y aviso por falta del mismo.\n\n"

            + "Para constancia firmamos en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() +", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n\n\n"
            , letravalor1));
            celdaP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdaP1.Colspan = 3;*/
            //tParrafos.AddCell(celdaP1);

            iTextSharp.text.Chunk c = new iTextSharp.text.Chunk
            ("\n\nNo.   " + lblNumeroCredito.Text + "                                     \n\n\n", letraNroCred);
            iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
            p.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            p.Font.IsBold();
            p.Add(c);

            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            ("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + " o en el lugar que fuera demandado o solicitado a la orden de la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
              + "la misma será cancelada mediante vencimientos sucesivos, que tienen los plazos de vista que se adjunta en la tabla de amortización "
              + "al presente documento, en dinero en efectivo y a mí (nuestra) entera satisfacción." + "\n"

              + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mi (nuestra) cuenta"
              + " todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagaré(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta"
              + " obligación, calculando de acuerdo con lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor del capital vencido y no pagado hasta la total"
              + " cancelación del crédito." + "\n"

              + "En caso de incurrir en mora en el pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los " +
              "pagos no vencidos aún; por cuyo motivo, el acreedor unilateralmente y con su sola aseveración, sin que medie notificación o formalidad alguna " +
              "podrá declarar de plazo vencido toda la obligación y entonces se considerarán de plazo vencido todas las obligaciones cuyos vencimientos se hubieran " +
              "anticipado como consecuencia de la aplicación de esta cláusula de aceleración de pagos pactada." + "\n"

              + "Autorizo para que en caso de mora disponga de los valores que en mi (nuestra) cuenta mantengo(amos) en la  COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, intereses y los gastos ocasionados por la mora, sin que deba para esto la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " dar aviso alguno ni reciba nueva autorización." + "\n"

              + "Asimismo, me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no podrá "
              + "hacerse por partes ni aún por mis (nuestros) herederos o sucesores." + "\n"

              + "En caso de juicio, renuncio(amos) fuero, domicilio y, en todo lo relativo a este instrumento, expresamente quedo(amos) sometido(s) a los jueces competentes a elección del acreedor y, a la vía ejecutiva o procedimiento que corresponda, obligándome (nos), irrevocablemente, al fiel cumplimiento de lo aquí estipulado." + "\n"

              + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa y acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código Orgánico General de Procesos, o mediante cualquier otro medio de notificación que, " +
                "a su discreción, la entidad considere apropiado. Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente válidos y suficientes.\n"

              + "Sin protesto, eximiendo a la Cooperativa acreedora de presentación para el pago y aviso por falta del mismo." + "\n\n"

              + "Para constancia firmamos en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n", letravalor1);
            //+ "Para constacia firmamos en la ciudad de " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 9));
            //System.DateTime.Now.ToString("dd/MM/yyyy")
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p1.Font.IsBold();
            p1.Add(c1);
            Doc.Add(p);
            Doc.Add(p1);
            //Doc.Add(tParrafos);

            string s = "";
            string sSocio = "";
            string sCedSocio = "";
            string nomConyug = "";
            string cedCon = "";
            string nomCodeud = "";
            string cedCodeud = "";

            if (dti.Tables[0].Rows.Count != 0)
            {
                s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
            }

            /*if (dti.Tables[0].Rows.Count != 0)
            {
                sSocio = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Trim();//
                sCedSocio = txtNorIdentificacion.Text;
            }*/

            sSocio = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
            sCedSocio = dtDatos.Tables[0].Rows[0]["mcli_numero_id"].ToString().Trim();;

            if (dti.Tables[0].Rows.Count != 0)
            {
                nomConyug = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim();
                cedCon = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString().Trim();
            }

            bool tieneConyuge = false;
            bool sFirmaConyuge = false;
            bool tieneCodeudor = false;
            bool sFirmaCodeudor = false;

            if (s.Equals("1") || s.Equals("5"))
                tieneConyuge = true;

            if (dti.Tables[0].Rows.Count != 0)
            {
                if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    sFirmaConyuge = true;
            }

            if (dCod.Tables[0].Rows.Count != 0)
            {
                tieneCodeudor = true;
                sFirmaCodeudor = true;
                nomCodeud = dCod.Tables[0].Rows[0]["NOMBRE"].ToString();
                cedCodeud = dCod.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
            }

            if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
            {
                if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                {
                    PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n"
                    + "DEUDOR: " + sSocio + "\n"
                    + "RUC:       " + sCedSocio + "\n"
                    + "COMPARECIENTE : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                    + "CI:             " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                    celd.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd.Colspan = 2;
                    tFirmasP.AddCell(celd);
                    /*PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Compareciente: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n"
                            + "APODERADO DEL \nDEUDOR: " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                    celd.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.Colspan = 2;
                    tFirmasP.AddCell(celd);*/

                    PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                    + "Codeudor: " + nomConyug + "\n"
                    + "CI:            " + cedCon, letravalor));
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tFirmasP.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO   "
                    + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 2;
                    tFirmasP.AddCell(celd2);

                    tFirmasP.AddCell(celd);
                    tFirmasP.AddCell(celd1);

                    Doc.Add(tFirmasP);
                }
                else
                {
                    PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                    + "Socio: " + sSocio + "\n"
                    + "CI:      " + sCedSocio, letravalor));
                    celd.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tFirmasP.AddCell(celd);

                    PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                    + "Codeudor: " + nomConyug + "\n"
                    + "CI:            " + cedCon, letravalor));
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    tFirmasP.AddCell(celd1);


                    PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO   "
                    + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 2;
                    tFirmasP.AddCell(celd2);

                    tFirmasP.AddCell(celd);
                    tFirmasP.AddCell(celd1);

                    Doc.Add(tFirmasP);
                }
            }
            else
            {

                if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                {
                    if (tieneCodeudor && sFirmaCodeudor)//--Si tiene codeudor
                    {
                        PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                        + "Compareciente: " + sSocio + "\n"
                        + "CI:       " + sCedSocio + "\n"
                        + "APODERADO DEL DEUDOR : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                        + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd);
                        //---

                        //---
                        PdfPCell celd1 = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                        + "Codeudor: " + nomCodeud + "\n"
                        + "CI:            " + cedCodeud, letravalor));
                        celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd1);

                        PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.Colspan = 2;
                        tFirmasP.AddCell(celd2);

                        tFirmasP.AddCell(celd);
                        tFirmasP.AddCell(celd1);

                        Doc.Add(tFirmasP);
                    }
                    else
                    {
                        PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Compareciente: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n"
                            + "APODERADO DEL DEUDOR : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd.Colspan = 2;
                        tFirmasP.AddCell(celd);

                        PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.Colspan = 2;
                        tFirmasP.AddCell(celd2);

                        tFirmasP.AddCell(celd);
                        Doc.Add(tFirmasP);
                    }
                }
                else
                {
                    if (tieneCodeudor && sFirmaCodeudor)
                    {
                        PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                        + "Socio: " + sSocio + "\n"
                        + "CI:       " + sCedSocio + "\n\n", letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd);
                        //---

                        //---
                        PdfPCell celd1 = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                        + "Codeudor: " + nomCodeud + "\n"
                        + "CI:            " + cedCodeud, letravalor));
                        celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd1);

                        PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.Colspan = 2;
                        tFirmasP.AddCell(celd2);

                        tFirmasP.AddCell(celd);
                        tFirmasP.AddCell(celd1);
                        Doc.Add(tFirmasP);
                    }
                    else
                    {
                        PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                        + "Socio: " + sSocio + "\n"
                        + "CI:       " + sCedSocio + "\n\n", letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd.Colspan = 2;
                        tFirmasP.AddCell(celd);

                        PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.Colspan = 2;
                        tFirmasP.AddCell(celd2);

                        tFirmasP.AddCell(celd);
                        Doc.Add(tFirmasP);
                    }
                }
            }

            if (tieneConyuge && sFirmaConyuge)//******VALIDA SI TIENE CONYUGE Y SI FIRMA
            {
                Doc.NewPage();

                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que "
                + "debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al lugar en el que demande el acreedor. Sin Protesto.", letravalor1));
                    celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaP6.Colspan = 3;
                    //tParrafos1.AddCell(celdaP6);

                    iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
                        ("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                          + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que"
                          + " debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                          + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al lugar en el "
                          + "que demande el acreedor." + "\n\n"

                          + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa " +
                            "y acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código " +
                            "Orgánico General de Procesos, o mediante cualquier otro medio de notificación que, a su discreción, la entidad considere " +
                            "apropiado. Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente " +
                            "válidos y suficientes.", letravalor1);

                    iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
                    p4.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                    p4.Add(c4);
                    Doc.Add(p4);
                }

            }
            else
            {
                Doc.NewPage();

                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que "
                + "debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + "aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto.\n\n", letravalor1));
                    celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaP6.Colspan = 3;
                    //tParrafos1.AddCell(celdaP6);

                    iTextSharp.text.Chunk c5 = new iTextSharp.text.Chunk
                       ("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                         + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que"
                         + " debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                         + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al "
                         + "lugar en el que demande el acreedor." + "\n\n"

                         + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa y " +
                         "acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código Orgánico " +
                         "General de Procesos, o mediante cualquier otro medio de notificación que, a su discreción, la entidad considere apropiado. " +
                         "Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente válidos y suficientes.", letravalor1);

                    iTextSharp.text.Paragraph p5 = new iTextSharp.text.Paragraph();
                    p5.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                    p5.Add(c5);
                    Doc.Add(p5);
                }

            }

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                PdfPCell celdaP7 = new PdfPCell(new Phrase("Exímase de presentación para el pago, así como de avisos por falta del mismo.\n\n"
            + "En Cuenca, " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n", letravalor1));
                celdaP7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP7.Colspan = 3;
                //tParrafos1.AddCell(celdaP7);

                iTextSharp.text.Chunk c22 = new iTextSharp.text.Chunk
               ("Sin Protesto. Exímase de presentación para el pago así como de avisos por falta del mismo." + "\n\n"
                + "En " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n", letravalor1);

                iTextSharp.text.Paragraph p22 = new iTextSharp.text.Paragraph();
                p22.Add(c22);
                Doc.Add(p22);
            }


            Doc.Add(tParrafos1);


            //****************FIRMAS GARANTES****************

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    //*****CUANDO EL ESTADO CIVIL DEL GARANTE ES CASADO O UNION LIBRE
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL COYUGE DEL GARANTE
                        {

                            PdfPCell celdG = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("\n\n\n            f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n"
                            + "CI:            " + dsGar.Tables[0].Rows[i]["CEDULA_GARANTE_CONY"].ToString().Trim(), letravalor));
                            celdG1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG1);

                        }
                        else
                        {
                            if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString().Trim() == "3")
                            {
                                PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                                + "Compareciente: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n"
                                + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n"
                                + "CI:      " + dsGar.Tables[0].Rows[i]["APONUMID_GAR"].ToString().Trim(), letravalor));
                                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                                celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdG3.Colspan = 2;
                                tFirmasG.AddCell(celdG3);
                            }
                            else
                            {
                                PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                               + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                               + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                                celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdG3.Colspan = 2;
                                tFirmasG.AddCell(celdG3);
                            }
                        }
                    }
                    else
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")
                        {
                            PdfPCell celdG = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("\n\n\n            f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n"
                            + "CI:            " + dsGar.Tables[0].Rows[i]["CEDULA_GARANTE_CONY"].ToString().Trim(), letravalor));
                            celdG1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG1);
                        }
                        else if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString().Trim() == "3")
                        {
                            PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Compareciente: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n"
                            + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["APONUMID_GAR"].ToString().Trim(), letravalor));
                            celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG5.Colspan = 2;
                            tFirmasG.AddCell(celdG5);
                        }
                        else
                        {
                            PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG5.Colspan = 2;
                            tFirmasG.AddCell(celdG5);
                        }

                        t.salto();
                    }
                }

                Doc.Add(tFirmasG);
            }
            else
            {
                /*PdfPCell celdG7 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                + "Garante: " + "\n"
                + "CI:      " + "\n", letravalor));
                celdG7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdG7.Colspan = 2;
                tFirmasG.AddCell(celdG7);

                Doc.Add(tFirmasG);*/
            }
            //********************FIN FIRMAS GARANTES****************************


            //---NUEVA PAGINA


            //Doc.NewPage();
            //-------------
            iTextSharp.text.Chunk c28 = new iTextSharp.text.Chunk
             ("AUTORIZACION Y SOLICITUD", iTextSharp.text.FontFactory.GetFont("Tahoma", 14, iTextSharp.text.Font.BOLD));

            iTextSharp.text.Paragraph p28 = new iTextSharp.text.Paragraph();
            p28.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p28.Add(c28);
            //Doc.Add(p28);


            iTextSharp.text.Chunk c29 = new iTextSharp.text.Chunk
            ("Declaro (amos) que la información que he suministrado es verídica y doy (damos) mi (nuestros) consentimiento(s) expreso(s) e irrevocable(s)"
            + " a la vez que solicito a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " O a quien sea en el futuro el acreedor del crédito solicitado para:" + "\n"


            + "          a) Consultar en cualquier tiempo, en los buros de crédito autorizado por la SEPS, toda la información relevante para conocer mi desempeño como deudor"
            + ", mi capacidad de pago o para valorar el riesgo futuro de concederme un crédito." + "\n"


            + "          b) Reportar a los buros de créditos autorizado por, la SEPS, La información crediticia, tanto sobre el cumplimiento oportuno como sobre el incumplimiento"
            + " si lo hubiere, de mis obligaciones crediticias, de tal forma que estas presenten una información veraz, pertinente, completa, actualizada y exacta "
            + "de mi desempeño como deudor después de haber cruzado y procesado diversos datos útiles para obtener una información significativa." + "\n"

            + "          c) Conservar, tanto por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Como por los Buros de Créditos Autorizados por las SIBS la información crediticia, "
            + "con las debidas actualizaciones y durante el periodo necesario señalado en sus reglamentos a la información indicada en los literales b) y d) de esta autorización y solicitud." + "\n"


            + "          d) Suministrar a los Buros de Créditos Autorizado por la SIBS datos relativos a mis solicitudes de crédito, así como otros atinentes a mis relaciones comerciales, financieras y en general "
            + "socioeconómicas que yo haya entregado o que consten en registros públicos, bases de datos públicas o documentos públicos." + "\n"


            + "La presente autorización y solicitud no me (nos) impedirá ejercer mí (nuestros) derecho(s) a corroborar en cualquier tiempo que la información suministrada es veraz, completa, exacta"
            + " y actualizada, y en caso de que no lo sea, a que se informe sobre las correcciones efectuadas." + "\n"

            + "Declaro (amos) haber leído cuidadosamente el contenido de , la presente autorización y solicitud, además haber comprendido a cabalidad, razón por la cual entiendo (demos) sus alcances y sus implicación. \n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10));

            iTextSharp.text.Paragraph p29 = new iTextSharp.text.Paragraph();
            p29.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p29.Add(c29);
            //Doc.Add(c29);

            if (tieneConyuge && sFirmaConyuge)//***VALIDA SI TIENE CONYUGE Y SI FIRMA
            {

                iTextSharp.text.Chunk c30 = new iTextSharp.text.Chunk
                ("       f.) ___________________________                     f.) ___________________________" + "\n");

                iTextSharp.text.Chunk c31 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c32 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 53), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c33 = new iTextSharp.text.Chunk
                ("Codeudor: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c34 = new iTextSharp.text.Chunk
                (t.igualaDer(nomConyug.Trim(), 53) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c35 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c36 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 70), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c37 = new iTextSharp.text.Chunk
                ("CI:            ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c38 = new iTextSharp.text.Chunk
                (t.igualaDer(cedCon.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));


                iTextSharp.text.Paragraph p30 = new iTextSharp.text.Paragraph();
                p30.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p30.Add(c30); p30.Add(c31); p30.Add(c32); p30.Add(c33); p30.Add(c34); p30.Add(c35); p30.Add(c36); p30.Add(c37); p30.Add(c38);

                //Doc.Add(p30);
            }
            else
            {

                iTextSharp.text.Chunk c39 = new iTextSharp.text.Chunk
                ("\n\n" + "   f.)___________________________" + "\n");

                iTextSharp.text.Chunk c40 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c41 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 63) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c42 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c42_1 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Paragraph p39 = new iTextSharp.text.Paragraph();
                p39.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p39.Add(c39); p39.Add(c40); p39.Add(c41); p39.Add(c42); p39.Add(c42_1);

                //Doc.Add(p39);

            }


            //******************FIRMAS GARANTES******************
            if (dsGar.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL CONYUGE DEL GARANTE
                        {
                            iTextSharp.text.Chunk c43 = new iTextSharp.text.Chunk
                            ("\n\n" + "         f.) ___________________________                                        f.) ___________________________ \n" +
                             "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 67) + "Garante: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                            iTextSharp.text.Chunk cc44 = new iTextSharp.text.Chunk
                            (t.igualaDer("CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), 84) + "CI:           " + dsGar.Tables[0].Rows[0]["CEDULA_GARANTE_CONY"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p40 = new iTextSharp.text.Paragraph(); p40.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p40.Add(c43);
                            //Doc.Add(p40);

                            iTextSharp.text.Paragraph pCI = new iTextSharp.text.Paragraph();
                            pCI.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pCI.Add(cc44);
                            //Doc.Add(pCI);
                        }
                        else
                        {
                            iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                            ("\n" + "         f.) ___________________________          \n"
                            + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                            "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                            p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p45.Add(c45);
                            //Doc.Add(p45);
                        }
                    }
                    else
                    {

                        iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                        ("\n" + "         f.) ___________________________          \n"
                        + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                        "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                        iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                        p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        p45.Add(c45);
                        //Doc.Add(p45);
                    }
                }
            }

            else
            {
                iTextSharp.text.Chunk c46 = new iTextSharp.text.Chunk
                ("\n" + "  ___________________________" + "\n"
                            + "             GARANTE" + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                iTextSharp.text.Paragraph p46 = new iTextSharp.text.Paragraph();
                p46.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p46.Add(c46);
                //Doc.Add(p46);
            }

            //****Guardar datos Pagare
            try
            {
                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarAudiImpresionPagare(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS PAGARÉ", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS PAGARÉ");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS PAGARÉ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS PAGARÉ");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS PAGARÉ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS PAGARÉ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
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
        catch (Exception ex)
        {
            // OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este crédito, revise los datos ingresados. " + ex, "Exception : IMPRIMIR PAGARE");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PAGARE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PAGARE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ImprimePagarePDF(string sNumCreditox, string sNroSociox, string sImprimir)
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Pagare_" + sIP + ".pdf";
            lblRutasArchivos.Text = fic;

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            //DATOS DEL CREDITO 
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + sNroSociox, out sError));

            //----DATOS SOCIOS PAGARE--
            DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(sNroSociox, sNumCreditox, objUse.SCodigoEmp, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SOCIO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SOCIO PAGARE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet diasVista = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                     + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                     + "where t.numero_credito = c.numero_credito "
                     + "and   c.numero_credito = " + sNumCreditox, out sError));
            if (diasVista.Tables[0].Rows.Count != 0)
            {
                sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
            }
            else
            {
                sDiasVista = "0";
            }


            //----DATOS DEL CRÉDITO PAGARE
            DataSet d1 = ((new clsSolicitudCredito(objGen)).DatosImpresionPagare(sNumCreditox, sNroSociox, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CREDITO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CREDITO PAGARE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CREDITO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CREDITO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //-----DATOS GARANTES PAGARE---
            DataSet dsGar = (new clsSolicitudCredito((objGeneral)Session["servidor"])).DatosGarantesImpPag(((objUsario)Session["usuarios"]).SCodigoEmp, sNumCreditox,
                                                                                                         out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS GARANTES PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS GARANTES PAGARE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GARANTES PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GARANTES PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //----DATOS DEL CRÉDITO CODEUDOR
            DataSet dCod = ((new clsGarantias(objGen)).ComprobarCodeudor(sNumCreditox, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CREDITO CODEUDOR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CREDITO CODEUDOR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CREDITO CODEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CREDITO CODEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet dtSuc = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_sucursales where codigo_sucursal = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SUCURSAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string porpagar = "";
            string NumCuotas = "";
            string fecha_credito = "";
            string ciudad = "";
            string sCiudad = "";
            string sTasaInteres = "";

            if (d1.Tables[0].Rows.Count != 0)
            {
                porpagar = d1.Tables[0].Rows[0]["MONTO_REAL"].ToString();
                NumCuotas = d1.Tables[0].Rows[0]["NUM_CUOTAS"].ToString();
                fecha_credito = d1.Tables[0].Rows[0]["fecha_credito"].ToString();
                ciudad = d1.Tables[0].Rows[0]["DESCRIPCION_DIR_SOCIO"].ToString().Trim();
                sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString().Trim();
                sTasaInteres = d1.Tables[0].Rows[0]["tasa_interes"].ToString().Trim();
            }

            /**************************PASAR DE NUMEROS A LETRAS*****************************/
            string sLec = "";
            string sTo = "";
            double dH = 0;

            dH = Convert.ToDouble(porpagar);

            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            /**************************FIN PASAR DE NUMEROS A LETRAS*****************************/



            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(30, 30, 35, 18); // izq, der  / arriba, abajo
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            PdfPTable tFirmasP = new PdfPTable(2);
            tFirmasP.WidthPercentage = 100;
            tFirmasP.TotalWidth = page.Width - 90;
            tFirmasP.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasP = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasP);

            PdfPTable tFirmasG = new PdfPTable(2);
            tFirmasG.WidthPercentage = 100;
            tFirmasG.TotalWidth = page.Width - 90;
            tFirmasG.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasG = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasG);

            PdfPTable tParrafos = new PdfPTable(3);
            tParrafos.WidthPercentage = 100;
            tParrafos.TotalWidth = page.Width - 90;
            tParrafos.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos = new float[] { .3f, .3f, .3f };
            tParrafos.SetWidths(widthstParrafos);


            PdfPTable tParrafos1 = new PdfPTable(3);
            tParrafos1.WidthPercentage = 100;
            tParrafos1.TotalWidth = page.Width - 90;
            tParrafos1.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos1 = new float[] { .3f, .3f, .3f };
            tParrafos1.SetWidths(widthstParrafos1);


            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalor1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font letraNroCred = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

            //------TITULO--------------

            /*PdfPCell celdaP = new PdfPCell(new Phrase("No.   " + sNumCreditox + "\n", letraNroCred));
            celdaP.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdaP.Colspan = 3;
            //tParrafos.AddCell(celdaP);
            PdfPCell celdaP1 = new PdfPCell(new Phrase("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de Cuenca o en el lugar que fuera demandado o solicitado a la orden de la "
            + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
            + "la misma que será cancelada mediante vencimientos sucesivos que tiene los plazos de vista que se adjunta en la tabla de amortización "
            + "al presente documento, en dinero en efectivo y a mí (nuestra) entera satisfacción.\n"

            + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mí(nuestra) cuenta "
            + "todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagaré(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta "
            + "obligación, calculando de acuerdo con lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor capital vencido y no pagado hasta la total "
            + "cancelación del crédito.\n"

            + "En caso de incurrir en mora en el pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los pagos no vencidos aún, por cuyo motivo "
            + "el acreedor unilateralmente y con su sola aseveración sin que medie notificación o formalidad alguna, podrá declarar de plazo vencido toda la obligación y entonces se consideran de plazo vencido "
            + "todas las obligaciones cuyos vencimientos se hubieran anticipado como consecuencia de la aplicación de esta cláusula de aceleración de pagos pactada.\n"

            + "Autorizo para que en este caso de mora disponga de los valores que en mí(nuestra) cuenta mantengo(mos) en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, "
            + "los gastos ocasionados por la mora, sin que deba para esto la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " dar aviso alguno ni reciba nueva autorización.\n"

            + "Así también me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no "
            + "podrá hacerse por partes ni aun por mis (nuestros) herederos o sucesores.\n"

            + "En caso de juicio, renuncio(amos) fuero, domicilio y, en todo lo relativo a este instrumento, expresamente quedo(amos) sometido(s) a los jueces competentes a elección del acreedor y, a la vía ejecutiva o procedimiento que corresponda, obligándome (nos), irrevocablemente, al fiel cumplimiento de lo aquí estipulado\n"

            + "Conforme lo que manda el artículo 55.1 del Código Orgánico General de Procesos, expresamente acepto que, para efectos de citación electrónica / telemática o notificación judicial o extrajudicial, se realice a mi correo electrónico "+ dtDatos.Tables[0].Rows[0]["email"].ToString() + ", el cual es de mi propiedad y titularidad por tanto, declaro que este medio será plenamente válido\n"

            + "Sin protesto, eximiendo a la Cooperativa acreedora de presentación para el pago y aviso por falta del mismo.\n\n"

            + "Para constancia firmamos en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() +", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n\n\n"
            , letravalor1));
            celdaP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdaP1.Colspan = 3;*/
            //tParrafos.AddCell(celdaP1);

            iTextSharp.text.Chunk c = new iTextSharp.text.Chunk
            ("\n\nNo.   " + sNumCreditox + "                                     \n\n\n", letraNroCred);
            iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
            p.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            p.Font.IsBold();
            p.Add(c);

            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            ("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + " o en el lugar que fuera demandado o solicitado a la orden de la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
              + "la misma será cancelada mediante vencimientos sucesivos, que tienen los plazos de vista que se adjunta en la tabla de amortización "
              + "al presente documento, en dinero en efectivo y a mí (nuestra) entera satisfacción." + "\n"

              + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mi (nuestra) cuenta"
              + " todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagaré(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta"
              + " obligación, calculando de acuerdo con lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor del capital vencido y no pagado hasta la total"
              + " cancelación del crédito." + "\n"

              + "En caso de incurrir en mora en el pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los " +
              "pagos no vencidos aún; por cuyo motivo, el acreedor unilateralmente y con su sola aseveración, sin que medie notificación o formalidad alguna " +
              "podrá declarar de plazo vencido toda la obligación y entonces se considerarán de plazo vencido todas las obligaciones cuyos vencimientos se hubieran " +
              "anticipado como consecuencia de la aplicación de esta cláusula de aceleración de pagos pactada." + "\n"

              + "Autorizo para que en caso de mora disponga de los valores que en mi (nuestra) cuenta mantengo(amos) en la  COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, intereses y los gastos ocasionados por la mora, sin que deba para esto la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " dar aviso alguno ni reciba nueva autorización." + "\n"

              + "Asimismo, me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no podrá "
              + "hacerse por partes ni aún por mis (nuestros) herederos o sucesores." + "\n"

              + "En caso de juicio, renuncio(amos) fuero, domicilio y, en todo lo relativo a este instrumento, expresamente quedo(amos) sometido(s) a los jueces competentes a elección del acreedor y, a la vía ejecutiva o procedimiento que corresponda, obligándome (nos), irrevocablemente, al fiel cumplimiento de lo aquí estipulado." + "\n"

              + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa y acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código Orgánico General de Procesos, o mediante cualquier otro medio de notificación que, " +
                "a su discreción, la entidad considere apropiado. Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente válidos y suficientes.\n"

              + "Sin protesto, eximiendo a la Cooperativa acreedora de presentación para el pago y aviso por falta del mismo." + "\n\n"

              + "Para constancia firmamos en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n", letravalor1);
            //+ "Para constacia firmamos en la ciudad de " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 9));
            //System.DateTime.Now.ToString("dd/MM/yyyy")
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p1.Font.IsBold();
            p1.Add(c1);
            Doc.Add(p);
            Doc.Add(p1);
            //Doc.Add(tParrafos);

            string s = "";
            string sSocio = "";
            string sCedSocio = "";
            string nomConyug = "";
            string cedCon = "";
            string nomCodeud = "";
            string cedCodeud = "";

            if (dti.Tables[0].Rows.Count != 0)
            {
                s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
            }

            /*if (dti.Tables[0].Rows.Count != 0)
            {
                sSocio = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Trim();//
                sCedSocio = txtNorIdentificacion.Text;
            }*/

            sSocio = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
            sCedSocio = dtDatos.Tables[0].Rows[0]["mcli_numero_id"].ToString().Trim(); ;

            if (dti.Tables[0].Rows.Count != 0)
            {
                nomConyug = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim();
                cedCon = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString().Trim();
            }

            bool tieneConyuge = false;
            bool sFirmaConyuge = false;
            bool tieneCodeudor = false;
            bool sFirmaCodeudor = false;

            if (s.Equals("1") || s.Equals("5"))
                tieneConyuge = true;

            if (dti.Tables[0].Rows.Count != 0)
            {
                if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    sFirmaConyuge = true;
            }

            if (dCod.Tables[0].Rows.Count != 0)
            {
                tieneCodeudor = true;
                sFirmaCodeudor = true;
                nomCodeud = dCod.Tables[0].Rows[0]["NOMBRE"].ToString();
                cedCodeud = dCod.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
            }


            if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "1")
            {
                if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
                {
                    if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                    {
                        PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n"
                        + "DEUDOR: " + sSocio + "\n"
                        + "RUC:       " + sCedSocio + "\n"
                        + "COMPARECIENTE : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                        + "CI:             " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        //celd.Colspan = 2;
                        tFirmasP.AddCell(celd);
                        /*PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                                + "Compareciente: " + sSocio + "\n"
                                + "CI:       " + sCedSocio + "\n"
                                + "APODERADO DEL \nDEUDOR: " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                                + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd.Colspan = 2;
                        tFirmasP.AddCell(celd);*/

                        PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                        + "Codeudor: " + nomConyug + "\n"
                        + "CI:            " + cedCon, letravalor));
                        celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd1);

                        PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO   "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.Colspan = 2;
                        tFirmasP.AddCell(celd2);

                        tFirmasP.AddCell(celd);
                        tFirmasP.AddCell(celd1);

                        Doc.Add(tFirmasP);
                    }
                    else
                    {
                        PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                        + "Deudor: " + sSocio + "\n"
                        + "CI:      " + sCedSocio, letravalor));
                        celd.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd);

                        PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                        + "Codeudor: " + nomConyug + "\n"
                        + "CI:            " + cedCon, letravalor));
                        celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        tFirmasP.AddCell(celd1);


                        PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO   "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                        celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2.Colspan = 2;
                        tFirmasP.AddCell(celd2);

                        tFirmasP.AddCell(celd);
                        tFirmasP.AddCell(celd1);

                        Doc.Add(tFirmasP);
                    }
                }
                else
                {

                    if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                    {
                        if (tieneCodeudor && sFirmaCodeudor)//--Si tiene codeudor
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Compareciente: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n"
                            + "APODERADO DEL DEUDOR : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);
                            //---

                            //---
                            PdfPCell celd1 = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Codeudor: " + nomCodeud + "\n"
                            + "CI:            " + cedCodeud, letravalor));
                            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd1);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            tFirmasP.AddCell(celd1);

                            Doc.Add(tFirmasP);
                        }
                        else
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                                + "Compareciente: " + sSocio + "\n"
                                + "CI:       " + sCedSocio + "\n"
                                + "APODERADO DEL DEUDOR : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                                + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd.Colspan = 2;
                            tFirmasP.AddCell(celd);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            Doc.Add(tFirmasP);
                        }
                    }
                    else
                    {
                        if (tieneCodeudor && sFirmaCodeudor)
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Deudor: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);
                            //---

                            //---
                            PdfPCell celd1 = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Codeudor: " + nomCodeud + "\n"
                            + "CI:            " + cedCodeud, letravalor));
                            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd1);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            tFirmasP.AddCell(celd1);
                            Doc.Add(tFirmasP);
                        }
                        else
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Deudor: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd.Colspan = 2;
                            tFirmasP.AddCell(celd);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            Doc.Add(tFirmasP);
                        }
                    }
                }
            }
            else
            {
                try
                {
                    PdfPCell celFirmSocRep1 = new PdfPCell(new Phrase("                     f.) __________________________________\n\n"
                    + "RAZON SOCIAL:    " + dtDatos.Tables[0].Rows[0]["MCLI_RAZON_SOCIAL"].ToString() + "\n"
                    , letravalor));
                    celFirmSocRep1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFirmSocRep1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFirmSocRep1.Colspan = 2;
                    tFirmasP.AddCell(celFirmSocRep1);


                    if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString().Length <= 3)
                    {

                        OKMessageBox1.ShowMessage("Error nombre Representante Legal 1");
                        return;
                    }

                    if (dtDatos.Tables[0].Rows[0]["REP1CED"].ToString().Length <= 5)
                    {

                        OKMessageBox1.ShowMessage("Error Identificacion Representante Legal 1");
                        return;
                    }



                    PdfPCell celFirmSocRep2 = new PdfPCell(new Phrase("NOMBRES REPRESENTANTE 1:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString() + "\n"
                    + "C.I.:               " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", letravalor));
                    celFirmSocRep2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celFirmSocRep2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celFirmSocRep2.Colspan = 2;
                    tFirmasP.AddCell(celFirmSocRep2);

                    if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString().Length >= 5)
                    {
                        PdfPCell celFirmSocRep3 = new PdfPCell(new Phrase("NOMBRES REPRESENTANTE 2:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES2"].ToString() + "\n"
                        + "C.I.:               " + dtDatos.Tables[0].Rows[0]["REP2CED"].ToString() + "\n", letravalor));
                        celFirmSocRep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSocRep3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFirmSocRep3.Colspan = 2;
                        tFirmasP.AddCell(celFirmSocRep3);
                    }

                    PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO   "
                        + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + ".\n\n\n", letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 2;
                    tFirmasP.AddCell(celd2);

                    tFirmasP.AddCell(celFirmSocRep1);
                    tFirmasP.AddCell(celFirmSocRep2);

                    if (dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString().Length >= 5)
                    {
                        PdfPCell celFirmSocRep3 = new PdfPCell(new Phrase("NOMBRES REPRESENTANTE 2:    " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES2"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES2"].ToString() + "\n"
                        + "C.I.:               " + dtDatos.Tables[0].Rows[0]["REP2CED"].ToString() + "\n", letravalor));
                        celFirmSocRep3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celFirmSocRep3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celFirmSocRep3.Colspan = 2;
                        tFirmasP.AddCell(celFirmSocRep3);
                    }

                    Doc.Add(tFirmasP);
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACION REPRESENTANTE LEGAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACION REPRESENTANTE LEGAL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (tieneConyuge && sFirmaConyuge)//******VALIDA SI TIENE CONYUGE Y SI FIRMA
            {
                Doc.NewPage();

                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que "
                + "debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al lugar en el que demande el acreedor. Sin Protesto.", letravalor1));
                    celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaP6.Colspan = 3;
                    //tParrafos1.AddCell(celdaP6);

                    iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
                        ("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                          + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que"
                          + " debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                          + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al lugar en el "
                          + "que demande el acreedor." + "\n\n"

                          + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa " +
                            "y acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código " +
                            "Orgánico General de Procesos, o mediante cualquier otro medio de notificación que, a su discreción, la entidad considere " +
                            "apropiado. Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente " +
                            "válidos y suficientes.", letravalor1);

                    iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
                    p4.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                    p4.Add(c4);
                    Doc.Add(p4);
                }

            }
            else
            {
                Doc.NewPage();

                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que "
                + "debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + "aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto.\n\n", letravalor1));
                    celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaP6.Colspan = 3;
                    //tParrafos1.AddCell(celdaP6);

                    iTextSharp.text.Chunk c5 = new iTextSharp.text.Chunk
                       ("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                         + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que"
                         + " debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                         + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al "
                         + "lugar en el que demande el acreedor." + "\n\n"

                         + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa y " +
                         "acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código Orgánico " +
                         "General de Procesos, o mediante cualquier otro medio de notificación que, a su discreción, la entidad considere apropiado. " +
                         "Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente válidos y suficientes.", letravalor1);

                    iTextSharp.text.Paragraph p5 = new iTextSharp.text.Paragraph();
                    p5.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                    p5.Add(c5);
                    Doc.Add(p5);
                }

            }

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                PdfPCell celdaP7 = new PdfPCell(new Phrase("Exímase de presentación para el pago, así como de avisos por falta del mismo.\n\n"
            + "En Cuenca, " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + "\n", letravalor1));
                celdaP7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP7.Colspan = 3;
                //tParrafos1.AddCell(celdaP7);

                iTextSharp.text.Chunk c22 = new iTextSharp.text.Chunk
               ("Sin Protesto. Exímase de presentación para el pago así como de avisos por falta del mismo." + "\n\n"
                + "En " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + Convert.ToDateTime(fecha_credito).ToString("dd") + " de " + Convert.ToDateTime(fecha_credito).ToString("MMMM") + " de " + Convert.ToDateTime(fecha_credito).ToString("yyyy") + "\n", letravalor1);

                iTextSharp.text.Paragraph p22 = new iTextSharp.text.Paragraph();
                p22.Add(c22);
                Doc.Add(p22);
            }


            Doc.Add(tParrafos1);


            //****************FIRMAS GARANTES****************

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    //*****CUANDO EL ESTADO CIVIL DEL GARANTE ES CASADO O UNION LIBRE
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL COYUGE DEL GARANTE
                        {

                            PdfPCell celdG = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("\n\n\n            f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n"
                            + "CI:            " + dsGar.Tables[0].Rows[i]["CEDULA_GARANTE_CONY"].ToString().Trim(), letravalor));
                            celdG1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG1);

                        }
                        else
                        {
                            if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString().Trim() == "3")
                            {
                                PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                                + "Compareciente: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n"
                                + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n"
                                + "CI:      " + dsGar.Tables[0].Rows[i]["APONUMID_GAR"].ToString().Trim(), letravalor));
                                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                                celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdG3.Colspan = 2;
                                tFirmasG.AddCell(celdG3);
                            }
                            else
                            {
                                PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                               + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                               + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                                celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdG3.Colspan = 2;
                                tFirmasG.AddCell(celdG3);
                            }
                        }
                    }
                    else
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")
                        {
                            PdfPCell celdG = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("\n\n\n            f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n"
                            + "CI:            " + dsGar.Tables[0].Rows[i]["CEDULA_GARANTE_CONY"].ToString().Trim(), letravalor));
                            celdG1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG1);
                        }
                        else if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString().Trim() == "3")
                        {
                            PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Compareciente: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n"
                            + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["APONUMID_GAR"].ToString().Trim(), letravalor));
                            celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG5.Colspan = 2;
                            tFirmasG.AddCell(celdG5);
                        }
                        else
                        {
                            PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG5.Colspan = 2;
                            tFirmasG.AddCell(celdG5);
                        }

                        t.salto();
                    }
                }

                Doc.Add(tFirmasG);
            }
            else
            {
                /*PdfPCell celdG7 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                + "Garante: " + "\n"
                + "CI:      " + "\n", letravalor));
                celdG7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdG7.Colspan = 2;
                tFirmasG.AddCell(celdG7);

                Doc.Add(tFirmasG);*/
            }
            //********************FIN FIRMAS GARANTES****************************


            //---NUEVA PAGINA


            //Doc.NewPage();
            //-------------
            iTextSharp.text.Chunk c28 = new iTextSharp.text.Chunk
             ("AUTORIZACION Y SOLICITUD", iTextSharp.text.FontFactory.GetFont("Tahoma", 14, iTextSharp.text.Font.BOLD));

            iTextSharp.text.Paragraph p28 = new iTextSharp.text.Paragraph();
            p28.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p28.Add(c28);
            //Doc.Add(p28);


            iTextSharp.text.Chunk c29 = new iTextSharp.text.Chunk
            ("Declaro (amos) que la información que he suministrado es verídica y doy (damos) mi (nuestros) consentimiento(s) expreso(s) e irrevocable(s)"
            + " a la vez que solicito a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " O a quien sea en el futuro el acreedor del crédito solicitado para:" + "\n"


            + "          a) Consultar en cualquier tiempo, en los buros de crédito autorizado por la SEPS, toda la información relevante para conocer mi desempeño como deudor"
            + ", mi capacidad de pago o para valorar el riesgo futuro de concederme un crédito." + "\n"


            + "          b) Reportar a los buros de créditos autorizado por, la SEPS, La información crediticia, tanto sobre el cumplimiento oportuno como sobre el incumplimiento"
            + " si lo hubiere, de mis obligaciones crediticias, de tal forma que estas presenten una información veraz, pertinente, completa, actualizada y exacta "
            + "de mi desempeño como deudor después de haber cruzado y procesado diversos datos útiles para obtener una información significativa." + "\n"

            + "          c) Conservar, tanto por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Como por los Buros de Créditos Autorizados por las SIBS la información crediticia, "
            + "con las debidas actualizaciones y durante el periodo necesario señalado en sus reglamentos a la información indicada en los literales b) y d) de esta autorización y solicitud." + "\n"


            + "          d) Suministrar a los Buros de Créditos Autorizado por la SIBS datos relativos a mis solicitudes de crédito, así como otros atinentes a mis relaciones comerciales, financieras y en general "
            + "socioeconómicas que yo haya entregado o que consten en registros públicos, bases de datos públicas o documentos públicos." + "\n"


            + "La presente autorización y solicitud no me (nos) impedirá ejercer mí (nuestros) derecho(s) a corroborar en cualquier tiempo que la información suministrada es veraz, completa, exacta"
            + " y actualizada, y en caso de que no lo sea, a que se informe sobre las correcciones efectuadas." + "\n"

            + "Declaro (amos) haber leído cuidadosamente el contenido de , la presente autorización y solicitud, además haber comprendido a cabalidad, razón por la cual entiendo (demos) sus alcances y sus implicación. \n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10));

            iTextSharp.text.Paragraph p29 = new iTextSharp.text.Paragraph();
            p29.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p29.Add(c29);
            //Doc.Add(c29);

            if (tieneConyuge && sFirmaConyuge)//***VALIDA SI TIENE CONYUGE Y SI FIRMA
            {

                iTextSharp.text.Chunk c30 = new iTextSharp.text.Chunk
                ("       f.) ___________________________                     f.) ___________________________" + "\n");

                iTextSharp.text.Chunk c31 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c32 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 53), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c33 = new iTextSharp.text.Chunk
                ("Codeudor: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c34 = new iTextSharp.text.Chunk
                (t.igualaDer(nomConyug.Trim(), 53) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c35 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c36 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 70), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c37 = new iTextSharp.text.Chunk
                ("CI:            ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c38 = new iTextSharp.text.Chunk
                (t.igualaDer(cedCon.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));


                iTextSharp.text.Paragraph p30 = new iTextSharp.text.Paragraph();
                p30.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p30.Add(c30); p30.Add(c31); p30.Add(c32); p30.Add(c33); p30.Add(c34); p30.Add(c35); p30.Add(c36); p30.Add(c37); p30.Add(c38);

                //Doc.Add(p30);
            }
            else
            {

                iTextSharp.text.Chunk c39 = new iTextSharp.text.Chunk
                ("\n\n" + "   f.)___________________________" + "\n");

                iTextSharp.text.Chunk c40 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c41 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 63) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c42 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c42_1 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Paragraph p39 = new iTextSharp.text.Paragraph();
                p39.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p39.Add(c39); p39.Add(c40); p39.Add(c41); p39.Add(c42); p39.Add(c42_1);

                //Doc.Add(p39);

            }


            //******************FIRMAS GARANTES******************
            if (dsGar.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL CONYUGE DEL GARANTE
                        {
                            iTextSharp.text.Chunk c43 = new iTextSharp.text.Chunk
                            ("\n\n" + "         f.) ___________________________                                        f.) ___________________________ \n" +
                             "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 67) + "Garante: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                            iTextSharp.text.Chunk cc44 = new iTextSharp.text.Chunk
                            (t.igualaDer("CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), 84) + "CI:           " + dsGar.Tables[0].Rows[0]["CEDULA_GARANTE_CONY"].ToString().Trim() + "\n\n\n\nFECHA :" + Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p40 = new iTextSharp.text.Paragraph(); p40.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p40.Add(c43);
                            //Doc.Add(p40);

                            iTextSharp.text.Paragraph pCI = new iTextSharp.text.Paragraph();
                            pCI.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pCI.Add(cc44);
                            //Doc.Add(pCI);
                        }
                        else
                        {
                            iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                            ("\n" + "         f.) ___________________________          \n"
                            + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                            "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                            p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p45.Add(c45);
                            //Doc.Add(p45);
                        }
                    }
                    else
                    {

                        iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                        ("\n" + "         f.) ___________________________          \n"
                        + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                        "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                        iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                        p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        p45.Add(c45);
                        //Doc.Add(p45);
                    }
                }
            }

            else
            {
                iTextSharp.text.Chunk c46 = new iTextSharp.text.Chunk
                ("\n" + "  ___________________________" + "\n"
                            + "             GARANTE" + "\n\n\n\nFECHA :" + Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                iTextSharp.text.Paragraph p46 = new iTextSharp.text.Paragraph();
                p46.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p46.Add(c46);
                //Doc.Add(p46);
            }

            //****Guardar datos Pagare
            /*try
            {
                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarAudiImpresionPagare(((objUsario)Session["usuarios"]).SCodigoEmp, sNumCreditox, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS PAGARÉ", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS PAGARÉ");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS PAGARÉ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS PAGARÉ");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS PAGARÉ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS PAGARÉ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }*/

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            string path = fic;

            if (sImprimir == "S")
            {
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                    Response.TransmitFile(path);
                }
            }
        }
        catch (Exception ex)
        {
            // OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este crédito, revise los datos ingresados. " + ex, "Exception : IMPRIMIR PAGARE");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PAGARE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PAGARE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    private void ImpPagarePDF__()
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Pagare_" + sIP + ".pdf";
            lblRutasArchivos.Text = fic;

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            //DATOS DEL CREDITO 
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + lblCodigoSocio.Text, out sError));
            //DATOS DEL FECHA lIQUIDACION DE CREDITO 
            DataSet dtFecLiq = ((new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM CRED_AUDITORIA_ESTADOS_CREDITO WHERE NUMERO_CREDITO=" + lblNumeroCredito.Text
                                                                            + " AND ESTADO_CRED='L'", out sError));
            //----DATOS SOCIOS PAGARE--
            DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(lblCodigoSocio.Text, lblNumeroCredito.Text, objUse.SCodigoEmp, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SOCIO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SOCIO PAGARE");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet diasVista = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                     + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                     + "where t.numero_credito = c.numero_credito "
                     + "and   c.numero_credito = " + lblNumeroCredito.Text, out sError));
            if (diasVista.Tables[0].Rows.Count != 0)
            {
                sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
            }
            else
            {
                sDiasVista = "0";
            }


            //----DATOS DEL CRÉDITO PAGARE
            DataSet d1 = ((new clsSolicitudCredito(objGen)).DatosImpresionPagare(lblNumeroCredito.Text, lblCodigoSocio.Text, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CRÉDITO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CRÉDITO PAGARE");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CRÉDITO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CRÉDITO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //-----DATOS GARANTES PAGARE---
            DataSet dsGar = (new clsSolicitudCredito((objGeneral)Session["servidor"])).DatosGarantesImpPag(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text,
                                                                                                         out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS GARANTES PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS GARANTES PAGARE");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GARANTES PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GARANTES PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string porpagar = "";
            string NumCuotas = "";
            string fecha_credito = "";
            string ciudad = "";
            string sCiudad = "";
            string sTasaInteres = "";

            if (d1.Tables[0].Rows.Count != 0)
            {
                porpagar = d1.Tables[0].Rows[0]["MONTO_REAL"].ToString();
                NumCuotas = d1.Tables[0].Rows[0]["NUM_CUOTAS"].ToString();
                fecha_credito = d1.Tables[0].Rows[0]["fecha_credito"].ToString();
                ciudad = d1.Tables[0].Rows[0]["DESCRIPCION_DIR_SOCIO"].ToString().Trim();
                sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString().Trim();
                sTasaInteres = d1.Tables[0].Rows[0]["tasa_interes"].ToString().Trim();
            }

            /**************************PASAR DE NUMEROS A LETRAS*****************************/
            string sLec = "";
            string sTo = "";
            double dH = 0;

            dH = Convert.ToDouble(porpagar);

            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            /**************************FIN PASAR DE NUMEROS A LETRAS*****************************/



            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 60, 10); // izq, der  / arriba, abajo
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            PdfPTable tFirmasP = new PdfPTable(2);
            tFirmasP.WidthPercentage = 100;
            tFirmasP.TotalWidth = page.Width - 90;
            tFirmasP.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasP = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasP);

            PdfPTable tFirmasG = new PdfPTable(2);
            tFirmasG.WidthPercentage = 100;
            tFirmasG.TotalWidth = page.Width - 90;
            tFirmasG.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasG = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasG);

            PdfPTable tParrafos = new PdfPTable(3);
            tParrafos.WidthPercentage = 100;
            tParrafos.TotalWidth = page.Width - 90;
            tParrafos.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos = new float[] { .3f, .3f, .3f };
            tParrafos.SetWidths(widthstParrafos);

            PdfPTable tParrafos1 = new PdfPTable(3);
            tParrafos1.WidthPercentage = 100;
            tParrafos1.TotalWidth = page.Width - 90;
            tParrafos1.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos1 = new float[] { .3f, .3f, .3f };
            tParrafos1.SetWidths(widthstParrafos1);


            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalor1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font letraNroCred = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

            //------TITULO--------------

            PdfPCell celdaP = new PdfPCell(new Phrase("\n\nNo.   " + lblNumeroCredito.Text + "\n\n\n\n\n\n", letraNroCred));
            celdaP.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdaP.Colspan = 3;
            //tParrafos.AddCell(celdaP);

            PdfPCell celdaP1 = new PdfPCell(new Phrase("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de Cuenca o en el lugar que fuera demandado o solicitado a la orden de la "
            + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
            + "la misma que será cancelada mediante vencimientos sucesivos que tiene los plazos de vista que se adjunta en la tabla de amortización "
            + "al presente documento, en dinero en efectivo y a mi (nuestra) entera satisfacción.\n"
            
            + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mi(nuestra) cuenta "
            + "todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagare(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta "
            + "obligación, calculando de acuerdo a lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor capital vencido y no pagado hasta la total "
            + "cancelación del crédito.\n"
            
            + "En caso de incurrir en mora en la pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los pagos no vencidos aun, por cuyo motivo "
            + "el acreedor unilateralmente y con su sola aseveración sin que medie notificación o formalidad alguna, podrá declarar de plazo vencido toda la obligación y entonces se consideran de plazo vencido "
            + "todas la obligaciones cuyos vencimientos se hubieran anticipado como consecuencia de la aplicación de esta clausula de aceleración de pagos pactada.\n"
            
            + "Autorizo para que en este caso de mora disponga de los valores que en mi(nuestra) cuenta mantengo(mos) en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, "
            + "los gastos ocasionados por la mora, sin que deba para esto la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " de aviso alguno ni reciba nueva autorización.\n"

            + "Así también me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no "
            + "podra hacerse por partes ni aun por mis (nuestros) herederos o sucesores.\n"
            
            + "En caso de juicio renuncio (amos) fuero, domicilio y expresamente quedo(amos) sometido(s) a los jueces de esta ciudad de Cuenca, elección del acreedor y a la vía ejecutiva o la vía legal correspondiente.\n"

            + "Sin protesto, eximiendo a la cooperativa acreedora de presentación para el pago y aviso por falta del mismo.\n"
            
            , letravalor1));
            celdaP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdaP1.Colspan = 3;

            //tParrafos.AddCell(celdaP1);

            iTextSharp.text.Chunk c = new iTextSharp.text.Chunk
            ("No.   " + lblNumeroCredito.Text + "\n\n\n", letraNroCred);
            iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
            p.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            p.Font.IsBold();
            p.Add(c);

            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            ("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de Cuenca o en el lugar que fuera demandado o solicitado a la orden de la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
              + "la misma que será cancelada mediante vencimientos sucesivos que tiene los plazos de vista que se adjunta en la tabla de amortización "
              + "al presente documento, en dinero en efectivo y a mi (nuestra) entera satisfacción." + "\n"

              + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mi(nuestra) cuenta"
              + " todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagare(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta"
              + " obligación, calculando de acuerdo a lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor capital vencido y no pagado hasta la total"
              + " cancelación del crédito." + "\n"

              + "En caso de incurrir en mora en la pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los pagos no vencidos aun, por cuyo motivo"
              + " el acreedor unilateralmente y con su sola aseveración sin que medie notificación o formalidad alguna, podrá declarar de plazo vencido toda la obligación y entonces se consideran de plazo vencido"
              + " todas la obligaciones cuyos vencimientos se hubieran anticipado como consecuencia de la aplicación de esta clausula de aceleración de pagos pactada." + "\n"

              + "Autorizo para que en este caso de mora disponga de los valores que en mi(nuestra) cuenta mantengo(mos) en la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, los gastos ocasionados por la mora, sin que deba para esto la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " de aviso alguno ni reciba nueva autorización." + "\n"

              + "Así también me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no"
              + " podra hacerse por partes ni aun por mis (nuestros) herederos o sucesores." + "\n"

              + "En caso de juicio renuncio (amos) fuero, domicilio y expresamente quedo(amos) sometido(s) a los jueces de esta ciudad de Cuenca, elección del acreedor y a la vía ejecutiva o la vía legal correspondiente." + "\n"

              + "Sin protesto, eximiendo a la cooperativa acreedora de presentación para el pago y aviso por falta del mismo." + "\n\n", letravalor1);
            //+ "Para constacia firmamos en la ciudad de " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 9));
            //System.DateTime.Now.ToString("dd/MM/yyyy")
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p1.Font.IsBold();
            p1.Add(c1);
            Doc.Add(p);
            Doc.Add(p1);


            if (dtFecLiq.Tables[0].Rows.Count != 0)
            {
                PdfPCell celdaP5a = new PdfPCell(new Phrase("Para constancia firmamos en la ciudad de Cuenca, " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString().Trim()).Day + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).Year + ".\n\n\n\n\n", letravalor1));
                celdaP5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP5a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP5a.Colspan = 3;
                tParrafos.AddCell(celdaP5a);
            }
            else
            {
                PdfPCell celdaP5a = new PdfPCell(new Phrase("Para constancia firmamos en la ciudad de Cuenca, \n\n\n\n\n", letravalor1));
                celdaP5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP5a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP5a.Colspan = 3;
                tParrafos.AddCell(celdaP5a);
            }

            Doc.Add(tParrafos);

            string s = "";
            string sSocio = "";
            string sCedSocio = "";
            string nomConyug = "";
            string cedCon = "";

            if (dti.Tables[0].Rows.Count != 0)
            {
                s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
            }

            /*if (dti.Tables[0].Rows.Count != 0)
            {
                sSocio = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Trim();//
                sCedSocio = txtNorIdentificacion.Text;
            }*/

            sSocio = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
            sCedSocio = dtDatos.Tables[0].Rows[0]["mcli_numero_id"].ToString().Trim(); //txtNorIdentificacion.Text;

            if (dti.Tables[0].Rows.Count != 0)
            {
                nomConyug = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim();
                cedCon = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString().Trim();
            }

            bool tieneConyuge = false;
            bool sFirmaConyuge = false;

            if (s.Equals("1") || s.Equals("5"))
                tieneConyuge = true;

            if (dti.Tables[0].Rows.Count != 0)
            {
                if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    sFirmaConyuge = true;
            }

            if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
            {

                PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                + "Socio: " + sSocio + "\n"
                + "CI:      " + sCedSocio, letravalor));
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tFirmasP.AddCell(celd);

                PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                + "Cónyuge: " + nomConyug + "\n"
                + "CI:            " + cedCon, letravalor));
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tFirmasP.AddCell(celd1);


                PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\nVISTO BUENO   "
                + "Cuenca, " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString().Trim()).Day + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).Year + ".\n\n\n\n\n", letravalor));
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.Colspan = 2;
                tFirmasP.AddCell(celd2);

                tFirmasP.AddCell(celd);
                tFirmasP.AddCell(celd1);
                Doc.Add(tFirmasP);
            }
            else
            {
                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {

                    PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                    + "Socio: " + sSocio + "\n"
                    + "CI:       " + sCedSocio + "\n"
                    + "Representante : " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString() + "\n"
                    + "CI:             " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", letravalor));
                    celd.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.Colspan = 2;
                    tFirmasP.AddCell(celd);

                    PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\nVISTO BUENO  "
                    + "Cuenca, " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString().Trim()).Day + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).Year + ".\n\n\n\n\n", letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 2;
                    tFirmasP.AddCell(celd2);

                    tFirmasP.AddCell(celd);
                    Doc.Add(tFirmasP);

                }
                else
                {
                    PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                    + "Socio: " + sSocio + "\n"
                    + "CI:       " + sCedSocio + "\n\n", letravalor));
                    celd.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.Colspan = 2;
                    tFirmasP.AddCell(celd);

                    PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\nVISTO BUENO  "
                    + "Cuenca, "+ Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString().Trim()).Day + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).Year + ".\n\n\n\n\n", letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 2;
                    tFirmasP.AddCell(celd2);

                    tFirmasP.AddCell(celd);
                    Doc.Add(tFirmasP);


                }
            }

            if (tieneConyuge && sFirmaConyuge)//******VALIDA SI TIENE CONYUGE Y SI FIRMA
            {
                Doc.NewPage();

                PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " quedando autorizada la acreedora para que "
                + "debite de mi (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto. \n\n", letravalor1));
                celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP6.Colspan = 3;
                //tParrafos1.AddCell(celdaP6);

                iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
                        ("En los mismos términos y condiciones del documento que precede me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                          + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " quedando autorizada la acreedora para que"
                          + " debite de mi (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                          + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto." + "\n", letravalor1);

                iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
                p4.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                p4.Add(c4);
                Doc.Add(p4);

            }
            else
            {
                Doc.NewPage();

                PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " quedando autorizada la acreedora para que "
                + "debite de mi (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + "aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto.\n\n", letravalor1));
                celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP6.Colspan = 3;
                //tParrafos1.AddCell(celdaP6);
                iTextSharp.text.Chunk c5 = new iTextSharp.text.Chunk
                  ("En los mismos términos y condiciones del documento que precede me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                    + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " quedando autorizada la acreedora para que"
                    + " debite de mi (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                    + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto." + "\n", letravalor1);

                iTextSharp.text.Paragraph p5 = new iTextSharp.text.Paragraph();
                p5.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                p5.Add(c5);
                Doc.Add(p5);

            }
            //3636

            PdfPCell celdaP7 = new PdfPCell(new Phrase("Exímase de presentación para el pago así como de avisos por falta del mismo.\n\n"
            + "En Cuenca, " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString().Trim()).Day + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).ToString("MMMM") + " de " + Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"].ToString()).Year + "\n", letravalor1));
            celdaP7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaP7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdaP7.Colspan = 3;
            tParrafos1.AddCell(celdaP7);

            Doc.Add(tParrafos1);


            //****************FIRMAS GARANTES****************

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    //*****CUANDO EL ESTADO CIVIL DEL GARANTE ES CASADO O UNION LIBRE
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL COYUGE DEL GARANTE
                        {

                            PdfPCell celdG = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("\n\n\n            f.) __________________________________________\n\n"
                            + "Cónyuge: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n"
                            + "CI:            " + dsGar.Tables[0].Rows[i]["CEDULA_GARANTE_CONY"].ToString().Trim(), letravalor));
                            celdG1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG1);

                        }
                        else
                        {

                            PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG3);

                        }
                    }
                    else
                    {
                        PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                        + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                        + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                        celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                        celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdG5.Colspan = 2;
                        tFirmasG.AddCell(celdG5);

                        t.salto();
                    }

                }

                Doc.Add(tFirmasG);
            }
            else
            {
                PdfPCell celdG7 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                + "Garante: " + "\n"
                + "CI:      " + "\n", letravalor));
                celdG7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdG7.Colspan = 2;
                tFirmasG.AddCell(celdG7);

                Doc.Add(tFirmasG);
            }
            //********************FIN FIRMAS GARANTES****************************


            //---NUEVA PAGINA


            //Doc.NewPage();
            //-------------
            iTextSharp.text.Chunk c28 = new iTextSharp.text.Chunk
             ("AUTORIZACION Y SOLICITUD", iTextSharp.text.FontFactory.GetFont("Tahoma", 14, iTextSharp.text.Font.BOLD));

            iTextSharp.text.Paragraph p28 = new iTextSharp.text.Paragraph();
            p28.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p28.Add(c28);
            //Doc.Add(p28);


            iTextSharp.text.Chunk c29 = new iTextSharp.text.Chunk
            ("Declaro (amos) que la información que he suministrado es verídica y doy (damos) mi (nuestros) consentimiento(s) expreso(s) e irrevocable(s)"
            + " a la vez que solicito a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " O a quien sea en el futuro el acreedor del crédito solicitado para:" + "\n"


            + "          a) Consultar en cualquier tiempo, en los buros de crédito autorizado por la SEPS, toda la información relevante para conocer mi desempeño como deudor"
            + ", mi capacidad de pago o para valorar el riesgo futuro de concederme un crédito." + "\n"


            + "          b) Reportar a los buros de créditos autorizado por, la SEPS, La información crediticia, tanto sobre el cumplimiento oportuno como sobre el incumplimiento"
            + " si lo hubiere, de mis obligaciones crediticias, de tal forma que estas presenten una información veraz, pertinente, completa, actualizada y exacta "
            + "de mi desempeño como deudor después de haber cruzado y procesado diversos datos útiles para obtener una información significativa." + "\n"

            + "          c) Conservar, tanto por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Como por los Buros de Créditos Autorizados por las SIBS la información crediticia, "
            + "con las debidas actualizaciones y durante el periodo necesario señalado en sus reglamentos a la información indicada en los literales b) y d) de esta autorización y solicitud." + "\n"


            + "          d) Suministrar a los Buros de Créditos Autorizado por la SIBS datos relativos a mis solicitudes de crédito, así como otros atinentes a mis relaciones comerciales, financieras y en general "
            + "socioeconómicas que yo haya entregado o que consten en registros públicos, bases de datos públicas o documentos públicos." + "\n"


            + "La presente autorización y solicitud no me (nos) impedirá ejercer mí (nuestros) derecho(s) a corroborar en cualquier tiempo que la información suministrada es veraz, completa, exacta"
            + " y actualizada, y en caso de que no lo sea, a que se informe sobre las correcciones efectuadas." + "\n"

            + "Declaro (amos) haber leído cuidadosamente el contenido de , la presente autorización y solicitud, además haber comprendido a cabalidad, razón por la cual entiendo (demos) sus alcances y sus implicación. \n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10));

            iTextSharp.text.Paragraph p29 = new iTextSharp.text.Paragraph();
            p29.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p29.Add(c29);
            //Doc.Add(c29);

            if (tieneConyuge && sFirmaConyuge)//***VALIDA SI TIENE CONYUGE Y SI FIRMA
            {

                iTextSharp.text.Chunk c30 = new iTextSharp.text.Chunk
                ("       f.) ___________________________                     f.) ___________________________" + "\n");

                iTextSharp.text.Chunk c31 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c32 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 53), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c33 = new iTextSharp.text.Chunk
                ("Cónyuge: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c34 = new iTextSharp.text.Chunk
                (t.igualaDer(nomConyug.Trim(), 53) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c35 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c36 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 70), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c37 = new iTextSharp.text.Chunk
                ("CI:            ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c38 = new iTextSharp.text.Chunk
                (t.igualaDer(cedCon.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));


                iTextSharp.text.Paragraph p30 = new iTextSharp.text.Paragraph();
                p30.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p30.Add(c30); p30.Add(c31); p30.Add(c32); p30.Add(c33); p30.Add(c34); p30.Add(c35); p30.Add(c36); p30.Add(c37); p30.Add(c38);

                //Doc.Add(p30);
            }
            else
            {

                iTextSharp.text.Chunk c39 = new iTextSharp.text.Chunk
                ("\n\n" + "   f.)___________________________" + "\n");

                iTextSharp.text.Chunk c40 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c41 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 63) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c42 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c42_1 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Paragraph p39 = new iTextSharp.text.Paragraph();
                p39.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p39.Add(c39); p39.Add(c40); p39.Add(c41); p39.Add(c42); p39.Add(c42_1);

                //Doc.Add(p39);

            }


            //******************FIRMAS GARANTES******************
            if (dsGar.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL CONYUGE DEL GARANTE
                        {
                            iTextSharp.text.Chunk c43 = new iTextSharp.text.Chunk
                            ("\n\n" + "         f.) ___________________________                                        f.) ___________________________ \n" +
                             "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 67) + "Cónyuge: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                            iTextSharp.text.Chunk cc44 = new iTextSharp.text.Chunk
                            (t.igualaDer("CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), 84) + "CI:           " + dsGar.Tables[0].Rows[0]["CEDULA_GARANTE_CONY"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p40 = new iTextSharp.text.Paragraph(); p40.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p40.Add(c43);
                            //Doc.Add(p40);

                            iTextSharp.text.Paragraph pCI = new iTextSharp.text.Paragraph();
                            pCI.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pCI.Add(cc44);
                            //Doc.Add(pCI);
                        }
                        else
                        {
                            iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                            ("\n" + "         f.) ___________________________          \n"
                            + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                            "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                            p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p45.Add(c45);
                            //Doc.Add(p45);
                        }
                    }
                    else
                    {

                        iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                        ("\n" + "         f.) ___________________________          \n"
                        + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                        "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                        iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                        p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        p45.Add(c45);
                        //Doc.Add(p45);
                    }
                }
            }

            else
            {
                iTextSharp.text.Chunk c46 = new iTextSharp.text.Chunk
                ("\n" + "  ___________________________" + "\n"
                            + "             GARANTE" + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                iTextSharp.text.Paragraph p46 = new iTextSharp.text.Paragraph();
                p46.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p46.Add(c46);
                //Doc.Add(p46);
            }

            //****Guardar datos Pagare
            try
            {
                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarAudiImpresionPagare(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS PAGARÉ", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS PAGARÉ");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS PAGARÉ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS PAGARÉ");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS PAGARÉ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS PAGARÉ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            string path = fic;

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            IframePDF.Attributes["src"] = "../Credito/VisualizaPdfCred.aspx?RUTA=" + path;

        }
        catch (Exception ex)
        {
           // OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este crédito, revise los datos ingresados. " + ex, "Exception : IMPRIMIR PAGARE");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PAGARE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PAGARE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    private void ImprimeLiquidacionCreditoPDF()
    {
        string sNomUsu, sCuantosCred, sPeriod, sCuenta, sCapitali;
        DataSet ds = null;
        DataSet d1 = null;
        DataSet tac = null;
        string sDestinoFinanciero = "";

        string sFechaInicio = "";
        try
        {


            //DATOS DEL FECHA lIQUIDACION DE CREDITO 
            DataSet dtFecLiq = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM CRED_AUDITORIA_ESTADOS_CREDITO WHERE NUMERO_CREDITO=" + lblNumeroCredito.Text
                                                                            + " AND ESTADO_CRED='L'", out sError));


            DataSet diasVista = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                             + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                             + "where t.numero_credito = c.numero_credito "
                             + "and   c.numero_credito = " + lblNumeroCredito.Text, out sError));
            if (diasVista.Tables[0].Rows.Count != 0)
            {
                sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
                sFechaInicio = Convert.ToDateTime(diasVista.Tables[0].Rows[0]["fecha_inicio"].ToString().Trim()).ToString("dd/MM/yyyy");
            }
            else
            {
                sDiasVista = "0";
                sFechaInicio = "";
            }


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + lblCodigoSocio.Text, out sError));
            string sSocio = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
            string sCedSocio = dtDatos.Tables[0].Rows[0]["mcli_numero_id"].ToString().Trim(); //txtNorIdentificacion.Text;

            DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(lblCodigoSocio.Text, lblNumeroCredito.Text, objUse.SCodigoEmp, out sPVError, out sError);

            DataSet dsGar = (new clsSolicitudCredito(objGen)).DatosGarantesImpPag(objUse.SCodigoEmp, lblNumeroCredito.Text, out sPVError, out sError);

            string s = "";

            if (dti.Tables[0].Rows.Count != 0)
            {
                s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
            }

            //----DATOS DEL CRÉDITO CODEUDOR
            DataSet dCod = ((new clsGarantias(objGen)).ComprobarCodeudor(lblNumeroCredito.Text, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CREDITO CODEUDOR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CREDITO CODEUDOR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CREDITO CODEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CREDITO CODEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string nomCodeud = "";
            string cedCodeud = "";


            bool tieneConyuge = false;
            bool sFirmaConyuge = false;


            if (s.Equals("1") || s.Equals("5"))
                tieneConyuge = true;

            bool tieneCodeudor = false;
            if (dCod.Tables[0].Rows.Count != 0)
            {
                tieneCodeudor = true;
                nomCodeud = dCod.Tables[0].Rows[0]["NOMBRE"].ToString();
                cedCodeud = dCod.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
            }

            if (dti.Tables[0].Rows.Count != 0)
            {
                if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    sFirmaConyuge = true;
            }

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\LiquidacionCredito_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            try
            {
                ds = (new clsSolicitudCredito(objGen)).p_imp_liquidacion(objUse.SCodigoEmp, lblNumeroCredito.Text, lblCodigoSocio.Text,
                                                                                  out sNomUsu, out sCuantosCred, out sPeriod,
                                                                                  out sCuenta, out sCapitali, out sError);
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GENERALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GENERALES");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS GENERALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS GENERALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //DESTINO FINANCIERO DEL CREDITO 
            DataSet dtDesFinan = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DESTINO_FINANCIERO(ds.Tables[0].Rows[0]["codigo_grupo"].ToString().Trim(), ds.Tables[0].Rows[0]["codigo_destino_financiero"].ToString().Trim(), lblProducto.Text, out sError);

            for (int i = 0; i < dtDesFinan.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[0]["codigo_destino_financiero"].ToString().Trim() == dtDesFinan.Tables[0].Rows[i]["codigo"].ToString().Trim())
                {
                    sDestinoFinanciero = dtDesFinan.Tables[0].Rows[i]["descripcion"].ToString().Trim();
                }
            }


            try
            {
                d1 = ((new clsInformacion(objGen)).CargarDatosSql("select DESCRIPCION from conf_productos WHERE CODIGO_PRODUCTO=" + ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString().Trim(), out sError));
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS PRODUCTO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS PRODUCTO");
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
                tac = ((new clsInformacion(objGen)).CargarDatosSql("select sum(saldo) saldo, sum(capital) capital, sum(interes) interes, sum(pago) pago, sum(rubros) rubros, sum(total) total  from cred_tabla_amortiza_contratada  where numero_credito =" + lblNumeroCredito.Text, out sError));
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SUMA TABLA AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SUMA TABLA AMORTIZACIÓN");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUMA TABLA AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUMA TABLA AMORTIZACIÓN");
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

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 85, 45);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            //*****************DATOS EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\n\nDATOS DEL CRÉDITO", letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************FIN DATOS EMPRESA**********************


            //************************INFORMACION DATOS GENERALES*******************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(6);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .3f, .2f, .2f, .2f, .2f, .3f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Pagaré a la orden No.: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(lblNumeroCredito.Text, letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Fecha Inicio: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"]).ToString("dd/MM/yyyy"), letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.Colspan = 3;
                tcab1.AddCell(celd4);


                //---------------------------------------------------

                PdfPCell celd7 = new PdfPCell(new Phrase("Tasa Interés: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString().Trim() + "  %", letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Producto: ", Subtitulos));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(d1.Tables[0].Rows[0][0].ToString().Trim(), letras));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                celd10.Colspan = 3;
                tcab1.AddCell(celd10);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("Socio: ", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(lblCodigoSocio.Text, letras));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Beneficiario: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd13);

                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString(), letras));
                    celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.Colspan = 3;
                    tcab1.AddCell(celd14);

                }
                else
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase(sSocio, letras));
                    celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.Colspan = 3;
                    tcab1.AddCell(celd14);
                }


                //----------------------------------------------------------

                Doc.Add(tcab1);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACION DATOS GENRALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACION DATOS GENRALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN INFORMACION DATOS GENERALES*******************


            //************************TITULO DATOS CREDITO*******************
            try
            {
                Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

                PdfPTable tcab1 = new PdfPTable(2);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.LockedWidth = true;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .5f, .1f };
                tcab1.SetWidths(widthstcab1);

                PdfPCell cellcab6 = new PdfPCell(new Phrase("\n\n\nDATOS DEL CRÉDITO", letraTabla));
                cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                //tcab1.AddCell(cellcab6a);

                //Doc.Add(tcab1);

            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBTITULO 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBTITULO 2");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN TITULO DATOS CREDITO*******************


            //***************************INFORMACION DATOS CREDITO*****************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab2 = new PdfPTable(6);
                tcab2.WidthPercentage = 100;
                tcab2.TotalWidth = page.Width - 120;
                tcab2.HorizontalAlignment = 0;
                float[] widthstcab2 = new float[] { .3f, .2f, .2f, .2f, .2f, .3f };
                tcab2.SetWidths(widthstcab2);
                //tcab2.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Días Plazo : ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd1);

                //PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUM_CUOTAS"].ToString().Trim(), letras));
                PdfPCell celd2 = new PdfPCell(new Phrase(sDiasVista, letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Periodicidad: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(sPeriod + " ( " + ds.Tables[0].Rows[0]["NUM_CUOTAS"].ToString().Trim() + " )", letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.Colspan = 3;
                tcab2.AddCell(celd4);

                //------------------------------------------------------------

                PdfPCell celd5 = new PdfPCell(new Phrase("Monto Solicitado: ", Subtitulos));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MONTO_ACREDITADO"].ToString().Trim(), letras));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("P. Gracia: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["PER_GRACIA"].ToString().Trim(), letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                tcab2.AddCell(celd8);

                PdfPCell celd8a = new PdfPCell(new Phrase("Destino: ", Subtitulos));//Producto:
                celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd8a);

                PdfPCell celd8b = new PdfPCell(new Phrase(sDestinoFinanciero, letras));//d1.Tables[0].Rows[0][0].ToString().Trim()
                celd8b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8b.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8b.Colspan = 5;
                tcab2.AddCell(celd8b);


                Doc.Add(tcab2);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DATOS CRCÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DATOS CRCÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //***************************FIN INFORMACION DATOS CREDITO*****************


            //*****************************INFORMACION ADICIONAL**************************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab3 = new PdfPTable(1);
                tcab3.WidthPercentage = 100;
                tcab3.TotalWidth = page.Width - 120;
                tcab3.HorizontalAlignment = 0;
                float[] widthstcab3 = new float[] { .3f };
                tcab3.SetWidths(widthstcab3);
                tcab3.SpacingBefore = 02f;

                PdfPCell celd1 = new PdfPCell(new Phrase("* Certifico y declaro que los fondos entregados y recibidos a/o de la Cooperativa, son lícitos y no serán utilizados en actividades ilícitas o tipificadas en la ley, eximiendo a la Cooperativa CREA, de cualquier responsabilidad. ", letras));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcab3.AddCell(celd1);

                Doc.Add(tcab3);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************************FIN INFORMACION ADICIONAL**************************


            Chunk c01 = new Chunk
           ("\n", FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p01 = new Paragraph();
            p01.SpacingBefore = 02f;
            p01.Alignment = Element.ALIGN_LEFT;
            p01.Add(c01);
            Doc.Add(p01);


            //****************************TABLA DE AMORTIAZACIÓN ETIQUETAS************************
            try
            {
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetTab = new PdfPTable(9);
                tDetTab.WidthPercentage = 100;
                tDetTab.TotalWidth = page.Width - 120;
                tDetTab.HorizontalAlignment = 0;
                float[] widthstDetTab = new float[] { .07f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tDetTab.SetWidths(widthstDetTab);


                PdfPCell celd0 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN", SubtitulosCabDet));
                celd0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                celd0.Colspan = 9;
                tDetTab.AddCell(celd0);

                //-------------------------------------------

                PdfPCell celd1 = new PdfPCell(new Phrase("Nro.", SubtitulosCabDet));
                celd1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd1);

                PdfPCell celd1a = new PdfPCell(new Phrase("Vencimiento", SubtitulosCabDet));
                celd1a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1a.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd1a);

                PdfPCell celd2 = new PdfPCell(new Phrase("Fecha de Pago", SubtitulosCabDet));
                celd2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Saldo del Capital", SubtitulosCabDet));
                celd3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("Abono Capital", SubtitulosCabDet));
                celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Interés", SubtitulosCabDet));
                celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase("Pago", SubtitulosCabDet));
                celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Rubros", SubtitulosCabDet));
                celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("Cuota", SubtitulosCabDet));
                celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetTab.AddCell(celd8);

                Doc.Add(tDetTab);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA DE AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA DE AMORTIZACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //****************************FIN TABLA DE AMORTIAZACIÓN************************


            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, };
            tRecuadro.SetWidths(widthstRecuadro);

            //**********************************INFORMACION DETALLE PAGO PROVEEDORES****************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                Font LetraTotales = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetInfo = new PdfPTable(9);
                tDetInfo.WidthPercentage = 100;
                tDetInfo.TotalWidth = page.Width - 120;
                tDetInfo.HorizontalAlignment = 0;
                float[] widthstDetInfo = new float[] { .07f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tDetInfo.SetWidths(widthstDetInfo);

                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    PdfPCell celd1 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["ORDEN"].ToString().Trim(), LetraContenido));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd1);

                    PdfPCell celd1a = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["DIAS_VISTA"].ToString().Trim(), LetraContenido));
                    celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1a.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd1a);

                    PdfPCell celd2 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA"].ToString().Trim()).ToShortDateString(), LetraContenido));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["SALDO"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["CAPITAL"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["INTERES"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["PAGO"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["RUBROS"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["TOTAL"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd8);
                }

                PdfPCell celdTotal = new PdfPCell(new Phrase("\n" + "TOTALES   ==>>", LetraTotales));
                celdTotal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdTotal.HorizontalAlignment = Element.ALIGN_CENTER;
                celdTotal.Colspan = 4;
                tDetInfo.AddCell(celdTotal);

                PdfPCell celd9 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["CAPITAL"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["INTERES"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["PAGO"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["RUBROS"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("\n" + Convert.ToDecimal(tac.Tables[0].Rows[0]["TOTAL"].ToString().Trim()).ToString("###,##0.00"), LetraTotales));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd13);

                PdfPCell celda = new PdfPCell((tDetInfo));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE DATOS PAGO PROVEEDORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE DATOS PAGO PROVEEDORES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************************FIN INFORMACION DETALLE PAGO PROVEEDORES****************************

            Chunk c0F = new Chunk
          ("\n\n\n", FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p0F = new Paragraph();
            p0F.SpacingBefore = 02f;
            p0F.Alignment = Element.ALIGN_LEFT;
            p0F.Add(c0F);
            Doc.Add(p0F);

            //*****************************FIRMAS 2**************************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tFirmas = new PdfPTable(4);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirm = new float[] { .2f, .2f, .2f, .2f };
                tFirmas.SetWidths(widthstFirm);

                PdfPTable tFirmas2 = new PdfPTable(4);
                tFirmas2.WidthPercentage = 100;
                tFirmas2.TotalWidth = page.Width - 120;
                tFirmas2.HorizontalAlignment = 0;
                float[] widthstFirm2 = new float[] { .2f, .2f, .2f, .2f };
                tFirmas2.SetWidths(widthstFirm2);

                PdfPTable tFirmas3 = new PdfPTable(4);
                tFirmas3.WidthPercentage = 100;
                tFirmas3.TotalWidth = page.Width - 120;
                tFirmas3.HorizontalAlignment = 0;
                float[] widthstFirm3 = new float[] { .2f, .2f, .2f, .2f };
                tFirmas3.SetWidths(widthstFirm3);

                PdfPTable tFirmas4 = new PdfPTable(4);
                tFirmas4.WidthPercentage = 100;
                tFirmas4.TotalWidth = page.Width - 120;
                tFirmas4.HorizontalAlignment = 0;
                float[] widthstFirm4 = new float[] { .2f, .2f, .2f, .2f };
                tFirmas4.SetWidths(widthstFirm4);

                PdfPCell cPGracia0 = new PdfPCell(new Phrase("“Declaro que he sido informado y conozco claramente las condiciones del crédito solicitado, "
                + "las mismas que acepto en su totalidad.” \n", letras));
                cPGracia0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cPGracia0.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                cPGracia0.Colspan = 4;
                tFirmas4.AddCell(cPGracia0);

                PdfPCell cPGracia1 = new PdfPCell(new Phrase("Período de gracia: ", Subtitulos));
                cPGracia1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cPGracia1.HorizontalAlignment = Element.ALIGN_LEFT;
                cPGracia1.Colspan = 1;
                tFirmas4.AddCell(cPGracia1);

                if (Convert.ToDecimal(ds.Tables[0].Rows[0]["PER_GRACIA"].ToString().Trim()) > 0)
                {
                    PdfPCell cPGracia = new PdfPCell(new Phrase(" (SI)\n\n\n\n", letras));
                    cPGracia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cPGracia.HorizontalAlignment = Element.ALIGN_LEFT;
                    cPGracia.Colspan = 3;
                    tFirmas4.AddCell(cPGracia);
                }
                else
                {
                    PdfPCell cPGracia = new PdfPCell(new Phrase(" (NO)\n\n\n\n", letras));
                    cPGracia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    cPGracia.HorizontalAlignment = Element.ALIGN_LEFT;
                    cPGracia.Colspan = 3;
                    tFirmas4.AddCell(cPGracia);
                }

                Doc.Add(tFirmas4);

                ///**********************  firmas socios ************
                if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
                {
                    if (dti.Tables[0].Rows[0]["APODERADO"].ToString().Trim() == "3")
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("Compareciente: ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["sing_apellido_pat"].ToString().Trim() + " " + dti.Tables[0].Rows[0]["sing_apellido_mat"].ToString().Trim()
                        + " " + dti.Tables[0].Rows[0]["sing_nombres"].ToString().Trim() + "\n"
                        + "APODERADO DEL DEUDOR :" + dti.Tables[0].Rows[0]["APONOM"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 2;
                        tFirmas.AddCell(celd1a);

                        PdfPCell celd2a = new PdfPCell(new Phrase("CODEUDOR : ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " "
                                       + dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " "
                                       + dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 2;
                        tFirmas.AddCell(celd2a);
                    }
                    else
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DEUDOR : ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["sing_apellido_pat"].ToString().Trim() + " " + dti.Tables[0].Rows[0]["sing_apellido_mat"].ToString().Trim()
                        + " " + dti.Tables[0].Rows[0]["sing_nombres"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 2;
                        tFirmas.AddCell(celd1a);

                        PdfPCell celd2a = new PdfPCell(new Phrase("CODEUDOR : ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " "
                                       + dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " "
                                       + dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 2;
                        tFirmas.AddCell(celd2a);
                    }
                }
                else if (tieneCodeudor)//****VALIDA SI TIENE Y FIRMA EL CODEUDOR
                {
                    if (dti.Tables[0].Rows[0]["APODERADO"].ToString().Trim() == "3")
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("Compareciente: ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["sing_apellido_pat"].ToString().Trim() + " " + dti.Tables[0].Rows[0]["sing_apellido_mat"].ToString().Trim()
                        + " " + dti.Tables[0].Rows[0]["sing_nombres"].ToString().Trim() + "\n"
                        + "APODERADO DEL DEUDOR :" + dti.Tables[0].Rows[0]["APONOM"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 2;
                        tFirmas.AddCell(celd1a);

                        PdfPCell celd2a = new PdfPCell(new Phrase("CODEUDOR : ------------------------------------------ \n"
                        + "                    " + nomCodeud + "\n\n\n\n\n", letras));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 2;
                        tFirmas.AddCell(celd2a);
                    }
                    else
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DEUDOR : ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["sing_apellido_pat"].ToString().Trim() + " " + dti.Tables[0].Rows[0]["sing_apellido_mat"].ToString().Trim()
                        + " " + dti.Tables[0].Rows[0]["sing_nombres"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 2;
                        tFirmas.AddCell(celd1a);

                        PdfPCell celd2a = new PdfPCell(new Phrase("CODEUDOR : ------------------------------------------ \n"
                        + "                    " + nomCodeud + "\n\n\n\n\n", letras));
                        celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd2a.Colspan = 2;
                        tFirmas.AddCell(celd2a);
                    }
                }
                else
                {
                    if (dti.Tables[0].Rows[0]["APODERADO"].ToString().Trim() == "3")
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("Compareciente : ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["sing_apellido_pat"].ToString().Trim() + " " + dti.Tables[0].Rows[0]["sing_apellido_mat"].ToString().Trim()
                        + " " + dti.Tables[0].Rows[0]["sing_nombres"].ToString().Trim() + "\n"
                        + "APODERADO DEL DEUDOR :" + dti.Tables[0].Rows[0]["APONOM"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 4;
                        tFirmas.AddCell(celd1a);
                    }
                    else
                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DEUDOR : ------------------------------------------ \n"
                        + "                    " + dti.Tables[0].Rows[0]["sing_apellido_pat"].ToString().Trim() + " " + dti.Tables[0].Rows[0]["sing_apellido_mat"].ToString().Trim()
                        + " " + dti.Tables[0].Rows[0]["sing_nombres"].ToString().Trim() + "\n\n\n\n\n", letras));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 4;
                        tFirmas.AddCell(celd1a);
                    }
                }

                Doc.Add(tFirmas);

                ///************************************************************************//


                //****************************************FIRMAS GARANTES****************
                bool apoderado = false;
                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                    {
                        if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString() == "3")
                            apoderado = true;

                        //*****CUANDO EL ESTADO CIVIL DEL GARANTE ES CASADO O UNION LIBRE
                        if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                        {
                            if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL COYUGE DEL GARANTE
                            {
                                if (apoderado == true)
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("Compareciente : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                    + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 2;
                                    tFirmas2.AddCell(celd3a);

                                    PdfPCell celd4a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd4a.Colspan = 2;
                                    tFirmas2.AddCell(celd4a);
                                }
                                else
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 2;
                                    tFirmas2.AddCell(celd3a);

                                    PdfPCell celd4a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd4a.Colspan = 2;
                                    tFirmas2.AddCell(celd4a);
                                }
                            }
                            else
                            {
                                if (apoderado == true)
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("Compareciente : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                    + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 4;
                                    tFirmas2.AddCell(celd3a);
                                }
                                else
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 4;
                                    tFirmas2.AddCell(celd3a);
                                }
                            }
                        }
                        else if ((dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("2") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("3") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("4")) && dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString() != "")
                        {
                            if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL COYUGE DEL GARANTE
                            {
                                if (apoderado == true)
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("Compareciente : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                    + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 2;
                                    tFirmas2.AddCell(celd3a);

                                    PdfPCell celd4a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd4a.Colspan = 2;
                                    tFirmas2.AddCell(celd4a);
                                }
                                else
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 2;
                                    tFirmas2.AddCell(celd3a);

                                    PdfPCell celd4a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd4a.Colspan = 2;
                                    tFirmas2.AddCell(celd4a);
                                }
                            }
                            else
                            {
                                if (apoderado == true)
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("Compareciente : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                    + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 4;
                                    tFirmas2.AddCell(celd3a);
                                }
                                else
                                {
                                    PdfPCell celd3a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                    + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n\n\n\n\n", letras));
                                    celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                    celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                    celd3a.Colspan = 4;
                                    tFirmas2.AddCell(celd3a);
                                }
                            }
                        }
                        else
                        {
                            if (apoderado == true)
                            {
                                PdfPCell celd3a = new PdfPCell(new Phrase("Compareciente : ------------------------------------------ \n"
                                + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                    + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n\n\n\n\n", letras));
                                celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd3a.Colspan = 4;
                                tFirmas2.AddCell(celd3a);
                            }
                            else
                            {
                                PdfPCell celd3a = new PdfPCell(new Phrase("GARANTE : ------------------------------------------ \n"
                                + "                    " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n\n\n\n\n", letras));
                                celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd3a.Colspan = 4;
                                tFirmas2.AddCell(celd3a);
                            }
                        }

                    }

                    Doc.Add(tFirmas2);
                }

                ///************************************************************************//

                PdfPCell celd3 = new PdfPCell(new Phrase("LIQUIDADO POR : ------------------------------------------ \n"
                 + "                                     " + lblNombreOficial.Text, letras));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.Colspan = 2;
                tFirmas3.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("JEFE DE AGENCIA : ------------------------------------------ \n"
                + "                                     " + ds.Tables[0].Rows[0]["jefe_agencia"].ToString(), letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                celd4.Colspan = 2;
                tFirmas3.AddCell(celd4);

                //-------------------------------------------------------

                Doc.Add(tFirmas3);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS 2");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************************FIN FIRMAS 2**************************

            Doc.Close();
            string path = fic;

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            IframePDF.Attributes["src"] = "../Credito/VisualizaPdfCred.aspx?RUTA=" + path;

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR REIMPRESION LIQUIDACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR REIMPRESION LIQUIDACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private static Phrase FormatHeaderPhrase(string value)
    {
        return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD));
    }
    private void ImprimeTablaAmortizaconPDF()
    {
        string sNomUsu, sCuantosCred, sPeriod, sCuenta, sCapitali;
        DataSet ds = null;
        DataSet d1 = null;
        DataSet tac = null;
        string sDestinoFinanciero = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DATOS DEL FECHA lIQUIDACION DE CREDITO 
            DataSet dtFecLiq = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM CRED_AUDITORIA_ESTADOS_CREDITO WHERE NUMERO_CREDITO=" + lblNumeroCredito.Text
                                                                            + " AND ESTADO_CRED='L'", out sError));


            DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(lblCodigoSocio.Text, lblNumeroCredito.Text, objUse.SCodigoEmp, out sPVError, out sError);


            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + lblCodigoSocio.Text, out sError));

            string sSocio = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
            string sCedSocio = dtDatos.Tables[0].Rows[0]["mcli_numero_id"].ToString().Trim(); //txtNorIdentificacion.Text;

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TablaAmortizacion_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";
            lblRutasArchivos.Text = lblRutasArchivos.Text + "," + fic;
            try
            {
                ds = (new clsSolicitudCredito(objGen)).p_imp_liquidacion(objUse.SCodigoEmp, lblNumeroCredito.Text, lblCodigoSocio.Text,
                                                                                  out sNomUsu, out sCuantosCred, out sPeriod,
                                                                                  out sCuenta, out sCapitali, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GENERALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GENERALES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                //DESTINO FINANCIERO DEL CREDITO 
                DataSet dtDesFinan = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DESTINO_FINANCIERO(ds.Tables[0].Rows[0]["codigo_grupo"].ToString().Trim(), ds.Tables[0].Rows[0]["codigo_destino_financiero"].ToString().Trim(), lblProducto.Text, out sError);

                for (int i = 0; i < dtDesFinan.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[0]["codigo_destino_financiero"].ToString().Trim() == dtDesFinan.Tables[0].Rows[i]["codigo"].ToString().Trim())
                    {
                        sDestinoFinanciero = dtDesFinan.Tables[0].Rows[i]["descripcion"].ToString().Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS GENERALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS GENERALES");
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
                d1 = ((new clsInformacion(objGen)).CargarDatosSql("select DESCRIPCION from conf_productos WHERE CODIGO_PRODUCTO=" + ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString().Trim(), out sError));
                if (sError.Length != 0)
                {
                   

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS PRODUCTO");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS PRODUCTO");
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
                tac = ((new clsInformacion(objGen)).CargarDatosSql("select sum(saldo) saldo, sum(capital) capital, sum(interes) interes, sum(pago) pago, sum(rubros) rubros, sum(total) total  from cred_tabla_amortiza_contratada  where numero_credito =" + lblNumeroCredito.Text, out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SUMA TABLA AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SUMA TABLA AMORTIZACIÓN");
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUMA TABLA AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUMA TABLA AMORTIZACIÓN");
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
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 30, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            //*****************DATOS EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN", letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************FIN DATOS EMPRESA**********************



            //************************TITULO DATOS GENERALES*******************
            try
            {
                Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

                PdfPTable tcab1 = new PdfPTable(2);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.LockedWidth = true;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .5f, .1f };
                tcab1.SetWidths(widthstcab1);

                PdfPCell cellcab6 = new PdfPCell(new Phrase("DATOS GENERALES", letraTabla));
                cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab6);
                tcab1.SpacingBefore = 10f;
                //tcab1.SpacingAfter = 10f;

                PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab6a);

                Doc.Add(tcab1);

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBTITULO 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBTITULO 1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN TITULO DATOS GENERALES*******************


            //************************INFORMACION DATOS GENERALES*******************
            try
            {


                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(6);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .2f, .2f, .2f, .2f, .2f, .3f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Crédito: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(lblNumeroCredito.Text, letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Fecha Inicio: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(Convert.ToDateTime(dtFecLiq.Tables[0].Rows[0]["fecha"]).ToString("dd/MM/yyyy"), letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Destino: ", Subtitulos));//Producto:
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(sDestinoFinanciero, letras));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd6);

                //---------------------------------------------------

                PdfPCell celd7 = new PdfPCell(new Phrase("Tasa Interés: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TASA_INTERES"].ToString().Trim() + "  %", letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("Producto: ", Subtitulos));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(d1.Tables[0].Rows[0][0].ToString().Trim(), letras));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                celd10.Colspan = 3;
                tcab1.AddCell(celd10);

                //----------------------------------------------------------

                PdfPCell celd11 = new PdfPCell(new Phrase("Socio: ", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(lblCodigoSocio.Text, letras));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase("Beneficiario: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd13);

                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {

                    PdfPCell celd14 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString(), letras));
                    celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.Colspan = 3;
                    tcab1.AddCell(celd14);
                }
                else
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase(sSocio, letras));
                    celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd14.Colspan = 3;
                    tcab1.AddCell(celd14);
                }
                //----------------------------------------------------------

                /*PdfPCell celd15 = new PdfPCell(new Phrase("Observaciones: ", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["OBS"].ToString().Trim(), letras));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                celd16.Colspan = 5;
                tcab1.AddCell(celd16);*/

                //----------------------------------------------------------

                /*PdfPCell celd17 = new PdfPCell(new Phrase("Número de Créditos otorgados al Socio: ", Subtitulos));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                celd17.Colspan = 2;
                tcab1.AddCell(celd17);

                PdfPCell celd18 = new PdfPCell(new Phrase(sCuantosCred, letras));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                celd18.Colspan = 4;
                tcab1.AddCell(celd18);*/

                Doc.Add(tcab1);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFROMACION DATOS GENERALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACION DATOS GENERALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN INFORMACION DATOS GENERALES*******************


            //************************TITULO DATOS CREDITO*******************
            try
            {
                Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

                PdfPTable tcab1 = new PdfPTable(2);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.LockedWidth = true;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .5f, .1f };
                tcab1.SetWidths(widthstcab1);

                PdfPCell cellcab6 = new PdfPCell(new Phrase("DATOS DEL CRÉDITO", letraTabla));
                cellcab6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cellcab6.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
                cellcab6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab6);
                tcab1.SpacingBefore = 10f;
                //tcab1.SpacingAfter = 10f;

                PdfPCell cellcab6a = new PdfPCell(new Phrase("CREA LTDA.", letracabs));
                cellcab6a.BorderColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                cellcab6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(cellcab6a);

                Doc.Add(tcab1);

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBTITULO 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBTITULO 2");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN TITULO DATOS CREDITO*******************


            //***************************INFORMACION DATOS CREDITO*****************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab2 = new PdfPTable(4);
                tcab2.WidthPercentage = 50;
                tcab2.TotalWidth = page.Width - 120;
                tcab2.HorizontalAlignment = 0;
                float[] widthstcab2 = new float[] { .2f, .1f, .2f, .1f };
                tcab2.SetWidths(widthstcab2);
                tcab2.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Plazo en Meses: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUM_CUOTAS"].ToString().Trim(), letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Periodicidad: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(sPeriod, letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd4);

                //------------------------------------------------------------

                PdfPCell celd5 = new PdfPCell(new Phrase("Monto Solicitado: ", Subtitulos));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MONTO_ACREDITADO"].ToString().Trim(), letras));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("P. Gracia: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["PER_GRACIA"].ToString().Trim(), letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab2.AddCell(celd8);

                Doc.Add(tcab2);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DATOS CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DATOS CRÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //***************************FIN INFORMACION DATOS CREDITO*****************


            //*****************************INFORMACION ADICIONAL**************************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab3 = new PdfPTable(1);
                tcab3.WidthPercentage = 100;
                tcab3.TotalWidth = page.Width - 120;
                tcab3.HorizontalAlignment = 0;
                float[] widthstcab3 = new float[] { .3f };
                tcab3.SetWidths(widthstcab3);
                tcab3.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("* Certifico y declaro que los fondos entregados y recibidos a/o de la Cooperativa, son lícitos y no serán utilizados en actividades ilícitas o tipificadas en la ley, eximiendo a la Cooperativa CREA, de cualquier responsabilidad. ", letras));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tcab3.AddCell(celd1);

                Doc.Add(tcab3);
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************************FIN INFORMACION ADICIONAL**************************


            Chunk c0 = new Chunk
            ("\n\n\n", FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p0 = new Paragraph();
            p0.SpacingBefore = 02f;
            p0.Alignment = Element.ALIGN_LEFT;
            p0.Add(c0);
            Doc.Add(p0);

            //*****************************FIRMAS 1**************************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab4 = new PdfPTable(4);
                tcab4.WidthPercentage = 100;
                tcab4.TotalWidth = page.Width - 120;
                tcab4.HorizontalAlignment = 0;
                float[] widthstcab3 = new float[] { .1f, .2f, .2f, .2f };
                tcab4.SetWidths(widthstcab3);
                tcab4.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("SOCIO: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tcab4.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("------------------------------------------", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("OFICIAL CREDITO: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tcab4.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("------------------------------------------", Subtitulos));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(celd4);

                //-------------------------------------------------

                PdfPCell celd5 = new PdfPCell(new Phrase("", letras));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tcab4.AddCell(celd5);

                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {
                    PdfPCell celd6 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString(), letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab4.AddCell(celd6);
                }
                else
                {
                    PdfPCell celd6 = new PdfPCell(new Phrase(sSocio, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab4.AddCell(celd6);
                }

                PdfPCell celd7 = new PdfPCell(new Phrase("", letras));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tcab4.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(lblNombreOficial.Text, letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab4.AddCell(celd8);

                Doc.Add(tcab4);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS 1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************************FIN FIRMAS 1**************************

            Chunk c01 = new Chunk
           ("\n", FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p01 = new Paragraph();
            p01.SpacingBefore = 02f;
            p01.Alignment = Element.ALIGN_LEFT;
            p01.Add(c01);
            Doc.Add(p01);


            //****************************TABLA DE AMORTIAZACIÓN ETIQUETAS************************
            try
            {

                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetTab = new PdfPTable(8);
                tDetTab.WidthPercentage = 100;
                tDetTab.TotalWidth = page.Width - 120;
                tDetTab.HorizontalAlignment = 0;
                float[] widthstDetTab = new float[] { .07f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tDetTab.SetWidths(widthstDetTab);


                PdfPCell celd0 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN", SubtitulosCabDet));
                celd0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd0.HorizontalAlignment = Element.ALIGN_CENTER;
                celd0.Colspan = 8;
                tDetTab.AddCell(celd0);

                //-------------------------------------------

               

                Doc.Add(tDetTab);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA AMORTIZACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA AMORTIZACION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //****************************FIN TABLA DE AMORTIAZACIÓN************************


            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, };
            tRecuadro.SetWidths(widthstRecuadro);

            //**********************************INFORMACION DETALLE PAGO PROVEEDORES****************************
            try
            {
                decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                Font LetraTotales = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetInfo = new PdfPTable(8);
                tDetInfo.WidthPercentage = 100;
                tDetInfo.TotalWidth = page.Width - 120;
                tDetInfo.HorizontalAlignment = 0;
                //float[] widthstDetInfo = new float[] { .07f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                //tDetInfo.SetWidths(widthstDetInfo);

                PdfPTable tcabecera = new PdfPTable(8);
                tcabecera.WidthPercentage = 100;
                tcabecera.HorizontalAlignment = 0;

                DataColumn column = new DataColumn();

                PdfPCell celd1c = new PdfPCell(new Phrase("Orden", SubtitulosCabDet));
                celd1c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd2c = new PdfPCell(new Phrase("Fecha", SubtitulosCabDet));
                celd2c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd3c = new PdfPCell(new Phrase("Saldo", SubtitulosCabDet));
                celd3c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd4c = new PdfPCell(new Phrase("Capital", SubtitulosCabDet));
                celd4c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd5c = new PdfPCell(new Phrase("Interés", SubtitulosCabDet));
                celd5c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd6c = new PdfPCell(new Phrase("Pago", SubtitulosCabDet));
                celd6c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd7c = new PdfPCell(new Phrase("Rubros", SubtitulosCabDet));
                celd7c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7c.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd8c = new PdfPCell(new Phrase("Total", SubtitulosCabDet));
                celd8c.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8c.HorizontalAlignment = Element.ALIGN_CENTER;

                tcabecera.AddCell(celd1c);
                tcabecera.AddCell(celd2c);
                tcabecera.AddCell(celd3c);
                tcabecera.AddCell(celd4c);
                tcabecera.AddCell(celd5c);
                tcabecera.AddCell(celd6c);
                tcabecera.AddCell(celd7c);
                tcabecera.AddCell(celd8c);
                tcabecera.HeaderRows = 1;  // this is the end of the table header
                tcabecera.DefaultCell.BorderWidth = 1;

                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    PdfPCell celd1 = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["ORDEN"].ToString().Trim(), LetraContenido));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[2].Rows[i]["FECHA"].ToString().Trim()).ToShortDateString(), LetraContenido));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tcabecera.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["SALDO"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["CAPITAL"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["INTERES"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["PAGO"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd6);

                    PdfPCell celd7 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["RUBROS"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[2].Rows[i]["TOTAL"].ToString().Trim()).ToString("###,##0.00"), LetraContenido));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tcabecera.AddCell(celd8);


                    v1 = v1 + Convert.ToDecimal(ds.Tables[2].Rows[i]["SALDO"].ToString());
                    v2 = v2 + Convert.ToDecimal(ds.Tables[2].Rows[i]["INTERES"].ToString());
                    v3 = v3 + Convert.ToDecimal(ds.Tables[2].Rows[i]["PAGO"].ToString());
                    v4 = v4 + Convert.ToDecimal(ds.Tables[2].Rows[i]["RUBROS"].ToString());
                    v5 = v5 + Convert.ToDecimal(ds.Tables[2].Rows[i]["TOTAL"].ToString());
                }

                PdfPCell celdTotal = new PdfPCell(new Phrase( "TOTALES   ==>>", LetraTotales));
                celdTotal.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdTotal.HorizontalAlignment = Element.ALIGN_CENTER;
                celdTotal.Colspan = 3;
                tDetInfo.AddCell(celdTotal);

                PdfPCell celd9 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00"), LetraTotales));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), LetraTotales));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), LetraTotales));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), LetraTotales));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase(Convert.ToDecimal(v5).ToString("###,##0.00"), LetraTotales));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfo.AddCell(celd13);

                PdfPCell celda = new PdfPCell((tcabecera));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
                Doc.Add(tDetInfo);
            }
            catch (Exception ex)
            {
                Doc.Close();
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE TABLA AMORTIZACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE TABLA AMORTIZACION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************************FIN INFORMACION DETALLE PAGO PROVEEDORES****************************



            //*****************************FIRMAS 2**************************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tFirmas = new PdfPTable(4);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirm = new float[] { .2f, .2f, .2f, .2f };
                tFirmas.SetWidths(widthstFirm);
                // tFirmas.SpacingBefore = 10f;

                PdfPCell celd0 = new PdfPCell(new Phrase("Conocedor de las penas de perjurio, declaro que el origen de los fondos entregados por la Cooperativa CREA "
                + "provienen de actividades lícitas y que de ninguna manera están relacionados con actividades ilegales vinculadas con el lavado de activos "
                + "y financiamiento de otros delitos. Además, también declaro que los recursos a recibir de la Cooperativa CREA serán utilizados de "
                + "forma lícita; y que la información consignada es verdadera, autorizando a la Cooperativa CREA a realizar cualquier verificación "
                + "sobre los datos aquí consignados y entregar los datos señalados a autoridades competentes de ser el caso. \n\n\n\n\n\n\n", letras));
                celd0.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd0.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd0.Colspan = 4;
                tFirmas.AddCell(celd0);


                PdfPCell celd1 = new PdfPCell(new Phrase("RECIBI CONFORME: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFirmas.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("------------------------------------------", Subtitulos));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("LIQUIDADO POR: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFirmas.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("------------------------------------------", Subtitulos));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celd4);

                //-------------------------------------------------------

                PdfPCell celd5 = new PdfPCell(new Phrase("", letras));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFirmas.AddCell(celd5);

                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {
                    PdfPCell celd6 = new PdfPCell(new Phrase(dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString(), letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFirmas.AddCell(celd6);

                }
                else
                {
                    PdfPCell celd6 = new PdfPCell(new Phrase(sSocio, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFirmas.AddCell(celd6);
                }


                PdfPCell celd7 = new PdfPCell(new Phrase("", letras));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFirmas.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(lblNombreOficial.Text, letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celd8);

                //---------------------------------------------------

                PdfPCell celd9 = new PdfPCell(new Phrase("\n\n\n\n" + "GARANTE: ", Subtitulos));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFirmas.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase("\n\n\n\n" + "------------------------------------------", Subtitulos));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase("\n\n\n\n" + "GARANTE: ", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_RIGHT;
                tFirmas.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("\n\n\n\n" + "------------------------------------------", Subtitulos));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celd12);

                Doc.Add(tFirmas);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS 2");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************************FIN FIRMAS 2**************************

            Doc.Close();
            string path = fic;

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            IframePDF.Attributes["src"] = "../Credito/VisualizaPdfCred.aspx?RUTA=" + path;

        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF TABLA AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF TABLA AMORTIZACIÓN");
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
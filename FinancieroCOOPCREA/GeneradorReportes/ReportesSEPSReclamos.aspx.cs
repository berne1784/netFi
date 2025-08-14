using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using CapaMD5;
using CapaDatosGeneradorReportes;
using System.Data;
using SmartXLS;
using ClosedXML.Excel;
using CapaDatosObjetos;
using CapaDeValidacion;
using CapaDatosVentanillasCompartidas.WSBCE;

public partial class ReportesSEPS_Reclamos : System.Web.UI.Page
{
    /****Autor: Walter Acevedo***/
    /**Fecha: 18/03/2016***/
    string sError, PvError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
       
    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        DateTime date;
        if (txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                //CierreEstructuras();
            }
            else
            {
                OKMessageBox1.ShowMessage("La Fecha no tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Final...");
        }
    }
    ///////////////////////

    void CI01XML() // RECLAMOS
    {
        try
        {
            string aux = "";
            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);


            try
            {
                DataSet ds = null; //(new clsReportes((objGeneral)Session["servidor"])).CargarDatos_RECLAMOS(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    
                    OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : GENERAR EXTRUCTURA CI01");
                    /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR EXTRUCTURA C06", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA C06");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }*/
                }
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR EXTRUCTURA CI01");

                    /* (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR EXTRUCTURA C06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                     if (sMensajeErrorAUDI.Length == 0)
                     {
                         OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR EXTRUCTURA C06");
                         return;
                     }
                     else
                     {
                         OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                         return;
                     }*/
                    //return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exceprion : GENERAR EXTRUCTURA CI01");

                /*  (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                  if (sMensajeErrorAUDI.Length == 0)
                  {
                      OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA C06");
                      return;
                  }
                  else
                  {
                      OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                      return;
                  }*/
            }
            /*****************************************************************************/

            /*** LLAMA AL PROCEDIMIENTO PARA GENERAR DATOS ***/
            Boolean r = (new clsReportes((objGeneral)Session["servidor"])).generarDataQuejasEstructura(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);

            if (PvError.Length != 0 || !r)
            {
                OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : ERROR AL GENERAR DATOS DE LA ESTRUCTURA DE QUEJAS");
                return;
            }
            if (sError.Length != 0 || !r)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : ERROR AL GENERAR DATOS DE LA ESTRUCTURA DE QUEJAS");
                return;
            }

            /*****************************************************************************/
            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT TIPOIDENTIFICACIONSUJETO,IDENTIFICACIONSUJETO,NOMAPELLIDONOMRAZONSOCIAL,CANALRECEPCION,FECHARECEPCION,TIPOTRANSACCION, CONCEPTO, ESTADORECLAMO, FECHARESPUESTA, TIPORESOLUCION, TOTALRESTITUIDO, MONTORESTITUIDO, INTERESMONTO FROM TEMP_SEPS_RECLAMOS_COBROS", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS CI01");
                    /* (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                     if (sMensajeErrorAUDI.Length == 0)
                     {
                         OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS C06");
                         return;
                     }
                     else
                     {
                         OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                         return;
                     }*/
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    aux = "1";
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS CI01");
                    //return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exceprion : CARGAR DATOS CI01");

                /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS C06");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }*/
            }
            /********************************************************************************/


            /********************************************************************************/
            string RUC = "";
            try
            {
               
               DataSet dt1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(" SELECT* FROM temp_codigo_institucion_seps", out sError));
                if (sError.Length == 0)
                {
                    RUC = dt1.Tables[0].Rows[0][0].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("ERROR : RUC INSTITUCIÓN XML CI01");
                    /* (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUC INSTITUCIÓN XML C04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                     if (sMensajeErrorAUDI.Length == 0)
                     {
                         OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUC INSTITUCIÓN XML C06");
                         return;
                     }
                     else
                     {
                         OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                         return;
                     }*/
                }
            }
            catch (Exception ex)
            {

                OKMessageBox1.ShowMessage("" + ex, "Exception :  RUC INSTITUCIÓN XML CI01");
                /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUC INSTITUCIÓN XML C04", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUC INSTITUCIÓN XML C06");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }*/
            }
            /********************************************************************************/


            /********************************************************************************/
            string ruta, rutaPrin, rutazip, md5;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\CI01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "CI01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "CI01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "CI01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("reclamosCI01",
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/reclamoCI01"),
                                new XAttribute("estructura", "CI01"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1)
                                
                                 //Num. Registros Includo la cabecera
          
                               );
            /**************FIN ENCABEZADO ARCHIVO XML*********************/

            /**************CUERPO ARCHIVO XML*********************/
            if (aux != "1")
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    // Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NOMINAL"].ToString()).ToString("#####0.00"))
                    XElement elemento = new XElement("elemento",
                                       new XAttribute("tipoIdentificacionSujeto", dtN1.Tables[0].Rows[i]["TIPOIDENTIFICACIONSUJETO"]),
                                       new XAttribute("identificacionSujeto", dtN1.Tables[0].Rows[i]["IDENTIFICACIONSUJETO"].ToString()),
                                       new XAttribute("nomApellidoNomRazonSocial", dtN1.Tables[0].Rows[i]["NOMAPELLIDONOMRAZONSOCIAL"].ToString()),
                                       new XAttribute("canalRecepcion", dtN1.Tables[0].Rows[i]["CANALRECEPCION"].ToString()),
                                       new XAttribute("fechaRecepcion", dtN1.Tables[0].Rows[i]["FECHARECEPCION"].ToString()),
                                       new XAttribute("tipoTransaccion", dtN1.Tables[0].Rows[i]["TIPOTRANSACCION"].ToString()),
                                       new XAttribute("concepto", dtN1.Tables[0].Rows[i]["CONCEPTO"].ToString()),
                                       new XAttribute("estadoReclamo", dtN1.Tables[0].Rows[i]["ESTADORECLAMO"].ToString()),
                                       new XAttribute("fechaRespuesta", dtN1.Tables[0].Rows[i]["FECHARESPUESTA"].ToString()),
                                       new XAttribute("tipoResolucion", dtN1.Tables[0].Rows[i]["TIPORESOLUCION"].ToString()),
                                       new XAttribute("montoRestituido", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["MONTORESTITUIDO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("interesMonto", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["INTERESMONTO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("totalRestituido", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["TOTALRESTITUIDO"].ToString()).ToString("#####0.00")));


                    XAttribute dato0 = elemento.Attribute("fechaRespuesta");
                    XAttribute dato1 = elemento.Attribute("tipoResolucion");
                   


                    if (dtN1.Tables[0].Rows[i]["fechaRespuesta"].ToString() == "")
                    {
                        dato0.Remove();
                    }

                    if (dtN1.Tables[0].Rows[i]["tipoResolucion"].ToString() == "")
                    {
                        dato1.Remove();
                    }
                    cabecera.Add(elemento);
                }
            }
            /**************FIN CUERPO ARCHIVO XML*********************/


            cabecera.WriteTo(writerxml);
            writerxml.Close();



            clsMD5 Codigo = new clsMD5();
            string cod_hash = Codigo.CalculateFileHash(rutazip, clsMD5.Algorithm.MD5);

            FileStream outstream = new FileStream(md5, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash);
            writer1.Close();

            zip.AddFile(rutazip, "");
            zip.AddFile(md5, "");
            zip.Save(ruta + ".zip");

            if (Directory.Exists(ruta))
            {
                Directory.Delete(ruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception :  GENERAR ARCHIVO XML CLIQUIDEZ");

            /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO XML C06", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO XML C06");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }*/
        }
    }



  
  
   
    protected void btnGenZip_Click(object sender, EventArgs e)
    {
        string SMS;
        DateTime date;        
      
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                        CI01XML();                 

                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }       
    }
    protected void btnGenExcel_Click(object sender, EventArgs e)
    {
        string SMS;
        DateTime date;       
    
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {                                        
                        GenerarExcelCI01();                                       
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
            }
      
    }
    protected void btnGenerarHistorico_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de realizar el Cierre de Estructura?");
    }

    void GenerarExcelCI01()
    {
        try
        {
            PvError = ""; sError="";
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            try
            {
                DataSet ds = null;//(new clsReportes((objGeneral)Session["servidor"])).CargarDatos_RECLAMOS(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : GENERAR EXTRUCTURA EXCEL CI01");
                    //return;
                }
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR EXTRUCTURA EXCEL CI01");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR EXTRUCTURA EXCEL CI01");
                return;
            }

            /*** LLAMA AL PROCEDIMIENTO PARA GENERAR DATOS ***/
            Boolean r = (new clsReportes((objGeneral)Session["servidor"])).generarDataQuejasEstructura(txtFechaInicial.Text, txtFechaFinal.Text, out PvError, out sError);

            if (PvError.Length != 0 || !r)
            {
                OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : ERROR AL GENERAR DATOS DE LA ESTRUCTURA DE QUEJAS");
                return;
            }
            if (sError.Length != 0 || !r)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : ERROR AL GENERAR DATOS DE LA ESTRUCTURA DE QUEJAS");
                return;
            }

            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SEPS_RECLAMOS_COBROS", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS EXCEL CI01");
                    return;
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL CI01");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR DATOS EXCEL CI01");
                return;
            }
            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);
            //4 Manual Tecnológico Bienes o títulos valores adjudicados o recibidos en dación en pago C04
            var wbArchivo = new XLWorkbook();
            wbArchivo.Worksheets.Add(dtN1.Tables[0]);
            archivo = subruta + "\\CI01_Reclamos.xlsx";
            wbArchivo.SaveAs(subruta + "\\CI01_Reclamos.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\CI01_Reclamos.xlsx");

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR EXCEL CI01");
        }
    }


    DataTable DevolverDatos(string sFile)
    {
        SmartXLS.WorkBook m_book = new SmartXLS.WorkBook();
        m_book.readXLSX(sFile);

        //Read data from spreadsheet.
        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }

    void grabarBaseDatos(string sFile)
    {
        try
        {
            DataTable dt = DevolverDatos(sFile);
            dt.Rows.RemoveAt(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                dt.Columns[i].ColumnName = "N" + (i + 1).ToString();
            }
            if ((new clsReportes((objGeneral)Session["servidor"])).CargarDeProvision(dt, out PvError, out sError))
            {
                if (PvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("GUARDADO SATISFACTORIAMENTE");
                    //return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : ERROR GUARDAR PROVISION");

                }
                
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "MENSAJE : ERROR GUARDAR PROVISION");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR PROVISION");
            return;
        }
        /////////////////////////////
            


    }
}
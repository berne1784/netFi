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

public partial class ReportesSEPS_C_ : System.Web.UI.Page
{
    /****Autor: Walter Acevedo***/
    /**Fecha: 18/03/2016***/
    string sError, PvError, sMensaje;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            pnlValores.Visible = false;
        }
    }



    void GenerarExcelCI01()
    {
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);
            string checkCMasiva = "";
            if (chkCargaMasiva.Checked == true)
            {
                checkCMasiva = "S";

            }
            else
            {
                checkCMasiva = "N";
            }

            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsIG01("1", txtFechaInicial.Text, txtFechaFinal.Text, checkCMasiva, out sMensaje, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : GENERAR EXTRUCTURA EXCEL IG01");
                    //return;
                }
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR EXTRUCTURA EXCEL IG01");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR EXTRUCTURA EXCEL IG01");
                return;
            }


            DataSet dtN1 = new DataSet();
            try

            {
                string fechacorte = "'"+txtFechaFinal.Text+"'";
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select SECUENCIA,CODIGO_INDICADOR,GRUPO_INDICADOR,NOMBRE_INDICADOR,VALORINDICADORHOMBRE,VALORINDICADORMUJER,VALORINDICADORJURIDICO,VALORINDICADORTOTAL,"+fechacorte+ " as FECHACORTE from TEMP_SEPS_INDICADOR_GENERO order by codigo_indicador, grupo_indicador", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS EXCEL IG01");
                    return;
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL IG01");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR DATOS EXCEL IG01");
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
            archivo = subruta + "\\IG01_Indicador_Genero.xlsx";
            wbArchivo.SaveAs(subruta + "\\IG01_Indicador_Genero.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\IG01_Indicador_Genero.xlsx");

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR EXCEL IG01");
        }
    }








   

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        DateTime date;
        if (txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                CierreEstructuras();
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
  


    void IG01XML()
    {
    try
        {
            string aux = "";
            /*****************************************************************************/
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);
            string checkCMasiva = "";
            if (chkCargaMasiva.Checked==true)
            {
                checkCMasiva = "S";

            }
            else
            {
                checkCMasiva = "N";
            }


            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReporteSepsIG01("1", txtFechaInicial.Text, txtFechaFinal.Text, checkCMasiva, out sMensaje, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(PvError, "MENSAJE BD : GENERAR EXTRUCTURA IG01");
                    return;
                }
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR EXTRUCTURA IG01");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : GENERAR EXTRUCTURA IG01");
                return;
            }






            /*****************************************************************************/


            /*****************************************************************************/
            DataSet dtN1 = new DataSet();
            try
            {
                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select SECUENCIA,CODIGO_INDICADOR,GRUPO_INDICADOR,NOMBRE_INDICADOR,VALORINDICADORHOMBRE,VALORINDICADORMUJER,VALORINDICADORJURIDICO,VALORINDICADORTOTAL from TEMP_SEPS_INDICADOR_GENERO order by codigo_indicador, grupo_indicador", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS IG01");
                  
                }
                if (dtN1.Tables[0].Rows.Count == 0)
                {
                    aux = "1";
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS IG01");
                    //return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exceprion : CARGAR DATOS CI01");

              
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
                    OKMessageBox1.ShowMessage("ERROR : RUC INSTITUCIÓN XML IG01");
                   
                }
            }
            catch (Exception ex)
            {

                OKMessageBox1.ShowMessage("" + ex, "Exception :  RUC INSTITUCIÓN XML IG01");
              
            }
            /********************************************************************************/


            /********************************************************************************/
            string ruta, rutaPrin, rutazip, md5;

            ZipFile zip = new ZipFile();

            rutaPrin = @"C:\ReporteSEPS(CREDITOS)";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\IG01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text;
            Directory.CreateDirectory(ruta);

            rutazip = ruta + "\\" + "IG01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml";
            md5 = @"" + ruta + "\\" + "IG01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML

            /******INICIO DEL ARCHIVO XML**************/
            FileStream myFileStream = new FileStream(ruta + "\\" + "IG01_" + RUC + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();
    

            /**************ENCABEZADO ARCHIVO XML*********************/
            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("indicadoresIG01",
                                
                                new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/indicadoresIG01"),
                                new XAttribute("estructura", "IG01"),
                                new XAttribute("rucEntidad", RUC),
                                new XAttribute("fechaCorte", lblDia.Text + "/" + lblMes.Text + "/" + lblAnio.Text),
                                new XAttribute("numRegistro", dtN1.Tables[0].Rows.Count + 1),
                                new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                new XAttribute(n1 + "schemaLocation", "http://www.seps.gob.ec/indicadoresIG01 indicadoresIG01.xsd")

                                );

            /**************FIN ENCABEZADO ARCHIVO XML*********************/


            /**************CUERPO ARCHIVO XML*********************/
            if (aux != "1")
            {
                for (int i = 0; i < dtN1.Tables[0].Rows.Count; i++)
                {
                    // Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALOR_NOMINAL"].ToString()).ToString("#####0.00"))
                    XElement elemento = new XElement("elemento",
                                       new XAttribute("codigoIndicador", dtN1.Tables[0].Rows[i]["CODIGO_INDICADOR"]),
                                       new XAttribute("grupoIndicador", dtN1.Tables[0].Rows[i]["GRUPO_INDICADOR"].ToString()),
                                       new XAttribute("nombreIndicador", dtN1.Tables[0].Rows[i]["NOMBRE_INDICADOR"].ToString()),
                                       new XAttribute("valorIndicadorHombre", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORINDICADORHOMBRE"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorIndicadorMujer", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORINDICADORMUJER"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorIndicadorJuridico", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORINDICADORJURIDICO"].ToString()).ToString("#####0.00")),
                                       new XAttribute("valorIndicadorTotal", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALORINDICADORTOTAL"].ToString()).ToString("#####0.00")));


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
            OKMessageBox1.ShowMessage("" + ex, "Exception :  GENERAR ARCHIVO XML IG01");

           
        }
    }
   



    ///////////////////////


    public void validar(out string sMensaje)
    {
        sMensaje="";
        foreach (Control c in PnlChk.Controls)
        {
            if (c is CheckBox && ((CheckBox)c).Checked == true)
            {
                sMensaje = "1";
                return;
            }
        }
       
    }
    protected void ChkC01_CheckedChanged(object sender, EventArgs e)
    {

        ChkC02.Checked = false;
        pnlValores.Visible = false;
        
    }
    protected void ChkC02_CheckedChanged(object sender, EventArgs e)
    {

        ChkC01.Checked = false;
        pnlValores.Visible = false;

    }





    protected void btnGenZip_Click(object sender, EventArgs e)
    {
        string SMS;
        DateTime date;
        validar(out SMS);
        if (SMS == "1")
        {
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    if (ChkC01.Checked == true)
                    {
                      
                        IG01XML();
                    }
                  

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
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Reporte...");
        }
    }
    protected void btnGenExcel_Click(object sender, EventArgs e)
    {
        string SMS;
        DateTime date;
        validar(out SMS);
        if (SMS == "1")
        {
            if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    if (ChkC01.Checked == true)
                    {
                        //GenerarExcelL01();
                        GenerarExcelCI01();
                    }

                   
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
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Reporte...");
        }
    }
    protected void btnGenerarHistorico_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de realizar el Cierre de Estructura?");
    }

    protected void btnprovision_Click(object sender, EventArgs e)
    {
        // IframeDG.Attributes.Add("src", "CargarProvision.aspx?fechafin=" + txtFechaFinal.Text);

        // Iframe1.Attributes.Add("src", "Inversioncalificacionpopup.aspx?codigo=hidCodL&nombre=hidNomL");
        Iframe1.Attributes.Add("scr", "CargarProvision.aspx?fechafin =" + txtFechaFinal.Text);
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();

    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {

    }

   
        protected void cmdCargarArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            if (flieUpArchivos.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = flieUpArchivos.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "xlsx" };
                if (Array.IndexOf(formatos, ext) < 0)
                    lblMensajeError.Text = "Formato de imagen inválido.";
                else
                    GuardarArchivo(flieUpArchivos.PostedFile);
                //else
                //    GuardarBD(fileUploader1.PostedFile);
            }
            else
                lblMensajeError.Text = "Seleccione un archivo del disco duro.";
        }
        catch (Exception ex)
        {
            lblMensajeError.Text = ex.Message;
        }

    
}
    private void GuardarArchivo(HttpPostedFile file)
    {
        // Se carga la ruta física de la carpeta temp del sitio
        string ruta = Server.MapPath("~/xlsx");

        // Si el directorio no existe, crearlo
        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);

        string archivo = String.Format("{0}\\{1}", ruta, file.FileName);

        //// Verificar que el archivo no exista
        //if (File.Exists(archivo))
        //{

        //    lblMensajeError.Text = (String.Format(
        //      "Ya existe una imagen con nombre\"{0}\".", file.FileName));
        //}
        //else
        //{
        file.SaveAs(archivo);

        grabarBaseDatos(archivo);
        //}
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
            if ((new clsReportes((objGeneral)Session["servidor"])).CargarIndicadoresGenero(dt, ((objUsario)Session["usuarios"]).SCodigoUser, out PvError, out sError))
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


    void CierreEstructuras()
    {
        try
        {
            string sPvError;
            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructuraCreditos(txtFechaFinal.Text, out sPvError, out sError))
            {

                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Genero Correctamente...");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPvError, "MENSAJE BD : CIERRE ESTRUCTURAS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CIERRE ESTRUCTURAS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CIERRE ESTRUCTURAS");
        }
    }
}
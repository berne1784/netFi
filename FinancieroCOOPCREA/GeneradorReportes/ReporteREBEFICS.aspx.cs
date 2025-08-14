using System;
using System.IO;
using System.Xml;
using System.Text;
using System.IO.Compression;
using Ionic.Zip;
using ClosedXML.Excel;
using CapaDatosObjetos;
using System.Data;
using CapaDatosGeneradorReportes;
using AjaxControlToolkit;
using System.Data.SqlClient;
using CapaDeDatosCredito;
using System.Xml.Linq;
using ClosedXML.Excel.CalcEngine.Functions;

public partial class ReporteAnexoRotef : System.Web.UI.Page
{
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteAnexoRotef";
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    public void generarArchivoXml()
    {

        
        try
        {

            DataSet ds = new DataSet();
            try
            {
                Boolean respuesta = (new clsReportes((objGeneral)Session["servidor"])).ReporteRebefics(txtFechaInicial.Text, txtFechaFinal.Text, ((objUsario)Session["usuarios"]).SCodigoUser,out PvError, out sError);
                if (PvError.Length != 0)
                {

                    OKMessageBox1.ShowMessage(PvError, "Error");
                    return;
                }
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "Error");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.ToString(), "Error");
                return;
            }



            DataSet datosCabecera = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SRI_REBEFIS_CABECERA", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                return;
            }

            DataSet datosAccionistas= ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SRI_REBEFIS_ACCIONISTAS", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                return;
            }


            DataSet datosBeneficiarios = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SRI_REBEFIS_BENEFICIARIOS", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                return;
            }


            string ruta, rutaPrin, rutazip, md5;


            rutaPrin = @"C:\REBEFICS";
            Directory.CreateDirectory(rutaPrin);

            ruta = @"" + rutaPrin + "\\REBEFICS";
            Directory.CreateDirectory(ruta);

            FileStream myFileStream = new FileStream(ruta + "\\" + "REBEFICS" + ".xml", FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

            writerxml.WriteStartDocument();

            XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
            XElement cabecera = new XElement("aps",
                                new XElement("TipoIDInformante", datosCabecera.Tables[0].Rows[0]["TIPOIDINFORMANTE"].ToString()),
                                new XElement("IdInformante", datosCabecera.Tables[0].Rows[0]["IDINFORMANTE"].ToString()),
                                new XElement("TipoSociedad", datosCabecera.Tables[0].Rows[0]["TIPOSOCIEDAD"].ToString()),
                                new XElement("Anio", datosCabecera.Tables[0].Rows[0]["ANIO"].ToString()),
                                new XElement("Mes", datosCabecera.Tables[0].Rows[0]["MES"].ToString()),
                                new XElement("PorcentajeAccionarioNoBolsa", datosCabecera.Tables[0].Rows[0]["PORCENTAJEACCIONARIONOBOLSA"].ToString()),
                                new XElement("codigoOperativo", datosCabecera.Tables[0].Rows[0]["CODIGOOPERATIVO"].ToString()),
                                new XElement("PorcentajeAccionarioBolsa", datosCabecera.Tables[0].Rows[0]["PORCENTAJEACCIONARIOBOLSA"].ToString()),
                                new XElement("Anticipada", datosCabecera.Tables[0].Rows[0]["ANTICIPADA"].ToString()),
                                new XElement("TipoDeclaracion", datosCabecera.Tables[0].Rows[0]["TIPODECLARACION"].ToString()));

            XElement accionistas = new XElement("accionistas");

            for (int i = 0; i < datosAccionistas.Tables[0].Rows.Count; i++)
            {

                XElement accionista = new XElement("accionista",
                                        new XElement("tipoSujeto", datosAccionistas.Tables[0].Rows[i]["TIPOSUJETO"].ToString()),
                                        new XElement("tipoIdentificacion", datosAccionistas.Tables[0].Rows[i]["TIPOIDENTIFICACION"].ToString()),
                                        new XElement("identificacionInformantePadre", datosAccionistas.Tables[0].Rows[i]["IDENTIFICACIONINFORMANTEPADRE"].ToString()),
                                        new XElement("numeroIdentificacion", datosAccionistas.Tables[0].Rows[i]["NUMEROIDENTIFICACION"].ToString()),
                                        new XElement("primerNombre", datosAccionistas.Tables[0].Rows[i]["PRIMERNOMBRE"].ToString()),
                                        new XElement("segundoNombre", datosAccionistas.Tables[0].Rows[i]["SEGUNDONOMBRE"].ToString()),
                                        new XElement("primerApellido", datosAccionistas.Tables[0].Rows[i]["PRIMERAPELLIDO"].ToString()),
                                        new XElement("segundoApellido", datosAccionistas.Tables[0].Rows[i]["SEGUNDOAPELLIDO"].ToString()),
                                        new XElement("nombresRazonSocial", datosAccionistas.Tables[0].Rows[i]["NOMBRESRAZONSOCIAL"].ToString()),
                                        new XElement("tipoRegimenFiscal", datosAccionistas.Tables[0].Rows[i]["TIPOREGIMENFISCAL"].ToString()),
                                        new XElement("tipoSociedadExt", datosAccionistas.Tables[0].Rows[i]["TIPOSOCIEDADEXT"].ToString()),
                                        new XElement("figuraJuridicaExt", datosAccionistas.Tables[0].Rows[i]["FIGURAJURIDICAOTROEXT"].ToString()),
                                        new XElement("figuraJuridicaOtroExt", datosAccionistas.Tables[0].Rows[i]["FIGURAJURIDICAOTROEXT"].ToString()),
                                        new XElement("esSociedadPublicaExt", datosAccionistas.Tables[0].Rows[i]["ESSOCIEDADPUBLICAEXT"].ToString()),
                                        new XElement("Menor10porc", datosAccionistas.Tables[0].Rows[i]["MENOR10PORC"].ToString()),
                                        new XElement("porcentajeAccionarioNoBolsaExt", datosAccionistas.Tables[0].Rows[i]["PORCENTAJEACCIONARIOBOLSAEXT"].ToString()),
                                        new XElement("esBeneficiarioFinal", datosAccionistas.Tables[0].Rows[i]["ESBENEFICIARIOFINAL"].ToString()));

                XElement infoParticipacionAccionaria = new XElement("infoParticipacionAccionaria",
                                                        new XElement("codigoNivel", datosAccionistas.Tables[0].Rows[i]["CODIGONIVEL"].ToString()),
                                                        new XElement("tipoRelacionadoSociedad", datosAccionistas.Tables[0].Rows[i]["TIPORELACIONADOSOCIEDAD"].ToString()),
                                                        new XElement("porcentajeParticipacion", datosAccionistas.Tables[0].Rows[i]["PORCENTAJEPARTICIPACION"].ToString()),
                                                        new XElement("parteRelacionadaInformante", datosAccionistas.Tables[0].Rows[i]["PARTERELACIONADAINFORMANTE"].ToString()));

                accionista.Add(infoParticipacionAccionaria);


                XElement ubicacionResidenciaFiscal = new XElement("ubicacionResidenciaFiscal",
                                                     new XElement("paisResidenciaFiscal", datosAccionistas.Tables[0].Rows[i]["UBICACIONRESIDENCIAFISCAL"].ToString()));
                accionista.Add(ubicacionResidenciaFiscal);

                accionistas.Add(accionista);
            }

            XElement beneficiarios = new XElement("beneficiarios");

            for (int i = 0; i < datosBeneficiarios.Tables[0].Rows.Count; i++)
            {

                XElement beneficiario = new XElement("beneficiario",
                                       new XElement("tipoIdentificacion", datosBeneficiarios.Tables[0].Rows[i]["TIPOIDENTIFICACION"].ToString()),
                                       new XElement("numeroIdentificacion", datosBeneficiarios.Tables[0].Rows[i]["NUMEROIDENTIFICACION"].ToString()),
                                       new XElement("primerNombre", datosBeneficiarios.Tables[0].Rows[i]["PRIMERNOMBRE"].ToString()),
                                       new XElement("segundoNombre", datosBeneficiarios.Tables[0].Rows[i]["SEGUNDONOMBRE"].ToString()),
                                       new XElement("primerApellido", datosBeneficiarios.Tables[0].Rows[i]["PRIMERAPELLIDO"].ToString()),
                                       new XElement("segundoApellido", datosBeneficiarios.Tables[0].Rows[i]["SEGUNDOAPELLIDO"].ToString()),
                                       new XElement("fechaNacimiento", Convert.ToDateTime(datosBeneficiarios.Tables[0].Rows[i]["FECHANACIMIENTO"].ToString()).ToString("dd/MM/yyyy")),
                                       new XElement("porPropiedad", datosBeneficiarios.Tables[0].Rows[i]["PORPROPIEDAD"].ToString()),
                                       new XElement("porcentajePropiedad", Convert.ToDecimal(datosBeneficiarios.Tables[0].Rows[i]["PORCENTAJEPROPIEDAD"].ToString())),
                                       new XElement("porOtrosMotivos", datosBeneficiarios.Tables[0].Rows[i]["POROTROSMOTIVOS"].ToString()),
                                       new XElement("porOtrosRelacionados", datosBeneficiarios.Tables[0].Rows[i]["POROTROSRELACIONADOS"].ToString()),
                                       new XElement("porAdministracion", datosBeneficiarios.Tables[0].Rows[i]["PORADMINISTRACION"].ToString()),
                                       new XElement("nacionalidadUno", datosBeneficiarios.Tables[0].Rows[i]["NACIONALIDADUNO"].ToString()),
                                       new XElement("residenciaFiscal", datosBeneficiarios.Tables[0].Rows[i]["RESIDENCIAFISCAL"].ToString()),
                                       new XElement("jurisdiccion", datosBeneficiarios.Tables[0].Rows[i]["JURISDICCION"].ToString()),
                                       new XElement("provincia", datosBeneficiarios.Tables[0].Rows[i]["PROVINCIA"].ToString()),
                                       new XElement("ciudad", datosBeneficiarios.Tables[0].Rows[i]["CIUDAD"].ToString()),
                                       new XElement("canton", datosBeneficiarios.Tables[0].Rows[i]["CANTON"].ToString()),
                                       new XElement("parroquia", datosBeneficiarios.Tables[0].Rows[i]["PARROQUIA"].ToString()),
                                       new XElement("calle", datosBeneficiarios.Tables[0].Rows[i]["CALLE"].ToString()),
                                       new XElement("numero", datosBeneficiarios.Tables[0].Rows[i]["NUMERO"].ToString()),
                                       new XElement("interseccion", datosBeneficiarios.Tables[0].Rows[i]["INTERSECCION"].ToString()),
                                       new XElement("codigoPostal", datosBeneficiarios.Tables[0].Rows[i]["CODIGOPOSTAL"].ToString()),
                                       new XElement("referencia", datosBeneficiarios.Tables[0].Rows[i]["REFERENCIA"].ToString()));

                beneficiarios.Add(beneficiario);


            }

            cabecera.Add(accionistas);
            cabecera.Add(beneficiarios);

            cabecera.WriteTo(writerxml);
            writerxml.Close();

            string zipPath = Path.Combine(rutaPrin, "archivo.zip");

            ZipFile zip = new ZipFile();
            zip.AddFile(ruta + "\\" + "REBEFICS" + ".xml", "");  // Agrega el XML en la raíz del ZIP
            zip.Save(zipPath);  // Guarda el ZIP
            




            Response.Redirect("~/printxls.aspx?archivo=" + zipPath);
            
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error");
            return;
        }
    }


    void ArchivoExcel()
    {
        try
        {

            string rutaPrincipal = "C:\\REBEFICS";

            if (!Directory.Exists(rutaPrincipal))
            {
                Directory.CreateDirectory(rutaPrincipal);
            }

            string rutaArchivo = rutaPrincipal + "\\REBEFICS.xlsx";

            if (Directory.Exists(rutaArchivo))
            {
                Directory.Delete(rutaArchivo, true);
            }


            DataSet ds = new DataSet();
            try
            {
                Boolean respuesta = (new clsReportes((objGeneral)Session["servidor"])).ReporteRebefics(txtFechaInicial.Text, txtFechaFinal.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out PvError, out sError);
                if (PvError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(PvError, "Error");
                    return;
                }
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "Error");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.ToString(), "Error");
                return;
            }



            DataSet datosCabecera = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SRI_REBEFIS_CABECERA", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                return;
            }

            DataSet datosAccionistas = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SRI_REBEFIS_ACCIONISTAS", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                return;
            }


            DataSet datosBeneficiarios = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM TEMP_SRI_REBEFIS_BENEFICIARIOS", out sError));
            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                return;
            }



            var wbCli = new XLWorkbook();
            wbCli.Worksheets.Add(datosCabecera.Tables[0], "CABECERA");
            wbCli.Worksheets.Add(datosAccionistas.Tables[0], "ACCIONISTAS");
            wbCli.Worksheets.Add(datosBeneficiarios.Tables[0], "BENEFICIARIOS");
            wbCli.SaveAs(rutaArchivo);


            Response.Redirect("~/printxls.aspx?archivo=" + rutaArchivo);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error al imprimir");
        }

    }
   

    protected void btnGenerarZIP_Click(object sender, EventArgs e)
    {
        try
        {
            lblError.Text = "";
            DateTime date;
            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
                {
                    if (Convert.ToDateTime(txtFechaInicial.Text) > Convert.ToDateTime(txtFechaFinal.Text))
                    {
                        OKMessageBox1.ShowMessage("La fecha inicial no puede ser mayor a la fecha final");
                        return;
                    }

                    generarArchivoXml();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "Estructura de Datos");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error");
        }
       
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {

                if (Convert.ToDateTime(txtFechaInicial.Text) > Convert.ToDateTime(txtFechaFinal.Text))
                {
                    OKMessageBox1.ShowMessage("La fecha inicial no puede ser mayor a la fecha final");
                    return;
                }

                ArchivoExcel();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "Estructura de Datos");
        }
    }
}

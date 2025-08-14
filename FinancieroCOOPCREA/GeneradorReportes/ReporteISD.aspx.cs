using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Web.Script.Serialization;
using System.Net;
using CapaDatosObjetos;
using CapaDeDatosCommons.Models;
using CapaDeDatosCommons;

public partial class GeneradorReportes_ReporteISD : System.Web.UI.Page
{
    string sError, sPvError, sPvMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteISD";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        //SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            this.getAnios();
        }
    }

    protected void btnGenerarEstructura_Click(object sender, EventArgs e)
    {
        var apiClient = new ApiClient();
        EstructuraRequest dataRequest = new EstructuraRequest()
        {
            codEstruc = txtCodEstructura.Text,
            codIfi = txtCodIfi.Text,
            rucIfi = txtRucIfi.Text,
            mes = ddlMes.SelectedItem.Value,
            anio = ddlAnio.SelectedItem.Value
        };

        try
        {
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            string errorCred = "";
            CredencialesProducto credencialesApi = procCommons.GetCredencialesProducto(1, 11, out errorCred);

            if (!String.IsNullOrEmpty(errorCred))
            {
                OKMessageBox1.ShowMessage(errorCred, "Credenciales API");
                return;
            }

            var jsonRequest = new JavaScriptSerializer().Serialize(dataRequest);

            //var resp = new clsRespuestasMicrosJSON();
            clsRespuestasMicrosJSON estructura = apiClient.MethodPostGeneric<clsRespuestasMicrosJSON>(credencialesApi.Url, jsonRequest);
            log.Info(estructura.ESTRUCTURA);
            if (estructura.ESTRUCTURA.Length == 0)
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al generar la estructura");
            }
            else
            {
                // 1. Decodificar la cadena Base64 a un arreglo de bytes
                byte[] bytes = Convert.FromBase64String(estructura.ESTRUCTURA);

                // 2. Convertir los bytes a una cadena de texto (XML)
                string xmlString = Encoding.UTF8.GetString(bytes);

                // 3. Crear una ruta en la unidad C para almacenar el archivo
                string folderPath = Path.Combine("C:\\", "ArchivosXML");
                Directory.CreateDirectory(folderPath); // Crear la carpeta si no existe

                // Crear un nombre de archivo único para el archivo XML
                //string fileName = $"Ejemplo_{DateTime.Now:yyyyMMddHHmmssfff}.xml";
                // 4. Nombre del archivo
                string fileName = String.Format("EstructuraISD_{0}_{1}.xml", ddlMes.SelectedItem.Value, ddlAnio.SelectedItem.Value);

                // Ruta completa del archivo XML
                string xmlFilePath = Path.Combine(folderPath, fileName);

                try
                {
                    // 5. Guardar el XML en el archivo
                    File.WriteAllText(xmlFilePath, xmlString);
                }
                catch (Exception ex)
                {
                    // Manejar la excepción (registrar o imprimir detalles)
                    Console.WriteLine("Error al guardar el archivo: " + ex.Message);
                }

                try
                {
                    #region Para descargar tipo ZIP
                    /*ZipFile zip = new ZipFile();

                    String sRutaZip = folderPath + "\\" + "EstructuraISD" + "_" + ddlMes.SelectedItem.Value + "_" + ddlAnio.SelectedItem.Value + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;

                    if (Directory.Exists(sRutaZip))
                    {
                        Directory.Delete(sRutaZip, true);
                    }

                    zip.AddFile(xmlFilePath, "");

                    zip.Save(sRutaZip + ".zip");

                    Response.Redirect("~/printxls.aspx?archivo=" + sRutaZip + ".zip");*/
                    #endregion

                    #region Para descargarse como archivo tipo XML
                    Response.Redirect("~/printxls.aspx?archivo=" + xmlFilePath);
                    #endregion
                }
                catch (Exception ex)
                {
                    // Manejar la excepción (registrar o imprimir detalles)
                    Console.WriteLine("Error al descargar el archivo: " + ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error");
        }
    }

    protected void getAnios()
    {
        DateTime dateTime = DateTime.Now;
        int year = dateTime.Year - 1;
        ddlAnio.Items.Clear();
        int limit = year + 5;
        for (int i = year; i <= limit; i++)
        {
            ddlAnio.Items.Insert(0, new ListItem(i.ToString().ToUpper(), i.ToString()));
        }

        ddlAnio.DataBind();
    }

    public class EstructuraRequest
    {
        public string codEstruc { get; set; }
        public string codIfi { get; set; }
        public string rucIfi { get; set; }
        public string mes { get; set; }
        public string anio { get; set; }
    }

    public class clsRespuestasMicrosJSON
    {
        public string ESTRUCTURA { get; set; }

    }
}
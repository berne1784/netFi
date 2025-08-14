using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosDocumentologia;
using System.IO;
using System.Diagnostics;

public partial class Caja_PopupPlazoFijoPDF : System.Web.UI.Page
{
    string sPV_Error, sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblCodigoOpcion.Text = Request.QueryString["CODIGO_OPCION"];
            lblCodigoSubopcion.Text = Request.QueryString["CODIGO_SUBOPCION"];
            lblCodigoGrupo.Text = Request.QueryString["CODIGO_GRUPO"];
            lblCodigoDucumento.Text = Request.QueryString["CODIGO_DOCUMENTO"];
            lblNombreSocio.Text = Request.QueryString["NOMBRE_SOCIO"];
            lblCodigoSocio.Text = Request.QueryString["CODIGO_SOCIO"];
            lblCodigoPlazo.Text = Request.QueryString["NUMERO_OPERACION"];
            lblNumeroImagen.Text = Request.QueryString["NUMERO_IMAGEN"];
            lblCodigoAdicional.Text = Request.QueryString["CODIGO_ADCIONAL"];

            CargarPDF();
        }
    }

    private void CargarPDF()
    {
        string sNombreArchivoPDF;
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubopcion.Text, lblCodigoGrupo.Text, lblCodigoDucumento.Text, lblCodigoSocio.Text,
                                                                                  lblCodigoPlazo.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, lblNumeroImagen.Text, lblCodigoAdicional.Text,
                                                                                  out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No se ha encontrado ningun documento...");
                        return;
                    }
                    sNombreArchivoPDF = lblCodigoSocio.Text + "-" + lblNombreSocio.Text + "-" + lblCodigoPlazo.Text;

                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                           sNombreDirectorio = "tem_Plazo_Fijo", //****nombre de la carpeta en donde se va guardar los archivos.
                           sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[6]));
                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";
                    if (Directory.Exists(sFile))
                    {
                        Directory.Delete(sFile, true);
                    }

                    File.Delete(sFile);//***Eliminamos el Archivo 

                    FileStream fs = new FileStream(sFile, FileMode.Create);

                    fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                    fs.Close();

                    /*System.Diagnostics.Process obj = new System.Diagnostics.Process();
                    obj.StartInfo.FileName = sFile;
                    obj.Start();*/

                    IframePDF.Visible = true;

                    string a =  clsBase64Helper.TextoABase64("EstaOK");

                    IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : RECUPERAR DOCUMENTO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : RECUPERAR DOCUMENTO");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de visualizar el Documento..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : RECUPERAR DOCUMENTO");
        }
    }
}
using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Compras_PopupPDFRIDE : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupPDFRIDE";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblNumeroFactura.Text = Request.QueryString["sNumeroFactura"].ToString();
            lblCodigoProveedor.Text = Request.QueryString["sCodigoProveedor"].ToString();
            lblTipoFactura.Text = Request.QueryString["tipoFactura"].ToString();
            CargarRide();
        }
    }

    private void CargarRide()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsComprasBandeja(objGen)).ListaPDFRIDE(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroFactura.Text,lblCodigoProveedor.Text, lblTipoFactura.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    string sNombreArchivoPDF = "001";
                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                           sNombreDirectorio = "tem_ride", //****nombre de la carpeta en donde se va guardar los archivos.
                                           sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[12]));
                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                    File.Delete(sFile);//***Eliminamos el Archivo 

                    FileStream fs = new FileStream(sFile, FileMode.Create);

                    fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                    fs.Close();
                    //System.Diagnostics.Process obj = new System.Diagnostics.Process();
                    //obj.StartInfo.FileName = sFile;
                    //obj.Start();


                    IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VISUALIZAR RIDE FACTURA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VISUALIZAR RIDE FACTURA");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VISUALIZAR RIDE FACTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VISUALIZAR RIDE FACTURA");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE POPUP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE POPUP");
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
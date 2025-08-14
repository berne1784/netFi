using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;

public partial class Credito_PopuPDFDOCSMART : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopuPDFDOCSMART";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblBotonActivo.Text = "0";

            lblNumeroCredito.Text = Request.QueryString["sNumeroCredito"].ToString();

            lnkbtnPagare_Click(null, null);
        }
    }

    private void CargarDocumentos(string sNombreArchivoPDF, string sNumeroCredito, string sTipoDocumento, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarDocumentos(sNumeroCredito, sTipoDocumento, out sError);
            if (sError.Length == 0)
            {
                string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                   sNombreDirectorio = "tempDocumentosCreditosPW", //****nombre de la carpeta en donde se va guardar los archivos.
                                   sNombreArchivo = sNombreArchivoPDF + "_" + sNumeroCredito;//***nombre del archivo
                string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                Directory.CreateDirectory(rutaPrin);

                File.Delete(rutaPrin + @"\" + sNombreArchivo + ".pdf");//***Eliminamos el Archivo 

                byte[] bytesPagere = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytesPagere);

                IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
            }
            else
            {
                sEtiqueta = "ERROR : BUSCAR DOCUMENTOS";
                sMensajeError = sError;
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

            sEtiqueta = "Exception: BUSCAR DOCUMENTOS";
            sMensajeError = "Ha ocurrido un error al momento de buscar el documento. " + ex.Message + " - " + linea;
        }
    }

    private void activaBoton(string sCodigoBtnA, string sCodigoBtnD)
    {
        if (sCodigoBtnA == "1")
            lnkbtnPagare.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0657f9");

        if (sCodigoBtnA == "2")
            lnkbtnSolicitud.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0657f9");

        if (sCodigoBtnA == "3")
            lnkbtnTabAmortiza.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0657f9");

        if (sCodigoBtnA == "4")
            lnkbtnAutorizaion.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0657f9");


        if (sCodigoBtnD == "1")
            lnkbtnPagare.ForeColor = System.Drawing.ColorTranslator.FromHtml("#6693ef");

        if (sCodigoBtnD == "2")
            lnkbtnSolicitud.ForeColor = System.Drawing.ColorTranslator.FromHtml("#6693ef");

        if (sCodigoBtnD == "3")
            lnkbtnTabAmortiza.ForeColor = System.Drawing.ColorTranslator.FromHtml("#6693ef");

        if (sCodigoBtnD == "4")
            lnkbtnAutorizaion.ForeColor = System.Drawing.ColorTranslator.FromHtml("#6693ef");
    }

    protected void lnkbtnPagare_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        activaBoton("1", lblBotonActivo.Text);
        lblBotonActivo.Text = "1";
        CargarDocumentos("Pagare", lblNumeroCredito.Text, "1", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkbtnSolicitud_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        activaBoton("2", lblBotonActivo.Text);
        lblBotonActivo.Text = "2";
        CargarDocumentos("Solicitud", lblNumeroCredito.Text, "2", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkbtnTabAmortiza_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        activaBoton("3", lblBotonActivo.Text);
        lblBotonActivo.Text = "3";
        CargarDocumentos("TablaAmortizacion", lblNumeroCredito.Text, "3", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkbtnAutorizaion_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        activaBoton("4", lblBotonActivo.Text);
        lblBotonActivo.Text = "4";
        CargarDocumentos("TablaAmortizacion", lblNumeroCredito.Text, "4", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkbtnSalir_Click(object sender, EventArgs e)
    {

    }
}
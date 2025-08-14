using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using System.Diagnostics;
using System.IO;
using System.Data;
using CapaDeValidacion;

public partial class Compras_PopupImagenesFacturas : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupImagenesFacturas";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            pnlImagen.Visible = false;
            pnlPDF.Visible = false;

            lblNumeroFactura.Text = Request.QueryString["sNumeroFactura"];
            lblCodigoProveedor.Text = Request.QueryString["sCodigoProveedor"];
            lblNombreProveedor.Text = Request.QueryString["sNombreProveedor"];
            lblCodigoEstadoFact.Text = Request.QueryString["sEstadoFactura"];
            lblDescripEstadoFact.Text = Request.QueryString["sDescripEstadoFactura"];
            lblActivaEdicion.Text = Request.QueryString["ActivaEdicion"];
            lblTipoFactura.Text = Request.QueryString["tipoFactura"];


            ListadoArchFacturas(out sMensajeError, out sEtiqueta);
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

            if (grdDocumentos.Rows.Count != 0)
            {
                CargaPrimerUltimoArchivo(0, out sMensajeError, out sEtiqueta);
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

            lblNumRegisAcrhi.Text = "0";
        }
    }

    private void ListadoArchFacturas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).ListaArchivosFacturas("T", "", lblCodigoProveedor.Text,lblNumeroFactura.Text,
                                                          ((objUsario)Session["usuarios"]).SCodigoEmp, lblTipoFactura.Text,out sPVError, out sError));
            if (sError.Length == 0)
            {
                grdDocumentos.DataSource = ds.Tables[0];
                grdDocumentos.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA ARCHIVOS FACTURA";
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

            sEtiqueta = "Exception : LISTA ARCHIVOS FACTURA";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargaPrimerUltimoArchivo(int sNumreg,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        pnlImagen.Visible = false;
        pnlPDF.Visible = false;
        ImgArchivo.ImageUrl = "";

        try
        {
            int rowNum = sNumreg;
            lblNumRegisAcrhi.Text = rowNum.ToString();
            grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).ListaArchivosFacturas("U", ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoArchivoGRDDOC")).Text,
                                                                                     ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoProveedorGRDDOC")).Text,
                                                                                     ((Label)grdDocumentos.Rows[rowNum].FindControl("lblNumeroFacturaGRDDOC")).Text,
                                                                                     ((objUsario)Session["usuarios"]).SCodigoEmp,lblTipoFactura.Text, out sPVError, out sError));
            if (sError.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR ARCHIVO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR ARCHIVO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (((Label)grdDocumentos.Rows[rowNum].FindControl("lblTipoArchivoGRDDOC")).Text == "I")
            {
                pnlImagen.Visible = true;

                Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["ARCHIVO"]));
                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                ImgArchivo.ImageUrl = "data:image/png;base64," + base64String;
            }
            else
            {
                pnlPDF.Visible = true;

                string sNombreArchivoPDF = lblCodigoProveedor.Text + lblNumeroFactura.Text;
                string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                       sNombreDirectorio = "tem_Archi_Fact", //****nombre de la carpeta en donde se va guardar los archivos.
                                       sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                Directory.CreateDirectory(rutaPrin);

                byte[] bits = ((byte[])(ds.Tables[0].Rows[0]["ARCHIVO"]));
                string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                File.Delete(sFile);//***Eliminamos el Archivo 

                FileStream fs = new FileStream(sFile, FileMode.Create);

                fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                fs.Close();

                /*System.Diagnostics.Process obj = new System.Diagnostics.Process();
                obj.StartInfo.FileName = sFile;
                obj.Start();*/

                IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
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

            sEtiqueta = "Exception : CARGA PRIMER ARCHIVO";
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            

            if ((new clsComprasBandeja((objGeneral)Session["servidor"])).GuardarArchivosFacturas("ELIMINAR",lblCodigoArchivoEli.Text,lblCodigoProvEli.Text,lblNumFacturaEli.Text,
                                                                                                null, "", "", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoEstadoFact.Text, lblTipoFactura.Text,out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El archivo se ha eliminado exitosamente...");
                    ListadoArchFacturas(out sMensajeError, out sEtiqueta);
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

                    if (grdDocumentos.Rows.Count > 0)
                    {
                        CargaPrimerUltimoArchivo(grdDocumentos.Rows.Count - 1, out sMensajeError, out sEtiqueta);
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
                    else
                    {
                        pnlImagen.Visible = false;
                        pnlPDF.Visible = false;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  ELIMINAR ARCHIVO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  ELIMINAR ARCHIVO");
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
                OKMessageBox1.ShowMessage(sError, "ERROR : ELIMINAR ARCHIVO");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ELIMINAR ARCHIVO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ELIMINAR ARCHIVO");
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

       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELIMINAR ARCHIVO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELIMINAR ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            if (lblNumeroFactura.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar el archivo debido a que no existe el número de la Factura...");
                return;
            }

            if (lblCodigoProveedor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar el archivo debido a que no existe el código del Proveedor...");
                return;
            }

            if (lblCodigoEstadoFact.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar el archivo debido a que no existe el estado de la Factura...");
                return;
            }
            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar las Observaciones...");
                return;
            }

            if (fUpLoadArchivo.HasFile)
            {
                string ext = fUpLoadArchivo.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "pdf" };
                if (Array.IndexOf(formatos, ext) < 0)
                {
                    OKMessageBox1.ShowMessage("El archivo no tiene el formato correcto, tiene que ser un archivo PDF");
                    return;
                }

                using (BinaryReader reader1 = new BinaryReader(fUpLoadArchivo.PostedFile.InputStream))
                {
                    byte[] sArchivo = reader1.ReadBytes(fUpLoadArchivo.PostedFile.ContentLength);
                    string sNombreArchivo = fUpLoadArchivo.FileName;

                    if ((new clsComprasBandeja((objGeneral)Session["servidor"])).GuardarArchivosFacturas("GRABAR", "", lblCodigoProveedor.Text, lblNumeroFactura.Text,
                                                                                sArchivo, sNombreArchivo, txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoEstadoFact.Text, lblTipoFactura.Text,out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            txtObservaciones.Text = "";
                            OKMessageBox1.ShowMessage("El archivo se guardo exitosamente...");
                            ListadoArchFacturas(out sMensajeError, out sEtiqueta);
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

                            CargaPrimerUltimoArchivo(grdDocumentos.Rows.Count-1, out sMensajeError, out sEtiqueta);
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
                        else
                        {
                          
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  GUARDAR ARCHIVOS FACTURA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR ARCHIVOS FACTURA");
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GUARDAR ARCHIVOS FACTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR ARCHIVOS FACTURA");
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
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un archivo...");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR ARCHIVOS FACTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR ARCHIVOS FACTURA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_documento")
        {
            pnlImagen.Visible = false;
            pnlPDF.Visible = false;
            ImgArchivo.ImageUrl = "";
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDocumentos.Rows[int.Parse(lblNumRegisAcrhi.Text)].BackColor = System.Drawing.Color.White;
                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegisAcrhi.Text = rowNum.ToString();

                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet ds = ((new clsComprasBandeja(objGen)).ListaArchivosFacturas("U", ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoArchivoGRDDOC")).Text,
                                                                                         ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoProveedorGRDDOC")).Text,
                                                                                         ((Label)grdDocumentos.Rows[rowNum].FindControl("lblNumeroFacturaGRDDOC")).Text,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoEmp, lblTipoFactura.Text,out sPVError, out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "RECUPERAR ACRHIVO");
                    return;
                }
               
                if (((Label)grdDocumentos.Rows[rowNum].FindControl("lblTipoArchivoGRDDOC")).Text == "I")
                {
                    pnlImagen.Visible = true;
                    
                    Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["ARCHIVO"]));
                    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    ImgArchivo.ImageUrl = "data:image/png;base64," + base64String;
                }
                else
                {
                    pnlPDF.Visible = true;

                    string sNombreArchivoPDF = lblCodigoProveedor.Text + lblNumeroFactura.Text;
                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                           sNombreDirectorio = "tem_Archi_Fact", //****nombre de la carpeta en donde se va guardar los archivos.
                                           sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    byte[] bits = ((byte[])(ds.Tables[0].Rows[0]["ARCHIVO"]));
                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                    File.Delete(sFile);//***Eliminamos el Archivo 

                    FileStream fs = new FileStream(sFile, FileMode.Create);

                    fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                    fs.Close();

                    /*System.Diagnostics.Process obj = new System.Diagnostics.Process();
                    obj.StartInfo.FileName = sFile;
                    obj.Start();*/

                    IframePDF.Attributes["src"] = "../Documentologia/VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  VER ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  VER ARCHIVO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        if (e.CommandName == "eliminar_documento")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            lblCodigoArchivoEli.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoArchivoGRDDOC")).Text;
            lblCodigoProvEli.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoProveedorGRDDOC")).Text;
            lblNumFacturaEli.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblNumeroFacturaGRDDOC")).Text;

            SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar el documento?");
        }
    }

    protected void grdDocumentos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                /*if (lblActivaEdicion.Text == "S")
                {
                    btnGuardar.Enabled = true;
                    e.Row.Cells[1].Enabled = true;
                }
                else
                {
                    btnGuardar.Enabled = false;
                    e.Row.Cells[1].Enabled = false;
                    e.Row.Cells[1].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
                }*/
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

      
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ACTIVA EDICIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ACTIVA EDICIÓN");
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
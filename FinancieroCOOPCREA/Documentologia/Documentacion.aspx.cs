using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.IO;
using System.Data;
using System.Net;
using CapaDeDatosDocumentologia;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using CapaDeValidacion;
using System.Text;

public partial class Mantenimiento_Documentacion : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Documentacion";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            
            lblCodigoOpcion.Text = Request.QueryString["CODIGO"];
            lblCodigoOpcionAUX.Text = Request.QueryString["CODIGO"];
            lblCodigoSubOpcion.Text = Request.QueryString["SUBCODIGO"];
            lblCodigoSubOpcionAUX.Text = Request.QueryString["SUBCODIGO"];
            lblCodigoSocio.Text = Request.QueryString["CODIGO_SOCIO"];
            lblNumeroOperacion.Text = Request.QueryString["NUMERO_OPERACION"];
            lblNumeroOperacionAUX.Text = Request.QueryString["NUMERO_OPERACION"];
            lblActivaInactiva.Text = Request.QueryString["ACTIVA"];
            lblCodigoAlterno.Text = Request.QueryString["CODIGO_ALTERNO"];
            lblCodigoAlternoInicial.Text = Request.QueryString["CODIGO_ALTERNO"];
            lblEliminaSN.Text = Request.QueryString["ELIMINA"];
            lblCodigoGrupoDoc.Text = Request.QueryString["CODIGO_GRUPO"];
            

            ConsultaDocumentosGRD(lblCodigoSocio.Text, lblNumeroOperacion.Text,lblCodigoAlterno.Text, lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupoDoc.Text, out sMensajeError, out sEtiqueta);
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

            ConsultaProcesos(out sMensajeError, out sEtiqueta);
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

            ConsultaGrupos(out sMensajeError, out sEtiqueta);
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
            if(lblCodigoGrupoDoc.Text.Trim() != "")
            {
                ddlBusGrupo.Enabled = false;
                ddlBusGrupo.SelectedValue = lblCodigoGrupoDoc.Text;
            }

            ConsultaDocumentos(out sMensajeError, out sEtiqueta);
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

            Grupos(out sMensajeError, out sEtiqueta);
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

            IframePDF.Visible = false;
            imgImagenes.Visible = false;

            TabContainer2.ActiveTabIndex = 0;

            ImgBtnExitFullScreem.Visible = false;


            if (lblCodigoOpcion.Text.Equals("TAR_SOLI_TARJETA") && lblCodigoSubOpcion.Text.Equals("DOC_TAR_SOLI_TARJETA"))
            {
                PdfMaximoGuarado(out sMensajeError, out sEtiqueta);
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

            //VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, "3", "5",
            //                lblCodigoSocio.Text, lblNumeroOperacion.Text, "1", lblCodigoAlternoInicial.Text);
        }
    }

    private void Grupos(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ListaGrupos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                ddlBusGrupo.DataValueField = "CODIGO_GRUPO";
                ddlBusGrupo.DataTextField = "DESCRIPCION";

                ddlBusGrupo.DataSource = ds.Tables[0];
                ddlBusGrupo.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : GRUPOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GRUPOS";
            sMensajeError = "" + ex;
        }
    }

    private void FiltroDocumentos(string sCodigoSocio, string sNumeroOperacion, string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sDocuCarga, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).FiltroGrupos(sCodigoSocio, sNumeroOperacion, sCodigoOpcion, sCodigoSubOpcion, sCodigoGrupo, sDocuCarga, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDocumentos.DataSource = ds.Tables[0];
                    grdDocumentos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : FILTRO DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : FILTRO DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FILTRO DOCUMENTOS";
            sMensajeError = "" + ex;
        }
    }


    private void ConsultaDocumentosGRD(string sCodigoSocio, string sNumeroOperacion, string sCodigoAdicional, string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupoDoc, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            lblEtiNomConyuge.Visible = false;
            lblEtiNomConyuge.Visible = false;
            lblCedulaConySocio.Visible = false;
            lblNombreConySocio.Visible = false;
            lblCedulaConySocio.Text = null;
            lblNombreConySocio.Text = null;

            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentos(sCodigoSocio, sNumeroOperacion, sCodigoAdicional,sCodigoOpcion,sCodigoSubOpcion, sCodigoGrupoDoc, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDocumentos.DataSource = ds.Tables[1];
                    grdDocumentos.DataBind();

                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblCedulaSocio.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                        lblNombreSocio.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();

                        if (ds.Tables[0].Rows[0]["cedula_conyuge"].ToString().Length != 0)
                        {
                            lblEtiNomConyuge.Visible = true;
                            lblEtiNomConyuge.Visible = true;
                            lblCedulaConySocio.Visible = true;
                            lblNombreConySocio.Visible = true;

                            lblCedulaConySocio.Text = ds.Tables[0].Rows[0]["cedula_conyuge"].ToString();
                            lblNombreConySocio.Text = ds.Tables[0].Rows[0]["nombre_conyuge"].ToString();
                        }
                        else
                        {
                            lblEtiNomConyuge.Visible = false;
                            lblCedulaConySocio.Visible = false;
                            lblNombreConySocio.Visible = false;
                        }
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CONSULTA DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONSULTA DOCUMENTOS";
            sMensajeError = "" + ex;
        }
    }

    private void ConsultaProcesos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaListaProcesos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlProcesoCodOpcion.DataValueField = "CODIGO_OPCION";
                ddlProcesoCodOpcion.DataTextField = "DESCRIPCION_OPCION";

                ddlProcesoCodOpcion.DataSource = ds.Tables[0];
                ddlProcesoCodOpcion.DataBind();

                ddlProcesoCodOpcion_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA PROCESOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONSULTA PROCESOS";
            sMensajeError = "" + ex;
        }
    }

    private void ConsultaSubProcesos(string sCodigoOpcion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaListaSubProcesos(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoOpcion, out sError);
            if (sError.Length == 0)
            {
                ddlSubProCodigoSubOpcion.DataValueField = "CODIGO_SUBOPCION";
                ddlSubProCodigoSubOpcion.DataTextField = "DESCRIPCION_SUBOPCION";

                ddlSubProCodigoSubOpcion.DataSource = ds.Tables[0];
                ddlSubProCodigoSubOpcion.DataBind();

            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA SUBPROCESOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONSULTA SUBPROCESOS";
            sMensajeError = "" + ex;
        }
    }

    private void ConsultaGrupos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaListaGrupos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlGrupo.DataValueField = "CODIGO_GRUPO";
                ddlGrupo.DataTextField = "DESCRIPCION";

                ddlGrupo.DataSource = ds.Tables[0];
                ddlGrupo.DataBind();

            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA SUBPROCESOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONSULTA SUBPROCESOS";
            sMensajeError = "" + ex;
        }
    }

    private void ConsultaDocumentos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaListaDocumentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlDocumento.DataValueField = "CODIGO_DOCUMENTO";
                ddlDocumento.DataTextField = "DESCRIPCION";

                ddlDocumento.DataSource = ds.Tables[0];
                ddlDocumento.DataBind();

            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA SUBPROCESOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONSULTA SUBPROCESOS";
            sMensajeError = "" + ex;
        }
    }

    private void VerDocumentos(string sCodigoOpcion, string sCodigoSubopcion, string sCodigoGrupo, string sCodigoDocumento,
                               string sCodigoSocio, string sNumeroOperacion, string sNumeroImagen, string sCodigoAdicional)
    {
        IframePDF.Visible = false;
        imgImagenes.Visible = false;

        string sPV_Error, sNombreArchivoPDF;
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).VerDocumentos(sCodigoOpcion, sCodigoSubopcion, sCodigoGrupo, sCodigoDocumento, sCodigoSocio,
                                                                                  sNumeroOperacion, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, sNumeroImagen,sCodigoAdicional,
                                                                                  out sPV_Error, out sError);
            {
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("No se ha ingresado ningun registro para la opción seleccionada.");
                            return;
                        }

                        string[] nombresArchivo = ds.Tables[0].Rows[0]["NOMBRE_ARCHIVO"].ToString().Split(new string[] { "||" }, StringSplitOptions.None);
                        string nombreArchivo = "";
                        string idArchivo = "";
                        byte[] archivo = null;
                        
                        if(nombresArchivo.Length >= 2)
                        {
                            nombreArchivo = nombresArchivo[0];
                            idArchivo = nombresArchivo[1];

                            try
                            {
                                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                                if (respDoc.codigo == -1)
                                {
                                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                                    return;
                                }

                                archivo = respDoc.resultado;
                            }
                            catch(Exception ex)
                            {
                                OKMessageBox1.ShowMessage(ex.ToString(), "Exception - API Documentologia");
                                return;
                            }
                        }
                        else
                        {
                            nombreArchivo = ds.Tables[0].Rows[0]["NOMBRE_ARCHIVO"].ToString();
                            archivo = ((byte[])(ds.Tables[0].Rows[0].ItemArray[6]));
                        }

                        lblFechaCarga.Text = ds.Tables[0].Rows[0]["FECHA_CARGA"].ToString();
                        lblNombreDocumento.Text = nombreArchivo;
                        lblFechaVigencia.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VIGENCIA"].ToString()).ToString("dd/MM/yyyy");

                        try
                        {
                            sNombreArchivoPDF = lblNombreDocumento.Text.Substring(0, lblNombreDocumento.Text.Length - 4);
                        }
                        catch (Exception ex)//****Cuando existe un error le toma el nombre de la descripcion que se encuentra en la base de datos.
                        {
                            sNombreArchivoPDF = lblDescripGrupo.Text + "_" + lblDescripDocu.Text;
                        }

                        if (ds.Tables[0].Rows[0]["TIPO_ARCHIVO"].ToString() == "D")//**********Cuando el tipo de Documento es D se carga un PDF
                        {
                            string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                   sNombreDirectorio = "DescargaArchivos", //****nombre de la carpeta en donde se va guardar los archivos.
                                   sNombreArchivo = sNombreArchivoPDF + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                            string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                            Directory.CreateDirectory(rutaPrin);

                            byte[] bits = archivo;
                            string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";
                            if (Directory.Exists(sFile))
                            {
                                Directory.Delete(sFile, true);
                            }

                            File.Delete(sFile);//***Eliminamos el Archivo 

                            FileStream fs = new FileStream(sFile, FileMode.Create);

                            fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                            fs.Close();
                            
                            IframePDF.Visible = true;

                            IframePDF.Attributes["src"] = "VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
                        }
                        else
                        {
                            imgImagenes.Visible = true;

                            Byte[] bytes = archivo;
                            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                            imgImagenes.ImageUrl = "data:image/png;base64," + base64String;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VER DOCUMENTOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VER DOCUMENTOS");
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
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VER DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VER DOCUMENTOS");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DOCUMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaDocumentos(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                 string sCodigoSocio, string sNumeroOperacion, string sCodigoAdicional, out DataSet dsOut, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        dsOut = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ListaDocumentos(sCodigoOpcion, sCodigoSubOpcion, sCodigoGrupo, sCodigoDocumento, sCodigoSocio,
                                                                                  sNumeroOperacion,sCodigoAdicional, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsOut = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTADO IMAGENES DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO IMAGENES DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA IMAGENES DOCUMENTOS ";
            sMensajeError = "" + ex;
        }
    }

    private void ListaDocumentosOpciones(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                 string sCodigoSocio, out DataSet dsOut, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        dsOut = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ListaDocumentosOpciones(sCodigoOpcion, sCodigoSubOpcion, sCodigoGrupo, sCodigoDocumento, sCodigoSocio,
                                                                                                          ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsOut = ds;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTADO IMAGENES DOCUMENTOS OPCIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO IMAGENES DOCUMENTOS OPCIONES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA IMAGENES DOCUMENTOS OPCIONES";
            sMensajeError = "" + ex;
        }
    }

    private void CopiarDocumentos(string sCodigoOpcionOrigen, string sCodigoSubOpcionOrigen, string sCodigoGrupoOrigen,
                                  string sCodigoDocumentoOrigen, string sNumeroOperacionOrigen, string sCodigoOpcionDestino,
                                  string sCodigoSubOpcionDestino, string sCodigoGrupoDestino, string sCodigoSocio, string sNumeroOperacionDestino,
                                  string sNumeroImagen, string sCodigoDocumentoDestino, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            if ((new clsDocumentologia((objGeneral)Session["servidor"])).CopiarDocumentacion(sCodigoOpcionOrigen, sCodigoSubOpcionOrigen, sCodigoGrupoOrigen,
                                                                                             sCodigoDocumentoOrigen, sNumeroOperacionOrigen, sCodigoOpcionDestino,
                                                                                             sCodigoSubOpcionDestino, sCodigoGrupoDestino, sCodigoSocio, sNumeroOperacionDestino,
                                                                                             ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                             sNumeroImagen, sCodigoDocumentoDestino, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    sMensaje = "Documento guardado con exito...";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : COPIAR DOCUMENTOS";
                    sMensajeError = sPV_Error;

                }
            }
            else
            {
                sEtiqueta = "ERROR : COPIAR DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : COPIAR DOCUMENTOS";
            sMensajeError = "" + ex;
        }
    }

    public System.Drawing.Image CambiarTamanoImagen(System.Drawing.Image pImagen, int pAncho, int pAlto)
    {
        //creamos un bitmap con el nuevo tamaño
        Bitmap vBitmap = new Bitmap(pAncho, pAlto);
        //creamos un graphics tomando como base el nuevo Bitmap
        using (Graphics vGraphics = Graphics.FromImage((System.Drawing.Image)vBitmap))
        {
            //especificamos el tipo de transformación, se escoge esta para no perder calidad.
            vGraphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            //Se dibuja la nueva imagen
            vGraphics.DrawImage(pImagen, 0, 0, pAncho, pAlto);
        }
        //retornamos la nueva imagen
        return (System.Drawing.Image)vBitmap;
    }

    void RecuperarDocumento()//**********Codigo para recuperar un documento desdela base  de datos y descargar.
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet dt = (new clsInformacion(objGen)).CargarDatosSql("select DOCUMENTO from IMAGENES.DOCUMENTOS", out sError);
            if (sError.Length == 0)
            {

                byte[] bits = ((byte[])(dt.Tables[0].Rows[0].ItemArray[0]));
                string sFile = @"C:\REPORTE\Prueba.pdf";
                FileStream fs = new FileStream(sFile, FileMode.Create);

                fs.Write(bits, 0, Convert.ToInt32(bits.Length));
                fs.Close();
                System.Diagnostics.Process obj = new System.Diagnostics.Process();
                obj.StartInfo.FileName = sFile;
                obj.Start();

                string path = sFile;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                    Response.TransmitFile(path);
                }
            }
            else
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
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR ARCHIVO");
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
        string sPV_Error, sNombreArchivo, sNumeroImagenOut, sMensajeError, sEtiqueta;
        DataSet ds = null;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        lblNumeroRegDocuIni.Text = "0";

        try
        {
            if (FileUpload1.HasFile)
            {               
                using (BinaryReader reader1 = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    string nombreArchivo = Path.GetFileName(FileUpload1.PostedFile.FileName);

                    if (nombreArchivo.Length > 150)
                    {
                        OKMessageBox1.ShowMessage("El nombre del archivo no debe superar los 150 caracteres.", "Validación");
                        return;
                    }
                    byte[] sDocumento = reader1.ReadBytes(FileUpload1.PostedFile.ContentLength);

                    var authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    var respuestaApi = clsApiDocumentologia.CargarArchivo(authToken, sDocumento, FileUpload1.PostedFile.FileName, FileUpload1.PostedFile.ContentType);

                    if(respuestaApi.codigo != 0)
                    {
                        OKMessageBox1.ShowMessage(respuestaApi.mensaje, "API Documentologia");
                        return;
                    }

                    // Se agrega el id del archivo guardado en el api para poder recuperar posteriormente.
                    sNombreArchivo = FileUpload1.FileName + "||" + respuestaApi.resultado.idFile;

                    if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardarDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text,
                                                                         lblCodigoGrupo.Text, lblCodigoDocumento.Text, lblCodigoSocio.Text, lblNumeroOperacion.Text,
                                                                         Encoding.UTF8.GetBytes(sNombreArchivo), ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                         sNombreArchivo, "GRABAR", txtFechaVigencia.Text, txtObservacionesDocumento.Text,lblCodigoAlternoInicial.Text, "", out sNumeroImagenOut,
                                                                         out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length == 0)
                        {
                            lblMensajeError.ForeColor = System.Drawing.Color.DarkGreen;
                            lblMensajeError.Text = "Documento Guardado Exitosamente...";
                            VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text,
                                          lblCodigoSocio.Text, lblNumeroOperacion.Text, sNumeroImagenOut, lblCodigoAlternoInicial.Text);
                            

                            ListaDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text,
                                            lblCodigoSocio.Text, lblNumeroOperacion.Text, lblCodigoAlternoInicial.Text,out ds, out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length == 0)
                            {
                                grdImagenesDocu.DataSource = ds.Tables[0];
                                grdImagenesDocu.DataBind();
                            }
                            else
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

                            ConsultaDocumentosGRD(lblCodigoSocio.Text, lblNumeroOperacion.Text, lblCodigoAlternoInicial.Text, lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupoDoc.Text, out sMensajeError, out sEtiqueta);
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

                            ModalPopupExtender5.Show();                            
                        }
                        else
                        {
                            lblMensajeError.ForeColor = System.Drawing.Color.DarkRed;
                          //  lblMensajeError.Text = "MENSAJE BD : GUARDAR DOCUMENTOS<br>" + sPV_Error;
                            ModalPopupExtender5.Show();
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DOCUMENTOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeError.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : GUARDAR DOCUMENTOS " + sPV_Error;

                                return;
                            }
                            else
                            {

                                lblMensajeError.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                return;
                            }
                        }
                    }
                    else
                    {
                        lblMensajeError.ForeColor = System.Drawing.Color.DarkRed;
                        //lblMensajeError.Text = "ERROR : GUARDAR DOCUMENTOS<br>" + sError;
                        ModalPopupExtender5.Show();
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajeError.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GUARDAR DOCUMENTOS " + sError;

                            return;
                        }
                        else
                        {

                            lblMensajeError.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }
                    }
                }
            }
            else
            {
                lblMensajeError.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeError.Text = "Tiene que Seleccionar un Documento...";
                ModalPopupExtender5.Show();
            }
        }
        catch (Exception ex)
        {
            lblMensajeError.ForeColor = System.Drawing.Color.DarkRed;
            //lblMensajeError.Text = "Exception : GUARDAR<br>" + "" + ex;
            ModalPopupExtender5.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeError.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GUARDAR "+ex;

                return;
            }
            else
            {

                lblMensajeError.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void grdDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        lblCodigoOpcion.Text = null;
        lblCodigoSubOpcion.Text = null;
        lblCodigoOpcionDes.Text = null;
        lblCodigoSubOpDes.Text = null;
        lblCodigoGrupoDes.Text = null;
        lblCodigoDocumentoDes.Text = null;
        lblCodigoAlterno.Text = null;

        if (e.CommandName == "Carga_Documento")
        {
            string sDias = "";
            try
            {
                grdDocumentos.Rows[int.Parse(lblNumeroRegDocuIni.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegDocuIni.Text = rowNum.ToString();

                lblCodigoOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodOpcionGRDDOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOC")).Text;
                lblCodigoGrupo.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodGrupoGRDDOC")).Text;
                lblCodigoDocumento.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOC")).Text;
                sDias = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDiasValidezGRDDOC")).Text;

                lblNumeroOperacion.Text = lblNumeroOperacionAUX.Text;

                DateTime sFechaVencimiento;
                int NumDiasPlazo1 = int.Parse(sDias);
                string sFechaReg1 = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy")).ToString("dd/MM/yyyy");
                sFechaVencimiento = Convert.ToDateTime(sFechaReg1).AddDays(+NumDiasPlazo1);

                txtFechaVigencia.Text = Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy");

                ModalPopupExtender5.Show();
                
                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.LightCyan;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DOCUMENTOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "Ver_Documento")
        {
            string sMensajeError, sEtiqueta;
            DataSet ds = null;
            try
            {
                grdDocumentos.Rows[int.Parse(lblNumeroRegDocuIni.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegDocuIni.Text = rowNum.ToString();

                lblNumeroOperacion.Text = lblNumeroOperacionAUX.Text;

                lblCodigoOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodOpcionGRDDOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOC")).Text;
                lblCodigoGrupo.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodGrupoGRDDOC")).Text;
                lblCodigoDocumento.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOC")).Text;
                lblDescripGrupo.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDescripcionGRDDOC")).Text;
                lblDescripDocu.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDescripcionDocumentoGRDDOC")).Text;
                lblCodigoAlterno.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoAdicionalGRDDOC")).Text;

                lblDescripGrupo.Text = lblDescripGrupo.Text.Replace(" ", "_");
                lblDescripDocu.Text = lblDescripDocu.Text.Replace(" ", "_");

                ListaDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text, lblCodigoSocio.Text, lblNumeroOperacion.Text, lblCodigoAlterno.Text,out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdImagenesDocu.DataSource = ds.Tables[0];
                    grdImagenesDocu.DataBind();

                    TabContainer2.ActiveTabIndex = 0;

                    IframePDF.Visible = true;
                    imgImagenes.Visible = true;

                    /******VISUALIZAMOS EL PRIMER DOCUMENTO*******/
                    if (grdImagenesDocu.Rows.Count != 0)
                    {
                        lblCodigoOpcion.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblCodOpcionGRDDOCIMG")).Text;
                        lblCodigoSubOpcion.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblCodSubOpcionGRDDOCIMG")).Text;
                        lblCodigoGrupo.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblCodGrupoGRDDOCIMG")).Text;
                        lblCodigoDocumento.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblCodDocumentoGRDDOCIMG")).Text;
                        lblNumeroImagen.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblNumeroImagenGRDDOCIMG")).Text;
                        lblNumeroOperacion.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblNumeroOperacionGRDDOCIMG")).Text;
                        lblTipoArchivo.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblTipoArchivoGRDDOCIMG")).Text;
                        lblCodigoAlterno.Text = ((Label)grdImagenesDocu.Rows[0].FindControl("lblCodigoAdicionalGRDDOCIMG")).Text;

                        VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text, lblCodigoSocio.Text, lblNumeroOperacion.Text, lblNumeroImagen.Text,lblCodigoAlterno.Text);

                        grdImagenesDocu.Rows[0].BackColor = System.Drawing.Color.Yellow;
                    }
                    else
                    {
                        IframePDF.Visible = false;
                        imgImagenes.Visible = false;
                    }
                }
                else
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

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.LightCyan;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DOCUMENTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdDocumentos.Rows[int.Parse(lblNumeroRegDocuIni.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.GreenYellow;

                lblNumeroRegDocuIni.Text = rowNum.ToString();

                lblNumeroOperacion.Text = lblNumeroOperacionAUX.Text;

                lblCodigoOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodOpcionGRDDOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOC")).Text;
                lblCodigoOpcionDes.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodOpcionGRDDOC")).Text;
                lblCodigoSubOpDes.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOC")).Text;
                lblCodigoGrupoDes.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodGrupoGRDDOC")).Text;
                lblCodigoDocumentoDes.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOC")).Text;

                TabContainer2.ActiveTabIndex = 1;

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.LightCyan;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DOCUMENTOS");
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

    protected void btnSaliIngreImagen_Click(object sender, EventArgs e)
    {
        lblMensajeError.Text = null;
        txtObservacionesDocumento.Text = null;
    }

    protected void btnBusDocuSocios_Click(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            IframePDF.Visible = false;
            imgImagenes.Visible = false;

            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentosSocios(lblCodigoSocio.Text, ddlProcesoCodOpcion.SelectedValue,
                                                                                  ddlSubProCodigoSubOpcion.SelectedValue, ddlGrupo.SelectedValue, ddlDocumento.SelectedValue,
                                                                                  out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDocumentosSocio.DataSource = ds.Tables[0];
                    grdDocumentosSocio.DataBind();

                    grdDocumentosSocioIMG.DataSource = null;
                    grdDocumentosSocioIMG.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DOCUMENTOS SOCIOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DOCUMENTOS SOCIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DOCUMENTOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DOCUMENTOS SOCIOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DOCUMENTOS SOCIOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DOCUMENTOS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDocumentosSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Ver_Documento")
        {
            string sMensajeError, sEtiqueta;
            DataSet ds = null;

            try
            {
                for (int i = 0; i < grdDocumentosSocio.Rows.Count; i++)
                    grdDocumentosSocio.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoOpcion.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblCodProcesoGRDDOCSOCIO")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblCodigoSubprocesoGRDDOCSOCIO")).Text;
                lblCodigoGrupo.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblCodigoGrupoGRDDOCSOCIO")).Text;
                lblCodigoDocumento.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOCSOCIO")).Text;
                lblDescripGrupo.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblGrupoGRDDOCSOCIO")).Text;
                lblDescripDocu.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblDocumentoGRDDOCSOCIO")).Text;

                lblDescripGrupo.Text = lblDescripGrupo.Text.Replace(" ", "_");
                lblDescripDocu.Text = lblDescripDocu.Text.Replace(" ", "_");

                ListaDocumentosOpciones(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text,
                                lblCodigoSocio.Text, out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdDocumentosSocioIMG.DataSource = ds.Tables[0];
                    grdDocumentosSocioIMG.DataBind();

                    IframePDF.Visible = true;
                    imgImagenes.Visible = true;

                    if (grdDocumentosSocioIMG.Rows.Count != 0)/*****PARA VISUALIZAR LA PRIMERA IMAGEN DE LA GRILLS*******/
                    {
                        lblCodigoOpcion.Text = ((Label)grdDocumentosSocioIMG.Rows[0].FindControl("lblCodOpcionGRDDOCIMGSOC")).Text;
                        lblCodigoSubOpcion.Text = ((Label)grdDocumentosSocioIMG.Rows[0].FindControl("lblCodSubOpcionGRDDOCIMGSOC")).Text;
                        lblCodigoGrupo.Text = ((Label)grdDocumentosSocioIMG.Rows[0].FindControl("lblCodGrupoGRDDOCIMGSOC")).Text;
                        lblCodigoDocumento.Text = ((Label)grdDocumentosSocioIMG.Rows[0].FindControl("lblCodDocumentoGRDDOCIMGSOC")).Text;
                        lblNumeroOperacion.Text = ((Label)grdDocumentosSocioIMG.Rows[0].FindControl("lblNumeroOperacionGRDDOCIMGSOC")).Text;
                        lblNumeroImagen.Text = ((Label)grdDocumentosSocioIMG.Rows[0].FindControl("lblNumeroImagenGRDDOCIMGSOC")).Text;

                        VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text,
                              lblCodigoSocio.Text, lblNumeroOperacion.Text, lblNumeroImagen.Text,lblCodigoAlterno.Text);

                        grdDocumentosSocioIMG.Rows[0].BackColor = System.Drawing.Color.LightCyan;
                    }
                    else
                    {
                        IframePDF.Visible = true;
                        imgImagenes.Visible = true;
                    }
                }
                else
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

                TabContainer2.ActiveTabIndex = 2;

                grdDocumentosSocio.Rows[rowNum].BackColor = System.Drawing.Color.LightCyan;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTO SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DOCUMENTO SOCIO");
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

    protected void ddlProcesoCodOpcion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ddlSubProCodigoSubOpcion.Enabled = true;
        ddlGrupo.Enabled = true;
        ddlDocumento.Enabled = true;

        IframePDF.Visible = false;
        imgImagenes.Visible = false;

        grdDocumentosSocio.DataSource = null;
        grdDocumentosSocio.DataBind();

        grdDocumentosSocioIMG.DataSource = null;
        grdDocumentosSocioIMG.DataBind();

        if (ddlProcesoCodOpcion.SelectedValue == "TODOS")
        {
            ddlSubProCodigoSubOpcion.Enabled = false;
            ddlGrupo.Enabled = false;
            ddlDocumento.Enabled = false;
            return;
        }

        ConsultaSubProcesos(ddlProcesoCodOpcion.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void ddlSubProCodigoSubOpcion_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlGrupo.Enabled = true;
        ddlDocumento.Enabled = true;

        IframePDF.Visible = false;
        imgImagenes.Visible = false;

        grdDocumentosSocio.DataSource = null;
        grdDocumentosSocio.DataBind();

        grdDocumentosSocioIMG.DataSource = null;
        grdDocumentosSocioIMG.DataBind();

        if (ddlSubProCodigoSubOpcion.SelectedValue == "TODOS")
        {
            ddlGrupo.Enabled = false;
            ddlDocumento.Enabled = false;
            return;
        }
    }

    protected void ddlGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        IframePDF.Visible = false;
        imgImagenes.Visible = false;

        grdDocumentosSocio.DataSource = null;
        grdDocumentosSocio.DataBind();

        grdDocumentosSocioIMG.DataSource = null;
        grdDocumentosSocioIMG.DataBind();

        ddlDocumento.Enabled = true;
        if (ddlGrupo.SelectedValue == "999")
            ddlDocumento.Enabled = false;
    }

    protected void grdImagenesDocu_RowComand(object sender, GridViewCommandEventArgs e)
    {
        lblCodigoOpcion.Text = null;
        lblCodigoSubOpcion.Text = null;
        lblCodigoOpcionDes.Text = null;
        lblCodigoSubOpDes.Text = null;
        lblCodigoGrupoDes.Text = null;
        lblCodigoDocumentoDes.Text = null;
        lblCodigoAlterno.Text = null;

        if (e.CommandName == "Ver_Documento")
        {
            try
            {
                for (int i = 0; i < grdImagenesDocu.Rows.Count; i++)
                    grdImagenesDocu.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdImagenesDocu.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoOpcion.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodOpcionGRDDOCIMG")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOCIMG")).Text;
                lblCodigoGrupo.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodGrupoGRDDOCIMG")).Text;
                lblCodigoDocumento.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodDocumentoGRDDOCIMG")).Text;
                lblNumeroImagen.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblNumeroImagenGRDDOCIMG")).Text;
                lblNumeroOperacion.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblNumeroOperacionGRDDOCIMG")).Text;
                lblCodigoAlterno.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodigoAdicionalGRDDOCIMG")).Text;

                VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text, lblCodigoSocio.Text, lblNumeroOperacion.Text, lblNumeroImagen.Text, lblCodigoAlterno.Text);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER  DOCUMENTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                string sPV_Error, sNumeroImagenOUT, sMensajeError, sEtiqueta;
                DataSet ds = null;

                byte[] sDocumento = null;
                for (int i = 0; i < grdDocumentos.Rows.Count; i++)
                    grdDocumentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumeroOperacion.Text = lblNumeroOperacionAUX.Text;

                lblCodigoOpcion.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodOpcionGRDDOCIMG")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOCIMG")).Text;
                lblCodigoGrupo.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodGrupoGRDDOCIMG")).Text;
                lblCodigoDocumento.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodDocumentoGRDDOCIMG")).Text;
                lblNumeroImagen.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblNumeroImagenGRDDOCIMG")).Text;
                lblCodigoAlterno.Text = ((Label)grdImagenesDocu.Rows[rowNum].FindControl("lblCodigoAdicionalGRDDOCIMG")).Text;

                if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardarDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text,
                                                                         lblCodigoGrupo.Text, lblCodigoDocumento.Text, lblCodigoSocio.Text, lblNumeroOperacion.Text,
                                                                         sDocumento, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                         "sNombreArchivo", "ELIMINAR", "01/01/1900", txtObservacionesDocumento.Text,lblCodigoAlternoInicial.Text, lblNumeroImagen.Text,
                                                                         out sNumeroImagenOUT, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        IframePDF.Visible = false;
                        imgImagenes.Visible = false;

                        ListaDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text,
                                        lblCodigoSocio.Text, lblNumeroOperacion.Text, lblCodigoAlterno.Text,out ds, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            grdImagenesDocu.DataSource = ds.Tables[0];
                            grdImagenesDocu.DataBind();
                        }
                        else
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

                        ConsultaDocumentosGRD(lblCodigoSocio.Text, lblNumeroOperacion.Text, lblCodigoAlterno.Text, lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupoDoc.Text, out sMensajeError, out sEtiqueta);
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

                        OKMessageBox1.ShowMessage("El Documento se Elimino exitosamente...");
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR DOCUMENTOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR DOCUMENTOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR DOCUMENTOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR DOCUMENTOS");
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

    protected void grdDocumentosSocioIMG_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Ver_Documento")
        {
            DataSet ds = null;
            try
            {
                for (int i = 0; i < grdDocumentosSocioIMG.Rows.Count; i++)
                    grdDocumentosSocioIMG.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoOpcion.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodOpcionGRDDOCIMGSOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOCIMGSOC")).Text;
                lblCodigoGrupo.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodGrupoGRDDOCIMGSOC")).Text;
                lblCodigoDocumento.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodDocumentoGRDDOCIMGSOC")).Text;
                lblNumeroOperacion.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblNumeroOperacionGRDDOCIMGSOC")).Text;
                lblNumeroImagen.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblNumeroImagenGRDDOCIMGSOC")).Text;
                lblTipoArchivo.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblTipoArchivoGRDDOCIMGSOC")).Text;

                VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, lblCodigoGrupo.Text, lblCodigoDocumento.Text,
                              lblCodigoSocio.Text, lblNumeroOperacion.Text, lblNumeroImagen.Text, ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodigoAdicionalGRDDOCIMGSOC")).Text);

                grdDocumentosSocioIMG.Rows[rowNum].BackColor = System.Drawing.Color.LightCyan;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTO SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DOCUMENTO SOCIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "copiar")
        {
            try
            {
                string sMensaje, sMensajeError, sEtiqueta;

                for (int i = 0; i < grdDocumentosSocioIMG.Rows.Count; i++)
                    grdDocumentosSocioIMG.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDocumentosSocioIMG.Rows[rowNum].BackColor = System.Drawing.Color.LightCyan;

                lblCodigoOpcion.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodOpcionGRDDOCIMGSOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOCIMGSOC")).Text;
                lblCodigoGrupo.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodGrupoGRDDOCIMGSOC")).Text;
                lblCodigoDocumento.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodDocumentoGRDDOCIMGSOC")).Text;

                lblCodigoOpcionOri.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodOpcionGRDDOCIMGSOC")).Text;
                lblCodigoSubOpOri.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOCIMGSOC")).Text;
                lblCodigoGrupoOri.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodGrupoGRDDOCIMGSOC")).Text;
                lblCodigoDocOri.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblCodDocumentoGRDDOCIMGSOC")).Text;
                lblNumeroOperaOri.Text = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblNumeroOperacionGRDDOCIMGSOC")).Text;
                string sNumeroImagen = ((Label)grdDocumentosSocioIMG.Rows[rowNum].FindControl("lblNumeroImagenGRDDOCIMGSOC")).Text;

                if (lblCodigoOpcionDes.Text.Length != 0 && lblCodigoSubOpDes.Text.Length != 0 && lblCodigoGrupoDes.Text.Length != 0 && lblCodigoDocumentoDes.Text.Length != 0)
                {
                    CopiarDocumentos(lblCodigoOpcionOri.Text, lblCodigoSubOpOri.Text, lblCodigoGrupoOri.Text, lblCodigoDocOri.Text, lblNumeroOperaOri.Text,
                                     lblCodigoOpcionDes.Text, lblCodigoSubOpDes.Text, lblCodigoGrupoDes.Text, lblCodigoSocio.Text, lblNumeroOperacion.Text,
                                     sNumeroImagen, lblCodigoDocumentoDes.Text, out sMensaje, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                        OKMessageBox1.ShowMessage(sMensaje);
                    else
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
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar el Documento Destino...");
                }
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCCIONAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCCIONAR DOCUMENTOS");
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

    protected void imgBtnFullScreem_Click(object sender, ImageClickEventArgs e)
    {
        imgBtnFullScreem.Visible = false;
        ImgBtnExitFullScreem.Visible = true;

        TabPrincipal.Visible = false;

        //CambiarTamanoImagen(imgImagenes,);

        if (lblTipoArchivo.Text == "D")
        {
            if (IframePDF.Visible == true)
            {
                IframePDF.Attributes.Add("style", "width:100%;height:480px;");
                div_IMG_PDF.Attributes.Add("style", "width:100%");
            }
            else
                OKMessageBox1.ShowMessage("No existe ningun documento para la visualización Completa...");
        }
        else
        {
            if (imgImagenes.Visible == true)
            {
                imgImagenes.Attributes.Add("style", "width:100%;height:480px;");
                div_IMG_PDF.Attributes.Add("style", "width:100%");
            }
            else
                OKMessageBox1.ShowMessage("No existe ningun documento para la visualización Completa...");
        }
    }

    protected void ImgBtnExitFullScreem_Click(object sender, ImageClickEventArgs e)
    {
        imgBtnFullScreem.Visible = true;
        ImgBtnExitFullScreem.Visible = false;

        TabPrincipal.Visible = true;

        if (lblTipoArchivo.Text == "D")
        {
            IframePDF.Attributes.Add("style", "width:100%;height:520px;");
            div_IMG_PDF.Attributes.Add("style", "width:50%");
        }
        else
        {
            imgImagenes.Attributes.Add("style", "width:100%;height:520px;");
            div_IMG_PDF.Attributes.Add("style", "width:50%");
        }
    }

    protected void ddlDocumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        IframePDF.Visible = false;
        imgImagenes.Visible = false;

        grdDocumentosSocio.DataSource = null;
        grdDocumentosSocio.DataBind();

        grdDocumentosSocioIMG.DataSource = null;
        grdDocumentosSocioIMG.DataBind();
    }

    protected void ddlBusGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroRegDocuIni.Text = "0";

        FiltroDocumentos(lblCodigoSocio.Text, lblNumeroOperacionAUX.Text, lblCodigoOpcionAUX.Text, lblCodigoSubOpcionAUX.Text, ddlBusGrupo.SelectedValue, ddlConSinDocumentos.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void ddlConSinDocumentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroRegDocuIni.Text = "0";

        FiltroDocumentos(lblCodigoSocio.Text, lblNumeroOperacionAUX.Text, lblCodigoOpcionAUX.Text, lblCodigoSubOpcionAUX.Text, ddlBusGrupo.SelectedValue, ddlConSinDocumentos.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void grdDocumentos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (lblActivaInactiva.Text == "A")
                {
                    e.Row.Cells[11].Visible = true;
                    e.Row.Cells[12].Visible = true;
                }
                else
                {
                    e.Row.Cells[12].Visible = false;
                    e.Row.Cells[13].Visible = false;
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR PARAMETRIZACIÓN DOCUMENTOLOGIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR PARAMETRIZACIÓN DOCUMENTOLOGIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdImagenesDocu_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (lblActivaInactiva.Text == "A")
                    e.Row.Cells[16].Visible = true;
                else
                    e.Row.Cells[16].Visible = false;

                if (lblEliminaSN.Text.Length != 0)
                {
                    if (lblEliminaSN.Text == "S")
                        e.Row.Cells[16].Visible = true;
                    else
                        e.Row.Cells[16].Visible = false;
                }

                #region FLUJO TARJETAS
                DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario from sifv_usuarios_sistema us where codigo_usuario = " + ((Label)e.Row.FindControl("lblCodigoUsuarioGRDDOCIMG")).Text, out sError);
                if (sError.Length == 0)
                {
                    ((Label)e.Row.FindControl("lblNombreUsuarioGRDDOCIMG")).Text = ds.Tables[0].Rows[0]["nombre_usuario"].ToString();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRE USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRE USUARIO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                #endregion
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  PARAMETRIZACIÓN DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  PARAMETRIZACIÓN DOCUMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void grdDocumentosSocioIMG_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (lblActivaInactiva.Text == "A")
                    e.Row.Cells[13].Visible = true;
                else
                    e.Row.Cells[13].Visible = false;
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

     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  PARAMETRIZACIÓN DOCUMENTOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  PARAMETRIZACIÓN DOCUMENTOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void PdfMaximoGuarado(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds =  (new clsDocumentologia((objGeneral)Session["servidor"])).getObtieneMaximoDocumentoModeloTC("3", "5", lblNumeroOperacion.Text, out sPV_Error, out sError);
            
            if (sError.Length == 0 && ds.Tables[0].Rows.Count>0)
            {
                VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text, "3", "5", lblCodigoSocio.Text, lblNumeroOperacion.Text, ds.Tables[0].Rows[0]["MAX(NUMERO_IMAGEN)"].ToString(), lblCodigoAlternoInicial.Text);
            }
            else
            {
                sEtiqueta = "MENSAJE : NO EXISTE REGISTROS PARA ESTA SOLICITUD: "+ lblNumeroOperacion.Text;
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : PDF GENERADO";
            sMensajeError = "" + ex;
        }
    }
}
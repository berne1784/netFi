using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDeDatosDocumentologia;
using System.IO;
using CapaDeValidacion;

public partial class Documentologia_IngresoDocumentos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "IngresoDocumentos";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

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

            IframePDF.Visible = false;
            imgImagenes.Visible = false;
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

                ddlProcesoCodigoOpDocu.DataValueField = "CODIGO_OPCION";
                ddlProcesoCodigoOpDocu.DataTextField = "DESCRIPCION_OPCION";

                ddlProcesoCodigoOpDocu.DataSource = ds.Tables[0];
                ddlProcesoCodigoOpDocu.DataBind();

                ddlProcesoCodigoOpDocu_SelectedIndexChanged(null, null);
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

    private void VerDocumentos()
    {
        IframePDF.Visible = false;
        imgImagenes.Visible = false;

        string sPV_Error, sNombreArchivoPDF;
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).VerDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text,
                                                                                  lblCodigoGrupo.Text, lblCodigoDucumento.Text, txtCodigoSocio.Text,
                                                                                  txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, "sNumeroImagen","",out sPV_Error, out sError);
            {
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("No se ha ingresado ningun registro para la opción seleccionada. ");
                            return;
                        }

                        lblFechaCarga.Text = ds.Tables[0].Rows[0]["FECHA_CARGA"].ToString();
                        lblNombreDocumento.Text = ds.Tables[0].Rows[0]["NOMBRE_ARCHIVO"].ToString();
                        lblFechaVigencia.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_VIGENCIA"].ToString()).ToString("dd/MM/yyyy");

                        try
                        {
                            sNombreArchivoPDF = lblNombreDocumento.Text.Substring(0, lblNombreDocumento.Text.Length - 4);
                        }
                        catch (Exception ex)//****Cuando existe un error toma el nombre de la descripcion que se encuentra en la base de datos.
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
                            System.Diagnostics.Process obj = new System.Diagnostics.Process();
                            obj.StartInfo.FileName = sFile;
                            obj.Start();

                            IframePDF.Visible = true;

                            //IframePDF.Attributes["src"] = "VisualizarPDF.aspx?UNIDAD=" + sUnidad + "&NOMBRE_DIRECTORIO=" + sNombreDirectorio + "&NOMBRE_ARCHIVO=" + sNombreArchivo;
                            IframePDF.Attributes["src"] = "VisualizarPDF.aspx?UNIDAD=" + clsBase64Helper.TextoABase64(sUnidad) + "&NOMBRE_DIRECTORIO=" + clsBase64Helper.TextoABase64(sNombreDirectorio) + "&NOMBRE_ARCHIVO=" + clsBase64Helper.TextoABase64(sNombreArchivo);
                        }
                        else
                        {
                            imgImagenes.Visible = true;

                            imgImagenes.ImageUrl = "~/ImagenesSistema.ashx?sCodigoOpcion=" + lblCodigoOpcion.Text +
                                                                           "&sCodigoSubOpcion=" + lblCodigoSubOpcion.Text +
                                                                           "&sCodigoGrupo=" + lblCodigoGrupo.Text +
                                                                           "&sCodigoDocumento=" + lblCodigoDucumento.Text +
                                                                           "&sCodigoSocio=" + txtCodigoSocio.Text +
                                                                           "&sNumeroOperacion=" + txtCodigoSocio.Text +
                                                                           "&sCodigoEmpresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                           "&sCodigoUsuario=" + ((objUsario)Session["usuarios"]).SCodigoUser;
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

    private void ConsultaDocumentosIngreso(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentosIngreso(ddlProcesoCodigoOpDocu.SelectedValue,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDocumentos.DataSource = ds.Tables[0];
                    grdDocumentos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CONSULTA DOCUMENTOS INGRESO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CONSULTA DOCUMENTOS INGRESO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONSULTA DOCUMENTOS INGRESO";
            sMensajeError = "" + ex;
        }
    }

    protected void grdOpciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "../ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        try
        {
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            //DataSet ds = ((new clsInformacion(((objGeneral)Session["servidor"]))).CargarDatosSql("select mcli_apellido_pat ||' '|| mcli_apellido_mat ||' '|| " +
            //                                                                                     " mcli_nombres nombre_socio from socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    lblNombreSocio.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
            //}
            DataSet ds = ((new clsInformacion(((objGeneral)Session["servidor"]))).CargarDatosSql("select nombres_socio as nombre_socio from v_datos_socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                lblNombreSocio.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SOCIO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlProcesoCodOpcion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ddlSubProCodigoSubOpcion.Enabled = true;
        ddlGrupo.Enabled = true;
        ddlDocumento.Enabled = true;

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

        if (ddlSubProCodigoSubOpcion.SelectedValue == "TODOS")
        {
            ddlGrupo.Enabled = false;
            ddlDocumento.Enabled = false;
            return;
        }
    }

    protected void ddlGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDocumento.Enabled = true;
        if (ddlGrupo.SelectedValue == "999")
            ddlDocumento.Enabled = false;
    }

    protected void btnBusDocuSocios_Click(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            if (txtCodigoSocio.Text.Length == 0 || lblNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del Socio.");
                return;
            }
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentosSocios(txtCodigoSocio.Text, ddlProcesoCodOpcion.SelectedValue,
                                                                                  ddlSubProCodigoSubOpcion.SelectedValue, ddlGrupo.SelectedValue, ddlDocumento.SelectedValue,
                                                                                  out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDocumentosSocio.DataSource = ds.Tables[0];
                    grdDocumentosSocio.DataBind();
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DOCUMENTOS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            try
            {
                for (int i = 0; i < grdDocumentosSocio.Rows.Count; i++)
                    grdDocumentosSocio.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoOpcion.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblProcesoCodigoGRDDOCSOCIO")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblSubProcesoCodigoGRDDOCSOCIO")).Text;

                lblCodigoGrupo.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblCodigoGrupoGRDDOCSOCIO")).Text;
                lblCodigoDucumento.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOCSOCIO")).Text;
                lblDescripGrupo.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblGrupoGRDDOCSOCIO")).Text;
                lblDescripDocu.Text = ((Label)grdDocumentosSocio.Rows[rowNum].FindControl("lblDocumentoGRDDOCSOCIO")).Text;

                lblDescripGrupo.Text = lblDescripGrupo.Text.Replace(" ", "_");
                lblDescripDocu.Text = lblDescripDocu.Text.Replace(" ", "_");

                VerDocumentos();

                grdDocumentosSocio.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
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
    }

    protected void grdDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Carga_Documento")
        {
            string sDias = "";
            try
            {
                for (int i = 0; i < grdDocumentos.Rows.Count; i++)
                    grdDocumentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodOpcionGRDDOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOC")).Text;

                lblCodigoGrupo.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodGrupoGRDDOC")).Text;
                lblCodigoDucumento.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOC")).Text;
                sDias = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDiasValidezGRDDOC")).Text;

                DateTime sFechaVencimiento;
                int NumDiasPlazo1 = int.Parse(sDias);
                string sFechaReg1 = Convert.ToDateTime(System.DateTime.Now.ToString("dd/MM/yyyy")).ToString("dd/MM/yyyy");
                sFechaVencimiento = Convert.ToDateTime(sFechaReg1).AddDays(+NumDiasPlazo1);

                txtFechaVigencia.Text = Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy");

                ModalPopupExtender5.Show();

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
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
            try
            {
                for (int i = 0; i < grdDocumentos.Rows.Count; i++)
                    grdDocumentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodOpcionGRDDOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodSubOpcionGRDDOC")).Text;

                lblCodigoGrupo.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodGrupoGRDDOC")).Text;
                lblCodigoDucumento.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDOC")).Text;
                lblDescripGrupo.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDescripcionGRDDOC")).Text;
                lblDescripDocu.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDescripcionDocumentoGRDDOC")).Text;

                lblDescripGrupo.Text = lblDescripGrupo.Text.Replace(" ", "_");
                lblDescripDocu.Text = lblDescripDocu.Text.Replace(" ", "_");

                VerDocumentos();

                grdDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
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
    }

    protected void ddlProcesoCodigoOpDocu_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        ConsultaDocumentosIngreso(out sMensajeError, out sEtiqueta);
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sNombreArchivo, sNumeroImagenOUT;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            if (txtCodigoSocio.Text.Length == 0 || lblNombreSocio.Text.Length == 0)
            {
                lblMensajeError.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeError.Text = "No existe el código del Socio.";
                ModalPopupExtender5.Show();
                return;
            }

            if (FileUpload1.HasFile)
            {
                using (BinaryReader reader1 = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    byte[] sDocumento = reader1.ReadBytes(FileUpload1.PostedFile.ContentLength);

                    sNombreArchivo = FileUpload1.FileName;

                    if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardarDocumentos(lblCodigoOpcion.Text, lblCodigoSubOpcion.Text,
                                                                         lblCodigoGrupo.Text, lblCodigoDucumento.Text, txtCodigoSocio.Text, txtCodigoSocio.Text,
                                                                         sDocumento, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                         sNombreArchivo, "GRABAR", txtFechaVigencia.Text, txtObservacionesDocumento.Text, "","",out sNumeroImagenOUT,out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length == 0)
                        {
                            lblMensajeError.ForeColor = System.Drawing.Color.White;
                            lblMensajeError.Text = "Documento Guardado Exitosamente...";
                            VerDocumentos();
                            ModalPopupExtender5.Show();
                        }
                        else
                        {
                            lblMensajeError.ForeColor = System.Drawing.Color.DarkRed;
                            //lblMensajeError.Text = "MENSAJE BD : GUARDAR DOCUMENTOS<br>" + sPV_Error;
                            ModalPopupExtender5.Show();
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeError.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "MENSAJE_BD : GUARDAR DOCUMENTOS " + sPV_Error;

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
                       // lblMensajeError.Text = "ERROR : GUARDAR DOCUMENTOS<br>" + sError;
                        ModalPopupExtender5.Show();
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajeError.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GUARDAR DOCUMENTOS" + sError;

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
           // lblMensajeError.Text = "Exception : GUARDAR<br>" + "" + ex;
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

    protected void btnSaliIngreImagen_Click(object sender, EventArgs e)
    {
        lblMensajeError.Text = null;
        txtObservacionesDocumento.Text = null;
    }
}
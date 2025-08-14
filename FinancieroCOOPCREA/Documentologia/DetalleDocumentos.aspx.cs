using CapaDatosObjetos;
using CapaDeDatosDocumentologia;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Documentologia_DetalleDocumentos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "DOCU_X_OPCION";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSIMessageBox_Click);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            DocDocumentologia(out sMensajeError, out sEtiqueta);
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
    }

    private void DocDocumentologia(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ListaDocDocumentologia(((objUsario)Session["usuarios"]).SCodigoEmp,out sError);
            if (sError.Length == 0)
            {
                grdListaDocOPSIS.DataSource = ds.Tables[0];
                grdListaDocOPSIS.DataBind();

                //**********************

                ddlCodigoGrupo.DataValueField = "CODIGO_GRUPO";
                ddlCodigoGrupo.DataTextField = "DESCRIPCION";

                ddlCodigoGrupo.DataSource = ds.Tables[1];
                ddlCodigoGrupo.DataBind();

                //******************

                ddlCodigoDocumento.DataValueField = "CODIGO_DOCUMENTO";
                ddlCodigoDocumento.DataTextField = "DESCRIPCION";

                ddlCodigoDocumento.DataSource = ds.Tables[2];
                ddlCodigoDocumento.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DOCUMENTOS DOCUMENTOLOGIA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception :  DOCUMENTOS DOCUMENTOLOGIA";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    private void BusquedaDetalleDoc(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).BuscaDetalleDocumentos(((objUsario)Session["usuarios"]).SCodigoEmp, txtFiltro.Text, out sError);
            if (sError.Length == 0)
            {
                grdDetalleDocumentos.DataSource = ds.Tables[0];
                grdDetalleDocumentos.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA DETALLE DOC.";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA DETALLE DOC.";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    private void GuardarDetalleDoc(string sAccion, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        string sPv_Error;
        sEtiqueta = "";
        sMensajeError = "";
        sMensaje = "";
        try
        {
            if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardaDetalleDocumentos(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                         ((objUsario)Session["usuarios"]).SCodigoUser,lblCodigoOpcion.Text,
                                                                         lblCodigoSubOpcion.Text,ddlCodigoGrupo.SelectedValue,ddlCodigoDocumento.SelectedValue,
                                                                         txtOrden.Text,sAccion,out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    if (sAccion == "GRABAR")
                        sMensaje = "Los datos se guardaron exitosamente.";
                    else
                        sMensaje = "Los datos se eliminaron exitosamente.";

                    BusquedaDetalleDoc(out sMensajeError, out sEtiqueta);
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

                    Nuevo();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : " + sAccion + " TIPO GRUPOS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " TIPO GRUPOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : " + sAccion + " TIPO GRUPOS";
            sMensajeError = "" + ex;
        }
    }

    void Nuevo()
    {
        lblCodigoOpcion.Text = null;
        lblCodigoSubOpcion.Text = null;
        ddlCodigoGrupo.SelectedIndex = 0;
        ddlCodigoDocumento.SelectedIndex = 0;
        txtOrden.Text = null;
    }

    protected void btnSIMessageBox_Click(object sender, EventArgs e)
    {
        string sMensaje, sMensajeError, sEtiqueta;

        GuardarDetalleDoc("ELIMINAR", out sMensaje, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage(sMensaje);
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
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("DetalleDocumentos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensaje, sMensajeError, sEtiqueta;

        if (lblCodigoOpcion.Text.Length == 0 || lblCodigoSubOpcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado el Código y Subcódigo de la Opción.");
            return;
        }

        if (ddlCodigoGrupo.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del Grupo");
            return;
        }

        if (ddlCodigoDocumento.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del Documento.");
            return;
        }

        if (txtOrden.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Orden del Documento.");
            return;
        }

        GuardarDetalleDoc("GRABAR", out sMensaje, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage(sMensaje);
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
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro del Eliminar del Detalle del Documento?");
    }

    protected void grdDetalleDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDetalleDocumentos.Rows.Count; i++)
                    grdDetalleDocumentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDetalleDocumentos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoOpcion.Text = ((Label)grdDetalleDocumentos.Rows[rowNum].FindControl("lblCodigoOpcionGRDDETDOC")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdDetalleDocumentos.Rows[rowNum].FindControl("lblCodigoSubOpcionGRDDETDOC")).Text;
                ddlCodigoGrupo.SelectedValue = ((Label)grdDetalleDocumentos.Rows[rowNum].FindControl("lblCodigoGrupoGRDDETDOC")).Text;
                ddlCodigoDocumento.SelectedValue = ((Label)grdDetalleDocumentos.Rows[rowNum].FindControl("lblCodigoDocumentoGRDDETDOC")).Text;
                txtOrden.Text = ((Label)grdDetalleDocumentos.Rows[rowNum].FindControl("lblOrdenGRDDETDOC")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OPCIONES DEL SISTEMA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OPCIONES DEL SISTEMA");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        BusquedaDetalleDoc(out sMensajeError, out sEtiqueta);
        if(sMensajeError.Length!=0)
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

    protected void grdListaDocOPSIS_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaDocOPSIS.Rows.Count; i++)
                    grdListaDocOPSIS.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaDocOPSIS.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoOpcion.Text = ((Label)grdListaDocOPSIS.Rows[rowNum].FindControl("lblCodOpGRDDOCOPSIS")).Text;
                lblCodigoSubOpcion.Text = ((Label)grdListaDocOPSIS.Rows[rowNum].FindControl("lblCodSubOpGRDDOCOPSIS")).Text;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OPCIONES DEL SISTEMA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OPCIONES DEL SISTEMA");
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
}
using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using CapaDeDatosDocumentologia;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeValidacion;

public partial class Documentologia_DocuOpcionesSistema : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "DOCU_OP_SIS";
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
            ListarOpcionesSistema(out sMensajeError, out sEtiqueta);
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

    void ListarOpcionesSistema(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string sPVError;
        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaOpcionesSistema("", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdOpciones.DataSource = ds.Tables[0];
                    grdOpciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR OPCIONES SISTEMA";
                    sMensaje = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR OPCIONES SISTEMA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR OPCIONES SISTEMA";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    void BusquedaDocumetosSistema(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).BuscaDocumentosSistema(((objUsario)Session["usuarios"]).SCodigoEmp, txtFiltro.Text, ddlTipoBusqueda.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                grdListaDocuOpSistema.DataSource = ds.Tables[0];
                grdListaDocuOpSistema.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DOCU. OPCIONES SISTEMA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DOCU. OPCIONES SISTEMA";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    private void GuardarDocuOpcionesSistema(string sAccion, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        string sPv_Error;
        sEtiqueta = "";
        sMensajeError = "";
        sMensaje = "";
        try
        {
            if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardaDocumentosOpcionesSistema(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                         ((objUsario)Session["usuarios"]).SCodigoUser,lblCodigoOpcion.Text,txtCodSubOpcion.Text,
                                                                         txtDescripOpcion.Text,txtDescripSubOpcion.Text,sAccion, out sPv_Error, out sError))
            {
                if(sPv_Error.Length==0)
                {
                    if(sAccion=="GRABAR")
                        sMensaje ="Los datos se guardaron exitosamente.";
                    else
                        sMensaje = "Los datos se eliminaron exitosamente.";

                    BusquedaDocumetosSistema(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }

                    Nuevo();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : " + sAccion + " DOC. OPCIONES DEL SISTEMA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " DOC. OPCIONES DEL SISTEMA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : " + sAccion + " DOC. OPCIONES DEL SISTEMA";
            sMensajeError = "" + ex;
        }
    }

    void Nuevo()
    {
        lblCodigoOpcion.Text = null;
        txtDescripOpcion.Text = null;
        txtCodSubOpcion.Text = null;
        txtDescripSubOpcion.Text = null;

    }
    protected void btnSIMessageBox_Click(object sender, EventArgs e)
    {
        string sMensaje, sMensajeError, sEtiqueta;

        if (lblCodigoOpcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar el Documento a Eliminar.");
            return;
        }

        GuardarDocuOpcionesSistema("ELIMINAR", out sMensaje, out sMensajeError, out sEtiqueta);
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
    protected void grdOpciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdOpciones.Rows.Count; i++)
                    grdOpciones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdOpciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoOpcion.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblCodOpGRDOP")).Text;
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("DocuOpcionesSistema.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensaje, sMensajeError, sEtiqueta;

        if (lblCodigoOpcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar una de la Opciones del Sistema.");
            return;
        }

        if (txtDescripOpcion.Text.Length == 0 || txtCodSubOpcion.Text.Length == 0 || txtDescripSubOpcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar la Información antes de guardar.");
            return;
        }


        GuardarDocuOpcionesSistema("GRABAR", out sMensaje, out sMensajeError, out sEtiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la opción seleccionada.?");
    }

    protected void grdListaDocuOpSistema_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaDocuOpSistema.Rows.Count; i++)
                    grdListaDocuOpSistema.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaDocuOpSistema.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoOpcion.Text = ((Label)grdListaDocuOpSistema.Rows[rowNum].FindControl("lblCodOpGRDDOCOPSIS")).Text;
                txtDescripOpcion.Text = ((Label)grdListaDocuOpSistema.Rows[rowNum].FindControl("lblDescripcionOpcionGRDDOCOPSIS")).Text;
                txtCodSubOpcion.Text = ((Label)grdListaDocuOpSistema.Rows[rowNum].FindControl("lblCodSubOpGRDDOCOPSIS")).Text;
                txtDescripSubOpcion.Text = ((Label)grdListaDocuOpSistema.Rows[rowNum].FindControl("lblDEscripSubOpGRDDOCOPSIS")).Text;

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
        BusquedaDocumetosSistema(out sMensajeError, out sEtiqueta);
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
}
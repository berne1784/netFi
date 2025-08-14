using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosDocumentologia;
using System.Data;
using CapaDeValidacion;

public partial class Documentologia_TipoDocumentos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "DOCU_DEF_TIP_DOCU";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSI1_ELIMNIAR);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            btnBuscar_Click(null, null);
        }
    }

    void Nuevo()
    {
        lblNumeroDocumento.Text = null;
        txtDescripcion.Text = null;
        txtDiasValidez.Text = null;
    }
    private void Guardar(string Accion)
    {
        string PV_Error, sOutCodigoDocumento, sMensaje;
        try
        {
            if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardarTipoDocumentos(Accion, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                               lblNumeroDocumento.Text, txtDescripcion.Text, txtDiasValidez.Text,
                                                                                               out sOutCodigoDocumento,out sMensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    if (Accion == "GRABAR")
                    {
                        lblNumeroDocumento.Text = sOutCodigoDocumento;
                        OKMessageBox1.ShowMessage(sMensaje);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensaje);
                        Nuevo();
                    }

                    rblTipoBusqueda.SelectedValue = "T";
                    txtFiltro.Text = null;
                    btnBuscar_Click(null, null);
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : " + Accion + " DOCUMENTOS", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : " + Accion + " DOCUMENTOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : " + Accion + " DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : " + Accion + " DOCUMENTOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : " + Accion + " DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : " + Accion + " DOCUMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void btnSI1_ELIMNIAR(object sender, EventArgs e)
    {
        Guardar("ELIMINAR");
    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        Guardar("GRABAR");
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TipoDocumentos.aspx");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar el Documento?");
    }

    protected void grdDocumentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDocumentos.Rows.Count; i++)
                    grdDocumentos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumeroDocumento.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblNumeroDocumentoGRDDOC")).Text;
                txtDescripcion.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDescripcionGRDDOC")).Text;
                txtDiasValidez.Text = ((Label)grdDocumentos.Rows[rowNum].FindControl("lblDiasValidezGRDDOC")).Text;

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
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string PV_Error, sFiltroDes="", sFiltroCod="0";
        try
        {
            if (rblTipoBusqueda.SelectedValue == "D")
                sFiltroDes = txtFiltro.Text;

            if (rblTipoBusqueda.SelectedValue == "C")
                sFiltroCod = txtFiltro.Text;

            DataSet ds = ((new clsDocumentologia((objGeneral)Session["servidor"])).BusquedaDocumentos(rblTipoBusqueda.SelectedValue, sFiltroCod,
                                                                                                      sFiltroDes, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                                      out PV_Error, out sError));
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdDocumentos.DataSource = ds.Tables[0];
                    grdDocumentos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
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
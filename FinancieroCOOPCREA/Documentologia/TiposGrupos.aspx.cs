using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosDocumentologia;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Documentologia_TiposGrupos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "DOCU_DEF_TIP_GRUPOS";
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
            Secuncia(out sMensajeError, out sEtiqueta);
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

    private void Secuncia(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            DataSet dsec = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select nvl(max(codigo_grupo),0)+ 1 codigo_grupo from docu_tipos_grupos", out sError));
            if (sError.Length == 0)
            {
                txtCodigo.Text = dsec.Tables[0].Rows[0]["codigo_grupo"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
               
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "" + ex;
        }
    }
    
    void Nuevo()
    {
        string sMensajeError, sEtiqueta;

        txtCodigo.Text = null;
        txtDescripcion.Text = null;
        txtOrdenPresentacion.Text = null;
        Secuncia(out sMensajeError, out sEtiqueta);
    }

    private void GuardarTiposGrupos(string sAccion, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        string sPv_Error;
        sEtiqueta = "";
        sMensajeError = "";
        sMensaje = "";
        try
        {
            if ((new clsDocumentologia((objGeneral)Session["servidor"])).GuardaTipoGrupos(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                         ((objUsario)Session["usuarios"]).SCodigoUser,txtCodigo.Text,txtDescripcion.Text,txtOrdenPresentacion.Text,sAccion,
                                                                         out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    if (sAccion == "GRABAR")
                        sMensaje = "Los datos se guardaron exitosamente.";
                    else
                        sMensaje = "Los datos se eliminaron exitosamente.";

                    BusquedaTiposGrupos(out sMensajeError, out sEtiqueta);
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

    private void BusquedaTiposGrupos(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).BuscaTiposGrupos(((objUsario)Session["usuarios"]).SCodigoEmp, txtFiltro.Text, out sError);
            if (sError.Length == 0)
            {
                grdTiposGrupos.DataSource = ds.Tables[0];
                grdTiposGrupos.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO GRUPOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA TIPO GRUPOS";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    protected void btnSIMessageBox_Click(object sender, EventArgs e)
    {
        string sMensaje, sMensajeError, sEtiqueta;

        if (txtCodigo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar el Grupo a Eliminar.");
            return;
        }

        GuardarTiposGrupos("ELIMINAR", out sMensaje, out sMensajeError, out sEtiqueta);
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TiposGrupos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensaje, sMensajeError, sEtiqueta;

        if (txtCodigo.Text.Length == 0 || txtDescripcion.Text.Length == 0 || txtOrdenPresentacion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos");
            return;
        }

        GuardarTiposGrupos("GRABAR", out sMensaje, out sMensajeError, out sEtiqueta);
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
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar el Grupo?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        BusquedaTiposGrupos(out sMensajeError, out sEtiqueta);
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

    protected void grdTiposGrupos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdTiposGrupos.Rows.Count; i++)
                    grdTiposGrupos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTiposGrupos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodigo.Text = ((Label)grdTiposGrupos.Rows[rowNum].FindControl("lblCodigoGRDTIPGRUP")).Text;
                txtDescripcion.Text = ((Label)grdTiposGrupos.Rows[rowNum].FindControl("lblDescripcionGRDTIPGRUP")).Text;
                txtOrdenPresentacion.Text = ((Label)grdTiposGrupos.Rows[rowNum].FindControl("lblOrdenGRDTIPGRUP")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA TIPOS GRUPOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA TIPOS GRUPOS");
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
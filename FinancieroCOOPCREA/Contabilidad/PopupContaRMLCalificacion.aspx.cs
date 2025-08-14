using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using CapaDeValidacion;

public partial class Contabilidad_PopupContaRMLCalificacion : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupContaRMLCalificacion";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Listarcalificacion();
        }
    }

    void Listarcalificacion()
    {
        try
        {
            DataSet dt = (new clsRML((objGeneral)Session["servidor"])).ListaCalificaciones(out sError);
            if (sError.Length == 0)
            {
                grdcalificacion.DataSource = dt.Tables[0];
                grdcalificacion.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CALIFICACION ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBoxPopup1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CALIFICACION ");
                    return;
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CALIFICACION ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBoxPopup1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CALIFICACION ");
                return;
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdcalificacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            OKMessageBoxPopup1.ShowMessage(estado);
            if (estado == "seleccionar")
            {
                ////////////////////////////////////////////
                for (int i = 0; i < grdcalificacion.Rows.Count; i++)
                {
                    grdcalificacion.Rows[i].BackColor = System.Drawing.Color.White;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdcalificacion.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdcalificacion.Rows[index];
                string cod_prod = ((Label)grdcalificacion.Rows[rowNum].FindControl("lblCodigoGRDCALI")).Text;
                string mensaje = ((Label)grdcalificacion.Rows[rowNum].FindControl("lblCS_PGRDCALI")).Text;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + cod_prod + "','" + mensaje + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CALIFICACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBoxPopup1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CALIFICACION");
                return;
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
}
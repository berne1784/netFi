using CapaDatosDAL;
using CapaDatosObjetos;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_PopupListaGruposOrganizados : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupListaGruposOrganizados";
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    void ListadoGruposOrganizados(string sTipoBusqueda, string sFiltro)
    {
        string sPV_Error;
        try
        {
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).ListaGruposOrg(sTipoBusqueda, sFiltro, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sTipoBusqueda != "CD")
                    {
                        grdBusqueda.DataSource = dt.Tables[0];
                        grdBusqueda.DataBind();
                    }
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA GRUPOS ORGANIZADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA GRUPOS ORGANIZADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA GRUPOS ORGANIZADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA GRUPOS ORGANIZADOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA GRUPOS ORGANIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA GRUPOS ORGANIZADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaGrupOrg_Click(object sender, EventArgs e)
    {
        ListadoGruposOrganizados(rblTipoBusqueda.SelectedValue, txtBusqueda.Text);
    }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            if (estado == "seleccionar")
            {
                ////////////////////////////////////////////
                for (int i = 0; i < grdBusqueda.Rows.Count; i++)
                {
                    grdBusqueda.Rows[i].BackColor = System.Drawing.Color.White;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdBusqueda.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBusqueda.Rows[index];

                string sCodigo = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodigoGRDBUS")).Text;
                string mensaje = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblDescripcionGRDBUS")).Text;

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + mensaje + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
            }
        }
        catch (Exception ex)
        {
            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR PAGO PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR PAGO PROVEEDOR");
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
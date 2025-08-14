using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_BuscaRubrosNomina : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BuscaRubrosNomina";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ListaRubros();
        }
    }

    void ListaRubros()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).ListaRubros(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdRubros.DataSource = dt.Tables[0];
                grdRubros.DataBind();
            }
            else
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RUBROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR RUBROS");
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
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdRubros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int rowNum = int.Parse(e.CommandArgument.ToString());
        string sCodigo = ((Label)grdRubros.Rows[rowNum].FindControl("lblCodigoRubGRDRUB")).Text;
        string sNombre = ((Label)grdRubros.Rows[rowNum].FindControl("lblRubDescripcionGRDRUB")).Text;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + sNombre + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
    }
}
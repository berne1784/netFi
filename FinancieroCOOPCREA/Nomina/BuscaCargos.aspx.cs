using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosNomina;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Nomina_BuscaCargos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BuscaCargos";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ImgBtnBuscar_Click(null, null);
        }
    }

    protected void ImgBtnBuscar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).BuscaCargos(txtFiltro.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    grdCargos.DataSource = ds.Tables[1];
                    grdCargos.DataBind();
                }
                else
                {
                  //  OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : BUSCA DATOS");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR DATOS", ds.Tables[0].Rows[0][0].ToString(), out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR DATOS");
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
            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR DATOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCargos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdCargos.Rows[rowNum].FindControl("lblCodCargoGRD")).Text;
            string sNombre = ((Label)grdCargos.Rows[rowNum].FindControl("lblDesCargoGRD")).Text;
            string sTipoCargo = ((Label)grdCargos.Rows[rowNum].FindControl("lblTipoCargo")).Text;
            string sRemuneracion = ((Label)grdCargos.Rows[rowNum].FindControl("lblRemuneracionGRD")).Text; 
            bool sVinculado = ((Label)grdCargos.Rows[rowNum].FindControl("lblCargoVinculado")).Text == "S"?true:false ;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + sNombre + "','" + sRemuneracion + "','" + sTipoCargo + "','" + sVinculado + "','" + Request["codigo"] + "','" + Request["nombre"] + "','" + Request["remuneracion"] + "','" + Request["tipoCargo"] + "','" + Request["esvinculado"] + "');</script>", false);
  
    }
}
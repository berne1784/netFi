using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeDatos;
using CapaDeDatosCompras;
using System.Diagnostics;
using CapaDeValidacion;

public partial class ListadoSocio : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListadoSocio";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string sNombre = "", sRUC = "";

            if (rblTipoBusqueda.SelectedValue == "0")
                sNombre = txtFiltro.Text;
            else
                sRUC = txtFiltro.Text;

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor("0", sNombre, sRUC, out sError);
            if (sError.Length == 0)
            {
                grdProveedor.DataSource = dti.Tables[0];
                grdProveedor.DataBind();
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR PROVEEDORES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR PROVEEDORES");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR PROVEEDOR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }

    protected void grdProveedor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdProveedor.Rows[rowNum].FindControl("lblCodigo")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblTipoBusqueda.SelectedValue == "0")
            lblEtiquetaBusqueda.Text = "Nombre del Proveedor:";
        else
            lblEtiquetaBusqueda.Text = "RUC:";
    }

	protected void grdProveedor_PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		grdProveedor.PageIndex = e.NewPageIndex;
		DisplayCurrentPage();
	}
    void DisplayCurrentPage()
    {
        Button1_Click(null,null);
    }


}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Facturacion_ListadoClientes : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListadoClientes";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        txtFiltro.Focus();
        MultiView1.SetActiveView(View1);
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            if (rnom.Checked)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsFacturacion(objGen)).p_obtiene_clientes(objUse.SCodigoEmp, txtFiltro.Text, "0", out sError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }
            else
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsFacturacion(objGen)).p_obtiene_clientes(objUse.SCodigoEmp, "", txtFiltro.Text, out sError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CLIENTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CLIENTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)GridView1.Rows[rowNum].FindControl("txtCodCliente")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }

    }
}
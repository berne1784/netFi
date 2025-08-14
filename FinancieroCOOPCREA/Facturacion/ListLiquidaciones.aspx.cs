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

public partial class Facturacion_ListLiquidaciones : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListLiquidaciones";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        txtfiltro.Focus();
        MultiView1.SetActiveView(View1);
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtfiltro.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el filtro de busqueda...");
                return;
            }

            objUsario objUse = (objUsario)Session["usuarios"];
            if (rnom.Checked)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsFacturacion(objGen)).p_busca_liquidacion("", "", "", "", "", "BUSCAPROV", txtfiltro.Text, out sError);
                grdfacturas.DataSource = dt1.Tables[0];
                grdfacturas.DataBind();
            }
            else
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsFacturacion(objGen)).p_busca_liquidacion("", "", "", "", "", "BUSCAPROV", txtfiltro.Text, out sError);
                grdfacturas.DataSource = dt1.Tables[1];
                grdfacturas.DataBind();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdfacturas_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sRucEmp = ((Label)grdfacturas.Rows[rowNum].FindControl("txtRucEmp")).Text;
            string sDocumento = ((Label)grdfacturas.Rows[rowNum].FindControl("txtDocumento")).Text;
            string sEstablecimiento = ((Label)grdfacturas.Rows[rowNum].FindControl("txtEstablecimeinto")).Text;
            string sPuntoEmision = ((Label)grdfacturas.Rows[rowNum].FindControl("txtPuntoEmision")).Text;
            string sSecuencial = ((Label)grdfacturas.Rows[rowNum].FindControl("txtSecuencial")).Text;

            string mensaje = sRucEmp;
            string mensaje1 = sDocumento;
            string mensaje2 = sEstablecimiento;
            string mensaje3 = sPuntoEmision;
            string mensaje4 = sSecuencial;

            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje1 + "" + mensaje2 + "" + mensaje3 + "" + mensaje4 + "" + mensaje + "');</script>", false);

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Compras_lstCompras : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "lstCompras";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).p_obtiene_proveedores(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            ddlNomProv1.DataSource = dti.Tables[0];
            ddlNomProv1.DataTextField = "PROV_NOMBRES_RAZON_SOC";
            ddlNomProv1.DataValueField = "PROV_CODIGO";
            ddlNomProv1.DataBind();
            ddlNomProv1_SelectedIndexChanged(null, null);
            TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
            txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();
        }
    }
    protected void ddlNomProv1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProv.Text = ddlNomProv1.SelectedValue;
    }
    protected void txtCodProv_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlNomProv1.SelectedValue = txtCodProv.Text;
        }
        catch { }
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargarDatosP_LISTADO_COMPRAS(((objUsario)Session["usuarios"]).SCodigoEmp, "1", "0",
                                        ddlNomProv1.SelectedValue.ToString(), TxtFechaInicial.Text, txtFechaFinal.Text, "", optOpcion.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA COMPRAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA COMPRAS");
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

          

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA COMPRAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA COMPRAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdDatos.Rows[rowNum].FindControl("lblNumeroGRD")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
}
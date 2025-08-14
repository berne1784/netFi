using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using System.Diagnostics;

public partial class ListadoSocio : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request["tipo"].ToString().Equals("1"))
        {
            //MultiView1.SetActiveView(View1);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length >= 0)
        {
            sProd = Request["producto"].ToString();
            sMoneda = Request["moneda"].ToString();
            sTipoPersona = Request["tipopersona"].ToString();
            objUsario objUse = (objUsario)Session["usuarios"];
            if (Request["tipo"].ToString().Equals("1"))
            {
                try
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsSolicitudCredito(objGen)).
                                CargaP_OBTIENE_SOCIO(objUse.SCodigoEmp, txtFiltro.Text, out sError);
                    if (sError.Length == 0)
                    {
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : BUSQUEDA SOCIOS");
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
                    OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recuperar la información de los socios..." + "<br>" +
                                    "Mensaje de Error: " + ex.Message + "<br>" +
                                    "Número Línea: " + linea + "<br>" +
                                    "Nombre del Archivo: " + fileName, "Exception : BUSQUEDA SOCIOS");
                }
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el nombre del socio...");
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtNumCuenta")).Text;
                string mensaje = sCodigo;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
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
                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar el socio..." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName, "Exception : SELECCIONAR SOCIOS");
            }
        }
    }
}
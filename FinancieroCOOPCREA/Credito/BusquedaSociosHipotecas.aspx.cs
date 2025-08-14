using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using CapaDeDatosCredito;
using CapaDeDatos;


public partial class Credito_BusquedaSociosHipotecas : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length > 2)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                if (rnom.Checked)
                    {
                        DataSet dt1 = (new clsInformacion(objGen)).CargarP_Certificados_Socios("1", txtFiltro.Text, "", "", out sError);
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                    }
                    if (rced.Checked)
                    {
                        DataSet dt1 = (new clsInformacion(objGen)).CargarP_Certificados_Socios("1", "", txtFiltro.Text, "", out sError);
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                    }
                    if (rcod.Checked)
                    {
                        DataSet dt1 = (new clsInformacion(objGen)).CargarP_Certificados_Socios("1", "", "", txtFiltro.Text, out sError);
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                }

            }
            catch
            {
                OKMessageBoxPopup1.ShowMessage(" No encontrado");
            }
        }

        //if (txtFiltro.Text.Trim().Length > 0)
        //{
        //    objUsario objUse = (objUsario)Session["usuarios"];
        //    objGeneral objGen = (objGeneral)Session["servidor"];
        //    try
        //    {
        //        DataSet dt1 = (new clsSolicitudCredito(objGen)).CargaP_OBTIENE_SOCIO(objUse.SCodigoEmp, txtFiltro.Text, out sError);
        //        if (sError.Length == 0)
        //        {
        //            GridView1.DataSource = dt1.Tables[0];
        //            GridView1.DataBind();
        //        }
        //        else
        //        {
        //            OKMessageBoxPopup1.ShowMessage(sError, "ERROR : LISTA DE SOCIOS");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : LISTA DE SOCIOS");
        //    }
        //}
        //else
        //{
        //    OKMessageBoxPopup1.ShowMessage("Tiene que Ingresar el nombre del Socio....");
        //}
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int rowNum = int.Parse(e.CommandArgument.ToString());
        string sCodigo = ((Label)GridView1.Rows[rowNum].FindControl("lblCodigo")).Text;
        string sNombre = ((Label)GridView1.Rows[rowNum].FindControl("lblNombres")).Text;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + sNombre + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
    }

    protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        System.Drawing.Color C;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowState == DataControlRowState.Alternate)
            {
                C = GridView1.AlternatingRowStyle.BackColor;

                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor ='#FFFF00';");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor ='#FFFFFF';");
            }
            else
            {
                C = GridView1.RowStyle.BackColor;

                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor ='#FFFF00';");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor ='#FFFFFF';");
            }
        }
    }
}
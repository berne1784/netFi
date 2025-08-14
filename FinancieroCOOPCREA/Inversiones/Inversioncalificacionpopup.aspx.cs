using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosInversiones;

public partial class Inversion_Inventariocalificacionpopup : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Listarcalificacion();
        }
    }
    protected void grdcalificacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        //string estado = e.CommandName;
        //if (estado == "seleccionar")
        //{
        //    try
        //    {
        //        for (int i = 0; i < grdcalificacion.Rows.Count; i++)
        //            grdcalificacion.Rows[i].BackColor = System.Drawing.Color.White;

        //        int rowNum = int.Parse(e.CommandArgument.ToString());
        //        grdcalificacion.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
        //        // string mensaje = Server.HtmlEncode( anombre(rowNum));

        //      //  GridViewRow row = grdcalificacion.Rows[index];
        //        string valorprueba="";
        //        valorprueba = grdcalificacion.Rows[rowNum].Cells[0].Text.ToString();

        //        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + valorprueba + "');</script>", false);
        //    }



        //      catch (Exception ex)
        //    {
        //        OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : SELECCIONAR TIPO CLIENTE");
        //    }
        //}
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
                string cod_prod = row.Cells[0].Text;
                string mensaje = row.Cells[1].Text;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + cod_prod + "','" + mensaje + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : SELECCIONAR CALIFICACION");
        }
    }
    
         
    void Listarcalificacion()
    {
        try
        {
            DataSet dt = (new clsInversiones((objGeneral)Session["servidor"])).generalistacalificacion(out sError);
            if (sError.Length == 0)
            {
                    grdcalificacion.DataSource = dt.Tables[0];
                    grdcalificacion.DataBind();
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : LISTAR CALIFICACION...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : LISTAR CALIFICACION ");
        }
    }
}
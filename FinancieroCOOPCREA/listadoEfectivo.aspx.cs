using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;


public partial class listadoEfectivo : System.Web.UI.Page
{
    string sError, sMoneda;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //objGeneral objGen = new objGeneral("HR", "fernando", "ORCLpropia");
            //Session.Add("servidor", objGen);
            //objUsario objUser = new objUsario();
            //objUser.SCodigoEmp = "1";
            //objUser.SNomEmp = "SICRAD";
            //objUser.SCodSuc = "1";
            //objUser.SNomSuc = "CUENCA";
            //objUser.SCodAge = "1";
            //objUser.SNomAge = "PRINCIPAL";
            //objUser.SCodigoUser = "1";
            //objUser.SNomApe = "Fernando Cando";
            //objUser.SCodigoRol = "2";
            //Session.Add("usuarios", objUser);
            //sMoneda = "1";
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).
                        CargarDatosEfectivo(objUse.SCodigoEmp, sMoneda, out sError);
            GridView1.DataSource = dt1.Tables[0];
            GridView1.DataBind();
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        //string textbox1Value = Request.Form["TotalTotal"];
        ////for (int i = 0; i < GridView1.Rows.Count; i++)
        ////{
        ////    string sCodigo = ((TextBox)GridView1.Rows[i].FindControl("txtCodigo")).Text;
        ////    string txtCantidadValue = Request.Form["TotalTotal"];
        ////}
        ////ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje(" + textbox1Value + ");</script>", false);
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;

public partial class MasterPageProgress : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string sError;
        Image1.ImageUrl = "~/imagenes/logo_vima.png";
        Image2.ImageUrl = "~/imagenes/logo_vima.png";

        if (Session["usuarios"] == null)
        {
            lblEmp.Text = "";
            lblSucu.Text = "";
            lblAgen.Text = "";
            lblUser.Text = "";
            lblNom.Text = "";
            lblUserbd.Text = "";
            lblPerfil.Text = "";
            lblPeriodo.Text = "";
            Response.Redirect("~/Default.aspx");
        }
        else
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblEmp.Text = "[" + objUse.SCodigoEmp + "] " + objUse.SNomEmp;
            lblSucu.Text = "[" + objUse.SCodSuc + "] " + objUse.SNomSuc;
            lblAgen.Text = "[" + objUse.SCodAge + "] " + objUse.SNomAge;
            lblUser.Text = objUse.SCodigoUser;
            lblNom.Text = objUse.SNomApe;
            lblUserbd.Text = objGen.SUser;
            lblPerfil.Text = objUse.SCodigoRol;
            lblPeriodo.Text = objUse.SNombrePeriodo;
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/default2.aspx");
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
}

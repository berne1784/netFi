using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeDatosSeguridades;

public partial class MasterPage : System.Web.UI.MasterPage
{
    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        string sURL = HttpContext.Current.Request.Url.AbsolutePath;
        var path = sURL.Split('/');

        _verificaOpcion(path[path.Length - 1]);

        if (!IsPostBack)
        {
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
                lblFecha.Text = objUse.FechaInicioSesion;
                lblHora.Text = System.DateTime.Now.ToString("hh:mm:ss");
                lblIp.Text = objUse.IpMaquina;

                NavigationMenu.Visible = false;

                CargarMenu();
            }
        }

        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU", "$('#m-lateral').addClass('lateral-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU1", "$('#cabecera-info').addClass('cabecera-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU3", "$('.cerrar-menu').removeClass('cerrar-menu-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU4", "$('.cerrar-menu-activo').addClass('cerrar-menu');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU2", "$('#contenedor-principal').addClass('contenedor-activo');", true);        
    }

    private void _verificaOpcion(string sNombreForma)
    {
        string sPV_Error, sAcceso;

        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"]))._consultaOpcion(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, sNombreForma, out sAcceso, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sAcceso == "N")
                        Response.Redirect("~/FormasErrores/Error403.aspx");
                }
                else
                {

                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {

        }
    }

    private void CargarMenu()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            string sAdministrador, sRutaGenAdministra, sRutaGenUsuario;
            int aux = 0;

            DataSet dt1 = (new clsMenus(objGen)).CargarDatosMenusPrincipal(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, objUse.SCodigoRol, out sError);
            if (sError.Trim().Length != 0)
            {
                objGeneral objGef = (objGeneral)Session["servidor"];
                lblmensaje.Text = "ERROR : " + sError;
            }
            else
            {

                AjaxControlToolkit.AccordionPane mnu;

                mnu = new AjaxControlToolkit.AccordionPane();
                mnu.HeaderContainer.Controls.Add(new LiteralControl("Home"));
                Accordion1.Panes.Add(mnu);
                Accordion1.Panes[0].HeaderContainer.ID = "he";

                try
                {

                    for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
                    {
                        mnu = new AjaxControlToolkit.AccordionPane();
                        mnu.HeaderContainer.Controls.Add(new LiteralControl(dt1.Tables[0].Rows[i]["des"].ToString()));

                        DataSet dt2 = (new clsMenus(objGen)).CargarDatosMenusSub(objUse.SCodigoEmp, objUse.SCodigoRol, dt1.Tables[0].Rows[i]["codopcion"].ToString(), out sError);

                        for (int j = 0; j < dt2.Tables[0].Rows.Count; j++)
                        {
                            LinkButton lnk = new LinkButton();

                            if (dt1.Tables[0].Rows[i]["codopcion"].ToString() == "Z" && aux == 0)
                            {
                                DataSet ds = (new clsAccesos(objGen)).ObtenerAdministrador(((objUsario)Session["usuarios"]).SCodigoUser, out sAdministrador, out sError);
                                if (sError.Length == 0)
                                {
                                    if (sAdministrador == "S")
                                    {
                                        sRutaGenAdministra = "GeneradorReportes/GeneradorConsultasCompleto.aspx";

                                        lnk.Text = dt2.Tables[0].Rows[j]["opcion"].ToString();
                                        lnk.PostBackUrl = sRutaGenAdministra;
                                        lnk.CssClass = "itemMenuSelec";

                                        aux++;
                                    }
                                    else
                                    {
                                        sRutaGenUsuario = "GeneradorReportes/GeneradorConsultas.aspx";

                                        lnk.Text = dt2.Tables[0].Rows[j]["opcion"].ToString();
                                        lnk.PostBackUrl = sRutaGenUsuario;
                                        lnk.CssClass = "itemMenuSelec";

                                        aux++;
                                    }
                                }
                                else
                                {

                                }
                            }
                            else
                            {
                                lnk.Text = dt2.Tables[0].Rows[j]["opcion"].ToString();
                                lnk.PostBackUrl = dt2.Tables[0].Rows[j]["pagina"].ToString();
                                lnk.CssClass = "itemMenuSelec";
                                if (dt2.Tables[0].Rows[j]["esnuevocore"].ToString() == "1")
                                {
                                    string url = HttpContext.Current.Request.Url.AbsoluteUri;
                                    string[] urlSplit = url.Split('/');
                                    string host = HttpContext.Current.Request.Url.Host;
                                    // localhost
                                    lnk.OnClientClick = "javascript:window.location.assign ( '" + urlSplit[0] + "//" + urlSplit[2] + "/" + dt2.Tables[0].Rows[j]["pagina"].ToString() + "'); return false;";
                                    lnk.PostBackUrl = "";
                                }
                            }

                            //lnk.ForeColor = System.Drawing.Color.White;
                            lnk.Attributes.Add("style", "text-decoration:none");

                            mnu.ContentContainer.Controls.Add(new LiteralControl("    "));
                            mnu.ContentContainer.Controls.Add(lnk);
                            mnu.ContentContainer.Controls.Add(new LiteralControl("<br />"));
                        }

                        Accordion1.Panes.Add(mnu);
                        Accordion1.Panes[i + 1].HeaderContainer.ID = "he" + i.ToString();
                        Accordion1.Panes[i + 1].ContentContainer.ID = "co" + i.ToString();
                    }
                }
                catch { }

            }


        }
        catch
        {
            lblmensaje.Text = "No existen items en este menú.";
        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/default2.aspx");
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }

    Boolean menu = false;

    protected void btnCargaMenu_Click(object sender, EventArgs e)
    {
        //CargarMenu();
        if (menu == false)
        {
            CargarMenu();
            menu = true;
        }

        /*ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU", "$('#m-lateral').toggleClass('lateral-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU1", "$('#cabecera-info').toggleClass('cabecera-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU2", "$('#contenedor-principal').toggleClass('contenedor-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU3", "$('.cerrar-menu').toggleClass('cerrar-menu-activo');", true);
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "MENU4", "$('.cerrar-menu-activo').toggleClass('cerrar-menu');", true);*/
        
    }
}

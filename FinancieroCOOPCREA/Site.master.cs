using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string sError;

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
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Session["servidor"] = null;
        Session["usuarios"] = null;
        Response.Redirect("~/default.aspx");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;


public partial class EJEMPLO : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosEmpresa(out sError);
                ddlEjemplo.DataTextField = "nombre";
                ddlEjemplo.DataValueField = "codigo_empresa";
                ddlEjemplo.DataSource = dt.Tables[0];
                ddlEjemplo.DataBind();
                ddlEjemplo_SelectedIndexChanged(null, null);
            }
            catch (Exception ee)
            {
                //lblMensaje.Text = sError + " " + ee.Message;
            }
        }
    }
    protected void ddlEjemplo_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodigo.Text = ddlEjemplo.SelectedValue;
    }
}
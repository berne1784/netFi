using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using System.Data;

public partial class Default3 : System.Web.UI.Page
{
    string sError;
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sCodigoDev,sMensaje;
        if ((new clsActividades((objGeneral)Session["servidor"])).GrabarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc,txtDescripcion.Text,txtCodigo.Text,"GRABAR",
                                                                                        out sCodigoDev,out sMensaje,out sError))
        {
            txtCodigo.Text=sCodigoDev;
            lblMensaje.Text=sMensaje;
        }
        else
        {
            lblMensaje.Text=sError;
        }
    }
    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sCodigoDev, sMensaje;
        if ((new clsActividades((objGeneral)Session["servidor"])).GrabarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, "", txtCodigo.Text, "ELIMINAR",
                                                                                        out sCodigoDev, out sMensaje, out sError))
        {
            txtCodigo.Text = sCodigoDev;
            ibNuevo_Click(null, null);
            lblMensaje.Text = sMensaje;
        }
        else
        {
            lblMensaje.Text = sError;
        }
    }
    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            ibNuevo_Click(null, null);
        }
    }
    protected void grdActividades_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoBanco = ((Label)grdActividades.Rows[rowNum].FindControl("lblCodigo")).Text;
            DataSet dt = (new clsActividades((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, "", sCodigoBanco, out sError);
            txtCodigo.Text = dt.Tables[0].Rows[0]["ACT_CODIGO"].ToString();
            txtDescripcion.Text = dt.Tables[0].Rows[0]["ACT_DESCRIPCION"].ToString();
        }
    }
    protected void cmdBusca_Click(object sender, ImageClickEventArgs e)
    {
        DataSet dt = (new clsActividades((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                 ((objUsario)Session["usuarios"]).SCodSuc, txtDescripcionBus.Text, "", out sError);
        lblmensa.Text = dt.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
        grdActividades.DataSource = dt.Tables[0];
        grdActividades.DataBind();
    }
    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        txtCodigo.Text = "NEW";
        txtDescripcion.Text = "";
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Desea Guardar esta información?","Contabilidad");
    }

    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Desea Eliminar esta información?", "Contabilidad");
    }
}
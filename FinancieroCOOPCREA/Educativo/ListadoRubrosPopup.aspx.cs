using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using CapaDeDatosColegios;
using CapaDeValidacion;

public partial class ListadoLugaresPopup : System.Web.UI.Page
{
    string sError, sInstitucion, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListadadoRubrosPopup";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            MultiView1.SetActiveView(View1);
            CargarPeriodoLectivo();
            lblInstitucion.Text = Request["institucion"].ToString();
            //lblCodigoPeriodo.Text = Request["sPeriodo"].ToString();
        }
    }

    void CargarPeriodoLectivo()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).CargarPeriodoLectivo(out sError);

            ddlPeriodo.DataTextField = "PER_DESCRIPCION";
            ddlPeriodo.DataValueField = "PER_CODIGO";
            ddlPeriodo.DataSource = ds.Tables[0];
            ddlPeriodo.DataBind();
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PERIODO LECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : CARGAR PERIODO LECTIVO " + ex;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    void CargarRubros(string filtro, string datos)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarRubros(filtro, datos, lblInstitucion.Text,ddlPeriodo.SelectedValue, out sError, out sPVError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA RUBROS", "" + sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : LISTA RUBROS " + sPVError;

                        return;
                    }
                    else
                    {

                        lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA RUBROS", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : LISTA RUBROS " + sError;

                    return;
                }
                else
                {

                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : LISTA RUBROS " + ex;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (rdCod.Checked)
        {
            CargarRubros("C", txtFiltro.Text);
        }

        if (rdDescripcion.Checked)
        {
            CargarRubros("N", txtFiltro.Text);
        }
        /*if (txtFiltro.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (rdCod.Checked)
            {
                DataSet dt1 = (new clsColegios(objGen)).ListarRubrosPOPUP("R", sInstitucion, txtFiltro.Text, "", out sError, out sPVError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }

            if (rdDescripcion.Checked)
            {
                DataSet dt1 = (new clsColegios(objGen)).ListarRubrosPOPUP("D", sInstitucion, "", txtFiltro.Text, out sError, out sPVError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }

        }*/
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)GridView1.Rows[rowNum].FindControl("lblRubro")).Text;
            string periodo = ((Label)GridView1.Rows[rowNum].FindControl("lblPeriodo")).Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + periodo + "');</script>", false);
        }
    }
}
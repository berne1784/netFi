using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using CapaDeValidacion;

public partial class PlanCuentas : System.Web.UI.Page
{
    string sError, sCodigoMoneda = "1", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PlanCuentasPopup";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request["Periodo"].ToString().Length != 0 && Request["Cod"].ToString() == "1")
                {
                    lblPeriodo.Text = Request["Periodo"].ToString();
                    lblNumCuentaI.Text = Request["CuentaI"].ToString();
                    lblNomCuentaI.Text = Request["NombreI"].ToString();
                    lblI.Text = Request["Cod"].ToString();
                }

                if (Request["Periodo"].ToString().Length != 0 && Request["Cod"].ToString() == "2")
                {
                    lblPeriodo.Text = Request["Periodo"].ToString();
                    lblNumCuentaF.Text = Request["CuentaF"].ToString();
                    lblNomCuentaF.Text = Request["NombreF"].ToString();
                    lblF.Text = Request["Cod"].ToString();
                }

                if (Request["Periodo"].ToString().Length != 0 && Request["Cod"].ToString() == "11")
                {
                    lblPeriodo.Text = Request["Periodo"].ToString();
                    lblNumCuentaI.Text = Request["CuentaI"].ToString();
                    lblNomCuentaI.Text = Request["NombreI"].ToString();

                    lblNumCuentaF.Text = Request["CuentaF"].ToString();
                    lblNomCuentaF.Text = Request["NombreF"].ToString();
                    lblCod.Text = Request["Cod"].ToString();
                }

                if (Request["Periodo"].ToString().Length != 0 && Request["Cod"].ToString() == "22")
                {
                    lblPeriodo.Text = Request["Periodo"].ToString();
                    lblNumCuentaI.Text = Request["CuentaI"].ToString();
                    lblNomCuentaI.Text = Request["NombreI"].ToString();

                    lblNumCuentaF.Text = Request["CuentaF"].ToString();
                    lblNomCuentaF.Text = Request["NombreF"].ToString();
                    lblCod.Text = Request["Cod"].ToString();
                }
            }
        }
        catch { }

    }
    void Buscar()
    {
        try
        {
            if (rbMovimiento.Checked)
                lblOpciones.Text = "M";

            if (rbGrupo.Checked)
                lblOpciones.Text = "G";

            if (rbTodo.Checked)
                lblOpciones.Text = "T";

            DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(lblPeriodo.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                          ((objUsario)Session["usuarios"]).SCodSuc, sCodigoMoneda, "3", txtNumCuenta.Text, txtNomCuenta.Text,
                                                                                                           lblOpciones.Text, out sError);
            if (sError.Length == 0)
            {
                grdPlanCuentas.DataSource = dt.Tables[0];
                grdPlanCuentas.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS PLAN CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS PLAN CUENTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS PLAN CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS PLAN CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Buscar();
    }
    protected void rbMovimiento_CheckedChanged(object sender, EventArgs e)
    {
        rbGrupo.Checked = false;
        rbTodo.Checked = false;
    }
    protected void rbGrupo_CheckedChanged(object sender, EventArgs e)
    {
        rbMovimiento.Checked = false;
        rbTodo.Checked = false;
    }
    protected void rbTodo_CheckedChanged(object sender, EventArgs e)
    {
        rbMovimiento.Checked = false;
        rbGrupo.Checked = false;
    }
    protected void grdPlanCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lblI.Text == "1")
        {
            lblNumCuentaI.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCodCuenta")).Text;
            lblNomCuentaI.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCuenDes")).Text;
        }
        if (lblF.Text == "2")
        {
            lblNumCuentaF.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCodCuenta")).Text;
            lblNomCuentaF.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCuenDes")).Text;
        }

        if (lblCod.Text == "11")
        {
            lblNumCuentaI.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCodCuenta")).Text;
            lblNomCuentaI.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCuenDes")).Text;
        }
        if (lblCod.Text == "22")
        {
            lblNumCuentaF.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCodCuenta")).Text;
            lblNomCuentaF.Text = ((Label)grdPlanCuentas.SelectedRow.FindControl("lblCuenDes")).Text;
        }


    }
    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        if (lblI.Text == "1")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaI=" + lblNumCuentaI.Text + "&NomCuentaI=" + lblNomCuentaI.Text + "&Cod=" + lblI.Text);
        }
        if (lblF.Text == "2")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaF=" + lblNumCuentaF.Text + "&NomCuentaF=" + lblNomCuentaF.Text + "&Cod=" + lblF.Text);
        }

        if (lblCod.Text == "11")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaI=" + lblNumCuentaI.Text + "&NomCuentaI=" + lblNomCuentaI.Text + "&NumCuentaF=" + lblNumCuentaF.Text + "&NomCuentaF=" + lblNomCuentaF.Text + "&Cod=" + lblCod.Text);
        }

        if (lblCod.Text == "22")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaI=" + lblNumCuentaI.Text + "&NomCuentaI=" + lblNomCuentaI.Text + "&NumCuentaF=" + lblNumCuentaF.Text + "&NomCuentaF=" + lblNomCuentaF.Text + "&Cod=" + lblCod.Text);
        }
    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        if (lblI.Text == "1")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaI=" + lblNumCuentaI.Text + "&NomCuentaI=" + lblNomCuentaI.Text + "&Cod=" + lblI.Text);
        }
        if (lblF.Text == "2")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaF=" + lblNumCuentaF.Text + "&NomCuentaF=" + lblNomCuentaF.Text + "&Cod=" + lblF.Text);
        }

        if (lblCod.Text == "11")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaI=" + lblNumCuentaI.Text + "&NomCuentaI=" + lblNomCuentaI.Text + "&NumCuentaF=" + lblNumCuentaF.Text + "&NomCuentaF=" + lblNomCuentaF.Text + "&Cod=" + lblCod.Text);
        }

        if (lblCod.Text == "22")
        {
            Response.Redirect("~/ReportesEspeciales.aspx?NumCuentaI=" + lblNumCuentaI.Text + "&NomCuentaI=" + lblNomCuentaI.Text + "&NumCuentaF=" + lblNumCuentaF.Text + "&NomCuentaF=" + lblNomCuentaF.Text + "&Cod=" + lblCod.Text);
        }


        Response.Redirect("~/ReportesEspeciales.aspx");
    }
}
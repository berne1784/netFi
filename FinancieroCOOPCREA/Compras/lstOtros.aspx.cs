using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeValidacion;

public partial class Compras_lstCompras : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string porcentaje;
    const string CODIGO_OPCION = "lstOtros";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbSucursales.DataValueField = "CODIGO_SUCURSAL";
            cmbSucursales.DataTextField = "DESCRIPCION";
            cmbSucursales.DataSource = dt;
            cmbSucursales.DataBind();
            lblCodigoDoc.Text = Request["codigodoc"];
            lblCodProv.Text = Request["codigoProv"];
            lblCodigoBod.Text = Request["codigoBod"];
            lblNumFac.Text = Request["numFac"];
            lblNumLinea.Text = Request["numLinea"];
            lblIva.Text = Request["iva"];
            porcentaje = Request["Porcentaje"];

            if (Request["IvaAsu"].ToString().Equals("S"))
                lblValorGasto.Text = (((Convert.ToDecimal(Request["valorgasto"]) * Convert.ToDecimal(porcentaje)) / 100) + Convert.ToDecimal(Request["valorgasto"])).ToString("###,##0.00");
            else
                lblValorGasto.Text = Request["valorgasto"];
            DataSet dt1 = (new clsCompras((objGeneral)Session["servidor"])).CargaP_LISTADO_GASTOS(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodProv.Text,
                                                                                lblNumFac.Text, "O", lblNumLinea.Text, lblCodigoDoc.Text, out sError);
            dtDatos.detalleGastoDataTable dtG = new dtDatos.detalleGastoDataTable();
            ViewState.Add("compGastos", dtG);
            dtG.Merge(dt1.Tables[0]);
            grdGastos.DataSource = dtG;
            grdGastos.DataBind();
            lblTotal.Text = dtG.Compute("Sum(VALOR)", "").ToString();
            cmdGrabar.Visible = false;
        }
    }
    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3", txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            lblTipoCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (lblTipoCuentaPlan.Text.Equals("G"))
                lblMensaje.Text = "Cuenta de Grupo Verificar";
            else
                lblMensaje.Text = "";
        }
        catch
        {
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            lblMensaje.Text = "Cuenta No Existe";
        }
    }
    protected void grdGastos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtG = (DataTable)ViewState["compGastos"];
            dtG.Rows.RemoveAt(rowNum);
            ViewState["compGastos"] = dtG;
            lblTotal.Text = dtG.Compute("Sum(VALOR)", "").ToString();
            grdGastos.DataSource = dtG;
            grdGastos.DataBind();
            if (lblTotal.Text.Equals(lblValorGasto.Text))
                cmdGrabar.Visible = true;
            else
                cmdGrabar.Visible = false;
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (txtValor.Text.Trim().Length > 0)
        {
            DataTable dtG = (DataTable)ViewState["compGastos"];
            dtG.Rows.Add(cmbSucursales.SelectedValue.ToString(), cmbSucursales.Items[cmbSucursales.SelectedIndex].Text, txtNumCuentaPlan.Text,
                                lblNomCuentaPlan.Text, txtValor.Text, dtG.Rows.Count + 1);
            ViewState["compGastos"] = dtG;
            lblTotal.Text = Convert.ToDecimal(dtG.Compute("Sum(VALOR)", "")).ToString("###,##0.00");
            grdGastos.DataSource = dtG;
            grdGastos.DataBind();
            if (Convert.ToDecimal(lblTotal.Text) == Convert.ToDecimal(lblValorGasto.Text))
                cmdGrabar.Visible = true;
            else
                cmdGrabar.Visible = false;
        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        if ((new clsCompras((objGeneral)Session["servidor"])).grabarP_INGRESO_GASTOS(((objUsario)Session["usuarios"]).SCodigoEmp,"1", lblCodigoDoc.Text,
                                        lblCodigoBod.Text, "O", lblNumFac.Text, lblCodProv.Text, lblNumLinea.Text, lblIva.Text, (DataTable)ViewState["compGastos"],
                                        out sError))
        {
            lblMensaje.Text = "Se Grabo Exitosamente";
            cmdGrabar.Visible = false;
        }
        else
        {
            lblMensaje.Text = sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INGRESO GASTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "ERROR : INGRESO GASTOS: " + sMensajeAUDI;
                return;
            }
            else
            {
                lblMensaje.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                return;
            }

        }
    }
}
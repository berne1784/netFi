using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;

public partial class Default3 : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt1 = (new clsProtestosCheques((objGeneral)Session["servidor"])).CargarDatosBancos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbInstitucion.DataTextField = "NOMBRE";
            cmbInstitucion.DataValueField = "CODIGO_BANCO";
            cmbInstitucion.DataSource = dt1.Tables[0];
            cmbInstitucion.DataBind();
            imgProcesar_Click(null, null);
            DataTable dtEst = new DataTable();
            dtEst.Columns.Add("codigo");
            dtEst.Columns.Add("nombre");
            dtEst.Rows.Add("C","CANCELADO");
            dtEst.Rows.Add("P","PENDIENTE");
            dtEst.Rows.Add("E", "ELIMINADO");

            cmbEstado.DataTextField = "nombre";
            cmbEstado.DataValueField = "codigo";
            cmbEstado.DataSource = dtEst;
            cmbEstado.DataBind();
            txtFechaColocacion_CalendarExtender.SelectedDate = System.DateTime.Today;
            ibNuevo_Click(null, null);
        }
    }
    protected void imgProcesar_Click(object sender, ImageClickEventArgs e)
    {
        DataSet dt = (new clsRegistroInversiones((objGeneral)Session["servidor"])).CargaP_LSTREGISTRO_INVERSIONES("", out sError);
        grdRegInverciones.DataSource = dt.Tables[0];
        grdRegInverciones.DataBind();
    }
    protected void grdRegInverciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int rowNum = int.Parse(e.CommandArgument.ToString());
        string sCodigo = ((Label)grdRegInverciones.Rows[rowNum].FindControl("lblCodigo")).Text;
        DataSet dt = (new clsRegistroInversiones((objGeneral)Session["servidor"])).CargaP_LSTREGISTRO_INVERSIONES(sCodigo, out sError);
        txtCodigo.Text = dt.Tables[0].Rows[0]["CODIGO_INVERSION"].ToString();
        txtCapital.Text = dt.Tables[0].Rows[0]["CAPITAL"].ToString();
        txtTasaInt.Text = dt.Tables[0].Rows[0]["TASA_INTERES"].ToString();
        txtProRetInt.Text = dt.Tables[0].Rows[0]["PORCENTAJE_RET_INTERES"].ToString();
        txtDiasPlazo.Text = dt.Tables[0].Rows[0]["DIASPLAZO"].ToString();
        txtTotal.Text = dt.Tables[0].Rows[0]["TOTAL"].ToString();
        //txtFechaColocacion.Text = dt.Tables[0].Rows[0]["FECHA_COLOCACION"].ToString();
        cmbEstado.SelectedValue = dt.Tables[0].Rows[0]["ESTADO"].ToString();
        cmbInstitucion.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString();
        txtFechaVencimiento.Text = dt.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString();
        txtValorInt.Text = dt.Tables[0].Rows[0]["VALOR_INTERES"].ToString();
        txtValorReten.Text = dt.Tables[0].Rows[0]["VALOR_RETENCION"].ToString();
        txtIntDiario.Text = dt.Tables[0].Rows[0]["INTERES_DIARIO"].ToString();
    }
    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        txtCodigo.Text = "NEW";
        txtCapital.Text = "";
        txtTasaInt.Text = "";
        txtProRetInt.Text = "";
        txtDiasPlazo.Text = "";
        txtTotal.Text = "";
        txtFechaColocacion.Text = "";
        cmbEstado.SelectedIndex = 0;
        cmbInstitucion.SelectedIndex = 0;
        txtFechaVencimiento.Text = "";
        txtValorInt.Text = "";
        txtValorReten.Text = "";
        txtIntDiario.Text = "";
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        string sMensaje, sCodDev;
        txtFechaColocacion_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaColocacion.Text);
        DateTime sFechaColocacion = txtFechaColocacion_CalendarExtender.SelectedDate.Value;
        if ((new clsRegistroInversiones((objGeneral)Session["servidor"])).GrabarP_INGREGISTRO_INVERSIONES(txtCodigo.Text, txtCapital.Text, txtTasaInt.Text, txtProRetInt.Text,
                                                                                                        txtDiasPlazo.Text, cmbEstado.SelectedValue, cmbInstitucion.SelectedValue,
                                                                                                        sFechaColocacion.ToString(clsVariables.SFormatoFecha), "GRABAR", out sMensaje,
                                                                                                        out sCodDev, out sError))
        {
            lblMensaje.Text = sMensaje;
            txtCodigo.Text = sCodDev;
            imgProcesar_Click(null, null);
        }
        else
        {
            lblMensaje.Text = sError;
        }
    }
    void Calculos()
    {
        try
        {
            Decimal valorInteres = Math.Round(Convert.ToDecimal(txtCapital.Text) * (Convert.ToDecimal(txtTasaInt.Text) / 100), 2);
            Decimal valorRetencion = Math.Round(valorInteres * (Convert.ToDecimal(txtProRetInt.Text) / 100), 2);
            txtIntDiario.Text = Math.Round((Convert.ToDecimal(txtCapital.Text) * (Convert.ToDecimal(txtTasaInt.Text) / 100 / 360) * Convert.ToDecimal(txtDiasPlazo.Text)), 2).ToString();
            txtTotal.Text = Math.Round((Convert.ToDecimal(txtCapital.Text) + valorInteres - valorRetencion), 2).ToString();
            txtValorInt.Text = valorInteres.ToString();
            txtValorReten.Text = valorRetencion.ToString();
        }
        catch
        {
            txtTotal.Text = "0";
            txtValorInt.Text = "0";
            txtValorReten.Text = "0";
        }
    }
         
    protected void txtCapital_TextChanged(object sender, EventArgs e)
    {
        Calculos();
    }
    protected void txtTasaInt_TextChanged(object sender, EventArgs e)
    {
        Calculos();
    }
    protected void txtProRetInt_TextChanged(object sender, EventArgs e)
    {
        Calculos();
    }
    protected void txtDiasPlazo_TextChanged(object sender, EventArgs e)
    {
        Calculos();
        try
        {
            txtFechaColocacion_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaColocacion.Text);
            DateTime sFechaColocacion = txtFechaColocacion_CalendarExtender.SelectedDate.Value;
            txtFechaVencimiento.Text = sFechaColocacion.AddDays(Convert.ToDouble(txtDiasPlazo.Text)).ToString();
        }
        catch
        {
            txtFechaVencimiento.Text = "";
        }
    }
    protected void txtFechaColocacion_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtFechaColocacion_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaColocacion.Text);
            DateTime sFechaColocacion = txtFechaColocacion_CalendarExtender.SelectedDate.Value;
            txtFechaVencimiento.Text = sFechaColocacion.AddDays(Convert.ToDouble(txtDiasPlazo.Text)).ToString();
        }
        catch
        {
            txtFechaVencimiento.Text = "";
        }
    }
    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        string sMensaje, sCodDev;
        txtFechaColocacion_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaColocacion.Text);
        DateTime sFechaColocacion = txtFechaColocacion_CalendarExtender.SelectedDate.Value;
        if ((new clsRegistroInversiones((objGeneral)Session["servidor"])).GrabarP_INGREGISTRO_INVERSIONES(txtCodigo.Text, txtCapital.Text, txtTasaInt.Text, txtProRetInt.Text,
                                                                                                        txtDiasPlazo.Text, cmbEstado.SelectedValue, cmbInstitucion.SelectedValue,
                                                                                                        sFechaColocacion.ToString(clsVariables.SFormatoFecha), "ELIMINAR", out sMensaje,
                                                                                                        out sCodDev, out sError))
        {
            lblMensaje.Text = sMensaje;
            txtCodigo.Text = sCodDev;
            imgProcesar_Click(null, null);
            ibNuevo_Click(null, null);
        }
        else
        {
            lblMensaje.Text = sError;
        }
    }
}
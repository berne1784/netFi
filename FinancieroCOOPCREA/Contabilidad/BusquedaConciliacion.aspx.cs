using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;

public partial class Contabilidad_BusquedaConciliacion : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    void Buscar()
    {
        try
        {
            DataSet ds = (new clsConciliacionBancaria((objGeneral)Session["servidor"])).ListaConciliacionBancaria(rblTipoBusqueda.SelectedValue,txtCodConciliacion.Text,
                                                                                        txtCodCuenta.Text,txtDescripcionCuenta.Text,TxtFechaInicial.Text,txtFechaFinal.Text,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, 
                                                                                        out sError);
            if (sError.Length == 0)
            {
                grdConciliacion.DataSource = ds.Tables[0];
                grdConciliacion.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCAR INFORMACIÓN");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : BUSCAR INFORMACIÓN");
        }
    }

    protected void grdConciliacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            if (estado == "seleccionar")
            {
                for (int i = 0; i < grdConciliacion.Rows.Count; i++)
                    grdConciliacion.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdConciliacion.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sCodCociliacion = ((Label)grdConciliacion.Rows[rowNum].FindControl("lblNumeroConciliacionGRDCON")).Text;

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodCociliacion + "');</script>", false);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR COBRO FACTURAS");
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConciliacion.Enabled = false;
        txtCodCuenta.Enabled = false;
        btnBusCuenta.Enabled = false;
        txtDescripcionCuenta.Enabled = false;
        pnlFechaIni.Enabled = false;
        pnlFechaFin.Enabled = false;

        txtCodConciliacion.Text = "0";
        txtCodCuenta.Text = null;
        txtDescripcionCuenta.Text = null;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");


        if (rblTipoBusqueda.SelectedValue == "C")
        {
            txtCodConciliacion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "CC")
        {
            txtCodCuenta.Enabled = true;
            btnBusCuenta.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "CDES")
        {
            txtDescripcionCuenta.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "F")
        {
            pnlFechaIni.Enabled = true;
            pnlFechaFin.Enabled = true;
        }
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        Buscar();
    }

    protected void btnBusCuenta_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + "1" + "&textoretorno=hdI";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay()";
        ModalPopupExtender1.OnCancelScript = "Cancelar()";
        ModalPopupExtender1.Show();
    }
}
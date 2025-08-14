using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using SmartXLS;

public partial class Default3 : System.Web.UI.Page
{
    string sError;
    decimal grdTotalD = 0, grdTotalC = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsMonedas((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, "", "", out sError);
            cmbMoneda.DataValueField = "mon_codigo";
            cmbMoneda.DataTextField = "mon_descripcion";
            cmbMoneda.DataSource = dt.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaF_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaI.Attributes.Add("readonly", "readonly");
            txtFechaF.Attributes.Add("readonly", "readonly");
            pnlImprimir.Visible = false;
            pnlVer.Visible = false;
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        lblMensajeMoneda.Text = "";
        DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    txtMoneda.Text, "", "", out sError);
        cmbTipoDocI.DataValueField = "tip_doc_codigo";
        cmbTipoDocI.DataTextField = "tip_doc_descripcion";
        cmbTipoDocI.DataSource = dt.Tables[0];
        cmbTipoDocI.DataBind();

        cmbTipoDocF.DataValueField = "tip_doc_codigo";
        cmbTipoDocF.DataTextField = "tip_doc_descripcion";
        cmbTipoDocF.DataSource = dt.Tables[0];
        cmbTipoDocF.DataBind();
        cmbTipoDocF.SelectedIndex = cmbTipoDocF.Items.Count - 1;

        //ViewState.Add("tipodocumentos", dt.Tables[0]);
        cmbTipoDocI_SelectedIndexChanged(null, null);
        cmbTipoDocF_SelectedIndexChanged(null, null);
        txtTipoDocF_TextChanged(null, null);
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMensajeMoneda.Text = "";
            cmbMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeMoneda.Text = "No Existe la Moneda";
        }
    }
    protected void cmbTipoDocI_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDocI.Text = cmbTipoDocI.SelectedValue.ToString();
    }
    protected void cmbTipoDocF_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDocF.Text = cmbTipoDocF.SelectedValue.ToString();
    }
    protected void txtTipoDocI_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDocI.SelectedValue = txtTipoDocI.Text;
            lblMensajeTipoDocI.Text = "";
            cmbTipoDocI_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeTipoDocI.Text = "No Existe la Tipo Documento";
        }
    }
    protected void txtTipoDocF_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoDocF.SelectedValue = txtTipoDocF.Text;
            lblMensajeTipoDocF.Text = "";
            cmbTipoDocF_SelectedIndexChanged(null, null);
        }
        catch
        {
            lblMensajeTipoDocF.Text = "No Existe la  Tipo Documento";
        }
    }
    protected void cmdVerPantalla_Click(object sender, EventArgs e)
    {
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
        DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;

        string sTGD, sTGC;
        DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosDiarioGeneral(
                            ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                            ((objUsario)Session["usuarios"]).SCodSuc, txtTipoDocI.Text, txtTipoDocF.Text,
                            sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha),
                            optTipos.SelectedValue.ToString(), out sTGD, out sTGC, out sError);

        ViewState.Add("grilla", dt.Tables[1]);
        dtLstDiarioGeneral.DataSource = dt.Tables[0];
        dtLstDiarioGeneral.DataBind();
        lblTotalGD.Text = sTGD;
        lblTotalGC.Text = sTGC;
        pnlVer.Visible = true;
        pnlImprimir.Visible = false;
        lblMensaje.Text = "";
    }
    protected void dtLstDiarioGeneral_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        GridView gridResponses = (GridView)e.Item.FindControl("grdDetalle");
        BindGrid(gridResponses, (string)dtLstDiarioGeneral.DataKeys[e.Item.ItemIndex]); 
    }
    private void BindGrid(GridView GridView, string questionId)
    {
        DataTable dt = (DataTable)ViewState["grilla"];
        EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                    in dt.AsEnumerable()
                                                             where order.Field<string>("COM_NUMERO") == questionId
                                                             select order;
        grdTotalD = 0;
        grdTotalC = 0;
        DataView view = queryAllCustomers.AsDataView();
        GridView.DataSource = view;
        GridView.DataBind();
    }
    protected void grdDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                grdTotalD += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "DEBITO"));

            }
            catch { }
            try
            {
                grdTotalC += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "CREDITO"));
            }
            catch { }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            ((Label)e.Row.FindControl("lblTotalDebito")).Text = grdTotalD.ToString();
            ((Label)e.Row.FindControl("lblTotalCredito")).Text = grdTotalC.ToString();
        }
    }
    protected void cmdPDF_Click(object sender, EventArgs e)
    {
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
        DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;

        IframeImprimir.Attributes["src"] = "printpdf.aspx?pagina=printpdfdiariogeneral.aspx&hoja=H&parametros={tipodoci=" + txtTipoDocI.Text +
                                            "^tipodocf=" + txtTipoDocF.Text + "^fechai=" + sFechaI.ToString(clsVariables.SFormatoFecha) +
                                            "^fechaf=" + sFechaF.ToString(clsVariables.SFormatoFecha) + "^estado=" + optTipos.SelectedValue.ToString() + "}";

        pnlImprimir.Visible = true;
        pnlVer.Visible = false;
    }
    protected void cmdExcel_Click(object sender, EventArgs e)
    {
        txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
        DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
        txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
        DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;

        string sTGD, sTGC;
        DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosDiarioGeneral(
                            ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                            ((objUsario)Session["usuarios"]).SCodSuc, txtTipoDocI.Text, txtTipoDocF.Text,
                            sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha),
                            optTipos.SelectedValue.ToString(), out sTGD, out sTGC, out sError);

        DataTable dtp = new DataTable();
        dtp.Columns.Add("Codigo");
        dtp.Columns.Add("Descripcion");
        dtp.Columns.Add("Concepto");
        dtp.Columns.Add("Debito");
        dtp.Columns.Add("Credito");

       // sTGD = 0; sTGC = 0;
        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
        {
            dtp.Rows.Add("Fecha: " + dt.Tables[0].Rows[i]["COM_FECHA"].ToString(), "", "Comprobante: " + dt.Tables[0].Rows[i]["COM_NUMERO"].ToString(), "", "Estado: " + dt.Tables[0].Rows[i]["COM_ESTADO"].ToString());

            DataTable dt1 = dt.Tables[1];
            EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                        in dt1.AsEnumerable()
                                                                 where order.Field<string>("COM_NUMERO") == dt.Tables[0].Rows[i]["COM_NUMERO"].ToString()
                                                                 select order;

            grdTotalD = 0;
            grdTotalC = 0;
            DataView view = queryAllCustomers.AsDataView();
            dtp.Rows.Add("Codigo", "Descripcion", "Concepto", "Debito", "Credito");
            foreach (DataRowView drv in view)
            {
                try
                {
                    grdTotalD += Convert.ToDecimal(drv["DEBITO"].ToString());
                }
                catch { }
                try
                {
                    grdTotalC += Convert.ToDecimal(drv["CREDITO"].ToString());
                }
                catch { }
                dtp.Rows.Add(drv["CUE_CODIGO"].ToString(),
                                drv["CUE_DESCRIPCION"].ToString(),
                                drv["COM_CONCEPTO"].ToString(),
                                Convert.ToDecimal(drv["DEBITO"].ToString()).ToString("###,###.00"),
                                Convert.ToDecimal(drv["CREDITO"].ToString()).ToString("###,###.00"));
            }
            dtp.Rows.Add("", "", "Totales======>", grdTotalD.ToString("###,###.00"), grdTotalC.ToString("###,###.00"));
            //sTGD += grdTotalD; sTGC += grdTotalC;
            dtp.Rows.Add("", "", "", "", "");
        }
        dtp.Rows.Add("", "", "", "", "");
        dtp.Rows.Add("", "", "", "", "");
        dtp.Rows.Add("", "", "Total======>", sTGD, sTGC);

        WorkBook m_book = new WorkBook();
        m_book.ImportDataTable(dtp, true, 0, 0, -1, -1);
        String file = Server.MapPath("~/xls/Diariogeneral" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xls");
        m_book.write(file);

        Response.Redirect("~/printxls.aspx?archivo=" + file);
        lblMensaje.Text = "";
    }
}
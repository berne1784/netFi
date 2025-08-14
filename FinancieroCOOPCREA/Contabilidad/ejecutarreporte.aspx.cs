using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "R10";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            txtFechaI.Attributes.Add("readonly", "readonly");
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime("January 1, " + ((objUsario)Session["usuarios"]).SCodigoPer);
            txtFecha.Attributes.Add("readonly", "readonly");
            txtFecha_CalendarExtender.SelectedDate = System.DateTime.Today;
            pnlVer.Visible = false;
            pnlImprimir.Visible = false;
        }
    }
    protected void ibBusca_Click(object sender, ImageClickEventArgs e)
    {
        Iframe2.Attributes["src"] = "busquedamanrep.aspx";
        ModalPopupExtender3.Show();
    }
    protected void cmdVerPantalla_Click(object sender, EventArgs e)
    {
        try
        {
            txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
            DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
            string sCodigoSuc = "";
            if (chkConsolidado.Checked)
                sCodigoSuc = "";
            else
                sCodigoSuc = ((objUsario)Session["usuarios"]).SCodSuc;
            DataSet dt = (new clsManteReportes((objGeneral)Session["servidor"])).CargarDatosP_GENERAR_REPORTE(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                        sCodigoSuc, sFechaI.ToString(clsVariables.SFormatoFecha), sFecha.ToString(clsVariables.SFormatoFecha),
                                                        ((objUsario)Session["usuarios"]).SCodigoPer, txtCodigoReporte.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, out sError);
            OKMessageBox1.ShowMessage(sError, "ERROR : GENERAR REPORTE");

            //grdReporteComp.DataSource = dt.Tables[1];
            //grdReporteComp.DataBind();
            string sNumNivel = dt.Tables[0].Compute("max(rep_columna)", "").ToString();
            DataTable dtp = new DataTable();
            dtp.Columns.Add("Cuenta");
            dtp.Columns.Add("Descripcion");
            for (int i = 1; i <= Convert.ToInt32(sNumNivel); i++)
                dtp.Columns.Add("Nivel" + i.ToString());
            DataRow dr;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                dr = dtp.NewRow();
                dr["Cuenta"] = dt.Tables[0].Rows[i]["cue_codigo"].ToString();
                dr["Descripcion"] = dt.Tables[0].Rows[i]["cue_descripcion"].ToString();
                int pp = Convert.ToInt32(dt.Tables[0].Rows[i]["rep_columna"].ToString());
                dr["Nivel" + pp] = dt.Tables[0].Rows[i]["valor"].ToString();
                dtp.Rows.Add(dr);
            }
            grdReporte.DataSource = dtp;
            grdReporte.DataBind();
            pnlVer.Visible = true;
            pnlImprimir.Visible = false;
        }
        catch(Exception ex)
        {
 
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REPORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR REPORTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdPDF_Click(object sender, EventArgs e)
    {
        try
        {
            txtFecha_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFecha.Text);
            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime sFecha = txtFecha_CalendarExtender.SelectedDate.Value;
            DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
            string sCodigoSuc = "";
            if (chkConsolidado.Checked)
                sCodigoSuc = "";
            else
                sCodigoSuc = ((objUsario)Session["usuarios"]).SCodSuc;

            IframeImprimir.Attributes["src"] = "printpdf.aspx?pagina=printpdfejecutarreporte.aspx&hoja=H&parametros={sucursal=" + sCodigoSuc + "^fechainicial=" + sFechaI.ToString(clsVariables.SFormatoFecha) +
                                                                                                "^fechafinal=" + sFecha.ToString(clsVariables.SFormatoFecha) + "^codigoreporte=" + txtCodigoReporte.Text +
                                                                                                "^maquina=" + ((objUsario)Session["usuarios"]).SNombreMaquina + "^reporte=" + "sss" + "}";
            pnlVer.Visible = false;
            pnlImprimir.Visible = true;

        }
        catch
        { }
    }
}
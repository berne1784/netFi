using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class printpdfcomprobantes : System.Web.UI.Page
{
    string sError;
    decimal grdTotalD = 0, grdTotalH = 0;
    decimal grdTotalDP = 0, grdTotalHP = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);

        DataSet dtDatos = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                            sacarEmpresaSusursalAgenciaUsuarioPeriodo(usuario["periodo"], usuario["empresa"], usuario["sucursal"],
                                                                        usuario["agencia"], usuario["usuario"], out sError);
        lblEmpresa.Text = dtDatos.Tables[0].Rows[0]["empresa"].ToString();
        lblAgencia.Text = dtDatos.Tables[0].Rows[0]["agencia"].ToString();

        DataSet dt = (new clsComprobantes(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                        CargarDatos("SOLO", "0", "0", DateTime.Now.ToString(clsVariables.SFormatoFecha),
                                                                        DateTime.Now.ToString(clsVariables.SFormatoFecha), "",
                                                                        usuario["periodo"], usuario["empresa"], usuario["sucursal"], usuario["agencia"],
                                                                        datos["moneda"], datos["numcomprobante"], "-1", "-1", out sError);

        DataTable dtt = new DataTable("Detalle");
        dtt.Columns.Add("Codigo");
        dtt.Columns.Add("Cuenta");
        dtt.Columns.Add("Debe");
        dtt.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), dt.Tables[1].Rows[i]["valor"].ToString(), "");
                }
                else
                {
                    dtt.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), "", dt.Tables[1].Rows[i]["valor"].ToString());
                }
        }

        grdDetalle.DataSource = dtt;
        grdDetalle.DataBind();

        DataTable dttP = new DataTable("DetallePre");
        dttP.Columns.Add("Codigo");
        dttP.Columns.Add("Cuenta");
        dttP.Columns.Add("Comp");
        dttP.Columns.Add("DI");
        dttP.Columns.Add("DG");
        dttP.Columns.Add("Debe");
        dttP.Columns.Add("Haber");

        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (!dt.Tables[1].Rows[i]["codigotipocuenta"].ToString().Equals("3"))
                if (dt.Tables[1].Rows[i]["dc"].ToString().Equals("D"))
                {
                    dttP.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(), 
                                 dt.Tables[1].Rows[i]["c"].ToString(), dt.Tables[1].Rows[i]["dg"].ToString(),dt.Tables[1].Rows[i]["di"].ToString(),
                                 dt.Tables[1].Rows[i]["valor"].ToString(), "");
                }
                else
                {
                    dttP.Rows.Add(dt.Tables[1].Rows[i]["numerocuentaplan"].ToString(), dt.Tables[1].Rows[i]["nombrecuentaplan"].ToString(),
                                 dt.Tables[1].Rows[i]["c"].ToString(), dt.Tables[1].Rows[i]["dg"].ToString(), dt.Tables[1].Rows[i]["di"].ToString(),
                                 "", dt.Tables[1].Rows[i]["valor"].ToString());
                }
        }

        grdPresupuestos.DataSource = dttP;
        grdPresupuestos.DataBind();
        
        //cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["mon_codigo"].ToString();
        //cmbMoneda_SelectedIndexChanged(null, null);
        //cmbTipoDoc.SelectedValue = dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString();
        //cmbTipoDoc_SelectedIndexChanged(null, null);

        DataSet dtTD = (new clsTipoDocumento(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                        CargarDatos(usuario["periodo"], usuario["empresa"], usuario["sucursal"], usuario["agencia"], datos["moneda"], "", "", out sError);

        for (int i = 0; i < dtTD.Tables[0].Rows.Count; i++)
            if (dtTD.Tables[0].Rows[i]["tip_doc_codigo"].ToString().Equals(dt.Tables[0].Rows[0]["tip_doc_codigo"].ToString()))
            {
                lblNumComprobante.Text = dtTD.Tables[0].Rows[i]["tip_doc_descripcion"].ToString();
                break;
            }
        lblNumComprobante.Text += " No: " + dt.Tables[0].Rows[0]["com_numero"].ToString();
        lblFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Day.ToString() + " De " +
                        (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Month) + " De " +
                        Convert.ToDateTime(dt.Tables[0].Rows[0]["com_fecha"].ToString()).Year.ToString();

        //cmdAgregar.Visible = true;
        //cmdGrabar.Visible = true;
        //cmdEliminar.Visible = true;
        //if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("M"))
        //{
        //    lblEstado.Text = "MAYORIZADO";
        //    cmdAgregar.Visible = false;
        //    cmdGrabar.Visible = false;
        //    cmdEliminar.Visible = false;
        //}
        //if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("A"))
        //{
        //    lblEstado.Text = "ANULADO";
        //    cmdAgregar.Visible = false;
        //    cmdGrabar.Visible = false;
        //    cmdEliminar.Visible = false;
        //}
        //if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("P"))
        //    lblEstado.Text = "PENDIENTE";
        //if (dt.Tables[0].Rows[0]["com_estado"].ToString().Equals("I"))
        //    lblEstado.Text = "INCOMPLETO";
        lblConcepto.Text = dt.Tables[0].Rows[0]["com_concepto"].ToString();
        //txtFuente.Text = dt.Tables[0].Rows[0]["com_fuente"].ToString();
        //txtCodigoContabilizado.Text = dt.Tables[0].Rows[0]["com_contabilizado"].ToString();
        //txtNombreContabilizado.Text = dt.Tables[0].Rows[0]["nomcontabilizado"].ToString();
        DataSet dt1 = (new clsAgencias(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                        CargarDatosUsuariosAgencia(usuario["empresa"], usuario["sucursal"], out sError);
        for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
            if (dt1.Tables[1].Rows[i]["codigo_usuario"].ToString().Equals(dt.Tables[0].Rows[0]["com_revisado"].ToString()))
            {
                lblElaborado.Text = dt1.Tables[1].Rows[i]["nombres"].ToString();
                break;
            }

        //cmbRevisado.SelectedValue = dt.Tables[0].Rows[0]["com_revisado"].ToString();
        //cmbRevisado_SelectedIndexChanged(null, null);
        lblBeneficiario.Text = dt.Tables[0].Rows[0]["com_beneficiario"].ToString();
        //txtNumFactura.Text = dt.Tables[0].Rows[0]["com_factura"].ToString();
        //txtCodigoBanco.Text = dt.Tables[0].Rows[0]["ban_codigo"].ToString();
        lblBanco.Text = dt.Tables[0].Rows[0]["nombanco"].ToString();
        lblCheque.Text = dt.Tables[0].Rows[0]["com_cheque"].ToString();
        lblCuenta.Text = dt.Tables[0].Rows[0]["cue_numero"].ToString();
        lblFechaImp.Text = DateTime.Now.Day.ToString() + " De " + (new clsComun()).DevolverMes(DateTime.Now.Month) + " De " + DateTime.Now.Year.ToString() + " " +
                            DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString() + ":" + DateTime.Now.Second.ToString();
        //txtClienteProveedor.Text = dt.Tables[0].Rows[0]["com_cliprov"].ToString();
        //dtDatos.detalleTransaccionesDataTable dtDetalle = new dtDatos.detalleTransaccionesDataTable();
        //dtDetalle.Merge(dt.Tables[1]);
        //grdDetalle.DataSource = dtDetalle;
        //grdDetalle.DataBind();
        //ViewState.Add("detalle", dtDetalle);
        //decimal dD = 0, dC = 0;
        //decimal dCom = 0, dDG = 0, dDI = 0;
        //for (int i = 0; i < dtDetalle.Rows.Count; i++)
        //{
        //    if (dtDetalle.Rows[i]["DC"].ToString().Equals("D"))
        //        dD += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        //    else
        //        dC += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());

        //    if (dtDetalle.Rows[i]["C"].ToString().Equals("S"))
        //        dCom += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        //    if (dtDetalle.Rows[i]["DG"].ToString().Equals("S"))
        //        dDG += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        //    if (dtDetalle.Rows[i]["DI"].ToString().Equals("S"))
        //        dDI += Convert.ToDecimal(dtDetalle.Rows[i]["valor"].ToString());
        //}
        //txtDebito.Text = dD.ToString();
        //txtCredito.Text = dC.ToString();
        //txtDiferencia.Text = (dD - dC).ToString();
        //txtComprometivo.Text = dCom.ToString();
        //txtDevengadoG.Text = dDG.ToString();
        //txtDevengadoI.Text = dDI.ToString();
        //txtConcepto.Text = txtConceptoCabecera.Text;
        //lblNumReteComp.Text = "";
        //cmdImprimir.Visible = true;
        //if (dt.Tables[0].Rows[0]["retencion"].ToString().Equals("1"))
        //{
        //    cmdVerRetencion.Visible = true;
        //    lblNumReteComp.Visible = true;
        //    lblNumReteComp.Text = "Tiene " + dt.Tables[0].Rows[0]["numretencion"].ToString() + " Reten";
        //}
        //else
        //{
        //    cmdVerRetencion.Visible = false;
        //    lblNumReteComp.Visible = false;
        //}

    }
    protected void grdDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                grdTotalD += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Debe"));
            }
            catch { }
            try
            {
                grdTotalH += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Haber"));
            }
            catch { }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            ((Label)e.Row.FindControl("lblTotalD")).Text = grdTotalD.ToString();
            ((Label)e.Row.FindControl("lblTotalH")).Text = grdTotalH.ToString();
        }
    }
    protected void grdPresupuestos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                grdTotalDP += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Debe"));
            }
            catch { }
            try
            {
                grdTotalHP += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Haber"));
            }
            catch { }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            ((Label)e.Row.FindControl("lblTotalD")).Text = grdTotalDP.ToString();
            ((Label)e.Row.FindControl("lblTotalH")).Text = grdTotalHP.ToString();
        }
    }
}
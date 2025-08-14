using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Contabilidad_printpdfdiariogeneral : System.Web.UI.Page
{
    string sError;
    decimal grdTotalD = 0, grdTotalC = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);

        DataSet dtDatos = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                            sacarEmpresaSusursalAgenciaUsuarioPeriodo(usuario["periodo"], usuario["empresa"], usuario["sucursal"],
                                                                        usuario["agencia"], usuario["usuario"], out sError);
        lblEmpresa.Text = dtDatos.Tables[0].Rows[0]["empresa"].ToString();
        lblSucursal.Text = dtDatos.Tables[0].Rows[0]["sucursal"].ToString();
        lblFecha.Text = "DIARIO GENERAL " + datos["fechai"] + " AL " + datos["fechaf"];


        string sTGD, sTGC;
        DataSet dt = (new clsReportes(servidor["User"], servidor["Pass"], servidor["DataBase"])).CargarDatosDiarioGeneral(
                            usuario["periodo"], usuario["empresa"], usuario["sucursal"], datos["tipodoci"], datos["tipodocf"],
                            datos["fechai"], datos["fechaf"], datos["estado"], out sTGD, out sTGC, out sError);

        ViewState.Add("grilla1", dt.Tables[1]);
        dtLstDiarioGeneral.DataSource = dt.Tables[0];
        dtLstDiarioGeneral.DataBind();
        lblTotalGD.Text = sTGD;
        lblTotalGC.Text = sTGC;
    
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
    protected void dtLstDiarioGeneral_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        GridView gridResponses = (GridView)e.Item.FindControl("grdDetalle");
        BindGrid(gridResponses, (string)dtLstDiarioGeneral.DataKeys[e.Item.ItemIndex]); 
    }
    private void BindGrid(GridView GridView, string questionId)
    {
        DataTable dt = (DataTable)ViewState["grilla1"];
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

}
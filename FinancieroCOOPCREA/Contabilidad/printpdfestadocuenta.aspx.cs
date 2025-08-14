using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Contabilidad_printpdfestadocuenta : System.Web.UI.Page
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
        lblSucursal.Text = datos["consolidado"].ToString().Equals("N") ? dtDatos.Tables[0].Rows[0]["sucursal"].ToString() : "Consolidado";
        lblFecha.Text = "ESTADO CUENTA " + datos["fechainicial"] + " AL " + datos["fechafinal"];

        lblMensaje.Text = "";

        DataSet dt = (new clsReportes(servidor["User"], servidor["Pass"], servidor["DataBase"])).CargarDatosEstadoCuenta(usuario["empresa"], usuario["sucursal"],
                                                    usuario["usuario"], datos["ctaincial"], datos["ctafinal"], datos["estado"], datos["fechainicial"], datos["fechafinal"], 
                                                    usuario["periodo"],datos["consolidado"], out sError);

        ViewState.Add("grilla", dt.Tables[1]);
        dtlEstadoCta.DataSource = dt.Tables[0];
        dtlEstadoCta.DataBind();

    }

    protected void dtlEstadoCta_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        GridView gridResponses = (GridView)e.Item.FindControl("grdEstadoCta");
        BindGrid(gridResponses, (string)dtlEstadoCta.DataKeys[e.Item.ItemIndex]);
    }
    private void BindGrid(GridView GridView, string questionId)
    {
        DataTable dt = (DataTable)ViewState["grilla"];
        EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                    in dt.AsEnumerable()
                                                             where order.Field<string>("cue_codigo") == questionId
                                                             select order;

        grdTotalD = 0;
        grdTotalC = 0;
        DataView view = queryAllCustomers.AsDataView();
        GridView.DataSource = view;
        GridView.DataBind();
    }
    protected void grdBalance_RowDataBound(object sender, GridViewRowEventArgs e)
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


}
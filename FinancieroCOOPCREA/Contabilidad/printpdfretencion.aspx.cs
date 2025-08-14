using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class printpdfretencion : System.Web.UI.Page
{
    string sError;
    decimal grdTotal = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);


        DataSet dt = (new clsComprobantes(servidor["User"], servidor["Pass"],servidor["DataBase"])).
                                        CargarDatosRetencion(usuario["periodo"], usuario["empresa"], usuario["sucursal"], usuario["agencia"],
                                                             datos["moneda"], datos["numcomprobante"], datos["numretencion"], out sError);

        grdDetalleRet.DataSource = dt.Tables[1];
        grdDetalleRet.DataBind();
        lblNumReteDoc.Text = dt.Tables[0].Rows[0]["numero_retencion_documento"].ToString();
        lblCedulaRuc.Text = dt.Tables[0].Rows[0]["ret_identif"].ToString();
        DataSet dt2 = (new clsTipoComprobante(servidor["User"], servidor["Pass"], servidor["DataBase"])).CargarDatosTipoComprobantes("", "", out sError);
        for (int i = 0; i < dt2.Tables[0].Rows.Count; i++)
            if (dt2.Tables[0].Rows[i]["codigo_tipo_comprobante"].ToString().Equals(dt.Tables[0].Rows[0]["ret_tipfacliqnot"].ToString()))
        lblFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["ret_fecha"].ToString()).Day.ToString() + " de " +
                    (new clsComun()).DevolverMes(Convert.ToDateTime(dt.Tables[0].Rows[0]["ret_fecha"].ToString()).Month) + " de " +
                    Convert.ToDateTime(dt.Tables[0].Rows[0]["ret_fecha"].ToString()).Year.ToString();
        lblRazonSocial.Text = dt.Tables[0].Rows[0]["ret_razsoc"].ToString();
        lblTelefono.Text = dt.Tables[0].Rows[0]["ret_telefono"].ToString();
    }

    protected void grdDetalleRet_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                grdTotal += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Valor"));
            }
            catch { }
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            ((Label)e.Row.FindControl("lblValorTotal")).Text = grdTotal.ToString();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Contabilidad_printpdfbalancecomprobacion : System.Web.UI.Page
{
    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);

        DataSet dtDatos = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                            sacarEmpresaSusursalAgenciaUsuarioPeriodo(usuario["periodo"], usuario["empresa"], usuario["sucursal"],
                                                                        usuario["agencia"], usuario["usuario"], out sError);
        lblEmpresa.Text = dtDatos.Tables[0].Rows[0]["empresa"].ToString();
        lblSucursal.Text = datos["sucursal"].ToString().Length == 0 ? "Consolidado" : dtDatos.Tables[0].Rows[0]["sucursal"].ToString();
        lblFecha.Text = "BALANCE DE COMPROBACION " + datos["fechainicial"] + " AL " + datos["fechafinal"];

        lblMensaje.Text = "";
        DataSet dt = (new clsReportes(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                            CargarDatosBalaceComprobacion(datos["ctaincial"], datos["ctafinal"], datos["fechainicial"], datos["fechafinal"], datos["nivel"],
                                                            usuario["periodo"], usuario["empresa"], datos["sucursal"], usuario["usuario"], datos["maquina"],
                                                            datos["solomovimientos"], datos["saldoceros"], out sError);

        grdBalance.DataSource = dt.Tables[0];
        grdBalance.DataBind();

        lblSalAntDeudor.Text   = Convert.ToDecimal(dt.Tables[1].Rows[0]["TOTAL_SID"].ToString()).ToString("###,###.00");
        lblSalAntAcredor.Text  = Convert.ToDecimal(dt.Tables[1].Rows[0]["TOTAL_SIA"].ToString()).ToString("###,###.00");
        lblMovPerDebitos.Text  = Convert.ToDecimal(dt.Tables[1].Rows[0]["TOTAL_MOV_DEBITOS"].ToString()).ToString("###,###.00");
        lblMovPerCreditos.Text = Convert.ToDecimal(dt.Tables[1].Rows[0]["TOTAL_CREDITOS"].ToString()).ToString("###,###.00");
        lblSaldosDeudor.Text   = Convert.ToDecimal(dt.Tables[1].Rows[0]["TOTAL_SALDO_DEUDOR"].ToString()).ToString("###,###.00");
        lblSaldosAcredor.Text  = Convert.ToDecimal(dt.Tables[1].Rows[0]["TOTAL_SALDO_ACREEDOR"].ToString()).ToString("###,###.00");

    }
}
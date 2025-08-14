using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class printpdfplancuentas : System.Web.UI.Page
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
        DataSet dt = (new clsPlanCuentas(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                        CargarDatosPlancuentasNormal(usuario["periodo"], usuario["empresa"], usuario["sucursal"], "", 
                                    datos["tip_cue_codigo"], datos["NumCuentaBus"],datos["NombreCuentaBus"], "T", out sError);
        grdDatos.DataSource = dt.Tables[0];
        grdDatos.DataBind();
    }
}
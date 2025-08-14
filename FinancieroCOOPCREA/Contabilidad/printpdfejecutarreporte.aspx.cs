using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Contabilidad_printpdfejecutarreporte : System.Web.UI.Page
{
    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
            Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
            Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);

            DataSet dtDatos = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                                sacarEmpresaSusursalAgenciaUsuarioPeriodo(usuario["periodo"], usuario["empresa"], usuario["sucursal"],
                                                                            usuario["agencia"], usuario["usuario"], out sError);
            lblEmpresa.Text = dtDatos.Tables[0].Rows[0]["empresa"].ToString();
            lblSucursal.Text = datos["sucursal"].ToString().Length == 0 ? "Consolidado" : dtDatos.Tables[0].Rows[0]["sucursal"].ToString();

            lblMensaje.Text = "";


            DataSet dt = (new clsManteReportes(servidor["User"], servidor["Pass"], servidor["DataBase"])).
                            CargarDatosP_GENERAR_REPORTE(usuario["empresa"], datos["sucursal"], datos["fechainicial"], datos["fechafinal"],
                                                        usuario["periodo"], datos["codigoreporte"], usuario["usuario"], datos["maquina"], out sError);

            lblFecha.Text = dt.Tables[1].Rows[0]["REP_DESCRIPCION"].ToString() + "  " + datos["fechainicial"] + " AL " + datos["fechafinal"];
            lblMensaje.Text = sError;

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
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }

    }
}
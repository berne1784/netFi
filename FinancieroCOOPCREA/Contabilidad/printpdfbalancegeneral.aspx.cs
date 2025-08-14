using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class Contabilidad_printpdfbalancegeneral : System.Web.UI.Page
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

        lblEmpresa.Text =dtDatos.Tables[0].Rows[0]["empresa"].ToString();
        lblSucursal.Text = datos["sucursal"].ToString().Length == 0 ? "Consolidado" : dtDatos.Tables[0].Rows[0]["sucursal"].ToString();
        lblFecha.Text = lblFecha.Text = "BALANCE GENERAL" + datos["fechainicial"] + " AL " + datos["fechafinal"];
        
        try
        {
            string sNumNivel;
            lblMensaje.Text = "";
            DataSet dt = (new clsReportes(servidor["User"], servidor["Pass"], servidor["DataBase"])).CargarDatosBGBR(datos["mes"], datos["ctaincial"], datos["ctafinal"], datos["fechainicial"], datos["fechafinal"],
                                                                                            datos["nivel"], usuario["periodo"], usuario["empresa"], datos["sucursal"], usuario["usuario"], datos["maquina"], datos["excluir"],
                                                                                            "BG", datos["saldoceros"], datos["solomovimientos"], out sNumNivel, out sError);

            DataTable dtp = new DataTable();
            dtp.Columns.Add("Cuenta");
            dtp.Columns.Add("Descripcion");
            for (int i = Convert.ToInt32(6); i > 0; i--)
                dtp.Columns.Add("Nivel" + i.ToString());


            DataRow dr;
            Boolean ban = true;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                if (!dt.Tables[0].Rows[i]["tipo"].ToString().Equals("99") && dt.Tables[0].Rows[i]["tipo"].ToString().Length > 0)
                {
                    if (ban)
                    {
                        //dtp.R.Add("Cuenta");
                        dr = dtp.NewRow();
                        dr["Cuenta"] = "    ";
                        dr["Descripcion"] = "   ";
                        dtp.Rows.Add(dr);
                        ban = false;
                    }
                    dr = dtp.NewRow();
                    dr["Cuenta"] = dt.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString();
                    dr["Descripcion"] = dt.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                    if (dt.Tables[0].Rows[i]["NIVEL"].ToString().Trim().Length > 0)
                    {
                        int pp = Convert.ToInt32(dt.Tables[0].Rows[i]["NIVEL"].ToString());
                        dr["Nivel" + pp] = dt.Tables[0].Rows[i]["TOTAL"].ToString();
                    }

                    if (i == dt.Tables[0].Rows.Count - 1)
                        break;

                    dtp.Rows.Add(dr);

                    if (Convert.ToInt32(dt.Tables[0].Rows[i]["tipo"].ToString()) != Convert.ToInt32(dt.Tables[0].Rows[i + 1]["tipo"].ToString()))
                    {
                        for (int j = dt.Tables[0].Rows.Count - 1; j >= 0; j--)
                        {
                            if (dt.Tables[0].Rows[j]["tipo"].ToString().Equals("99"))
                            {
                                int largo = dt.Tables[0].Rows[i]["tipo"].ToString().Length;
                                if (dt.Tables[0].Rows[j]["CODIGO_CUENTA"].ToString().Substring(dt.Tables[0].Rows[j]["CODIGO_CUENTA"].ToString().Length - largo, largo).
                                    Equals(dt.Tables[0].Rows[i]["tipo"].ToString()))
                                {
                                    dr = dtp.NewRow();
                                    dr["Cuenta"] = " ";
                                    dr["Descripcion"] = dt.Tables[0].Rows[j]["DESCRIPCION"].ToString();
                                    dr["Nivel1"] = dt.Tables[0].Rows[j]["TOTAL"].ToString();
                                    dtp.Rows.Add(dr);
                                    dr = dtp.NewRow();
                                    dr["Cuenta"] = "";
                                    dtp.Rows.Add(dr);
                                    ban = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            dr = dtp.NewRow();
            dr["Cuenta"] = "  ";
            dr["Descripcion"] = dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["DESCRIPCION"].ToString();
            dr["Nivel1"] = dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["TOTAL"].ToString();
            dtp.Rows.Add(dr);

            dr = dtp.NewRow();
            dr["Cuenta"] = "  ";
            dr["Descripcion"] = "TOTAL GENERAL";

            decimal activo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 4]["TOTAL"].ToString());
            decimal pasivo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 3]["TOTAL"].ToString());
            decimal patrimonio = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 2]["TOTAL"].ToString());
            decimal res_operativo = Convert.ToDecimal(dt.Tables[0].Rows[dt.Tables[0].Rows.Count - 1]["TOTAL"].ToString());

            if (res_operativo > 0)   
            {
                dr["Nivel1"] = (pasivo + patrimonio - Math.Abs(res_operativo)).ToString("###,###.00");

            }
            else
            {
                dr["Nivel1"] = (pasivo + patrimonio + Math.Abs(res_operativo)).ToString("###,###.00");

            }

            dtp.Rows.Add(dr);
            grdBalance.ShowHeader = false;
            for (int i = grdBalance.Columns.Count - Convert.ToInt32(sNumNivel)-2; i >= 6 - Convert.ToInt32(sNumNivel); i--)
                grdBalance.Columns[i+1].Visible = false;
            grdBalance.DataSource = dtp;
            grdBalance.DataBind();

            string myVirtualPath = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + HttpContext.Current.Request.ApplicationPath;
            
            //Image1.ImageUrl = myVirtualPath + "/imagenes/lineahorizontal.jpg";
 //           Image2.ImageUrl = myVirtualPath + "/imagenes/lineahorizontal.jpg";
   //         Image3.ImageUrl = myVirtualPath + "/imagenes/lineahorizontal.jpg";
            
            //grdBalance0.DataSource = dt.Tables[0];
            //grdBalance0.DataBind();
            lblMensaje.Text = "";
        }
        catch (Exception ee)
        {
            lblMensaje.Text = sError + "  " + ee.Message;
        }
    }

    protected void grdBalance_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.Cells[0].Text.ToString().Equals("Codigo"))
            {
                e.Row.Font.Bold = true;
                e.Row.Font.Size = FontUnit.XXSmall;
            }
            if (e.Row.Cells[0].Text.ToString().Trim().Length == 0)
            {
                //e.Row.BackColor = System.Drawing.Color.Cyan;
                e.Row.Font.Bold = true;
                e.Row.Font.Size = FontUnit.XXSmall;
            }
            //grdBalance.Columns[1].ItemStyle.Width = 10;
        }
    }

}
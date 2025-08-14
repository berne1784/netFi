using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;

public partial class printpdfaperturacaja : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "printpdfaperturacaja";
    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);

        //DataSet dtDatos = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).
        //                    sacarEmpresaSusursalAgenciaUsuarioPeriodo(usuario["periodo"], usuario["empresa"], usuario["sucursal"],
        //                                                                usuario["agencia"], usuario["usuario"], out sError);

        

        //DataSet dt = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).CargarImpresionApertura(usuario["empresa"],
        //                                                           datos["moneda"], usuario["sucursal"], usuario["agencia"], usuario["usuario"],
        //                                                           datos["numapertura"], datos["fecha"], out sError);


        try
        {
            DataSet ds = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).p_busqueda_cierre_caja(datos["empresa"], datos["codApert"], datos["codCierre"], out sError);

            if (ds.Tables[0].Rows.Count == 0)
                return;

            Label1.Text = ds.Tables[0].Rows[0][0].ToString();
            Label2.Text = ds.Tables[0].Rows[1][0].ToString();
            Label3.Text = ds.Tables[0].Rows[2][0].ToString();
            Label4.Text = ds.Tables[0].Rows[3][0].ToString();
            Label5.Text = ds.Tables[0].Rows[4][0].ToString();
            Label6.Text = ds.Tables[0].Rows[5][0].ToString();
            Label7.Text = ds.Tables[0].Rows[6][0].ToString();
            Label8.Text = ds.Tables[0].Rows[7][0].ToString();

            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn(" ", typeof(string)));
            dt.Columns.Add(new DataColumn("Efectivo", typeof(string)));
            dt.Columns.Add(new DataColumn("Cheque", typeof(string)));
            dt.Columns.Add(new DataColumn("Total", typeof(string)));

            int i = 10;
            int j = 0;

            List<string> L = new List<string>();
            bool b = true;

            while (b)
            {
                if (i >= ds.Tables[0].Rows.Count)
                {
                    i = j;
                    break;
                }

                if (ds.Tables[0].Rows[i][0].ToString().Trim().ToUpper().IndexOf("EGRESOS")>-1)
                {
                    break;
                }
                else
                {
                    L = sith(ds.Tables[0].Rows[i][0].ToString());
                    if (L.Count == 4)
                    {
                        dr = dt.NewRow();
                        dr[" "] = L[0].ToString();
                        dr["Efectivo"] = L[1].ToString();
                        dr["Cheque"] = L[2].ToString();
                        dr["Total"] = L[3].ToString();
                        dt.Rows.Add(dr);
                        j = i;
                    }
                }
                i++;
            }

            GridView1.DataSource = dt;
            GridView1.DataBind();

            Label9.Text = "EGRESOS";
            dt.Rows.Clear();

            while (b)
            {
                if (i >= ds.Tables[0].Rows.Count)
                {
                    i = j;
                    break;
                }

                L = sith(ds.Tables[0].Rows[i][0].ToString());

                if (L.Count==3)
                    L.Add(" ");

                if (L.Count == 4)
                {
                    dr = dt.NewRow();
                    dr[" "] = L[0].ToString();
                    dr["Efectivo"] = L[1].ToString();
                    dr["Cheque"] = L[2].ToString();
                    dr["Total"] = L[3].ToString();
                    dt.Rows.Add(dr);
                    j = i;

                    if (L[0].ToString().Trim().Equals("Sobrante Faltante :"))
                    {
                        b = false;
                        break;                       
                    }
                }            
               
                i++;
            }

            GridView2.DataSource = dt;
            GridView2.DataBind();

           

            i = i + 7;
            Label12.Text = ds.Tables[0].Rows[i][0].ToString();//obsevaciones

            Label13.Text = "DESGLOSE EFECTIVO ARQUEO";

            dt = new DataTable();
            dr = null;
            dt.Columns.Add(new DataColumn("Denominacion", typeof(string)));
            dt.Columns.Add(new DataColumn("Cantidad", typeof(string)));
            dt.Columns.Add(new DataColumn("Valor", typeof(string)));
            b = true;

            while (b)
            {
                if (i >= ds.Tables[0].Rows.Count)
                {
                    i = j;
                    break;
                }

                if (ds.Tables[0].Rows[i][0].ToString().ToUpper().Equals("DESGLOSE CHEQUES ARQUEO"))
                {
                    break;
                }
                else
                {
                    L = sith(ds.Tables[0].Rows[i][0].ToString());

                    try
                    {
                        if (L[0].IndexOf("Arqueo")>0)
                        {
                            if (L.Count == 2)
                            {
                                L.Insert(1, "0");
                            }
                        }
                    }
                    catch { }

                    if (L.Count == 3)
                    {
                        dr = dt.NewRow();
                        dr["Denominacion"] = L[0].ToString();
                        dr["Cantidad"] = L[1].ToString();
                        dr["Valor"] = L[2].ToString();
                        j = i;
                        dt.Rows.Add(dr);
                    }
                }

                i++;
            }

            GridView3.DataSource = dt;
            GridView3.DataBind();

            Label14.Text = "DESGLOSE CHEQUES ARQUEO";
            b = true;
            dt = new DataTable();
            dr = null;
            dt.Columns.Add(new DataColumn(" ", typeof(string)));
            dt.Columns.Add(new DataColumn("Efectivo", typeof(string)));
            dt.Columns.Add(new DataColumn("Cheque", typeof(string)));
            dt.Columns.Add(new DataColumn("Total", typeof(string)));

            while (b)
            {
                if (i >= ds.Tables[0].Rows.Count)
                {
                    i = j;
                    break;
                }

                if (ds.Tables[0].Rows[i][0].ToString().IndexOf("Elaborado") > 0)
                {
                    break;
                }
                else
                {
                    L = sith(ds.Tables[0].Rows[i][0].ToString());

                    if (L.Count == 2 && L[0].IndexOf("Cheques")>0)
                    {
                        L.Add(" ");
                        L.Add(" ");
                    }

                    if (L.Count == 4)
                    {
                        dr = dt.NewRow();
                        dr[" "] = L[0].ToString();
                        dr["Efectivo"] = L[1].ToString();
                        dr["Cheque"] = L[2].ToString();
                        dr["Total"] = L[3].ToString();
                        dt.Rows.Add(dr);
                        j = i;
                    }
                }

                i++;
            }

            GridView4.DataSource = dt;
            GridView4.DataBind();

            //Label10.Text = "                                 ______________________          ______________________";
            //Label11.Text = "                                       Elaborado                       Revisado";





            //List<string> L = new List<string>();
            //for (int i = 12; i < ds.Tables[0].Rows.Count; i++)
            //{
            //    if (ds.Tables[0].Rows[i][0].ToString().Equals("   ----------------------------------------------------------------------------"))
            //        break;
            //    else
            //    {
            //        L = sith(ds.Tables[0].Rows[i][0].ToString());
            //        if (L.Count < 4)
            //        {
            //            sig = i;
            //            break;
            //        }
            //        dr = dt.NewRow();
            //        dr[" "] = L[0].ToString();
            //        dr["Efectivo"] = L[1].ToString();
            //        dr["Cheque"] = L[2].ToString();
            //        dr["Total"] = L[3].ToString();
            //        dt.Rows.Add(dr);
            //    }
            //}

            //GridView1.DataSource = dt;
            //GridView1.DataBind();

         

            //dt.Rows.Clear();

            //for (int i = sig + 3; i < ds.Tables[0].Rows.Count; i++)
            //{
            //    if (ds.Tables[0].Rows[i][0].ToString().Equals("   ----------------------------------------------------------------------------"))
            //        break;
            //    else
            //    {
            //        L = sith(ds.Tables[0].Rows[i][0].ToString());
            //        if (L.Count < 4)
            //        {
            //            sig = i;
            //            break;
            //        }
            //        dr = dt.NewRow();
            //        dr[" "] = L[0].ToString();
            //        dr["Efectivo"] = L[1].ToString();
            //        dr["Cheque"] = L[2].ToString();
            //        dr["Total"] = L[3].ToString();
            //        dt.Rows.Add(dr);
            //    }
            //}

            //GridView2.DataSource = dt;
            //GridView2.DataBind();

            //Label10.Text = ds.Tables[0].Rows[sig + 1][0].ToString();

            //dt.Rows.Clear();

            //for (int i = sig + 5; i < ds.Tables[0].Rows.Count; i++)
            //{
            //    if (ds.Tables[0].Rows[i][0].ToString().Equals("   ----------------------------------------------------------------------------"))
            //        break;
            //    else
            //    {
            //        L = sith(ds.Tables[0].Rows[i][0].ToString());
            //        if (L.Count < 4)
            //        {
            //            sig = i;
            //            break;
            //        }
            //        dr = dt.NewRow();
            //        dr[" "] = L[0].ToString();
            //        dr["Efectivo"] = L[1].ToString();
            //        dr["Cheque"] = L[2].ToString();
            //        dr["Total"] = L[3].ToString();
            //        dt.Rows.Add(dr);
            //    }
            //}

            //GridView3.DataSource = dt;
            //GridView3.DataBind();

            //Label9.Text = "++FIN++";







            //grdCuerpo.DataSource = ds.Tables[0];
            //grdCuerpo.DataBind();
            //lblMensa.Text = "";
        }
        catch(Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA CIERRE CAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensa.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : BUSQUEDA CIERRE CAJA "+ex.Message;

                return;
            }
            else
            {

                lblMensa.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
     

    }

    public List<string> sith(string todo)
    {
        
        List<string> L = new List<string>();
        while (true)
        {
            int i = todo.IndexOf("  ");
            if (i < 0)
            {
                L.Add(todo);
                break;
            }
            else
            {
                string s = todo.Remove(i, todo.Length - i);
                L.Add(s);
                todo = todo.Remove(0, i + 1);
                if (todo.Length == 0)
                    break;
            }
        }

        bool b = true;

        while (b)
        {
            b = false;
            for (int i = 0; i < L.Count; i++)
            {                
                string s = L[i];
                if (s.Equals("") || s.Trim().Length < 2 || s.Equals(" "))
                {
                    L.RemoveAt(i);
                    b = true;
                }
            }
            b = b;
        }

        return L;
    }
}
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

public partial class printpdfInfoSocios : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "printpdfInfoSocios";
    protected void Page_Load(object sender, EventArgs e)
    {
        Dictionary<String, String> datos = (new clsComun()).convertToMap(Request["parametros"]);
        Dictionary<String, String> servidor = (new clsComun()).convertToMap(Request["servidor"]);
        Dictionary<String, String> usuario = (new clsComun()).convertToMap(Request["usuario"]);
        
        try
        {
            //DataSet ds = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).p_busqueda_cierre_caja(datos["empresa"], datos["codApert"], datos["codCierre"], out sError);
          

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            r2d2 r = new r2d2();

            DataSet dti, dtj;
            dtj = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).p_obtiene_socios_gen(datos["codSocio"], usuario["empresa"], out sError);

            if (dtj.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1"))//natural
            {
                ttoraxJ.Visible = false;
                ttorax.Visible = true;
                dti = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).p_bsolingre_natural(datos["codSocio"], usuario["empresa"], out sError);
                
                Label0.Text = datos["NomEmpresa"];
                Label1.Text = datos["codSocio"];
                Label2.Text = Label1.Text;
                Label3.Text = Label2.Text;
                Label4.Text = dtj.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                Label5.Text = "NATURAL";
                Label6.Text = datos["nomSuc"];
                Label7.Text = datos["nomAge"];
                Label8.Text = r.chew(dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString());

                if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("1") || dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("5"))
                {
                    Label27.Text = "Conyuge:";
                    Label9.Text = r.chew(dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString() + " " + dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString());
                }
                else
                {
                    Label27.Text = "Representante:";
                    Label9.Text = r.chew(dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_REPRES"].ToString() + " " + dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_REPRES"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRES_REPRESENTANTE"].ToString());
                }

                if (dtj.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Equals("C"))
                {
                    Label10.Text = "CEDULA";
                }
                else
                    if (dtj.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Equals("R"))
                    {
                        Label10.Text = "RUC";
                    }
                    else
                        if (dtj.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Equals("E"))
                        {
                            Label10.Text = "EXTRANJERO";
                        }
                        else
                            if (dtj.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Equals("P"))
                            {
                                Label10.Text = "PASAPORTE";
                            }
                            else
                                if (dtj.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Equals("S"))
                                {
                                    Label10.Text = "SOAT";
                                }
                                else
                                    if (dtj.Tables[0].Rows[0]["SING_TIPO_ID"].ToString().Equals("N"))
                                    {
                                        Label10.Text = "NO ID.";
                                    }
               
                Label11.Text = datos["ID"];
                Label12.Text = r.chew(datos["naci"]);

                if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("1"))
                {
                    Label14.Text = "CASADO(A)";
                }
                else
                    if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("2"))
                    {
                        Label14.Text = "SOLTERO(A)";
                    }
                    else
                        if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("3"))
                        {
                            Label14.Text = "VIUDO(A)";
                        }
                        else
                            if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("4"))
                            {
                                Label14.Text = "DIVORCIADO(A)";
                            }
                            else
                                if (dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Equals("5"))
                                {
                                    Label14.Text = "UNION LIBRE";
                                }


                Label15.Text = dti.Tables[0].Rows[0]["SING_SEXO"].ToString();
                Label16.Text = r.chew(datos["ocupa"]);
                Label17.Text = r.chew(datos["prof"]);
                Label18.Text = r.chew(datos["domicilio"]);
                Label19.Text = r.chew(datos["sector"]);
                Label20.Text = r.chew(datos["calles"]);
                Label21.Text = datos["telef"];
                Label22.Text = datos["cel"];
                Label24.Text = Label0.Text;
                Label25.Text = Label8.Text;
                Label26.Text = r.chew(datos["fec"]);


            }
            else 
                if (dtj.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2"))//juridica
                {
                    ttoraxJ.Visible = true;
                    ttorax.Visible = false;
                    dti = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).p_bsolingre_juridica(datos["codSocio"], usuario["empresa"], out sError);

                    Label0.Text = datos["NomEmpresa"];
                    Label1.Text = datos["codSocio"];
                    Label2_.Text = Label1.Text;
                    Label3_.Text = Label2.Text;
                    Label4_.Text = dtj.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                    Label5_.Text = "JURIDICA";
                    Label6_.Text = datos["nomSuc"];
                    Label7_.Text = datos["nomAge"];
                    Label8_.Text = r.chew(dti.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString());
                               
                    Label9_.Text = r.chew(dti.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString());

                    Label10_.Text = "RUC";
                
                    Label11_.Text = datos["ID"];              
                    Label16.Text = r.chew(datos["ocupa"]);
                    Label17.Text = r.chew(datos["prof"]);
                    Label18.Text = r.chew(datos["domicilio"]);
                    Label19.Text = r.chew(datos["sector"]);
                    Label20.Text = r.chew(datos["calles"]);
                    Label21.Text = datos["telef"];
                    Label22.Text = datos["cel"];
                    Label24.Text = Label0.Text;
                    Label25.Text = Label8.Text;
                    Label26.Text = r.chew(datos["fec"]);
                }
                 else 
                    if (dtj.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3"))//Patrono
                    {
                        ttoraxJ.Visible = true;
                        ttorax.Visible = false;
                        dti = (new clsImpresiones(servidor["User"], servidor["Pass"], servidor["DataBase"])).p_bsolingre_juridica(datos["codSocio"], usuario["empresa"], out sError);

                        Label0.Text = datos["NomEmpresa"];
                        Label1.Text = datos["codSocio"];
                        Label2_.Text = Label1.Text;
                        Label3_.Text = Label2.Text;
                        Label4_.Text = dtj.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        Label5_.Text = "JURIDICA";
                        Label6_.Text = datos["nomSuc"];
                        Label7_.Text = datos["nomAge"];
                        Label8_.Text = r.chew(dti.Tables[0].Rows[0]["SING_RAZON_SOCIAL"].ToString());
                               
                        Label9_.Text = r.chew(dti.Tables[0].Rows[0]["SING_APELLIDO_REPRES1"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRE_REPRES1"].ToString());

                        Label10_.Text = "RUC";
                
                        Label11_.Text = datos["ID"];              
                        Label16.Text = r.chew(datos["ocupa"]);
                        Label17.Text = r.chew(datos["prof"]);
                        Label18.Text = r.chew(datos["domicilio"]);
                        Label19.Text = r.chew(datos["sector"]);
                        Label20.Text = r.chew(datos["calles"]);
                        Label21.Text = datos["telef"];
                        Label22.Text = datos["cel"];
                        Label24.Text = Label0.Text;
                        Label25.Text = Label8.Text;
                        Label26.Text = r.chew(datos["fec"]);
                    }

            lblMensa.Text = "";
        }
        catch(Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBTIENE SOCIOS GENERALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensa.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : OBTIENE SOCIOS GENERALES "+ex.Message;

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
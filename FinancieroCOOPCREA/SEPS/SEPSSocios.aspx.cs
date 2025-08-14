using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using CapaDatosObjetos;
using CapaDeDatos;

public partial class Default3 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            dpSoc1.Text = Convert.ToDateTime("01/01/2005").ToShortDateString();
            dpSoc2.Text = System.DateTime.Now.ToShortDateString();
            txtFecReg.Text = System.DateTime.Now.ToShortDateString();
            lblMensaje.Text = "Listo.";
            lblMensaje1.Text = "Listo.";
            lblMensaje2.Text = "Listo.";
        }
    }

    string sError;

    protected void cmdXML_Click(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
            DataSet ds = ((new clsOrganismo(objGen)).p_estructura_seps_socios(dpSoc1.Text, dpSoc2.Text, out sError));

            if (ds.Tables[0].Rows.Count == 0)
            {
                lblMensaje.Text = "Sin datos";
                return;
            }

            if (sError.Trim().Length != 0)
            {
                lblMensaje.Text = sError;
                return;
            }

            string xmlDS = ds.GetXml();

            r2d2 r = new r2d2();

            string sIP = "socio_" + Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\sfps_" + sIP + ".xml";

            string url = Request.Url.AbsoluteUri.Replace("SEPSSocios.aspx", "") + @"temp/sfps_" + sIP + ".xml";//PONER EL NOMBRE DEL FORMULARIO DE SEPS AQUI

            xmlDS = "<fechaRegistro>"+txtFecReg.Text+"</fechaRegistro>" + xmlDS;
            xmlDS = "<razonSocial>" + d1.Tables[0].Rows[0]["NOMBRE"].ToString() + "</razonSocial>" + xmlDS;
            xmlDS = "<ruc>" + d1.Tables[0].Rows[0]["RUC"].ToString() + "</ruc>" + xmlDS;

            xmlDS = "<cooperativa xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"" + url + "\" xmlns=\""+ url +"\">" + xmlDS;

            xmlDS = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?>" + xmlDS;

            xmlDS = xmlDS + "</cooperativa>";

            xmlDS = xmlDS.Replace("NewDataSet", "socios");
            xmlDS = xmlDS.Replace("<Table>", "<socio>");
            xmlDS = xmlDS.Replace("</Table>", "</socio>");
            xmlDS = xmlDS.Replace("T00:00:00-05:00", "");

            try
            {
                System.IO.File.Delete(fic);
            }
            catch { }

            System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);

            //ds.WriteXml(sw, XmlWriteMode.WriteSchema);

            sw.Write(xmlDS);

            sw.Close();
                        
            if (chkBaja.Checked)
            {               
                Response.ContentType = "text/xml"; //RFC 3023
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                fic = "~/temp/" + "sfps_" + sIP + ".xml";
                Response.Redirect(fic, "_blank", "menubar=0,scrollbars=1,width=780,height=900,top=10");
            }

            lblMensaje.Text = "Archivo XML generado correctamente";
        }
        catch
        {
            lblMensaje.Text = "Error: " + sError;
        }

    }

   


    protected void cmdBalances_Click(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
            DataSet ds = ((new clsOrganismo(objGen)).p_estructura_sfps_balances(out sError));

            if (ds.Tables[0].Rows.Count == 0)
            {
                lblMensaje1.Text = "Sin datos";
                return;
            }

            if (sError.Trim().Length != 0)
            {
                lblMensaje1.Text = sError;
                return;
            }

            string xmlDS = "";// ds.GetXml();

            r2d2 r = new r2d2();

            string sIP = "spfs_" + Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\rep_" + sIP + ".xml";

            //desde aqui se forma
                       
            xmlDS = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?>" + "\n";
            string url = Request.Url.AbsoluteUri.Replace("SEPSSocios.aspx", "") + @"temp/sfps_" + sIP + ".xml" + "\n";//PONER EL NOMBRE DEL FORMULARIO DE SEPS AQUI
            string sFrecu = ddlPeri1.Text;

            xmlDS = xmlDS + "<balance ruc=\"" + d1.Tables[0].Rows[0]["RUC"].ToString() + "\" fecha=\"" + System.DateTime.Now.Year.ToString() + "-" + System.DateTime.Now.Month.ToString()
               + "-" + System.DateTime.Now.Day.ToString() + "\" frecuencia=\"" + sFrecu + "\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"" +
               url + "\" xmlns=\"" + url + "\">" + "\n";

            List<ite> element = new List<ite>();
            List<ite> grup = new List<ite>();
            List<ite> subgrup = new List<ite>();
            List<ite> cuent = new List<ite>();
            List<ite> subcuent = new List<ite>();

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim().Length == 1)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim(), "<elemento codigo=\"" + ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" total=\"" + 
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString() + "\">" + "\n");
                    
                    element.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim().Length == 2)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim(), "<grupo codigo=\"" + ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" total=\"" + 
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString() + "\">" + "\n");

                    grup.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim().Length == 4)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim(), "<subgrupo codigo=\"" + ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" total=\"" + 
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString() + "\">" + "\n");

                    subgrup.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim().Length == 6)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim(), "<cuenta codigo=\"" + ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" total=\"" + 
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString() + "\">" + "\n");

                    cuent.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim().Length == 8)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim(), "<subcuenta codigo=\"" + ds.Tables[0].Rows[i]["CODIGOM"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" total=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString() + "\"/>" + "\n");

                    subcuent.Add(it);
                }
            }

            for (int i = 0; i < element.Count; i++)
            {
                xmlDS = xmlDS + element[i].Cono;
                for (int i1 = 0; i1 < grup.Count; i1++)
                {
                    if (element[i].Codo.Trim().Equals(grup[i1].Codo.Trim().Substring(0, 1)))
                    {
                        xmlDS = xmlDS + grup[i1].Cono + "\n";
                        for (int i2 = 0; i2 < subgrup.Count; i2++)
                        {
                            if (grup[i1].Codo.Equals(subgrup[i2].Codo.Substring(0, 2)))
                            {
                                xmlDS = xmlDS + subgrup[i2].Cono + "\n";
                                for (int i3 = 0; i3 < cuent.Count; i3++)
                                {
                                    if (subgrup[i2].Codo.Equals(cuent[i3].Codo.Substring(0, 4)))
                                    {
                                        xmlDS = xmlDS + cuent[i3].Cono + "\n";

                                        for (int i4 = 0; i4 < subcuent.Count; i4++)
                                        {
                                            if (cuent[i3].Codo.Equals(subcuent[i4].Codo.Substring(0, 6)))
                                            {
                                                xmlDS = xmlDS + subcuent[i4].Cono + "\n";                                                
                                            }                                           
                                        }
                                        xmlDS = xmlDS + "</cuenta>" + "\n";
                                    }                                  
                                        
                                }
                                xmlDS = xmlDS + "</subgrupo>" + "\n";
                            }                               
                        }
                        xmlDS = xmlDS + "</grupo>" + "\n";
                    }                   
                        
                }
                xmlDS = xmlDS + "</elemento>" + "\n";                    
            }
            
            xmlDS = xmlDS + "</balance>";

            try
            {
                System.IO.File.Delete(fic);
            }
            catch { }

            System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);

            //ds.WriteXml(sw, XmlWriteMode.WriteSchema);

            sw.Write(xmlDS);

            sw.Close();

            if (chkBaja1.Checked)
            {
                Response.ContentType = "text/xml"; //RFC 3023
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());

                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                fic = "~/temp/" + "rep_" + sIP + ".xml";
                Response.Redirect(fic, "_blank", "menubar=0,scrollbars=1,width=780,height=900,top=10");
            }

            lblMensaje1.Text = "Archivo XML generado correctamente";
        }
        catch
        {
            lblMensaje1.Text = "Error: " + sError;
        }
    }


    protected void cmdEPS_Click(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
            DataSet ds = ((new clsOrganismo(objGen)).p_estructura_eps_balances(out sError));

            if (ds.Tables[0].Rows.Count == 0)
            {
                lblMensaje1.Text = "Sin datos";
                return;
            }

            if (sError.Trim().Length != 0)
            {
                lblMensaje1.Text = sError;
                return;
            }

            string xmlDS = "";// ds.GetXml();

            r2d2 r = new r2d2();

            string sIP = "eps_" + Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\rep_" + sIP + ".xml";

            //desde aqui se forma

            xmlDS = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?>" + "\n";
            string url = Request.Url.AbsoluteUri.Replace("SEPSSocios.aspx", "") + @"temp/sfps_" + sIP + ".xml" + "\n";//PONER EL NOMBRE DEL FORMULARIO DE SEPS AQUI
            string sFrecu = ddlPeri2.Text;

            xmlDS = xmlDS + "<balance ruc=\"" + d1.Tables[0].Rows[0]["RUC"].ToString() + "\" fecha=\"" + System.DateTime.Now.Year.ToString() + "-" + System.DateTime.Now.Month.ToString()
               + "-" + System.DateTime.Now.Day.ToString() + "\" frecuencia=\"" + sFrecu + "\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"" +
               url + "\" xmlns=\"" + url + "\">" + "\n";

            List<ite> element = new List<ite>();
            List<ite> grup = new List<ite>();
            List<ite> subgrup = new List<ite>();
            List<ite> cuent = new List<ite>();
            List<ite> subcuent = new List<ite>();

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim().Length == 1)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim(), "<elemento codigo=\"" +
                        ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" excedentes=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" utilidades=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" total=\"" + "*" + "\">" + "\n",
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString());

                    element.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim().Length == 2)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim(), "<grupo codigo=\"" +
                         ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" excedentes=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" utilidades=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" total=\"" + "**" + "\">" + "\n",
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString());

                    grup.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim().Length == 4)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim(), "<subgrupo codigo=\"" +
                         ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" excedentes=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" utilidades=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" total=\"" + "***" + "\">" + "\n",
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString());

                    subgrup.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim().Length == 6)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim(), "<cuenta codigo=\"" +
                         ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" excedentes=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" utilidades=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" total=\"" + "****" + "\">" + "\n",
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString());

                    cuent.Add(it);
                }
                else if (ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim().Length == 8)
                {
                    ite it = new ite(ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim(), "<subcuenta codigo=\"" +
                         ds.Tables[0].Rows[i]["CUE_CODIGO"].ToString().Trim() + "\" nombre=\"" +
                        ds.Tables[0].Rows[i]["CUE_DESCRIPCION"].ToString().Trim() + "\" excedentes=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" utilidades=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["ACTIVO"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[i]["PASIVO"].ToString())).ToString() +
                        "\" total=\"" + (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString() + "\"/>" + "\n",
                        (Convert.ToDecimal(ds.Tables[0].Rows[i]["DEBITOM"].ToString()) + Convert.ToDecimal(ds.Tables[0].Rows[i]["CREDITOM"].ToString())).ToString());

                    subcuent.Add(it);
                }
            }

            decimal t0 = 0;
            for (int i = 0; i < element.Count; i++)
            {
                xmlDS = xmlDS + element[i].Cono;
                decimal t1 = 0;
                for (int i1 = 0; i1 < grup.Count; i1++)
                {
                    if (element[i].Codo.Trim().Equals(grup[i1].Codo.Trim().Substring(0, 1)))
                    {
                        xmlDS = xmlDS + grup[i1].Cono + "\n";
                        decimal t2 = 0;
                        for (int i2 = 0; i2 < subgrup.Count; i2++)
                        {
                            if (grup[i1].Codo.Equals(subgrup[i2].Codo.Substring(0, 2)))
                            {
                                xmlDS = xmlDS + subgrup[i2].Cono + "\n";
                                decimal t3 = 0;
                                for (int i3 = 0; i3 < cuent.Count; i3++)
                                {
                                    if (subgrup[i2].Codo.Equals(cuent[i3].Codo.Substring(0, 4)))
                                    {
                                        xmlDS = xmlDS + cuent[i3].Cono + "\n";                                        
                                        decimal t4 = 0;
                                        for (int i4 = 0; i4 < subcuent.Count; i4++)
                                        {
                                            if (cuent[i3].Codo.Equals(subcuent[i4].Codo.Substring(0, 6)))
                                            {
                                                xmlDS = xmlDS + subcuent[i4].Cono + "\n";
                                                t4 = t4 + Convert.ToDecimal(subcuent[i4].Total);
                                                subcuent.RemoveAt(i4);
                                            }
                                        }
                                        xmlDS = xmlDS.Replace("****", t4.ToString());
                                        t3 = t3 + t4;
                                        xmlDS = xmlDS + "</cuenta>" + "\n";
                                        cuent.RemoveAt(i3);
                                    }
                                }
                                xmlDS = xmlDS.Replace("***", t3.ToString());
                                t2 = t2 + t3;
                                xmlDS = xmlDS + "</subgrupo>" + "\n";
                                subgrup.RemoveAt(i2);
                            }
                        }
                        xmlDS = xmlDS.Replace("**", t2.ToString());
                        t1 = t1 + t2;
                        xmlDS = xmlDS + "</grupo>" + "\n";
                        grup.RemoveAt(i1);
                    }

                }
                xmlDS = xmlDS.Replace("*", t1.ToString());
                t0 = t0 + t1;
                xmlDS = xmlDS + "</elemento>" + "\n";                
            }         

            xmlDS = xmlDS + "</balance>";          

            try
            {
                System.IO.File.Delete(fic);
            }
            catch { }

            System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);

            //ds.WriteXml(sw, XmlWriteMode.WriteSchema);

            sw.Write(xmlDS);

            sw.Close();

            if (chkBaja1.Checked)
            {
                Response.ContentType = "text/xml"; //RFC 3023
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());

                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                fic = "~/temp/" + "rep_" + sIP + ".xml";
                Response.Redirect(fic, "_blank", "menubar=0,scrollbars=1,width=780,height=900,top=10");
            }

            lblMensaje1.Text = "Archivo XML generado correctamente";
        }
        catch
        {
            lblMensaje1.Text = "Error: " + sError;
        }

    }
}

public class ite
{
    private string Cod;

    public string Codo
    {
        get { return Cod; }
        set { Cod = value; }
    }
    private string Con;

    public string Cono
    {
        get { return Con; }
        set { Con = value; }
    }

    private string Tot;

    public string Total
    {
        get { return Tot; }
        set { Tot = value; }
    }
    
    public ite(string cod, string con)
    {
        Codo = cod;
        Cono = con;
    }

    public ite(string cod, string con, string tot)
    {
        Codo = cod;
        Cono = con;
        Total = tot;
    }

    public ite()
    { }
}
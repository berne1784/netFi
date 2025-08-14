using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeDatosCredito;
using Neodynamic.SDK.Web;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D2_F_CRE_IMPACT";
    List<int> M = new List<int>();
    protected void Page_Load(object sender, EventArgs e)
    {
        //OKMessageBox1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb1_OkButtonPressed);
        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            cargaDatos();
            txtNumCredEnviados.Attributes.Add("readonly", "readonly");
            txtTotalEnvi.Attributes.Add("readonly", "readonly");
        }
    }

    private void cargaDatos()
    {
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).p_cargar_tecnico_aprobado(((objUsario)Session["usuarios"]).SCodigoEmp,
                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            grdDatos.DataSource = dt.Tables[0];
            grdDatos.DataBind();

            ViewState["creditos"] = dt;
        }
        catch
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('Atención: No se pudieron cargar los datos.');", true);
        }
    }

    protected void cmdActualiza_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            bool b = false;
            DataSet ds = (DataSet)ViewState["creditos"];
            string sErrorCreditos = "", sPV_Error = "";

            DataTable dtActCred = new DataTable("ActCred");

            dtActCred.Columns.Add("Pn_Numero_credito");
            dtActCred.Columns.Add("Pv_estado_cred");
            dtActCred.Columns.Add("Pv_observaciones");
            dtActCred.Columns.Add("Pv_estado_nuevo");

            for (int i = 0; i < grdDatos.Rows.Count; i++)
            {

                bool bSelec = ((CheckBox)grdDatos.Rows[i].FindControl("chkSelec")).Checked;
                if (bSelec)
                {
                    M.Add(i);
                    string sNumCred = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                    string sEstadoCredito = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue;

                    if (((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue != "T")
                    {
                        if (String.IsNullOrEmpty(((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesgrd")).Text))
                        {
                            OKMessageBox1.ShowMessage("Es obligatorio ingresar Observaciones para el crédito " + ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text, "Información");
                            return;
                        }

                        DataRow drAC = dtActCred.NewRow();
                        drAC["Pn_Numero_credito"] = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                        drAC["Pv_estado_cred"] = "T";
                        drAC["Pv_observaciones"] = ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesgrd")).Text;
                        drAC["Pv_estado_nuevo"] = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();

                        dtActCred.Rows.Add(drAC);
                    }

                    b = (new clsReportes((objGeneral)Session["servidor"])).p_actualizar_estado_cred(objUse.SCodigoEmp, sNumCred, objUse.SCodigoUser, sEstadoCredito,
                                                                           ds.Tables[0].Rows[i]["FECHA_CREDITO"].ToString(), ds.Tables[0].Rows[i]["DESCRIP_PRODUCTO"].ToString(),
                                                                           ds.Tables[0].Rows[i]["DESCRIP_MONEDA"].ToString(), ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(),
                                                                           ds.Tables[0].Rows[i]["NUM_CUOTAS"].ToString(), ds.Tables[0].Rows[i]["CANT_SOLI"].ToString(),
                                                                           ds.Tables[0].Rows[i]["TASA_INTERES"].ToString(), ds.Tables[0].Rows[i]["CODIGO_PERIOC"].ToString(),
                                                                           txtNumCredEnviados.Text, txtTotalEnvi.Text, objUse.SNombreMaquina, dtActCred, out sPV_Error, out sError);
                    if (!b || sError.Trim().Length != 0 || sPV_Error.Trim().Length !=0)
                    {
                        sErrorCreditos = sErrorCreditos + "Número de Crédito: " + sNumCred + "<br>" +
                                                          "Estado Crédito: " + sEstadoCredito + "<br>" +
                                                          "Socio: " + ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString() + "<br>" +
                                                          "ERROR: " + sError + "<br>" +
                                                          "MENSAJE BD: " + sPV_Error;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR ESTADO CREDITO", sErrorCreditos, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR ESTADO CREDITO");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }

                    }
                }
            }

            if (b && sPV_Error.Trim().Length == 0)
            {
                cargaDatos();
                txtNumCredEnviados.Text = "";
                txtTotalEnvi.Text = "";
                btnImp.Visible = true;
                OKMessageBox1.ShowMessage("Créditos Actualizados");
                cargaDatos();
            }
            else
            {
                OKMessageBox1.ShowMessage("Los siguientes créditos no se actualizaron debido algun problema." + "<br>" +
                                          sErrorCreditos);
                cargaDatos();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR ESTADO CREDITO", sErrorCreditos, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR ESTADO CREDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
               
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
            cargaDatos();
        }
    }


    protected void ckbSeleccionar_CheckedChanged(object sdocandoender, EventArgs e)
    {
        txtNumCredEnviados.Text = "0";
        txtTotalEnvi.Text = "0";
        lblCodSocio.Text = null;
        btnImp.Visible = false;
        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            string sValor = ((Label)grdDatos.Rows[i].FindControl("lblValor")).Text;

            if (((CheckBox)grdDatos.Rows[i].FindControl("chkSelec")).Checked)
            {
                lblCodSocio.Text = ((Label)grdDatos.Rows[i].FindControl("lblCodSociogrd")).Text;
                lblNumeroCredito.Text = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                txtTotalEnvi.Text = (Convert.ToDecimal(txtTotalEnvi.Text) + Convert.ToDecimal(sValor)).ToString();
                txtNumCredEnviados.Text = (Convert.ToDecimal(txtNumCredEnviados.Text) + 1).ToString();
            }
        }
    }




    #region impresion

    r2d2 r = new r2d2();

    private void preparaImpresionNeo()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);
            string sUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            //full path of the txt file to be printed
            string sIP = Request.UserHostAddress;
            string txtFilePath = r.pathTemp + @"temp\acttap_" + sIP + ".doc";
            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);
            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            //cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);//para imp.matriciales
            cpj.PrintFile = file;//para todas
            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);
        }
    }

    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\acttap_" + sIP + ".doc";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }

        sw.Close();

        if (q)
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "Application/msword";
                fic = "~/temp/" + "acttap_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }


    private void impActa(List<int> M)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            clsTexto t = new clsTexto();

            t.fTahoma("");
            t.centro("");
            t.grande("");
            t.negrita("ACTA RESOLUCIÓN DE CRÉDITOS");

            t.salto();
            t.justificado("");
            t.normal(objUse.SNomEmp);
            t.salto();
            t.normal("SUCURSAL: " + objUse.SNomSuc);
            t.salto();

            t.derecha("");
            t.normal("Elaboración: " + System.DateTime.Now.ToShortDateString() + "     Impresión: " + System.DateTime.Now.ToShortDateString());
            t.salto();


            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSolicitudCredito(objGen)).p_imp_acta(objUse.SCodigoEmp, lblCodSocio.Text, out sError);//sNroSociox

            if (ds.Tables[0].Rows.Count > 0)
            {
                t.fConsolas("");
                t.grilla("");
                t.lineaH(84);
                t.salto();
                t.peque("");

                t.normal(t.igualaDer("PRODUCTO", 13) + t.igualaDer("MONEDA", 8) + t.igualaDer("NRO.", 7) + t.igualaDer("FECHA", 12) + t.igualaDer("CLIENTE", 25) +
                    t.igualaDer("TASA", 5) + t.igualaDer("VALOR", 6) + t.igualaDer("PERI", 4) + " " + t.igualaDer("CUOTAS", 7));
                t.salto();
                t.lineaH(84);
                t.salto();

                int i = 0;
                decimal v = 0;

                for (i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    t.normal(t.igualaDer(ds.Tables[0].Rows[i]["PRODUCTO"].ToString(), 12) + "   " + t.igualaDer(ds.Tables[0].Rows[i]["MONEDA"].ToString(), 6) + "  " +
                            t.igualaDer(ds.Tables[0].Rows[i]["NUMERO"].ToString(), 7) + t.igualaDer(ds.Tables[0].Rows[i]["FECHA"].ToString(), 10) + "  " +
                            t.igualaDer(ds.Tables[0].Rows[i]["CLIENTE"].ToString(), 21) + "  " + t.igualaDer(ds.Tables[0].Rows[i]["TASA"].ToString(), 4) + "  " +
                            t.igualaDer(ds.Tables[0].Rows[i]["VALOR"].ToString(), 8) + t.igualaDer(ds.Tables[0].Rows[i]["PERIOD"].ToString(), 4) + "  " +
                            ds.Tables[0].Rows[i]["CUOTAS"].ToString());

                    v = v + Convert.ToDecimal(ds.Tables[0].Rows[i]["VALOR"].ToString());
                    t.salto();
                }

                t.lineaH(84);
                t.salto();

                t.fTahoma("");

                t.normal(t.igualaDer("Total Créditos", 20) + "Suman");
                t.salto();
                t.normal(t.igualaDer((i).ToString(), 20) + "$" + v.ToString());
                t.salto();
                t.salto();
                t.normal("Comisión - Crédito");
            }
            t.salto();
            t.salto();

            t.negrita("          ___________________________          ___________________________");
            t.salto();
            t.salto();
            t.salto();
            t.negrita("          ___________________________          ___________________________");

            t.cierra();

            agregarTexto(t.L, !chkWord.Checked);
        }
        catch
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "No se puede ejecutar la impresión de este documento, revise los datos ingresados. " + "');", true);
        }
    }

    #endregion

    protected void btnImp_Click(object sender, EventArgs e)
    {
        impActa(M);
    }
}
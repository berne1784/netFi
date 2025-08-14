using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Neodynamic.SDK.Web;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeDatosCaja;
using CapaDeValidacion;
using CapaDeDatosDocumentologia;
using System.Globalization;
using CapaDeDatosEMOV;
using System.Runtime.Remoting;

public partial class Caja_PrecancelacionCertificadoDep : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B29_F_CAJ_PRECANCELA_CERTDEP";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        OKMessageBoxPrecancelacion.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OK2ButtonPressed);

        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {

            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            lstMoneda.DataTextField = "descripcion_moneda";
            lstMoneda.DataValueField = "codigo_moneda";
            lstMoneda.DataSource = dt1.Tables[0];
            lstMoneda.DataBind();
            lstMoneda_SelectedIndexChanged(null, null);
            txtFechaCaptacion.Text = System.DateTime.Now.ToString();
            txtFechaCesion.Attributes.Add("readonly", "readonly");
            txtFechaCesionNoCliente.Attributes.Add("readonly", "readonly");

            txtCapital.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDiasPlazo.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTazaInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalRetImpPagoInt.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalIntMensual.Attributes.Add("style", "TEXT-ALIGN: right");


            string sCodigoS = ((objUsario)Session["usuarios"]).SCodSuc;
            string sCodigoE = ((objUsario)Session["usuarios"]).SCodigoEmp;

            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosAgencia(sCodigoE, sCodigoS, "F", out sError);

            cmbUsuarios.DataTextField = "nombres";
            cmbUsuarios.DataValueField = "codigo_usuario";
            cmbUsuarios.DataSource = dt.Tables[1];
            cmbUsuarios.DataBind();

            txtCodRef.Text = cmbUsuarios.SelectedValue.ToString();

        }       
    }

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
            string txtFilePath = r.pathTemp + @"temp\CertDepPf_" + sIP + ".doc";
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
        string fic = r.pathTemp + @"temp\CertDep_" + sIP + ".doc";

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
                Response.ContentType = "Application/doc";
                fic = "temp/" + "CertDep_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("nombre", typeof(string)));
        dt.Columns.Add(new DataColumn("cedula", typeof(string)));
        dt.Columns.Add(new DataColumn("parentesco", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdBeneficiario.DataSource = dt;
        grdBeneficiario.DataBind();

    }
    private void AddNewRowToGrid()
    {

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                //add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox box2 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtNombreBeneficiario");
                    TextBox box3 = (TextBox)grdBeneficiario.Rows[i].Cells[1].FindControl("txtCedula");
                    TextBox box4 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtParentesco");

                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["nombre"] = box2.Text;
                    dtCurrentTable.Rows[i]["cedula"] = box3.Text;
                    dtCurrentTable.Rows[i]["parentesco"] = box4.Text;

                }

                //Rebind the Grid with the current data
                grdBeneficiario.DataSource = dtCurrentTable;
                grdBeneficiario.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
    }
    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    TextBox box2 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtNombreBeneficiario");
                    TextBox box3 = (TextBox)grdBeneficiario.Rows[i].Cells[1].FindControl("txtCedula");
                    TextBox box4 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtParentesco");


                    if (i < dt.Rows.Count - 1)
                    {
                        box2.Text = dt.Rows[i]["nombre"].ToString();
                        box3.Text = dt.Rows[i]["cedula"].ToString();
                        box4.Text = dt.Rows[i]["parentesco"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    private void BuscarCertificado()
    {
        if (txtSocio.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Elegir el Socio Primero", "Menssage");
            return;
        }
        DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarListaCertificados(((objUsario)Session["usuarios"]).SCodigoEmp,txtSocio.Text, rblClasePoliza.Text,out sError);
        if (sError.Length == 0)
        {
            grdBusqueda.DataSource = dt.Tables[0];
            grdBusqueda.DataBind();
            ModalPopupExtender3.Show();
            lblCopia.Text = "COPIA";
        }
        else
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA CERTIFICADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA CERTIFICADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lstMoneda.SelectedValue = txtMoneda.Text;
            lstMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtMoneda.Text = "";
        }
    }
    protected void lstMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda.Text = lstMoneda.SelectedValue;

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarActividadProductoEmpresa(
                                ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, out sError);
            txtActividad.Text = dt.Tables[0].Rows[0]["codigo_act_financiera"].ToString();
            txtNombreActividad.Text = dt.Tables[0].Rows[0]["descripcion"].ToString();
            txtProducto.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
            txtNombreProducto.Text = dt.Tables[0].Rows[0]["descripcion_producto"].ToString();
            cmbTipo.DataValueField = "CODIGO";
            cmbTipo.DataTextField = "DESCRIPCION";
            cmbTipo.DataSource = dt.Tables[1];
            cmbTipo.DataBind();
            txtSocio.Focus();
        }
        catch
        {
            txtNombreActividad.Text = "No encontrado";
            txtActividad.Text = "";
            txtNombreProducto.Text = "No encontrado";
            txtProducto.Text = "";
            limpia();

        }
    }

    private void limpia()
    {
        txtSocio.Text = "";
        txtNombreSocio.Text = "";
        txtNumeroID.Text = "";
        grdCuentas.DataSource = null;
        grdCuentas.DataBind();
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtSocio.Text.Trim().Length == 0)
        {
            limpia();
            return;
        }
        try
        {
            if (txtSecuencial.Text.Trim().Length == 0)
            {
                string sPV_Error;

                cmbTipo.SelectedIndex = 1;
                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(
                                                ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
                txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                txtNombreSocio.Text = dt.Tables[1].Rows[0]["NOMBRES"].ToString();
                txtNumeroID.Text = dt.Tables[1].Rows[0]["MCLI_NUMERO_ID"].ToString();
                grdCuentas.DataSource = dt.Tables[0];
                grdCuentas.DataBind();

                SetInitialRow();
                txtCapital.Focus();
            }
        }
        catch (Exception ee)
        {
            txtSocio.Text = "";
            txtNombreSocio.Text = "";
            txtNumeroID.Text = "";
            grdCuentas.DataSource = null;
            grdCuentas.DataBind();
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Show();
        if (txtSocioCesion.Text.Trim().Length == 0)
        {
            txtSocioCesion.Text = "";
            txtNombreSocioCesion.Text = "";
            txtNumeroIDSecion.Text = "";
            grdCuentas0.DataSource = null;
            grdCuentas0.DataBind();
            return;
        }
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser,out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                    txtNombreSocioCesion.Text = dt.Tables[1].Rows[0]["NOMBRES"].ToString();
                    txtNumeroIDSecion.Text = dt.Tables[1].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    grdCuentas0.DataSource = dt.Tables[0];
                    grdCuentas0.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CUENTAS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CUENTAS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ee)
        {
            txtSocioCesion.Text = "";
            txtNombreSocioCesion.Text = "";
            txtNumeroIDSecion.Text = "";
            grdCuentas0.DataSource = null;
            grdCuentas0.DataBind();
        }
    }


    protected void cmdNuevoRegistro_Click(object sender, EventArgs e)
    {
        string sBene = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtNombreBeneficiario")).Text;
        string sCed = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtCedula")).Text;
        string sParen = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtParentesco")).Text;
        if (sBene.Trim().Length == 0 || sCed.Trim().Length == 0 || sParen.Trim().Length == 0)
            return;
        AddNewRowToGrid();
    }
    protected void chkRetencion_CheckedChanged(object sender, EventArgs e)
    {
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";
        }
        else
        {
            txtCodPorcentaje.Text = "1";
        }

        if (txtCapital.Text.Trim().Length == 0)
            return;
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            cmbTipo.Style.Add("display", "none");
            lbltipo.Visible = false;
            return;
        }
        string sRet = "";
        if (chkRetencion.Checked)
            sRet = "S";
        else
            sRet = "N";
        System.Collections.ArrayList arr = new System.Collections.ArrayList();
        arr = (new clsInformacion((objGeneral)Session["servidor"])).CargarCambio_Retencion(
                        txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text,
                        "1", txtCapital.Text, txtDiasPlazo.Text, txtTazaInteres.Text, sRet,
                        cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, out sError);
        txtTotalInteres.Text = arr[0].ToString();
        txtTotalIntMensual.Text = arr[1].ToString();
        txtTotalRetImpPagoInt.Text = arr[2].ToString();
        if (txtTotalIntMensual.Text.Trim().Equals("0"))
        {
            txtTotalIntMensual.Style.Add("display", "none");
            lblIntMensual.Style.Add("display", "none");
        }
        else
        {
            txtTotalIntMensual.Style.Add("display", "display");
            lblIntMensual.Style.Add("display", "display");
        }
        txtTotalTotal.Text = arr[3].ToString();
    }
    protected void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbTipo.SelectedValue == "ME")
        {
            chkRetencion.Checked = true;
            chkRetencion_CheckedChanged(null, null);
        }

        if (cmbTipo.SelectedValue == "VC" && int.Parse(txtDiasPlazo.Text) > 360)
        {
            chkRetencion.Checked = false;
            chkRetencion_CheckedChanged(null, null);
        }

        if (cmbTipo.SelectedValue == "VC" && int.Parse(txtDiasPlazo.Text) < 360)
        {
            chkRetencion.Checked = true;
            chkRetencion_CheckedChanged(null, null);
        }
    }

    protected void lstLista_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sAux = txtCodigoCertificado.Text;
        string sPVError;
        txtCodigoCertificado.Text = lstLista.SelectedItem.Text;
        if ((new clsCertificados((objGeneral)Session["servidor"])).GrabarActualizarCertificado(
                        sAux, txtCodigoCertificado.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                        out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                lstLista.Visible = false;
            }
            else
            { 
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR CERTIFICADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR CERTIFICADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            }
        }
        else
           
        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA ADMINISTRADOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        if (sMensajeErrorAUDI.Length == 0)
        {
            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA ADMINISTRADOR");
            return;
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            return;
        }
    }
    protected void cmdBuscarCertificado_Click(object sender, EventArgs e)
    {
        lblOriginal.Text = "";
        lblPagCopia.Text = "";
        //BuscarCertificado();

        rblClasePoliza_SelectedIndexChanged(null, null);
    }
    protected void LinkButton4_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Hide();
        ModalPopupExtender4.Show();
    }
    protected void optSocio_CheckedChanged(object sender, EventArgs e)
    {
        pnlSocio.Style.Add("display", "");
        pnlNoSocio.Style.Add("display", "none");
        ModalPopupExtender2.Show();
    }
    protected void optNoSocio_CheckedChanged(object sender, EventArgs e)
    {
        pnlSocio.Style.Add("display", "none");
        pnlNoSocio.Style.Add("display", "");
        ModalPopupExtender2.Show();
    }
    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {


        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoPlazo")).Text;
                string sEstado = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtEstado")).Text;

                txtCapital.Style.Add("readonly", "readonly");
                txtDiasPlazo.Style.Add("readonly", "readonly");

                txtTazaInteres.Attributes.Add("readonly", "readonly");
                txtMoneda.Attributes.Add("readonly", "readonly");
                lstMoneda.Enabled = false;
                cmbTipo.Attributes.Add("display", "");
                lbltipo.Visible = true;
                cmbTipo.Enabled = false;
                grdBeneficiario.Enabled = false;
                grdCuentas.Enabled = false;

                DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarCertificado(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigo, rblClasePoliza.SelectedValue, out sError);
                if (sError.Length == 0)
                {
                    txtSecuencial.Text = dt.Tables[0].Rows[0]["codigo_plazo"].ToString();
                    txtCodigoCertificado.Text = dt.Tables[0].Rows[0]["numero_certificado"].ToString();
                    txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                    txtMoneda_TextChanged(null, null);
                    txtSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();

                    try
                    {
                        cmbUsuarios.SelectedValue = dt.Tables[0].Rows[0]["codigo_usuario_asesor"].ToString();
                        cmbUsuarios_TextChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        cmbUsuarios.SelectedIndex = 0;
                    }

                    if (txtTipoPersona.Text.Trim().Equals("2"))
                    {
                        lblPorcentajes.Visible = true;
                        txtCodPorcentaje.Visible = true;
                        cmbPorcentajes.Visible = true;

                        DataSet dtPorcentaje = (new clsCertificados((objGeneral)Session["servidor"])).PorcentajeImpRenta(((objUsario)Session["usuarios"]).SCodigoEmp,rblClasePoliza.SelectedValue, out sError);
                        if (sError.Length == 0)
                        {
                            cmbPorcentajes.DataSource = dtPorcentaje.Tables[0];
                            cmbPorcentajes.DataTextField = "DESCRIPCION";
                            cmbPorcentajes.DataValueField = "PORCENTAJE";
                            cmbPorcentajes.DataBind();

                            cmbPorcentajes.SelectedValue = "2";
                            txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PORCENTAJE IMPUESTO RENTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PORCENTAJE IMPUESTO RENTA");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }
                    else
                    {
                        txtCodPorcentaje.Text = "2";
                        lblPorcentajes.Visible = false;
                        txtCodPorcentaje.Visible = false;
                        cmbPorcentajes.Visible = false;

                    }

                    txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres"].ToString();
                    txtNumeroID.Text = dt.Tables[0].Rows[0]["identificacion"].ToString();
                    txtCapital.Text = dt.Tables[0].Rows[0]["capital"].ToString();
                    txtDiasPlazo.Text = dt.Tables[0].Rows[0]["diasplazo"].ToString();
                    cmbTipo.SelectedValue = dt.Tables[0].Rows[0]["forma_pago_interes"].ToString();
                    txtTazaInteres.Text = dt.Tables[0].Rows[0]["tasa_interes"].ToString();
                    chkRetencion.Checked = dt.Tables[0].Rows[0]["tiene_retencion"].ToString().Equals("N") ? false : true;
                    chkRenovacion.Checked = dt.Tables[0].Rows[0]["renovacion"].ToString().Equals("N") ? false : true;
                    txtTotalInteres.Text = dt.Tables[0].Rows[0]["interes"].ToString();
                    txtTotalRetImpPagoInt.Text = dt.Tables[0].Rows[0]["retencion_imp_renta"].ToString();
                    txtTotalTotal.Text = dt.Tables[0].Rows[0]["total"].ToString();
                    txtTotalIntMensual.Text = dt.Tables[0].Rows[0]["interes_mensual"].ToString();
                    txtFechaCaptacion.Text = dt.Tables[0].Rows[0]["fecha_captacion"].ToString();
                    txtFechaVencimiento.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).ToShortDateString();
                    lblEstado.Text = dt.Tables[0].Rows[0]["estado"].ToString();
                    lblClasePoliza.Text = dt.Tables[0].Rows[0]["clase_poliza"].ToString();

                    grdCuentas.DataSource = dt.Tables[1];
                    grdCuentas.DataBind();
                    SetInitialRow();
                    DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                    DataRow drCurrentRow = null;
                    for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                    {
                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                        dtCurrentTable.Rows[i]["nombre"] = dt.Tables[2].Rows[i]["nombres"].ToString();
                        dtCurrentTable.Rows[i]["cedula"] = dt.Tables[2].Rows[i]["cedula"].ToString();
                        dtCurrentTable.Rows[i]["parentesco"] = dt.Tables[2].Rows[i]["parentesco"].ToString();
                        dtCurrentTable.Rows.Add(drCurrentRow);
                    }
                    grdBeneficiario.DataSource = dtCurrentTable;
                    grdBeneficiario.DataBind();
                    SetPreviousData();
                    cmdBuscarCertificado.Focus();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR POLIZA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR POLIZA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CERTIFICADO");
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
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string sTipoComprador = "", sNombres = "", sId = "", sNumCut = "", sFecha = "", sPVError;
        if (optSocio.Checked)
        {
            sTipoComprador = "S";
            sNombres = txtNombreSocioCesion.Text;
            sId = txtNumeroIDSecion.Text;
            txtFechaCesion_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaCesion.Text);
            sFecha = txtFechaCesion_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha);
        }
        else
        {
            sTipoComprador = "N";
            sNombres = txtNombreSocioNoCesion.Text;
            sId = txtIdSocioNoCesion.Text;
            sNumCut = "0";
            txtSocioCesion.Text = "0";
            txtFechaCesionNoCliente_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaCesionNoCliente.Text);
            sFecha = txtFechaCesionNoCliente_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha);
        }
        if (sTipoComprador == "S")
        {
            for (int i = 0; i < grdCuentas0.Rows.Count; i++)
            {
                if (((RadioButton)grdCuentas0.Rows[i].FindControl("optSeleccionar0")).Checked)
                {
                    sNumCut = ((TextBox)grdCuentas0.Rows[i].FindControl("txtNumCuenta0")).Text;
                }
            }
            if (sNumCut.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Seleccione una Cuenta", "Exitosamente");
                return;
            }
        }
        if ((new clsCertificados((objGeneral)Session["servidor"])).GrabarDatosCession(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                ((objUsario)Session["usuarios"]).SCodAge, txtSecuencial.Text, sTipoComprador, txtSocioCesion.Text,
                                                                                sNombres, sId, sNumCut, ((objUsario)Session["usuarios"]).SCodigoUser, txtDireccionSocioNoCesion.Text,
                                                                                txtTelefonoSocioNoCesion.Text, sFecha, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Grabado Exitosamente", "Exitosamente");
                ModalPopupExtender2.Hide();
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        else
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";
        }
        else
        {
            txtCodPorcentaje.Text = "1";
        }

        if (txtCapital.Text.Trim().Length == 0)
        {
            //txtCapital.Focus();
            return;
        }
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            txtDiasPlazo.Focus();
            cmbTipo.Style.Add("display", "none");
            return;
        }
        try
        {

            cmbTipo.Enabled = true;
            cmbTipo.SelectedIndex = 0;
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_Parametros(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtSocio.Text, rblClasePoliza.SelectedValue,out arr,out sPvError, out sError);
            if (sError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PARAMETROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PARAMETROS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (sPvError.Length == 0)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR PARAMETROS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR PARAMETROS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            grdParametros.DataSource = dt.Tables[0];
            grdParametros.DataBind();
            if (arr[0].ToString().Equals("0"))
                txtTazaInteres.Attributes.Add("readonly", "readonly");
            else
                txtTazaInteres.Attributes.Remove("readonly");
            if (arr[1].ToString().Equals("S"))
                chkRetencion.Checked = true;
            else
                chkRetencion.Checked = false;

            txtTazaInteres.Text = arr[2].ToString();
            txtTotalInteres.Text = arr[3].ToString();
            txtTotalIntMensual.Text = arr[4].ToString();
            txtTotalRetImpPagoInt.Text = arr[5].ToString();
            if (txtTotalIntMensual.Text.Trim().Equals("0"))
            {
                txtTotalIntMensual.Style.Add("display", "none");
                lblIntMensual.Style.Add("display", "none");
                lbltipo.Visible = false;
            }
            txtTotalTotal.Text = arr[6].ToString();
            //txtFechaVencimiento.Text =Convert.ToDateTime(arr[7].ToString()).ToShortDateString();
            txtFechaVencimiento.Text = arr[7].ToString();

            lblDia.Text = arr[8].ToString();

            cmbTipo.Style.Add("display", "");
            lbltipo.Visible = true;
        }
        catch (Exception ee)
        {
            cmbTipo.Style.Add("display", "none");
            txtTazaInteres.Text = "";
            txtTotalInteres.Text = "";
            txtTotalRetImpPagoInt.Text = "";
            txtTotalTotal.Text = "";
            txtTotalIntMensual.Text = "";
            txtFechaVencimiento.Text = "";
        }
    }

    protected void cmbUsuarios_TextChanged(object sender, EventArgs e)
    {
        txtCodRef.Text = cmbUsuarios.SelectedValue.ToString();
    }
    protected void txtCodRef_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbUsuarios.SelectedValue;

        try
        {
            cmbUsuarios.SelectedValue = txtCodRef.Text;
        }
        catch
        {
            cmbUsuarios.SelectedValue = vuelve;
        }
    }
    protected void txtCodPorcentaje_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbPorcentajes.SelectedValue;

        try
        {
            cmbPorcentajes.SelectedValue = txtCodPorcentaje.Text;
        }
        catch
        {
            cmbPorcentajes.SelectedValue = vuelve;
        }

    }
    protected void cmbPorcentajes_TextChanged(object sender, EventArgs e)
    {
        txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();
    }

    protected void txtTipo_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbPorcentajes.SelectedValue;

        try
        {
            cmbTipo.SelectedValue = txtTipo.Text;
        }
        catch
        {
            cmbTipo.SelectedValue = vuelve;
        }
    }


    protected void cmbPorcentajes_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkRetencion_CheckedChanged(null, null);
    }

    /*//////////////////////////////////////////////////////////////////////////////////////////
     //////////////////PERMITE REGRESR AL ESTADO ECONOMICO/////////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////*/
    protected void btnRegEstEcono_Click(object sender, EventArgs e)
    {
        if (lblCU.Text == "1")
        {
            Response.Redirect("estadoEconomico.aspx?valor1=" + lblCU.Text + "&valor2=" + txtSocio.Text);
        }
        else
        {
            Response.Redirect("CambioSucursal.aspx?valor1=" + lblCU.Text + "&valor2=" + txtSocio.Text);
        }
    }
    /*////////////////////////////////////////////////////////////////////////////////////////
     ////////////////////////////////////////////////////////////////////////////////////////*/
    protected void grdBusqueda_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBusqueda.PageIndex = e.NewPageIndex;
        BuscarCertificado();

    }
    private void ShowPdf(string strS)
    {

        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.AddHeader
        ("Content-Disposition", "attachment; filename=" + strS);
        Response.TransmitFile(strS);
        Response.End();
        Response.WriteFile(strS);
        Response.Flush();
        Response.Clear();

    }

    private static void DrawLine(PdfWriter writer, float x1, float y1, float x2, float y2, BaseColor color)
    {
        PdfContentByte contentByte = writer.DirectContent;
        contentByte.SetColorStroke(color);
        contentByte.MoveTo(x1, y1);
        contentByte.LineTo(x2, y2);
        contentByte.Stroke();
    }
    private static PdfPCell PhraseCell(Phrase phrase, int align)
    {
        PdfPCell cell = new PdfPCell(phrase);
        cell.BorderColor = BaseColor.WHITE;
        cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
        cell.HorizontalAlignment = align;
        cell.PaddingBottom = 2f;
        cell.PaddingTop = 0f;
        return cell;
    }
    private static PdfPCell ImageCell(string path, float scale, int align)
    {
        iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(HttpContext.Current.Server.MapPath(path));
        image.ScalePercent(scale);
        PdfPCell cell = new PdfPCell(image);
        cell.BorderColor = BaseColor.WHITE;
        cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
        cell.HorizontalAlignment = align;
        cell.PaddingBottom = 0f;
        cell.PaddingTop = 0f;
        return cell;
    }
    protected void txtTazaInteres_TextChanged(object sender, EventArgs e)
    {
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";
        }
        else
        {
            txtCodPorcentaje.Text = "1";
        }

        if (txtCapital.Text.Trim().Length == 0)
        {
            //txtCapital.Focus();
            return;
        }
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            txtDiasPlazo.Focus();
            cmbTipo.Style.Add("display", "none");
            return;
        }
        try
        {
            cmbTipo.Enabled = true;
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_ParamCambiaTasaInt(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtTazaInteres.Text, txtSocio.Text, rblClasePoliza.SelectedValue,out arr,out sError);
            //grdParametros.DataSource = dt.Tables[0];
            //grdParametros.DataBind();
            if (arr[0].ToString().Equals("0"))
                txtTazaInteres.Attributes.Add("readonly", "readonly");
            else
                txtTazaInteres.Attributes.Remove("readonly");
            if (arr[0].ToString().Equals("S"))
                chkRetencion.Checked = true;
            else
                chkRetencion.Checked = false;

            //txtTazaInteres.Text = arr[0].ToString();
            txtTotalInteres.Text = arr[1].ToString();
            txtTotalIntMensual.Text = arr[2].ToString();
            txtTotalRetImpPagoInt.Text = arr[3].ToString();
            if (txtTotalIntMensual.Text.Trim().Equals("0"))
            {
                txtTotalIntMensual.Style.Add("display", "none");
                lblIntMensual.Style.Add("display", "none");
                lbltipo.Visible = false;
            }
            txtTotalTotal.Text = arr[4].ToString();
            //txtFechaVencimiento.Text =Convert.ToDateTime(arr[5].ToString()).ToShortDateString();
            txtFechaVencimiento.Text = arr[5].ToString();
            cmbTipo.Style.Add("display", "");
            lbltipo.Visible = true;
        }
        catch (Exception ee)
        {
            cmbTipo.Style.Add("display", "none");
            txtTazaInteres.Text = "";
            txtTotalInteres.Text = "";
            txtTotalRetImpPagoInt.Text = "";
            txtTotalTotal.Text = "";
            txtTotalIntMensual.Text = "";
            txtFechaVencimiento.Text = "";
        }
    }

    protected void cmdTablaAmort_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sRet = "";


        if (chkRetencion.Checked)
            sRet = "S";
        else
            sRet = "N";

        DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).p_TablaAmortiza(objUse.SCodigoEmp, txtCodRef.Text, cmbTipo.SelectedValue.ToString(), txtDiasPlazo.Text,
                                                                                            txtTotalInteres.Text, "0", txtTazaInteres.Text, txtFechaCaptacion.Text, txtFechaVencimiento.Text,
                                                                                            txtCapital.Text, sRet, txtCodPorcentaje.Text, rblClasePoliza.SelectedValue,out sPvError, out sError);

        //if (sPVError.Trim().Length == 0)
        //{
        //    txtSecuencial.Text = sDevCodigoPlazo;
        //    txtCodigoCertificado.Text = sDevNumCert;
        //    lblOriginal.Text = "ORIGINAL";
        //    OKMessageBox1.ShowMessage("Grabado Exitosamente", "Exitosamente");
        //}
        //else
        //{
        //    OKMessageBox1.ShowMessage(sPVError, "Error Revisar");
        //    return;

        decimal v1 = 0, v2 = 0, v3 = 0;

        GridView1.DataSource = ds.Tables[0];
        GridView1.DataBind();
        ModalPopupExtender5.Show();

    }
    protected void btnImpPDFTabla_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabDPF_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(5);
            tCabCal.WidthPercentage = 80;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(5);
            tDetCal.WidthPercentage = 80;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(5);
            ttotales.WidthPercentage = 80;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA REFERENCIAL DE PAGOS DE INTERÉS\n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtNombreSocio.Text + "                   Codigo Socio: " + txtSocio.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número Certificado:          "
            + txtCodigoCertificado.Text
            + "                   Tasa de Interes: " + txtTazaInteres.Text + "  %", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Captación:          "
            + txtFechaCaptacion.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("Fecha Vence", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Valor Interés", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Valor Reten", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Total a Recibir", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd11);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************
            //objUsario objUse = (objUsario)Session["usuarios"];
            //objGeneral objGen = (objGeneral)Session["servidor"];

            //string sRet = "";


            //if (chkRetencion.Checked)
            //    sRet = "S";
            //else
            //    sRet = "N";

            //DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).p_TablaAmortiza(objUse.SCodigoEmp, txtCodRef.Text, cmbTipo.SelectedValue.ToString(), txtDiasPlazo.Text,
            //                                                                                    txtTotalInteres.Text, "0", txtTazaInteres.Text, txtFechaCaptacion.Text, txtFechaVencimiento.Text,
            //                                                                                    txtCapital.Text, sRet, txtCodPorcentaje.Text, out sPvError, out sError);


            decimal v1 = 0, v2 = 0, v3 = 0;

            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                //for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                //{


                PdfPCell celd16 = new PdfPCell(new Phrase(GridView1.Rows[i].Cells[0].Text, letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(GridView1.Rows[i].Cells[1].Text).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(GridView1.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(5, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(GridView1.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
                //PdfPCell celd20 = new PdfPCell(new Phrase(grdOriginal.Rows[i].Cells[4].Text.PadLeft(8, ' '), letravalor));
                //celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd20.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(GridView1.Rows[i].Cells[4].Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;


                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                //tDetCal.AddCell(celd20);
                tDetCal.AddCell(celd21);

                try
                {
                    v1 = v1 + Convert.ToDecimal(GridView1.Rows[i].Cells[2].Text);
                    v2 = v2 + Convert.ToDecimal(GridView1.Rows[i].Cells[3].Text);
                    v3 = v3 + Convert.ToDecimal(GridView1.Rows[i].Cells[4].Text);


                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;

            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd30);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n  ", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************




            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("PrecancelacionCertificadoDep.aspx");
    }


    protected void btnGuardar_Click(object sender, EventArgs e)
    {

        SINOMessageBox1.ShowMessage("Está seguro de guardar la solicitud de precancelación", "Atencion");

    }


    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        string sPV_Error,mensajeAlerta,codigoPrecancelacion;

        try
        {

            if (txtSecuencial.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No esta seleccionado ningun plazo fijo para le precancelación", "Atención");
                return;
            }

            if (txtFechaPrecacelacion.Text.Length == 0 || drMotivoPrecancelacion.SelectedValue == "")
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de la Precacelación y el Motivo...");
                return;
            }

            /* Validar fechas de precancelacion*/
            DateTime fecha = new DateTime();
            if (DateTime.TryParseExact(txtFechaPrecacelacion.Text, "dd/MM/yyyy",
                           System.Globalization.CultureInfo.InvariantCulture,
                           System.Globalization.DateTimeStyles.None,
                           out fecha))
            {
                if (fecha.DayOfWeek == DayOfWeek.Monday)
                {
                    fecha = fecha.AddDays(0);
                }
                else
                {
                    fecha = fecha.AddDays(1);
                }

                if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
                {
                    OKMessageBox1.ShowMessage("PRECANCELACIÓN ES UN DÍA SABADO O DOMINGO NO PROCEDE", "ERROR EN FECHA DE PRECANCELACION");
                    return;
                }

                if (fecha.Day >= 25)
                {
                    OKMessageBox1.ShowMessage("PRECANCELACIÓN ENTRE EL 25 Y 31 NO PROCEDE", "ERROR EN FECHA DE PRECANCELACION");
                    return;
                }

            }
            else
            {
                OKMessageBox1.ShowMessage("El formato de la fecha es invalido", "Atención");
                return;
            }

            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql(@"SELECT CODIGO_SUCURSAL FROM CAPTA_CERTIFICADOS_DEPOSITO WHERE  CODIGO_PLAZO = " + txtSecuencial.Text, out sError));

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0][0].ToString() != ((objUsario)Session["usuarios"]).SCodSuc)
                {
                    OKMessageBox1.ShowMessage("No puede realizar la precancelación en una sucursal distinta a aquella en la que se generó el plazo fijo", "Atención");
                    return;
                }
            }



            DataSet dataSetObtencionDocumentos = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentos(txtSocio.Text, txtSecuencial.Text, "0", "C5_F_CAJ04_CD", "CERTIFICADO_PLAZO_FIJO", "", out sPV_Error, out sError);

            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al verificar documentos");
                return;
            }

            if (sPV_Error.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sPV_Error, "Error al verificar documentos");
                return;
            }

            if (dataSetObtencionDocumentos.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < dataSetObtencionDocumentos.Tables[1].Rows.Count; i++)
                {
                    if (dataSetObtencionDocumentos.Tables[1].Rows[i]["EXISTE_CARGA"].ToString() == "0" && dataSetObtencionDocumentos.Tables[1].Rows[i]["ORDEN"].ToString() == "1")
                    {
                        OKMessageBox1.ShowMessage("Estimado (a) le notificamos está pendiente la digitalización de documentos de soporte socio " + txtNombreSocio.Text, "ALERTA");
                        return;
                    }
                }
            }

            DataSet dsCreditosPoliza = new clsCaja((objGeneral)Session["servidor"]).ObtenerCreditosVigentesPoliza(txtSocio.Text, txtSecuencial.Text, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                OKMessageBox1.ShowMessage(sError, "MENSAJE_BD : GUARDAR PRECANCELACIÓN");
                return;
            }
            if (dsCreditosPoliza.Tables.Count == 1 && dsCreditosPoliza.Tables[0].Rows.Count > 0)
            {
                string html = "La póliza <b>#" + txtSecuencial.Text + "</b> no puede ser precancelada porque se encuentra ligada a los créditos:<br><br><table class=\"table\" style='margin:0 auto;'><tr class='table-header tableHeader color-white bg-high-blue color-white bg-high-blue'><th>Nro. Crédito</th><th>Socio</th></tr>";
                foreach (DataRow row in dsCreditosPoliza.Tables[0].Rows)
                {
                    html += "<tr><td>" + row["NUMERO_CREDITO"].ToString() + "</td><td>" + row["CODIGO_SOCIO"].ToString() + " - " + row["NOMBRES_SOCIO"].ToString().ToUpper() + "</td></tr>";
                }
                html += "</table>";

                OKMessageBox1.ShowMessage(html, "VALIDACIÓN GARANTÍAS PÓLIZAS");
                return;
            }

            /*if ((new clsCaja((objGeneral)Session["servidor"])).PrecancelacionCerDep(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                               ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, txtSecuencial.Text, txtSocio.Text,
                                                               txtFechaPrecacelacion.Text, drMotivoPrecancelacion.SelectedValue, lblClasePoliza.Text, out sPV_Error, out sError))*/

            if ((new clsCaja((objGeneral)Session["servidor"])).solicitudPrecancelacion(((objUsario)Session["usuarios"]).SCodSuc,
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                       txtSecuencial.Text,
                                                                                       txtSocio.Text,
                                                                                       fecha.ToString("dd/MM/yyyy"),
                                                                                       drMotivoPrecancelacion.SelectedValue,
                                                                                       lblClasePoliza.Text,
                                                                                       "",
                                                                                       "P",
                                                                                       out codigoPrecancelacion,
                                                                                       out mensajeAlerta,
                                                                                       out sPV_Error,
                                                                                       out sError))
            {

                if (mensajeAlerta.Trim().Length > 0)
                {
                    OKMessageBox1.ShowMessage(mensajeAlerta, "Atención");
                    return;
                }

                if (sPV_Error.Length == 0)
                {
                    OKMessageBoxPrecancelacion.ShowMessage("La solicitud de precancelacion se ha realizaso exitosamente...");
                    envioCorreoSolicitud(codigoPrecancelacion);
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PRECANCELACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR SOLICITUD PRECANCELACIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PRECANCELACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR SOLICITUD PRECANCELACIÓN");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PRECANCELACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR SOLICITUD PRECANCELACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


    }


    protected void rblClasePoliza_SelectedIndexChanged(object sender, EventArgs e)
    {
        BuscarCertificado();
    }


    void omb_OK2ButtonPressed(object sender, EventArgs e)
    {
        btnImprimeSolicitud.Visible = true;
    }


    protected void btnImprimeSolicitud_Click(object sender, EventArgs e)
    {
        try
        {
            r2d2 rRuta = new r2d2();


            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Alex Benavidez");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(60.0f, 60.0f, 35.0f, 20f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            string fic = r.pathTemp + @"temp\SolicitudPrecancelacion" + (Directory.GetFiles(r.pathTemp + @"temp", "*.*", SearchOption.AllDirectories).Length + 1).ToString() + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL);


            PdfPTable tableInformacion = new PdfPTable(1);
            tableInformacion.WidthPercentage = 100;
            tableInformacion.TotalWidth = page.Width - 120;
            tableInformacion.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f };
            tableInformacion.SetWidths(widthstcab);
            tableInformacion.SpacingBefore = 10f;


            PdfPTable tTitCuadro = new PdfPTable(2);
            tTitCuadro.WidthPercentage = 100;
            tTitCuadro.HorizontalAlignment = 0;
            float[] widthsTitCuadro = new float[] { .2f, .5f };
            tTitCuadro.SetWidths(widthsTitCuadro);


            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
            imagen.BorderWidth = 0;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            float percentage = 0.0f;
            percentage = 100 / imagen.Width;
            imagen.ScalePercent(percentage * 100);
            //imagen.ScaleAbsolute(150, 70);
            imagen.ScaleAbsolute(100, 70);

            PdfPCell celdaImg = new PdfPCell((imagen));
            celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaImg.UseVariableBorders = true;
            celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg.PaddingTop = 1f;
            celdaImg.PaddingBottom = 1f;
            celdaImg.Colspan = 2;
            //celdaImg.PaddingLeft = 1f;
            celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            tTitCuadro.AddCell(celdaImg);


            Doc.Add(tTitCuadro);



            // Obtener la fecha actual
            DateTime hoy = DateTime.Now;

            // Cultura en español para nombres de meses
            CultureInfo cultura = new CultureInfo("es-EC"); // o "es-ES"

            // Formatear la fecha actual
            string fechaFormateada = "Cuenca " + hoy.ToString("dd 'de' MMMM 'del' yyyy", cultura);

            PdfPCell celd1 = new PdfPCell(new Phrase(fechaFormateada, letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("Economista", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd2);

            PdfPCell celd3 = new PdfPCell(new Phrase("Patricia Pillacela", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("GERENTE COOPERATIVA CREA", letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd4);


            PdfPCell celd5 = new PdfPCell(new Phrase("De mis consideracion", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.PaddingTop = 10f;     // margen superior
            celd5.PaddingBottom = 10f;  // margen inferior
            tableInformacion.AddCell(celd5);


            Phrase parrafo = new Phrase("Yo " + txtNombreSocio.Text + "con cédula de identidad Nro. " + txtNumeroID.Text + " en calidad de socio activo de esta institución," +
                                        "solicito de manera encarecida la precancelación del Certificado de Plazo Fijo Código " + txtCodigoCertificado.Text + " Secuencial " + txtSecuencial.Text + " por un capital " +
                                        "de $" + txtCapital.Text + " a un plazo de " + txtDiasPlazo.Text + " días y cuya fecha de vencimiento es el " + txtFechaVencimiento.Text + " por motivo de una " + drMotivoPrecancelacion.SelectedValue + "," +
                                        "dejando expresa constancia de mi aceptación y sujeción a los términos y condiciones establecidos por parte de la " +
                                        "Cooperativa CREA para la ejecución de mi requerimiento, mismos que fueron debidamente socializados en mi presencia y " +
                                        "sobre los cuales doy fe comprender en su totalidad."
                                    , letravalor);


            PdfPCell celd6 = new PdfPCell(parrafo);
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd6.PaddingBottom = 10f;  // margen inferior
            tableInformacion.AddCell(celd6);


            PdfPCell celd7 = new PdfPCell(new Phrase("Autorizo a Cooperativa CREA la reliquidación de valores a la tasa de interés que se considere para el efecto ", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            celd7.PaddingBottom = 10f;  // margen inferior
            tableInformacion.AddCell(celd7);


            PdfPCell celd8 = new PdfPCell(new Phrase("Atentamente", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase(txtNombreSocio.Text, letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("CI:" + txtNumeroID.Text, letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            tableInformacion.AddCell(celd10);

            Doc.Add(tableInformacion);


            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }



        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error al generar documento");
        }
    }

    public void envioCorreoSolicitud(string codigoPrecancelacion)
    {

        string mensajeError, etiqueta;
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet obtencionCorreoUsuario = ((new clsInformacion(objGen)).CargarDatosSql(@"select email from sifv_usuarios_sistema sus
                                                                                        inner join act_cargos ac on 
                                                                                        sus.codigo_cargo = ac.codigo_cargo
                                                                                        WHERE sus.codigo_cargo = 2
                                                                                        AND sus.estado not in ('I')", out sError));

        if (sError.Trim().Length == 0)
        {
            if (obtencionCorreoUsuario.Tables[0].Rows.Count > 0)
            {
                try
                {
                    (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"],
                                                      "21",
                                                      "Estimado (a) le notificamos que tiene la precancelación N° " + codigoPrecancelacion + " en la bandeja de precancelaciones para su revisión ",
                                                      "",
                                                      obtencionCorreoUsuario.Tables[0].Rows[0][0].ToString(),
                                                      "CREA LTDA.",
                                                      "true",
                                                      "",
                                                      out mensajeError,
                                                      out etiqueta);
                }
                catch (Exception ex) { }

            }
        }
        
    }
}
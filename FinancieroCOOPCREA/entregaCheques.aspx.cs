using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDeDatosCaja;
using CapaDatosObjetos;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "C22_F_CAJ_RETCHE_ENTREGA";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionComandos();
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            cmbMoneda.DataSource = dti.Tables[0];
            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            string ss = new clsInformacion(objGen).validaAperturaCajaAP(objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, out sError);

            if (ss.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe aperturar Caja", "Atención");
                txtCuenta1.Enabled = false;
            }
            else
            {
                if (ss.Trim().Length >= 40)
                {
                    OKMessageBox1.ShowMessage(ss, "Atención");
                    txtCuenta1.Enabled = false;
                }
                else
                {
                    pan.Visible = false;
                    botonet.Visible = false;
                    txtCuenta1.Focus();
                    cargaCheques("0");
                    cargaChequesEntregados(objUse.SCodigoUser);
                }
            }

            txtCuenta2.Attributes.Add("readonly", "readonly");
            txtId.Attributes.Add("readonly", "readonly");

            //pan.Visible = false;
            //botonet.Visible = false;
            //txtCuenta1.Focus();
            //cargaCheques();
        }
    }

    string sError;

    void LicitudFondos()
    {
        string sPV_Error;
        try
        {
            string sLicitud;

            DataSet d = ((new clsCaja((objGeneral)Session["servidor"])).LicitudFondos(lblCodSocio.Text, lblCodProducto.Text, txtMoneda0.Text, lblNumCuenta.Text,
                                                                                     ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                     System.DateTime.Now.ToString("MM"), ((objUsario)Session["usuarios"]).SCodigoPer, "RETIRO-CHEQUE",
                                                                                     out sLicitud, out sPV_Error, out sError));

            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sLicitud == "S")
                    {
                        OKMessageBox3.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LICITUD DE FONDOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LICITUD DE FONDOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LICITUD DE FONDOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LICITUD DE FONDOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LICITUD DE FONDOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LICITUD DE FONDOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        if (lblLicitud.Text == "S")
            OKMessageBox3.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");
        //LicitudFondos();
    }

    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        lblConcepto.Text = "N";
        string CodTransa = "E";
        string sEfectivo = "N", sCheque = "S";

        string url = "Impresiones/rptImprConcep.aspx?sNumC=" + lblCuentaLicitud.Text + "&sProd=" + lblCodProducto.Text + "&sMod=" + txtMoneda0.Text + "&sCodSocio=" + lblCodigoSocioLicitud.Text + "&sSaldoTransa=" + lblValorLicitud.Text + "&sConcepto=" + lblConcepto.Text + "&sCodTransa=" + CodTransa + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblNumeroLicitud.Text;
        Iframe1.Attributes["src"] = url;
        ModalPopupExtender4.Show();
    }

    private void cargaCheques(string scodigo_usuario)
    {
        try
        {
            grdCheques.Columns[0].Visible = true;
            grdCheques.Columns[2].Visible = true;
            grdCheques.Columns[4].Visible = true;
            grdCheques.Columns[12].Visible = true;
            grdCheques.Columns[13].Visible = true;
            grdCheques.Columns[14].Visible = true;
            grdCheques.Columns[15].Visible = true;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clscheque(objGen)).seleccionaChequesTransac(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, scodigo_usuario.ToString(), out sError);
            grdCheques.DataSource = ds.Tables[0];
            grdCheques.DataBind();

            pan.Visible = true;
            botonet.Visible = true;
        }
        catch
        {
            pan.Visible = false;
            botonet.Visible = false;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CHEQUES NO DISPONIBLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage("No hay cheques disponibles para esta operación. Codigo Error: " + sCodigoErrorAUDI, "ERROR : CHEQUES NO DISPONIBLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void cargaChequesEntregados(string scodigo_usuario)
    {
        try
        {
            grdCheques.Columns[0].Visible = true;
            grdCheques.Columns[2].Visible = true;
            grdCheques.Columns[4].Visible = true;
            grdCheques.Columns[12].Visible = true;
            grdCheques.Columns[13].Visible = true;
            grdCheques.Columns[14].Visible = true;
            grdCheques.Columns[15].Visible = true;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clscheque(objGen)).seleccionaChequesTransac(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, scodigo_usuario, out sError);
            grdChequesEntregados.DataSource = ds.Tables[0];
            grdChequesEntregados.DataBind();

            //pan.Visible = true;
            //botonet.Visible = true;
        }
        catch
        {
            OKMessageBox1.ShowMessage("No hay cheques Entregados usuario: " + scodigo_usuario.ToString() + sError, "Atención");
            //pan.Visible = false;
            //botonet.Visible = false;
        }

    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        bool error = false;
        string spNumTrax = "", sLicitudOUT, sTieneLicitud, sNumeroLicitudOUT = "";
        string sPVError = "";
        string lis = "";
        int cua = 0;

        lblNumCuenta.Text = null;
        lblCodSocio.Text = null;
        lblCodProducto.Text = null;
        lblvalor.Text = null;

        for (int f = 0; f < grdCheques.Rows.Count; f++)
        {
            CheckBox che = (CheckBox)grdCheques.Rows[f].FindControl("ChkCheque");
            if (che.Checked)
            {
                lblNumCuenta.Text = ((Label)grdCheques.Rows[f].FindControl("lblCUEN_NUMERO_CUENTA")).Text;//grdCheques.Rows[f].Cells[10].Text;
                lblCodSocio.Text = ((Label)grdCheques.Rows[f].FindControl("lblCODIGO_SOCIO")).Text;//grdCheques.Rows[f].Cells[12].Text;
                lblCodProducto.Text = ((Label)grdCheques.Rows[f].FindControl("lblCODIGO_PRODUCTO")).Text;//grdCheques.Rows[f].Cells[14].Text;
                lblvalor.Text = ((Label)grdCheques.Rows[f].FindControl("lblVALOR")).Text;//grdCheques.Rows[f].Cells[8].Text;




                //bool b = (new clsTransaccion(objGen)).entregaChequesGraba("C", grdCheques.Rows[f].Cells[7].Text, grdCheques.Rows[f].Cells[4].Text, objUse.SCodigoEmp, grdCheques.Rows[f].Cells[12].Text, grdCheques.Rows[f].Cells[10].Text,
                //    "1", "1", grdCheques.Rows[f].Cells[14].Text, txtMoneda0.Text, grdCheques.Rows[f].Cells[13].Text, grdCheques.Rows[f].Cells[15].Text, "0", grdCheques.Rows[f].Cells[8].Text,
                //    "RETIRO-CHEQUE", objUse.SCodSuc, objUse.SCodAge, objUse.SNombreMaquina, objUse.SCodigoUser,
                //    out spNumTrax, out sPVError, out sError);

                bool b = (new clsTransaccion(objGen)).entregaChequesGraba("C", ((Label)grdCheques.Rows[f].FindControl("lblNUMERO_CHEQUE")).Text, ((Label)grdCheques.Rows[f].FindControl("lblCODIGO_BANCO")).Text, objUse.SCodigoEmp, ((Label)grdCheques.Rows[f].FindControl("lblCODIGO_SOCIO")).Text, ((Label)grdCheques.Rows[f].FindControl("lblCUEN_NUMERO_CUENTA")).Text,
                   "1", "1", ((Label)grdCheques.Rows[f].FindControl("lblCODIGO_PRODUCTO")).Text, txtMoneda0.Text, ((Label)grdCheques.Rows[f].FindControl("lblCEDULA_RUC")).Text, ((Label)grdCheques.Rows[f].FindControl("lblNUM_COMPROBANTE")).Text, "0", ((Label)grdCheques.Rows[f].FindControl("lblVALOR")).Text,
                   "RETIRO-CHEQUE", objUse.SCodSuc, objUse.SCodAge, objUse.SNombreMaquina, objUse.SCodigoUser,
                   out spNumTrax, out sLicitudOUT, out sPVError, out sError);


                lis = lis + spNumTrax + ",";
                cua++;

                if (!b || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    error = true;
                    break;
                }

                sTieneLicitud = sLicitudOUT.ToString().Substring(0, 1);
                if (sTieneLicitud == "S")
                {
                    if (sNumeroLicitudOUT.Length == 0)
                    {
                        lblCodigoProdLicitud.Text = lblCodProducto.Text;
                        lblCuentaLicitud.Text = lblNumCuenta.Text;
                        lblValorLicitud.Text = lblvalor.Text;
                        lblCodigoSocioLicitud.Text = lblCodSocio.Text;

                        lblNumeroLicitud.Text = sLicitudOUT.ToString().Substring(1, sLicitudOUT.Length - 1);
                        lblLicitud.Text = sTieneLicitud;

                    }
                }
            }
        }
        cargaCheques("0");
        cargaChequesEntregados(objUse.SCodigoUser);
        if (error)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CHEQUES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CHEQUES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        else
        {
            if (cua > 0)
            {

                OKMessageBox2.ShowMessage("Transacción exitosa, con código(s):" + lis);
                //cargaCheques();
            }
            else
                OKMessageBox1.ShowMessage("Debe seleccionar algo en la grilla");
        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {//lógica de recuperación
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            //DataSet dt1 = (new clsInformacion(objGen)).Cargar_Cuenta_Socio("1", txtMoneda0.Text, "1", objUse.SCodigoEmp, txtCuenta1.Text, out sError);

            //DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios WHERE codigo_socio=" + txtCuenta1.Text, out sError));

            //DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("SELECT MCLI_NUMERO_ID, CODIGO_SOCIO, CASE WHEN SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES ELSE MCLI_RAZON_SOCIAL END NOMBRE FROM SOCIOS S WHERE CODIGO_SOCIO = " + txtCuenta1.Text, out sError));
            DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("select mcli_numero_id, codigo_socio, nombres_socio as nombre from v_datos_socios where codigo_socio = " + txtCuenta1.Text, out sError));
            txtCuenta2.Text = d.Tables[0].Rows[0]["NOMBRE"].ToString().Trim();
            txtId.Text = d.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

            cargaCheques("0");
        }
        catch
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO NO VALIDO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage("Datos de Socio no válidos. Codigo Error: " + sCodigoErrorAUDI, "Atención");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
        }
        catch
        {
            txtMoneda0.Focus();
        }
    }

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
        }
        catch
        {
            txtMoneda0.Focus();
        }
    }

    protected void txtCuenta1_TextChanged(object sender, EventArgs e)
    {
        Button1_Click(null, null);
    }

    protected void cmdCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("default2.aspx");
    }

    protected void cmdEntrega_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea Realizar la Entrega de Cheque?");
    }

    protected void grdCheques_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
        /*DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select (select descripcion from vimacoop.sifv_ciudades " +
                                                                "\r\nwhere codigo_pais||codigo_provincia||codigo_ciudad = suc.codigo_pais||suc.codigo_provincia||suc.codigo_ciudad) ciudad " +
                                                                "\r\nfrom sifv_sucursales suc where codigo_sucursal = " + objUse.SCodSuc, out sError));*/
        string sCiudad;
        if (sError.Length > 0)
        {
            OKMessageBox1.ShowMessage("Error: No existe Sucursal");
            return;
        }
        else
        {
            sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
        }
        if (e.CommandName == "imprime")
        {
            double dH = 0;
            string sBene = "";
            int rowNum = int.Parse(e.CommandArgument.ToString());
            lblCodbanco.Text = grdCheques.Rows[rowNum].Cells[4].Text;
            dH = Convert.ToDouble(grdCheques.Rows[rowNum].Cells[8].Text);
            sBene = HttpUtility.HtmlDecode(grdCheques.Rows[rowNum].Cells[9].Text);

            string sFec = DateTime.Today.Year.ToString() + "/"
                + DateTime.Today.Month.ToString().Trim().PadLeft(2, '0')
                  + "/" + DateTime.Today.Day.ToString().Trim().PadLeft(2, '0');


            //string sFec = DateTime.Today.Day.ToString() + " de " +
            //                (new clsComun()).DevolverMes(DateTime.Today.Month) + " del " +
            //                DateTime.Today.Year.ToString();

            string sLec = "";
            string sTo = "";
            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            string s;
            List<string> L = new List<string>();

            try
            {

                s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
                                                                         //L.Add(s);

                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    s += ("   ");
                    L.Add(s);
                    s += ("   ");
                    L.Add(s);
                    s += ("   ");
                    L.Add(s);
                }

                //s += sBene.Length > 56 ? sBene.Substring(0, 56).PadRight(56) : sBene.PadRight(56);
                s = s + "  " + (sBene.Length > 56 ? sBene.Substring(0, 56).PadRight(56) : sBene.PadRight(56)).ToString();
                //s += "            " + dH.ToString("###,###.00");
                s += "        " + dH.ToString("###,###.00");
                L.Add(s);

                //s = ESC + "0x0A"; //AVANCE DE LINEA
                //L.Add(s);
                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    if (lblCodbanco.Text == "63")// produbanco
                    {
                        s = ("");//BAJAR ESPACIO
                        L.Add(s);
                    }
                }
                else
                {
                    s = ("");//BAJAR ESPACIO
                    L.Add(s);
                }

                s = ("      " + sLec);//cantidad en letras
                L.Add(s);

                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    s = (" ");
                    L.Add(s);


                    if (lblCodbanco.Text != "68") // produbanco
                    {
                        s = (" ");//BAJAR ESPACIO
                        L.Add(s);
                    }

                }
                else
                {
                    s = (" ");
                    L.Add(s);
                    s = (" ");//BAJAR ESPACIO
                    L.Add(s);
                }


                //s = ("CUENCA, " + sFec.ToUpper());
                s = ("" + sCiudad + ", " + sFec);
                L.Add(s);

                s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
                L.Add(s);


                agregarTexto(L);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIME CHEQUE BANCO DE PICHINCHA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIME CHEQUE BANCO DE PICHINCHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        if (e.CommandName == "comprobante")
        {
            double dH = 0;
            string sBene = "";
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dH = Convert.ToDouble(grdCheques.Rows[rowNum].Cells[8].Text);
            sBene = grdCheques.Rows[rowNum].Cells[9].Text;
            string sFec = DateTime.Today.Day.ToString() + " de " +
                            (new clsComun()).DevolverMes(DateTime.Today.Month) + " del " +
                            DateTime.Today.Year.ToString();
            string sCuenta = grdCheques.Rows[rowNum].Cells[11].Text;
            string sBanco = grdCheques.Rows[rowNum].Cells[5].Text;
            string sNumCheq = grdCheques.Rows[rowNum].Cells[7].Text;
            string sLec = "";
            string sTo = "";
            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";

                /*if ((dH - Math.Truncate(dH)) > 0)
                {
                    sTo = (dH - Math.Truncate(dH)).ToString().Substring(2, 2) + "/100";
                }
                else
                    sTo = "00/100";*/
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            //List<string> L = new List<string>();
            //string s;
            //s = chr(27) + chr(64);//REINICIA LA IMPRESORA
            //L.Add(s);
            //s = chr(27) + chr(14);//NEGRILLA
            //L.Add(s);
            //s = chr(27) + chr(5);
            //L.Add(s);

            string s;
            List<string> L = new List<string>();
            s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            L.Add(s);
            s = chr(27) + chr(14);//NEGRILLA
            L.Add(s);
            //s = chr(27) + chr(5);
            //L.Add(s);
            //L.Add("               COMPROBANTE DE ENTREGA DE CHEQUE");
            ////L.Add(" ");
            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                s = ("");
                L.Add(" ");
                s = ("");
            }
            L.Add("FECHA: " + sFec);
            s += ("BENEFICIARIO: ");
            s += sBene.Length > 54 ? sBene.Substring(0, 54).PadRight(54) : sBene.PadRight(54);
            L.Add(s);
            L.Add("BANCO: " + sBanco);
            L.Add("NUMERO CTA: " + sCuenta + "  NRO. CHEQUE: " + sNumCheq);
            s = "POR EL VALOR DE: " + dH.ToString("###,###.00");
            L.Add(s);
            L.Add(sLec);
            //L.Add(" ");
            //L.Add(" ");
            s = "  ";
            L.Add(s);
            String sEla = ((objUsario)Session["usuarios"]).SNomApe;
            s = "    ";
            s += sEla.Length > (int)52 ? sEla.Substring(0, 52).PadRight(52) : sEla.PadRight(52);
            //s += sBene.Length > 53 ? sBene.Substring(0, 53).PadRight(53) : sBene.ToString().PadRight(53);
            L.Add(s);
            //s = "                                                            ";
            //s += "                                          ";
            //L.Add(s);
            //s = chr(27) + chr(18);//elije recibo en TMU
            //L.Add(s);
            s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
            L.Add(s);
            agregarTexto(L);
        }
    }

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
            string txtFilePath = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }
    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);


            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    private void agregarTextoFile(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fic = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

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

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }
    private void agregarTexto(List<string> L)
    {

        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        for (int i = 0; i < L.Count; i++)
            texto += L[i] + NewLine;
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected void grdChequesEntregados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
        /*DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select (select descripcion from vimacoop.sifv_ciudades " +
                                                                "\r\nwhere codigo_pais||codigo_provincia||codigo_ciudad = suc.codigo_pais||suc.codigo_provincia||suc.codigo_ciudad) ciudad " +
                                                                "\r\nfrom sifv_sucursales suc where codigo_sucursal = " + objUse.SCodSuc, out sError));*/
        string sCiudad;
        if (sError.Length > 0)
        {
            OKMessageBox1.ShowMessage("Error: No existe Sucursal");
            return;
        }
        else
        {
            sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
        }
        if (e.CommandName == "imprime")
        {
            double dH = 0;
            string sBene = "";

            int rowNum = int.Parse(e.CommandArgument.ToString());
            lblCodbanco.Text = grdChequesEntregados.Rows[rowNum].Cells[4].Text;
            dH = Convert.ToDouble(grdChequesEntregados.Rows[rowNum].Cells[8].Text);
            sBene = HttpUtility.HtmlDecode(grdChequesEntregados.Rows[rowNum].Cells[9].Text);

            string sFec = DateTime.Today.Year.ToString() + "/"
                + DateTime.Today.Month.ToString().Trim().PadLeft(2, '0')
                  + "/" + DateTime.Today.Day.ToString().Trim().PadLeft(2, '0');


            //string sFec = DateTime.Today.Day.ToString() + " de " +
            //                (new clsComun()).DevolverMes(DateTime.Today.Month) + " del " +
            //                DateTime.Today.Year.ToString();

            string sLec = "";
            string sTo = "";
            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            string s;
            List<string> L = new List<string>();

            try
            {

                s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
                                                                         //L.Add(s);

                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    s += ("   ");
                    L.Add(s);
                    s += ("   ");
                    L.Add(s);
                    s += ("   ");
                    L.Add(s);
                }

                //s += sBene.Length > 56 ? sBene.Substring(0, 56).PadRight(56) : sBene.PadRight(56);
                s = s + "  " + (sBene.Length > 56 ? sBene.Substring(0, 56).PadRight(56) : sBene.PadRight(56)).ToString();
                //s += "            " + dH.ToString("###,###.00");
                s += "        " + dH.ToString("###,###.00");
                L.Add(s);

                //s = ESC + "0x0A"; //AVANCE DE LINEA
                //L.Add(s);
                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    if (lblCodbanco.Text == "63")// produbanco
                    {
                        s = ("");//BAJAR ESPACIO
                        L.Add(s);
                    }
                }
                else
                {
                    s = ("");//BAJAR ESPACIO
                    L.Add(s);
                }

                s = ("      " + sLec);//cantidad en letras
                L.Add(s);

                if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
                {
                    s = (" ");
                    L.Add(s);


                    if (lblCodbanco.Text != "68") // produbanco
                    {
                        s = (" ");//BAJAR ESPACIO
                        L.Add(s);
                    }

                }
                else
                {
                    s = (" ");
                    L.Add(s);
                    s = (" ");//BAJAR ESPACIO
                    L.Add(s);
                }


                //s = ("CUENCA, " + sFec.ToUpper());
                s = ("" + sCiudad + ", " + sFec);
                L.Add(s);

                s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
                L.Add(s);


                agregarTexto(L);
                //agregarTextoFile(L);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIME CHEQUE BANCO DE PICHINCHA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIME CHEQUE BANCO DE PICHINCHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        if (e.CommandName == "comprobante")
        {
            double dH = 0;
            string sBene = "";
            int rowNum = int.Parse(e.CommandArgument.ToString());
            dH = Convert.ToDouble(grdChequesEntregados.Rows[rowNum].Cells[8].Text);
            sBene = grdChequesEntregados.Rows[rowNum].Cells[9].Text;
            string sFec = DateTime.Today.Day.ToString() + " de " +
                            (new clsComun()).DevolverMes(DateTime.Today.Month) + " del " +
                            DateTime.Today.Year.ToString();
            string sCuenta = grdChequesEntregados.Rows[rowNum].Cells[11].Text;
            string sBanco = grdChequesEntregados.Rows[rowNum].Cells[5].Text;
            string sNumCheq = grdChequesEntregados.Rows[rowNum].Cells[7].Text;
            string sLec = "";
            string sTo = "";
            string sCodigoSocio = "";
            string sNombreSocio = "";
            string sObservacion = "";
            sCodigoSocio = HttpUtility.HtmlDecode(grdChequesEntregados.Rows[rowNum].Cells[11].Text);
            sNombreSocio = HttpUtility.HtmlDecode(grdChequesEntregados.Rows[rowNum].Cells[15].Text);
            sObservacion = HttpUtility.HtmlDecode(grdChequesEntregados.Rows[rowNum].Cells[17].Text);
            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if ((dH - Math.Truncate(dH)) > 0)
                {
                    sTo = (dH - Math.Truncate(dH)).ToString().Substring(2, 2) + "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;

            string s;
            List<string> L = new List<string>();
            s = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5);// +"         " + obj.SNomEmp;
            L.Add(s);
            s = chr(27) + chr(14);//NEGRILLA
            L.Add(s);

            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                s = ("");
                L.Add(" ");
                s = ("");
            }
            L.Add("FECHA: " + sFec);
            s += ("BENEFICIARIO: ");
            s += sBene.Length > 54 ? sBene.Substring(0, 54).PadRight(54) : sBene.PadRight(54);
            L.Add(s);
            L.Add("BANCO: " + sBanco);
            L.Add("SOCIO: " + sCodigoSocio + "-" + sNombreSocio);
            L.Add("NUMERO CTA: " + sCuenta + "  NRO. CHEQUE: " + sNumCheq);
            s = "POR EL VALOR DE: " + dH.ToString("###,###.00");
            L.Add(s);
            L.Add(sLec);
            s = "OBSERV: " + sObservacion;
            L.Add(s);


            s = "  ";
            L.Add(s);
            String sEla = ((objUsario)Session["usuarios"]).SNomApe;
            s = "    ";
            s += sEla.Length > (int)52 ? sEla.Substring(0, 52).PadRight(52) : sEla.PadRight(52);
            L.Add(s);

            s = chr(27) + chr(64) + chr(27) + chr(33) + chr(0);
            L.Add(s);

            agregarTexto(L);

        }
    }

    protected void ChkCheque_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdCheques.Rows.Count; i++)
        {
            if (((CheckBox)grdCheques.Rows[i].FindControl("ChkCheque")).Checked == true)
            {
                grdCheques.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
            else
            { grdCheques.Rows[i].BackColor = System.Drawing.Color.White; }

        }
    }
}
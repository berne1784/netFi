using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Credito_CredExcepcionesCalculoSeguro : System.Web.UI.Page
{
    string sCodigoOpcion = "CRED_EXCEPTION_RUBROS";
    string sSubCodigo = "CRED_EXCEP_RUBROS";
    const string CODIGO_OPCION = "CRED_EXCEPTION_RUBROS";

    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void CargaDatos()
    {
        string sCodigoSocio = "";
        try
        {
            if (txtNumeroCuenta.Text.Trim().Length == 0)
            {
                txtNumeroCuenta.Text = "";
                txtCliente.Text = "Cuenta inválida";
                return;
            }

            string sDevuelveCancelados;

            if (Chkcancelados.Checked)
                sDevuelveCancelados = "S";
            else
                sDevuelveCancelados = "N";

            string sNoCuenta = txtNumeroCuenta.Text;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select MCLI_NUMERO_ID, CODIGO_SOCIO, MCLI_APELLIDO_MAT, MCLI_APELLIDO_PAT, MCLI_NOMBRES from socios WHERE CODIGO_SOCIO=" + sNoCuenta, out sError));
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_numero_id, vds.codigo_socio, vds.nombres_socio from v_datos_socios vds where codigo_socio = " + sNoCuenta, out sError));
            if (sError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //txtCliente.Text = dt1.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim();
            txtCliente.Text = dt1.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
            txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            sCodigoSocio = dt1.Tables[0].Rows[0]["codigo_socio"].ToString();
            lblCodigoSocio.Text = dt1.Tables[0].Rows[0]["codigo_socio"].ToString();
            string sMensajeria1 = "", sPv_Error;
            try
            {

                DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria1, out sPv_Error, out sError);

                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                    OKMessageBox1.ShowMessage(sMensajeria1);
                if (sPv_Error.Trim().Length > 0 && sPv_Error.Trim() != "null")
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DEVUELVE CREDITO", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DEVUELVE CREDITO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                grdCreditos.DataSource = dt2.Tables[0];
                grdCreditos.DataBind();



                tdivi.Visible = true;
                if (grdCreditos.Rows.Count != 0)
                    tgrilla.Visible = true;



                lblNumeroLineaGrid.Text = "0";
                cargaRestos(0, 0);
            }
            catch
            {
                if (sMensajeria1.Trim().Length > 0 && sMensajeria1.Trim() != "null")
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...<br/>" + sMensajeria1);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay créditos registrados para esta cuenta...");
                }
            }

        }
        catch
        {
            txtNumeroCuenta.Text = "";
            if (sError.Trim().Length == 0)
                txtCliente.Text = "Cuenta no válida";
            else
                txtCliente.Text = sError;
        }
    }

    private void cargaRestos(int rowNum, int sNumRegisPago)
    {
        try
        {
            string sNumeroCredi = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            lblNumeroCredito.Text = sNumeroCredi;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            DataSet dt3 = (new clsCaja(objGen)).CuatosCreditoMora(objUse.SCodigoEmp, "1", sNumeroCredi,out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdAmortaC.DataSource = dt3.Tables[0];
                    grdAmortaC.DataBind();
                    pAmorta.Visible = true;
                }
                else
                {
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : TABLA AMORTIZACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : TABLA AMORTIZACIÓN");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TABLA AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TABLA AMORTIZACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch
        {

        }

    }

    public void EliminarException()
    {
        try
        {
            if (lblNumReg.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccinado ningun registro...");
                return;
            }

            DataTable dtT = new DataTable();

            dtT.Columns.Add("Pn_ordencal");
            dtT.Columns.Add("Pn_dias_mora");
            dtT.Columns.Add("pv_observaciones");

            DataRow dw = dtT.NewRow();

            dw["Pn_ordencal"] = ((Label)grdBusquedaCuotas.Rows[int.Parse(lblNumReg.Text)].FindControl("lblNumeroCuotaGRDBUSCRED")).Text;
            dw["Pn_dias_mora"] = ((Label)grdBusquedaCuotas.Rows[int.Parse(lblNumReg.Text)].FindControl("lblDiasMoraGRDBUSCRED")).Text;
            dw["pv_observaciones"] = ((TextBox)grdBusquedaCuotas.Rows[int.Parse(lblNumReg.Text)].FindControl("txtObservacionesGRDBUSCRED")).Text;

            dtT.Rows.Add(dw);

            if (dtT.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna cuota...");
                return;
            }
            string sNumeroCredito = ((Label)grdBusquedaCuotas.Rows[int.Parse(lblNumReg.Text)].FindControl("lblNumeroCreditoGRDBUSCRED")).Text;

            if ((new clsCaja((objGeneral)Session["servidor"])).GrabarExceptionSeguro("ELIMINAR", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, "1", sNumeroCredito,
                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, dtT, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los datos se eliminaron exitosamente...");
                    btnBuscar_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        EliminarException();
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        CargaDatos();
    }

    protected void Chkcancelados_CheckedChanged(object sender, EventArgs e)
    {
        Button3_Click(null, null);
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sNoCuenta = txtNumeroCuenta.Text;
        // string sDevuelveCancelados;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if (e.CommandName == "selecc")
        {
            for (int i = 0; i < grdCreditos.Rows.Count; i++)
                grdCreditos.Rows[i].BackColor = System.Drawing.Color.White;
            int rowNum = int.Parse(e.CommandArgument.ToString());

            lblNumeroCredito.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            lblNumeroLineaGrid.Text = rowNum.ToString();

            grdCreditos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            cargaRestos(rowNum, 0);

           
            string sDevuelveCancelados;

            if (Chkcancelados.Checked)
                sDevuelveCancelados = "S";
            else
                sDevuelveCancelados = "N";
            string sMensajeria, sPv_Error;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveCreditos(objUse.SCodigoEmp, "1", sNoCuenta, sDevuelveCancelados, out sMensajeria, out sPv_Error, out sError);
            grdCreditos.DataSource = dt2.Tables[0];
        }
    }

    protected void chkSeleccionaPend_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (((CheckBox)grdAmortaC.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                    grdAmortaC.Rows[i].BackColor = System.Drawing.Color.Yellow;
                else
                    grdAmortaC.Rows[i].BackColor = System.Drawing.Color.White;

            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CUOTA 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CUOTA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtT = new DataTable();

            dtT.Columns.Add("Pn_ordencal");
            dtT.Columns.Add("Pn_dias_mora");

            for (int i = 0; i < grdAmortaC.Rows.Count; i++)
            {
                if (((CheckBox)grdAmortaC.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    DataRow dw = dtT.NewRow();

                    dw["Pn_ordencal"] = ((Label)grdAmortaC.Rows[i].FindControl("lblNumeroOrdenCalGRDTABCAL")).Text;
                    dw["Pn_dias_mora"] = ((Label)grdAmortaC.Rows[i].FindControl("lblIDiasMoraGRDTABCAL")).Text;

                    dtT.Rows.Add(dw);
                }
            }

            if (dtT.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna cuota...");
                return;
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GrabarExceptionSeguro("GRABAR",((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, "1", lblNumeroCredito.Text,
                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                          dtT, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los datos se han guardado exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

          

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdAmortaC_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "documentologia")
        {
            try
            {
                for (int i = 0; i < grdAmortaC.Rows.Count; i++)
                    grdAmortaC.Rows[i].BackColor = System.Drawing.Color.White;


                int sRowNum = int.Parse(e.CommandArgument.ToString());
                string NumeroCuota = ((Label)grdAmortaC.Rows[sRowNum].FindControl("lblNumeroOrdenCalGRDTABCAL")).Text;

                if (lblCodigoSocio.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del socio...");
                    return;
                }

                if (lblNumeroCredito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no exite el número de crédito...");
                    return;
                }

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + lblCodigoSocio.Text + "&NUMERO_OPERACION=" + lblNumeroCredito.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + NumeroCuota;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DOCUMENTOLOGIA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DOCUMENTOLOGIA");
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

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNumeroCredito.Enabled=false;
        pnlFechas.Enabled = false;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        txtNumeroCredito.Text = null;

        if (rblTipoBusqueda.SelectedValue == "COD")
            txtNumeroCredito.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        try
        {
            string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).BusquedaCalculoSeguro(rblTipoBusqueda.SelectedValue,txtNumeroCredito.Text.Length==0 ? "0" : txtNumeroCredito.Text,TxtFechaInicial.Text,txtFechaFinal.Text,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdBusquedaCuotas.DataSource = ds.Tables[0];
                    grdBusquedaCuotas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBusquedaCuotas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "documentologia")
        {
            try
            {
                for (int i = 0; i < grdBusquedaCuotas.Rows.Count; i++)
                    grdBusquedaCuotas.Rows[i].BackColor = System.Drawing.Color.White;


                int sRowNum = int.Parse(e.CommandArgument.ToString());

                string NumeroCuota = ((Label)grdBusquedaCuotas.Rows[sRowNum].FindControl("lblNumeroCuotaGRDBUSCRED")).Text;
                string sCodigoSocio = ((Label)grdBusquedaCuotas.Rows[sRowNum].FindControl("lblCodigoSocioGRDBUSCRED")).Text;
                string sNumeroCredito = ((Label)grdBusquedaCuotas.Rows[sRowNum].FindControl("lblNumeroCreditoGRDBUSCRED")).Text;

                string sActiva = "I";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroCredito + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + NumeroCuota;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DOCUMENTOLOGIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DOCUMENTOLOGIA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdBusquedaCuotas.Rows.Count; i++)
                    grdBusquedaCuotas.Rows[i].BackColor = System.Drawing.Color.White;


                int sRowNum = int.Parse(e.CommandArgument.ToString());

                lblNumReg.Text = sRowNum.ToString();

                grdBusquedaCuotas.Rows[sRowNum].BackColor = System.Drawing.Color.IndianRed;

                if (((TextBox)grdBusquedaCuotas.Rows[sRowNum].FindControl("txtObservacionesGRDBUSCRED")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
                    return;
                }

                SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar el registro?");
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ELIMINAR");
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
}
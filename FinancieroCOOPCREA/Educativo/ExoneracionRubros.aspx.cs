using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosColegios;
using CapaDeValidacion;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Educativo_ExoneracionRubros : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "MAN_EXO_RUBROS";

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery.min.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);


        preparaImpresionComandos();

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_Ok2ButtonPressed);
        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;
            CargarInstitucionEducativa();
            CargarPeriodoLectivo();
            DatosUnidEduca();
            GenSecuencia();
            txtFechaRecuadacion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            ddlUnidadEducativa.DataTextField = "NOMBRE";
            ddlUnidadEducativa.DataValueField = "CODIGO_UNID_EDUCA";
            ddlUnidadEducativa.DataSource = ds.Tables[0];
            ddlUnidadEducativa.DataBind();
            //ddlInstitucion_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INSTITUCION EDUCATIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR INSTITUCION EDUCATIVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void DatosUnidEduca()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM COL_UNIDADES_EDUCATIVAS WHERE CODIGO_UNID_EDUCA=" + ddlUnidadEducativa.SelectedValue, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtCuentaUnidEduca.Text = ds.Tables[0].Rows[0]["COL_NUM_CUENTA_COOP"].ToString();
                    txtIdUnidEduca.Text = ds.Tables[0].Rows[0]["RUC"].ToString();
                    lblCodProducto.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existen datos de la Unidad Educativa...");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error : DATOS UNIDAD EDUCATIVA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Error : DATOS UNIDAD EDUCATIVA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS UNIDAD EDUCATIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS UNIDAD EDUCATIVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarPeriodoLectivo()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).CargarPeriodoLectivo(out sError);

            ddlPeriodo.DataTextField = "PER_DESCRIPCION";
            ddlPeriodo.DataValueField = "PER_CODIGO";
            ddlPeriodo.DataSource = ds.Tables[0];
            ddlPeriodo.DataBind();
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PERIODO LECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PERIODO LECTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GenSecuencia()
    {
        string sError;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsColegios(objGen)).CargarDatosSql("select SEC_RECAU_UNID_EDUCA.NEXTVAL SECUENCIA FROM DUAL", out sError));
            if (sError.Length == 0)
            {
                lblSecuencia.Text = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR SECUENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR SECUENCIA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR SECUENCIA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR SECUENCIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void RubrosAlumnos()
    {
        string sPV_Error;
        try
        {
            if (txtCodCurso.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe el codigo de Curso...");
                return;
            }
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsColegios(objGen)).ListaRubrosAlumno(ddlUnidadEducativa.SelectedValue, txtCodCurso.Text, ddlPeriodo.SelectedValue, txtCodAlumno.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdRecaudacion.DataSource = ds.Tables[0];
                    grdRecaudacion.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RUBROS ALUMNOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RUBROS ALUMNOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUBROS ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUBROS ALUMNOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Selecciona()
    {
        try
        {
            for (int i = 0; i < grdRecaudacion.Rows.Count; i++)
            {
                ((CheckBox)grdRecaudacion.Rows[i].FindControl("chkview")).Checked = false;
                grdRecaudacion.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Guardar()
    {
        string sNumTrans, sDevFecha, sDevConcep, sPVError;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtA = new DataSet();

            DataTable dt = new DataTable("Rubros");

            dt.Columns.Add("pv_codigo_rubro");
            dt.Columns.Add("pn_mes_aplica");
            dt.Columns.Add("pn_valor");

            dt.Columns.Add("pn_valor_original");
            dt.Columns.Add("pn_codigo_beca");

            for (int i = 0; i < grdRecaudacion.Rows.Count; i++)
            {
                if (((CheckBox)grdRecaudacion.Rows[i].FindControl("chkview")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["pv_codigo_rubro"] = ((Label)grdRecaudacion.Rows[i].FindControl("lblCodigoRubroGRDRECAU")).Text;
                    dw["pn_mes_aplica"] = ((Label)grdRecaudacion.Rows[i].FindControl("lblMesAplicanGRDRECAU")).Text;
                    dw["pn_valor"] = ((Label)grdRecaudacion.Rows[i].FindControl("lblValorGRDRECAU")).Text;

                    dw["pn_valor_original"] = ((Label)grdRecaudacion.Rows[i].FindControl("lblValorOriginalGRDRECAU")).Text;
                    dw["pn_codigo_beca"] = ((Label)grdRecaudacion.Rows[i].FindControl("lblCodBecaGRDRECAU")).Text;

                    dt.Rows.Add(dw);
                }
            }

            dtA.Tables.Add(dt);


            if (txtCuentaUnidEduca.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe en numero de Cuenta de la Unidad Educativa...");
                return;
            }

            if (txtIdUnidEduca.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la Identificacion de la Unidad Educativa...");
                return;
            }

            if (lblSecuencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la Secuencia..");
                return;
            }

            string sObsTransaccion;
            sObsTransaccion = "Comprob.#:" + lblSecuencia.Text + " - " + "Alumno: " + txtCodAlumno.Text + " - " + txtNomAlumno.Text + " - " + "Periodo: " + ddlPeriodo.SelectedItem;

            if ((new clsColegios(objGen)).GrabarExoneracion(ddlUnidadEducativa.SelectedValue, ddlPeriodo.SelectedValue, txtCodAlumno.Text,
                                                    txtCodCurso.Text,((objUsario)Session["usuarios"]).SCodigoUser, txtFechaRecuadacion.Text, dtA, 
                                                    txtObservaciones.Text,((objUsario)Session["usuarios"]).SNombreMaquina, lblSecuencia.Text,
                                                    out sDevConcep, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    btnGuardar.Enabled = false;
                    RubrosAlumnos();
                    OKMessageBox2.ShowMessage("Se Genero Correctamente la Transaccion Numero: " + "" + " Desea Imprimir el Comprobante", "Transacciones");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR RECAUDACION");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR RECAUDACION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR RECAUDACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR RECAUDACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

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

    void ListaRecaudaciones()
    {
        string sPV_Error;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsColegios(objGen)).ListaRecaudaciones(txtFechaInicial.Text, txtFechaFinal.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdListaRecaudaciones.DataSource = ds.Tables[0];
                    grdListaRecaudaciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR RECAUDACIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA RECAUDACIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RECAUDACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA RECAUDACIONES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RECAUDACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA RECAUDACIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_Ok2ButtonPressed(object sender, EventArgs e)
    {
        btnImprimir_Click(null, null);
    }

    protected void btnListaAlumnos_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoAlumnoPopUp.aspx?CodigoInstitucion=" + ddlUnidadEducativa.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodAlumno_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsColegios(objGen)).DatosAlumno(ddlUnidadEducativa.SelectedValue, ddlPeriodo.SelectedValue, txtCodAlumno.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtNomAlumno.Text = ds.Tables[0].Rows[0]["apellido_paterno"].ToString() + " " + ds.Tables[0].Rows[0]["apellido_materno"].ToString() + " " + ds.Tables[0].Rows[0]["nombres"].ToString();
                    txtCodCurso.Text = ds.Tables[0].Rows[0]["codigo_curso"].ToString();

                    RubrosAlumnos();
                    Selecciona();
                    chkview_CheckedChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existe ningun alumno con el código Ingresado...");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ALUMNO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ALUMNO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ALUMNO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ALUMNO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkview_CheckedChanged(object sender, EventArgs e)
    {
        decimal total_dep = 0, sNumCheques = 0;
        lblTotal.Text = "0.00";

        for (int i = 0; i < grdRecaudacion.Rows.Count; i++)
        {
            if (((CheckBox)grdRecaudacion.Rows[i].FindControl("chkview")).Checked == true)
            {
                grdRecaudacion.Rows[i].BackColor = System.Drawing.Color.Yellow;
                GridViewRow row = grdRecaudacion.Rows[i];
                total_dep += Convert.ToDecimal(((Label)grdRecaudacion.Rows[i].FindControl("lblValorGRDRECAU")).Text);
                //sNumCheques = sNumCheques + 1;
            }
            else
            {
                grdRecaudacion.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }

        lblTotal.Text = Convert.ToDecimal(total_dep).ToString("#####0.00");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        Guardar();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Educativo/ExoneracionRubros.aspx");
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sPVError;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsColegios(objGen)).CargarConsultaRecaudacion(lblSecuencia.Text, out sPVError, out sError);


            List<string> L = new List<string>();

            string s;
            string ESC = "0x1B"; //ESC byte in hex notation


            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);
            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ESC + "0x6C"; //justificar texto
            L.Add(s);
            s = (dt.Tables[0].Rows[0]["nombre_unidad_educa"].ToString());
            L.Add(s);
            s = ("Nro. de Comprobante: " + lblSecuencia.Text);
            L.Add(s);

            s = ("Alumno:    " + dt.Tables[0].Rows[0]["alumno"].ToString() + " Paralelo: " + dt.Tables[0].Rows[0]["codigo_curso"].ToString());
            L.Add(s);
            s = ("Identificacion:    " + dt.Tables[0].Rows[0]["numero_identificacion"].ToString());
            L.Add(s);
            s = ("Codigo Alumno:     " + dt.Tables[0].Rows[0]["codigo_alumno"].ToString());//+ ds.Tables[0].Rows[0]["com_beneficiario"].ToString());
            L.Add(s);
            s = ("Fecha de Recaudacion:    " + dt.Tables[0].Rows[0]["fecha_recauda"].ToString());
            L.Add(s);

            s = ("   ___________________________________________________________");
            L.Add(s);
            s = "  |  COD.RUBRO  | DESCRIPCION                  |    VALOR      |";
            L.Add(s);
            s = ("  |             |                              |_______________|");
            L.Add(s);
            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                s = "  |"; // dtt.Rows.Add(dtr.Tables[1].Rows[i]["clase"].ToString()
                s += dt.Tables[1].Rows[i]["Codigo_rubro"].ToString().Length > (int)13 ? dt.Tables[1].Rows[i]["Codigo_rubro"].ToString().PadRight(13) : dt.Tables[1].Rows[i]["Codigo_rubro"].ToString().PadRight(13);
                s += "|";
                s += dt.Tables[1].Rows[i]["Nombre_rubro"].ToString().Length > (int)30 ? dt.Tables[1].Rows[i]["Nombre_rubro"].ToString().Substring(0, 30).PadRight(30) : dt.Tables[1].Rows[i]["Nombre_rubro"].ToString().PadRight(30);
                s += "|" + dt.Tables[1].Rows[i]["valor"].ToString().PadLeft(15) + "|";
                L.Add(s);
            }
            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                s = ("  |             |                              |               |");
                L.Add(s);
            }
            s = ("  |             |     TOTAL ====>              |" + Convert.ToDecimal(dt.Tables[0].Rows[0]["total_recauda"]).ToString("###,###.00").PadLeft(15) + "|");
            L.Add(s);
            s = ("  |_____________|______________________________|_______________|");
            L.Add(s);
            s = "  \n\n";
            L.Add(s);

            s = "          _______________________     ";
            L.Add(s);
            s = ("  ");
            L.Add(s);
            s = "         Recaudado por: " + objUse.SNomApe;
            L.Add(s);
            s = "0x0C"; //para expulsar la hoja.
            L.Add(s);
            agregarTexto(L);
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaRecaudaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "imprimir")
        {
            try
            {
                btnGuardar.Enabled = false;

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdListaRecaudaciones.Rows[index];

                for (int i = 0; i < grdListaRecaudaciones.Rows.Count; i++)
                {
                    grdListaRecaudaciones.Rows[i].BackColor = System.Drawing.Color.White;
                }
                grdListaRecaudaciones.Rows[index].BackColor = System.Drawing.Color.Yellow;

                lblSecuencia.Text = ((Label)grdListaRecaudaciones.Rows[index].FindControl("lblNumComprobanteGRDRECAU")).Text;
                btnImprimir_Click(null, null);

            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR RECAUDACION");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        ListaRecaudaciones();
    }
}
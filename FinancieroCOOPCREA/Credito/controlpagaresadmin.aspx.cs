using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatos;
using System.Data;
using System.Diagnostics;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Net;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    int contador = 0;
    r2d2 r = new r2d2();
    const string CODIGO_OPCION = "D10_F_CRE_CPA";
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            //OKMessageBox1.ShowMessage("" + ((objUsario)Session["usuarios"]).SCodigoRol);
            //return;
            DataSet dt_rol = ((new clsInformacion(objGen)).CargarDatosSql("select cp.ROL_PAGARE, cp.codigo_rol from sifv_pagare_roles cp where cp.codigo_rol in ('" + ((objUsario)Session["usuarios"]).SCodigoRol + "')", out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS ROLES");
                return;
            }
            if (dt_rol.Tables[0].Rows.Count  <= 0)
            {
                OKMessageBox1.ShowMessage("No existe Rol configurado para la Opcion Control de Pagare, comunicarse con el Departamento de Sistemas");
                return;
            }

            if ((((objUsario)Session["usuarios"]).SCodSuc != "0") )
            {
                OKMessageBox3.ShowMessage("Estimado Custodio la Administración de Pagares debe ingresar con la Sucursal [0] Administración General...");
                return;
            }

            if (dt_rol.Tables[0].Rows[0]["ROL_PAGARE"].ToString() != "CUSTODIO")
            //if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "TESOR_FIN" && ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "AUX_TESOR")
            {
                OKMessageBox3.ShowMessage("Atencion: Opción valida para Custodio, Rol ingresado "+((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            lblPerfil.Text = "CUSTODIO";
            string sMensajeError, sEtiqueta;
            DataSet ds;

            cmdGrabar.Enabled = true;

            //((objUsario)Session["usuarios"]).SCodigoRol = "JEF_AGEN";

            txtFechaI.Text = System.DateTime.Now.ToShortDateString();
            txtFechaF.Text = System.DateTime.Now.ToShortDateString();

            sEstadosPagare("C", lblPerfil.Text, "0", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                //**consulta
                cmbEstadoCon.DataTextField = "descripcion";
                cmbEstadoCon.DataValueField = "codigo_estado";
                cmbEstadoCon.DataSource = ds.Tables[0];
                cmbEstadoCon.DataBind();

                cmbEstadoCon_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            sSucursalesPagare(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            optConsulta_CheckedChanged(null, null);


            //if (((objUsario)Session["usuarios"]).SCodigoRol == "TESOR_FIN" || ((objUsario)Session["usuarios"]).SCodigoRol == "AUX_TESOR")
            if (dt_rol.Tables[0].Rows[0]["ROL_PAGARE"].ToString() == "CUSTODIO")
                {
                    lblPerfil.Text = "CUSTODIO";
                    lblRecibe.Visible = true;
                    ddlRecive.Visible = true;

                    txtFechaI.Enabled = true;
                    txtFechaI_CalendarExtender.Enabled = true;

                    txtFechaF.Enabled = true;
                    txtFechaF_CalendarExtender.Enabled = true;
                    optGenerar.Enabled = true;
                    Panel_Numcredito.Visible = true;
                    divreprogramados.Visible = true;
                }

               
            
            DataSet dtI = (new clsInstitucion((objGeneral)Session["servidor"])).CargaP_Institucion("", "", out sError);
            cmbInstitucion.DataTextField = "razon_social";
            cmbInstitucion.DataValueField = "codigo_inst";
            cmbInstitucion.DataSource = dtI.Tables[0];
            cmbInstitucion.DataBind();
            Panel2.Style.Add("display", "none");
            txtFechaEndoso_CalendarExtender.SelectedDate = DateTime.Today;
            cmbInstitucion_SelectedIndexChanged(null, null);

            dtCredito.dtCreditosPagareDataTable dtDetalle = new dtCredito.dtCreditosPagareDataTable();
            ViewState.Add("detallePagare", dtDetalle);
            grdDetalle.DataSource = dtDetalle;
            grdDetalle.DataBind();

            btnImprimirPDF.Enabled = false;

            lblnroregistros.Text = "0";

        }
    }

    private void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroActa=" + lblNumeroActa.Text;
        ModalPopupExtender_DOCUPDF.Show();
        //string lblEstadoParaImp = "S";
        //ModalPopupExtender10.Show();
        cmdGrabar.Enabled = false;
    }
    private void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }
    private void sEstadosPagare(string sTipoConsulta, string sCodigoRol, string sCodigoEstado, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            string sPV_Error = "";

            ds = (new clsControlPagares((objGeneral)Session["servidor"])).ConsultaEstadoProcesosPagare(sTipoConsulta, sCodigoRol, sCodigoEstado, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ESTADOS PAGARE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ESTADOS PAGARE";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : ESTADOS PAGARE";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void sSucursalesPagare(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sPV_Error = "";

            DataSet dt = (new clsControlPagares((objGeneral)Session["servidor"])).SucursalesPagares(lblPerfil.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    //**consulta
                    //if (((objUsario)Session["usuarios"]).SCodigoRol == "TESOR_FIN" || ((objUsario)Session["usuarios"]).SCodigoRol == "AUX_TESOR")
                    //{

                        ddlSucursales.DataTextField = "descripcion";
                        ddlSucursales.DataValueField = "codigo_sucursal";
                        ddlSucursales.DataSource = dt.Tables[0];
                        ddlSucursales.DataBind();
                        ddlSucursales_SelectedIndexChanged(null, null);


                        ddlRecive.DataTextField = "descripcion";
                        ddlRecive.DataValueField = "codigo_sucursal";
                        ddlRecive.DataSource = dt.Tables[0];
                        ddlRecive.DataBind();
                        ddlRecive_SelectedIndexChanged(null, null);
                    //}
                    //else
                    //{
                    //    ddlSucursales.DataTextField = "descripcion";
                    //    ddlSucursales.DataValueField = "codigo_sucursal";
                    //    ddlSucursales.DataSource = dt.Tables[0];
                    //    ddlSucursales.DataBind();
                    //}
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SUCURSALES PAGARE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES PAGARE";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : SUCURSALES PAGARE";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void BuscarDatos(string sEntSali, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sTipoBusqueda = "";
        string sPv_Error = "";
        lblnroregistros.Text = "";
        lblauxSucEnvia.Text = "";
        lblacta_env_jef.Text = "";
        try
        {

            if ((sEntSali == "S"))// si es salida muestra en el panel superior para hacer la recepcion
            {
                sTipoBusqueda = "CD_S";
            }
            if ((sEntSali == "E"))// entregado
            {
                sTipoBusqueda = "CD_E"; // si es engrega muestra en el panel inferior de creditos agregados 
            }




            DataSet ds = (new clsControlPagares((objGeneral)Session["servidor"])).BuscaPagares(sTipoBusqueda, "", ((objUsario)Session["usuarios"]).SCodSuc, "01/01/1900", "01/01/1900", lblNumeroActa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, lblPerfil.Text, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    txtObservaciones.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

                    if ((sEntSali == "E"))//&& (lblPerfil.Text=="CUSTODIO"))// muestra las actas de entrada al custodio,muestra en el panel superior para hacer la recepcion
                    {
                        lblestadorecepcion.Text = ds.Tables[0].Rows[0]["CODIGO_ESTADO"].ToString();
                        lblNumeroActaRecepcion.Text = lblNumeroActa.Text;
                        lblNumeroActa.Text = "";
                        Label16.Visible = true;
                        grdDatos.DataSource = null;
                        grdDatos.DataBind();
                        grdDatos.DataSource = ds.Tables[1];
                        grdDatos.DataBind();
                        
                        grdDetalle.DataSource = null;
                        grdDetalle.DataBind();
                        cmdGrabar.Enabled = true;
                        ddlRecive.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                        lblauxSucEnvia.Text = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                        ddlSucursales.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                        cmdProcesar.Enabled = true;
                        lblnroregistros.Text = grdDatos.Rows.Count.ToString();
                        chkSeleccionaTodos.Checked = true;
                        chkSeleccionaTodos_CheckedChanged(null, null);
                        //cmbEstados.Enabled = true;
                        lblacta_env_jef.Text = ds.Tables[0].Rows[0]["ENVIO_JEFATURA"].ToString();
                        for (int i = 0; i < grdDatos.Rows.Count; i++)
                        {
                            if (chkReprogramados.Checked == false)
                            {
                                grdDatos.HeaderRow.Cells[14].Visible = false;
                                grdDatos.Rows[i].Cells[14].Visible = false;
                            }
                            else
                            {
                                grdDatos.HeaderRow.Cells[14].Visible = true;
                                grdDatos.Rows[i].Cells[14].Visible = true;
                            }

                        }



                    }
                    if ((sEntSali == "S"))// && (lblPerfil.Text == "CUSTODIO"))
                    {
                        lblNumeroActaRecepcion.Text = "";
                        lblestadorecepcion.Text = "";
                        Label16.Visible = false;
                        grdDetalle.DataSource = null;
                        grdDetalle.DataBind();
                        grdDetalle.DataSource = ds.Tables[1];
                        grdDetalle.DataBind();
                        grdDatos.DataSource = null;
                        grdDatos.DataBind();
                        cmdGrabar.Enabled = false;
                        cmdProcesar.Enabled = false;
                        btnImprimirPDF.Enabled = true;

                    }

                    //if( lblPerfil.Text != "CUSTODIO")
                    //{
                    //    lblNumeroActaRecepcion.Text = "";
                    //    lblestadorecepcion.Text = "";
                    //    Label16.Visible = false;
                    //    grdDetalle.DataSource = ds.Tables[1];
                    //    grdDetalle.DataBind();
                    //    grdDatos.DataSource = null;
                    //    grdDatos.DataBind();
                    //    cmdGrabar.Enabled = false;
                    //    cmdProcesar.Enabled = false;
                    //}

                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR DATOS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR DATOS";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : BUSCAR DATOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        try
        {
            //if (((objUsario)Session["usuarios"]).SCodigoRol == "COOR_COB")
            //{
            //    txtFechaI.Text = "01/01/1900";
            //    txtFechaF.Text = "01/01/1900";
            //}

            txtFechaI_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime sFechaI = txtFechaI_CalendarExtender.SelectedDate.Value;
            txtFechaF_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaF.Text);
            DateTime sFechaF = txtFechaF_CalendarExtender.SelectedDate.Value;
            if (sFechaI > sFechaF)
            {
                OKMessageBox1.ShowMessage("Error: La fecha Inicial no puede ser mayor a la Fecha Final");
            }
            string sCodigoI = "0", sCodigoF = "0", sNumCred = "0", sPvError, sMensaje;
            if (txtCodigoI.Text.Trim().Length > 0)
                sCodigoI = txtCodigoI.Text;
            if (txtCodigoF.Text.Trim().Length > 0)
                sCodigoF = txtCodigoF.Text;
            if ((Convert.ToInt32(sCodigoI) > 0) && (Convert.ToInt32(sCodigoF) == 0))
                OKMessageBox1.ShowMessage("Error: Debe ingresar el codigo de socio Final");
            if ((Convert.ToInt32(sCodigoI) == 0) && (Convert.ToInt32(sCodigoF) > 0))
                OKMessageBox1.ShowMessage("Error: Debe ingresar el codigo de socio Inicial");
            if (Convert.ToInt32(sCodigoI) > Convert.ToInt32(sCodigoF))
                OKMessageBox1.ShowMessage("Error: El codigo de socio Inicial no puede ser mayor al Codigo Final");
            if (txtnumcredito.Text.Trim().Length > 0)
                sNumCred = txtnumcredito.Text;

            dtCredito.controlpagaresDataTable dtP = new dtCredito.controlpagaresDataTable();
            if (optGenerar.Checked)
            {
                DataSet dt = (new clsControlPagares((objGeneral)Session["servidor"])).CargaP_LISTA_PAGARES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlSucursales.SelectedValue,
                                                        txtFechaI.Text, txtFechaF.Text, sCodigoI, sCodigoF, out sPvError, out sMensaje, out sError);
                if (sError.Length == 0)
                {
                    if (sPvError.Length == 0)
                    {
                        dtP.Merge(dt.Tables[0]);
                        grdDatos.DataSource = dtP;
                        grdDatos.DataBind();
                        lblnroregistros.Text = grdDatos.Rows.Count.ToString();
                        chkSeleccionaTodos.Checked = true;
                        chkSeleccionaTodos_CheckedChanged(null, null);
                       
                        //if (dt.Tables[0].Rows.Count > 0)
                        //{
                        //    cmdProcesar.Enabled = false;
                        //    txtFechaI.Enabled = false;
                        //    txtFechaF.Enabled = false;
                        //}


                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS BUSQUEDA GENERAL", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS BUSQUEDA GENERAL");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS BUSQUEDA GENERAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS BUSQUEDA GENERAL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            int iCredReprogramados = 0;
            if (chkReprogramados.Checked == false)
                iCredReprogramados = 0;
            else
                iCredReprogramados = 1;
            if (optConsulta.Checked)
            {
                DataSet dt = (new clsControlPagares((objGeneral)Session["servidor"])).CargaP_CONSULTA_PAGARES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlSucursales.SelectedValue, cmbEstadoCon.SelectedValue.ToString(), lblPerfil.Text,
                                                        sFechaI.ToString(clsVariables.SFormatoFecha), sFechaF.ToString(clsVariables.SFormatoFecha),
                                                        sCodigoI, sCodigoF, sNumCred, iCredReprogramados.ToString(), out sPvError, out sMensaje, out sError);

                if (sError.Length == 0)
                {
                    if (sPvError.Length == 0)
                    {
                        dtP.Merge(dt.Tables[0]);
                        grdDatos.DataSource = null;
                        grdDatos.DataBind();
                        lblNumeroActaRecepcion.Text = "";
                        if (dt.Tables[0].Rows.Count > 0)
                        {

                            grdDatos.DataSource = dtP;
                            grdDatos.DataBind();

                            //grdDatos.ShowHeader = false;
                            //grdDatos.ShowFooter = false;
                            for (int i = 0; i < grdDatos.Rows.Count; i++)
                            {
                                if(chkReprogramados.Checked==false)
                                { 
                                grdDatos.HeaderRow.Cells[14].Visible = false;
                                grdDatos.Rows[i].Cells[14].Visible = false;
                                }
                                else
                                {
                                    grdDatos.HeaderRow.Cells[14].Visible = true;
                                    grdDatos.Rows[i].Cells[14].Visible = true;
                                }

                            }

                          
                        }

                        lblnroregistros.Text = grdDatos.Rows.Count.ToString();
                        chkSeleccionaTodos.Checked = true;
                        chkSeleccionaTodos_CheckedChanged(null, null);

                       

                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS BUSQUEDA CONSULTA", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS BUSQUEDA CONSULTA");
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
               

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS BUSQUEDA CONSULTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS BUSQUEDA CONSULTA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            ViewState.Add("controlpagares", dtP);

            //if (lblPerfil.Text == "CUSTODIO")
            //{
            //    cmbEstadoCon.Enabled = true;
            //}
            //else
            //{
            //    cmbEstadoCon.Enabled = false;
            //}


            //DataTable dtDetalle = new dtCredito.dtCreditosPagareDataTable();
            //dtDetalle.Clear();
            //ViewState.Add("detallePagare", dtDetalle);
            //grdDetalle.DataSource = dtDetalle;
            //grdDetalle.DataBind();

            btnImprimirPDF.Enabled = false;
            lblNumeroActa.Text = "";
            txtObservaciones.Text = "";

            //if (lblEstadoParaImp.Text == "S")
            //{
            //    btnImprimirPDF_Click(null, null);
            //}
            //else
            //{
            //    lblEstadoParaImp.Text = "N";
            //}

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

         


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void optConsulta_CheckedChanged(object sender, EventArgs e)
    {
        Panel1.Style.Add("display", "");
    }
    protected void optGenerar_CheckedChanged(object sender, EventArgs e)
    {
        Panel1.Style.Add("display", "none");
    }
    protected void cmbEstados_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (cmbEstados.SelectedValue.ToString().Equals("5"))//indica Jackeline que en endosado no recibe nadie
        {
            Panel2.Style.Add("display", ""); // panel2 es panel de endoso
            ddlRecive.Enabled = false;
        }
        else
        {
            Panel2.Style.Add("display", "none");
        }
        if (lblPerfil.Text == "CUSTODIO")
        {
            if (cmbEstados.SelectedValue.ToString().Equals("1") || cmbEstados.SelectedValue.ToString().Equals("8") || cmbEstados.SelectedValue.ToString().Equals("6") || cmbEstados.SelectedValue.ToString().Equals("3"))
            {
                ddlRecive.Enabled = true;
            }
            else
            {
                ddlRecive.Enabled = false;
                ddlRecive.SelectedValue = "100";
            }
        }
    }
    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                DataTable dtDetalle = (DataTable)ViewState["detallePagare"];

                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataRow[] resulta = dtDetalle.Select("numero_credito='" + ((Label)grdDatos.Rows[rowNum].FindControl("lblNumCredito")).Text + "'");

                if (grdDetalle.Rows.Count != 0)
                {
                    DataRow[] sEstado = dtDetalle.Select("numero_credito='" + ((Label)grdDetalle.Rows[0].FindControl("lblNumCreditoGRDDET")).Text + "'");

                    if (sEstado.Length != 0)
                    {
                        if (sEstado[0]["codigo_estado"].ToString() != ((Label)grdDatos.Rows[rowNum].FindControl("lblCodigoEstadoGRD")).Text)
                        {
                            OKMessageBox1.ShowMessage("No se puede agregar el credito debido a que el codigo del estado es diferente.");
                            return;
                        }
                    }
                }

                if (resulta.Length == 0)
                {
                    if (((Label)grdDatos.Rows[rowNum].FindControl("lblTieneHipotecaGRD")).Text == "1")
                    {
                        if (((TextBox)grdDatos.Rows[rowNum].FindControl("txtObservacionesGRD")).Text.Length < 5)
                        {
                            OKMessageBox1.ShowMessage("El credito " + resulta[0]["numero_credito"].ToString() + " tiene una hipoteca, tiene que ingresar la observacion.");
                            return;
                        }
                    }

                    dtDetalle.Rows.Add(((Label)grdDatos.Rows[rowNum].FindControl("lblNumCredito")).Text,  //numero_credito
                                       ((Label)grdDatos.Rows[rowNum].FindControl("lblCodigoSocio")).Text,  // codigo_socio
                                       ((Label)grdDatos.Rows[rowNum].FindControl("lblNombreSocioGRD")).Text,  // nombre_socio
                                       ((Label)grdDatos.Rows[rowNum].FindControl("lblFechaEntregaGRD")).Text,  // fecha_credito
                                       ((Label)grdDatos.Rows[rowNum].FindControl("lblValroGRD")).Text,  // cant_soli
                                       ((Label)grdDatos.Rows[rowNum].FindControl("lblValorPendienteGRD")).Text,  // saldo_capital
                                       ((TextBox)grdDatos.Rows[rowNum].FindControl("txtObservacionesGRD")).Text, // observaciones
                                       ((Label)grdDatos.Rows[rowNum].FindControl("lblCodigoEstadoGRD")).Text                                                                          //codigo_estado
                                       );

                    ViewState["detallePagare"] = dtDetalle;
                    grdDetalle.DataSource = dtDetalle;
                    grdDetalle.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage("El crédito seleccionado ya se agrego anteriormente." + "<br>" +
                                              "Número de crédito: " + resulta[0]["numero_credito"].ToString());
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR");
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
        string sOutPutSecuencial, sOUTNumeroActa, sOUTCodigoActa;

        try
        {
            string sCodSucursalRecibe = "0";
        
           
            if (ddlRecive.Enabled == true && ddlRecive.SelectedValue == "100")
            {
                OKMessageBox1.ShowMessage("Recibe : no puede ser la opcion TODOS !!!");
                return;
            }
            else
            {
                sCodSucursalRecibe = ddlRecive.SelectedValue;
            }


            if ((ddlRecive.Enabled == false) || (ddlRecive.Visible == false))
            {
                sCodSucursalRecibe = "0";
            }

            if (cmbEstados.SelectedValue == "5") // 0 todos
            {
                sCodSucursalRecibe = "100";
            }



            DataTable dtT = new DataTable();


            dtT.Columns.Add("pn_numero_credito");
            dtT.Columns.Add("pd_fecha_estado");
            dtT.Columns.Add("PN_CODIGO_INST");
            dtT.Columns.Add("pd_fecha_endoso");
            dtT.Columns.Add("pn_monto_endoso");
            dtT.Columns.Add("pv_motivo_endoso");
            dtT.Columns.Add("pv_observaciones");
            dtT.Columns.Add("pv_num_acta_anterior");
            dtT.Columns.Add("pv_estado_pagare");
            dtT.Columns.Add("pn_codigo_sucursal");
            dtT.Columns.Add("pn_reprogramado");
            dtT.Columns.Add("pn_rechazado");



            txtFechaEndoso_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaI.Text);
            DateTime sFechaEndoso = txtFechaEndoso_CalendarExtender.SelectedDate.Value;
            if (cmbEstados.SelectedValue != "4" && cmbEstados.SelectedValue != "8") 
            {
                if (grdDetalle.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el detalle. verifique la información.");
                    return;
                }
            }

           
            int i_detalle = 0;



            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                DataRow dw = dtT.NewRow();

                if ((lblacta_env_jef.Text=="SI" && cmbEstados.SelectedValue == "4"))// cuando viene desde agencia para hacer la recepcion
                {
                    if (((Label)grdDetalle.Rows[i].FindControl("lblNumActaAnteriorGRDDET")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Error: El Crédito " + ((Label)grdDetalle.Rows[i].FindControl("lblNumCreditoGRDDET")).Text + " no se encuentra en acta, no se puede hacer la recepción");
                        return;
                    }
                }
            
                //aceptados
                dw["pn_numero_credito"] =    ((Label)grdDetalle.Rows[i].FindControl("lblNumCreditoGRDDET")).Text;
                dw["pd_fecha_estado"] =      Convert.ToDateTime(DateTime.Today.ToString()).ToString(clsVariables.SFormatoFecha);
                dw["PN_CODIGO_INST"] =       txtCodigoInst.Text;
                dw["pd_fecha_endoso"] =      sFechaEndoso.ToString(clsVariables.SFormatoFecha);
                dw["pn_monto_endoso"] =      txtMondoEndoso.Text;
                dw["pv_motivo_endoso"] =     txtMotivoEndoso.Text;
                dw["pv_observaciones"] =     ((Label)grdDetalle.Rows[i].FindControl("lblObservaconesGRDDET")).Text.Length == 0 ? txtObservaciones.Text : ((Label)grdDetalle.Rows[i].FindControl("lblObservaconesGRDDET")).Text;
                dw["pv_num_acta_anterior"] = ((Label)grdDetalle.Rows[i].FindControl("lblNumActaAnteriorGRDDET")).Text;
                dw["pv_estado_pagare"] =     cmbEstados.SelectedValue;/*((Label)grdDetalle.Rows[i].FindControl("lblReprogramadoGRDDET")).Text == "S" ? ((Label)grdDetalle.Rows[i].FindControl("lblCodigoEstadoGRDDET")).Text : cmbEstados.SelectedValue;*/
                dw["pn_codigo_sucursal"] =   ((Label)grdDetalle.Rows[i].FindControl("lblCodSucursalGRDDET")).Text;
                dw["pn_reprogramado"] =      ((Label)grdDetalle.Rows[i].FindControl("lblReprogramadoGRDDET")).Text;
                dw["pn_rechazado"] =         "N";
                dtT.Rows.Add(dw);
                i_detalle++;

            }


            int i_datos = 0;
            int i_datos_dev = 0;
            
            
            if ((cmbEstados.SelectedValue == "4" && lblacta_env_jef.Text == "SI") || (cmbEstados.SelectedValue == "8" && lblacta_env_jef.Text == "XECLIENTE")) //devolucion cuando viene desde jefatura o cuando no envia XECLIENTE solicitado a custodio
            {
                //for (int i = 0; i < grdDatos.Rows.Count; i++)
                //{
                //    //if ((((Label)grdDatos.Rows[i].FindControl("lblCodigoEstadoGRD")).Text != "1") && ((Label)grdDatos.Rows[i].FindControl("lblReprogramadoGRD")).Text != "S")// && (((Label)grdDatos.Rows[i].FindControl("lblAceptadoGRD")).Text != "Pendiente"))
                //    if (lblacta_env_jef.Text == "SI")
                //    {
                //        i_recepcion = 1; // si es diferente de 0 significa que no ingresa para hacer la devolucion
                //        break;
                //    }
                //}



               // if (i_recepcion == 0) //  condicion especial para recibir actas desde jefatura a custodio
                {
                    for (int i = 0; i < grdDatos.Rows.Count; i++)
                    {
                        if (((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccion")).Checked == true)// los que estan marcados son los que se recibe caso contrario se devuelve
                        {
                            i_datos++;
                        }
                        else
                        {
                            DataRow dw_datos = dtT.NewRow();

                            if (((Label)grdDatos.Rows[i].FindControl("lblNroActaGRD")).Text.Length > 0)
                            {
                                //rechazados
                                dw_datos["pn_numero_credito"] = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                                dw_datos["pd_fecha_estado"] = Convert.ToDateTime(DateTime.Today.ToString()).ToString(clsVariables.SFormatoFecha);
                                dw_datos["PN_CODIGO_INST"] = txtCodigoInst.Text;
                                dw_datos["pd_fecha_endoso"] = sFechaEndoso.ToString(clsVariables.SFormatoFecha);
                                dw_datos["pn_monto_endoso"] = txtMondoEndoso.Text;
                                dw_datos["pv_motivo_endoso"] = txtMotivoEndoso.Text;
                                dw_datos["pv_observaciones"] = ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRD")).Text.Length == 0 ? txtObservaciones.Text : ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRD")).Text;
                                dw_datos["pv_num_acta_anterior"] = ((Label)grdDatos.Rows[i].FindControl("lblNroActaGRD")).Text;
                                dw_datos["pv_estado_pagare"] = ((Label)grdDatos.Rows[i].FindControl("lblCodigoEstadoGRD")).Text;//((Label)grdDatos.Rows[i].FindControl("lblReprogramadoGRD")).Text == "S" ? ((Label)grdDatos.Rows[i].FindControl("lblCodigoEstadoGRD")).Text : "1";//((Label)grdDatos.Rows[i].FindControl("lblCodigoEstadoGRD")).Text;
                                dw_datos["pn_codigo_sucursal"] = ((Label)grdDatos.Rows[i].FindControl("lblCodSucursalGRD")).Text;
                                dw_datos["pn_reprogramado"] = ((Label)grdDatos.Rows[i].FindControl("lblReprogramadoGRD")).Text;
                                dw_datos["pn_rechazado"] = "S";
                                dtT.Rows.Add(dw_datos);
                                i_datos_dev = i_datos_dev + 1;
                            }
                        }
                    }

                    if(cmbEstados.SelectedValue == "4" || cmbEstados.SelectedValue == "8")
                    {
                        if (i_detalle != i_datos)
                        {
                            OKMessageBox1.ShowMessage("Existe diferencia entre el numero de Pagares agregados " + i_detalle + " que los seleccionados " + i_datos + ", favor Agregar Selección");
                            return;
                        }
                    }
                }
            }



            string sPVError, sMensaje;
            string sauxcodigosucursal = "";

            if (lblacta_env_jef.Text == "SI" && cmbEstados.SelectedValue != "4")
            {
                OKMessageBox1.ShowMessage("Error: Ud. ha recuperado una acta de envio desde Jefatura la accion a seguir es Estado en Custodio");
                return;
            }

            if (lblacta_env_jef.Text == "XECLIENTE" && cmbEstados.SelectedValue != "8")
            {
                OKMessageBox1.ShowMessage("Error: Ud. ha recuperado una acta que solicito Jefatura la accion a seguir es Estado en Entregado a Jefatura");
                return;
            }


            if (cmbEstados.SelectedValue == "4" && lblacta_env_jef.Text == "SI") //devolucion cuando viene desde jefatura//PERFIL CUSTODIO, PANEL SUPERIOR EN AGENCIA SE GUARDA PARA DEVOLVER
            {//creditos rechazados devueltos a jefatura


                if (dtT.Rows.Count > 0) //CREDITOS POR DEVOLVER
                {
                    //sauxcodigosucursal = dtT.Rows[0]["pn_codigo_sucursal"].ToString();
                    //for (int i = 0; i < dtT.Rows.Count; i++)
                    //{
                    ////    if (sauxcodigosucursal != dtT.Rows[i]["pn_codigo_sucursal"].ToString())
                    ////    {
                    ////        //OKMessageBox1.ShowMessage("Error: No se puede generar acta de devolución para diferentes Agencias");
                    ////        //return;
                    ////    }
                    //}
                    sauxcodigosucursal = lblauxSucEnvia.Text;
                }

                if (dtT.Rows.Count==0)
                {
                    OKMessageBox1.ShowMessage("Error: No existe informacion para almacenar");
                    return;
                }
              

                if ((new clsControlPagares((objGeneral)Session["servidor"])).GuardarPagareActas("1", txtObservaciones.Text,
                                                                                             ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                             ((objUsario)Session["usuarios"]).SNombreMaquina, lblPerfil.Text,
                                                                                              "", "", sauxcodigosucursal, dtT, lblacta_env_jef.Text, i_datos_dev, out sOutPutSecuencial, out sOUTNumeroActa, out sOUTCodigoActa, out sMensaje, out sPVError, out sError))
                    {
                    if (sPVError.Length == 0)
                    {
                        if (i_datos_dev == 0)
                        {
                            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                            btnImprimirPDF.Enabled = false;

                        }
                        else
                        {
                            lblNumeroActa.Text = sOUTCodigoActa + "-" + sOUTNumeroActa;
                            OKMessageBox2.ShowMessage("La información se guardo exitosamente. No Acta: " + lblNumeroActa.Text);
                            btnImprimirPDF.Enabled = false;
                        }
                        cmdGrabar.Enabled = false;
                        btnBuscarActas.Enabled = false;
                    }
                    else
                    {
                        /*OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR INFORMACIÓN"+
                                                            "Mensaje:"+ sMensaje);*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACIÓN", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN");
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
                     

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                
            }

            #region envio pagares desde custodio a Jefatura estado Entregado a Jefatura

            if (cmbEstados.SelectedValue == "8" && lblacta_env_jef.Text == "XECLIENTE") //pagares solicitados por Jefatura rechazada la peticion
            {//creditos rechazados la solicitud para entregar al cliente

                if (dtT.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Error: No existe informacion para almacenar");
                    return;
                }

                if (dtT.Rows.Count > 0) //CREDITOS POR DEVOLVER
                {
                    if (i_datos_dev > 0)  // devuelto
                        sauxcodigosucursal = dtT.Rows[0]["pn_codigo_sucursal"].ToString();                   
                    else
                    {
                        sauxcodigosucursal = sCodSucursalRecibe; // entregados
                    }

                }              

                if ((new clsControlPagares((objGeneral)Session["servidor"])).GuardarPagareActas("8", txtObservaciones.Text,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                         ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SNombreMaquina, lblPerfil.Text,
                                                                                          "", "", sauxcodigosucursal, dtT, lblacta_env_jef.Text, i_detalle, out sOutPutSecuencial, out sOUTNumeroActa, out sOUTCodigoActa, out sMensaje, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (i_detalle == 0)
                        {
                            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                            btnImprimirPDF.Enabled = false;

                        }
                        else
                        {
                            lblNumeroActa.Text = sOUTCodigoActa + "-" + sOUTNumeroActa;
                            OKMessageBox2.ShowMessage("La información se guardo exitosamente. No Acta: " + lblNumeroActa.Text);
                            btnImprimirPDF.Enabled = false;
                        }
                        cmdGrabar.Enabled = false;
                        btnBuscarActas.Enabled = false;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR INFORMACIÓN" +
                                                            "Mensaje:" + sMensaje);
                    }

                   
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR INFORMACIÓN");
                }

            }
            #endregion

            //proceso general de almacenamiento
            if (lblacta_env_jef.Text != "XECLIENTE" &&  lblacta_env_jef.Text != "SI")//lblacta_env_jef.Text = "SI" revice custodio lblacta_env_jef.Text = "XECLIENTE"  entrega a jefatura

            {
                if (i_detalle == 0)
                {
                    OKMessageBox1.ShowMessage("No existe Pagares agregados para realizar el acta");
                    return;
                }
                //sauxcodigosucursal = "";
                //if (cmbEstados.SelectedValue == "1" /*|| cmbEstados.SelectedValue == "8"*/) // actas que genera 1 agencia 8 entregado a Jefatura
                //{
                //    if (dtT.Rows.Count > 0) //CREDITOS POR GENERAR ACTA
                //    {
                //        sauxcodigosucursal = dtT.Rows[0]["pn_codigo_sucursal"].ToString();
                ////        for (int i = 0; i < dtT.Rows.Count; i++)
                ////        {
                ////            if (sauxcodigosucursal != dtT.Rows[i]["pn_codigo_sucursal"].ToString())
                ////            {
                ////                OKMessageBox1.ShowMessage("Error: No se puede generar acta para diferentes Agencias");
                ////                return;
                ////            }
                ////        }
                //    }
                //}
                if(cmbEstados.SelectedValue == "6" && ddlRecive.SelectedValue=="99")// entregado a demanda
                {
                    sCodSucursalRecibe = ddlRecive.SelectedValue;
                }
                else
                {
                    sCodSucursalRecibe = "0";
                }
                
                if ((new clsControlPagares((objGeneral)Session["servidor"])).GuardarPagareActas(cmbEstados.SelectedValue, txtObservaciones.Text,
                                                                          ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                          ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                          ((objUsario)Session["usuarios"]).SNombreMaquina, lblPerfil.Text,
                                                                           "", "", sCodSucursalRecibe, dtT,"NO",0, out sOutPutSecuencial, out sOUTNumeroActa, out sOUTCodigoActa, out sMensaje, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (cmbEstados.SelectedValue == "1" || cmbEstados.SelectedValue == "5" || cmbEstados.SelectedValue == "6" || cmbEstados.SelectedValue == "8" || cmbEstados.SelectedValue == "9" || cmbEstados.SelectedValue == "10" || cmbEstados.SelectedValue == "11")
                        {

                            lblNumeroActa.Text = sOUTCodigoActa + "-" + sOUTNumeroActa;
                            OKMessageBox2.ShowMessage("La información se guardo exitosamente. No Acta: " + lblNumeroActa.Text);
                            cmdGrabar.Enabled = false;
                            btnImprimirPDF.Enabled = false;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                            cmdGrabar.Enabled = false;
                            btnImprimirPDF.Enabled = false;
                        }
                        //cmdProcesar_Click(null, null);
                        btnBuscarActas.Enabled = false;
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN");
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
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            cmdProcesar.Enabled = true;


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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void txtCodigoInst_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbInstitucion.SelectedValue = txtCodigoInst.Text;
        }
        catch
        {
            cmbInstitucion.SelectedIndex = 0;
            cmbInstitucion_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInst.Text = cmbInstitucion.SelectedValue;
    }

    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detallePagare"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detallePagare"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();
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
    }

    protected void btnBuscarActas_Click(object sender, EventArgs e)
    {
        //Iframe1.Attributes.Add("src", "CredPopupBuscaActasPagares.aspx?tipoRecepcion=U" + "&RolUsuario=" + ((objUsario)Session["usuarios"]).SCodigoRol + "&CodigoUsuario=" + ((objUsario)Session["usuarios"]).SCodigoUser);
        Iframe1.Attributes.Add("src", "CredPopupBuscaActasPagares.aspx?tipoRecepcion=U" + "&RolUsuario=" + lblPerfil.Text + "&CodigoUsuario=" + ((objUsario)Session["usuarios"]).SCodigoUser);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayBR()";
        ModalPopupExtender1.OnCancelScript = "CancelarBR()";
        ModalPopupExtender1.Show();
        if ((lblNumeroActa.Text.Length > 0) || (lblNumeroActaRecepcion.Text.Length > 0))
        {
            btnImprimirPDF.Enabled = true;
            cmdGrabar.Enabled = false;
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            //---Cuando se coloca toda la cabecera
            head.TotalWidth = page.Width;
            //--cuando se quiere colocar la imagen a la izquierda centro o derecha
            //head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\LogoCreaPagare.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //----toda la cabecera--
            head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    protected void btnImprimirPDF_Click(object sender, EventArgs e)
    {
        try
        {

            IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroActa=" + txtNumeroActa.Text /*+ sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor*/;
            ModalPopupExtender_DOCUPDF.Show();

            //string sPv_Error = "";

            //try
            //{
            //    DataSet ds = null;

            //    if (lblNumeroActa.Text.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage("No se puede imprimir el documento debido a que no exite el número de acta.");
            //        return;
            //    }

            //    try
            //    {
            //        ds = (new clsControlPagares((objGeneral)Session["servidor"])).DatosImpresion(lblNumeroActa.Text, out sPv_Error, out sError);
            //        if (sError.Length == 0)
            //        {
            //            if (sPv_Error.Length != 0)
            //            {
            //                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE BD : DATOS IMPRIMIR");
            //                return;
            //            }
            //        }
            //        else
            //        {
            //            OKMessageBox1.ShowMessage(sError, "ERROR : DATOS IMPRIMIR");
            //            return;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        StackTrace st = new StackTrace(ex, true);
            //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

            //        string fileName = frame.GetFileName();
            //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            //        int linea = frame.GetFileLineNumber();
            //        int columna = frame.GetFileColumnNumber();
            //        int codigo = frame.GetHashCode();

            //        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento recupera la información para la impresión." + "<br>" +
            //                                  "Mensaje de Error: " + ex.Message + "<br>" +
            //                                  "Número Línea: " + linea, "Exception : DATOS IMPRIMIR");
            //        return;
            //    }

            //    //---INICIO PDF

            //    StringWriter sw = new StringWriter();
            //    string html = sw.ToString();

            //    string sIP = Request.UserHostAddress;
            //    string fic = r.pathTemp + @"temp\ActaPagare_" + sIP + "-" + lblNumeroActa.Text + ".pdf";

            //    Document Doc = new Document(iTextSharp.text.PageSize.A4.Rotate());
            //    Doc.AddAuthor("Walter Acevedo");
            //    Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //    Doc.SetMargins(10.0f, 10.0f, 110f, 30f);
            //    iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            //    PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            //    writer.PageEvent = new PDFFooter();

            //    Doc.Open();

            //    #region PDF CABECERA
            //    try
            //    {
            //        Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            //        Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            //        //**************DATOS CABECERA************************
            //        PdfPTable DatCab = new PdfPTable(4);
            //        DatCab.WidthPercentage = 100;
            //        DatCab.TotalWidth = page.Width - 90;
            //        DatCab.LockedWidth = true;
            //        DatCab.HorizontalAlignment = 0;
            //        float[] widthstDatCred = new float[] { .1f, .5f, .1f, .2f };
            //        DatCab.SetWidths(widthstDatCred);
            //        DatCab.SpacingBefore = 10f;

            //        //---------------
            //        PdfPCell celd01 = new PdfPCell(new Phrase("FECHA: ", LetTitulos));
            //        celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd01.Padding = 0.07f;
            //        DatCab.AddCell(celd01);

            //        PdfPCell celd02 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_registro"].ToString()).ToString("dd/MM/yyyy"), LetDetalle));
            //        celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd02.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd02.Padding = 0.07f;
            //        DatCab.AddCell(celd02);

            //        PdfPCell celd03 = new PdfPCell(new Phrase("ENTREGA: ", LetTitulos));
            //        celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd03.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd03.Padding = 0.07f;
            //        DatCab.AddCell(celd03);

            //        PdfPCell celd04 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["entregado"].ToString(), LetDetalle));
            //        celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd04.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd04.Padding = 0.07f;
            //        DatCab.AddCell(celd04);
            //        //-----

            //        //-----
            //        PdfPCell celd05 = new PdfPCell(new Phrase("AGENCIA: ", LetTitulos));
            //        celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd05.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd05.Padding = 0.07f;
            //        DatCab.AddCell(celd05);

            //        PdfPCell celd06 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion"].ToString(), LetDetalle));
            //        celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd06.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd06.Padding = 0.07f;
            //        DatCab.AddCell(celd06);

            //        PdfPCell celd07 = new PdfPCell(new Phrase("SALIDA: ", LetTitulos));
            //        celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd07.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd07.Padding = 0.07f;
            //        DatCab.AddCell(celd07);

            //        PdfPCell celd08 = new PdfPCell(new Phrase("", LetDetalle));
            //        celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd08.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd08.Padding = 0.07f;
            //        DatCab.AddCell(celd08);
            //        //-----

            //        //-----
            //        PdfPCell celd09 = new PdfPCell(new Phrase("RESPONSABLE: ", LetTitulos));
            //        celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd09.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd09.Padding = 0.07f;
            //        DatCab.AddCell(celd09);

            //        PdfPCell celd010 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["responsable"].ToString(), LetDetalle));
            //        celd010.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd010.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd010.Padding = 0.07f;
            //        DatCab.AddCell(celd010);

            //        PdfPCell celd011 = new PdfPCell(new Phrase("No. ACTA: ", LetTitulos));
            //        celd011.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd011.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd011.Padding = 0.07f;
            //        DatCab.AddCell(celd011);

            //        PdfPCell celd012 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_acta"].ToString(), LetDetalle));
            //        celd012.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd012.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd012.Padding = 0.07f;
            //        DatCab.AddCell(celd012);
            //        //-----

            //        //-----
            //        PdfPCell celd013 = new PdfPCell(new Phrase("CARGO: ", LetTitulos));
            //        celd013.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd013.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd013.Padding = 0.07f;
            //        DatCab.AddCell(celd013);

            //        PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cargo"].ToString(), LetDetalle));
            //        celd014.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd014.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd014.Padding = 0.07f;
            //        DatCab.AddCell(celd014);

            //        PdfPCell celd015 = new PdfPCell(new Phrase("", LetTitulos));
            //        celd015.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd015.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd015.Padding = 0.07f;
            //        DatCab.AddCell(celd015);

            //        PdfPCell celd016 = new PdfPCell(new Phrase("", LetDetalle));
            //        celd016.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd016.HorizontalAlignment = Element.ALIGN_LEFT;
            //        celd016.Padding = 0.07f;
            //        DatCab.AddCell(celd016);

            //        Doc.Add(DatCab);
            //    }
            //    catch (Exception ex)
            //    {
            //        StackTrace st = new StackTrace(ex, true);
            //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

            //        string fileName = frame.GetFileName();
            //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            //        int linea = frame.GetFileLineNumber();
            //        int columna = frame.GetFileColumnNumber();
            //        int codigo = frame.GetHashCode();

            //        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la cabecera..." + "<br>" +
            //                                  "Mensaje de Error: " + ex.Message + "<br>" +
            //                                  "Número Línea: " + linea, "Exception : IMPRIMIR CABECERA");
            //        return;
            //    }
            //    #endregion

            //    #region PDF ENCABEZADO DETALLE
            //    try
            //    {
            //        Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
            //        Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            //        //**************DATOS CABECERA************************

            //        PdfPTable DatDetEn0 = new PdfPTable(12);
            //        DatDetEn0.WidthPercentage = 100;
            //        DatDetEn0.TotalWidth = page.Width - 90;
            //        //DatDetEn0.LockedWidth = true;
            //        DatDetEn0.HorizontalAlignment = 0;
            //        float[] widthstDatCred0 = new float[] { .05f, .1f, .3f, .2f, .2f, .2f, .09f, .09f, .09f, .09f, .3f, .3f };
            //        DatDetEn0.SetWidths(widthstDatCred0);
            //        DatDetEn0.SpacingBefore = 10f;

            //        PdfPTable DatDetEn = new PdfPTable(12);
            //        DatDetEn.WidthPercentage = 100;
            //        DatDetEn.TotalWidth = page.Width - 90;
            //        //DatDetEn.LockedWidth = true;
            //        DatDetEn.HorizontalAlignment = 0;
            //        float[] widthstDatCred = new float[] { .05f, .1f, .3f, .2f, .2f, .2f, .09f, .09f, .09f, .09f, .3f, .3f };
            //        DatDetEn.SetWidths(widthstDatCred);
            //        //DatDetEn.SpacingBefore = 10f;

            //        //---------------
            //        PdfPCell celd01 = new PdfPCell(new Phrase("\n\n\n\n\nNo\n\n\n\n", LetTitulos));
            //        celd01.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd01.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd01.Rowspan = 2;
            //        DatDetEn0.AddCell(celd01);

            //        PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\n\n\nNo. DE CRÉDITO\n\n\n\n", LetTitulos));
            //        celd02.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd02.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd02.Rowspan = 2;
            //        DatDetEn0.AddCell(celd02);

            //        PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\n\n\nNOMBRES\n\n\n\n", LetTitulos));
            //        celd03.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd03.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd03.Rowspan = 2;
            //        DatDetEn0.AddCell(celd03);

            //        PdfPCell celd04 = new PdfPCell(new Phrase("\n\n\n\n\nFECHA DEL CRÉDITO\n\n\n\n", LetTitulos));
            //        celd04.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd04.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd04.Rowspan = 2;
            //        DatDetEn0.AddCell(celd04);

            //        PdfPCell celd05 = new PdfPCell(new Phrase("\n\n\n\n\nVALOR DEL CRÉDITO\n\n\n\n", LetTitulos));
            //        celd05.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd05.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd05.Rowspan = 2;
            //        DatDetEn0.AddCell(celd05);

            //        PdfPCell celd06 = new PdfPCell(new Phrase("\n\n\n\n\nEDAD DEL SOCIO\n\n\n\n", LetTitulos));
            //        celd06.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd06.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd06.Rowspan = 2;
            //        DatDetEn0.AddCell(celd06);

            //        PdfPCell celd06a = new PdfPCell(new Phrase("DOCUMENTOS", LetTitulos));
            //        celd06a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd06a.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd06a.Colspan = 4;
            //        DatDetEn0.AddCell(celd06a);

            //        PdfPCell celd07 = new PdfPCell(new Phrase("\n\n\n\n\nDETALLE DEL BIEN\n\n\n\n", LetTitulos));
            //        celd07.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd07.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd07.Rowspan = 2;
            //        DatDetEn0.AddCell(celd07);

            //        PdfPCell celd08 = new PdfPCell(new Phrase("\n\n\n\n\nOBSERVACIÓN\n\n\n\n", LetTitulos));
            //        celd08.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd08.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd08.Rowspan = 2;
            //        DatDetEn0.AddCell(celd08);

            //        PdfPCell celd09 = new PdfPCell(new Phrase("PAGARE", LetTitulos));
            //        celd09.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd09.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd09.Rotation = 90;
            //        //celd09.Rowspan  = 1;
            //        celd09.Padding  = 12f;

            //        DatDetEn0.AddCell(celd09);

            //        PdfPCell celd010 = new PdfPCell(new Phrase("TABLA DE \n AMORTIZACIÓN", LetTitulos));
            //        celd010.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd010.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd010.Rotation = 90;
            //        //celd010.Rowspan  = 1;
            //        celd010.Padding = 10f;
            //        DatDetEn0.AddCell(celd010);

            //        PdfPCell celd011 = new PdfPCell(new Phrase("HIPOTECA", LetTitulos));
            //        celd011.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd011.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd011.Rotation = 90;
            //        //celd011.Rowspan  = 1;
            //        celd011.Padding = 12f;
            //        DatDetEn0.AddCell(celd011);

            //        PdfPCell celd012 = new PdfPCell(new Phrase("FORM \n ASEGURABILIDAD", LetTitulos));
            //        celd012.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //        celd012.HorizontalAlignment = Element.ALIGN_CENTER;
            //        celd012.Rotation = 90;
            //        //celd012.Rowspan  = 1;
            //        celd012.Padding = 10f;
            //        DatDetEn0.AddCell(celd012);

            //        Doc.Add(DatDetEn0);

            //        for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            //        {
            //            //---------------
            //            PdfPCell celd013 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["num_registro"].ToString(), LetDetalle));
            //            celd013.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd013.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd013);

            //            PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["numero_credito"].ToString(), LetDetalle));
            //            celd014.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd014.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd014);

            //            PdfPCell celd015 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["nombres_socio"].ToString(), LetDetalle));
            //            celd015.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd015.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd015);

            //            PdfPCell celd016 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"), LetDetalle));
            //            celd016.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd016.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd016);

            //            PdfPCell celd017 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["cant_soli"].ToString(), LetDetalle));
            //            celd017.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd017.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd017);

            //            PdfPCell celd018 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["edad_socio"].ToString(), LetDetalle));
            //            celd018.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd018.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd018);

            //            PdfPCell celd019 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["pagare"].ToString(), LetDetalle));
            //            celd019.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd019.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd019);

            //            PdfPCell celd020 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["tabla_amortizacion"].ToString(), LetDetalle));
            //            celd020.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd020.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd020);

            //            PdfPCell celd021 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["tiene_hipoteca"].ToString(), LetDetalle));
            //            celd021.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd021.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd021);

            //            PdfPCell celd022 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["form_asegurabilidad"].ToString(), LetDetalle));
            //            celd022.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd022.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd022);

            //            PdfPCell celd023 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["nombres_duenio_hipoteca"].ToString(), LetDetalle));
            //            celd023.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd023.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd023);

            //            PdfPCell celd024 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["descripcion_hipoteca"].ToString(), LetDetalle));
            //            celd024.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            //            celd024.HorizontalAlignment = Element.ALIGN_CENTER;
            //            DatDetEn.AddCell(celd024);
            //        }

            //        Doc.Add(DatDetEn);
            //    }
            //    catch (Exception ex)
            //    {
            //        StackTrace st = new StackTrace(ex, true);
            //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

            //        string fileName = frame.GetFileName();
            //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            //        int linea = frame.GetFileLineNumber();
            //        int columna = frame.GetFileColumnNumber();
            //        int codigo = frame.GetHashCode();

            //        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir encabezado detalle." + "<br>" +
            //                                  "Mensaje de Error: " + ex.Message + "<br>" +
            //                                  "Número Línea: " + linea, "Exception : IMPRIMIR ENCABEZADO DETALLE");
            //        return;
            //    }
            //    #endregion

            //    #region PDF PIE PAGINA
            //    try
            //    {
            //        Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            //        Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            //        //**************DATOS PIE PAGINA************************
            //        PdfPTable DatPiePagina = new PdfPTable(2);
            //        DatPiePagina.WidthPercentage = 100;
            //        DatPiePagina.TotalWidth = page.Width - 90;
            //        DatPiePagina.LockedWidth = true;
            //        DatPiePagina.HorizontalAlignment = 0;
            //        float[] widthstDatCred = new float[] { .3f, .3f };
            //        DatPiePagina.SetWidths(widthstDatCred);
            //        DatPiePagina.SpacingBefore = 10f;

            //        //---------------
            //        PdfPCell celd01 = new PdfPCell(new Phrase("Los documentos antes señalados, son entregados para el custodio y aquellos documentos que se " +
            //                                                  "encuentran pendientes, me comprometo a la entrega de los mismos a la brevedad posible.", LetDetalle));
            //        celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd01.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            //        celd01.Colspan = 2;
            //        DatPiePagina.AddCell(celd01);
            //        //-----

            //        //-----
            //        PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\nENTREGA" + "\n\n\n\n\n" +
            //                                                  ds.Tables[0].Rows[0]["responsable"].ToString() + "\n" +
            //                                                  ds.Tables[0].Rows[0]["usu_cargo"].ToString() + "\n" +
            //                                                  "CREA", LetTitulos));
            //        celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd02.HorizontalAlignment = Element.ALIGN_CENTER;
            //        DatPiePagina.AddCell(celd02);

            //        PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
            //                                                  ds.Tables[0].Rows[0]["nombre_recibe"].ToString().Replace("?","ú") + "\n" +
            //                                                  ds.Tables[0].Rows[0]["cargo_recibe"].ToString() + "\n" +
            //                                                  "CREA", LetTitulos));
            //        celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //        celd03.HorizontalAlignment = Element.ALIGN_CENTER;
            //        DatPiePagina.AddCell(celd03);

            //        Doc.Add(DatPiePagina);

            //    }
            //    catch (Exception ex)
            //    {
            //        StackTrace st = new StackTrace(ex, true);
            //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

            //        string fileName = frame.GetFileName();
            //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            //        int linea = frame.GetFileLineNumber();
            //        int columna = frame.GetFileColumnNumber();
            //        int codigo = frame.GetHashCode();

            //        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir el pie de pagina." + "<br>" +
            //                                  "Mensaje de Error: " + ex.Message + "<br>" +
            //                                  "Número Línea: " + linea, "Exception : IMPRIMIR PIE PAGINA");
            //    }
            //    #endregion

            //    Doc.Close();
            //    string path = fic;


            //    IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroFactura="+ path /*+ sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor*/;
            //    ModalPopupExtender_DOCUPDF.Show();

            //    //WebClient client = new WebClient();
            //    //Byte[] buffer = client.DownloadData(path);

            //    //if (buffer != null)
            //    //{
            //    //    Response.ContentType = "application/pdf";

            //    //    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

            //    //    Response.TransmitFile(path);
            //    //}
            //}
            //catch (Exception ex)
            //{
            //    StackTrace st = new StackTrace(ex, true);
            //    StackFrame frame = st.GetFrame(st.FrameCount - 1);

            //    string fileName = frame.GetFileName();
            //    string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            //    int linea = frame.GetFileLineNumber();
            //    int columna = frame.GetFileColumnNumber();
            //    int codigo = frame.GetHashCode();

            //    OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir el documento." + "<br>" +
            //                              "Mensaje de Error: " + ex.Message + "<br>" +
            //                              "Número Línea: " + linea, "Exception : IMPRIMIR");
            //}
        }
        catch (Exception ex)
        {
            //OKMessageBox1.ShowMessage("Error en realizar Impresion" + ex);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroActa_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroActa.Text = txtNumeroActa.Text;

        //OKMessageBox1.ShowMessage(txtNumeroActa.Text +"-" +txtEntSali.Text );
        //return;

        BuscarDatos(txtEntSali.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkAgregarTodos_Click(object sender, EventArgs e)
    {
        try
        {
            if (grdDatos.Rows.Count == 0)
                return;
           

            DataTable dtDetalle = (DataTable)ViewState["detallePagare"];
            int ibandera = 0;
            string spagare = "";

            for (int i = 0; i < grdDatos.Rows.Count; i++)
            {
                if (((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccion")).Checked == true)
                {
                    //DataRow[] resulta = dtDetalle.Select("numero_credito='" + ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text + "'");
                    spagare = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                    //if (cmbEstados.SelectedValue == "1" || cmbEstados.SelectedValue == "4") //  considerar la validacion de observacion de hipoteca si es en agencia o custodio
                    //{
                    //16-03-2021
                    if ((lblacta_env_jef.Text == "SI" && ((Label)grdDatos.Rows[i].FindControl("lblReprogramadoGRD")).Text == "N") || (lblacta_env_jef.Text != "SI" && ((Label)grdDatos.Rows[i].FindControl("lblReprogramadoGRD")).Text == "S"))
                    {
                        if ((lblPerfil.Text == "CUSTODIO" && ((Label)grdDatos.Rows[i].FindControl("lblCodigoEstadoGRD")).Text == "10")) //la validacion de la obseracion de hipoteca no es obligatoria en perfil jefe de agencia y estado 10 sol custodio y 2 por entregar al cliente
                        {
                        }
                        else
                        {
                            if (((Label)grdDatos.Rows[i].FindControl("lblTieneHipotecaGRD")).Text == "1")
                            {
                                if (((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRD")).Text.Length < 5)
                                {
                                    OKMessageBox1.ShowMessage("El credito " + spagare + " tiene una hipoteca, tiene que ingresar la observación.");
                                    return;
                                }
                            }
                        }
                    }


                    //if ((ibandera==0) && (lblPerfil.Text != "CUSTODIO"))
                    //{
                    //    dtDetalle.Clear();
                    //    ViewState.Add("detallePagare", dtDetalle);
                    //}

                    DataRow[] resulta = dtDetalle.Select("numero_credito='" + spagare + "'");
                    if (resulta.Count() == 0)
                    {
                        /*OKMessageBox1.ShowMessage("El credito " + spagare + " ya esta agregado para generar el acta.");
                        return;*/

                        dtDetalle.Rows.Add(((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text,  //numero_credito
                                                  ((Label)grdDatos.Rows[i].FindControl("lblCodigoSocio")).Text,  // codigo_socio
                                                  ((Label)grdDatos.Rows[i].FindControl("lblNombreSocioGRD")).Text,  // nombre_socio
                                                  ((Label)grdDatos.Rows[i].FindControl("lblFechaEntregaGRD")).Text,  // fecha_credito
                                                  ((Label)grdDatos.Rows[i].FindControl("lblValroGRD")).Text,  // cant_soli
                                                  ((Label)grdDatos.Rows[i].FindControl("lblValorPendienteGRD")).Text,  // saldo_capital
                                                  ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRD")).Text,   // observaciones
                                                  ((Label)grdDatos.Rows[i].FindControl("lblCodigoEstadoGRD")).Text,
                                                  ((Label)grdDatos.Rows[i].FindControl("lblNroActaGRD")).Text,  // Numero_acta_anterior
                                                  ((Label)grdDatos.Rows[i].FindControl("lblCodSucursalGRD")).Text,
                                                  ((Label)grdDatos.Rows[i].FindControl("lblReprogramadoGRD")).Text);

                        ViewState["detallePagare"] = dtDetalle;
                        grdDetalle.DataSource = dtDetalle;
                        grdDetalle.DataBind();
                    }


                    //}
                    //else
                    //{
                    //    OKMessageBox1.ShowMessage("El crédito seleccionado ya se agrego anteriormente." + "<br>" +
                    //                              "Número de crédito: " + resulta[0]["numero_credito"].ToString());
                    //    break;
                    //}

                    ibandera = 1;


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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR TODOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR TODOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbEstadoCon_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        sEstadosPagare("P", lblPerfil.Text, cmbEstadoCon.SelectedValue, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            //***procesos
            cmbEstados.DataTextField = "descripcion";
            cmbEstados.DataValueField = "codigo_estado";
            cmbEstados.DataSource = ds.Tables[0];
            cmbEstados.DataBind();

            cmbEstados_SelectedIndexChanged(null, null);
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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
        Response.Redirect("controlpagaresadmin.aspx");
    }

    protected void chkSeleccionaTodos_CheckedChanged(object sender, EventArgs e)
    {
        try
        {

            System.Drawing.Color c = new System.Drawing.Color();
            c = System.Drawing.Color.Yellow;

            if (chkSeleccionaTodos.Checked == true)
            {
                for (int i = 0; i < grdDatos.Rows.Count; i++)
                {
                    ((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccion")).Checked = true;
                    grdDatos.Rows[i].BackColor = c;
                }

            }
            else
            {
                for (int i = 0; i < grdDatos.Rows.Count; i++)
                {

                    ((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccion")).Checked = false;
                    grdDatos.Rows[i].BackColor = System.Drawing.Color.White;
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR TODOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR TODOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


    }

    protected void chkSeleccion_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdDatos, "chkSeleccion", c, out Error);
        chkSeleccionaTodos.Checked = false;
        if (Error.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES CONCEPTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void selectOpcion(GridView grd, string schk, System.Drawing.Color c, out string Error)
    {
        try
        {
            Error = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;
                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;

                }
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : SELCCIONAR OPCIONES <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OPCIONES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OPCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImpPDFcontrolPag_Click(object sender, EventArgs e)
    {
        imprimirActaControlPag();
    }

    private void imprimirActaControlPag()
    {
        string sPv_Error = "";

        try
        {
            DataSet ds = null;

            if (lblNumeroActa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede imprimir el documento debido a que no exite el número de acta.");
                return;
            }

            try
            {
                ds = (new clsControlPagares((objGeneral)Session["servidor"])).DatosImpresion(lblNumeroActa.Text, out sPv_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length != 0)
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRIMIR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRIMIR");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRIMIR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRIMIR");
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS IMPRIMIR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //---INICIO PDF

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ActaPagare_" + sIP + "-" + lblNumeroActa.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4.Rotate());
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(10.0f, 10.0f, 110f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            #region PDF CABECERA
            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(4);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .5f, .1f, .2f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("FECHA: ", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                celd01.Padding = 0.07f;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_registro"].ToString()).ToString("dd/MM/yyyy"), LetDetalle));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                celd02.Padding = 0.07f;
                DatCab.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("ENTREGA: ", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                celd03.Padding = 0.07f;
                DatCab.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["entregado"].ToString(), LetDetalle));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                celd04.Padding = 0.07f;
                DatCab.AddCell(celd04);
                //-----

                //-----
                PdfPCell celd05 = new PdfPCell(new Phrase("AGENCIA: ", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                celd05.Padding = 0.07f;
                DatCab.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion"].ToString(), LetDetalle));
                celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                celd06.Padding = 0.07f;
                DatCab.AddCell(celd06);

                PdfPCell celd07 = new PdfPCell(new Phrase("SALIDA: ", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                celd07.Padding = 0.07f;
                DatCab.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["salida"].ToString(), LetDetalle));
                celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                celd08.Padding = 0.07f;
                DatCab.AddCell(celd08);
                //-----

                //-----
                PdfPCell celd09 = new PdfPCell(new Phrase("RESPONSABLE: ", LetTitulos));
                celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd09.HorizontalAlignment = Element.ALIGN_LEFT;
                celd09.Padding = 0.07f;
                DatCab.AddCell(celd09);

                PdfPCell celd010 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["responsable"].ToString(), LetDetalle));
                celd010.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd010.HorizontalAlignment = Element.ALIGN_LEFT;
                celd010.Padding = 0.07f;
                DatCab.AddCell(celd010);

                PdfPCell celd011 = new PdfPCell(new Phrase("No. ACTA: ", LetTitulos));
                celd011.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd011.HorizontalAlignment = Element.ALIGN_LEFT;
                celd011.Padding = 0.07f;
                DatCab.AddCell(celd011);

                PdfPCell celd012 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_acta"].ToString(), LetDetalle));
                celd012.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd012.HorizontalAlignment = Element.ALIGN_LEFT;
                celd012.Padding = 0.07f;
                DatCab.AddCell(celd012);
                //-----

                //-----
                PdfPCell celd013 = new PdfPCell(new Phrase("CARGO: ", LetTitulos));
                celd013.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd013.HorizontalAlignment = Element.ALIGN_LEFT;
                celd013.Padding = 0.07f;
                DatCab.AddCell(celd013);

                PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cargo"].ToString(), LetDetalle));
                celd014.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd014.HorizontalAlignment = Element.ALIGN_LEFT;
                celd014.Padding = 0.07f;
                DatCab.AddCell(celd014);

                PdfPCell celd015 = new PdfPCell(new Phrase("", LetTitulos));
                celd015.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd015.HorizontalAlignment = Element.ALIGN_LEFT;
                celd015.Padding = 0.07f;
                DatCab.AddCell(celd015);

                PdfPCell celd016 = new PdfPCell(new Phrase("", LetDetalle));
                celd016.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd016.HorizontalAlignment = Element.ALIGN_LEFT;
                celd016.Padding = 0.07f;
                DatCab.AddCell(celd016);

                Doc.Add(DatCab);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la cabecera..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR CABECERA");
                return;
            }
            #endregion

            #region PDF ENCABEZADO DETALLE
            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                //**************DATOS CABECERA************************

                PdfPTable DatDetEn0 = new PdfPTable(12);
                DatDetEn0.WidthPercentage = 100;
                DatDetEn0.TotalWidth = page.Width - 90;
                //DatDetEn0.LockedWidth = true;
                DatDetEn0.HorizontalAlignment = 0;
                float[] widthstDatCred0 = new float[] { .05f, .1f, .3f, .2f, .2f, .2f, .09f, .09f, .09f, .09f, .3f, .3f };
                DatDetEn0.SetWidths(widthstDatCred0);
                DatDetEn0.SpacingBefore = 10f;

                PdfPTable DatDetEn = new PdfPTable(12);
                DatDetEn.WidthPercentage = 100;
                DatDetEn.TotalWidth = page.Width - 90;
                //DatDetEn.LockedWidth = true;
                DatDetEn.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .05f, .1f, .3f, .2f, .2f, .2f, .09f, .09f, .09f, .09f, .3f, .3f };
                DatDetEn.SetWidths(widthstDatCred);
                //DatDetEn.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("\n\n\n\n\nNo\n\n\n\n", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                celd01.Rowspan = 2;
                DatDetEn0.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\n\n\nNo. DE CRÉDITO\n\n\n\n", LetTitulos));
                celd02.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                celd02.Rowspan = 2;
                DatDetEn0.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\n\n\nNOMBRES\n\n\n\n", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                celd03.Rowspan = 2;
                DatDetEn0.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase("\n\n\n\n\nFECHA DEL CRÉDITO\n\n\n\n", LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd04.HorizontalAlignment = Element.ALIGN_CENTER;
                celd04.Rowspan = 2;
                DatDetEn0.AddCell(celd04);

                PdfPCell celd05 = new PdfPCell(new Phrase("\n\n\n\n\nVALOR DEL CRÉDITO\n\n\n\n", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd05.HorizontalAlignment = Element.ALIGN_CENTER;
                celd05.Rowspan = 2;
                DatDetEn0.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase("\n\n\n\n\nEDAD DEL SOCIO\n\n\n\n", LetTitulos));
                celd06.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd06.HorizontalAlignment = Element.ALIGN_CENTER;
                celd06.Rowspan = 2;
                DatDetEn0.AddCell(celd06);

                PdfPCell celd06a = new PdfPCell(new Phrase("DOCUMENTOS", LetTitulos));
                celd06a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd06a.HorizontalAlignment = Element.ALIGN_CENTER;
                celd06a.Colspan = 4;
                DatDetEn0.AddCell(celd06a);

                PdfPCell celd07 = new PdfPCell(new Phrase("\n\n\n\n\nDETALLE DEL BIEN\n\n\n\n", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd07.HorizontalAlignment = Element.ALIGN_CENTER;
                celd07.Rowspan = 2;
                DatDetEn0.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase("\n\n\n\n\nOBSERVACIÓN\n\n\n\n", LetTitulos));
                celd08.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd08.HorizontalAlignment = Element.ALIGN_CENTER;
                celd08.Rowspan = 2;
                DatDetEn0.AddCell(celd08);

                PdfPCell celd09 = new PdfPCell(new Phrase("PAGARE", LetTitulos));
                celd09.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd09.HorizontalAlignment = Element.ALIGN_CENTER;
                celd09.Rotation = 90;
                //celd09.Rowspan  = 1;
                celd09.Padding = 12f;

                DatDetEn0.AddCell(celd09);

                PdfPCell celd010 = new PdfPCell(new Phrase("TABLA DE \n AMORTIZACIÓN", LetTitulos));
                celd010.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd010.HorizontalAlignment = Element.ALIGN_CENTER;
                celd010.Rotation = 90;
                //celd010.Rowspan  = 1;
                celd010.Padding = 10f;
                DatDetEn0.AddCell(celd010);

                PdfPCell celd011 = new PdfPCell(new Phrase("HIPOTECA", LetTitulos));
                celd011.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd011.HorizontalAlignment = Element.ALIGN_CENTER;
                celd011.Rotation = 90;
                //celd011.Rowspan  = 1;
                celd011.Padding = 12f;
                DatDetEn0.AddCell(celd011);

                PdfPCell celd012 = new PdfPCell(new Phrase("FORM \n ASEGURABILIDAD", LetTitulos));
                celd012.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd012.HorizontalAlignment = Element.ALIGN_CENTER;
                celd012.Rotation = 90;
                //celd012.Rowspan  = 1;
                celd012.Padding = 10f;
                DatDetEn0.AddCell(celd012);

                Doc.Add(DatDetEn0);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    //---------------
                    PdfPCell celd013 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["num_registro"].ToString(), LetDetalle));
                    celd013.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd013.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd013);

                    PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["numero_credito"].ToString(), LetDetalle));
                    celd014.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd014.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd014);

                    PdfPCell celd015 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["nombres_socio"].ToString(), LetDetalle));
                    celd015.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd015.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd015);

                    PdfPCell celd016 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"), LetDetalle));
                    celd016.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd016.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd016);

                    PdfPCell celd017 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["cant_soli"].ToString(), LetDetalle));
                    celd017.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd017.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd017);

                    PdfPCell celd018 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["edad_socio"].ToString(), LetDetalle));
                    celd018.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd018.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd018);

                    PdfPCell celd019 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["pagare"].ToString(), LetDetalle));
                    celd019.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd019.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd019);

                    PdfPCell celd020 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["tabla_amortizacion"].ToString(), LetDetalle));
                    celd020.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd020.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd020);

                    PdfPCell celd021 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["tiene_hipoteca"].ToString(), LetDetalle));
                    celd021.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd021.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd021);

                    PdfPCell celd022 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["form_asegurabilidad"].ToString(), LetDetalle));
                    celd022.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd022.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd022);

                    PdfPCell celd023 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["nombres_duenio_hipoteca"].ToString(), LetDetalle));
                    celd023.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd023.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd023);

                    PdfPCell celd024 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["descripcion_hipoteca"].ToString(), LetDetalle));
                    celd024.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd024.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd024);
                }

                Doc.Add(DatDetEn);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir encabezado detalle." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR ENCABEZADO DETALLE");
                return;
            }
            #endregion

            #region PDF PIE PAGINA
            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                //**************DATOS PIE PAGINA************************
                PdfPTable DatPiePagina = new PdfPTable(2);
                DatPiePagina.WidthPercentage = 100;
                DatPiePagina.TotalWidth = page.Width - 90;
                DatPiePagina.LockedWidth = true;
                DatPiePagina.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .3f, .3f };
                DatPiePagina.SetWidths(widthstDatCred);
                DatPiePagina.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("Los documentos antes señalados, son entregados para el custodio y aquellos documentos que se " +
                                                          "encuentran pendientes, me comprometo a la entrega de los mismos a la brevedad posible.", LetDetalle));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd01.Colspan = 2;
                DatPiePagina.AddCell(celd01);
                //-----

                //-----
                PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\nENTREGA" + "\n\n\n\n\n" +
                                                          ds.Tables[0].Rows[0]["responsable"].ToString() + "\n" +
                                                          ds.Tables[0].Rows[0]["usu_cargo"].ToString() + "\n" +
                                                          "CREA", LetTitulos));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                DatPiePagina.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                                          ds.Tables[0].Rows[0]["nombre_recibe"].ToString().Replace("?", "ú") + "\n" +
                                                          ds.Tables[0].Rows[0]["cargo_recibe"].ToString() + "\n" +
                                                          "CREA", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                DatPiePagina.AddCell(celd03);

                Doc.Add(DatPiePagina);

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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir el pie de pagina." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR PIE PAGINA");
            }
            #endregion

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "inline;filename=" + path);

                Response.TransmitFile(path);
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



    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlSucursales.SelectedValue = "100";
        }
    }

    protected void ddlRecive_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlRecive.SelectedValue = "100";
        }
    }

    protected void chkReprogramados_CheckedChanged(object sender, EventArgs e)
    {
        if (chkReprogramados.Checked == true)
        {
            txtCodigoI.Enabled = false;
            txtCodigoF.Enabled = false;
            txtnumcredito.Enabled = false;
            cmbEstadoCon.Enabled = false;
            txtCodigoI.Text = "";
            txtCodigoF.Text = "";
            txtnumcredito.Text = "";


        }
        else
        {
            txtCodigoI.Enabled = true;
            txtCodigoF.Enabled = true;
            txtnumcredito.Enabled = true;
            cmbEstadoCon.Enabled = true;
        }
    }

    //protected void grdDatos_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    
    //    try
    //    {
    //        //if (e.Row.RowType == DataControlRowType.DataRow)
    //        //{
    //        //    if (chkReprogramados.Checked == true)
    //        //    {
    //        //        //e.Row.Cells[14].Visible = true;
    //        //        e.Row.Cells[11].TemplateControl.Visible = true;
    //        //        //e.Row.Cells[12].Visible = true;
    //        //    }
    //        //    else
    //        //    {
    //        //        //e.Row.Cells[14].Visible = false;

    //        //        e.Row.Cells[14].Visible = false;
    //        //        //e.Row.Cells[13].Visible = false;
    //        //    }
    //        //}

            
    //    }
    //    catch (Exception ex)
    //    {
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

    //        OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar la parametrización del control Pagare." + "<br>" +
    //                                  "Mensaje de Error: " + ex.Message + "<br>" +
    //                                  "Número Línea: " + linea + "<br>" +
    //                                  "Nombre del Archivo: " + fileName + "<br>", "Exception : control Pagare");
    //    }
    //}

    
}
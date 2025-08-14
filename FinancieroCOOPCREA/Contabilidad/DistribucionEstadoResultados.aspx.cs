using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Contabilidad_DistribucionEstadoResultados : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Q_8DISTRI_EST_REULTADOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSi1_Click);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSi2_Click);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            TipoDocumentos(out sMensajeError, out sEtiqueta);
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

            CargarSucursales("-1", out sMensajeError, out sEtiqueta);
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
    }

    private void HabilitaBotones(bool sTrueFalse)
    {
        btnGuadar.Enabled = sTrueFalse;
        btnEliminar.Enabled = sTrueFalse;
        btnGenerarConta.Enabled = sTrueFalse;
        btnGenerarEstaResult.Enabled = sTrueFalse;
    }
    private void TipoDocumentos(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        "1", "", "", out sError);
            if (sError.Length == 0)
            {
                cmbTipoDoc.DataValueField = "tip_doc_codigo";
                cmbTipoDoc.DataTextField = "tip_doc_descripcion";
                cmbTipoDoc.DataSource = dt.Tables[0];
                cmbTipoDoc.DataBind();

                cmbTipoDoc_SelectedIndexChanged(null, null);
            }
            else
            {
                sMensajeError = "ERROR : DATOS TIPO DOCUMENTO";
                sEtiqueta = sError;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Exception : DATOS TIPO DOCUMENTO";
            sEtiqueta = "" + ex;
        }
    }

    private void CargarSucursales(string sNumeroDistribucion, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        string PV_Error;
        try
        {
            DataSet dt = (new clsDistribucionEstResultados((objGeneral)Session["servidor"])).SusursalesDistribucion(sNumeroDistribucion, ((objUsario)Session["usuarios"]).SCodigoEmp, out PV_Error, out sError);
            if (PV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdSucursales.DataSource = dt.Tables[0];
                    grdSucursales.DataBind();
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR SUCURSALES";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : CARGAR SUCURSALES";
                sMensajeError = PV_Error;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR SUCURSALES";
            sMensajeError = "" + ex;
        }
    }

    private void BusquedaDisEstResult(out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";

        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            HabilitaBotones(true);
            DataSet ds = (new clsDistribucionEstResultados((objGeneral)Session["servidor"])).BuscaDistribucionEstResul("CD", lblNumeroDistribucion.Text,
                                                                                             "01/01/1900", "01/01/1900", ((objUsario)Session["usuarios"]).SCodigoPer, "0",
                                                                                             out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    cmbTipoDoc.SelectedValue = ds.Tables[0].Rows[0]["TIP_DOC_CODIGO"].ToString();
                    txtConcepto.Text = ds.Tables[0].Rows[0]["COM_CONCEPTO"].ToString();
                    txtFecha.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_CONTABILIZA"].ToString()).ToString("dd/MM/yyyy");
                    lblEstadoAUX.Text = ds.Tables[0].Rows[0]["ESTADO"].ToString();

                    if (ds.Tables[0].Rows[0]["ESTADO"].ToString() == "N")
                    {
                        lblEstado.Text = "NORMAL";
                        lblEstado.ForeColor = System.Drawing.ColorTranslator.FromHtml("#000066");
                    }
                    else
                    {
                        lblEstado.Text = "ANULADO";
                        lblEstado.ForeColor = System.Drawing.Color.DarkRed;

                        HabilitaBotones(false);
                    }

                    lblEstadoContabilidadAUX.Text = ds.Tables[0].Rows[0]["CONTABILIZADO"].ToString();

                    if (ds.Tables[0].Rows[0]["CONTABILIZADO"].ToString() == "N")
                    {
                        lnkBtnEstadoConta.Text = "SIN CONTA.";
                    }
                    else
                    {
                        lnkBtnEstadoConta.Text = ds.Tables[0].Rows[0]["CONTABILIZADO"].ToString();
                        HabilitaBotones(false);
                    }

                    grdEstadoResultados.DataSource = ds.Tables[1];
                    grdEstadoResultados.DataBind();
                }
                else
                {
                    sMensajeError = "MENSAJE_BD : RECUEPRAR INFORMACIÓN";
                    sEtiqueta = "";
                }
            }
            else
            {
                sMensajeError = "ERROR : RECUEPRAR INFORMACIÓN";
                sEtiqueta = sError;
            }
        }
        catch (Exception ex)
        {
            HabilitaBotones(false);
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : RECUEPRAR INFORMACIÓN";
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

    private void GuardarDistribucion(string sOpcion, string sNumeroDistribucion, string sTipoDocumento, string sFechaConta,
                                     string sComConcepto, string sEstado, DataSet ds, out string sContabilizado,
                                     out string sNumeroDistribucionOut, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sContabilizado = "";
        sNumeroDistribucionOut = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (new clsDistribucionEstResultados((objGeneral)Session["servidor"]).GuardarDistribucionEstResultados(sOpcion, sNumeroDistribucion, sTipoDocumento, sFechaConta,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, sComConcepto, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, sEstado, ds,
                                                                                  out sNumeroDistribucionOut, out sContabilizado, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : " + sOpcion + " DISTRIBUCIÓN EST. RESULTADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sOpcion + " DISTRIBUCIÓN EST. RESULTADOS";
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

            sEtiqueta = "Exception : " + sOpcion + " DISTRIBUCIÓN";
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

    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue;
    }

    protected void btnGenerarEstaResult_Click(object sender, EventArgs e)
    {
        try
        {
            String sNumNivel, sMensajeError;
            DateTime sFecha = Convert.ToDateTime(txtFechaFinal.Text);
            Decimal sTotal = 0;

            string sValidaFecha = (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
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

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosBGBR(sFecha.Month.ToString().Length == 1 ? "0" + sFecha.Month.ToString() : sFecha.Month.ToString(), "1",
                                                                                           "999999999999999",TxtFechaInicial.Text,txtFechaFinal.Text,
                                                                                           "10", ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,"0",
                                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                           "1", "ER","N","G",out sNumNivel, out sError);
            if (sError.Length == 0)
            {
                DataTable dtEstResult = new DataTable();

                dtEstResult.Columns.Add("CODIGO_CUENTA");
                dtEstResult.Columns.Add("DESCRIPCION");
                dtEstResult.Columns.Add("CUE_GRUP_MOV");
                dtEstResult.Columns.Add("TOTAL");
               
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString().Substring(0, 1) == "5")
                        sTotal = Convert.ToDecimal(ds.Tables[0].Rows[i]["TOTAL"].ToString()) * -1;
                    else
                        sTotal = Convert.ToDecimal(ds.Tables[0].Rows[i]["TOTAL"].ToString());

                    DataRow dr = dtEstResult.NewRow();

                    dr["CODIGO_CUENTA"] = ds.Tables[0].Rows[i]["CODIGO_CUENTA"].ToString();
                    dr["DESCRIPCION"] = ds.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                    dr["CUE_GRUP_MOV"] = ds.Tables[0].Rows[i]["CUE_GRUP_MOV"].ToString();
                    dr["TOTAL"] = sTotal;

                    dtEstResult.Rows.Add(dr);
                }

                grdEstadoResultados.DataSource = dtEstResult;
                grdEstadoResultados.DataBind();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ESTADO DE RESULTADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ESTADO DE RESULTADOS");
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ESTADO DE RESULTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ESTADO DE RESULTADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuadar_Click(object sender, EventArgs e)
    {
        try
        {
            string sContabilizado, sNumeroDistribucion, sMesajeError, sEtiqueta;
            DataSet ds = new DataSet();

            if (lblEstadoAUX.Text == "A")
            {
                OKMessageBox1.ShowMessage("No se puede guardar la información porque se encuentra ANULADA.");
                return;
            }

            if (lblEstadoContabilidadAUX.Text.Length != 0)
            {
                if (lblEstadoContabilidadAUX.Text != "N")
                {
                    OKMessageBox1.ShowMessage("No se puede guardar la información porque se encuentra CONTABILIZADA.");
                    return;
                }
            }

            DataTable dtSucursales = new DataTable();

            dtSucursales.Columns.Add("pn_codigo_sucursal");
            dtSucursales.Columns.Add("pn_porc_distribuye");

            for (int i = 0; i < grdSucursales.Rows.Count; i++)
            {
                DataRow dr = dtSucursales.NewRow();

                dr["pn_codigo_sucursal"] = ((Label)grdSucursales.Rows[i].FindControl("lblCodSucursalGRDSUCUR")).Text;
                dr["pn_porc_distribuye"] = ((TextBox)grdSucursales.Rows[i].FindControl("txtPorcentajeGRDSUC")).Text;

                dtSucursales.Rows.Add(dr);
            }

            DataTable dtEstResult = new DataTable();

            dtEstResult.Columns.Add("pv_cue_codigo");
            dtEstResult.Columns.Add("pv_descripcion");
            dtEstResult.Columns.Add("pv_cue_grup_mov");
            dtEstResult.Columns.Add("pn_total");

            for (int i = 0; i < grdEstadoResultados.Rows.Count; i++)
            {
                DataRow dr = dtEstResult.NewRow();

                dr["pv_cue_codigo"] = ((Label)grdEstadoResultados.Rows[i].FindControl("lblCuentaCodigoGRDESTRESULT")).Text;
                dr["pv_descripcion"] = ((Label)grdEstadoResultados.Rows[i].FindControl("lblDescripcionCodigoGRDESTRESULT")).Text;
                dr["pv_cue_grup_mov"] = ((Label)grdEstadoResultados.Rows[i].FindControl("lblCuentaGrupoMoviGRDESTRESULT")).Text;
                dr["pn_total"] = ((Label)grdEstadoResultados.Rows[i].FindControl("lblTotalGRDESTRESULT")).Text.Replace(",","");

                dtEstResult.Rows.Add(dr);
            }


            ds.Tables.Add(dtSucursales);
            ds.Tables.Add(dtEstResult);

            
            GuardarDistribucion("GRABAR", lblNumeroDistribucion.Text, txtTipoDoc.Text, txtFecha.Text, txtConcepto.Text, "N", ds,
                                out sContabilizado, out sNumeroDistribucion, out sMesajeError, out sEtiqueta);
            if (sMesajeError.Length == 0)
            {
                lblNumeroDistribucion.Text = sNumeroDistribucion;
                txtNumeroDistribucion.Text = sNumeroDistribucion;

                if (sContabilizado == "N")
                    lnkBtnEstadoConta.Text = "SIN CONTA.";

                if (sContabilizado == "S")
                    lnkBtnEstadoConta.Text = "CONTABILIZADO";


                txtNumeroDistribucion_TextChanged(null, null);

                OKMessageBox1.ShowMessage("La información se ha guardado exitosamente...");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMesajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupDistribucionEstResult.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtNumeroDistribucion_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if(txtNumeroDistribucion.Text.Length != 0)
            lblNumeroDistribucion.Text = txtNumeroDistribucion.Text;


        BusquedaDisEstResult(out sMensajeError, out sEtiqueta);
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

        CargarSucursales(lblNumeroDistribucion.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Anular la Información?");
    }

    protected void btnSi1_Click(object sender, EventArgs e)
    {
        string sContabilizado, sNumeroDistribucion, sMesajeError, sEtiqueta;
        DataSet ds = null;

        if (lblEstadoAUX.Text == "A")
        {
            OKMessageBox1.ShowMessage("La información se encuentra ANULADA.");
            return;
        }

        GuardarDistribucion("ELIMINAR", lblNumeroDistribucion.Text, txtTipoDoc.Text, txtFecha.Text, txtConcepto.Text, "N", ds,
                            out sContabilizado, out sNumeroDistribucion, out sMesajeError, out sEtiqueta);
        if (sMesajeError.Length == 0)
        {
            lblNumeroDistribucion.Text = sNumeroDistribucion;
            txtNumeroDistribucion.Text = sNumeroDistribucion;

            if (sContabilizado == "N")
                lnkBtnEstadoConta.Text = "SIN CONTA.";

            if (sContabilizado == "S")
                lnkBtnEstadoConta.Text = "CONTABILIZADO";


            txtNumeroDistribucion_TextChanged(null, null);

            OKMessageBox1.ShowMessage("La anulación se ha realizado exitosamente...");
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMesajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnSi2_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblNumeroDistribucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el número de Distribución para realizar la contabilización");
                return;
            }

            string sNumeroContaAdmin, sPV_Error;

            if (new clsDistribucionEstResultados((objGeneral)Session["servidor"]).ContabilizarDistribEstResultados(lblNumeroDistribucion.Text, out sNumeroContaAdmin, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lnkBtnEstadoConta.Text = sNumeroContaAdmin;
                    txtNumeroDistribucion_TextChanged(null, null);
                    OKMessageBox1.ShowMessage("La Contabilización se ha realizado con exito...");
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CONTABILIZAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CONTABILIZAR");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CONTABILIZAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONTABILIZAR");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: CONTABILIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONTABILIZAR");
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
        Response.Redirect("DistribucionEstadoResultados.aspx");
    }

    protected void btnGenerarConta_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta seguro de realizar la contabilización?");
    }

    protected void grdSucursales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "contable")
        {
            try
            {
                string periodo, sCodigoSucursal;

                periodo = Convert.ToDateTime(txtFecha.Text).ToString("yyyy");

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkBtnAsientoContaGRDSUCCONTA")).Text;

                sCodigoSucursal = ((Label)row.FindControl("lblCodSucursalGRDSUCUR")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + id + "','" + sCodigoSucursal+ "','" + periodo+ "');", true);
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR ASIENTO CONTABLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ASIENTO CONTABLE");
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

    protected void lnkBtnEstadoConta_Click(object sender, EventArgs e)
    {
        string periodo = Convert.ToDateTime(txtFecha.Text).ToString("yyyy");
        string sCodigoSucursal = "0";
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + lnkBtnEstadoConta.Text + "','" + sCodigoSucursal + "','" + periodo + "');", true);
    }
}
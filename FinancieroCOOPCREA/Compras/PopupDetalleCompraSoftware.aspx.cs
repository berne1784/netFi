using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosCompras;
using CapaDeDatosContabilidad;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Compras_PopupDetalleCompraSoftware : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupDetalleCompraSoftware";
    string porcentaje;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            lblCodigoDoc.Text = Request["codigodoc"];
            lblCodProv.Text = Request["codigoProv"];
            lblCodigoBod.Text = Request["codigoBod"];
            lblNumFac.Text = Request["numFac"];
            lblNumLinea.Text = Request["numLinea"];
            lblIva.Text = Request["iva"];
            porcentaje = Request["Porcentaje"];
            lblTipoItem.Text = Request["sTipoItem"];
            lblAsumeIVA.Text = Request["IvaAsu"].ToString();

            if (Request["IvaAsu"].ToString().Equals("S"))
                lblValorGasto.Text = (((Convert.ToDecimal(Request["valorgasto"]) * Convert.ToDecimal(porcentaje)) / 100) + Convert.ToDecimal(Request["valorgasto"])).ToString("###,###.00");
            // string SubTotIva = ((Convert.ToDecimal(txtSubTIVA.Text))).ToString("###,###.00");
            else
                lblValorGasto.Text = Request["valorgasto"];
            DataSet dt1 = (new clsCompras((objGeneral)Session["servidor"])).CargaP_LISTADO_ACTIVOS(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodProv.Text,
                                                                                lblNumFac.Text, lblTipoItem.Text, lblNumLinea.Text, lblCodigoDoc.Text, out sError);
            dtDatos.detalleActivosDataTable dtG = new dtDatos.detalleActivosDataTable();
            ViewState.Add("compActivos", dtG);
            dtG.Merge(dt1.Tables[0], true, MissingSchemaAction.Ignore);
            grdActivos.DataSource = dtG;
            grdActivos.DataBind();
            lblTotal.Text = dtG.Compute("Sum(VALOR)", "").ToString();
            cmdGrabar.Visible = false;

            if (grdActivos.Rows.Count == 0)
            {
                txtSubtotal.Text = Request["valorgasto"];
            }

            DatosComprasActivos(lblNumFac.Text.Substring(0, 3), lblNumFac.Text.Substring(4, 3), lblNumFac.Text.Substring(8, 9), lblCodProv.Text, out sMensajeError, out sEtiqueta);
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

            ListaGrupos(out sMensajeError, out sEtiqueta);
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

            txtCodigoGrupo.Enabled = false;
        }
    }

    public void ListaGrupos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaGruposActivos(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlGrupo.DataValueField = "CODIGO_GRUPO";
                    ddlGrupo.DataTextField = "DESCRIPCION_GRUPO";

                    ddlGrupo.DataSource = ds.Tables[0];
                    ddlGrupo.DataBind();

                    ddlGrupo_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA GRUPOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA GRUPOS";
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

            sEtiqueta = "Exception : LISTA GRUPOS";
           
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

    public void ListaSubclasificacioin(string sCueCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSubclasificacion(sCueCodigo, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlSuclasificacion.DataValueField = "Codigo_Subcla_Activos";
                    ddlSuclasificacion.DataTextField = "descripcion";

                    ddlSuclasificacion.DataSource = ds.Tables[0];
                    ddlSuclasificacion.DataBind();

                    ddlSuclasificacion_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SUBCLASIFICACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SUBCLASIFICACIÓN";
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

            sEtiqueta = "Exception : LISTA SUBCLASIFICACIÓN";
         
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

    public void DatosComprasActivos(string sNumeroFactEstablecimiento, string sNumeroFactPuntoEmision, string sNumeroFactSecuencia, string sCodigoProveedor, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            txtNumCuentaPlan.Text = null;
            txtCantidad.Text = null;

            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).DatosSolicitudCompra(sNumeroFactEstablecimiento, sNumeroFactPuntoEmision, sNumeroFactSecuencia, sCodigoProveedor, "31", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        grdListaActivos.DataSource = ds.Tables[0];
                        grdListaActivos.DataBind();

                        grDetalleSolicitud.DataSource = ds.Tables[1];
                        grDetalleSolicitud.DataBind();
                    }
                    else
                    {
                        txtNumCuentaPlan.Enabled = true;
                        txtCantidad.Enabled = true;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR :  LISTA";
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

            sEtiqueta = "Exception : LISTA";
          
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

    private void valorIVA(out Decimal valorIVA, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";
        valorIVA = 0;

        try
        {
            DataSet ds = ((new clsCompras((objGeneral)Session["servidor"])).CargaDatosSQL(@"SELECT valor
                                                                                                FROM FACT_PARAM_GENERALES
                                                                                                WHERE CODIGO_PARAMETRO=1
                                                                                                AND VALOR_DEFECTO = 1
                                                                                                order by VALOR_DEFECTO desc", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    valorIVA = Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString());
                else
                {
                    etiqueta = "MENSAJE VALOR IVA";
                    mensajeError = "No existe configurado el porcentaje del iva, por favor revise la información.";
                }
            }
            else
            {
                etiqueta = "ERROR: PROCENTAJE IVA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: PROCENTAJE IVA";
            mensajeError = "" + ex;
        }
    }

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3", txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            lblTipoCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (lblTipoCuentaPlan.Text.Equals("G"))
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");

            ListaSubclasificacioin(txtNumCuentaPlan.Text, out sMensajeError, out sEtiqueta);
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
        catch
        {
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }
    protected void grdActivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtG = (DataTable)ViewState["compActivos"];
            dtG.Rows.RemoveAt(rowNum);
            ViewState["compActivos"] = dtG;
            lblTotal.Text = dtG.Compute("Sum(VALOR)", "").ToString();
            grdActivos.DataSource = dtG;
            grdActivos.DataBind();
            if (lblTotal.Text.Equals(lblValorGasto.Text))
                cmdGrabar.Visible = true;
            else
                cmdGrabar.Visible = false;
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtValor.Text.Trim().Length > 0)
            {
                DataTable dtG = (DataTable)ViewState["compActivos"];
                dtG.Rows.Add(txtNumCuentaPlan.Text,
                             lblNomCuentaPlan.Text,
                             "",
                             txtDescripcion.Text,
                             txtCantidad.Text,
                             txtValor.Text,
                             "1",
                             txtCodigoGrupo.Text,
                             ddlGrupo.SelectedItem,
                             "",
                             txtVidaUtil.Text,
                             ddlTipoVidaUtil.SelectedValue,
                             txtCodigoSubclasificacion.Text,//--CODIGO_SUBCLA_ACTIVOS
                             ddlSuclasificacion.SelectedItem//--DESCRIP_SUBCLA_ACTIVOS
                             );
                ViewState["compActivos"] = dtG;
                lblTotal.Text = dtG.Compute("Sum(VALOR)", "").ToString();
                grdActivos.DataSource = dtG;
                grdActivos.DataBind();
                if (Convert.ToDecimal(lblTotal.Text) == Convert.ToDecimal(lblValorGasto.Text))
                    cmdGrabar.Visible = true;
                else
                    cmdGrabar.Visible = false;

                try
                {
                    ddlSuclasificacion.SelectedIndex = 0;
                    ddlSuclasificacion_SelectedIndexChanged(null, null);
                }
                catch (Exception ex) { }

                ddlTipoVidaUtil.SelectedIndex = 0;
                txtVidaUtil.Text = "";
                txtDescripcion.Text = "";

                ddlGrupo.SelectedIndex = 0;
                ddlGrupo_SelectedIndexChanged(null, null);
                txtCantidad.Text = "";
                txtValor.Text = "";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR ACTIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR ACTIVOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        try
        {
            if ((new clsCompras((objGeneral)Session["servidor"])).grabarP_INGRESO_ACTIVOS(((objUsario)Session["usuarios"]).SCodigoEmp, "0", "1", lblCodigoDoc.Text,
                                            lblCodigoBod.Text, lblTipoItem.Text, lblNumFac.Text, lblCodProv.Text, lblNumLinea.Text, lblIva.Text, (DataTable)ViewState["compActivos"],
                                            out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente");

                    DataSet dt1 = (new clsCompras((objGeneral)Session["servidor"])).CargaP_LISTADO_ACTIVOS(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodProv.Text,
                                                                                        lblNumFac.Text, lblTipoItem.Text, lblNumLinea.Text, lblCodigoDoc.Text, out sError);
                    if (sError.Length == 0)
                    {
                        dtDatos.detalleActivosDataTable dtG = new dtDatos.detalleActivosDataTable();
                        ViewState.Add("compActivos", dtG);
                        dtG.Merge(dt1.Tables[0], true, MissingSchemaAction.Ignore);
                        grdActivos.DataSource = dtG;
                        grdActivos.DataBind();
                        lblTotal.Text = dtG.Compute("Sum(VALOR)", "").ToString();
                        cmdGrabar.Visible = false;
                    }
                    else
                    {
                      
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ACTIVOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ACTIVOS");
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
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ACTIVOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ACTIVOS");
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ACTIVOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ACTIVOS");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ACTIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ACTIVOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoGrupo.Text = ddlGrupo.SelectedValue;
    }

    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                for (int i = 0; i < grdCuentas.Rows.Count; i++)
                    grdCuentas.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdCuentas.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                txtNumCuentaPlan.Text = ((Label)grdCuentas.Rows[sNUMROW].FindControl("lblCueCodigoGRDCUE")).Text;
                lblNomCuentaPlan.Text = ((Label)grdCuentas.Rows[sNUMROW].FindControl("lblCueDescripcionGRDCUE")).Text;
                txtVidaUtil.Text = ((Label)grdCuentas.Rows[sNUMROW].FindControl("lblGbVidaGRDCUE")).Text;
                ddlTipoVidaUtil.SelectedValue = ((Label)grdCuentas.Rows[sNUMROW].FindControl("lblTipoVidaUtilGRDCUE")).Text;

                ListaSubclasificacioin(txtNumCuentaPlan.Text, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

         
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CONTABLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CUENTA CONTABLE");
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
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CuentasContablesActivos(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, out sPV_Error, out sError);
            if (sPV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdCuentas.DataSource = ds.Tables[0];
                    grdCuentas.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CUENTAS CONTABLES");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS CONTABLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS CONTABLES");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CUENTAS CONTABLES",sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CUENTAS CONTABLES");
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
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }

    protected void ddlSuclasificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSubclasificacion.Text = ddlSuclasificacion.SelectedValue;
    }

    protected void grDetalleSolicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grDetalleSolicitud.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                rblTipoBusqueda.SelectedValue = "COD";

                txtCodigoDescripcion.Text = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoBienServicioGRDDEP")).Text;
                btnBuscar_Click(null, null);

                grdCuentas.Rows[0].BackColor = System.Drawing.Color.Yellow;

                txtNumCuentaPlan.Text = ((Label)grdCuentas.Rows[0].FindControl("lblCueCodigoGRDCUE")).Text;
                lblNomCuentaPlan.Text = ((Label)grdCuentas.Rows[0].FindControl("lblCueDescripcionGRDCUE")).Text;
                txtVidaUtil.Text = ((Label)grdCuentas.Rows[0].FindControl("lblGbVidaGRDCUE")).Text;
                ddlTipoVidaUtil.SelectedValue = ((Label)grdCuentas.Rows[0].FindControl("lblTipoVidaUtilGRDCUE")).Text;

                ListaSubclasificacioin(txtNumCuentaPlan.Text, out sMensajeError, out sEtiqueta);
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

                txtCantidad.Text = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCantidadGRDDEP")).Text;
                txtDescripcion.Text = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblDescripcionGRDDEP")).Text;

                btnCalcularValorItem_Click(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DETALLE");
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

    protected void btnCalcularValorItem_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        Decimal valirIva = 0;

        try
        {
            if (lblAsumeIVA.Text == "S")
            {
                valorIVA(out valirIva, out sMensajeError, out sEtiqueta);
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

                if (valirIva <= 0)
                {
                    OKMessageBox1.ShowMessage("El procentaje del IVA es cero(0), por favor revisar la información", "CALCULAR");
                    return;
                }

                txtValor.Text = Convert.ToDecimal(((Convert.ToDecimal(txtSubtotal.Text) * valirIva) / 100) + Convert.ToDecimal(txtSubtotal.Text)).ToString("#####0.00");
            }
            else
            {
                txtValor.Text = txtSubtotal.Text;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALCULAR VALOR ITEM", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULAR VALOR ITEM");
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
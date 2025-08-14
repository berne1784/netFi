using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using CapaDeDatosActivosFijos;

public partial class Suministros_SumMantenimientoProductos : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_MANT_SUMINISTROS";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ddlAfectaInventario_SelectedIndexChanged(null, null);
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            ListaParametros(out sMensajeError, out sEtiqueta);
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

            ListaDepartamentosSoli(out sMensajeError, out sEtiqueta);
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

            listaCodigoSuministro(out sMensajeError, out sEtiqueta);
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

            txtCodigoDepartamento.Enabled = false;
            lblNumRegGRD.Text = "0";
        }
    }

    private void listaCodigoSuministro(out string sMensajeError, out string sEtiqueta)
    {
        string sError, sPV_Error;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).listaIniCodigoSumi("TOD", "", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlIniCodigo.DataValueField = "SUM_INI_CODIGO";
                    ddlIniCodigo.DataTextField = "SUM_SECUENCIA";

                    ddlIniCodigo.DataSource = ds.Tables[0];
                    ddlIniCodigo.DataBind();

                    ddlIniCodigo_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CODIGOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CODIGOS";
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

            sEtiqueta = "Exception : LISTA CODIGOS";
            sMensajeError = "" + ex;
        }
    }

    public void ListaParametros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("16", out sError);
            if (sError.Length == 0)
            {
                ddlEmpleadoSocio.DataValueField = "CODIGO_CAMPO1";
                ddlEmpleadoSocio.DataTextField = "DESCRIPCION_CAMPO";

                ddlEmpleadoSocio.DataSource = dt.Tables[0];
                ddlEmpleadoSocio.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PARAMETROS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PARAMETROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PARAMETROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaDepartamentosSoli(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsSuministros((objGeneral)Session["servidor"])).ListaDepartamentosSoli(out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                ddlDepartamentos.DataValueField = "DEP_CODIGO";
                ddlDepartamentos.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamentos.DataSource = dt.Tables[0];
                ddlDepartamentos.DataBind();

                ddlDepartamentos_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PARAMETROS";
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

            



            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR PARAMETROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PARAMETROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    public void GuardarEliminarSuministro(string sAccion, string sProdDescripcion, string sProdAfectaInventario, string sCueCodigo,
                                          string sInputProdCodigo, string sTipoProducto, string sEstadoProducto, string sDepartamentoCodigo, 
                                          string sCuentaCodigoGasto, out string sOutProdCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sOutProdCodigo = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarSuministros(sAccion, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                      ((objUsario)Session["usuarios"]).SCodigoUser, sProdDescripcion, "UNIDAD", "00", ".", "1", "0", "1",
                                                                      sProdAfectaInventario, "1", sCueCodigo, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      sInputProdCodigo,sTipoProducto, sEstadoProducto,sDepartamentoCodigo,sCuentaCodigoGasto,out sOutProdCodigo, out sPv_Error, out sError))
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : " + sAccion + "SUMINISTROS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + "SUMINISTROS";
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

         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : " + sAccion + "SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : " + sAccion + "SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoDescripcion, string sFechaInicial, string sFechaFinal, 
                                  out string sMensajeError,out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscarSuministros(sTipoBusqueda, sCodigoDescripcion, sFechaInicial, sFechaFinal, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdSuministros.DataSource = ds.Tables[0];
                    grdSuministros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SUMINISTROS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SUMINISTROS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUMINISTROS");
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
        string sOutCodigoProducto, sMensajeError, sEtiqueta;
        lblNumRegGRD.Text = "0";
        GuardarEliminarSuministro("ELIMINAR", txtDescripcionSuministro.Text, ddlAfectaInventario.Text, txtNumCuentaPlan.Text,
                                   txtCodigoSuministro.Text, ddlEmpleadoSocio.SelectedValue,ddlEstado.SelectedValue,ddlDepartamentos.SelectedValue,
                                   txtCuentaPlanGasto.Text,out sOutCodigoProducto, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            txtCodigoSuministro.Text = sOutCodigoProducto;
            OKMessageBox1.ShowMessage("La Información se eliminó exitosamente...");

            BuscarSuministros(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, TxtFechaInicial.Text, txtFechaFinal.Text,
                              out sMensajeError, out sEtiqueta);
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

            listaCodigoSuministro(out sMensajeError, out sEtiqueta);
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

            btnNuevo_Click(null, null);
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

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        txtCodigoSuministro.Text = null;
    }

    protected void ddlAfectaInventario_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSuministro.Enabled = false;
        txtNumCuentaPlan.Text = null;
        lblNomCuentaPlan.Text = null;
        txtCuentaPlanGasto.Text = null;
        lblNomCuentaPlanGasto.Text = null;

        if (ddlAfectaInventario.SelectedValue == "1")
        {
            txtNumCuentaPlan.Text = "19061005";
            cmdCargarCuenta_Click(null, null);
            //txtCodigoSuministro.Enabled = true;
            txtNumCuentaPlan.Enabled = true;
            btnBuscaCuentaContable.Enabled = true;
            txtCuentaPlanGasto.Enabled = true;
            btnBuscaCuentaGasto.Enabled = true;
        }
        else
        {
            //txtCodigoSuministro.Enabled = true;
            txtNumCuentaPlan.Enabled = false;
            btnBuscaCuentaContable.Enabled = false;
            txtCuentaPlanGasto.Enabled = false;
            btnBuscaCuentaGasto.Enabled = false;
        }
    }

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        btnGuardar.Enabled = true;
        lblNomCuentaPlan.Text = "";

        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3",
                                                                                               txtNumCuentaPlan.Text, "", "C", out sError);
            lblNomCuentaPlan.ForeColor = System.Drawing.Color.DarkGreen;
            lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            lblTipoCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (lblTipoCuentaPlan.Text.Equals("G"))
            {
                lblNomCuentaPlan.Text = "";
                lblNomCuentaPlan.ForeColor = System.Drawing.Color.DarkRed;
                btnGuardar.Enabled = false;
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");
            }
        }
        catch
        {
            lblNomCuentaPlan.Text = "";
            lblTipoCuentaPlan.Text = "";
            btnGuardar.Enabled = false;
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        ddlAfectaInventario.SelectedIndex = 0;
        txtCodigoSuministro.Text = null;
        txtCodigoSuministro.Enabled = true;
        txtDescripcionSuministro.Text = null;
        txtNumCuentaPlan.Text = null;
        lblNomCuentaPlan.Text = null;
        ddlDepartamentos.SelectedIndex = 0;
        ddlDepartamentos_SelectedIndexChanged(null, null);
        ddlEstado.SelectedIndex = 0;
        txtCuentaPlanGasto.Text = null;
        lblNomCuentaPlanGasto.Text = null;
        lblActualizar.Text = "";
        ddlAfectaInventario_SelectedIndexChanged(null, null);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutCodigoProducto, sMensajeError, sEtiqueta, codigoSuministro = "";

        if (ddlAfectaInventario.SelectedValue == "0")
        {
            if (txtCodigoSuministro.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el código del suministro...");
                return;
            }
        }


        if (txtDescripcionSuministro.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la descripción del suministro...");
            return;
        }

        if (ddlAfectaInventario.SelectedValue == "1")
        {
            if (txtNumCuentaPlan.Text.Length == 0 || lblNomCuentaPlan.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la cuenta contable...");
                return;
            }
        }

        if (ddlEmpleadoSocio.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar si el producto pertenece a un empleado o socio...");
            return;
        }

        GuardarEliminarSuministro("GRABAR", txtDescripcionSuministro.Text, ddlAfectaInventario.Text, txtNumCuentaPlan.Text,
                                   txtCodigoSuministro.Text, ddlEmpleadoSocio.SelectedValue,ddlEstado.SelectedValue,ddlDepartamentos.SelectedValue,
                                   txtCuentaPlanGasto.Text, out sOutCodigoProducto, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblActualizar.Text = "1";
            lblNumRegGRD.Text = "0";
            txtCodigoSuministro.Text = sOutCodigoProducto;
            OKMessageBox1.ShowMessage("La Información se guardó exitosamente...");
            txtCodigoSuministro.Enabled = false;
            BuscarSuministros("COD", txtCodigoSuministro.Text, TxtFechaInicial.Text, txtFechaFinal.Text,
                              out sMensajeError, out sEtiqueta);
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

            listaCodigoSuministro(out sMensajeError, out sEtiqueta);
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

    protected void grdSuministros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                lblActualizar.Text = "";
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSuministros.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                grdSuministros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegGRD.Text = rowNum.ToString();

                ddlAfectaInventario.SelectedValue = ((Label)grdSuministros.Rows[rowNum].FindControl("lblAfectaInventarioGRDSUM")).Text;
                ddlAfectaInventario_SelectedIndexChanged(null,null);
                txtCodigoSuministro.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoSuministroGRDSUM")).Text;
                txtCodigoSuministro.Enabled = false;
                txtDescripcionSuministro.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblDescripcionSuministroGRDSUM")).Text;
                txtNumCuentaPlan.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoCuentaGRDSUM")).Text;
                lblNomCuentaPlan.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblDescripcionCuentaGRDSUM")).Text;
                ddlEmpleadoSocio.SelectedValue = ((Label)grdSuministros.Rows[rowNum].FindControl("lblEmpleadoSocioCodigoGRDSUM")).Text;
                
                ddlDepartamentos.SelectedValue = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoDepartamentoGRDSUM")).Text;
                ddlDepartamentos_SelectedIndexChanged(null, null);
                ddlEstado.SelectedValue = ((Label)grdSuministros.Rows[rowNum].FindControl("lblEstadoGRDSUM")).Text;

                if (((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoCuentaGastoGRDSUM")).Text.Length != 0)
                {
                    txtCuentaPlanGasto.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoCuentaGastoGRDSUM")).Text;
                    btnCargarCuentaGasto_Click(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que actualizar la Cuenta Contable del Gasto...");
                }

                lblActualizar.Text = "1";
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SUMINISTROS");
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
                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtCodigoSuministro.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoSuministroGRDSUM")).Text;

                if (txtCodigoSuministro.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código del suministro...");
                    return;
                }

                SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar el suministro?");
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

             

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR SUMINISTROS");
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiquetaCodDescrip.Text = null;
        txtCodigoDescripcion.Text = null;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        pnlFechas.Visible = false;
        txtCodigoDescripcion.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "DES")
        {
            lblEtiquetaCodDescrip.Text = "Descripción";
            txtCodigoDescripcion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "COD")
        {
            lblEtiquetaCodDescrip.Text = "Código";
            txtCodigoDescripcion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        lblNumRegGRD.Text = "0";
        try
        {
            if (rblTipoBusqueda.SelectedValue == "DES")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la descripción del suministro...");
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "COD")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código del suministro...");
                    return;
                }
            }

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

            BuscarSuministros(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, TxtFechaInicial.Text, txtFechaFinal.Text, 
                              out sMensajeError, out sEtiqueta);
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

            


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SUMINISTROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoDepartamento.Text = ddlDepartamentos.SelectedValue;
    }

    protected void btnCargarCuentaGasto_Click(object sender, EventArgs e)
    {
        btnGuardar.Enabled = true;
        lblNomCuentaPlanGasto.Text = "";

        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3",
                                                                                               txtCuentaPlanGasto.Text, "", "C", out sError);
            lblNomCuentaPlanGasto.ForeColor = System.Drawing.Color.DarkGreen;
            lblNomCuentaPlanGasto.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            lblTipoCuentaPlanGasto.Text = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (lblTipoCuentaPlanGasto.Text.Equals("G"))
            {
                lblNomCuentaPlanGasto.Text = "";
                lblNomCuentaPlanGasto.ForeColor = System.Drawing.Color.DarkRed;
                btnGuardar.Enabled = false;
                OKMessageBox1.ShowMessage("Cuenta de Grupo Verificar");
            }
        }
        catch
        {
            lblNomCuentaPlanGasto.Text = "";
            lblTipoCuentaPlanGasto.Text = "";
            btnGuardar.Enabled = false;
            OKMessageBox1.ShowMessage("Cuenta No Existe");
        }
    }

    protected void ddlIniCodigo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSuministro.Text = ddlIniCodigo.SelectedItem.ToString();
    }
}
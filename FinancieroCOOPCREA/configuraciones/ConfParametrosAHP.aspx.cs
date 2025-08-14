using System;
using System.Data;
using System.Diagnostics;
using System.Web.UI.WebControls;
using CapaDatosDAL;
using CapaDatosObjetos;
using CapaDeValidacion;
using CapaDeDatos;

public partial class configuraciones_ConfParametrosAHP : System.Web.UI.Page
{
    string sPVError, sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sEtiqueta, sMensajeError;

            ListaParametrizacion(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            lblNUMREG.Text = "0";
            lblNEW.Text = "NEW";
        }
    }

    private void ListaParametrizacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsConfiguracionAHP((objGeneral)Session["servidor"])).ListaConsultasParamAHP(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,"0",out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dtConfiguraciones.dtConfiguracionAHPDataTable dtDetalle = new dtConfiguraciones.dtConfiguracionAHPDataTable();
                    dtDetalle.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("configuracion", dtDetalle);
                    grdListaParametros.DataSource = dtDetalle;
                    grdListaParametros.DataBind();

                    DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).cargarActividadProducto("1", "1", out sError);
                    ddlCodigoAhorro.DataSource = dt.Tables[0];
                    ddlCodigoAhorro.DataTextField = "NOMBRE_PRODUCTO";
                    ddlCodigoAhorro.DataValueField = "CODIGO_AHORRO_PROG";
                    ddlCodigoAhorro.DataBind();
                   
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : LISTA CONSULTAS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CONSULTAS";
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

            sEtiqueta = "Exception : LISTA CONSULTAS";
            sMensajeError = "Ha ocurrido un error al momento de listar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    private void NuevoDetalle()
    {
        //txtCodigoRango.Text = null;
        txtRangoIncial.Text = null;
        txtRangoFinal.Text = null;
        txtDiaIncial.Text = null;
        txtDiaFinal.Text = null;
        txtTasa.Text = null;
        txtFechaViInicial.Text = null;
        txtFechaViFinal.Text = null;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        int sCodigoRango = 0;
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["configuracion"];

            if (txtRangoIncial.Text.Length == 0 || txtRangoFinal.Text.Length == 0 || txtDiaIncial.Text.Length == 0 ||
               txtFechaViInicial.Text.Length == 0 || txtFechaViFinal.Text.Length == 0 || txtDiaFinal.Text.Length == 0 || txtTasa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información.");
                return;
            }

            (new clsValidacion()).ValidaFecha("2", txtFechaViInicial.Text, txtFechaViFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError);
                return;
            }

            if (lblNEW.Text == "NEW")
            {
               // sCodigoRango = int.Parse(((Label)grdListaParametros.Rows[grdListaParametros.Rows.Count - 1].FindControl("lblCodigoRangoGRDPARAM")).Text) + 1;
                //txtCodigoRango.Text = sCodigoRango.ToString();

                dtDetalle.Rows.Add(ddlCodigoAhorro.SelectedValue,//--CODIGO_RANGO
                                   ddlCodigoAhorro.SelectedItem.Text, // nombre-producto
                                   txtRangoIncial.Text,//--RANGO_INICIAL
                                   txtRangoFinal.Text,//--RANGO_FINAL
                                   txtDiaIncial.Text,//--DIAS_INT_INI
                                   txtDiaFinal.Text,//--DIAS_INT_FIN
                                   txtTasa.Text,//--TASA
                                   txtFechaViInicial.Text,//--FECHA_VIGENCIA_INICIAL
                                   txtFechaViFinal.Text//--FECHA_VIGENCIA_FINAL
                                   );
                ViewState["configuracion"] = dtDetalle;
                grdListaParametros.DataSource = dtDetalle;
                grdListaParametros.DataBind();

                NuevoDetalle();
            }
            else
            {
                //if (txtCodigoRango.Text.Length == 0)
                //{
                //    OKMessageBox1.ShowMessage("No existe el código del rango.");
                //    return;
                //}

                int rowNum = Convert.ToInt32(lblNUMREG.Text);

                dtDetalle.Rows[rowNum]["CODIGO_AHORRO_PROG"] = ddlCodigoAhorro.SelectedValue;
                dtDetalle.Rows[rowNum]["NOMBRE_PRODUCTO"] = ddlCodigoAhorro.SelectedItem;
                dtDetalle.Rows[rowNum]["VALOR_RANGO_INI"] = txtRangoIncial.Text;
                dtDetalle.Rows[rowNum]["VALOR_RANGO_FIN"] = txtRangoFinal.Text;
                dtDetalle.Rows[rowNum]["PLAZO_DIAS_INI"] = txtDiaIncial.Text;
                dtDetalle.Rows[rowNum]["PLAZO_DIAS_FIN"] = txtDiaFinal.Text;
                dtDetalle.Rows[rowNum]["TASA_INTERES"] = txtTasa.Text;
                dtDetalle.Rows[rowNum]["FECHA_VIGENCIA_INICIAL"] = txtFechaViInicial.Text;
                dtDetalle.Rows[rowNum]["FECHA_VIGENCIA_FINAL"] = txtFechaViFinal.Text;

                ViewState["configuracion"] = dtDetalle;
                grdListaParametros.DataSource = dtDetalle;
                grdListaParametros.DataBind();

                lblNEW.Text = "NEW";
                NuevoDetalle();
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de agregar la información." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea, "Exception : AGREGAR");
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            if (grdListaParametros.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha ingresado ningun parametro.");
                return;
            }

            DataTable dtDetalle = (DataTable)ViewState["configuracion"];

            if (dtDetalle.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha ingresado ningun parametro. Verifique la información");
                return;
            }

            if ((new clsConfiguracionAHP((objGeneral)Session["servidor"])).GuardarParametrosAHP(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, dtDetalle, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente.");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR BD : GUARDAR");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de guardar la información." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception :  GUARDAR");
        }
    }

    protected void grdListaParametros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdListaParametros.Rows[int.Parse(lblNUMREG.Text)].BackColor = System.Drawing.Color.White;

                int sROWNUM = int.Parse(e.CommandArgument.ToString());
                lblNUMREG.Text = sROWNUM.ToString();

                grdListaParametros.Rows[sROWNUM].BackColor = System.Drawing.Color.Yellow;

                ddlCodigoAhorro.SelectedValue = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblCodigoAhorroProg")).Text;

                txtRangoIncial.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblValRangoIni")).Text;
                txtRangoFinal.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblValRangoFin")).Text;
                txtDiaIncial.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblPlazoDiasIni")).Text;
                txtDiaFinal.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblPlazoDiasFin")).Text;
                txtTasa.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblTasaInteres")).Text;
                txtFechaViInicial.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblFechaViIncialGRDPARAM")).Text;
                txtFechaViFinal.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblFechaViFinalGRDPARAM")).Text;

                lblNEW.Text = "MOD";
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Numero Linea: " + linea, "Exception : SELECCIONAR");
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["configuracion"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["configuracion"] = dtDetalle;
                grdListaParametros.DataSource = dtDetalle;
                grdListaParametros.DataBind();

                NuevoDetalle();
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de eliminar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Numero Linea: " + linea, "Exception : ELIMINAR");
            }
        }
    }

    protected void ddlCodigoAhorro_TextChanged(object sender, EventArgs e)
    {
        string sEtiqueta = "";
        string sMensajeError = "";

        try
        {
            DataSet ds = (new clsConfiguracionAHP((objGeneral)Session["servidor"])).ListaConsultasParamAHP(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlCodigoAhorro.SelectedValue, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dtConfiguraciones.dtConfiguracionAHPDataTable dtDetalle = new dtConfiguraciones.dtConfiguracionAHPDataTable();
                    dtDetalle.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("configuracion", dtDetalle);
                    grdListaParametros.DataSource = dtDetalle;
                    grdListaParametros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : LISTA CONSULTAS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CONSULTAS";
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

            sEtiqueta = "Exception : LISTA CONSULTAS AHORROS";
            sMensajeError = "Ha ocurrido un error al momento de listar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }

    }
}
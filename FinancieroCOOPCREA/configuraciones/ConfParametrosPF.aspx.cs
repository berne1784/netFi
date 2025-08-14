using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosDAL;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class configuraciones_ConfParametrosPF : System.Web.UI.Page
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
            DataSet ds = (new clsConfiguracionPF((objGeneral)Session["servidor"])).ListaConsultasParam(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dtConfiguraciones.dtConfiguracionPFDataTable dtDetalle = new dtConfiguraciones.dtConfiguracionPFDataTable();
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

            sEtiqueta = "Exception : LISTA CONSULTAS";
            sMensajeError = "Ha ocurrido un error al momento de listar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    private void NuevoDetalle()
    {
        txtCodigoRango.Text = null;
        txtRangoIncial.Text = null;
        txtRangoFinal.Text = null;
        txtFechaViInicial.Text = null;
        txtFechaViFinal.Text = null;
        txtDiaIncial.Text = null;
        txtDiaFinal.Text = null;
        txtTasa.Text = null;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        int sCodigoRango = 0;
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["configuracion"];

            if (txtRangoIncial.Text.Length == 0 || txtRangoFinal.Text.Length == 0 ||
               txtFechaViInicial.Text.Length == 0 || txtFechaViFinal.Text.Length == 0 || txtDiaIncial.Text.Length == 0 ||
               txtDiaFinal.Text.Length == 0 || txtTasa.Text.Length == 0)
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
                if (grdListaParametros.Rows.Count != 0)
                {
                    sCodigoRango = int.Parse(((Label)grdListaParametros.Rows[grdListaParametros.Rows.Count - 1].FindControl("lblCodigoRangoGRDPARAM")).Text) + 1;
                    txtCodigoRango.Text = sCodigoRango.ToString();
                }
                else
                {
                    txtCodigoRango.Text = "1";
                }

                dtDetalle.Rows.Add(txtCodigoRango.Text,//--CODIGO_RANGO
                                   txtRangoIncial.Text,//--RANGO_INICIAL
                                   txtRangoFinal.Text,//--RANGO_FINAL
                                   txtFechaViInicial.Text,//--FECHA_VIGENCIA_INICIAL
                                   txtFechaViFinal.Text,//--FECHA_VIGENCIA_FINAL
                                   txtDiaIncial.Text,//--DIAS_INT_INI
                                   txtDiaFinal.Text,//--DIAS_INT_FIN
                                   txtTasa.Text//--TASA
                                   );
                ViewState["configuracion"] = dtDetalle;
                grdListaParametros.DataSource = dtDetalle;
                grdListaParametros.DataBind();

                NuevoDetalle();
            }
            else
            {
                if (txtCodigoRango.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código del rango.");
                    return;
                }

                int rowNum = Convert.ToInt32(lblNUMREG.Text);

                dtDetalle.Rows[rowNum]["CODIGO_RANGO"] = txtCodigoRango.Text;
                dtDetalle.Rows[rowNum]["RANGO_INICIAL"] = txtRangoIncial.Text;
                dtDetalle.Rows[rowNum]["RANGO_FINAL"] = txtRangoFinal.Text;
                dtDetalle.Rows[rowNum]["FECHA_VIGENCIA_INICIAL"] = txtFechaViInicial.Text;
                dtDetalle.Rows[rowNum]["FECHA_VIGENCIA_FINAL"] = txtFechaViFinal.Text;
                dtDetalle.Rows[rowNum]["DIAS_INT_INI"] = txtDiaIncial.Text;
                dtDetalle.Rows[rowNum]["DIAS_INT_FIN"] = txtDiaFinal.Text;
                dtDetalle.Rows[rowNum]["TASA"] = txtTasa.Text;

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

            if ((new clsConfiguracionPF((objGeneral)Session["servidor"])).GuardarParametrosPF(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, dtDetalle,
                                                                          out sPVError, out sError))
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

                txtCodigoRango.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblCodigoRangoGRDPARAM")).Text;
                txtRangoIncial.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblRangoInicialGRDPARAM")).Text;
                txtRangoFinal.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblRangoFinalGRDPARAM")).Text;
                txtFechaViInicial.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblFechaViIncialGRDPARAM")).Text;
                txtFechaViFinal.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblFechaViFinalGRDPARAM")).Text;
                txtDiaIncial.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblDiasIntIniGRDPARAM")).Text;
                txtDiaFinal.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblDiasIntFinGRDPARAM")).Text;
                txtTasa.Text = ((Label)grdListaParametros.Rows[sROWNUM].FindControl("lblTasaGRDPARAM")).Text;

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
}
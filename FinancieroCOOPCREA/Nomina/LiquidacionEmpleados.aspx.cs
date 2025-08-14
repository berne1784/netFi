using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_LiquidacionEmpleados : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_LIQ_EMPL";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            btnLimpiarCampos_Click(null, null);
        }
    }

    protected void btnModalEmpleado_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoEmpleadoPopUp.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodEmpleado_TextChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).CargarEmpleados(objUse.SCodigoEmp, txtCodEmpleado.Text, out sError);

            if (sError.Trim().Length == 0)
            {
                if(ds.Tables[0].Rows.Count == 1)
                {
                    txtNombresEmpleado.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " 
                        + ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " 
                        + ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay ningun empleado con codigo de empleado " + txtCodEmpleado.Text);
                    Response.Redirect("LiquidacionEmpleados.aspx");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR EMPLEADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string sEtiqueta = "Exception : CARGAR EMPLEADO";
            string sMensaje = "Ha ocurrido un error al momento de cargar el empleado..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnLimpiarCampos_Click(object sender, EventArgs e)
    {
        txtCodEmpleado.Text = "";
        txtNombresEmpleado.Text = "";
        cmbTipoLiquidacion.SelectedValue = "0";
        txtRemuneracionMensual.Text = "0.00";
        txtDecimoTercerSueldo.Text = "0.00";
        txtDecimoCuartoSueldo.Text = "0.00";
        txtVacacionesNoGozadas.Text = "0.00";
        txtOtrosIngresos.Text = "0.00";
        txtDescuentos.Text = "0.00";
        txtBonificacion.Text = "";
        txtValorDespidoIntempestivo.Text = "";
        txtObservaciones.Text = "";

        btnGrabarLiquidacion.Enabled = false;
    }

    protected void cmbTipoLiquidacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (cmbTipoLiquidacion.SelectedValue == "0")
                return;

            if(txtCodEmpleado.Text.Length == 0 && txtNombresEmpleado.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe seleccionar un empleado.");
                btnLimpiarCampos_Click(null, null);
                return;
            }

            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).CalculoLiquidacion(objUser.SCodigoEmp, txtCodEmpleado.Text, cmbTipoLiquidacion.SelectedValue, out sError);
            if(sError.Length == 0)
            {
                txtRemuneracionMensual.Text = ds.Tables[0].Rows[0]["Remuneracion_Mensual"].ToString();
                txtDecimoTercerSueldo.Text = ds.Tables[0].Rows[0]["Decimo_Tercer_Sueldo"].ToString();
                txtDecimoCuartoSueldo.Text = ds.Tables[0].Rows[0]["Decimo_Cuarto_Sueldo"].ToString();
                txtVacacionesNoGozadas.Text = ds.Tables[0].Rows[0]["Vacaciones_No_Gozadas"].ToString();
                txtOtrosIngresos.Text = ds.Tables[0].Rows[0]["Otros_Ingresos"].ToString();
                txtDescuentos.Text = ds.Tables[0].Rows[0]["Descuentos"].ToString();
                txtBonificacion.Text = ds.Tables[0].Rows[0]["Bonificacion"].ToString();
                txtValorDespidoIntempestivo.Text = ds.Tables[0].Rows[0]["Valor_Despido_Intempestivo"].ToString();

                btnGrabarLiquidacion.Enabled = true;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            btnTotalLiquidacion_Click(null, null);
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string sEtiqueta = "Exception : CARGAR DATOS";
            string sMensaje = "Ha ocurrido un error al momento de cargar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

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

    protected void btnGrabarLiquidacion_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensaje = "";
            if(!ValidarCampos(out sMensaje))
            {
                OKMessageBox1.ShowMessage(sMensaje);
                return;
            }

            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];
            string sCodigoLiquidacionOut = "";

            bool r = (new clsNomina(objGen)).GrabarLiquidacion(objUser.SCodigoEmp, objUser.SCodigoUser, "0",
                out sCodigoLiquidacionOut, txtCodEmpleado.Text, cmbTipoLiquidacion.SelectedValue, txtRemuneracionMensual.Text,
                txtDecimoTercerSueldo.Text, txtDecimoCuartoSueldo.Text, txtVacacionesNoGozadas.Text, txtOtrosIngresos.Text, txtDescuentos.Text, txtBonificacion.Text,
                txtValorDespidoIntempestivo.Text, DateTime.Today.ToString("dd/MM/yyyy"), txtObservaciones.Text, "GRABAR", out sPVError, out sError);

            if(r && sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    btnGrabarLiquidacion.Enabled = false;
                    OKMessageBox1.ShowMessage("Liquidacion grabada exitosamente.");
                }
                else
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GRABAR LIQUIDACION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GRABAR LIQUIDACION");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GRABAR LIQUIDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GRABAR LIQUIDACION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string sEtiqueta = "Exception : GRABAR LIQUIDACION";
            string sMensaje = "Ha ocurrido un error al momento de grabar la liquidacion..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private bool ValidarCampos(out string sMensaje)
    {
        sMensaje = "";
        if(cmbTipoLiquidacion.SelectedValue == "0")
        {
            sMensaje = "Debe seleccionar un tipo de liquidacion.";
            return false;
        }

        if(txtRemuneracionMensual.Text.Length == 0)
        {
            sMensaje = "La Remuneracion mensual no puede estar vacia.";
            return false;
        }

        if (txtDecimoTercerSueldo.Text.Length == 0)
        {
            sMensaje = "El decimo tercer sueldo no puede estar vacio.";
            return false;
        }

        if (txtDecimoCuartoSueldo.Text.Length == 0)
        {
            sMensaje = "El decimo cuarto sueldo no puede estar vacio.";
            return false;
        }

        if (txtVacacionesNoGozadas.Text.Length == 0)
        {
            sMensaje = "Vacaciones no gozadas no puede estar vacio.";
            return false;
        }

        if (txtOtrosIngresos.Text.Length == 0)
        {
            sMensaje = "Otros ingresos no puede estar vacio.";
            return false;
        }

        if (txtDescuentos.Text.Length == 0)
        {
            sMensaje = "Descuentos no puede estar vacio.";
            return false;
        }

        if (txtBonificacion.Text.Length == 0)
        {
            sMensaje = "La Bonificacion no puede estar vacia.";
            return false;
        }

        if (txtValorDespidoIntempestivo.Text.Length == 0)
        {
            sMensaje = "Valor despido intempestivo no puede estar vacio.";
            return false;
        }

        return true;
    }

    protected void btnTotalLiquidacion_Click(object sender, EventArgs e)
    {
        try
        {
            decimal sSuma = 0, sResta = 0, sTotalLiquidacion = 0;

            sSuma = Convert.ToDecimal(txtRemuneracionMensual.Text.Length == 0 ? "0" : txtRemuneracionMensual.Text) +
                     Convert.ToDecimal(txtDecimoTercerSueldo.Text.Length == 0 ? "0" : txtDecimoTercerSueldo.Text) +
                     Convert.ToDecimal(txtDecimoCuartoSueldo.Text.Length == 0 ? "0" : txtDecimoCuartoSueldo.Text) +
                     Convert.ToDecimal(txtVacacionesNoGozadas.Text.Length == 0 ? "0" : txtVacacionesNoGozadas.Text) +
                     Convert.ToDecimal(txtOtrosIngresos.Text.Length == 0 ? "0" : txtOtrosIngresos.Text) +
                     Convert.ToDecimal(txtBonificacion.Text.Length == 0 ? "0" : txtBonificacion.Text) +
                     Convert.ToDecimal(txtValorDespidoIntempestivo.Text.Length == 0 ? "0" : txtValorDespidoIntempestivo.Text);

            sResta = Convert.ToDecimal(txtDescuentos.Text.Length == 0 ? "0" : txtDescuentos.Text);

            sTotalLiquidacion = sSuma - sResta;

            lblTotalLiquidacion.Text = Convert.ToDecimal(sTotalLiquidacion).ToString();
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

       

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TOTAL LIQUIDACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TOTAL LIQUIDACIÓN");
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
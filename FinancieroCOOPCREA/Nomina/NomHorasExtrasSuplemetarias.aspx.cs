using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using Label = System.Web.UI.WebControls.Label;
using TextBox = System.Web.UI.WebControls.TextBox;

public partial class Nomina_NomHorasExtrasSuplemetarias : System.Web.UI.Page
{

    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_HOR_EXT_SUP";
    protected void Page_Load(object sender, EventArgs e)
    {

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        OKMessageBoxEliminacion.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        if (!IsPostBack)
        {
            obtenerInformacionEmpleadoLider();

            dsNominas.dtEmpleadosHorasDataTable dtDetalle = new dsNominas.dtEmpleadosHorasDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdPersonal.DataSource = dtDetalle;
            grdPersonal.DataBind();

            lblNewDetalle.Text = "NEW";
        }
    }

    private void empleadoLider(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sError;

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).empleadoLider(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblCodigoEmpleadorLider.Text = ds.Tables[0].Rows[0]["CODIGO_EMPLEADO"].ToString();

                    DataSet dsListaHorasLider = (new clsNomina((objGeneral)Session["servidor"])).obtenerHorasIngresadasPorLider(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoEmpleadorLider.Text, out sError);
                    if (sError.Trim().Length == 0)
                    {
                        if (dsListaHorasLider.Tables[0].Rows.Count != 0)
                        {
                            grdPersonalIngresados.DataSource = dsListaHorasLider.Tables[0];
                            grdPersonalIngresados.DataBind();
                        }
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "El usuario: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + ((objUsario)Session["usuarios"]).SNomApe + " no se encuentra registrado como empleado";
                }
            }
            else
            {
                sEtiqueta = "ERROR : EMPLEADO LIDER";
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

            sEtiqueta = "Exception : EMPLEADO LIDER";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void listaHorasExtraSuple(string sNumeroSolicitud, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error, sError;

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).listaHorasExtraSuple(((objUsario)Session["usuarios"]).SCodigoEmp,sNumeroSolicitud,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdPersonal.DataSource = ds.Tables[0];
                    grdPersonal.DataBind();
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR";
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

            sEtiqueta = "Exception : LISTAR";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GenSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";
        sSecuencia = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsNomina(objGen)).CargarDatosSql("select  SEC_HORAS_EXTRA_SUPLE.Nextval SECUENCIA from dual", out sError));
            if (sError.Length == 0)
            {
                sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR SECUENCIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GENERAR SECUENCIA";
            sMensajeError = "" + ex;
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPv_Error, sError, sNumeroSecuencia = "", sMensajeError, sEtiqueta;

        try
        {
            if (grdPersonal.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe ningun registro");
                return;
            }

            GenSecuencia(out sNumeroSecuencia,out sMensajeError, out sEtiqueta);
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

            if (sNumeroSecuencia.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia.");
                return;
            }

            if ((new clsNomina((objGeneral)Session["servidor"])).grabaHorasExtraOrdinariaSuple(sNumeroSecuencia,((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, "GRABAR",System.DateTime.Now.ToString("dd/MM/yyyy"), (DataTable)ViewState["detalle"],
                                                                out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente");
                    lblNumeroSecuenciaAUX.Text = sNumeroSecuencia;
                    listaHorasExtraSuple(sNumeroSecuencia, out sMensajeError, out sEtiqueta);
                    grdPersonal.DataSource = new DataTable();
                    grdPersonal.DataBind();
                    obtenerDatosInformacionIngresada();

                    DataTable dt = (DataTable)ViewState["detalle"];
                    int filas = dt.Rows.Count;
                    for (int i = 0; i<filas; i++ )
                    {
                        dt.Rows.RemoveAt(0);
                    }

                    ViewState["detalle"] = dt;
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

                    btnGuardar.Enabled = false;
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void grdPersonal_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {
        int i = int.Parse(txtNumeroRegistro.Text);

        if (((CheckBox)grdPersonal.Rows[i].FindControl("chkSelec")).Checked == true)
        {
            grdPersonal.Rows[i].BackColor = System.Drawing.Color.Yellow;

            ((TextBox)grdPersonal.Rows[i].FindControl("txtNumHorasExtraGRD")).Enabled = true;
            ((TextBox)grdPersonal.Rows[i].FindControl("txtNumHorasSupleGRD")).Enabled = true;
            ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesGRD")).Enabled = true;
        }
        else
        {
            grdPersonal.Rows[i].BackColor = System.Drawing.Color.White;

            ((TextBox)grdPersonal.Rows[i].FindControl("txtNumHorasExtraGRD")).Enabled = false;
            ((TextBox)grdPersonal.Rows[i].FindControl("txtNumHorasSupleGRD")).Enabled = false;
            ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesGRD")).Enabled = false;

            ((TextBox)grdPersonal.Rows[i].FindControl("txtNumHorasExtraGRD")).Text = "";
            ((TextBox)grdPersonal.Rows[i].FindControl("txtNumHorasSupleGRD")).Text = "";
            ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesGRD")).Text = "";
        }
    }


    private void NuevoDetalle()
    {
        txtCodEmp.Text = "";
        txtNombreEmpleado.Text = "";
        txtHorasExtraordinarias.Text = "0";
        txtHorasSuplementarias.Text = "0";
        txtHorasNocturnas.Text = "0";
        txtObservaciones.Text = "";
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            decimal convertir = Convert.ToDecimal(txtHorasExtraordinarias.Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Valor inválido en horas extraordinarias", "Atencion");
            return;
        }

        try
        {
            decimal convertir = Convert.ToDecimal(txtHorasSuplementarias.Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Valor inválido en horas suplementarias", "Atencion");
            return;
        }


        try
        {
            decimal convertir = Convert.ToDecimal(txtHorasNocturnas.Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Valor inválido en horas nocturnas", "Atencion");
            return;
        }

        btnGuardar.Enabled = true;
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        try
        {
            if (txtCodEmp.Text.Length == 0 || txtHorasExtraordinarias.Text.Length == 0 || txtHorasSuplementarias.Text.Length == 0 ||
                txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información.");
                return;
            }

            if (lblNewDetalle.Text == "NEW")
            {
                dtDetalle.Rows.Add(lblNumeroSecuencia.Text,//--NUMERO_SOLICITUD
                                   System.DateTime.Now.ToString("dd/MM/yyyy"),//--MCLI_FECHA_HORA_SIS
                                    lblCodigoEmpleadorLider.Text,//--CODIGO_EMPLEADO_LIDER
                                    txtCodEmp.Text,//--CODIGO_EMPLEADO
                                    txtHorasExtraordinarias.Text,//--NUMERO_HORAS_EXTRAORDINARIA
                                    txtHorasSuplementarias.Text, //--NUMERO_HORAS_SUPLEMENTARIAS 
                                    txtHorasNocturnas.Text,
                                    txtObservaciones.Text
                                    );

                ViewState["detalle"] = dtDetalle;
                grdPersonal.DataSource = dtDetalle;
                grdPersonal.DataBind();
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalle"];

                dtdetalle.Rows[rowNum]["NUMERO_SOLICITUD"] = lblNumeroSecuencia.Text;
                dtdetalle.Rows[rowNum]["MCLI_FECHA_HORA_SIS"] = lblFechaSistema.Text;
                dtdetalle.Rows[rowNum]["CODIGO_EMPLEADO_LIDER"] = lblCodigoEmpleadorLider.Text;
                dtdetalle.Rows[rowNum]["CODIGO_EMPLEADO"] = txtCodEmp.Text;
                dtdetalle.Rows[rowNum]["NUMERO_HORAS_EXTRAORDINARIA"] = txtHorasExtraordinarias.Text;
                dtdetalle.Rows[rowNum]["NUMERO_HORAS_SUPLEMENTARIAS"] = txtHorasSuplementarias.Text;
                dtdetalle.Rows[rowNum]["NUMERO_HORAS_NOCTURNAS"] = txtHorasNocturnas.Text;
                dtdetalle.Rows[rowNum]["SOLICITUD_OBSERVACIONES"] = txtObservaciones.Text;

                ViewState["detalle"] = dtdetalle;
                grdPersonal.DataSource = dtdetalle;
                grdPersonal.DataBind();

                lblNewDetalle.Text = "NEW";
            }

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void grdPersonal_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPv_Error, sError, sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdPersonal.Rows.Count; i++)
                    grdPersonal.Rows[i].BackColor = System.Drawing.Color.White;

                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdPersonal.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                lblNumeroSecuencia.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblNumSolicitudGRD")).Text;
                lblFechaSistema.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblFechaSistemaGRD")).Text;
                lblCodigoEmpleadorLider.Text= ((Label)grdPersonal.Rows[rowNum].FindControl("lblCodigoEmpleadoLiderGRD")).Text;
                txtCodEmp.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblCodigoEmpleadoGRD")).Text;
                txtHorasExtraordinarias.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblNumHorasExtraGRD")).Text;
                txtHorasSuplementarias.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblNumHorasSupleGRD")).Text;
                txtHorasNocturnas.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblNumHorasNocGRD")).Text;
                txtObservaciones.Text = ((Label)grdPersonal.Rows[rowNum].FindControl("lblObservacionesGRD")).Text;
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

        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            DataTable dtDetalle = (DataTable)ViewState["detalle"];
            dtDetalle.Rows.RemoveAt(rowNum);
            ViewState["detalle"] = dtDetalle;
            grdPersonal.DataSource = dtDetalle;
            grdPersonal.DataBind();
            //try
            //{
            //    for (int i = 0; i < grdPersonal.Rows.Count; i++)
            //        grdPersonal.Rows[i].BackColor = System.Drawing.Color.White;

            //    int rowNum = int.Parse(e.CommandArgument.ToString());

            //    if (lblNumeroSecuenciaAUX.Text.Length != 0)
            //    {
            //        DataTable dtT = new DataTable();

            //        dtT.Columns.Add("CODIGO_EMPLEADO_LIDER");
            //        dtT.Columns.Add("CODIGO_EMPLEADO");
            //        dtT.Columns.Add("NUMERO_HORAS_EXTRAORDINARIA");
            //        dtT.Columns.Add("NUMERO_HORAS_SUPLEMENTARIAS");
            //        dtT.Columns.Add("SOLICITUD_OBSERVACIONES");

            //        DataRow dw = dtT.NewRow();

            //        dw["CODIGO_EMPLEADO_LIDER"] = ((Label)grdPersonal.Rows[rowNum].FindControl("lblCodigoEmpleadoLiderGRD")).Text;
            //        dw["CODIGO_EMPLEADO"] = ((Label)grdPersonal.Rows[rowNum].FindControl("lblCodigoEmpleadoGRD")).Text;
            //        dw["NUMERO_HORAS_EXTRAORDINARIA"] = ((Label)grdPersonal.Rows[rowNum].FindControl("lblNumHorasExtraGRD")).Text;
            //        dw["NUMERO_HORAS_SUPLEMENTARIAS"] = ((Label)grdPersonal.Rows[rowNum].FindControl("lblNumHorasSupleGRD")).Text;
            //        dw["SOLICITUD_OBSERVACIONES"] = ((Label)grdPersonal.Rows[rowNum].FindControl("lblObservacionesGRD")).Text;

            //        dtT.Rows.Add(dw);

            //        if ((new clsNomina((objGeneral)Session["servidor"])).grabaHorasExtraOrdinariaSuple(((Label)grdPersonal.Rows[rowNum].FindControl("lblNumSolicitudGRD")).Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
            //                                                            ((objUsario)Session["usuarios"]).SCodigoUser, "ELIMINAR", System.DateTime.Now.ToString("dd/MM/yyyy"), dtT,
            //                                                            out sPv_Error, out sError))
            //        {
            //            if (sPv_Error.Length == 0)
            //            {
            //                OKMessageBox1.ShowMessage("La información se elimino exitosamente");
            //                listaHorasExtraSuple(((Label)grdPersonal.Rows[rowNum].FindControl("lblNumSolicitudGRD")).Text, out sMensajeError, out sEtiqueta);
            //                if (sMensajeError.Length != 0)
            //                {
            //                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //                    if (sMensajeErrorAUDI.Length == 0)
            //                    {
            //                        OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
            //                        return;
            //                    }
            //                    else
            //                    {
            //                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //                        return;
            //                    }
            //                }
            //                else
            //                {

            //                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR DETALLE", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //                    if (sMensajeErrorAUDI.Length == 0)
            //                    {
            //                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR DETALLE");
            //                        return;
            //                    }
            //                    else
            //                    {
            //                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //                        return;
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //                if (sMensajeErrorAUDI.Length == 0)
            //                {
            //                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR DETALLE");
            //                    return;
            //                }
            //                else
            //                {
            //                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //                    return;
            //                }
            //            }
            //        }
            //        else
            //        {
            //            int rowNum1 = int.Parse(e.CommandArgument.ToString());
            //            DataTable dtDetalle = (DataTable)ViewState["detalle"];
            //            dtDetalle.Rows.RemoveAt(rowNum1);
            //            ViewState["detalleSum"] = dtDetalle;
            //            grdPersonal.DataSource = dtDetalle;
            //            grdPersonal.DataBind();

            //            NuevoDetalle();
            //        }
            //    }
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


            //    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            //    if (sMensajeErrorAUDI.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE");
            //        return;
            //    }
            //    else
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
            //        return;
            //    }
            //}
        }
    }

    protected void btnBuscarEmpleado_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoEmpleadosACargoPopUp.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodEmp_TextChanged(object sender, EventArgs e)
    {
        string sError;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsNomina(objGen)).CargarDatosSql("select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres from NOM_EMPLEADOS where codigo_empleado = " + txtCodEmp.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreEmpleado.Text = ds.Tables[0].Rows[0]["nombres"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRE EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRE EMPLEADO");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOMBRE EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOMBRE EMPLEADO");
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
        Response.Redirect("NomHorasExtrasSuplemetarias.aspx");
    }

    protected void grdPersonalIngresados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Eliminar")
        {

            int fila = int.Parse(e.CommandArgument.ToString());
            lblNumeroSolicitud.Text = ((Label)grdPersonalIngresados.Rows[fila].FindControl("lblNumeroSolicitudGRD")).Text;
            lblCodigoEmpleado.Text = ((Label)grdPersonalIngresados.Rows[fila].FindControl("lblCodigoEmpleadoGRD")).Text;
            SINOMessageBox1.ShowMessage("Esta seguro de eliminar el registro", "Atencion");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        string sPv_Error, sError;
        bool respuesta = (new clsNomina((objGeneral)Session["servidor"])).eliminarHorasExtraordinariasSuplementarias(lblNumeroSolicitud.Text,
                                                                                                                     ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                                     ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                     lblCodigoEmpleadorLider.Text,
                                                                                                                     lblCodigoEmpleado.Text,
                                                                                                                     out sPv_Error,
                                                                                                                     out sError
                                                                                                                     );
        if (respuesta && sError.Length == 0)
        {
            if (sPv_Error.Length == 0)
            {
                OKMessageBoxEliminacion.ShowMessage("Se ha eliminado la informacion correctamente", "Informacion");

            }
            else
            {
                OKMessageBox1.ShowMessage(sPv_Error, "Error al eliminar");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(sError, "Error al eliminar");
        }
    }

    void obtenerInformacionEmpleadoLider()
    {
        string sMensajeError, sEtiqueta;

        empleadoLider(out sMensajeError, out sEtiqueta);


        if (sMensajeError.Length != 0)
        {
            btnGuardar.Enabled = false;
            btnAgregar.Enabled = false;

            if (sEtiqueta == "MENSAJE")
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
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
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        obtenerDatosInformacionIngresada();
    }

    void obtenerDatosInformacionIngresada()
    {
        string sError;
        DataSet dsListaHorasLider = (new clsNomina((objGeneral)Session["servidor"])).obtenerHorasIngresadasPorLider(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoEmpleadorLider.Text, out sError);
        if (sError.Trim().Length == 0)
        {
            grdPersonalIngresados.DataSource = dsListaHorasLider.Tables[0];
            grdPersonalIngresados.DataBind();

        }
    }
}
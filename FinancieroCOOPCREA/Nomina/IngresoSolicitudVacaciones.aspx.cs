using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Net;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Nomina_IngresoSolicitudVacaciones : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_INGRESO_SOLI_VACACIONES";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        //SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            btnGuardar.Enabled = true;
            txtfechaSoli.Attributes.Add("readonly", "readonly");
            txtFechaIni.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
            txtfechaSoli.Text = System.DateTime.Today.ToString("dd/MM/yyyy");

            chkTodasOpciones.Visible = false;
            lblCodigoOpcion.Text = "K2_B03";
            lblDescripcionOpcion.Text = "Definición de Ingreso de Roles";
            ListarEmpleados();

            DatosEmpleado(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                btnGuardar.Enabled = false;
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

            txtCodSoli.Enabled = false;
            txtCodCargo.Enabled = false;
            txtNombres.Enabled = false;
            txtDiasSolicitados.Enabled = false;
            txtDiasDisponibles.Enabled = false;
            txtNombreCargo.Enabled = false;
            btnImprimirSol.Enabled = false;
        }
    }

    public void ListarEmpleados()
    {
        string sError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsNomina(objGen)).ListarEmpleados(out sError);
            if (sError.Length == 0)
            {
                grdListadoEmpleados.DataSource = dt.Tables[0];
                grdListadoEmpleados.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO EMPLEADOS");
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
     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ValidaOpcionesSeleccionados(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                if (((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OPCIONES<br>" + ex;
            return;
        }
    }



    public void Nuevo()
    {
        string sMensajeError, sEtiqueta;

        txtDiasSolicitados.Text = null;
        txtObservaciones.Text = null;
        txtfechaSoli.Text = System.DateTime.Now.ToShortDateString();
        txtFechaIni.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFin.Text = null;
        lblAccion.Text = null;
        txtCodSoli.Text = null;
        txtDiasDisponibles.Text = null;
        btnGuardar.Enabled = true;
        rblVacacionesAnticipadas.SelectedValue = "N";

        DatosEmpleado(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            btnGuardar.Enabled = false;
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
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        txtFechaIni.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFin.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        Nuevo();
    }


    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        Nuevo();
    }


    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdOpciones.Rows.Count; i++)
        {
            if (((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked)
            {
                grdOpciones.Rows[i].BackColor = System.Drawing.Color.Yellow;

            }
            else
            {
                grdOpciones.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    protected void chkSeleccionaEli_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                if (((CheckBox)grdOpciones.Rows[i].FindControl("chkSeleccionaEli")).Checked)
                {
                    grdOpciones.Rows[i].BackColor = System.Drawing.Color.Red;

                }
                else
                {
                    grdOpciones.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECIONAR TODAS LAS OPCIONES PARA ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECIONAR TODAS LAS OPCIONES PARA ELIMINAR");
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
        Nuevo();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string sMensajeError, sEtiqueta;
        try
        {
            if (txtCodSoli.Text.Length == 0)
            {
                txtCodSoli.Text = "0";
            }


            string sValidaFecha = (new clsValidacion().ValidaFecha("2", txtFechaIni.Text, txtFechaFin.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }

            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observacines.");
                return;
            }


            if (txtDiasSolicitados.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe de generar los dias solicitados","Atencion");
                return;
            }

            int dDiasSolicitados = (Convert.ToDateTime(txtFechaFin.Text) - Convert.ToDateTime(txtFechaIni.Text)).Days+1;

            if (dDiasSolicitados.ToString().Trim() != txtDiasSolicitados.Text.Trim())
            {
                OKMessageBox1.ShowMessage("Los dias solicitados no coinciden con el rango de fechas ingresado, porfavor volver a generar los dias", "Atencion");
                return;
            }

            if (rblVacacionesAnticipadas.SelectedValue == "N")
            {
                if (txtDiasDisponibles.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtDiasDisponibles.Text) <= 0)
                    {
                        OKMessageBox1.ShowMessage("Los días disponibles tienen que ser mayor a cero(0)...");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe información de los días disponibles...");
                    return;
                }
            }
            else
            {
                if (Convert.ToDecimal(txtDiasSolicitados.Text) > 15)
                {
                    OKMessageBox1.ShowMessage("Los días solicitados no pueden ser mayor a los 15 días...");
                    return;
                }
            }


            
            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarSolicitudVacaciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodSoli.Text, txtCodEmp.Text,
                                                                                              txtCodCargo.Text, txtFechaIni.Text, txtFechaFin.Text, txtDiasSolicitados.Text, txtfechaSoli.Text, rblVacacionesAnticipadas.SelectedValue.Equals("S") ? "S" : "N", txtObservaciones.Text,
                                                                                              "GRABAR", out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : AUDITORIA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : AUDITORIA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    lblfechaInicialVac.Text = txtFechaIni.Text;
                    lblfechaFinalVac.Text = txtFechaFin.Text;
                    OKMessageBox1.ShowMessage("Guardado Correctamente", "NOMINA: SOLICITUD VACACIONES");
                    btnImprimirSol.Enabled = true;
                    Nuevo();
                    MostrasSolicitudes();
                    DatosEmpleado(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        btnGuardar.Enabled = false;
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
            else
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AUDITORIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AUDITORIA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AUDITORIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AUDITORIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        MostrasSolicitudes();
    }

    private void MostrasSolicitudes()
    {
        string sError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];


            DataSet ds = (new clsNomina(objGen)).ListaSolicitudesEmpleado(txtCodEmp.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdOpciones.DataSource = ds.Tables[0];
                grdOpciones.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTADO SOLICITUDES EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTADO SOLICITUDES EMPLEADOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO SOLICITUDES EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO SOLICITUDES EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void DatosEmpleadoSocio(out string sCodigoEmpleado, out string sNombreEmpleado, out string sCodigoCargo, out string sNombreCargo, out string sMensajerror, out string sEtiqueta)
    {
        string sPV_Error, sError = "";
        sCodigoEmpleado = "";
        sNombreEmpleado = "";
        sCodigoCargo = "";
        sNombreCargo = "";
        sEtiqueta = "";
        sMensajerror = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).DatosEmpleado(((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sCodigoEmpleado = ds.Tables[0].Rows[0]["codigo_empleado"].ToString();
                        sNombreEmpleado = ds.Tables[0].Rows[0]["nombre_empleado"].ToString();
                        sCodigoCargo = ds.Tables[0].Rows[0]["codigo_cargo"].ToString();
                        sNombreCargo = ds.Tables[0].Rows[0]["descripcion_cargo"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajerror = "No se ha encontrado ningun registro.<br>" +
                                       "Esto se debe a que no se encuntra registrado como empleado o su información no coincide con su perfil de usuario.<br>" +
                                       "Por favor realizar su ingreso como empleado o actualizar su información de usuario.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS EMPLEADO";
                    sMensajerror = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS EMPLEADO";
                sMensajerror = sError;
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

            sEtiqueta = "Exception : DATOS EMPLEADO";
            sMensajerror = "Ha ocurrido un error al momento de obtener los datos del empleado..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    private void DatosEmpleado(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sCodigoEmpleado, sNombreEmpleado, sCodigoCargo, sNombreCargo;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DatosEmpleadoSocio(out sCodigoEmpleado, out sNombreEmpleado, out sCodigoCargo, out sNombreCargo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            txtNombres.Text = sNombreEmpleado;
            txtCodEmp.Text = sCodigoEmpleado;
            txtCodCargo.Text = sCodigoCargo;
            txtNombreCargo.Text = sNombreCargo;

            DataSet dtListaEmpleadosVac = ((new clsNomina(objGen)).ListaEmpleadoVacaciones(objUse.SCodigoEmp, txtCodEmp.Text, out sPVError, out sError));

            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    txtDiasDisponibles.Text = dtListaEmpleadosVac.Tables[0].Rows[0]["DIAS_VACACIONES_DISPONIBLES"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DIAS DISPONIBLES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DIAS DISPONIBLES";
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

            sEtiqueta = "Exception : DATOS EMPLEADO";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos del empleado..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    protected void grdListadoEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];


        Nuevo();
        int rowNum = int.Parse(e.CommandArgument.ToString());
        txtNombres.Text = ((Label)grdListadoEmpleados.Rows[rowNum].FindControl("lblApePatGRD")).Text + " " + ((Label)grdListadoEmpleados.Rows[rowNum].FindControl("lblApeMatGRD")).Text + " " + ((Label)grdListadoEmpleados.Rows[rowNum].FindControl("lblNombreGRD")).Text;
        txtCodEmp.Text = ((Label)grdListadoEmpleados.Rows[rowNum].FindControl("lblCodigoGRD")).Text;
        txtCodCargo.Text = ((Label)grdListadoEmpleados.Rows[rowNum].FindControl("lblCodigoCargo")).Text;



        DataSet dtListaEmpleadosVac = ((new clsNomina(objGen)).ListaEmpleadoVacaciones(objUse.SCodigoEmp, txtCodEmp.Text, out sPVError, out sError));

        if (sError.Length == 0)
        {
            if (sPVError.Length == 0)
            {
                txtDiasDisponibles.Text = dtListaEmpleadosVac.Tables[0].Rows[0]["DIAS_VACACIONES_DISPONIBLES"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR LISTADO EMPLEADOS VACACIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR LISTADO EMPLEADOS VACACIONES");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO EMPLEADOS VACACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO EMPLEADOS VACACIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void txtFechaFin_TextChanged(object sender, EventArgs e)
    {
        /*string sMensajeError;

        string sValidaFecha = (new clsValidacion().ValidaFecha("2", txtFechaIni.Text, txtFechaFin.Text, out sMensajeError));
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
            return;
        }


        DateTime fechaInicio = Convert.ToDateTime(txtFechaIni.Text);
        DateTime fechaFin = Convert.ToDateTime(txtFechaFin.Text);

        TimeSpan tSpan = Convert.ToDateTime(txtFechaFin.Text) - Convert.ToDateTime(txtFechaIni.Text);

        int dDiasSolicitados = tSpan.Days + 1;
        txtDiasSolicitados.Text = Convert.ToString(dDiasSolicitados);
        txtObservaciones.Focus();*/
    }

    protected void LkMuestarSoli_Click(object sender, EventArgs e)
    {
        MostrasSolicitudes();
    }

    protected void grdOpciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];


        if (e.CommandName == "seleccionar")
        {
            try
            {
                Nuevo();
                int rowNum = int.Parse(e.CommandArgument.ToString());
                txtNombres.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblnombempleado")).Text;
                txtCodEmp.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblcodigoempleado")).Text;
                txtCodCargo.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblcodigocargo")).Text;
                txtNombreCargo.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblDescripcionCargoGRD")).Text;
                txtCodSoli.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblcodsolicitud")).Text;
                txtFechaIni.Text = Convert.ToDateTime(((Label)grdOpciones.Rows[rowNum].FindControl("lblfechaini")).Text).ToString("dd/MM/yyyy");
                txtFechaFin.Text = Convert.ToDateTime(((Label)grdOpciones.Rows[rowNum].FindControl("lblfechafin")).Text).ToString("dd/MM/yyyy");
                txtfechaSoli.Text = Convert.ToDateTime(((Label)grdOpciones.Rows[rowNum].FindControl("lblfechaingsolicitud")).Text).ToString("dd/MM/yyyy");
                txtDiasSolicitados.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lbldiassolicitados")).Text;
                txtObservaciones.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblobservacion")).Text;

                string sEstado = ((Label)grdOpciones.Rows[rowNum].FindControl("lblEstadoGRD")).Text;

                btnImprimirSol.Enabled = true;
                if (sEstado == "P")
                    btnGuardar.Enabled = true;
                else
                    btnGuardar.Enabled = false;

                if (((Label)grdOpciones.Rows[rowNum].FindControl("lblAnticipaVacacionesGRD")).Text == "S")
                    rblVacacionesAnticipadas.SelectedValue = "S";
                else
                    rblVacacionesAnticipadas.SelectedValue = "N";

                DataSet dtListaEmpleadosVac = ((new clsNomina(objGen)).ListaEmpleadoVacaciones(objUse.SCodigoEmp, txtCodEmp.Text, out sPVError, out sError));

                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtDiasDisponibles.Text = dtListaEmpleadosVac.Tables[0].Rows[0]["DIAS_VACACIONES_DISPONIBLES"].ToString();
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR LISTADO EMPLEADOS VACACIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR LISTADO EMPLEADOS VACACIONES");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO EMPLEADOS VACACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO EMPLEADOS VACACIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DATOS");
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
                DataTable dtDetalle = (DataTable)ViewState["detalle"];


                txtNombres.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblnombempleado")).Text;
                txtCodEmp.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblcodigoempleado")).Text;
                txtCodCargo.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblcodigocargo")).Text;
                txtCodSoli.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblcodsolicitud")).Text;
                txtFechaIni.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblfechaini")).Text;
                txtFechaFin.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblfechafin")).Text;
                txtfechaSoli.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblfechaingsolicitud")).Text;
                txtDiasSolicitados.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lbldiassolicitados")).Text;
                txtObservaciones.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblobservacion")).Text;


                if (txtCodSoli.Text.Length == 0)
                {
                    txtCodSoli.Text = "0";
                }

                if ((new clsNomina((objGeneral)Session["servidor"])).GuardarSolicitudVacaciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodSoli.Text, txtCodEmp.Text,
                                                                                                  txtCodCargo.Text, txtFechaIni.Text, txtFechaFin.Text, txtDiasSolicitados.Text, txtfechaSoli.Text, rblVacacionesAnticipadas.SelectedValue.Equals("S") ? "S" : "N", txtObservaciones.Text,
                                                                                                  "ELIMINAR", out sPVError, out sError))
                {
                    if (sPVError.Length != 0)
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : AUDITORIA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : AUDITORIA");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Eliminado Correctamente", "NOMINA: SOLICITUD VACACIONES");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AUDITORIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AUDITORIA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                MostrasSolicitudes();
                Nuevo();
                //dtDetalle.Rows.RemoveAt(rowNum);
                //ViewState["detalle"] = dtDetalle;
                //grdOpciones.DataSource = dtDetalle;
                //grdOpciones.DataBind();


            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS DETALLE");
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

    r2d2 r = new r2d2();
    protected void btnImprimirSol_Click(object sender, EventArgs e)
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolicitudVaciones_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtListaEmpleadosVac = ((new clsNomina(objGen)).ListaEmpleadoVacaciones(objUse.SCodigoEmp, txtCodEmp.Text, out sPVError, out sError));

            DataSet dtListaEmpVacAutorizadas = ((new clsNomina(objGen)).ListaEmpleadoVacacionesAuto("1", objUse.SCodigoUser, out sPVError, out sError));

            DataSet ds = (new clsNomina(objGen)).CargarEmpleados(objUse.SCodigoEmp, txtCodEmp.Text, out sError);

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 30, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();


            //*********************TITULO******************
            try
            {
                Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
                Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);

                PdfPTable tTitCuadro = new PdfPTable(1);
                tTitCuadro.WidthPercentage = 100;
                //tTitCuadro.TotalWidth = page.Width - 80;
                tTitCuadro.HorizontalAlignment = 0;
                float[] widthsTitCuadro = new float[] { .5f };
                tTitCuadro.SetWidths(widthsTitCuadro);
                tTitCuadro.SpacingBefore = 10f;
                tTitCuadro.SpacingAfter = 10f;

                PdfPTable tTit1 = new PdfPTable(2);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .5f, .2f };
                tTit1.SetWidths(widthsTit1);


                //PdfPCell celdT1 = new PdfPCell(new Phrase("\nCOORDINACIÓN DE TALENTO HUMANO\n\n", LetTitulopeq));
                //celdT1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdT1.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdT1.UseVariableBorders = true;
                //celdT1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //celdT1.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                //tTit1.AddCell(celdT1);

                //PdfPCell celdT2 = new PdfPCell(new Phrase("\nCÓDIGO CTH-SR05-001\n\n", LetTitulopeq));
                //celdT2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdT2.HorizontalAlignment = Element.ALIGN_LEFT;
                //celdT2.UseVariableBorders = true;
                //celdT2.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //celdT2.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                //tTit1.AddCell(celdT2);

                //PdfPCell celdT3 = new PdfPCell(new Phrase("\nFORMULARIO DE SOLICITUD DE VACACIONES", LetTitulopeq));
                //celdT3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdT3.HorizontalAlignment = Element.ALIGN_CENTER;
                //celdT3.UseVariableBorders = true;
                //celdT3.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //celdT3.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
                //tTit1.AddCell(celdT3);

                //PdfPCell celdT4 = new PdfPCell(new Phrase("\nFECHA ELAB: " + System.DateTime.Now.ToString("dd/MM/yyyy"), LetTitulopeq));
                //celdT4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdT4.HorizontalAlignment = Element.ALIGN_LEFT;
                //celdT4.UseVariableBorders = true;
                //celdT4.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                //celdT4.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                //tTit1.AddCell(celdT4);

                //PdfPCell celda1 = new PdfPCell((tTit1));
                //celda1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
                //celda1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
                ////tTitCuadro.AddCell(celda1);

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\logovacaciones.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                imagen.UseVariableBorders = true;
                imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(500, 70);
                //imagen.ScaleAbsolute(90, 50);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
                celdaImg.UseVariableBorders = true;
                celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                celdaImg.PaddingTop = 0f;
                celdaImg.PaddingBottom = 0f;
                celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                tTitCuadro.AddCell(celdaImg);

                //tTitCuadro.AddCell(celda1);

                Doc.Add(tTitCuadro);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TITULO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TITULO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN TITULO***************


            //**********************NOTA INCIO***************************
            try
            {
                Font TipoLetra = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tNotaIni = new PdfPTable(1);
                tNotaIni.WidthPercentage = 100;
                tNotaIni.TotalWidth = page.Width - 90;
                tNotaIni.HorizontalAlignment = 0;
                float[] widthsNotaIni = new float[] { .1f, };
                tNotaIni.SetWidths(widthsNotaIni);

                PdfPCell celd1 = new PdfPCell(new Phrase("Este formulario tiene como objeto planificar, regular y formalizar las solicitudes para el goce de vacaciones establecido en el Art. 69 del Código " +
                                                         "del Trabajo para una gestión operativa adecuada de la institución (Debiendo notificarse mínimo con cuarenta y ocho [48] horas de anticipación.)\n\n", TipoLetra));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.UseVariableBorders = true;
                celd1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                celd1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                tNotaIni.AddCell(celd1);

                //Doc.Add(tNotaIni);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOTA INICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOTA INICAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************FIN NOTA INCIO***************************


            //*********************INFORMACIÓN BÁSICA********************
            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tInfoBasica = new PdfPTable(4);
                tInfoBasica.WidthPercentage = 100;
                tInfoBasica.TotalWidth = page.Width - 90;
                tInfoBasica.HorizontalAlignment = 0;
                float[] widthsInfoBasica = new float[] { .3f, .3f, .3f, .3f };
                tInfoBasica.SetWidths(widthsInfoBasica);

                PdfPCell celd1 = new PdfPCell(new Phrase("1. DE LA SOLICITUD ", TipoLetraTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.BackgroundColor = new BaseColor(4, 93, 181);
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                celd1.Colspan = 4;
                tInfoBasica.AddCell(celd1);

                //----------------------------------

                PdfPCell celd2 = new PdfPCell(new Phrase("Nombre Colaborador : ", TipoLetraSubTitulo));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase(" " + txtNombres.Text, TipoLetraBold));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.Colspan = 3;
                tInfoBasica.AddCell(celd3);

                PdfPCell celdNC1 = new PdfPCell(new Phrase("Cargo Ocupa : ", TipoLetraSubTitulo));
                celdNC1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdNC1.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celdNC1);

                if (dtListaEmpleadosVac.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celdNC2 = new PdfPCell(new Phrase(" " + dtListaEmpleadosVac.Tables[0].Rows[0]["desc_Cargo"].ToString(), TipoLetraBold));
                    celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdNC2.Colspan = 3;
                    tInfoBasica.AddCell(celdNC2);
                }
                else
                {
                    PdfPCell celdNC2 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celdNC2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celdNC2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdNC2.Colspan = 3;
                    tInfoBasica.AddCell(celdNC2);
                }
                //--------------------------------

                PdfPCell celd4 = new PdfPCell(new Phrase("Dirección / Agencia: ", TipoLetraSubTitulo));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd4);

                if (dtListaEmpleadosVac.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celd5 = new PdfPCell(new Phrase(" " + dtListaEmpleadosVac.Tables[0].Rows[0]["direcc_sucursal"].ToString() + " / "
                    + dtListaEmpleadosVac.Tables[0].Rows[0]["oficina"].ToString(), TipoLetraBold));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.Colspan = 3;
                    tInfoBasica.AddCell(celd5);
                }
                else
                {
                    PdfPCell celd5 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5.Colspan = 3;
                    tInfoBasica.AddCell(celd5);
                }

                PdfPCell celd6 = new PdfPCell(new Phrase("Fecha de la Solicitud : ", TipoLetraSubTitulo));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tInfoBasica.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase(" " + Convert.ToDateTime(txtfechaSoli.Text).ToShortDateString(), TipoLetraBold));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                celd7.Colspan = 3;
                tInfoBasica.AddCell(celd7);

                //string sFechaFinal = "";

                //sFechaFinal = txtFechaFin.Text.Length == 0 ? "" : Convert.ToDateTime(lblfechaFinalVac.Text).ToShortDateString();
                if (txtFechaIni.Text.Length == 0 || txtFechaFin.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No Existe Fecha inicial y final ");
                    return;
                }

                PdfPCell celd8 = new PdfPCell(new Phrase("\n"
                + "CONCEPTO DE VACACIONES (Marque con una 'X' en el recuadro según  lo solicitado y llenar las FECHAS o TIEMPO ) : \n\n"
                + "Vacaciones Planificadas según  Cronograma Aprob       [  ]   Fecha de Inicio " + Convert.ToDateTime(txtFechaIni.Text).ToShortDateString()
                + "         Fecha de Fin " + Convert.ToDateTime(txtFechaFin.Text).ToShortDateString() + "\n\n"
                + "Anticipo Proporc. de Días Ganados                                  [  ]   Fecha de Inicio _______________         Fecha de Fin _______________\n\n"
                + "Permisos Personales con Cargo a Vacaciones                  [  ]   Tiempo Permiso Solicitado  _______________________________\n\n", TipoLetraBold));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 4;
                tInfoBasica.AddCell(celd8);

                Doc.Add(tInfoBasica);
                //}
                //catch (Exception ex)
                //{
                //    OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN BÁSICA");
                //    return;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN BÁSICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN BÁSICA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            try
            {
                

                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font TipoLetraBold = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);

                PdfPTable tCondiCred = new PdfPTable(4);
                tCondiCred.WidthPercentage = 100;
                tCondiCred.TotalWidth = page.Width - 90;
                tCondiCred.HorizontalAlignment = 0;
                float[] widthsCondiCred = new float[] { .3f, .3f, .3f, .3f };
                tCondiCred.SetWidths(widthsCondiCred);

                PdfPCell celd0 = new PdfPCell(new Phrase("2. DE LA AUTORIZACIÓN ", TipoLetraTitulo));
                celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd0.BackgroundColor = new BaseColor(4, 93, 181);
                celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                celd0.Colspan = 4;
                tCondiCred.AddCell(celd0);

                PdfPCell celd1 = new PdfPCell(new Phrase("Nombre del Jefe : ", TipoLetraSubTitulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd1);

                if (ds.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celd2 = new PdfPCell(new Phrase(" " + ds.Tables[0].Rows[0]["nombre_jefeinmediado"].ToString(), TipoLetraBold));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 3;
                    tCondiCred.AddCell(celd2);
                }
                else
                {
                    PdfPCell celd2 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.Colspan = 3;
                    tCondiCred.AddCell(celd2);
                }

                PdfPCell celd3 = new PdfPCell(new Phrase("Cargo : ", TipoLetraSubTitulo));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd3);

                if (ds.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celd4 = new PdfPCell(new Phrase(" " + ds.Tables[0].Rows[0]["cargo_jefeinmediato"].ToString(), TipoLetraBold));
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4.Colspan = 3;
                    tCondiCred.AddCell(celd4);
                }
                else
                {
                    PdfPCell celd4 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4.Colspan = 3;
                    tCondiCred.AddCell(celd4);
                }

                PdfPCell celd5 = new PdfPCell(new Phrase("Dirección / Agencia : ", TipoLetraSubTitulo));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd5);

                if (dtListaEmpleadosVac.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celd6 = new PdfPCell(new Phrase(" " + dtListaEmpleadosVac.Tables[0].Rows[0]["direcc_sucursal"].ToString() + " / "
                     + dtListaEmpleadosVac.Tables[0].Rows[0]["oficina"].ToString(), TipoLetraBold));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd6.Colspan = 3;
                    tCondiCred.AddCell(celd6);
                }
                else
                {
                    PdfPCell celd6 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd6.Colspan = 3;
                    tCondiCred.AddCell(celd6);
                }

                PdfPCell celd7 = new PdfPCell(new Phrase("Fecha de Autorización: ", TipoLetraSubTitulo));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd7);

                if (dtListaEmpVacAutorizadas.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celd8 = new PdfPCell(new Phrase(" " + Convert.ToDateTime(dtListaEmpVacAutorizadas.Tables[0].Rows[0]["fecha_solicitud"].ToString()).ToShortDateString(), TipoLetraBold));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.Colspan = 3;
                    tCondiCred.AddCell(celd8);
                }
                else
                {
                    PdfPCell celd8 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.Colspan = 3;
                    tCondiCred.AddCell(celd8);
                }


                PdfPCell celd10 = new PdfPCell(new Phrase("Reemplazo Temporal: ", TipoLetraSubTitulo));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tCondiCred.AddCell(celd10);

                if (dtListaEmpVacAutorizadas.Tables[0].Rows.Count != 0)
                {
                    PdfPCell celd11 = new PdfPCell(new Phrase(" " + dtListaEmpVacAutorizadas.Tables[0].Rows[0]["nombres_reemplazo"].ToString(), TipoLetraBold));
                    celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11.Colspan = 3;
                    tCondiCred.AddCell(celd11);
                }
                else
                {
                    PdfPCell celd11 = new PdfPCell(new Phrase(" ", TipoLetraBold));
                    celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11.Colspan = 3;
                    tCondiCred.AddCell(celd11);
                }

                //PdfPCell celd12 = new PdfPCell(new Phrase("\n Coordino con Gestión Operacional para Asignación y Autorización de Claves Respectivas ( SI / NO )  [   ] \n\n", TipoLetraBold));
                //celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd12.Colspan = 4;
                //tCondiCred.AddCell(celd12);

                Doc.Add(tCondiCred);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOLICITUD VACACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOLICITUD VACACIONES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            try
            {
                Font TipoLetraTitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.WHITE);
                Font TipoLetraSubTitulo = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraNormal = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                Font TipoLetraFinanEcoTit = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
                Font TipoLetraFinanEcoNormal = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tInfoDeudor = new PdfPTable(4);
                tInfoDeudor.WidthPercentage = 100;
                tInfoDeudor.TotalWidth = page.Width - 90;
                tInfoDeudor.HorizontalAlignment = 0;
                float[] widthsInfoDeudor = new float[] { .3f, .3f, .3f, .3f };
                tInfoDeudor.SetWidths(widthsInfoDeudor);

                PdfPCell celd0 = new PdfPCell(new Phrase("3. FIRMAS DE RESPONSABILIDAD ", TipoLetraTitulo));
                celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd0.BackgroundColor = new BaseColor(4, 93, 181);
                celd0.HorizontalAlignment = Element.ALIGN_LEFT;
                celd0.Colspan = 4;
                tInfoDeudor.AddCell(celd0);

                //----------------------------------------

                PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n\n\n", TipoLetraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\n\n\n", TipoLetraNormal));
                celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("\n\n\n\n\n", TipoLetraNormal));
                celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase("\n\n\n\n\n", TipoLetraNormal));
                celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd4.HorizontalAlignment = Element.ALIGN_RIGHT;
                tInfoDeudor.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Firma Solicitante", TipoLetraNormal));
                celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase("Firma Autorización", TipoLetraNormal));
                celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Firma de Aval", TipoLetraNormal));
                celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase("Firma de Registro", TipoLetraNormal));
                celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd8);

                PdfPCell celd9 = new PdfPCell(new Phrase("SOLICITANTE", TipoLetraNormal));
                celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase("JEFE INMEDIATO", TipoLetraNormal));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase("DIRECTOR PROCESO/GRTE.", TipoLetraNormal));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase("DIRECTOR TTHH", TipoLetraNormal));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                tInfoDeudor.AddCell(celd12);

                Doc.Add(tInfoDeudor);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DEUDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  INFORMACIÓN DEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }


        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdOpciones_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((Label)e.Row.FindControl("lblEstadoGRD")).Text == "C")
                {
                    e.Row.Cells[11].Enabled = false;
                    e.Row.Cells[11].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");

                    e.Row.Cells[12].Enabled = false;
                    e.Row.Cells[12].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
                }
                else
                {
                    e.Row.Cells[11].Enabled = true;
                    e.Row.Cells[12].Enabled = true;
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ACTIVA EDICIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ACTIVA EDICIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenerarDias_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        string sValidaFecha = (new clsValidacion().ValidaFecha("2", txtFechaIni.Text, txtFechaFin.Text, out sMensajeError));
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
            return;
        }


        DateTime fechaInicio = Convert.ToDateTime(txtFechaIni.Text);
        DateTime fechaFin = Convert.ToDateTime(txtFechaFin.Text);

        TimeSpan tSpan = Convert.ToDateTime(txtFechaFin.Text) - Convert.ToDateTime(txtFechaIni.Text);

        int dDiasSolicitados = tSpan.Days + 1;
        txtDiasSolicitados.Text = Convert.ToString(dDiasSolicitados);
        txtObservaciones.Focus();
    }
}
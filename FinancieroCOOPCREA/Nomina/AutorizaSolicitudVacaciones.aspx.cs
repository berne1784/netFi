using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using CapaDeDatosNomina;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Nomina_AutorizaSolicitudVacaciones : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_AUTORIZA_VACACIONES";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        //SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        //SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            ListarsolicitudesPend();
        }
    }


    private void ListarsolicitudesPend()
    {
        string sError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsNomina(objGen)).ListarSolictudesPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdSolicitudesPendientes.DataSource = dt.Tables[0];
                grdSolicitudesPendientes.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTADO EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTADO EMPLEADOS");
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


    public void ValidaOpcionesSelecElimina(out string val, out string error)
    {
        val = "";
        error = "";

    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
    }


    private void MostrasSolicitudes()
    {
        string sError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dtSoliVacaciones = ((new clsInformacion(objGen)).CargarDatosSql("SELECT SV.*, "
                                                                                            + "(SELECT MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES "
                                                                                            + "FROM NOM_EMPLEADOS "
                                                                                            + "WHERE CODIGO_EMPLEADO = SV.CODIGO_EMPLEADO) NOMBRE_EMPLEADO "
                                                                                    + "FROM NOM_SOLICITUD_VACACIONES SV", out sError));

            if (sError.Length == 0)
            {
                grdSolicitudesPendientes.DataSource = dtSoliVacaciones.Tables[0];
                grdSolicitudesPendientes.DataBind();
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta Seguro de Eliminar las Opciones Seleccionadas?");
    }



    protected void cmbGuardaSoli_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            bool b = false;
            DataSet ds = (DataSet)ViewState["SoliAutoriza"];
            string sErrorCreditos = "", sPV_Error = "";

            DataTable dtSoliAutoriza = new DataTable("SoliAutoriza");

            dtSoliAutoriza.Columns.Add("Pn_Codigo_Solicitud");
            dtSoliAutoriza.Columns.Add("Pn_codigo_empleado");
            dtSoliAutoriza.Columns.Add("Pn_Dias_Solicita");
            dtSoliAutoriza.Columns.Add("Pv_Estado_Diligencia");
            dtSoliAutoriza.Columns.Add("Pn_codigo_empleado_Reem");
            dtSoliAutoriza.Columns.Add("Pv_Observaciones");
  
            for (int i = 0; i < grdSolicitudesPendientes.Rows.Count; i++)
            {

                bool bSelec = ((CheckBox)grdSolicitudesPendientes.Rows[i].FindControl("chkSelec")).Checked;
                if (bSelec)
                {
                    DataRow drAS = dtSoliAutoriza.NewRow();
                    drAS["Pn_Codigo_Solicitud"] = ((Label)grdSolicitudesPendientes.Rows[i].FindControl("lblcodsolicitud")).Text;
                    drAS["Pn_codigo_empleado"] = ((Label)grdSolicitudesPendientes.Rows[i].FindControl("lblcodempleado")).Text;
                    drAS["Pn_Dias_Solicita"] = ((Label)grdSolicitudesPendientes.Rows[i].FindControl("lbldiassolicitados")).Text;
                    drAS["Pv_Estado_Diligencia"] = ((DropDownList)grdSolicitudesPendientes.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
                    drAS["Pn_codigo_empleado_Reem"] = ((DropDownList)grdSolicitudesPendientes.Rows[i].FindControl("ddlEmpleados")).SelectedValue.ToString();

                    if (((DropDownList)grdSolicitudesPendientes.Rows[i].FindControl("cmbEstado")).SelectedValue == "E")
                    {
                        if (((TextBox)grdSolicitudesPendientes.Rows[i].FindControl("txtObservacionesGRD")).Text.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
                            return;
                        }
                    }

                    drAS["Pv_Observaciones"] = ((TextBox)grdSolicitudesPendientes.Rows[i].FindControl("txtObservacionesGRD")).Text;


                    dtSoliAutoriza.Rows.Add(drAS);


                    b = (new clsNomina((objGeneral)Session["servidor"])).AutorizarSolicitudVacaciones(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                        dtSoliAutoriza, out sPV_Error, out sError);

                    if (!b || sError.Trim().Length != 0)
                    {
                        sErrorCreditos = sErrorCreditos + "Número de Crédito: " + "<br>" +
                                                          "ERROR : " + sError + "<br>";
                    }

                }
            }

            if (b)
            {
                OKMessageBox1.ShowMessage("Solicitudes Actualizadas");
                ListarsolicitudesPend();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SOLICITUDES NO ACTUALIZADAS", sErrorCreditos, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SOLICITUDES NO ACTUALIZADAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AUTORIZA SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AUTORIZA SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }


    protected void grdSolicitudesPendientes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet dtEmpleados = ((new clsInformacion(objGen)).CargarDatosSql("SELECT CODIGO_EMPLEADO, mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres AS NOMBRES "
                                                                                        + "FROM NOM_EMPLEADOS ORDER BY codigo_empleado", out sError));
                if (sError.Length == 0)
                {
                    if (dtEmpleados.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEmpleados");
                        DropDownList1.DataSource = dtEmpleados.Tables[0];
                        DropDownList1.DataTextField = "NOMBRES";
                        DropDownList1.DataValueField = "CODIGO_EMPLEADO";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCodigoEmpleadoReemplazo")).Text;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR EMPLEADOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTADOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTADOS GRID");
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

    protected void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdSolicitudesPendientes.Rows.Count; i++)
            {
                if (((DropDownList)grdSolicitudesPendientes.Rows[i].FindControl("cmbEstado")).SelectedValue == "E")
                {
                    ((TextBox)grdSolicitudesPendientes.Rows[i].FindControl("txtObservacionesGRD")).Enabled = true;
                }
                else
                {
                    ((TextBox)grdSolicitudesPendientes.Rows[i].FindControl("txtObservacionesGRD")).Enabled = true;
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA ESTADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA ESTADO");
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
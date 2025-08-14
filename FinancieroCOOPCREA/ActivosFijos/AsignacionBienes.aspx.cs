using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using iTextSharp.text;
using System.Net;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;
using CapaDeValidacion;

public partial class ActivosFijos_AsignacionBienes : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    string sCodigoOpcion = "ACTFIJO_ASIGNACION_BIENES";
    string sSubCodigo = "ACT_RECEP_ACT_FIJO";
    const string CODIGO_OPCION = "ACTFIJO_ASIGNACION_BIENES";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sCodigoSucursal;

            TabContainer1.ActiveTabIndex = 0;

            ddlUsuarios.Enabled = false;
            ddlSucursales.Enabled = false;
            txtNumeroSolcitud.Enabled = false;
            btnGuardar.Enabled = true;
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            ListarSucursales();
            ListarUsuarios();
            ListDepartamentos();

            dsActivosFijos.dtAsigBienesDataTable dtAsignacionBienes = new dsActivosFijos.dtAsigBienesDataTable();
            ViewState.Add("Asignacion", dtAsignacionBienes);
            grdBieneUsuario.DataSource = dtAsignacionBienes;
            grdBieneUsuario.DataBind();

            lblNewMod.Text = "NEW";

            if (Request.QueryString["sModulo"] == "TRASOLI")
            {
                ddlUsuarios.SelectedValue = Request.QueryString["sUsuairo"].ToString();
                ddlUsuarios_SelectedIndexChanged(null, null);
                ddlDepartamento_SelectedIndexChanged(null, null);
            }

            ddlUsuarios.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
            ddlUsuarios_SelectedIndexChanged(null, null);

            DatosUsuario(((objUsario)Session["usuarios"]).SCodigoUser, out sCodigoSucursal, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sCodigoSucursal.Trim().Length != 0)
                {
                    if (sCodigoSucursal != ((objUsario)Session["usuarios"]).SCodSuc)
                    {
                        OKMessageBox2.ShowMessage("El codigo de la sucursal es diferente a la sucursal que perenetene..." + "<br>" +
                                                  "Cod.Suc.Pertenece:" + sCodigoSucursal + "<br>" +
                                                  "Cod.Suc.Actual:" + ((objUsario)Session["usuarios"]).SCodSuc);
                        return;
                    }
                }
                else
                {
                    OKMessageBox2.ShowMessage("No se ha encontrado ningun registro con el usuario ingresado. Por favor actualice su información", "MENSAJE");
                    return;
                }
            }
            else
            {

                if (sEtiqueta != "MENSAJE")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }

            rblActivosBienesControl_SelectedIndexChanged(null, null);
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void DatosUsuario(string sCodigoUsuario, out string sCodigoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoSucursal = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_sucursal_labora from coopcrea.nom_empleados where numero_identificacion = (select usu_cedula from coopcrea.sifv_usuarios_sistema where codigo_usuario="+ sCodigoUsuario + ")", out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_sucursal_labora from coopcrea.nom_empleados where numero_identificacion = "
                                                                                                +"(select usu_cedula from coopcrea.sifv_usuarios_sistema where codigo_usuario = "+ sCodigoUsuario + ")"
                                                                                                +"and trunc(fecha_ingreso) = trunc((select max(fecha_ingreso) from coopcrea.nom_empleados where numero_identificacion ="
                                                                                                +"(select usu_cedula from coopcrea.sifv_usuarios_sistema where codigo_usuario = "+ sCodigoUsuario + ")))", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal_labora"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No se ha encontrado ningun registro con el usuario ingresado. Por favor actualizar su información";
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS USUARIO";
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS USUARIO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarUsuarios()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarios.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarios.DataTextField = "NOMBRE_USUARIO";

                    ddlUsuarios.DataSource = ds.Tables[0];
                    ddlUsuarios.DataBind();

                    ddlUsuarios_SelectedIndexChanged(null, null);

                    ddlDepartamento_SelectedIndexChanged(null, null);

                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : LISTAR USUARIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : LISTAR USUARIOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR USUARIOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    void ListarSucursales()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSucursales(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursales.DataTextField = "DESCRIPCION";

                ddlSucursales.DataSource = ds.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);

            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR SUCURSALES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListDepartamentos()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlDepartamento.DataValueField = "DEP_CODIGO";
                ddlDepartamento.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamento.DataSource = ds.Tables[0];
                ddlDepartamento.DataBind();

                ddlDepartamento_SelectedIndexChanged(null, null);
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DEPARTAMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DEPARTAMENTOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DEPARTAMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DEPARTAMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListBienesUsuario()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarDatosCabDetalle(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumDocumento.Text, out sError);
            if (sError.Length == 0)
            {
                txtFecha.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["AB_FECHA"].ToString()).ToString("dd/MM/yyyy");
                ddlUsuarios.SelectedValue = ds.Tables[0].Rows[0]["USU_CODIGO"].ToString();
                ddlUsuarios_SelectedIndexChanged(null, null);
                ddlSucursales.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                ddlSucursales_SelectedIndexChanged(null, null);
                txtObservaciones.Text = ds.Tables[0].Rows[0]["AB_OBSERVACIONES"].ToString();
                ddlDepartamento.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                ddlDepartamento_SelectedIndexChanged(null, null);

                grdBieneUsuario.DataSource = ds.Tables[1];
                grdBieneUsuario.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR USUARIO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES USUARIO");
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
            for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
            {
                if (((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR OPCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR OPCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            
            
        }
    }

    public void ValidaObsSeleccionado(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
            {
                if (((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked && ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Text.Length == 0)
                {
                    val = "0";
                    grdBienesAsignar.Rows[i].BackColor = System.Drawing.Color.Red;
                }
            }
            return;
        }
        catch (Exception ex)
        {
            
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR OBS. SELECCIONADA ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR OBS. SELECCIONADA ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ValidaCodigoBien(GridView grdOrigen, GridView grdDestino, string lblGRDOrigen, string lblGRDDestino, string sChkSeleccionados, out string sMensajeError, out string sEtiqueta)
    {
        try
        {
            sEtiqueta = "";
            sMensajeError = "";

            for (int j = 0; j < grdDestino.Rows.Count; j++)
            {
                for (int i = 0; i < grdOrigen.Rows.Count; i++)
                {
                    if (((CheckBox)grdOrigen.Rows[i].FindControl("" + sChkSeleccionados + "")).Checked)
                    {
                        if (((Label)grdOrigen.Rows[i].FindControl("" + lblGRDOrigen + "")).Text == ((Label)grdDestino.Rows[j].FindControl("" + lblGRDDestino + "")).Text)
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "No se puede agregar un Bien que ya se ha Ingresado Anteriormente...<br>" +
                                            "Codigo: " + ((Label)grdOrigen.Rows[i].FindControl("" + lblGRDOrigen + "")).Text;
                            return;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : VALIDA CODIGO DE BIENES ASIGNADOS";
            sMensajeError = "" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA CODIGO DE BIENES ASIGNADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA CODIGO DE BIENES ASIGNADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargoDepUsuario()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_usuarios_sistema where codigo_usuario=" + txtCodUsuario.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString().Length != 0)
                {
                    ddlDepartamento.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                    ddlDepartamento_SelectedIndexChanged(null, null);

                    ddlSucursales.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                    ddlSucursales_SelectedIndexChanged(null, null);
                    //ImageButton1.Visible = true;
                    //lblEtiGrabar.Visible = true;
                }
                else
                {
                    SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
                }
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LSITAR DATOS DEPARTAMENTO Y CARGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LSITAR DATOS DEPARTAMENTO Y CARGO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DATOS DEPARATAMENTO Y CARGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DATOS DEPARATAMENTO Y CARGO");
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
        Response.Redirect("~/Seguridades/UsuariosSistema.aspx?CodUsu=" + txtCodUsuario.Text);
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //ImageButton1.Visible = false;
        //lblEtiGrabar.Visible = false;
    }

    void Guardar()
    {
        string Error1, val, valida, Error2;
        if (txtFecha.Text.Length != 0 && txtCodUsuario.Text.Length != 0 && txtCodSucursal.Text.Length != 0 && txtCodDep.Text.Length != 0 && txtObservaciones.Text.Length != 0)
        {
            ValidaOpcionesSeleccionados(out val, out Error1);
            ValidaObsSeleccionado(out valida, out Error2);
            if (val == "1")
            {
                if (Error1.Length == 0)
                {
                    if (valida != "0")
                    {
                        if (Error2.Length == 0)
                        {
                            try
                            {
                                DataSet dtA = new DataSet();

                                DataTable dt = new DataTable("Bienes");

                                dt.Columns.Add("Pv_Bie_Codigo");
                                dt.Columns.Add("Pn_Valor");
                                dt.Columns.Add("Pv_CI_Documento");
                                dt.Columns.Add("Pv_ab_observaciones");
                                dt.Columns.Add("pv_estado");

                                dt.Columns.Add("pn_ubic_codigo");
                                dt.Columns.Add("pn_confidencialidad");
                                dt.Columns.Add("pn_integridad");
                                dt.Columns.Add("pn_disponibilidad");

                                dt.Columns.Add("pn_numero_solicitud");
                                dt.Columns.Add("pn_id");
                                dt.Columns.Add("pn_id_asignacion");
                                dt.Columns.Add("pn_codigo_usu_bodeguero");

                                for (int i = 0; i < grdBieneUsuario.Rows.Count; i++)
                                {
                                    if (((Label)grdBieneUsuario.Rows[i].FindControl("lblConfidencialidadGRDUS")).Text == "-1")
                                    {
                                        OKMessageBox1.ShowMessage("Tiene que seleccionar la confidencialidad.<br>" +
                                                                  "Activo: " + ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodBienGRDUS")).Text + " " +
                                                                               ((Label)grdBieneUsuario.Rows[i].FindControl("lblBienDescripGRD")).Text);
                                        return;
                                    }

                                    if (((Label)grdBieneUsuario.Rows[i].FindControl("lblIntegridadGRDUS")).Text == "-1")
                                    {
                                        OKMessageBox1.ShowMessage("Tiene que seleccionar la integridad.<br>" +
                                                                  "Activo: " + ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodBienGRDUS")).Text + " " +
                                                                               ((Label)grdBieneUsuario.Rows[i].FindControl("lblBienDescripGRD")).Text);
                                        return;
                                    }

                                    if (((Label)grdBieneUsuario.Rows[i].FindControl("lblDiponibilidadGRDUS")).Text == "-1")
                                    {
                                        OKMessageBox1.ShowMessage("Tiene que seleccionar la disponibilidad.<br>" +
                                                                  "Activo: " + ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodBienGRDUS")).Text + " " +
                                                                               ((Label)grdBieneUsuario.Rows[i].FindControl("lblBienDescripGRD")).Text);
                                        return;
                                    }

                                    DataRow dw = dt.NewRow();

                                    dw["Pv_Bie_Codigo"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodBienGRDUS")).Text;
                                    dw["Pn_Valor"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblValorGRDUS")).Text;
                                    dw["Pv_CI_Documento"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblDocGRDUS")).Text;
                                    dw["Pv_ab_observaciones"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblObsGRDUS")).Text;

                                    dw["pv_estado"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodigoEstadoGRDUS")).Text;

                                    dw["pn_ubic_codigo"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodigoUbicacionGRDUS")).Text;
                                    dw["pn_confidencialidad"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblConfidencialidadGRDUS")).Text;
                                    dw["pn_integridad"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblIntegridadGRDUS")).Text;
                                    dw["pn_disponibilidad"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblDiponibilidadGRDUS")).Text;

                                    dw["pn_numero_solicitud"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblNumeroSolicitudGRDUS")).Text;
                                    dw["pn_id"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblIDGRDUS")).Text;
                                    dw["pn_id_asignacion"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblIDAsignacionGRDUS")).Text;
                                    dw["pn_codigo_usu_bodeguero"] = ((Label)grdBieneUsuario.Rows[i].FindControl("lblCodigoUsuBodegueroGRDUS")).Text;

                                    dt.Rows.Add(dw);

                                }

                                dtA.Tables.Add(dt);

                                if (grdBieneUsuario.Rows.Count == 0)
                                {
                                    OKMessageBox1.ShowMessage("Tiene que agregar los activos para guardarlos...");
                                    return;
                                }

                                objGeneral objGen = (objGeneral)Session["servidor"];
                                string sPVError, CodigoSec;
                                if ((new clsActivosFijos(objGen)).GrabarCabContaTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out CodigoSec, txtFecha.Text, txtCodUsuario.Text,
                                                                                             txtCodSucursal.Text, txtObservaciones.Text, "0", txtCodDep.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                             dtA, "0", txtIDAsignacion.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, rblActivosBienesControl.SelectedValue,out sPVError, out sError))
                                {
                                    if (sPVError.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
                                        btnGuardar.Enabled = false;
                                        lblNumDocumento.Text = CodigoSec;
                                        ListBienesUsuario();
                                    }
                                    else
                                    {
                                        
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MESAJE BD : GUARDAR BIENES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MESAJE BD : GUARDAR BIENES");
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
                                    
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR BIENES");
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
                                
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BIENES", "" + ex + sPVError + "--" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR BIENES");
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
                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BIENES", "" + Error2 + sPVError + "--" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Error2 : GUARDAR BIENES");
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
                        OKMessageBox1.ShowMessage("Tiene que llenar las Observaciones de los Bienes por Asignar...");
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BIENES", "" + Error1 + sPVError + "--" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Error1 : GUARDAR BIENES");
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
                OKMessageBox1.ShowMessage("Tiene que Seleccionar los Bienes para el Usuario...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no Estan Completos...");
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
            //head.TotalWidth = page.Width;
            //--cuando se quiere colocar la imagen a la izquierda centro o derecha
            head.TotalWidth = page.Width / 2;


            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION

            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\LogoAct.jpg"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //----toda la cabecera--
            //head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
            head.WriteSelectedRows(0, -1,page.Width / 8 + 230, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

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

    r2d2 r = new r2d2();
    void Imprimir()
    {
        try
        {
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\AsigBienes_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(40.0f, 35.0f, 95.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Chunk Titulo = new Chunk("ASIGNACIÓN DE BIENES Nro. " + lblNumDocumento.Text, FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font LetFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font LetTotal = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);

            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaAsignaReingBienes(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            lblNumDocumento.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : LISTA BIENES IMPRIME", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : LISTA BIENES IMPRIME");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA BIENES IMPRIME", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA BIENES IMPRIME");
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
                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(3);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                PdfPCell celd01 = new PdfPCell(new Phrase("Sucursal: " + txtCodSucursal.Text + " - " + ddlSucursales.SelectedItem.ToString(), LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                celd01.Colspan = 3;
                DatCab.AddCell(celd01);


                //PdfPCell celd02 = new PdfPCell(new Phrase((""), letravalor));
                //celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd02);

                //PdfPCell celd03 = new PdfPCell(new Phrase("", letravalor));
                //celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd03);

                //*******************

                PdfPCell celd04 = new PdfPCell(new Phrase(("Usuario: " + txtCodUsuario.Text + " - " + ddlUsuarios.SelectedItem.ToString()), LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                celd04.Colspan = 3;
                DatCab.AddCell(celd04);

                //PdfPCell celd05 = new PdfPCell(new Phrase((""), letravalor));
                //celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd05);

                //PdfPCell celd06 = new PdfPCell(new Phrase("", letravalor));
                //celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd06);

                //****************************

                PdfPCell celd07 = new PdfPCell(new Phrase(("Proceso: " + txtCodDep.Text + " - " + ddlDepartamento.SelectedItem.ToString()), LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                celd07.Colspan = 2;
                DatCab.AddCell(celd07);

                //PdfPCell celd08 = new PdfPCell(new Phrase((""), letravalor));
                //celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                //DatCab.AddCell(celd08);

                if (ds.Tables[0].Rows[0]["AB_FECHA"].ToString().Length == 0)
                {
                    OKMessageBox1.ShowMessage("NO existe la fecha de recepción de activos. Verificar la información");
                    return;
                }

                PdfPCell celd09 = new PdfPCell(new Phrase("Fecha: " + Convert.ToDateTime(ds.Tables[0].Rows[0]["AB_FECHA"].ToString()).ToString("dd/MM/yyyy"), LetTitulos));//--System.DateTime.Now.ToString("dd/MM/yyyy")
                celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd09.HorizontalAlignment = Element.ALIGN_LEFT;
                celd09.Colspan = 1;
                DatCab.AddCell(celd09);

                Doc.Add(DatCab);

                //**************FIN DATOS CABECERA************************
            }
            catch (Exception ex)
            {
         
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CABECERA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }

            Chunk Espacio = new Chunk("\n", FontFactory.GetFont("Verdana", 9, Font.BOLD));
            Paragraph pEspacio = new Paragraph();
            pEspacio.Alignment = Element.ALIGN_JUSTIFIED;
            pEspacio.Add(Espacio);
            Doc.Add(pEspacio);


            try
            {
                Decimal sum = 0;
                PdfPTable DatDet = new PdfPTable(3);
                DatDet.WidthPercentage = 100;
                DatDet.TotalWidth = page.Width - 90;
                DatDet.LockedWidth = true;
                DatDet.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                DatDet.SetWidths(widthstDatCred);
                DatDet.SpacingBefore = 10f;

                PdfPCell celd10 = new PdfPCell(new Phrase(("CÓDIGO"), LetTitulos));
                celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(("DESCRIPCIÓN"), LetTitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd11);

                /*PdfPCell celd12 = new PdfPCell(new Phrase(("SERIE"), LetTitulos));
                celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd12);*/

                PdfPCell celd13 = new PdfPCell(new Phrase(("VALOR"), LetTitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd13);

                //*******************************************

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_CODIGO"].ToString()), letravalor));
                    celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd14);


                    PdfPCell celd15 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_DESCRIPCION"].ToString()), letravalor));
                    celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd15);

                    /*PdfPCell celd16 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_SERIE"].ToString()), letravalor));
                    celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd16);*/

                    PdfPCell celd17 = new PdfPCell(new Phrase((Convert.ToDecimal(ds.Tables[1].Rows[i]["AB_VALOR"].ToString()).ToString("###,##0.00")), letravalor));
                    celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatDet.AddCell(celd17);

                    sum = sum + Convert.ToDecimal(Convert.ToDecimal(ds.Tables[1].Rows[i]["AB_VALOR"].ToString()).ToString("###,##0.00"));

                }

                clsTexto t = new clsTexto();
                PdfPCell celTot = new PdfPCell(new Paragraph((t.igualaIzq("TOTAL", 90) + t.igualaIzq(Convert.ToDecimal(sum).ToString("###,##0.00"), 32)), LetTotal));
                celTot.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celTot.Colspan = 3;
                celTot.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatDet.AddCell(celTot);

                Doc.Add(DatDet);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Chunk Nota = new Chunk("\n" + "Con su firma usted acepta que es el único responsable de velar por el buen uso, conservación, administración, " +
                                          "y utilización de los bienes a usted asignados por medio de esta acta. De igual forma, se obliga con la Cooperativa CREA a " +
                                          "cumplir con el proceso de activos fijos y de poner en conocimiento del funcionario pertinente cualquier menoscabo que sufra el bien asignado. \n" +
                                          "En caso de presentarse algún daño o deterioro en dicho bien, usted acepta que es el encargado de responder económicamente a la Cooperativa CREA " +
                                          "por el valor que se genere como consecuencia de su  acción, omisión o negligencia. \n" +
                                          "Para constancia de lo actuado y en fe de conformidad y aceptación, suscriben la presente acta entrega - recepción las personas que intervienen en esta diligencia.", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
            Paragraph pNota = new Paragraph();
            pNota.Alignment = Element.ALIGN_JUSTIFIED;
            pNota.Add(Nota);
            Doc.Add(pNota);

            Chunk OBS = new Chunk("\n" + "OBSERVACIONES" + "\n", FontFactory.GetFont("Verdana", 9, Font.BOLD));
            Paragraph pOBS = new Paragraph();
            pOBS.Alignment = Element.ALIGN_JUSTIFIED;
            pOBS.Add(OBS);
            Doc.Add(pOBS);

            Chunk OBS_DES = new Chunk(txtObservaciones.Text + "\n\n\n\n", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
            Paragraph pOBS_DES = new Paragraph();
            pOBS_DES.Alignment = Element.ALIGN_JUSTIFIED;
            pOBS_DES.Add(OBS_DES);
            Doc.Add(pOBS_DES);

            try
            {
                PdfPTable Firmas = new PdfPTable(3);
                Firmas.WidthPercentage = 100;
                Firmas.TotalWidth = page.Width - 90;
                Firmas.LockedWidth = true;
                Firmas.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                Firmas.SetWidths(widthstDatCred);
                Firmas.SpacingBefore = 10f;

                PdfPCell celdF1 = new PdfPCell(new Phrase(("________________________________"), letravalor));
                celdF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF1.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF1);

                PdfPCell celdF2 = new PdfPCell(new Phrase((""), letravalor));
                celdF2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF2.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF2);

                PdfPCell celdF3 = new PdfPCell(new Phrase(("________________________________"), letravalor));
                celdF3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF3.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF3);

                //*****************************
                PdfPCell celdF4 = new PdfPCell(new Phrase(("Custodio\n\n"
                + ds.Tables[0].Rows[0]["USUARIO_CARGO"]).ToString().ToUpper(), LetFirmas));
                celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF4.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF4);

                PdfPCell celdF5 = new PdfPCell(new Phrase((""), LetFirmas));
                celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF5);

                PdfPCell celdF6 = new PdfPCell(new Phrase(("RESPONSABLE DE LA ASIGNACIÓN" + "\n\n" +
                                                           ds.Tables[0].Rows[0]["BODEGUERO"].ToString()), LetFirmas));
                celdF6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF6.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF6);

                Doc.Add(Firmas);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESCARGAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESCARGAR ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    public void ListaActivosUsuario(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListActivosUsuario(((objUsario)Session["usuarios"]).SCodigoUser, rblActivosBienesControl.SelectedValue,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdBienesAsignar.DataSource = ds.Tables[0];
                    grdBienesAsignar.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR DATOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR DATOS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
        {
            if (((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked)
            {
                grdBienesAsignar.Rows[i].BackColor = System.Drawing.Color.Yellow;
                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).Enabled = true;

                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).Enabled = true;
            }
            else
            {
                grdBienesAsignar.Rows[i].BackColor = System.Drawing.Color.White;
                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Enabled = false;
                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Text = null;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).Enabled = false;

                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).Enabled = false;
            }
        }
    }
    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodUsuario.Text = ddlUsuarios.SelectedValue;
        CargoDepUsuario();
    }
    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucursal.Text = ddlSucursales.SelectedValue;
    }
    protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDep.Text = ddlDepartamento.SelectedValue;
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        lblNumDocumento.Text = txtNumDocBusqueda.Text;
        ListBienesUsuario();
        btnGuardar.Enabled = false;
    }

    protected void grdBieneUsuario_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                if (lblNumDocumento.Text.Length == 0)
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());
                    DataTable dtAsignacionBienes = (DataTable)ViewState["Asignacion"];
                    dtAsignacionBienes.Rows.RemoveAt(rowNum);
                    ViewState["Asignacion"] = dtAsignacionBienes;
                    grdBieneUsuario.DataSource = dtAsignacionBienes;
                    grdBieneUsuario.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage("Solo se puede Eliminar antes de Guardar...");
                }
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR ASIGANCION DE BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR ASIGANCION DE BIENES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "foto")
        {
            try
            {
                if (lblNumDocumento.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Para subir la foto tiene que guardar o recuperar un recepción de activos o bienes de control..");
                    return;
                }

                for (int i = 0; i < grdBieneUsuario.Rows.Count; i++)
                    grdBieneUsuario.Rows[i].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                string sCodigoBien = ((Label)grdBieneUsuario.Rows[sNumROW].FindControl("lblCodBienGRDUS")).Text;

                grdBieneUsuario.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + lblNumDocumento.Text.Substring(2, 8) + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sCodigoBien;
                ModalPopupExtender_DOCUFIN.Show();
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBIR FOTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBIR FOTO");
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

    protected void btnBuscarSolcitudCompra_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupActivosAutorizados.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtNumeroSolcitud_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ddlUsuarios.SelectedValue = txtCodigoUsuarioDestino.Text;
        ddlUsuarios_SelectedIndexChanged(null, null);

        ListaActivosUsuario(out sMensajeError, out sEtiqueta);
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

    protected void grdBienesAsignar_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            //----ESTADOS---
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("12", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRD");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION_CAMPO";
                        DropDownList1.DataValueField = "CODIGO_CAMPO1";
                        DropDownList1.DataBind();

                        DropDownList1.Enabled = false;
                    }
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS GRID", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS GRID");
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

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR ESTADOS GRID", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR ESTADOS GRID");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

                
            }

            //----UBICACIONES---
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaUbicacionesDepartamentos(txtCodDep.Text, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlUbicacionGRD");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "UBIC_DESCRIPCION";
                        DropDownList1.DataValueField = "UBIC_CODIGO";
                        DropDownList1.DataBind();

                        DropDownList1.Enabled = false;
                    }
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR UBICACIONES GRID", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR UBICACIONES GRID");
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR UBICACIONES GRID", ""+ ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR UBICACIONES GRID");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ActivosFijos/AsignacionBienes.aspx");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BusquedaDocumentos.aspx?AsigDev=0");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        btnAgregar_Click(null, null);
        Guardar();
    }

    protected void btnDescargarPDF_Click(object sender, EventArgs e)
    {
        Imprimir();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string Error1, val, valida, Error2;
        if (txtFecha.Text.Length != 0 && txtCodUsuario.Text.Length != 0 && txtCodSucursal.Text.Length != 0 && txtCodDep.Text.Length != 0)
        {
            ValidaOpcionesSeleccionados(out val, out Error1);
            ValidaObsSeleccionado(out valida, out Error2);

            /*ValidaCodigoBien(grdBienesAsignar, grdBieneUsuario, "lblBienCodigoGRD", "lblCodBienGRDUS", "chkSelecciona", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }*/

            if (val == "1")
            {
                if (Error1.Length == 0)
                {
                    if (valida != "0")
                    {
                        if (Error2.Length == 0)
                        {
                            try
                            {
                                if (lblNewMod.Text == "NEW")
                                {
                                    dsActivosFijos.dtAsigBienesDataTable dtAsignacionBienes = new dsActivosFijos.dtAsigBienesDataTable();
                                    ViewState.Add("Asignacion", dtAsignacionBienes);
                                    grdBieneUsuario.DataSource = dtAsignacionBienes;
                                    grdBieneUsuario.DataBind();


                                    for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
                                    {
                                        if (((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked)
                                        {
                                            if (((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue != "P")
                                            {
                                                if (((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).SelectedValue.Length != 0)
                                                {
                                                    if (((Label)grdBienesAsignar.Rows[i].FindControl("lblCodigoGrupoDIGRD")).Text == "18060505" ||
                                                        ((Label)grdBienesAsignar.Rows[i].FindControl("lblCodigoGrupoDIGRD")).Text == "19052005" ||
                                                        ((Label)grdBienesAsignar.Rows[i].FindControl("lblCodigoGrupoDIGRD")).Text == "19052006")
                                                    {
                                                        if (((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).SelectedValue == "-1" ||
                                                            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).SelectedValue == "-1" ||
                                                            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).SelectedValue == "-1")
                                                        {
                                                            OKMessageBox1.ShowMessage("Tiene que completar la información de Confidencialidad, Integridad y Disponibilidad del siguiente activo." + "<br>" +
                                                                                      ((Label)grdBienesAsignar.Rows[i].FindControl("lblBienCodigoGRD")).Text + " " +
                                                                                      ((Label)grdBienesAsignar.Rows[i].FindControl("lblBienDescripGRD")).Text);
                                                            return;
                                                        }
                                                    }


                                                    dtAsignacionBienes.Rows.Add(((Label)grdBienesAsignar.Rows[i].FindControl("lblBienCodigoGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblBienValorGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblBienIdDocgrdGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblBienSerie")).Text,
                                                                                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblBienDescripGRD")).Text,
                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue,
                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).SelectedItem,

                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).SelectedValue,
                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).SelectedItem,
                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).SelectedValue,
                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).SelectedValue,
                                                                                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).SelectedValue,

                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblNumeroSolicitudGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblIDGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblIDAsignacionGRD")).Text,
                                                                                ((Label)grdBienesAsignar.Rows[i].FindControl("lblCodigoUsuBodegueroGRD")).Text
                                                                                );
                                                }
                                                else
                                                {
                                                    OKMessageBox1.ShowMessage("No existe la ubicación del Activo...");
                                                    return;
                                                }
                                            }
                                        }
                                    }

                                    ViewState["Asignacion"] = dtAsignacionBienes;
                                    grdBieneUsuario.DataSource = dtAsignacionBienes;
                                    grdBieneUsuario.DataBind();
                                }
                            }
                            catch (Exception ex)
                            {
                                
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR BIENES");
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
                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error2 : AGREGAR BIENES", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Error2: AGREGAR BIENES");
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
                        OKMessageBox1.ShowMessage("Tiene que llenar las Observaciones de los Bienes por Asignar...");
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error1 : AGREGAR BIENES", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Error1: AGREGAR BIENES");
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
                OKMessageBox1.ShowMessage("Tiene que Seleccionar los Bienes para el Usuario...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no Estan Completos, por favor complete la información de la cabecera.");
        }
    }

    protected void chkSeleccionaTodo_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSeleccionaTodo.Checked == true)
        {
            for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
            {
                ((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked = true;
                grdBienesAsignar.Rows[i].BackColor = System.Drawing.Color.Yellow;
                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue = "A";

                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).Enabled = true;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).Enabled = true;
            }
        }
        else
        {
            for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
            {
                ((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked = false;
                grdBienesAsignar.Rows[i].BackColor = System.Drawing.Color.White;
                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Enabled = false;
                ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Text = null;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue = "P";

                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).Enabled = false;
                ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).Enabled = false;
            }
        }
    }

    protected void rblActivosBienesControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaActivosUsuario(out sMensajeError, out sEtiqueta);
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

    #region CAMBIOS ACTIVOS
    protected void btnSeleccionarTodo_Click(object sender, EventArgs e)
    {

        for (int i = 0; i < grdBienesAsignar.Rows.Count; i++)
        {
            ((CheckBox)grdBienesAsignar.Rows[i].FindControl("chkSelecciona")).Checked = true;
            grdBienesAsignar.Rows[i].BackColor = System.Drawing.Color.Yellow;
            ((TextBox)grdBienesAsignar.Rows[i].FindControl("txtObsGRD")).Enabled = true;
            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).Enabled = true;
            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue = "A";

            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlUbicacionGRD")).Enabled = true;
            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlConfidencialidadGRD")).Enabled = true;
            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlIntegridadGRD")).Enabled = true;
            ((DropDownList)grdBienesAsignar.Rows[i].FindControl("ddlDisponibilidadGRD")).Enabled = true;
        }
    }
    #endregion
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDeDatos;
using System.Runtime.Remoting;

public partial class ActivosFijos_DevolucionBienes : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    string sCodigoOpcion = "ACTFIJO_DEVOLUCION_BIENES";
    string sSubCodigo = "ACT_DEV_FOTO";
    const string CODIGO_OPCION = "ACTFIJO_DEVOLUCION_BIENES";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }


        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sCodigoSucursal;
            DataSet ds = null;

            btnGrabar.Enabled= true;
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            ListarSucursalesBod();
            ListDepartamentos();

            ListarUsuarios();

            ddlUsuarios.Enabled = false;
            ddlUsuarios.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
            ddlUsuarios_SelectedIndexChanged(null, null);

            #region CAMBIOS ACTIVOS
            dsActivosFijos.dtTempActivosBienesDevDataTable dtAsignacionBienes = new dsActivosFijos.dtTempActivosBienesDevDataTable();
            ViewState.Add("ActBienesDev", dtAsignacionBienes);
            grdActivosBienesTemp.DataSource = dtAsignacionBienes;
            grdActivosBienesTemp.DataBind();

            grdBienes.Visible = false;
            grdActivosBienesTemp.Visible = true;
            #endregion

            ListaBodegueros(out sMensajeError, out sEtiqueta);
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

            DatosUsuario(((objUsario)Session["usuarios"]).SCodigoUser, out sCodigoSucursal, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sCodigoSucursal.Trim().Length != 0)
                {
                    if (sCodigoSucursal != ((objUsario)Session["usuarios"]).SCodSuc)
                    {
                        OKMessageBox2.ShowMessage("El codigo de la sucursal es diferente a la sucursal que pertenece..." + "<br>" +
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
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_sucursal_labora from coopcrea.nom_empleados where fecha_ingreso in (select max(fecha_ingreso) from coopcrea.nom_empleados "
                                                                                               + "where numero_identificacion = (select usu_cedula  from coopcrea.sifv_usuarios_sistema where codigo_usuario=" + sCodigoUsuario + ")) "
                                                                                               + "and numero_identificacion = (select usu_cedula  from coopcrea.sifv_usuarios_sistema where codigo_usuario="+ sCodigoUsuario +")", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    #region CABIOS ACTIVOS
                    sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal_labora"].ToString();
                    ddlSucursales.SelectedValue = sCodigoSucursal;
                    ddlSucursales_SelectedIndexChanged(null, null);

                    ddlSucursalesBodeguero.SelectedValue = sCodigoSucursal;
                    ddlSucursalesBodeguero_SelectedIndexChanged(null, null);
                    #endregion
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No se ha encontrado ningun registro con el usuario ingresado";
                }

                sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal_labora"].ToString();
                ddlSucursales.SelectedValue = sCodigoSucursal;
                ddlSucursales_SelectedIndexChanged(null, null);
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

           


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  DATOS USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  DATOS USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void ListaBodegueros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaBodegueros(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuariosBodeguero.DataValueField = "CODIGO_USUARIO";
                    ddlUsuariosBodeguero.DataTextField = "USU_NOMBRES";

                    ddlUsuariosBodeguero.DataSource = ds.Tables[0];
                    ddlUsuariosBodeguero.DataBind();

                    ddlUsuariosBodeguero.SelectedValue = "706";

                    ddlUsuariosBodeguero_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BODEGUEROS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BODEGUEROS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BODEGUEROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BODEGUEROS");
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
            //DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPVError);
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo_usuario, usu_apellidos || ' ' || usu_nombres NOMBRE_USUARIO from sifv_usuarios_sistema  where estado='A' and tipo_usuario='F' order by usu_apellidos", out sError));
            if (sError.Length == 0)
            {
                //if (sPVError.Length == 0)
                //{
                
                    ddlUsuarios.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarios.DataTextField = "NOMBRE_USUARIO";

                    ddlUsuarios.DataSource = ds.Tables[0];
                    ddlUsuarios.DataBind();

                    ddlUsuarios_SelectedIndexChanged(null, null);

                    ddlDepartamentoBodeguero_SelectedIndexChanged(null, null);

                //}
                //else
                //{
                //    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : LISTAR USUARIOS");
                //}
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

   public void CargoDepUsuario(string sCodigoUsuario, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;

        sEtiqueta = "";
        sMensajeError = ""; 
        try
        {
            ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarDatosSql("select * from sifv_usuarios_sistema where codigo_usuario=" + sCodigoUsuario, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTAR DATOS DEPARTAMENTO Y CARGO";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DATOS DEPARTAMENTO Y CARGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DATOS DEPARTAMENTO Y CARGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarSucursalesBod()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSucursales(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursalesBodeguero.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursalesBodeguero.DataTextField = "DESCRIPCION";

                ddlSucursalesBodeguero.DataSource = ds.Tables[0];
                ddlSucursalesBodeguero.DataBind();

                /*ddlSucursalesBodeguero.SelectedValue = "0";

                ddlSucursalesBodeguero_SelectedIndexChanged(null, null);*/

                ddlSucursales.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursales.DataTextField = "DESCRIPCION";

                ddlSucursales.DataSource = ds.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR SUCURSALES", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                ddlDepartamentoBodeguero.DataValueField = "DEP_CODIGO";
                ddlDepartamentoBodeguero.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamentoBodeguero.DataSource = ds.Tables[0];
                ddlDepartamentoBodeguero.DataBind();

                ddlDepartamentoBodeguero_SelectedIndexChanged(null, null);

                ddlDepartamento.DataValueField = "DEP_CODIGO";
                ddlDepartamento.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamento.DataSource = ds.Tables[0];
                ddlDepartamento.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DEPARTAMENTOS", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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


    void ListaBienesDevolucion(string sTipoBusqueda, string sCodigoUsuario,string sCodigoBien,out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaBienesDevolucion(sTipoBusqueda,sCodigoBien,((objUsario)Session["usuarios"]).SCodigoEmp,sCodigoUsuario, rblActivosBienesControl.SelectedValue, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTA BIENES DEVOLUCION";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DEVOLUCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DEVOLUCION");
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
        string sMensajeError, sEtiqueta;
        DataSet ds1 = null;
        try
        {
            #region CAMBIOS ACTIVOS
            grdBienes.Visible = true;
            grdActivosBienesTemp.Visible = false;
            #endregion

            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).datosCabDetalleSoliDev(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroSolicitud.Text, out sError);
            if (sError.Length == 0)
            {
                lblNumDocumento.Text = ds.Tables[0].Rows[0]["AB_DOCUMENTO"].ToString();
                ddlUsuarios.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_USU_DEVUELVE"].ToString();

                #region CAMBIOS ACTIVOS
                if (lblNumDocumento.Text.Trim().Length == 0)
                    btnDescargarPDF.Enabled = false;
                else
                    btnDescargarPDF.Enabled = true;
                #endregion

                txtCodUsuario.Text = ddlUsuarios.SelectedValue;
                CargoDepUsuario(txtCodUsuario.Text, out ds1, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlDepartamento.SelectedValue = ds1.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                    ddlDepartamento_SelectedIndexChanged(null, null);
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

                txtFecha.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["AB_FECHA"].ToString()).ToString("dd/MM/yyyy");
                ddlUsuariosBodeguero.SelectedValue = ds.Tables[0].Rows[0]["USU_CODIGO2"].ToString();
                ddlUsuariosBodeguero_SelectedIndexChanged(null, null);
                ddlSucursalesBodeguero.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                ddlSucursalesBodeguero_SelectedIndexChanged(null, null);
                txtObservaciones.Text = ds.Tables[0].Rows[0]["AB_OBSERVACIONES"].ToString();
                ddlDepartamentoBodeguero.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                ddlDepartamentoBodeguero_SelectedIndexChanged(null, null);

                grdBienes.DataSource = ds.Tables[1];
                grdBienes.DataBind();

                if (grdBienes.Rows.Count != 0)
                {
                    string sActivoBienControl = "";
                    sActivoBienControl = ((Label)grdBienes.Rows[0].FindControl("lblCodBienGRDUSBIEN")).Text.Substring(0, 2);

                    if (sActivoBienControl == "BC")
                        rblActivosBienesControl.SelectedValue = "B";
                    else
                        rblActivosBienesControl.SelectedValue = "A";

                    rblActivosBienesControl_SelectedIndexChanged(null, null);
                }

                btnGrabar.Enabled = false;
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES USUARIO");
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
            for (int i = 0; i < grdBieneDevolucion.Rows.Count; i++)
            {
                if (((CheckBox)grdBieneDevolucion.Rows[i].FindControl("chkSelecciona")).Checked)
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
            /*for (int i = 0; i < grdBieneDevolucion.Rows.Count; i++)
            {
                if (((CheckBox)grdBieneDevolucion.Rows[i].FindControl("chkSelecciona")).Checked && ((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Text.Length == 0)
                {
                    val = "0";
                    grdBieneDevolucion.Rows[i].BackColor = System.Drawing.Color.Red;
                }
            }*/
            return;
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR OBS. SELECCIONADA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR OBS. SELECCIONADA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    void SeleccionarBienes(DataSet dt , out string Error)
    {
        int j=0;
        string Codigo;
        Error = "";
        try
        {
            for (int i = 0; i < grdBienes.Rows.Count; i++)
            {
                if (((Label)grdBienes.Rows[i].FindControl("lblBienCodigoGRDBIEN")).Text == dt.Tables[0].Rows[j]["Pv_Bie_Codigo"].ToString())
                {
                    grdBienes.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    j++;
                }
            }
        }
        catch (Exception ex)
        {
            
            /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }*/

        }
    }

    public void Seleccionar(GridView grd, string schk, CheckBox chk, System.Drawing.Color c, out string Error2)
    {
        try
        {
            Error2 = "";
            #region CAMBIOS ACTIVOS
            dsActivosFijos.dtTempActivosBienesDevDataTable dtAsignacionBienes = new dsActivosFijos.dtTempActivosBienesDevDataTable();
            ViewState.Add("ActBienesDev", dtAsignacionBienes);
            grdActivosBienesTemp.DataSource = dtAsignacionBienes;
            grdActivosBienesTemp.DataBind();
            #endregion

            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (chk.Checked)
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = true;
                    grd.Rows[i].BackColor = c;

                    #region CAMBIOS ACTIVOS
                    dtAsignacionBienes.Rows.Add(((Label)grd.Rows[i].FindControl("lblBienCodigoGRD")).Text,//--BIE_CODIGO
                                                ((Label)grd.Rows[i].FindControl("lblBienDescripGRD")).Text,//--BIE_DESCRIPCION
                                                ((Label)grd.Rows[i].FindControl("lblBienValorGRD")).Text,//--AB_VALOR
                                                ((Label)grd.Rows[i].FindControl("lblBienIdDocgrdGRD")).Text,//--CI_DOCUMENTO
                                                ((TextBox)grd.Rows[i].FindControl("txtObsGRD")).Text,//--AB_OBSERVACIONES
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblNumeroSolcitudgrdGRD")).Text,//--NUMERO_SOLICITUD
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblIdgrdGRD")).Text//--ID
                                                );

                    ViewState["ActBienesDev"] = dtAsignacionBienes;
                    grdActivosBienesTemp.DataSource = dtAsignacionBienes;
                    grdActivosBienesTemp.DataBind();
                    #endregion
                }
                else
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = false;
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error2 = "Exception : SELECCIONAR TODAS LAS OPCIONES <br>" + ex;
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODAS LAS OPCIONES", "" + Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODAS LAS OPCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Guardar()
    {
        string Error1, val, valida, Error2, sMensajeError, sEtiqueta;
        DataSet ds = null, dsDatosEmail = null, dsDatosUsuario = null;

        if (txtFecha.Text.Length != 0 && txtCodUsuarioBodeguero.Text.Length != 0 && txtCodSucursal.Text.Length != 0 && txtCodDepBodeguero.Text.Length != 0 && txtObservaciones.Text.Length != 0)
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

                                dt.Columns.Add("pn_numero_solicitud");
                                dt.Columns.Add("pn_id");

                                dt.Columns.Add("pn_ubic_codigo");
                                dt.Columns.Add("pn_confidencialidad");
                                dt.Columns.Add("pn_integridad");
                                dt.Columns.Add("pn_disponibilidad");

                                dt.Columns.Add("pn_id_asignacion");
                                dt.Columns.Add("pn_codigo_usu_bodeguero");

                                #region CAMBIOS ACTIVOS
                                for (int i = 0; i < grdActivosBienesTemp.Rows.Count; i++)
                                {
                                    DataRow dw = dt.NewRow();

                                    dw["Pv_Bie_Codigo"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblCodBienGRDACTBIE")).Text;
                                    dw["Pn_Valor"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblValorGRDACTBIE")).Text;
                                    dw["Pv_CI_Documento"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblDocGRDACTBIE")).Text;
                                    dw["Pv_ab_observaciones"] = "DEVOLUCION DE BIENES: Usuario:" + ((objUsario)Session["usuarios"]).SCodigoUser; //((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Text;
                                    dw["pv_estado"] = "D";

                                    dw["pn_numero_solicitud"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblNumeroSolcitudgrdGRDACTBIE")).Text;
                                    dw["pn_id"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblIdgrdGRDACTBIE")).Text;

                                    dw["pn_ubic_codigo"] = "-1";
                                    dw["pn_confidencialidad"] = "-1";
                                    dw["pn_integridad"] = "-1";
                                    dw["pn_disponibilidad"] = "-1";

                                    dw["pn_id_asignacion"] = "-1";
                                    dw["pn_codigo_usu_bodeguero"] = "0";

                                    dt.Rows.Add(dw);
                                }
                                #endregion

                                dtA.Tables.Add(dt);


                                (new clsValidacion()).dsDatos("select * from Conf_Plantillas_Envio_Correos where codigo_mail=3", (objGeneral)Session["servidor"], out dsDatosEmail, out sMensajeError);
                                if (sMensajeError.Length != 0)
                                {
                                    
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error : DATOS CORREO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Error : DATOS CORREO");
                                        return;
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                        return;
                                    }
                                }
                                
                                objGeneral objGen = (objGeneral)Session["servidor"];
                                string CodigoSec , Error;
                                if ((new clsActivosFijos(objGen)).GrabarCabContaTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out CodigoSec, txtFecha.Text, txtCodUsuarioBodeguero.Text,
                                                                                             txtCodSucursal.Text, txtObservaciones.Text, "1", txtCodDepBodeguero.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                             dtA, txtCodUsuario.Text, "0", ((objUsario)Session["usuarios"]).SNombreMaquina, rblActivosBienesControl.SelectedValue,out sPVError, out sError))
                                {
                                    if (sPVError.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
                                        btnGrabar.Enabled= false;
                                        lblNumDocumento.Text = CodigoSec;
                                        ListaBienesDevolucion("USU", txtCodUsuario.Text, "", out ds, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length == 0)
                                        {
                                            grdBieneDevolucion.DataSource = ds.Tables[0];
                                            grdBieneDevolucion.DataBind();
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
                                        ListBienesUsuario();
                                        SeleccionarBienes(dtA, out Error);

                                        (new clsValidacion()).dsDatos("select * from Conf_Plantillas_Envio_Correos where codigo_mail=3", (objGeneral)Session["servidor"], out dsDatosEmail, out sMensajeError);
                                        if (sMensajeError.Length != 0)
                                        {
                                            
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "DATOS CORREO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "DATOS CORREO");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }
                                        }

                                        string sAsunto = dsDatosEmail.Tables[0].Rows[0]["ASUNTO"].ToString().Replace("i¿n", "ión");
                                        sAsunto = sAsunto.Replace("r¿d", "réd");

                                        (new clsValidacion()).dsDatos("select * from sifv_usuarios_sistema where codigo_usuario=" + txtCodUsuarioBodeguero.Text, (objGeneral)Session["servidor"], out dsDatosUsuario, out sMensajeError);
                                        if (sMensajeError.Length != 0)
                                        {
                                           
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "DATOS USUARIO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "DATOS USUARIO");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }

                                        }

                                        string sEmailDestino = dsDatosUsuario.Tables[0].Rows[0]["EMAIL"].ToString();

                                        (new clsValidacion()).EnvioCorreoElectronico(sEmailDestino, sAsunto,
                                                         dsDatosEmail.Tables[0].Rows[0]["CUERPO"].ToString() + " " + txtCodUsuario.Text + " " + ddlUsuarios.SelectedItem, "072881707",
                                                         dsDatosEmail.Tables[0].Rows[0]["CORREO_ENVIA"].ToString(), dsDatosEmail.Tables[0].Rows[0]["CONTRASENA"].ToString(),
                                                         "CREA LTDA.", dsDatosEmail.Tables[0].Rows[0]["SERVIDOR_CORREO_SALIENTE"].ToString(),
                                                         dsDatosEmail.Tables[0].Rows[0]["PUERTO"].ToString(), "true", "", 
                                                         r.pathTemp + @"\imagenes\ImgEncabezadoCrea.png", r.pathTemp + @"\imagenes\ImgPiePagina.png",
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
                                    else
                                    {
                                        
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MESAJE BD : GUARDAR DEVOLUCIÓN BIENES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MESAJE BD : GUARDAR DEVOLUCIÓN BIENES");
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
                                    
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DEVOLUCIÓN BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DEVOLUCIÓN BIENES");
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
                               
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DEVOLUCIÓN BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DEVOLUCIÓN BIENES");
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
                            //OKMessageBox1.ShowMessage(Error2);
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error2 : GUARDAR DEVOLUCIÓN BIENES", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Error2 : GUARDAR DEVOLUCIÓN BIENES");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error1 : GUARDAR DEVOLUCIÓN BIENES", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Error1 : GUARDAR DEVOLUCIÓN BIENES");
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

    private void guardarSolicitud()
    {
        string codigoDevolucionOut, Error1, val, valida, Error2, sMensajeError, sEtiqueta, Error, sCuerpo, ruta = "";
        
        DataSet ds = null, dsDatosEmail = null, dsDatosUsuario = null;

        try
        {
            if (txtFecha.Text.Length != 0 && txtCodUsuarioBodeguero.Text.Length != 0 && txtCodSucursal.Text.Length != 0 && txtCodDepBodeguero.Text.Length != 0 && txtObservaciones.Text.Length != 0)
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
                                DataSet dtA = new DataSet();

                                DataTable dt = new DataTable("Bienes");

                                dt.Columns.Add("pv_bie_codigo");
                                dt.Columns.Add("pv_ab_observaciones");
                                dt.Columns.Add("pn_ab_valor");
                                dt.Columns.Add("pv_ci_documento");
                                dt.Columns.Add("pn_ubic_codigo");
                                dt.Columns.Add("pn_confidencialidad");
                                dt.Columns.Add("pn_integridad");
                                dt.Columns.Add("pn_disponibilidad");
                                dt.Columns.Add("pn_numero_solicitud");
                                dt.Columns.Add("pn_id");
                                dt.Columns.Add("pn_id_asignacion");

                                #region CAMBIOS ACTIVOS
                                for (int i = 0; i < grdActivosBienesTemp.Rows.Count; i++)
                                {
                                    DataRow dw = dt.NewRow();

                                    dw["pv_bie_codigo"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblCodBienGRDACTBIE")).Text;
                                    dw["pv_ab_observaciones"] = "DEVOLUCION DE BIENES: Usuario:" + ((objUsario)Session["usuarios"]).SCodigoUser; //((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Text;
                                    dw["pn_ab_valor"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblValorGRDACTBIE")).Text;
                                    dw["pv_ci_documento"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblDocGRDACTBIE")).Text;
                                    dw["pn_ubic_codigo"] = "-1";
                                    dw["pn_confidencialidad"] = "-1";
                                    dw["pn_integridad"] = "-1";
                                    dw["pn_disponibilidad"] = "-1";
                                    dw["pn_numero_solicitud"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblNumeroSolcitudgrdGRDACTBIE")).Text;
                                    dw["pn_id"] = ((Label)grdActivosBienesTemp.Rows[i].FindControl("lblIdgrdGRDACTBIE")).Text;
                                    dw["pn_id_asignacion"] = "-1";

                                    dt.Rows.Add(dw);
                                }
                                #endregion

                                dtA.Tables.Add(dt);

                                if (lblNumeroSolicitud.Text.Length != 0)
                                {
                                    OKMessageBox1.ShowMessage("La solicitud: " + lblNumeroSolicitud.Text + " ya se encuentra guardada.", "MENSAJE");
                                    return;
                                }

                                if ((new clsActivosFijos((objGeneral)Session["servidor"])).guardarCabDetDevolucion("GRABAR", txtFecha.Text, txtCodUsuarioBodeguero.Text,
                                                                                            txtCodSucursal.Text, txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                                            txtCodDepBodeguero.Text, "0", "0", txtCodUsuario.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblNumeroSolicitud.Text.Length == 0 ? "-1" : lblNumeroSolicitud.Text,
                                                                                            "0", dtA, out codigoDevolucionOut, out sPVError, out sError))
                                {
                                    if (sPVError.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage("Estimado usuario " + ((objUsario)Session["usuarios"]).SNomApe + " se ha generado su solicitud de devolución de activos fijos, esperando confirmación.");
                                        btnGrabar.Enabled = false;
                                        lblNumeroSolicitud.Text = codigoDevolucionOut;

                                        ListaBienesDevolucion("USU", txtCodUsuario.Text, "", out ds, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length == 0)
                                        {
                                            grdBieneDevolucion.DataSource = ds.Tables[0];
                                            grdBieneDevolucion.DataBind();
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
                                        ListBienesUsuario();
                                        SeleccionarBienes(dtA, out Error);

                                        #region CORREO USUARIO DESTINO
                                        imprimirSolicitud(out ruta, out sMensajeError, out sEtiqueta);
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

                                        (new clsValidacion()).dsDatos("select * from sifv_usuarios_sistema where codigo_usuario=" + txtCodUsuarioBodeguero.Text, (objGeneral)Session["servidor"], out dsDatosUsuario, out sMensajeError);
                                        if (sMensajeError.Length != 0)
                                        {

                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "DATOS USUARIO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "DATOS USUARIO");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }

                                        }

                                        string sEmailDestino = dsDatosUsuario.Tables[0].Rows[0]["EMAIL"].ToString();

                                        sCuerpo = "Estimado usuario, revisar la solicitud de devolucion Nro: " + lblNumeroSolicitud.Text + "<br>" +
                                                   "Custodio que devuelve:" + txtCodUsuario.Text + " " + ddlUsuarios.SelectedItem + "<br>" +
                                                   "Agencia:" + txtCodSucursal.Text + " " + ddlSucursales.SelectedItem;

                                        (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "3", sCuerpo,"", sEmailDestino, "COOPERATIVA CREA", "true",
                                                                                     ruta, out sMensajeError, out sEtiqueta);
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
                                        #endregion

                                        #region CORREO ORIGEN
                                        /*dsDatosUsuario = null;
                                        (new clsValidacion()).dsDatos("select * from sifv_usuarios_sistema where codigo_usuario=" + txtCodUsuario.Text, (objGeneral)Session["servidor"], out dsDatosUsuario, out sMensajeError);
                                        if (sMensajeError.Length != 0)
                                        {

                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "DATOS USUARIO ORIGEN", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "DATOS USUARIO ORIGEN");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }

                                        }

                                        sEmailDestino = dsDatosUsuario.Tables[0].Rows[0]["EMAIL"].ToString();

                                        sCuerpo = "Estimado usuario " + txtCodUsuario.Text + " " + ddlUsuarios.SelectedItem + "<br>" +
                                                   "Se ha generado su solicitud de devolución de activos fijos, esperando confirmación:";

                                        (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "3", sCuerpo, sEmailDestino, "COOPERATIVA CREA", "true",
                                                                                     "", out sMensajeError, out sEtiqueta);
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
                                        }*/
                                        #endregion
                                    }
                                    else
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MESAJE BD : GUARDAR DEVOLUCIÓN BIENES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MESAJE BD : GUARDAR DEVOLUCIÓN BIENES");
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
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DEVOLUCIÓN BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DEVOLUCIÓN BIENES");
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
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error2 : GUARDAR DEVOLUCIÓN BIENES", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Error2 : GUARDAR DEVOLUCIÓN BIENES");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error1 : GUARDAR DEVOLUCIÓN BIENES", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Error1 : GUARDAR DEVOLUCIÓN BIENES");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DEVOLUCIÓN BIENES", "" + ex + sPVError + " - " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DEVOLUCIÓN BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    r2d2 r = new r2d2();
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
        int cont, suma;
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
    void Imprimir()
    {
        try
        {
            if (lblNumDocumento.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del documento para la impresión.");
                return;
            }

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ReingresoBienes_" + sIP + ".pdf";

            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargaListaAsignaReingBienes(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                                            lblNumDocumento.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No se ha encontrado la información para la impresión...");
                        return;
                    }
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRESIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRESIÓN");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRESIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRESIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }


            }
            
            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(35.0f, 35.0f, 95.0f, 40f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            string sTitulo = "";
            if (rblActivosBienesControl.SelectedValue == "A")
                sTitulo = "DEVOLUCIÓN DE ACTIVOS";
            else
                sTitulo = "DEVOLUCIÓN DE BIENES DE CONTROL";


            Chunk Titulo = new Chunk(sTitulo, FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            
            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            //**************DATOS CABECERA************************
            PdfPTable DatCabPrin = new PdfPTable(2);
            DatCabPrin.WidthPercentage = 100;
            DatCabPrin.TotalWidth = page.Width - 90;
            DatCabPrin.HorizontalAlignment = 0;
            float[] widthstDatCabPrin = new float[] { .3f, .3f };
            DatCabPrin.SetWidths(widthstDatCabPrin);
            DatCabPrin.SpacingBefore = 10f;

            try
            {
                PdfPTable DatCabDoc = new PdfPTable(2);
                DatCabDoc.WidthPercentage = 100;
                DatCabDoc.TotalWidth = page.Width - 90;
                DatCabDoc.HorizontalAlignment = 0;
                float[] widthstDatCabDoc = new float[] { .3f, .3f };
                DatCabDoc.SetWidths(widthstDatCabDoc);
                DatCabDoc.SpacingBefore = 10f;

                //----
                PdfPCell celdDoc = new PdfPCell(new Phrase("# Documento: " + ds.Tables[0].Rows[0]["AB_DOCUMENTO"].ToString(), LetTitulos));
                celdDoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDoc.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabDoc.AddCell(celdDoc);

                PdfPCell celdFec = new PdfPCell(new Phrase(("Fecha: " + Convert.ToDateTime(ds.Tables[0].Rows[0]["AB_FECHA"].ToString()).ToString("dd/MM/yyyy")), LetTitulos));
                celdFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFec.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabDoc.AddCell(celdFec);

                Doc.Add(DatCabDoc);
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

            

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA DOC", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CABECERA DOC");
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
                //----
                PdfPCell celd01 = new PdfPCell(new Phrase("Usuario Origen", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabPrin.AddCell(celd01);
                
                PdfPCell celd04 = new PdfPCell(new Phrase(("Usuario Destino"), LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd04.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabPrin.AddCell(celd04);

                Font LetraInfoCabB = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetraInfoCabN = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                
                //---INFORMACION DEL USUARIO ORIGEN

                PdfPTable DatCabInfo = new PdfPTable(2);
                DatCabInfo.WidthPercentage = 100;
                DatCabInfo.TotalWidth = page.Width - 90;
                DatCabInfo.HorizontalAlignment = 0;
                float[] widthstCabInfo = new float[] { .2f, .3f };
                DatCabInfo.SetWidths(widthstCabInfo);
                DatCabInfo.SpacingBefore = 10f;

                PdfPCell celdCI1 = new PdfPCell(new Phrase("Usuario:", LetraInfoCabB));
                celdCI1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI1);

                PdfPCell celdCI2 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CODIGO_USU_DEVUELVE"].ToString() + " " +
                                                           ds.Tables[0].Rows[0]["nombre_usu_devuelve"].ToString()), LetraInfoCabN));
                celdCI2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI2);

                //----

                PdfPCell celdCI3 = new PdfPCell(new Phrase("Proceso:", LetraInfoCabB));
                celdCI3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI3);

                PdfPCell celdCI4 = new PdfPCell(new Phrase((txtCodDep.Text + " " + ddlDepartamento.SelectedItem), LetraInfoCabN));
                celdCI4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI4);


                //---INFORMACION DEL USUARIO DESTINO
                PdfPTable DatCabInfoD = new PdfPTable(2);
                DatCabInfoD.WidthPercentage = 100;
                DatCabInfoD.TotalWidth = page.Width - 90;
                DatCabInfoD.HorizontalAlignment = 0;
                float[] widthstCabInfoD = new float[] { .2f, .3f };
                DatCabInfoD.SetWidths(widthstCabInfoD);
                DatCabInfoD.SpacingBefore = 10f;

                PdfPCell celdCID1 = new PdfPCell(new Phrase("Usuario:", LetraInfoCabB));
                celdCID1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID1);

                PdfPCell celdCID2 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["USU_CODIGO2"].ToString() + " " +
                                                           ds.Tables[0].Rows[0]["USUARIO_DESTINO"].ToString()), LetraInfoCabN));
                celdCID2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID2);

                //---

                PdfPCell celdCID3 = new PdfPCell(new Phrase("Proceso:", LetraInfoCabB));
                celdCID3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID3);

                PdfPCell celdCID4 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["dep_codigo"].ToString() + " " +
                                                             ds.Tables[0].Rows[0]["dep_descripcion"].ToString()), LetraInfoCabN));
                celdCID4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID4);

                //---

                PdfPCell celdCID5 = new PdfPCell(new Phrase("Sucursal:", LetraInfoCabB));
                celdCID5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID5.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID5);

                PdfPCell celdCID6 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString() + " " +
                                                             ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString()), LetraInfoCabN));
                celdCID6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID6.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID6);


                PdfPCell celd4 = new PdfPCell(DatCabInfo);
                celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                celd4.PaddingRight = 1f;
                celd4.PaddingLeft = 1f;
                celd4.PaddingBottom = 1f;
                DatCabPrin.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(DatCabInfoD);
                celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                celd5.PaddingRight = 1f;
                celd5.PaddingLeft = 1f;
                celd5.PaddingBottom = 1f;
                DatCabPrin.AddCell(celd5);

                Doc.Add(DatCabPrin);
            }
            catch (Exception ex)
            {
              


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                Font letraTit = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraDet = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font LetTotal = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

                Decimal sum = 0;
                PdfPTable DatDet = new PdfPTable(4);
                DatDet.WidthPercentage = 100;
                DatDet.TotalWidth = page.Width - 90;
                DatDet.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f, .1f };
                DatDet.SetWidths(widthstDatCred);
                DatDet.SpacingBefore = 10f;

                PdfPCell celdT = new PdfPCell(new Phrase(("DETALLE"), letraTit));
                celdT.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdT.HorizontalAlignment = Element.ALIGN_CENTER;
                celdT.PaddingTop = 5;
                celdT.PaddingBottom = 5;
                celdT.Colspan = 4;
                DatDet.AddCell(celdT);

                //---

                PdfPCell celd10 = new PdfPCell(new Phrase(("Código"), letraTit));
                celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(("Descripción"), letraTit));
                celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(("Serie"), letraTit));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase(("Valor"), letraTit));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd13);

                //*******************************************

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_CODIGO"].ToString()), letraDet));
                    celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd14);


                    PdfPCell celd15 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_DESCRIPCION"].ToString()), letraDet));
                    celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_SERIE"].ToString()), letraDet));
                    celd16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase((Convert.ToDecimal(ds.Tables[1].Rows[i]["AB_VALOR"].ToString()).ToString("###,##0.00")), letraDet));
                    celd17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatDet.AddCell(celd17);

                    sum = sum + Convert.ToDecimal(Convert.ToDecimal(ds.Tables[1].Rows[i]["AB_VALOR"].ToString()).ToString("###,##0.00"));

                }
                clsTexto t = new clsTexto();
                PdfPCell celTot = new PdfPCell(new Paragraph((t.igualaIzq("TOTAL", 90) + t.igualaIzq(Convert.ToDecimal(sum).ToString("###,##0.00"), 32)), LetTotal));
                celTot.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTot.Colspan = 4;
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

            Chunk Nota = new Chunk("\n" + "En caso de pérdida o daño de estos bienes, ocacionados por negligencia, me comprometo a reponerlos o asumir " +
                                   "el valor correspondiente. Si la Transferencia de estos bienes a otras unidades administrativas de la cooperativa no se " +
                                   "realiza mediante una acta de Entrega/Recepción, también responderé por el valor de lo bienes transferidos.", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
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
                Font LetFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable Firmas = new PdfPTable(3);
                Firmas.WidthPercentage = 100;
                Firmas.TotalWidth = page.Width - 90;
                Firmas.LockedWidth = true;
                Firmas.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                Firmas.SetWidths(widthstDatCred);
                Firmas.SpacingBefore = 10f;

                PdfPCell celdF1 = new PdfPCell(new Phrase(("________________________________"), LetFirmas));
                celdF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF1.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF1);

                PdfPCell celdF2 = new PdfPCell(new Phrase(("________________________________"), LetFirmas));
                celdF2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF2.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF2);

                PdfPCell celdF3 = new PdfPCell(new Phrase(("________________________________"), LetFirmas));
                celdF3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF3.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF3);

                //*****************************
                PdfPCell celdF4 = new PdfPCell(new Phrase(("Usuario Devuelve\n"
                + ds.Tables[0].Rows[0]["nombre_usu_devuelve"].ToString()), LetFirmas));
                celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF4.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF4);

                PdfPCell celdF5 = new PdfPCell(new Phrase(("Usuario Recibe\n"
                + ds.Tables[0].Rows[0]["USUARIO_DESTINO"].ToString()), LetFirmas));
                celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF5);

                PdfPCell celdF6 = new PdfPCell(new Phrase(("VEEDOR"), LetFirmas));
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

    void imprimirSolicitud(out string ruta,out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        ruta = "";

        try
        {
            if (lblNumeroSolicitud.Text.Trim().Length == 0)
            {
                etiqueta = "MENSAJE";
                mensajeError = "No existe el código del documento para la impresión.";
                return;
            }

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = DateTime.Now.Ticks.ToString();
            string fic = r.pathTemp + @"temp\ReingresoBienes_" + sIP + ".pdf";
            ruta = fic;

            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).datosCabDetalleSoliDev(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroSolicitud.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count == 0)
                {
                    etiqueta = "MENSAJE";
                    mensajeError = "No se ha encontrado la información para la impresión...";
                    return;
                }
            }
            else
            {
                etiqueta = "ERROR: DATOS SOLICITUD";
                mensajeError = sError;
            }

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(35.0f, 35.0f, 95.0f, 40f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            string sTitulo = "";
            if (rblActivosBienesControl.SelectedValue == "A")
                sTitulo = "DEVOLUCIÓN DE ACTIVOS";
            else
                sTitulo = "DEVOLUCIÓN DE BIENES DE CONTROL";


            Chunk Titulo = new Chunk(sTitulo, FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);


            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            //**************DATOS CABECERA************************
            PdfPTable DatCabPrin = new PdfPTable(2);
            DatCabPrin.WidthPercentage = 100;
            DatCabPrin.TotalWidth = page.Width - 90;
            DatCabPrin.HorizontalAlignment = 0;
            float[] widthstDatCabPrin = new float[] { .3f, .3f };
            DatCabPrin.SetWidths(widthstDatCabPrin);
            DatCabPrin.SpacingBefore = 10f;

            try
            {
                PdfPTable DatCabDoc = new PdfPTable(2);
                DatCabDoc.WidthPercentage = 100;
                DatCabDoc.TotalWidth = page.Width - 90;
                DatCabDoc.HorizontalAlignment = 0;
                float[] widthstDatCabDoc = new float[] { .3f, .3f };
                DatCabDoc.SetWidths(widthstDatCabDoc);
                DatCabDoc.SpacingBefore = 10f;

                //----
                PdfPCell celdDoc = new PdfPCell(new Phrase("# Solicitud: " + ds.Tables[0].Rows[0]["codigo_devolucion"].ToString(), LetTitulos));
                celdDoc.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDoc.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabDoc.AddCell(celdDoc);

                PdfPCell celdFec = new PdfPCell(new Phrase(("Fecha: " + Convert.ToDateTime(ds.Tables[0].Rows[0]["AB_FECHA"].ToString()).ToString("dd/MM/yyyy")), LetTitulos));
                celdFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFec.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabDoc.AddCell(celdFec);

                Doc.Add(DatCabDoc);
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

                etiqueta = "Exception : IMPRIMIR CABECERA DOC";
                mensajeError = "" + ex;
            }

            try
            {
                //----
                PdfPCell celd01 = new PdfPCell(new Phrase("Usuario Origen", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabPrin.AddCell(celd01);

                PdfPCell celd04 = new PdfPCell(new Phrase(("Usuario Destino"), LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd04.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCabPrin.AddCell(celd04);

                Font LetraInfoCabB = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetraInfoCabN = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);


                //---INFORMACION DEL USUARIO ORIGEN

                PdfPTable DatCabInfo = new PdfPTable(2);
                DatCabInfo.WidthPercentage = 100;
                DatCabInfo.TotalWidth = page.Width - 90;
                DatCabInfo.HorizontalAlignment = 0;
                float[] widthstCabInfo = new float[] { .2f, .3f };
                DatCabInfo.SetWidths(widthstCabInfo);
                DatCabInfo.SpacingBefore = 10f;

                PdfPCell celdCI1 = new PdfPCell(new Phrase("Usuario:", LetraInfoCabB));
                celdCI1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI1);

                PdfPCell celdCI2 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CODIGO_USU_DEVUELVE"].ToString() + " " +
                                                           ds.Tables[0].Rows[0]["nombre_usu_devuelve"].ToString()), LetraInfoCabN));
                celdCI2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI2);

                //----

                PdfPCell celdCI3 = new PdfPCell(new Phrase("Proceso:", LetraInfoCabB));
                celdCI3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI3);

                PdfPCell celdCI4 = new PdfPCell(new Phrase((txtCodDep.Text + " " + ddlDepartamento.SelectedItem), LetraInfoCabN));
                celdCI4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCI4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfo.AddCell(celdCI4);


                //---INFORMACION DEL USUARIO DESTINO
                PdfPTable DatCabInfoD = new PdfPTable(2);
                DatCabInfoD.WidthPercentage = 100;
                DatCabInfoD.TotalWidth = page.Width - 90;
                DatCabInfoD.HorizontalAlignment = 0;
                float[] widthstCabInfoD = new float[] { .2f, .3f };
                DatCabInfoD.SetWidths(widthstCabInfoD);
                DatCabInfoD.SpacingBefore = 10f;

                PdfPCell celdCID1 = new PdfPCell(new Phrase("Usuario:", LetraInfoCabB));
                celdCID1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID1.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID1);

                PdfPCell celdCID2 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["USU_CODIGO2"].ToString() + " " +
                                                           ds.Tables[0].Rows[0]["USUARIO_DESTINO"].ToString()), LetraInfoCabN));
                celdCID2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID2.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID2);

                //---

                PdfPCell celdCID3 = new PdfPCell(new Phrase("Proceso:", LetraInfoCabB));
                celdCID3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID3.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID3);

                PdfPCell celdCID4 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["dep_codigo"].ToString() + " " +
                                                             ds.Tables[0].Rows[0]["dep_descripcion"].ToString()), LetraInfoCabN));
                celdCID4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID4.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID4);

                //---

                PdfPCell celdCID5 = new PdfPCell(new Phrase("Sucursal:", LetraInfoCabB));
                celdCID5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID5.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID5);

                PdfPCell celdCID6 = new PdfPCell(new Phrase((ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString() + " " +
                                                             ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString()), LetraInfoCabN));
                celdCID6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdCID6.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCabInfoD.AddCell(celdCID6);


                PdfPCell celd4 = new PdfPCell(DatCabInfo);
                celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                celd4.PaddingRight = 1f;
                celd4.PaddingLeft = 1f;
                celd4.PaddingBottom = 1f;
                DatCabPrin.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(DatCabInfoD);
                celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                celd5.PaddingRight = 1f;
                celd5.PaddingLeft = 1f;
                celd5.PaddingBottom = 1f;
                DatCabPrin.AddCell(celd5);

                Doc.Add(DatCabPrin);
            }
            catch (Exception ex)
            {
                etiqueta = "Exception : CABECERA";
                mensajeError = "" + ex;
            }


            Chunk Espacio = new Chunk("\n", FontFactory.GetFont("Verdana", 9, Font.BOLD));
            Paragraph pEspacio = new Paragraph();
            pEspacio.Alignment = Element.ALIGN_JUSTIFIED;
            pEspacio.Add(Espacio);
            Doc.Add(pEspacio);


            try
            {
                Font letraTit = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letraDet = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font LetTotal = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

                Decimal sum = 0;
                PdfPTable DatDet = new PdfPTable(4);
                DatDet.WidthPercentage = 100;
                DatDet.TotalWidth = page.Width - 90;
                DatDet.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f, .1f };
                DatDet.SetWidths(widthstDatCred);
                DatDet.SpacingBefore = 10f;

                PdfPCell celdT = new PdfPCell(new Phrase(("DETALLE"), letraTit));
                celdT.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdT.HorizontalAlignment = Element.ALIGN_CENTER;
                celdT.PaddingTop = 5;
                celdT.PaddingBottom = 5;
                celdT.Colspan = 4;
                DatDet.AddCell(celdT);

                //---

                PdfPCell celd10 = new PdfPCell(new Phrase(("Código"), letraTit));
                celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase(("Descripción"), letraTit));
                celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(("Serie"), letraTit));
                celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd12);

                PdfPCell celd13 = new PdfPCell(new Phrase(("Valor"), letraTit));
                celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                DatDet.AddCell(celd13);

                //*******************************************

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd14 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_CODIGO"].ToString()), letraDet));
                    celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd14);


                    PdfPCell celd15 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_DESCRIPCION"].ToString()), letraDet));
                    celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase((ds.Tables[1].Rows[i]["BIE_SERIE"].ToString()), letraDet));
                    celd16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDet.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase((Convert.ToDecimal(ds.Tables[1].Rows[i]["AB_VALOR"].ToString()).ToString("###,##0.00")), letraDet));
                    celd17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd17.HorizontalAlignment = Element.ALIGN_RIGHT;
                    DatDet.AddCell(celd17);

                    sum = sum + Convert.ToDecimal(Convert.ToDecimal(ds.Tables[1].Rows[i]["AB_VALOR"].ToString()).ToString("###,##0.00"));

                }
                clsTexto t = new clsTexto();
                PdfPCell celTot = new PdfPCell(new Paragraph((t.igualaIzq("TOTAL", 90) + t.igualaIzq(Convert.ToDecimal(sum).ToString("###,##0.00"), 32)), LetTotal));
                celTot.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTot.Colspan = 4;
                celTot.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatDet.AddCell(celTot);

                Doc.Add(DatDet);
            }
            catch (Exception ex)
            {
                etiqueta = "Exception : DETALLE";
                mensajeError = "" + ex;
            }

            Chunk Nota = new Chunk("\n" + "En caso de pérdida o daño de estos bienes, ocacionados por negligencia, me comprometo a reponerlos o asumir " +
                                   "el valor correspondiente. Si la Transferencia de estos bienes a otras unidades administrativas de la cooperativa no se " +
                                   "realiza mediante una acta de Entrega/Recepción, también responderé por el valor de lo bienes transferidos.", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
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
                Font LetFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable Firmas = new PdfPTable(3);
                Firmas.WidthPercentage = 100;
                Firmas.TotalWidth = page.Width - 90;
                Firmas.LockedWidth = true;
                Firmas.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .1f, .1f };
                Firmas.SetWidths(widthstDatCred);
                Firmas.SpacingBefore = 10f;

                PdfPCell celdF1 = new PdfPCell(new Phrase(("________________________________"), LetFirmas));
                celdF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF1.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF1);

                PdfPCell celdF2 = new PdfPCell(new Phrase(("________________________________"), LetFirmas));
                celdF2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF2.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF2);

                PdfPCell celdF3 = new PdfPCell(new Phrase(("________________________________"), LetFirmas));
                celdF3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF3.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF3);

                //*****************************
                PdfPCell celdF4 = new PdfPCell(new Phrase(("Usuario Devuelve\n"
                + ds.Tables[0].Rows[0]["nombre_usu_devuelve"].ToString()), LetFirmas));
                celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF4.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF4);

                PdfPCell celdF5 = new PdfPCell(new Phrase(("Usuario Recibe\n"
                + ds.Tables[0].Rows[0]["USUARIO_DESTINO"].ToString()), LetFirmas));
                celdF5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF5.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF5);

                PdfPCell celdF6 = new PdfPCell(new Phrase(("VEEDOR"), LetFirmas));
                celdF6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdF6.HorizontalAlignment = Element.ALIGN_CENTER;
                Firmas.AddCell(celdF6);

                Doc.Add(Firmas);
            }
            catch (Exception ex)
            {
                etiqueta = "Exception : FIRMAS";
                mensajeError = "" + ex;
            }

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            /*string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }*/
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : DESCARGAR ARCHIVO";
            mensajeError = "" + ex;
        }

    }

    public void NuevoRegistro()
    {
        lblNumDocumento.Text = null;
        txtFecha.Text = System.DateTime.Now.ToShortDateString();
        ddlUsuariosBodeguero.SelectedIndex = 0;
        txtCodUsuarioBodeguero.Text = ddlUsuariosBodeguero.SelectedValue;
        ddlSucursalesBodeguero.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
        txtCodSucursalBodeguero.Text = ddlSucursalesBodeguero.SelectedValue;
        txtObservaciones.Text = null;
        grdBienes.DataSource = null;
        grdBienes.DataBind();
        txtCodigoBien.Text = null;
        chkSeleccionarTodo.Checked = false;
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

    protected void ddlSucursalesBodeguero_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucursalBodeguero.Text = ddlSucursalesBodeguero.SelectedValue;
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            dsActivosFijos.dtTempActivosBienesDevDataTable dtAsignacionBienes = new dsActivosFijos.dtTempActivosBienesDevDataTable();
            ViewState.Add("ActBienesDev", dtAsignacionBienes);
            grdActivosBienesTemp.DataSource = dtAsignacionBienes;
            grdActivosBienesTemp.DataBind();

            for (int i = 0; i < grdBieneDevolucion.Rows.Count; i++)
            {
                if (((CheckBox)grdBieneDevolucion.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    grdBieneDevolucion.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    ((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Enabled = true;

                    #region CAMBIOS ACTIVOS
                    dtAsignacionBienes.Rows.Add(((Label)grdBieneDevolucion.Rows[i].FindControl("lblBienCodigoGRD")).Text,//--BIE_CODIGO
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblBienDescripGRD")).Text,//--BIE_DESCRIPCION
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblBienValorGRD")).Text,//--AB_VALOR
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblBienIdDocgrdGRD")).Text,//--CI_DOCUMENTO
                                                ((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Text,//--AB_OBSERVACIONES
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblNumeroSolcitudgrdGRD")).Text,//--NUMERO_SOLICITUD
                                                ((Label)grdBieneDevolucion.Rows[i].FindControl("lblIdgrdGRD")).Text//--ID
                                                );

                    ViewState["ActBienesDev"] = dtAsignacionBienes;
                    grdActivosBienesTemp.DataSource = dtAsignacionBienes;
                    grdActivosBienesTemp.DataBind();
                    #endregion
                }
                else
                {
                    grdBieneDevolucion.Rows[i].BackColor = System.Drawing.Color.White;
                    ((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Enabled = false;
                    ((TextBox)grdBieneDevolucion.Rows[i].FindControl("txtObsGRD")).Text = null;
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void Buttoni_Click(object sender, EventArgs e)
    {
        lblNumeroSolicitud.Text = txtNumDocBusqueda.Text;
        ListBienesUsuario();
        btnGrabar.Enabled= false;
    }

    protected void ddlUsuariosBodeguero_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds;
        string sMensajeError, sEtiqueta;

        txtCodUsuarioBodeguero.Text = ddlUsuariosBodeguero.SelectedValue;

        if (txtCodUsuarioBodeguero.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del bodeguero...");
            return;
        }

        CargoDepUsuario(txtCodUsuarioBodeguero.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString().Length != 0)
            {
                ddlDepartamentoBodeguero.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                ddlDepartamentoBodeguero_SelectedIndexChanged(null, null);
            }
            else
            {
                SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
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

    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet ds;
        string sMensajeError, sEtiqueta;

        txtCodUsuario.Text = ddlUsuarios.SelectedValue;
        CargoDepUsuario(txtCodUsuario.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString().Length != 0)
            {
                ddlDepartamento.SelectedValue = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                ddlDepartamento_SelectedIndexChanged(null, null);

                ListaBienesDevolucion("USU", txtCodUsuario.Text, "", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdBieneDevolucion.DataSource = ds.Tables[0];
                    grdBieneDevolucion.DataBind();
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
            else
            {
                SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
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

        NuevoRegistro();
    }

    protected void ddlDepartamentoBodeguero_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDepBodeguero.Text = ddlDepartamentoBodeguero.SelectedValue;
    }

    protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDep.Text = ddlDepartamento.SelectedValue;
    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucursal.Text = ddlSucursales.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ActivosFijos/DevolucionBienes.aspx");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        //Iframe1.Attributes.Add("src", "BusquedaDocumentos.aspx?AsigDev=1");
        Iframe1.Attributes.Add("src", "ActBusquedaSoliDevBienes.aspx?AsigDev=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        //Guardar();
        guardarSolicitud();
    }

    protected void btnDescargarPDF_Click(object sender, EventArgs e)
    {
        Imprimir();
    }

    protected void chkSeleccionarTodo_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdBieneDevolucion, "chkSelecciona", chkSeleccionarTodo, c, out Error2);
        if (Error2.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Error2 : SELECCIONAR OPCIONES ASIGNAR", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Error2 : SELECCIONAR OPCIONES ASIGNAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarBienCodigo_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        ListaBienesDevolucion("COD", txtCodUsuario.Text, txtCodigoBien.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdBieneDevolucion.DataSource = ds.Tables[0];
            grdBieneDevolucion.DataBind();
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

    protected void grdBienes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "foto")
        {
            try
            {
                for (int i = 0; i < grdBienes.Rows.Count; i++)
                    grdBienes.Rows[i].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                string sCodigoBien = ((Label)grdBienes.Rows[sNumROW].FindControl("lblCodBienGRDUSBIEN")).Text;

                grdBienes.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + lblNumDocumento.Text.Substring(2,8) + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sCodigoBien;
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBIR FOTO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void rblActivosBienesControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;
        ListaBienesDevolucion("USU", txtCodUsuario.Text, "", out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdBieneDevolucion.DataSource = ds.Tables[0];
            grdBieneDevolucion.DataBind();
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
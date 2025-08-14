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
using CapaDeDatosColegios;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class Mantenimiento_UsuariosSistema : System.Web.UI.Page
{
    string sError, sPVError,Mensajes, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI; 
    const string CODIGO_OPCION = "K6_B07";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarSucursales();
            CargarUsuariosBD();
            ListarUsuarios();
            CargarInstitucionEducativa();
            txtCodUsuario.Text = "0";
            txtFecIngre.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            ListCargos();
            ListDepartamentos();

            lblCodigoOpcion.Text = "K6_B07";
            lblDescripcionOpcion.Text = "Definición de Usuarios del Sistema";
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void ListCargos()
    {
        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaCargos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    ddlCargo.DataValueField = "CODIGO_CARGO";
                    ddlCargo.DataTextField = "DESCRIPCION";

                    ddlCargo.DataSource = dt.Tables[0];
                    ddlCargo.DataBind();

                    ddlCargo_SelectedIndexChanged(null, null);

                    btnGuardar.Enabled = true;
                }
                else
                {
                    SINOMessageBox2.ShowMessage("No existen registros de Cargos. ¿Desea ir a la Definición de Cargos?");
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CARGOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CARGOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CARGOS", "" + ex , out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CARGOS");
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
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    ddlDepartamento.DataValueField = "DEP_CODIGO";
                    ddlDepartamento.DataTextField = "DEP_DESCRIPCION";

                    ddlDepartamento.DataSource = dt.Tables[0];
                    ddlDepartamento.DataBind();

                    ddlDepartamento_SelectedIndexChanged(null, null);

                    btnGuardar.Enabled = true;
                }
                else
                {
                    SINOMessageBox3.ShowMessage("No Existen Registros de Departamentos. ¿Desea ir a la Definición de Departamentos?");
                    return;
                }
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
    void CargarSucursales()
    {
        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursal.DataTextField = "descripcion";
                ddlSucursal.DataValueField = "codigo_sucursal";
                ddlSucursal.DataSource = dt.Tables[0];
                ddlSucursal.DataBind();
                ddlSucursal_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR SUCURSALES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUCURSALES ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUCURSALES ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarUsuariosBD()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarUsuariosBaseDatos(out sError,out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarioBD.DataTextField = "NOMBRE_USUARIO";
                    ddlUsuarioBD.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarioBD.DataSource = dt.Tables[0];
                    ddlUsuarioBD.DataBind();
                    ddlUsuarioBD_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR USUARIOS BASE DE DATOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR USUARIOS BASE DE DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR USUARIOS BASE DE DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR USUARIOS BASE DE DATOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR USUARIOS BASE DE DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR USUARIOS BASE DE DATOS");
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
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdUsuarios.DataSource = dt.Tables[0];
                    grdUsuarios.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR USUARIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR USUARIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListaInstituciones(out sError);
            ddlInstitucion.DataTextField = "NOMBRE";
            ddlInstitucion.DataValueField = "CODIGO_UNID_EDUCA";
            ddlInstitucion.DataSource = ds.Tables[0];
            ddlInstitucion.DataBind();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CargarInstitucionEducativa", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CargarInstitucionEducativa");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void GuardarEliminarUsuarios()
    {
        try
        {
            if ((new clsSeguridad((objGeneral)Session["servidor"])).GuardarEliminarUsuariosSistema(((objUsario)Session["usuarios"]).SCodigoUser, txtCodUsuario.Text, txtApellidos.Text,
                                                                        txtNombres.Text, txtNumCedula.Text, txtDirDomi.Text, txtTelDomi.Text, ddlCargo.SelectedItem.ToString(),
                                                                        txtFecExpira.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtEmail.Text,
                                                                        txtCodUsuarioBD.Text,ddlInstitucion.SelectedValue, txtCopCargo.Text, txtCodDep.Text, 
                                                                        txtCodSucursal.Text, lblAccion.Text,txtUsuarioDirectorioActivo.Text, out Mensajes, out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblAccion.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR");
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                        }

                        OKMessageBox1.ShowMessage(Mensajes);
                        ListarUsuarios();

                        btnEliminar.Enabled = false;
                        btnActivaUsuario.Enabled = false;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR USUARIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR USUARIOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR USUARIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR USUARIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void ActivaUsuarios()
    {
        //ActivarUsuarios
        if ((new clsSeguridad((objGeneral)Session["servidor"])).ActivarUsuarios(txtCodUsuario.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensajes, out sPVError, out sError))
        {
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ACTIVAR_USUARIO");
                    OKMessageBox1.ShowMessage(Mensajes);
                    btnActivaUsuario.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTIVAR USUARIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTIVAR USUARIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTIVAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTIVAR USUARIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTIVAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTIVAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ResetClave()
    {
        try
        {
            if ((new clsSeguridad((objGeneral)Session["servidor"])).ResetearClave(txtCodUsuario.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensajes, out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "RESETEAR_CLAVE");
                        OKMessageBox1.ShowMessage(Mensajes);
                        btnReset.Enabled = false;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RESETEAR_CLAVE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RESETEAR_CLAVE");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : 1 RESETEAR CLAVE USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : 1 RESETEAR CLAVE USUARIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : 2 RESETEAR CLAVE USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : 2 RESETEAR CLAVE USUARIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RESETEAR CLAVE USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RESETEAR CLAVE USUARIOS");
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
        if (lblActivaElimina.Text == "1")
        {
            lblAccion.Text = null;
            lblActivaElimina.Text = null;
            lblAccion.Text = "ELIMINAR";
            GuardarEliminarUsuarios();
            btnNuevo_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        lblActiva.Text = "1";
        Response.Redirect("~/ActivosFijos/MantenimientoCargos.aspx?Activa=" + lblActiva.Text);
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        lblActiva.Text = "1";
        Response.Redirect("~/ActivosFijos/MantenimientoDepartamentos.aspx?Activa=" + lblActiva.Text);
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        btnGuardar.Enabled = false;
    }

    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        btnGuardar.Enabled = false;
    }

    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucursal.Text = ddlSucursal.SelectedValue;
    }
    protected void ddlUsuarioBD_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodUsuarioBD.Text = ddlUsuarioBD.SelectedValue;
    }
    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            ddlUsuarioBD.SelectedValue = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodUsuBDGRD")).Text;
            ddlUsuarioBD_SelectedIndexChanged(null, null);
            txtCodUsuario.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodigoUsuarioGRD")).Text;
            txtApellidos.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblApellidoUsuarioGRD")).Text;
            txtNombres.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblNombreUsuarioGRD")).Text;
            txtNumCedula.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblCedulaUsuarioGRD")).Text;
            txtUsuarioDirectorioActivo.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblUsuarioDirecActivoGRD")).Text;
            try
            {
                ddlCargo.SelectedValue = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodCargoGRD")).Text;
                ddlCargo_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                ddlCargo.SelectedIndex = 0;
                OKMessageBox1.ShowMessage("Tiene que actualizar el cargo del usuario...");
            }

            try
            {
                ddlDepartamento.SelectedValue = ((Label)grdUsuarios.SelectedRow.FindControl("lblDepCodigoGRD")).Text;
                ddlDepartamento_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                ddlDepartamento.SelectedIndex = 0;
                OKMessageBox1.ShowMessage("Tiene que actualizar el departamento al que pertenece...");
            }
            txtDirDomi.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblDirUsuarioGRD")).Text;
            txtTelDomi.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblTelefUsuarioGRD")).Text;
            txtEmail.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblUsuEmailGRD")).Text;
            txtFecIngre.Text = Convert.ToDateTime(((Label)grdUsuarios.SelectedRow.FindControl("lblFechaCreacionGRD")).Text).ToString("dd/MM/yyyy");
            txtFecExpira.Text = Convert.ToDateTime(((Label)grdUsuarios.SelectedRow.FindControl("lblFechaExpiracionGRD")).Text).ToString("dd/MM/yyyy");
            ddlSucursal.SelectedValue = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodSucursalGRD")).Text;
            ddlSucursal_SelectedIndexChanged(null, null);
            if (((Label)grdUsuarios.SelectedRow.FindControl("lblTipoInstitucionGRD")).Text == "F")
            {
                ddlInstitucion.SelectedValue = "999";
            }
            else
            {
                ddlInstitucion.SelectedValue = ((Label)grdUsuarios.SelectedRow.FindControl("lblTipoInstitucionGRD")).Text.Substring(1, 1);
            }
            

            lblActivaElimina.Text = "1";
            btnActivaUsuario.Enabled = true;
            btnEliminar.Enabled = true;
            btnReset.Enabled = true;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnActivaUsuario_Click(object sender, EventArgs e)
    {
        ActivaUsuarios();
        ListarUsuarios();
    }
   
    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (txtCodUsuario.Text.Length != 0)
        {
            ResetClave();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Usuario...");
        }
    }

    protected void ddlCargo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCopCargo.Text = ddlCargo.SelectedValue;
    }
    protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodDep.Text = ddlDepartamento.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        try
        {
            ddlUsuarioBD.SelectedIndex = 0;
            ddlUsuarioBD_SelectedIndexChanged(null, null);
            txtCodUsuario.Text = "0";
            txtApellidos.Text = null;
            txtNombres.Text = null;
            txtNumCedula.Text = null;
            ddlCargo.SelectedIndex = 0;
            ddlCargo_SelectedIndexChanged(null, null);
            ddlDepartamento.SelectedIndex = 0;
            ddlDepartamento_SelectedIndexChanged(null, null);
            txtDirDomi.Text = null;
            txtTelDomi.Text = null;
            txtEmail.Text = null;
            txtFecIngre.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFecExpira.Text = null;
            ddlSucursal.SelectedValue = "1";
            ddlSucursal_SelectedIndexChanged(null, null);

            lblAccion.Text = null;
            lblActivaElimina.Text = null;

            btnActivaUsuario.Enabled = false;
            btnEliminar.Enabled = false;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LIMPIAR DATOS ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LIMPIAR DATOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (!DateTime.TryParseExact(txtFecExpira.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
        {
            txtFecExpira.Text = null;
            OKMessageBox1.ShowMessage("La Fecha de Expiración No Tiene el Formato Correcto...(dd/MM/yyyy)");
            return;
        }


        if (txtCodUsuarioBD.Text.Length != 0 && txtApellidos.Text.Length != 0
            && txtNombres.Text.Length != 0 && txtNumCedula.Text.Length != 0
            && txtDirDomi.Text.Length != 0 && txtTelDomi.Text.Length != 0 && txtEmail.Text.Length != 0
            && txtFecExpira.Text.Length != 0 && txtCodSucursal.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblAccion.Text = "GRABAR";
            GuardarEliminarUsuarios();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que llenar Todos los Campos...");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el Registro...");
    }
}
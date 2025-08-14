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
using CapaDeValidacion;

public partial class Seguridades_UsuariosSistema : System.Web.UI.Page
{
    //***Autor: Walter Acevedo

    string sError, sPVError, Mensajes, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K9_B10";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        if (!IsPostBack)
        {
            ListarUsuarios();
            ListadoRoles();
            CargarSucursales();
            ListMoneda();

            chkSelecTodos.Visible = false;
            chkSelecElimina.Visible = false;

            chkSelectTodosOTR.Visible = false;
            chkSelecTodoOTRAsigUsu.Visible = false;

            lblTotalConcep.Text = "0";
            lblTotTransaAsigUsu.Text = "0";

            lblTotOTRTransa.Text = "0";
            lblTotOTRTrasnsaAsig.Text = "0";

            lblCodigoOpcion.Text = "K10_B11";
            lblDescripcionOpcion.Text = "Asignación de Roles/Transacciones a Usuarios";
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
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD : AUDITORIA");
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


    //********************************USUARIOS ROLES***************************+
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

    void CargarSucursales()
    {
        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarDatosSucursal(out PV_Error, out sError);
            if (PV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdSucursales.DataSource = dt.Tables[0];
                    grdSucursales.DataBind();

                    ddlSucursal.DataTextField = "SUCURSAL";
                    ddlSucursal.DataValueField = "CODIGO_SUCURSAL";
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
            else
            {
                OKMessageBox1.ShowMessage(PV_Error, "MENSAJE_BD : CARGAR SUCURSALES");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarRolesUsuario()
    {
        string sPv_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ConsultarROLUsuarios(lblCodUsuario.Text, out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdRol.DataSource = dt.Tables[0];
                    grdRol.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ROLES USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ROLES USUARIO");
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
                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : CARGAR ROLES USUARIOS");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ROLES USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ROLES USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListadoRoles()
    {
        string sPv_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).Roles(out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdListadoRoles.DataSource = dt.Tables[0];
                    grdListadoRoles.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ROLES");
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
                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : CARGAR ROLES");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void GuadarROL()
    {
        string Mensaje, PV_Error, chkL, chkMa, chkMi, chkJ, chkV, chkS, chkD;
        try
        {
            if (chkLunes.Checked == true)
                chkL = "SI";
            else
                chkL = "NO";

            if (chkMartes.Checked == true)
                chkMa = "SI";
            else
                chkMa = "NO";

            if (chkMiercoles.Checked == true)
                chkMi = "SI";
            else
                chkMi = "NO";

            if (chkJueves.Checked == true)
                chkJ = "SI";
            else
                chkJ = "NO";

            if (chkViernes.Checked == true)
                chkV = "SI";
            else
                chkV = "NO";

            if (chkSabado.Checked == true)
                chkS = "SI";
            else
                chkS = "NO";

            if (chkDomingo.Checked == true)
                chkD = "SI";
            else
                chkD = "NO";


            for (int i = 0; i < grdRol.Rows.Count; i++)
            {
                if ((lblCodSucursal.Text == ((Label)grdRol.Rows[i].FindControl("lblCodSucurGRDROL")).Text) && (txtCodRol.Text == ((Label)grdRol.Rows[i].FindControl("lblCodRolGRDROL")).Text) && lblAccion.Text != "ELIMINAR")
                {
                    OKMessageBox1.ShowMessage( "Sucursal "+ lblCodSucursal.Text + " con Rol " + txtCodRol.Text + " ya asignados al usuario " + lblCodUsuario.Text);
                    return;
                }
            }

            

            if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarRolesUsuario(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, lblCodUsuario.Text,
                lblCodEmpresa.Text, lblCodAgencia.Text, lblCodSucursal.Text, lblCodSucursal_ant.Text, txtCodRol.Text, lblDesRol.Text, chkL, chkMa, chkMi, chkJ, chkV, chkS, chkD, out Mensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR" || lblAccion.Text == "MODIFICAR")
                    {
                        Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_USUARIOS_ROL");
                    }
                    else
                    {
                        Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_USUARIOS_ROL");
                    }
                    
                    OKMessageBox1.ShowMessage(Mensaje);
                    CargarRolesUsuario();
                    Limpiar();
                }
                else
                {
                    OKMessageBox1.ShowMessage(PV_Error, "MENSAJE_BD : GUARDAR ROLES DEL USUARIO");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ROLES DEL USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ROLES DEL USUARIO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ROLES DEL USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ROLES DEL USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Limpiar()
    {
        lblCodEmpresa.Text = null;
        lblCodSucursal.Text = null;
        lblCodAgencia.Text = null;
        lblDesSucursal.Text = null;
        txtCodRol.Text = null;
        lblDesRol.Text = null;
        chkLunes.Checked = false;
        chkMartes.Checked = false;
        chkMiercoles.Checked = false;
        chkJueves.Checked = false;
        chkViernes.Checked = false;
        chkSabado.Checked = false;
        chkDomingo.Checked = false;

        //****TRANSACCIONES****
        grdProductos.DataSource = null;
        grdProductos.DataBind();

        grdTransacciones.DataSource = null;
        grdTransacciones.DataBind();

        grdConcepto.DataSource = null;
        grdConcepto.DataBind();

        grdTransaAsignadas.DataSource = null;
        grdTransaAsignadas.DataBind();

        //******OTRAS TRANSACCIONES*****
        grdOtrasTransacciones.DataSource = null;
        grdOtrasTransacciones.DataBind();

        grdConceptoOtrTransac.DataSource = null;
        grdConceptoOtrTransac.DataBind();

        grdOtrasTransaAsignadasUsuario.DataSource = null;
        grdOtrasTransaAsignadasUsuario.DataBind();

        chkSelecTodos.Visible = false;
        chkSelecElimina.Visible = false;

        chkSelectTodosOTR.Visible = false;
        chkSelecTodoOTRAsigUsu.Visible = false;

        lblTotalConcep.Text = "0";
        lblTotTransaAsigUsu.Text = "0";

        lblTotOTRTransa.Text = "0";
        lblTotOTRTrasnsaAsig.Text = "0";
    }
    //*********************************************************************


    //******************************************USUARIOS TRANSACCIONES**************************

    void ListMoneda()
    {
        string sPv_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarMonedas(out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdMoneda.DataSource = dt.Tables[0];
                    grdMoneda.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MONEDA");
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
                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }



    void ListProductos()
    {
        string sPv_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarProductos(lblCodMoneda.Text, out sPv_Error, out sError);
            if (sPv_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdProductos.DataSource = dt.Tables[0];
                    grdProductos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PRODUCTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PRODUCTOS");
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
                OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE_BD : CARGAR PRODUCTOS");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void ListTransa()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarTrancciones(lblCodMoneda.Text, "1", lblCodProducto.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdTransacciones.DataSource = dt.Tables[0];
                    grdTransacciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListConceptos()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarConceptos(lblCodMoneda.Text, "1", lblCodProducto.Text, lblCodTransa.Text, lblCodUsuario.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdConcepto.DataSource = dt.Tables[0];
                    grdConcepto.DataBind();
                    grdConcepto.Visible = true;

                    lblTotalConcep.Text = dt.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    grdConcepto.Visible = false;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CONCEPTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CONCEPTOS");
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
                grdConcepto.Visible = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR CONCEPTOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR CONCEPTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CONCEPTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListTransaAsignadas()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarTransaccioneAsignadas(lblCodUsuario.Text, lblCodMoneda.Text, "1", lblCodProducto.Text, lblCodTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdTransaAsignadas.DataSource = dt.Tables[0];
                    grdTransaAsignadas.DataBind();

                    lblTotTransaAsigUsu.Text = dt.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR TRANSACCIONES ASIGNADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TRANSACCIONES ASIGNADAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR TRANSACCIONES ASIGNADAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TRANSACCIONES ASIGNADAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TRANSACCIONES ASIGNADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TRANSACCIONES ASIGNADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void GrabarUsuarioTransa(out string sMensaje, out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdConcepto.Rows.Count; i++)
            {
                if (((CheckBox)grdConcepto.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarAsigTransa(lblAcccionTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                        lblCodMoneda.Text, lblCodProducto.Text,
                                                                                                                        "1", lblCodTransa.Text, ((Label)grdConcepto.Rows[i].FindControl("lblCodConceptoGRDCON")).Text,
                                                                                                                        "1", lblCodUsuario.Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  GUARDAR USUARIO TRANSACCIONES <br>" + sPVError + "<br>" +
                                                                                                          "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                                                                                          "Código Concepto: " + ((Label)grdConcepto.Rows[i].FindControl("lblCodConceptoGRDCON")).Text;
                            return;
                        }                        
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR USUARIO TRANSACCIONES <br>" + sPVError + "<br>" +
                                                   "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                                   "Código Concepto: " + ((Label)grdConcepto.Rows[i].FindControl("lblCodConceptoGRDCON")).Text;
                        return;
                    }
                }
            }

            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : GUARDAR USUARIO TRANSACCIONES <br> " + ex;
            return;
        }
    }

    public void EliminarUsuarioTransa(out string sMensaje,out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            MensajeError = "";
            sMensaje = "";
            for (int i = 0; i < grdTransaAsignadas.Rows.Count; i++)
            {
                if (((CheckBox)grdTransaAsignadas.Rows[i].FindControl("chkSelecciona1")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarAsigTransa(lblAcccionTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                        ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodMonedaAsigGRD")).Text, 
                                                                                                                        ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodProductoAsigGRD")).Text,
                                                                                                                        "1", ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodTransaAsigGRD")).Text, 
                                                                                                                             ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodConcepAsigGRD")).Text,
                                                                                                                        "1", ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodUsuarioAsigGRD")).Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  ELIMINAR USUARIO TRANSACCIONES <br>" + sPVError + "<br>" +
                                                                              "Código Prod.: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodMonedaAsigGRD")).Text + "<br>" +
                                                                              "Código Concepto: " + ((Label)grdConcepto.Rows[i].FindControl("lblCodConceptoGRDCON")).Text;
                            return;
                        }                        
                    }
                    else
                    {
                        MensajeError = "ERROR : ELIMINAR USUARIO TRANSACCIONES <br>" + sPVError + "<br>" +
                                                   "Código Prod.: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodMonedaAsigGRD")).Text + "<br>" +
                                                   "Código Concepto: " + ((Label)grdTransaAsignadas.Rows[i].FindControl("lblCodConceptoGRDCON")).Text;
                        return;
                    }
                }
            }
            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : ELIMINAR USUARIO TRANSACCIONES <br> " + ex;
            return;
        }
    }

    void LimpiarTransa()
    {
        lblCodProducto.Text = null;
        lblCodTransa.Text = null;
        lblCodConcepto.Text = null;
        lblAcccionTransa.Text = null;
    }

    //*****************************************************************************************


    //************************************* USUARIOS OTRAS TRANSACIONES ****************************

    void ListOtrasTransacc()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrasTranacc(lblCodMoneda.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransacciones.DataSource = dt.Tables[0];
                    grdOtrasTransacciones.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR OTRAS TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR OTRAS TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR OTRAS TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR OTRAS TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListOtrConcep()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrConcepto(lblCodMoneda.Text, lblCodOtrTransa.Text,lblCodUsuario.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdConceptoOtrTransac.DataSource = dt.Tables[0];
                    grdConceptoOtrTransac.DataBind();

                    lblTotOTRTransa.Text = dt.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR CONCEPTO OTRAS TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CONCEPTO OTRAS TRANSACCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR CONCEPTO OTRAS TRANSACCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR CONCEPTO OTRAS TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CONCEPTO OTRAS TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CONCEPTO OTRAS TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListOtrAsigUsuarios()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrAsignadas(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodMoneda.Text, lblCodUsuario.Text, lblCodOtrTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransaAsignadasUsuario.DataSource = dt.Tables[0];
                    grdOtrasTransaAsignadasUsuario.DataBind();
                    grdOtrasTransaAsignadasUsuario.Visible = true;
                    lblTotOTRTrasnsaAsig.Text = dt.Tables[0].Rows.Count.ToString();
                }
                else
                {
                    grdOtrasTransaAsignadasUsuario.Visible = false;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR OTRAS TRANSACCIONES ASIGNADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR OTRAS TRANSACCIONES ASIGNADAS");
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
                grdOtrasTransaAsignadasUsuario.Visible = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES ASIGNADAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR OTRAS TRANSACCIONES ASIGNADAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR OTRAS TRANSACCIONES ASIGNADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR OTRAS TRANSACCIONES ASIGNADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarUsuarioOTRTransa(out string sMensaje, out string MensajeError)
    {
        try
        {            
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdConceptoOtrTransac.Rows.Count; i++)
            {
                if (((CheckBox)grdConceptoOtrTransac.Rows[i].FindControl("chkSeleccionaOTR")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarAsigOTRTransa(lblAccionOTRTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodMoneda.Text,
                                                                                                lblCodOtrTransa.Text,
                                                                                                ((Label)grdConceptoOtrTransac.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text, 
                                                                                                lblCodUsuario.Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  GUARDAR USUARIO OTRAS TRANSACCIONES <br>" + sPVError + "<br>" +
                                                                                                         "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                                                                                         "Código Otr. Concepto: " + ((Label)grdConceptoOtrTransac.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text;
                            return;

                        }                        
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR USUARIO OTRAS TRANSACCIONES <br>" + sError + "<br>" +
                                                   "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                                   "Código Otr. Concepto: " + ((Label)grdConceptoOtrTransac.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text;
                        return;
                    }
                }
            }
            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : GUARDAR USUARIO OTRAS TRANSACCIONES <br> " + ex;
            return;
        }
    }

    void EliminarUsuarioOTRTransa(out string sMensaje, out string MensajeError)
    {
        try
        {
            string Mensaje = "";
            sMensaje = "";
            MensajeError = "";
            for (int i = 0; i < grdOtrasTransaAsignadasUsuario.Rows.Count; i++)
            {
                if (((CheckBox)grdOtrasTransaAsignadasUsuario.Rows[i].FindControl("chkSeleccionaOTRUSU")).Checked)
                {
                    if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarAsigOTRTransa(lblAccionOTRTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                ((Label)grdOtrasTransaAsignadasUsuario.Rows[i].FindControl("lblCodMonTranGRDOTRTRANSA")).Text,
                                                                                                ((Label)grdOtrasTransaAsignadasUsuario.Rows[i].FindControl("lblCodTranGRDOTRTRANSA")).Text,
                                                                                                ((Label)grdOtrasTransaAsignadasUsuario.Rows[i].FindControl("lblCodConcepGRDOTRTRANSA")).Text,
                                                                                                ((Label)grdOtrasTransaAsignadasUsuario.Rows[i].FindControl("lblCodUsuarioGRDOTRTRANSA")).Text,
                                                                                                out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE_BD :  ELIMINAR USUARIO OTRAS TRANSACCIONES <br>" + sPVError + "<br>" +
                                                                                                         "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                                                                                         "Código Otr. Concepto: " + ((Label)grdConceptoOtrTransac.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text;
                            return;

                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : ELIMINAR USUARIO OTRAS TRANSACCIONES <br>" + sPVError + "<br>" +
                                                   "Código Prod.: " + lblCodProducto.Text + "<br>" +
                                                   "Código Otr. Concepto: " + ((Label)grdOtrasTransaAsignadasUsuario.Rows[i].FindControl("lblCodOtrTransacConceptoGRD")).Text;
                        return;
                    }
                }
            }
            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : ELIMINAR USUARIO OTRAS TRANSACCIONES <br> " + ex;
            return;
        }
    }

    void LimpiarOtrTransa()
    {
        lblCodOtrConcepto.Text = null;
        lblAccionOTRTransa.Text = null;
    }

    //*********************************************************************************************

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccion.Text = "ELIMINAR";
        GuadarROL();
        Limpiar();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, Mensaje;
        lblAcccionTransa.Text = "ELIMINAR";
        ValidaOpcionesSeleccionados(grdTransaAsignadas, "chkSelecciona1", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                EliminarUsuarioTransa(out Mensaje, out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_TRANSA_USUARIOS");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListConceptos();
                    ListTransaAsignadas();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR_TRANSA_USUARIOS", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR_TRANSA_USUARIOS");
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
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Transacción para la Eliminación...");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR 1 : ELIMINAR_TRANSA_USUARIOS", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR 1 : ELIMINAR_TRANSA_USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, Mensaje;

        lblAccionOTRTransa.Text = "ELIMINAR";
        ValidaOpcionesSeleccionados(grdOtrasTransaAsignadasUsuario, "chkSeleccionaOTRUSU", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                EliminarUsuarioOTRTransa(out Mensaje, out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_OT_TRANSA_USUARIOS");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListOtrConcep();
                    ListOtrAsigUsuarios();
                    chkSelectTodosOTR.Checked = false;
                    chkSelecTodoOTRAsigUsu.Checked = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EliminarUsuarioOTRTransa", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : EliminarUsuarioOTRTransa");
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
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Transacción para la Eliminación...");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR 1 : ELIMINAR_TRANSA_USUARIOS OT", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR 1 : ELIMINAR_TRANSA_USUARIOS OT");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodUsuario.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodigoUsuarioGRD")).Text;
            lblNomUsuario.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblNombresUsuarioGRD")).Text;

            CargarRolesUsuario();
            Limpiar();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    
    protected void grdRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRol.Rows.Count; i++)
                    grdRol.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodUsuario.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodUsuarioGRDROL")).Text;
                lblCodEmpresa.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodEmpresaGRDROL")).Text;
                lblCodAgencia.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodAgenciaGRDROL")).Text;
                lblCodSucursal.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodSucurGRDROL")).Text;
                lblDesSucursal.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblDesSucurGRDROL")).Text;
                lblDesRol.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblDesSucurGRDROL")).Text;
                txtCodRol.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodRolGRDROL")).Text;
                lblDesRol.Text = ((Label)grdRol.Rows[rowNum].FindControl("lbDescRolGRDROL")).Text;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaLunesGRDROL")).Text == "SI")
                    chkLunes.Checked = true;
                else
                    chkLunes.Checked = false;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaMartesGRDROL")).Text == "SI")
                    chkMartes.Checked = true;
                else
                    chkMartes.Checked = false;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaMiercolesGRDROL")).Text == "SI")
                    chkMiercoles.Checked = true;
                else
                    chkMiercoles.Checked = false;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaJuevesGRDROL")).Text == "SI")
                    chkJueves.Checked = true;
                else
                    chkJueves.Checked = false;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaViernesGRDROL")).Text == "SI")
                    chkViernes.Checked = true;
                else
                    chkViernes.Checked = false;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaSabadoGRDROL")).Text == "SI")
                    chkSabado.Checked = true;
                else
                    chkSabado.Checked = false;

                if (((Label)grdRol.Rows[rowNum].FindControl("lblDiaDomingoGRDROL")).Text == "SI")
                    chkDomingo.Checked = true;
                else
                    chkDomingo.Checked = false;
                Panel_sucursal_edicion.Visible = true;
                Panel_sucursal_nuevo.Visible = false;

                lblCodSucursal_ant.Text = "0";
                lblCodSucursal_ant.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodSucurGRDROL")).Text;
                ddlSucursal.SelectedValue = ((Label)grdRol.Rows[rowNum].FindControl("lblCodSucurGRDROL")).Text;
                ddlSucursal_SelectedIndexChanged(null, null);
                Panel_rol.Enabled = false;
                lblAccion.Text = "MODIFICAR";                

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ROL");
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
                for (int i = 0; i < grdRol.Rows.Count; i++)
                    grdRol.Rows[i].BackColor = System.Drawing.Color.White;

                grdRol.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodUsuario.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodUsuarioGRDROL")).Text;
                lblCodEmpresa.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodEmpresaGRDROL")).Text;
                lblCodAgencia.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodAgenciaGRDROL")).Text;
                lblCodSucursal.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodSucurGRDROL")).Text;
                txtCodRol.Text = ((Label)grdRol.Rows[rowNum].FindControl("lblCodRolGRDROL")).Text;
                lblCodSucursal_ant.Text = "0";


                SINOMessageBox1.ShowMessage("Esta seguro de ***ELIMINAR*** el Rol del Usuario?");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR ROL");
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
    protected void grdSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdSucursales.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodEmpresa.Text = ((Label)grdSucursales.SelectedRow.FindControl("lblCodEmpresaGRDSUCUR")).Text;
            lblCodSucursal.Text = ((Label)grdSucursales.SelectedRow.FindControl("lblCodSucursalGRDSUCUR")).Text;
            lblDesSucursal.Text = ((Label)grdSucursales.SelectedRow.FindControl("lblSucursalGRDSUCUR")).Text;
            lblCodAgencia.Text = ((Label)grdSucursales.SelectedRow.FindControl("lblCodAgenciaGRDSUCUR")).Text;
            Panel_sucursal_nuevo.Visible = true;
            Panel_sucursal_edicion.Visible = false;
            Panel_rol.Enabled = true;
            lblCodSucursal_ant.Text = "0";
            lblAccion.Text = "GRABAR";
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnCargarRol_Click(object sender, EventArgs e)
    {
        ModalPopupExtender5.Show();
    }
    protected void grdListadoRoles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdListadoRoles.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            txtCodRol.Text = ((Label)grdListadoRoles.SelectedRow.FindControl("lblCodLisRolGRD")).Text;
            lblDesRol.Text = ((Label)grdListadoRoles.SelectedRow.FindControl("lblDescLisRolGRD")).Text;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ROLES DEL USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ROLES DEL USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lblCodUsuario.Text.Length != 0)
        {
            try
            {
                grdMoneda.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                lblCodMoneda.Text = ((Label)grdMoneda.SelectedRow.FindControl("lblCodMonedaGRD")).Text;

                ListProductos();

                //**OTRAS TRANSACCIONES
                ListOtrasTransacc();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR MONEDA");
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
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Usuario...");
        }
    }
    protected void grdProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdProductos.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodProducto.Text = ((Label)grdProductos.SelectedRow.FindControl("lblCodProGRD")).Text;
            ListTransa();
            grdConcepto.Visible = false;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR PRODUCTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdTransacciones.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodTransa.Text = ((Label)grdTransacciones.SelectedRow.FindControl("lblCodTransaGRD")).Text;

            ListConceptos();
            ListTransaAsignadas();

            chkSelecTodos.Visible = true;
            chkSelecElimina.Visible = true;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ValidaOpcionesSeleccionados(GridView grd, string schk, out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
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

    protected void grdOtrasTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (lblCodUsuario.Text.Length != 0)
            {
                if (lblCodMoneda.Text.Length != 0)
                {
                    grdOtrasTransacciones.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                    lblCodOtrTransa.Text = ((Label)grdOtrasTransacciones.SelectedRow.FindControl("lblCodOtrTransaGRD")).Text;
                    ListOtrConcep();
                    ListOtrAsigUsuarios();

                    chkSelectTodosOTR.Visible = true;
                    chkSelecTodoOTRAsigUsu.Visible = true;
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar la ***MONEDA***");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar un ***USUARIO***...");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OTRAS TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OTRAS TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    
    public void selectOpcion(GridView grd, string schk, System.Drawing.Color c, out string Error)
    {
        try
        {
            Error = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;

                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : SELCCIONAR OPCIONES <br>" + ex;
            return;
        }
    }

    public void Seleccionar(GridView grd, string schk, CheckBox chk, System.Drawing.Color c, out string Error2)
    {
        try
        {
            Error2 = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (chk.Checked)
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = true;
                    grd.Rows[i].BackColor = c;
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
            return;
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdConcepto, "chkSelecciona", c, out Error);
        chkSelecTodos.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES CONCEPTOS");
        }
    }

    protected void chkSelecciona1_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        selectOpcion(grdTransaAsignadas, "chkSelecciona1", c, out Error);
        chkSelecElimina.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES ASIGNADAS");
        }
    }

    protected void chkSeleccionaOTR_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdConceptoOtrTransac, "chkSeleccionaOTR", c, out Error);
        chkSelectTodosOTR.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES CONCEPTOS OTR");
        }
    }

    protected void chkSeleccionaOTRUSU_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        selectOpcion(grdOtrasTransaAsignadasUsuario, "chkSeleccionaOTRUSU", c, out Error);
        chkSelecTodoOTRAsigUsu.Checked = false;
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR OPCIONES CONCEPTOS OTR. ASIG.");
        }
    }
    
    
    protected void chkSelecTodos_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdConcepto, "chkSelecciona", chkSelecTodos, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES ASIGNAR", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES ASIGNAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkSelecElimina_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        Seleccionar(grdTransaAsignadas, "chkSelecciona1", chkSelecElimina, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES ELIMINA", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ImgBtnEliminarTransa_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta Seguro de Eliminar las Transacciones Seleccionadas?","TRANSACCIONES");
    }
    protected void ImgBtnEliminaOTRTransa_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox3.ShowMessage("¿Esta Seguro de Eliminar las Transacciones Seleccionadas?","OTRAS TRANSACCIONES");
    }
    protected void ImgBtnAgregarTransaUsu_Click(object sender, ImageClickEventArgs e)
    {
        lblAcccionTransa.Text = null;
        string val, Error1, Error2, Mensaje;
        if (lblCodUsuario.Text.Length != 0)
        {
            if (lblCodMoneda.Text.Length != 0)
            {
                if (lblCodProducto.Text.Length != 0)
                {
                    if (lblCodTransa.Text.Length != 0)
                    {
                        ValidaOpcionesSeleccionados(grdConcepto, "chkSelecciona", out val, out Error1);
                        if (Error1.Length == 0)
                        {
                            if (val == "1")
                            {
                                lblAcccionTransa.Text = "GRABAR";
                                GrabarUsuarioTransa(out Mensaje, out Error2);
                                if (Error2.Length == 0)
                                {
                                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_TRANSA_USUARIOS");
                                    OKMessageBox1.ShowMessage(Mensaje);
                                    ListConceptos();
                                    ListTransaAsignadas();
                                }
                                else
                                {
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AGREGAR_TRANSA_USUARIOS", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AGREGAR_TRANSA_USUARIOS");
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
                                OKMessageBox1.ShowMessage("No se ha selccionado ningun Concepto...");
                            }
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR 1 : AGREGAR", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR 1 : AGREGAR");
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
                        OKMessageBox1.ShowMessage("Tiene que seleccionar una ***TRANSACCIÓN***");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar un ***PRODUCTO***");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar la ***MONEDA***");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un ***USUARIO***");
        }
    }
    protected void ImgBtnAgregarOtrTransaUsu_Click(object sender, ImageClickEventArgs e)
    {
        string val, Error1, Error2, Mensaje;
        lblAccionOTRTransa.Text = null;
        if (lblCodUsuario.Text.Length != 0)
        {
            if (lblCodMoneda.Text.Length != 0)
            {
                if (lblCodOtrTransa.Text.Length != 0)
                {

                    ValidaOpcionesSeleccionados(grdConceptoOtrTransac, "chkSeleccionaOTR", out val, out Error1);
                    if (Error1.Length == 0)
                    {
                        if (val == "1")
                        {
                            lblAccionOTRTransa.Text = "GRABAR";
                            GrabarUsuarioOTRTransa(out Mensaje, out Error2);
                            if (Error2.Length == 0)
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_OT_TRANSA_USUARIOS");
                                OKMessageBox1.ShowMessage(Mensaje);
                                ListOtrConcep();
                                ListOtrAsigUsuarios();
                                chkSelectTodosOTR.Checked = false;
                                chkSelecTodoOTRAsigUsu.Checked = false;
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AGREGAR_OT_TRANSA_USUARIOS", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AGREGAR_OT_TRANSA_USUARIOS");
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
                            OKMessageBox1.ShowMessage("Tiene que Seleccionar un ***CONCEPTO*** para Guardar los Datos...");
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR 1 : AGREGAR OT", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR 1 : AGREGAR OT");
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
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar una ***TRANSACCIÓN*** para Guardar los Datos...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar la ***MONEDA*** para Guardar los Datos...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un ***USUARIO*** para Guardar los Datos...");
        }
    }
    protected void ImgBtnAsignarRol_Click(object sender, ImageClickEventArgs e)
    {
        //lblAccion.Text = null;

        if (lblCodUsuario.Text.Length != 0)
        {
            if (lblCodEmpresa.Text.Length != 0 && lblCodSucursal.Text.Length != 0 && lblCodAgencia.Text.Length != 0)
            {
                if (txtCodRol.Text.Length != 0 && lblDesRol.Text.Length != 0)
                {
                    if (chkLunes.Checked == true || chkMartes.Checked == true || chkMiercoles.Checked == true || chkJueves.Checked == true || chkViernes.Checked == true || chkSabado.Checked == true || chkDomingo.Checked == true)
                    {
                        //lblAccion.Text = "GRABAR";
                        if( lblAccion.Text.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Error: No existe accion a realizar");
                            return;
                        }
                        GuadarROL();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que marcar los días laborables del Usuario...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar un **ROL** para el Usuario...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar una Sucursal...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Usuario...");
        }
    }
    protected void chkSelectTodosOTR_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdConceptoOtrTransac, "chkSeleccionaOTR", chkSelectTodosOTR, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES AGREGAR OTR", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES AGREGAR OTR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkSelecTodoOTRAsigUsu_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        Seleccionar(grdOtrasTransaAsignadasUsuario, "chkSeleccionaOTRUSU", chkSelecTodoOTRAsigUsu, c, out Error2);
        if (Error2.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR OPCIONES ELIMINAR OTR", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR OPCIONES ELIMINAR OTR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }



    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
         lblCodSucursal.Text= ddlSucursal.SelectedValue;
    }
}
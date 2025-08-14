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

public partial class Seguridades_MantenimientoRoles : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K2_B03";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            ListarRoles();
            ListarModulos();
            ListarOpcionesSistema();            
            txtHoraIni.Text = System.DateTime.Now.ToString("hh:mm");
            txtHoraFin.Text = System.DateTime.Now.ToString("hh:mm");

            chkTodasOpciones.Visible = false;
            chkSelecELiminaTodas.Visible = false;

            lblCodigoOpcion.Text = "K2_B03";
            lblDescripcionOpcion.Text = "Definición de Ingreso de Roles";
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

    void ListarRoles()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaROLES(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdListadoRoles.DataSource = dt.Tables[0];
                    grdListadoRoles.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR ROLES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR ROLES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR ROLES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    

    void ListarModulos()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaMODULOS(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlModulos.DataValueField = "CODIGO_MODULO";
                    ddlModulos.DataTextField = "DESCRIPCION";                    
                    ddlModulos.DataSource = dt.Tables[0];
                    ddlModulos.DataBind();

                    ddlModulos_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR MODULOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR MODULOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR MODULOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR MODULOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR MODULOS ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR MODULOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarOpcionesSistema()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaOpcionesSistema(txtCodRol.Text,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdOpciones.DataSource = dt.Tables[0];
                    grdOpciones.DataBind();

                    lblNumOpciones.Text = "" + dt.Tables[0].Rows.Count;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR OPCIONES SISTEMA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR OPCIONES SISTEMA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR OPCIONES SISTEMA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR OPCIONES SISTEMA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR OPCIONES SISTEMA ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR OPCIONES SISTEMA ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarOpcionesROL()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaOpcionesRol(txtCodRol.Text,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdOpcionesROL.Visible = true;
                    grdOpcionesROL.DataSource = dt.Tables[0];
                    grdOpcionesROL.DataBind();

                    lblNumOpAsigRol.Text = "" + dt.Tables[0].Rows.Count;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR OPCIONES ROL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR OPCIONES ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR OPCIONES ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR OPCIONES ROL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR OPCIONES ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR OPCIONES ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarRoles()
    {
        try
        {
            string Mensaje;
            if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarMantRoles(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,txtCodRol.Text,
                                                                                    txtDesRol.Text,txtAbreviaturaRol.Text,ddlOpciones.SelectedValue,
                                                                                    txtFechaIni.Text,txtFechaFin.Text,txtCodMod.Text,txtHoraIni.Text,
                                                                                    txtHoraFin.Text, out Mensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR")
                    {
                        Auditoria(lblCodOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_ROL");
                    }
                    else
                    {
                        Auditoria(lblCodOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_ROL");
                    }

                    OKMessageBox1.ShowMessage(Mensaje);
                    txtCodRol.Enabled = false;
                    ListarRoles();
                    ListarOpcionesROL();
                    ListarOpcionesSistema();

                    SeleccionarROL();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ROLES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ROLES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ROLES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void GuardarOpcionesRol(out string MensajeError)
    {
        MensajeError = "";
        try
        {
            string Mensaje;
            objGeneral objGen = (objGeneral)Session["servidor"];
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                if (((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if ((new clsSeguridad(objGen)).GrabarRolOpciones(lblAccionGrabarOp.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, txtCodRol.Text,
                                                                     ((Label)grdOpciones.Rows[i].FindControl("lblCodOpGRDOP")).Text, "S", out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : GUARDAR ROL OPCIONES <br>" + sPVError + "<br>" +
                                                  "Código Rol: " + txtCodRol.Text + "<br>" +
                                                  "Código Opción: " + ((Label)grdOpciones.Rows[i].FindControl("lblCodOpGRDOP")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR ROL OPCIONES <br>" + sError + "<br>" +
                                                  "Código Rol: " + txtCodRol.Text + "<br>" +
                                                  "Código Opción: " + ((Label)grdOpciones.Rows[i].FindControl("lblCodOpGRDOP")).Text;
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MensajeError = "Exception : GUARDAR ROL OPCIONES" + ex;
            return;
        }
    }

    public void EliminarRolesOpciones(out string MensajeError)
    {
        try
        {
            MensajeError = "";
            string Mensaje;
            
            objGeneral objGen = (objGeneral)Session["servidor"];

            for (int i = 0; i < grdOpcionesROL.Rows.Count; i++)
            {
                if (((CheckBox)grdOpcionesROL.Rows[i].FindControl("chkSeleccionaEli")).Checked)
                {
                    if ((new clsSeguridad(objGen)).GrabarRolOpciones(lblAccionGrabarOp.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                     ((Label)grdOpcionesROL.Rows[i].FindControl("lblCodRolGRDOPROL")).Text,
                                                                     ((Label)grdOpcionesROL.Rows[i].FindControl("lblCodOpGRDOPROL")).Text, "S", 
                                                                     out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : ELIMINAR ROL OPCIONES <br>" + sPVError + "<br>" +
                                                  "Código Rol: " + ((Label)grdOpcionesROL.Rows[i].FindControl("lblCodRolGRDOPROL")).Text + "<br>" +
                                                  "Código Opción: " + ((Label)grdOpcionesROL.Rows[i].FindControl("lblCodOpGRDOPROL")).Text;
                            return;
                        }                        
                    }
                    else
                    {
                        MensajeError = "ERROR : ELIMINAR ROL OPCIONES <br>" + sError + "<br>" +
                                                  "Código Rol: " + ((Label)grdOpcionesROL.Rows[i].FindControl("lblCodRolGRDOPROL")).Text + "<br>" +
                                                  "Código Opción: " + ((Label)grdOpcionesROL.Rows[i].FindControl("lblCodOpGRDOPROL")).Text;
                        return;                        
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MensajeError = "Exception : ELIMINAR ROLES <br>" + ex;
            return;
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

    public void ValidaOpcionesSelecElimina(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdOpcionesROL.Rows.Count; i++)
            {
                if (((CheckBox)grdOpcionesROL.Rows[i].FindControl("chkSeleccionaEli")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OPCIONES ELIMINA<br>" + ex;
            return;
        }
    }

    void SeleccionarROL()
    {
        for (int i = 0; i < grdListadoRoles.Rows.Count; i++)
        {
            if (((Label)grdListadoRoles.Rows[i].FindControl("lblCodROLGRD")).Text == txtCodRol.Text)
            {
                grdListadoRoles.Rows[i].BackColor = System.Drawing.Color.Yellow;
                return;
            }
        }
    }

    void Nuevo()
    {
        txtCodRol.Enabled = true;
        txtCodRol.Text = null;
        txtDesRol.Text = null;
        txtAbreviaturaRol.Text = null;
        ddlOpciones.SelectedValue = "0";
        txtFechaIni.Text = null;
        txtFechaFin.Text = null;
        ddlModulos.SelectedValue = "1";
        ddlModulos_SelectedIndexChanged(null, null);
        txtHoraIni.Text = null;
        txtHoraFin.Text = null;
        lblAccion.Text = null;
        txtHoraIni.Text = System.DateTime.Now.ToString("hh:mm");
        txtHoraFin.Text = System.DateTime.Now.ToString("hh:mm");
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        txtFechaIni.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFin.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        GrabarRoles();
        grdOpcionesROL.Visible = false;
        Nuevo();
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2;
        ValidaOpcionesSelecElimina(out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                lblAccion.Text = null;
                lblAccionGrabarOp.Text = "ELIMINAR";
                EliminarRolesOpciones(out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_OPCIONES_SELECCIONADAS");
                    OKMessageBox1.ShowMessage("Las Opciones seleccionadas se Eliminaron Exitosamente...");
                    ListarOpcionesROL();
                    ListarOpcionesSistema();
                    lblCodOpcion.Text = null;
                    lblCodRol.Text = null;
                    chkSelecELiminaTodas.Checked = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR");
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
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Opción para la Eliminación...");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA OPCIONES", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA OPCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        Nuevo();
    }

    protected void ddlModulos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMod.Text = ddlModulos.SelectedValue;
    }
    protected void grdListadoRoles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListadoRoles.Rows.Count; i++)
                    grdListadoRoles.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListadoRoles.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodRol.Enabled = false;

                txtCodRol.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblCodROLGRD")).Text;
                txtDesRol.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblDesROLGRD")).Text;
                txtAbreviaturaRol.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblAbreROLGRD")).Text;
                ddlOpciones.SelectedValue = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblOpcionesROLGRD")).Text;
                txtFechaIni.Text = Convert.ToDateTime(((Label)grdListadoRoles.Rows[rowNum].FindControl("lblFechaIniROLGRD")).Text).ToString("dd/MM/yyyy");
                txtFechaFin.Text = Convert.ToDateTime(((Label)grdListadoRoles.Rows[rowNum].FindControl("lblFechaFinROLGRD")).Text).ToString("dd/MM/yyyy");
                ddlModulos.SelectedValue = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblCodModROLGRD")).Text;
                ddlModulos_SelectedIndexChanged(null, null);
                txtHoraIni.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblHoraIniROLGRD")).Text;
                txtHoraFin.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblHoraFinalROLGRD")).Text;

                ListarOpcionesROL();
                ListarOpcionesSistema();
               
                ddlOpciones_SelectedIndexChanged(null, null);

                chkTodasOpciones.Visible = true;
                chkSelecELiminaTodas.Visible = true;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ROLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ROLES");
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
                Nuevo();

                for (int i = 0; i < grdListadoRoles.Rows.Count; i++)
                    grdListadoRoles.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListadoRoles.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodRol.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblCodROLGRD")).Text;
                txtDesRol.Text = ((Label)grdListadoRoles.Rows[rowNum].FindControl("lblDesROLGRD")).Text;

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el ROL? <br> Recuerde que si Elimina el ROL se Eliminaran <br> Todas la Opciones Asignadas al ROl <br> <br>" +
                    "<table border="+"1px"+">" +
                    "<tr>" +
                        "<td>" +
                            "Codigo Rol" +
                        "</td>" +                            
                        "<td>" +
                            "Descripción" +
                        "</td>" +
                    "</tr>" +

                    "<tr>" +
                        "<td>" +
                            txtCodRol.Text +
                        "</td>" +
                        "<td>" +
                            txtDesRol.Text +
                        "</td>" +
                    "</tr>" +
                    "</table>");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS");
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
    
    protected void ddlOpciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlOpciones.SelectedValue == "S")
        {
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                ((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked = true;
                grdOpciones.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }

            chkTodasOpciones.Checked = true;
        }
        else
        {
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                ((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked = false;
                grdOpciones.Rows[i].BackColor = System.Drawing.Color.White;
            }
            chkTodasOpciones.Checked = false;
        }
    }
    protected void chkTodasOpciones_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTodasOpciones.Checked == true)
        {
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                ((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked = true;
                grdOpciones.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }

            ddlOpciones.SelectedValue = "S";
        }
        else
        {
            for (int i = 0; i < grdOpciones.Rows.Count; i++)
            {
                ((CheckBox)grdOpciones.Rows[i].FindControl("chkSelecciona")).Checked = false;
                grdOpciones.Rows[i].BackColor = System.Drawing.Color.White;
            }

            ddlOpciones.SelectedValue = "N";
        }
    }
    protected void chkSelecELiminaTodas_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkSelecELiminaTodas.Checked == true)
            {
                for (int i = 0; i < grdOpcionesROL.Rows.Count; i++)
                {
                    ((CheckBox)grdOpcionesROL.Rows[i].FindControl("chkSeleccionaEli")).Checked = true;
                    grdOpcionesROL.Rows[i].BackColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                for (int i = 0; i < grdOpcionesROL.Rows.Count; i++)
                {
                    ((CheckBox)grdOpcionesROL.Rows[i].FindControl("chkSeleccionaEli")).Checked = false;
                    grdOpcionesROL.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODAS LAS OPCIONES PARA AGREGAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODAS LAS OPCIONES PARA AGREGAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaEli_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdOpcionesROL.Rows.Count; i++)
            {
                if (((CheckBox)grdOpcionesROL.Rows[i].FindControl("chkSeleccionaEli")).Checked)
                {
                    grdOpcionesROL.Rows[i].BackColor = System.Drawing.Color.Red;

                }
                else
                {
                    grdOpcionesROL.Rows[i].BackColor = System.Drawing.Color.White;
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
        ListarRoles();
        ListarOpcionesSistema();
        ListarOpcionesROL();
        grdOpcionesROL.Visible = false;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        DateTime date;
        lblAccion.Text = null;
        if (txtCodRol.Text.Length != 0 && txtDesRol.Text.Length != 0)
        {
            if (txtAbreviaturaRol.Text.Length != 0)
            {
                if (ddlOpciones.SelectedValue != "0")
                {
                    if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0)
                    {
                        if (DateTime.TryParseExact(txtFechaIni.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFin.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                            System.Globalization.DateTimeStyles.None, out date))
                        {
                            if (Convert.ToDateTime(txtFechaIni.Text) <= Convert.ToDateTime(txtFechaFin.Text))
                            {
                                if (txtCodMod.Text.Length != 0)
                                {
                                    if (txtHoraIni.Text.Length != 0 && txtHoraFin.Text.Length != 0)
                                    {
                                        lblAccion.Text = "GRABAR";
                                        GrabarRoles();
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage("Tiene que Ingrersar la Hora Inicial y la Hora Final...");
                                    }
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Código del Modulo...");
                                }
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("La Fecha Inicial es Mayor a la Fecha Final...");
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar una de las Opciones del Rol...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Abreviatura del ROL...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Código del Rol y la Descripción...");
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string val, Error1, Error2;
        lblAccionGrabarOp.Text = null;
        if (txtCodRol.Text.Length != 0)
        {
            ValidaOpcionesSeleccionados(out val, out Error1);
            if (Error1.Length == 0)
            {
                if (val == "1")
                {
                    lblAccionGrabarOp.Text = "GRABAR";
                    GuardarOpcionesRol(out Error2);
                    if (Error2.Length == 0)
                    {
                        Auditoria(lblCodOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_OPCIONES");
                        OKMessageBox1.ShowMessage("Los Datos Se Guardaron Exitosamente...");
                        ListarOpcionesROL();
                        ListarOpcionesSistema();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(Error2);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se ha Seleccionado Ninguna Opción...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(Error1);
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Rol...");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta Seguro de Eliminar las Opciones Seleccionadas?");
    }
}
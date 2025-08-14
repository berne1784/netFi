using System;
using System.Web.UI;
using CapaDeDatosNomina;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosColegios;
using CapaDeValidacion;

public partial class Educativo_alumnos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "I_ALUMNOS1";
    protected void Page_Load(object sender, EventArgs e)
    {
        //TabContainer1.ActiveTabIndex = 0;
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            //Cargar Combos
            CargarEstadoCivil();
            CargarCodId();
            CargarInstitucionEducativa();
            ListaBecasAlumnos();
        }
    }

    void CargarEstadoCivil()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargarP_ESTADO_CIVIL(out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    ddlEstadoCivil.DataTextField = "DESCRIPCION";
                    ddlEstadoCivil.DataValueField = "CODIGO";
                    ddlEstadoCivil.DataSource = dt.Tables[0];
                    ddlEstadoCivil.DataBind();
                    ddlEstadoCivil_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existen registros del Estado Civil...");
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA ESTADO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA ESTADO CIVIL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA ESTADO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA ESTADO CIVIL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    void ListaBecasAlumnos()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsColegios(objGen)).ListaBecas(out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    ddlBecas.DataTextField = "DESCRIPCION";
                    ddlBecas.DataValueField = "CODIGO_BECA";
                    ddlBecas.DataSource = dt.Tables[0];
                    ddlBecas.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existen registros de Becas");
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA BECAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA BECAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex + " Exception: LISTA BECAS");
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlInstitucion.DataTextField = "NOMBRE";
                    ddlInstitucion.DataValueField = "CODIGO_UNID_EDUCA";
                    ddlInstitucion.DataSource = ds.Tables[0];
                    ddlInstitucion.DataBind();
                    ddlInstitucion_SelectedIndexChanged(null, null);

                    ddlCodInstBuscar.DataTextField = "NOMBRE";
                    ddlCodInstBuscar.DataValueField = "CODIGO_UNID_EDUCA";
                    ddlCodInstBuscar.DataSource = ds.Tables[0];
                    ddlCodInstBuscar.DataBind();
                    ddlCodInstBuscar_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existen registros de instituciones educativas...");
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA DE INSTITUCIONES EDUCATIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA DE INSTITUCIONES EDUCATIVAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Excedption : LISTA DE INSTITUCIONES EDUCATIVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DE INSTITUCIONES EDUCATIVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    void CargarCodId()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargaP_TIPOS_IDENTIFICA(out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    ddlTipoId.DataTextField = "descripcion";
                    ddlTipoId.DataValueField = "codigo";
                    ddlTipoId.DataSource = dt.Tables[0];
                    ddlTipoId.DataBind();
                    ddlTipoId_SelectedIndexChanged(null, null);

                    ddlCodIdPadre.DataTextField = "descripcion";
                    ddlCodIdPadre.DataValueField = "codigo";
                    ddlCodIdPadre.DataSource = dt.Tables[0];
                    ddlCodIdPadre.DataBind();
                    ddlCodIdPadre_SelectedIndexChanged(null, null);

                    ddlCodIdMadre.DataTextField = "descripcion";
                    ddlCodIdMadre.DataValueField = "codigo";
                    ddlCodIdMadre.DataSource = dt.Tables[0];
                    ddlCodIdMadre.DataBind();
                    ddlCodIdMadre_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existen registros de tipos de Identificación...");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA TIPO DE IDENTIFICACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA TIPO DE IDENTIFICACIÓN");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA TIPO DE IDENTIFICACIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA TIPO DE IDENTIFICACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    void GrabarEliminarAlumno(string accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string fecnac;

        if (txtFechaNacimiento.Text.Length == 0)
        {
            fecnac = DateTime.Now.ToString("dd/MM/yyyy");
        }
        else
        {
            fecnac = txtFechaNacimiento.Text;
        }

        try
        {
            bool r = (new clsColegios(objGen)).Mant_Alumnos(accion, objUse.SCodigoUser, ddlInstitucion.SelectedValue,
                txtCodAlumno.Text, ddlTipoId.SelectedValue, txtCedula.Text, txtApe1.Text, txtApe2.Text, txtNombres.Text,
                ddlEstadoCivil.SelectedValue, rdMasculino.Checked ? "M" : "F", txtCodLug.Text, txtNacionalidad.Text, fecnac, txtTipoSangre.Text,
                chkHabEsp.Checked ? "S" : "N", txtObservaciones.Text, txtCodDireccion.Text, txtCallePrincipal.Text, txtCalleSecundaria.Text,
                txtNumCasa.Text, txtSector.Text, txtBarrio.Text, txtReferencia.Text, txtTelefono.Text, txtCel1.Text, txtCel2.Text, txtEmail.Text,
                txtLatitud.Text, txtLongitud.Text, ddlCodIdPadre.SelectedValue, txtNumIdPadre.Text, txtApe1Padre.Text, txtApe2Padre.Text,
                txtNombresPadre.Text, ddlCodIdMadre.SelectedValue, txtNumIdMadre.Text, txtApe1Madre.Text, txtApe2Madre.Text, txtNombresMadre.Text,
                txtIdFactura.Text, txtNombreFactura.Text, txtDireccion.Text, txtTelefonoFactura.Text, ddlBecas.SelectedValue, out sPVError, out sError);

            if (r && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    if (accion == "ELIMINAR")
                    {
                        OKMessageBox1.ShowMessage("Datos Eliminados Exitosamente!");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Datos Grabados Exitosamente!");
                    }

                    btnGuardar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR ALUMNOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR ALUMNOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR ALUMNOS");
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
            OKMessageBox1.ShowMessage(ex + "", "Exception : GUARDAR ELIMINAR ALUMNOS");

        }
    }

    protected void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarAlumno("GRABAR");
    }
    protected void omb_NO1ButtonPressed(object sender, EventArgs e)
    {

    }

    protected void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarAlumno("ELIMINAR");
    }
    protected void omb_NO2ButtonPressed(object sender, EventArgs e)
    {

    }

    protected void ddlEstadoCivil_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlTipoId_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlCodIdPadre_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlCodIdMadre_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void txtCodAlumno_TextChanged(object sender, EventArgs e)
    {

    }

    protected void txtCedula_TextChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string spverr, sMensaje;

        try
        {
            bool b = (new clsColegios(objGen)).ValidaIDEmpleados(ddlTipoId.SelectedValue, txtCedula.Text, objUse.SCodigoEmp, out sMensaje, out spverr, out sError);
            if (b && spverr.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtCedula.ForeColor = System.Drawing.Color.Black;
                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                txtCedula.ForeColor = System.Drawing.Color.Red;
               // OKMessageBox1.ShowMessage("Error: " + spverr + "." + sError, "Atención");
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA ID EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA ID EMPLEADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA ID EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA ID EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumIdPadre_TextChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string spverr, sMensaje;

        try
        {
            bool b = (new clsColegios(objGen)).ValidaIDEmpleados(ddlCodIdPadre.SelectedValue, txtNumIdPadre.Text, objUse.SCodigoEmp, out sMensaje, out spverr, out sError);
            if (b && spverr.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtNumIdPadre.ForeColor = System.Drawing.Color.Black;
                txtApe1Padre.Focus();
                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                txtNumIdPadre.ForeColor = System.Drawing.Color.Red;
               // OKMessageBox1.ShowMessage("Error: " + spverr + "." + sError, "Atención");
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA ID EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA ID EMPLEADOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA ID EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA ID EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumIdMadre_TextChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string spverr, sMensaje;

        try
        {
            bool b = (new clsColegios(objGen)).ValidaIDEmpleados(ddlCodIdMadre.SelectedValue, txtNumIdMadre.Text, objUse.SCodigoEmp, out sMensaje, out spverr, out sError);
            if (b && spverr.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtNumIdMadre.ForeColor = System.Drawing.Color.Black;
                txtApe1Madre.Focus();
                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                txtNumIdMadre.ForeColor = System.Drawing.Color.Red;
                //OKMessageBox1.ShowMessage("Error: " + spverr + "." + sError, "Atención");
                btnGuardar.Enabled = false;
                btnEliminar.Enabled = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA ID EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA ID EMPLEADOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA ID EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA ID EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlCodInstBuscar_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void txtCodAlBuscar_TextChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).CargarDatosAlumnos(ddlCodInstBuscar.SelectedValue, txtCodAlBuscar.Text, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        ddlInstitucion.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_UNID_EDUCA"].ToString();
                        txtCodAlumno.Text = ds.Tables[0].Rows[0]["CODIGO_ALUMNO"].ToString();
                        ddlTipoId.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
                        txtCedula.Text = ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
                        txtApe1.Text = ds.Tables[0].Rows[0]["APELLIDO_PATERNO"].ToString();
                        txtApe2.Text = ds.Tables[0].Rows[0]["APELLIDO_MATERNO"].ToString();
                        txtNombres.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
                        ddlEstadoCivil.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString();
                        ddlBecas.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_BECA"].ToString();

                        if (ds.Tables[0].Rows[0]["GENERO"].ToString() == "M")
                        {
                            rdMasculino.Checked = true;
                            rdFemenino.Checked = false;
                        }
                        else
                        {
                            rdMasculino.Checked = false;
                            rdFemenino.Checked = true;
                        }
                        txtCodLug.Text = ds.Tables[0].Rows[0]["LUGNACI"].ToString();
                        txtNacionalidad.Text = ds.Tables[0].Rows[0]["NACIONALIDAD"].ToString();
                        txtFechaNacimiento.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECNACI"].ToString()).ToString("dd/MM/yyyy");
                        txtCodDireccion.Text = ds.Tables[0].Rows[0]["LUGAR_DIR"].ToString();
                        txtLatitud.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                        txtLongitud.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                        txtCallePrincipal.Text = ds.Tables[0].Rows[0]["CALLE_PRIN"].ToString();
                        txtCalleSecundaria.Text = ds.Tables[0].Rows[0]["CALLE_SECU"].ToString();
                        txtNumCasa.Text = ds.Tables[0].Rows[0]["NUMEROCASA"].ToString();
                        txtSector.Text = ds.Tables[0].Rows[0]["SECTOR"].ToString();
                        txtBarrio.Text = ds.Tables[0].Rows[0]["BARRIO"].ToString();
                        txtReferencia.Text = ds.Tables[0].Rows[0]["REFERENCIA"].ToString();
                        txtCel1.Text = ds.Tables[0].Rows[0]["TELEFONO_CEL1"].ToString();
                        txtCel2.Text = ds.Tables[0].Rows[0]["TELEFONO_CEL2"].ToString();
                        txtTelefono.Text = ds.Tables[0].Rows[0]["TELEFONO_CONV"].ToString();
                        txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                        txtTipoSangre.Text = ds.Tables[0].Rows[0]["TIPO_SANGRE"].ToString();
                        if (ds.Tables[0].Rows[0]["HABILIDADES_ESPECIALES"].ToString().Equals("S"))
                        {
                            chkHabEsp.Checked = true;
                        }
                        else
                        {
                            chkHabEsp.Checked = false;
                        }
                        txtObservaciones.Text = ds.Tables[0].Rows[0]["MCLI_OBSERVAC"].ToString();


                        ddlCodIdPadre.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_IDENTIF_PADRE"].ToString();
                        ddlCodIdMadre.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_IDENTIF_MADRE"].ToString();

                        txtNumIdPadre.Text = ds.Tables[0].Rows[0]["NUMERO_IDENTIF_PADRE"].ToString();
                        txtNumIdMadre.Text = ds.Tables[0].Rows[0]["NUMERO_IDENTIF_MADRE"].ToString();

                        txtApe1Padre.Text = ds.Tables[0].Rows[0]["APELLIDO_PATERNO_PADRE"].ToString();
                        txtApe1Madre.Text = ds.Tables[0].Rows[0]["APELLIDO_PATERNO_MADRE"].ToString();

                        txtApe2Padre.Text = ds.Tables[0].Rows[0]["APELLIDO_MATERNO_PADRE"].ToString();
                        txtApe2Madre.Text = ds.Tables[0].Rows[0]["APELLIDO_MATERNO_MADRE"].ToString();

                        txtNombresPadre.Text = ds.Tables[0].Rows[0]["NOMBRES_PADRE"].ToString();
                        txtNombresMadre.Text = ds.Tables[0].Rows[0]["NOMBRES_MADRE"].ToString();

                        txtIdFactura.Text = ds.Tables[0].Rows[0]["NUM_ID_DAT_FACTURA"].ToString();
                        txtNombreFactura.Text = ds.Tables[0].Rows[0]["NOMBRE_DAT_FACTURA"].ToString();
                        txtDireccion.Text = ds.Tables[0].Rows[0]["DIRECCION_DAT_FACTURA"].ToString();
                        txtTelefonoFactura.Text = ds.Tables[0].Rows[0]["TELEFONO_DAT_FACTURA"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No existe ningun alumno con el codigo " + txtCodAlBuscar.Text + " y el codigo de institucion " + ddlCodInstBuscar.SelectedItem);
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS ALUMNOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS ALUMNOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ALUMNOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ALUMNOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ALUMNOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoAlumnoPopUp.aspx?CodigoInstitucion=" + ddlCodInstBuscar.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("alumnos.aspx", false);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea grabar esta informacion?");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea eliminar esta informacion?");
    }

    protected void btnBuscaLugar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('NAC')";
        ModalPopupExtender1.Show();
    }

    protected void btnLugarDir_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL1&nombre=hidNomL1");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('DIR')";
        ModalPopupExtender1.Show();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosInversiones;
using CapaDeValidacion;

public partial class Inversion_Mantenimiento_Inversiones : System.Web.UI.Page
{
    string sError, sPVError, Mensajes, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "INV_MANTENI_INVERSION";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            cargar_inicio();
        }

    }

    void cargar_inicio()
    {
        try
        {
            //CARGA DE DDL EN LA PAG
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dttipoid = (new clsInversiones(objGen)).generalistadotipoid(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlTipoIdent.DataSource = dttipoid.Tables[0];
                ddlTipoIdent.DataTextField = "ID_DESCRIPCION";
                ddlTipoIdent.DataValueField = "ID_CODIGO";
                ddlTipoIdent.DataBind();
                ddlTipoIdent_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPO ID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO ID");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtnacionalidad = (new clsInversiones(objGen)).generalistanacionalidad(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlnacionlidad.DataSource = dtnacionalidad.Tables[0];
                ddlnacionlidad.DataTextField = "NAC_DESCRIPCION";
                ddlnacionlidad.DataValueField = "NAC_CODIGO";
                ddlnacionlidad.DataBind();
                ddlnacionlidad_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NACIONALIDAD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NACIONALIDAD");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtcalificariesgo = (new clsInversiones(objGen)).generalistacalificariesgo(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlcalificariesgo.DataSource = dtcalificariesgo.Tables[0];
                ddlcalificariesgo.DataTextField = "CR_DESCRIPCION";
                ddlcalificariesgo.DataValueField = "CR_CODIGO";
                ddlcalificariesgo.DataBind();
                ddlcalificariesgo_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALIFICACION RIESGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALIFICACION RIESGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtcalificaemisor = (new clsInversiones(objGen)).generalistacalificaemisor(out sError);
            if (sError.Trim().Length == 0)
            {
                ddlcalificaemisor.DataSource = dtcalificaemisor.Tables[0];
                ddlcalificaemisor.DataTextField = "cle_descripcion";
                ddlcalificaemisor.DataValueField = "cle_codigo";
                ddlcalificaemisor.DataBind();
                ddlcalificaemisor_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALIFICACION EMISOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALIFICACION EMISOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dttipemisor = (new clsInversiones(objGen)).generalistatipoemisor(out sError);
            if (sError.Trim().Length == 0)
            {
                ddltipoemisor.DataSource = dttipemisor.Tables[0];
                ddltipoemisor.DataTextField = "CL_DESCRIPCION";
                ddltipoemisor.DataValueField = "CL_CODIGO";
                ddltipoemisor.DataBind();
                ddltipoemisor_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPO EMISOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO EMISOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ddltipo_SelectedIndexChanged(null, null);

            //CARGA DE GRID
            DataSet dsinv = (new clsInversiones(objGen)).obtieneInversiones(out sError);
            if (sError.Trim().Length == 0)
            {
                grdUsuariosBD.DataSource = dsinv.Tables[0];
                grdUsuariosBD.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA INSTITUCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGA CARGA INICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGA INICIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        //Limpiar Objetos
        txtcodinstitucion.Text = "";
        txtRuc.Text = "";
        txtnombre.Text = "";
        txtrepresentante.Text = "";
        txtcedula.Text = "";
        txtcontacto.Text = "";
        txtciudad.Text = "";
        txtdireccion.Text = "";
        txttelefono.Text = "";
        txtidcalificaccion.Text = "";
        txtdetcalificacion.Text = "";
        //Checkbox
        chorigen.Checked = false;
        chinvertir.Checked = false;
        chdestino.Checked = false;
        lblAccion.Text = "n";
        btnEliminar.Enabled = false;
        elmensaje.Text = "";
        //Botones
        btnGuardar.Enabled = true;
    }

    //Eliminar
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            if (lblAccion.Text == "e")
            {
                string sPVError = "";
                string Accion = "ELIMINAR";
                string codInst = txtcodinstitucion.Text;//Cod Inst
                string tipoInst = txtCodTipo.Text;//Inst Tipo
                string ruc = txtRuc.Text;//Ruc
                string nombre = txtnombre.Text;//Nombre Inst
                string represent = txtrepresentante.Text;//Representante
                string cedula = txtcedula.Text;//Cedula
                string contacto = txtcontacto.Text;//Contacto
                string tipoId = txttipoid.Text;//Tipo Id
                string nacion = txtidnacionalidad.Text;//Nacionalidad
                string ciudad = txtciudad.Text;//Ciudad
                string direccion = txtdireccion.Text;//Direccion
                string telef = txttelefono.Text;//Telefono
                string tipoEmi = txtidtipemisor.Text;//Tipo Emisor
                string idcalif = txtidcalificaccion.Text;// Id Calificacion
                string caliRiesg = txtidcaliriesgo.Text;//CAlificacion Riesgo
                string caliEmisor = txtidcaliemisor.Text;//CAlificacion Emisior
                string invertir = "0";//Invertir
                if (chinvertir.Checked == true)
                {
                    invertir = "1";
                }
                string origen = "0";//Origen
                if (chorigen.Checked == true)
                {
                    origen = "1";
                }
                string destino = "0";//Destino
                if (chdestino.Checked == true)
                {
                    destino = "1";
                }
                string sMensaje = "";
                string codInstuc = "";
                objGeneral objGen = (objGeneral)Session["servidor"];

                bool r = (new clsInversiones(objGen)).GuardarMantenimientoInversion(Accion, ((objUsario)Session["usuarios"]).SCodigoUser, codInst, tipoInst, ruc, direccion, ciudad, telef, contacto, represent, cedula, ((objUsario)Session["usuarios"]).SCodigoEmp, nombre, tipoId, nacion,
                                                                                 tipoEmi, idcalif, DateTime.Today.ToString("dd/MM/yyyy"), caliRiesg, invertir, origen, destino, "", "", caliEmisor, out sMensaje, out sPVError, out sError, out codInstuc);
                if (r)
                {
                    if (sError.Trim().Length == 0)
                    {
                        if (sPVError.Trim().Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Registro Elimimnado");
                            elmensaje.ForeColor = System.Drawing.Color.Green;
                            elmensaje.Text = "Registro Eliminado";
                            //Recargamos la grilla, bloqueamos botones q no sirven activamos edicion
                            cargar_inicio();
                        }
                        else
                        {
                            /*OKMessageBox1.ShowMessage("Error en la Eliminacion del Registro: " + sPVError);
                            elmensaje.Text = "Error en la Eliminacion del Registro: " + sPVError;*/

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                        /*OKMessageBox1.ShowMessage("Error en la Eliminacion: " + sError);
                        elmensaje.Text = "Error en la Eliminacion: " + sError;*/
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
                else
                {
                    /*OKMessageBox1.ShowMessage("Error al Eliminar : " + sPVError + sError);
                    elmensaje.Text = "Error al Eliminar: " + sPVError + sError;*/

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
        }
        catch (Exception ex)
        {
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

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //Nada
    }

    //Guardar - Editar
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            //if (txtRuc.Text.Trim().Length != 0 && txtnombre.Text.Trim().Length != 0 && txtrepresentante.Text.Trim().Length != 0 && txtcedula.Text.Trim().Length != 0)
            //{
            //Variables
            //string codInst = txtcodinstitucion.Text;//Cod Inst
            string codInst = "0";//Cod Inst
            string tipoInst = txtCodTipo.Text;//Inst Tipo
            string ruc = txtRuc.Text;//Ruc
            string nombre = txtnombre.Text;//Nombre Inst
            string represent = txtrepresentante.Text;//Representante
            string cedula = txtcedula.Text;//Cedula
            string contacto = txtcontacto.Text;//Contacto
            string tipoId = txttipoid.Text;//Tipo Id
            string nacion = txtidnacionalidad.Text;//Nacionalidad
            string ciudad = txtciudad.Text;//Ciudad
            string direccion = txtdireccion.Text;//Direccion
            string telef = txttelefono.Text;//Telefono
            string tipoEmi = txtidtipemisor.Text;//Tipo Emisor
            string idcalif = txtidcalificaccion.Text;// Id Calificacion
            string caliRiesg = txtidcaliriesgo.Text;//CAlificacion Riesgo
            string caliEmisor = txtidcaliemisor.Text;//CAlificacion Emisior
            string invertir = "0";//Invertir
            if (chinvertir.Checked == true)
            {
                invertir = "1";
            }
            string origen = "0";//Origen
            if (chorigen.Checked == true)
            {
                origen = "1";
            }
            string destino = "0";//Destino
            if (chdestino.Checked == true)
            {
                destino = "1";
            }
            string sMensaje = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            //Grabar o Editar
            if (lblAccion.Text == "n")
            {
                string Accion = "GRABAR";
                string CodInstitu = "";

                bool r = (new clsInversiones(objGen)).GuardarMantenimientoInversion(Accion, ((objUsario)Session["usuarios"]).SCodigoUser,codInst, tipoInst, ruc, direccion, ciudad, telef, contacto, represent, cedula, ((objUsario)Session["usuarios"]).SCodigoEmp, nombre, tipoId, nacion,
                                                                                     tipoEmi, idcalif, DateTime.Today.ToString("dd/MM/yyyy"), caliRiesg, invertir, origen, destino, "", "", caliEmisor, out sMensaje, out sPVError, out sError, out CodInstitu);
                if (r)
                {
                    if (sError.Trim().Length == 0)
                    {
                        if (sPVError.Trim().Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Registro Grabado");
                            elmensaje.ForeColor = System.Drawing.Color.Green;
                            elmensaje.Text = "Registro Grabado";
                            //Recargamos la grilla, bloqueamos botones q no sirven activamos edicion
                            DataSet dsinv = (new clsInversiones(objGen)).obtieneInversiones(out sError);
                            if (sError.Trim().Length == 0)
                            {
                                grdUsuariosBD.DataSource = dsinv.Tables[0];
                                grdUsuariosBD.DataBind();
                            }
                            else
                            {
                                //OKMessageBox1.ShowMessage("Error al Cargar Datos: " + sError);

                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR MANT. INV.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR MANT. INV.");
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }
                            lblAccion.Text = "e";
                            btnEliminar.Enabled = true;
                            btnGuardar.Enabled = false;
                            btnNuevo.Enabled = true;
                            txtcodinstitucion.Text = CodInstitu;
                        }
                        else
                        {
                            /*elmensaje.ForeColor = System.Drawing.Color.Red;
                            OKMessageBox1.ShowMessage("Error en el ingreso del Registro: " + sPVError);
                            elmensaje.Text = "Error en el ingreso del Registro: " + sPVError;*/

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR MANT. INV.", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR MANT. INV.");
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
                        /*elmensaje.ForeColor = System.Drawing.Color.Red;
                        OKMessageBox1.ShowMessage("Error en el ingreso: " + sError);
                        elmensaje.Text = "Error en el ingreso: " + sError;*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR MANT. INV.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR MANT. INV.");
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
                    /*elmensaje.ForeColor = System.Drawing.Color.Red;
                    OKMessageBox1.ShowMessage("Error al Guardar Registro: " + sPVError + sError);
                    elmensaje.Text = "Error al Guardar Registro: " + sPVError + sError;*/

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR MANT. INV.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR MANT. INV.");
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
                //Ingreso a Editar
                if (lblAccion.Text == "e")
                {
                    string Accion = "GRABAR";
                    codInst = txtcodinstitucion.Text;
                    string codInstuc = "";

                    bool r = (new clsInversiones(objGen)).GuardarMantenimientoInversion(Accion, ((objUsario)Session["usuarios"]).SCodigoUser, codInst, tipoInst, ruc, direccion, ciudad, telef, contacto, represent, cedula, ((objUsario)Session["usuarios"]).SCodigoEmp, nombre, tipoId, nacion,
                                                                                     tipoEmi, idcalif, DateTime.Today.ToString("dd/MM/yyyy"), caliRiesg, invertir, origen, destino, "", "", caliEmisor, out sMensaje, out sPVError, out sError, out codInstuc);
                    if (r)
                    {
                        if (sError.Trim().Length == 0)
                        {
                            if (sPVError.Trim().Length == 0)
                            {
                                OKMessageBox1.ShowMessage("Registro Actualizado");
                                elmensaje.ForeColor = System.Drawing.Color.Green;
                                elmensaje.Text = "Registro Actualizado";
                                //Recargamos la grilla, bloqueamos botones q no sirven activamos edicion
                                DataSet dsinv = (new clsInversiones(objGen)).obtieneInversiones(out sError);
                                if (sError.Trim().Length == 0)
                                {
                                    grdUsuariosBD.DataSource = dsinv.Tables[0];
                                    grdUsuariosBD.DataBind();
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage("Error al Cargar Datos: " + sError);
                                }
                                lblAccion.Text = "e";
                                btnEliminar.Enabled = true;
                                btnGuardar.Enabled = true;
                                btnNuevo.Enabled = true;
                                txtcodinstitucion.Text = codInstuc;
                            }
                            else
                            {
                                /*elmensaje.ForeColor = System.Drawing.Color.Red;
                                OKMessageBox1.ShowMessage("Error en la actualizacion del Registro: " + sPVError);
                                elmensaje.Text = "Error en la actualizacion del Registro: " + sPVError;*/

                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EDITAR MANT. INV.", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EDITAR MANT. INV.");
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
                            /*elmensaje.ForeColor = System.Drawing.Color.Red;
                            OKMessageBox1.ShowMessage("Error en la actualizacion: " + sError);
                            elmensaje.Text = "Error en la actualizacion: " + sError;*/

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EDITAR MANT. INV.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : EDITAR MANT. INV.");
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
                        /*elmensaje.ForeColor = System.Drawing.Color.Red;
                        OKMessageBox1.ShowMessage("Error al Actualizar Registro: " + sPVError + sError);
                        elmensaje.Text = "Error al Actualizar Registro: " + sPVError + sError;*/

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EDITAR MANT. INV.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : EDITAR MANT. INV.");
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
            //}
            ////else
            //{
            //    OKMessageBox1.ShowMessage("Tiene que llenar Todos los Campos...");
            //}
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR MANTENIMIENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR MANTENIMIENTO");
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
        //Nada
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    { }


    protected void Buttoncalificacion_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "Inversioncalificacionpopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();
    }

    protected void txttipoid_TextChanged(object sender, EventArgs e)
    {
        ddlTipoIdent.SelectedValue = txttipoid.Text;
    }

    protected void ddltipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipo.Text = ddltipo.SelectedValue;
    }

    protected void grdUsuariosBD_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = grdUsuariosBD.Rows[rowNum].Cells[0].Text;
            //Consulta para extraer Datos
            try
            {
                DataSet dsinstuni = (new clsInversiones(objGen)).obtieneInversionesUnico(sCodigo, out sError);
                if (sError.Trim().Length == 0)
                {
                    txtcodinstitucion.Text = sCodigo;
                    ddltipo.SelectedValue = dsinstuni.Tables[0].Rows[0]["INS_TIPO"].ToString();
                    ddltipo_SelectedIndexChanged(null, null);
                    txtRuc.Text = dsinstuni.Tables[0].Rows[0]["INS_RUC"].ToString();
                    txtnombre.Text = dsinstuni.Tables[0].Rows[0]["INS_NOMBRE"].ToString();
                    txtrepresentante.Text = dsinstuni.Tables[0].Rows[0]["INS_REPRESENTE"].ToString();
                    txtcedula.Text = dsinstuni.Tables[0].Rows[0]["INS_CIREPRESENTANTE"].ToString();
                    txtcontacto.Text = dsinstuni.Tables[0].Rows[0]["INS_CONTACTO"].ToString();
                    ddlTipoIdent.SelectedValue = dsinstuni.Tables[0].Rows[0]["ID_CODIGO"].ToString();
                    ddlTipoIdent_SelectedIndexChanged(null, null);
                    ddlnacionlidad.SelectedValue = dsinstuni.Tables[0].Rows[0]["NAC_CODIGO"].ToString();
                    ddlnacionlidad_SelectedIndexChanged(null, null);
                    txtciudad.Text = dsinstuni.Tables[0].Rows[0]["INS_CIUDAD"].ToString();
                    txtdireccion.Text = dsinstuni.Tables[0].Rows[0]["INS_DIRECCION"].ToString();
                    txttelefono.Text = dsinstuni.Tables[0].Rows[0]["INS_TELEFONO"].ToString();
                    ddltipoemisor.SelectedValue = dsinstuni.Tables[0].Rows[0]["CL_CODIGO"].ToString();
                    ddltipoemisor_SelectedIndexChanged(null, null);
                    txtidcalificaccion.Text = dsinstuni.Tables[0].Rows[0]["CE_CODIGO"].ToString();
                    string cal = txtidcalificaccion.Text;
                    ddlcalificariesgo.SelectedValue = dsinstuni.Tables[0].Rows[0]["CR_CODIGO"].ToString();
                    ddlcalificariesgo_SelectedIndexChanged(null, null);
                    btnEliminar.Enabled = true;
                    //Carga califca
                    DataSet dscali = (new clsInversiones(objGen)).generalistacalificacionUnico(cal, out sPVError, out sError);
                    if (sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
                    {
                        txtdetcalificacion.Text = dscali.Tables[0].Rows[0]["CE_SYP"].ToString();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALIFICACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALIFICACION");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    //Checkbox
                    if (dsinstuni.Tables[0].Rows[0]["INS_PINV"].ToString() == "1")
                    {
                        chinvertir.Checked = true;
                    }
                    else
                    {
                        chinvertir.Checked = false;
                    }
                    if (dsinstuni.Tables[0].Rows[0]["INS_PORI"].ToString() == "1")
                    {
                        chorigen.Checked = true;
                    }
                    else
                    {
                        chorigen.Checked = false;
                    }
                    if (dsinstuni.Tables[0].Rows[0]["INS_PDES"].ToString() == "1")
                    {
                        chdestino.Checked = true;
                    }
                    else
                    {
                        chdestino.Checked = false;
                    }

                    ddlcalificaemisor.SelectedValue = dsinstuni.Tables[0].Rows[0]["CLE_CODIGO"].ToString();
                    ddlcalificaemisor_SelectedIndexChanged(null, null);

                    lblAccion.Text = "e";
                    btnEliminar.Enabled = true;
                    btnNuevo.Enabled = true;
                    btnGuardar.Enabled= true;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR DATOS");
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
    }

    protected void ddlTipoIdent_SelectedIndexChanged(object sender, EventArgs e)
    {
        txttipoid.Text = ddlTipoIdent.SelectedValue;
    }

    protected void ddlnacionlidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtidnacionalidad.Text = ddlnacionlidad.SelectedValue;
    }

    protected void ddltipoemisor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtidtipemisor.Text = ddltipoemisor.SelectedValue;
    }

    protected void ddlcalificariesgo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtidcaliriesgo.Text = ddlcalificariesgo.SelectedValue;
    }

    protected void ddlcalificaemisor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtidcaliemisor.Text = ddlcalificaemisor.SelectedValue;
    }

    protected void txtidcalificaccion_TextChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet dscali = (new clsInversiones(objGen)).generalistacalificacionUnico(txtidcalificaccion.Text, out sPVError, out sError);
            if (sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                txtidcalificaccion.Text = dscali.Tables[0].Rows[0]["CE_CODIGO"].ToString();
                txtdetcalificacion.Text = dscali.Tables[0].Rows[0]["CE_SYP"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALIFICACION UNICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALIFICACION UNICA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALIFICACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALIFICACION");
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
        cargar_inicio();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea Grabar este Registro?");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea Eliminar este Registro?");
    }
}
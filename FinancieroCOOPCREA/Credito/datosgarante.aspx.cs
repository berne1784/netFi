using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatos;
using System.Data;
using CapaWebServicesREGCIVIL;
using CapaDeValidacion;
using System.Text.RegularExpressions;

public partial class Credito_datosgarante : System.Web.UI.Page
{
    clsRegistroCivil sRegistroCivil = new clsRegistroCivil();
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "datosgarante";

    protected void Page_Load(object sender, EventArgs e)
    {
        if ((objUsario)Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
        }

        if (!IsPostBack)
        {
            txtFechaIngresoConyuge.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaIngreso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIngresoConyuge.Attributes.Add("readonly", "readonly");
            txtFechaIngreso.Attributes.Add("readonly", "readonly");


            if (cmbEstadoCivil.SelectedValue == "2" || cmbEstadoCivil.SelectedValue == "3" || cmbEstadoCivil.SelectedValue == "4")
            {
                AccordionPane5.Visible = false;
                AccordionPane6.Visible = false;
            }
            else
            {
                AccordionPane5.Visible = true;
                AccordionPane6.Visible = true;
            }




            lblCodigoGarante.Text = Request["codigoGarante"].ToString();
            lblCodigoSocio.Text = Request["codigoSocio"].ToString();
            lblProducto.Text = Request["producto"].ToString();
            lblMoneda.Text = Request["moneda"].ToString();
            lblTipoPersona.Text = Request["tipopersona"].ToString();
            lblCodigoCredito.Text = Request["numcredito"].ToString();
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_INSTRUCCIONES(out sError);
            cmbInstruccion.DataTextField = "DESCRIPCION";
            cmbInstruccion.DataValueField = "CODIGO_INSTRUCCION";
            cmbInstruccion.DataSource = dt.Tables[0];
            cmbInstruccion.DataBind();
            cmbInstruccion_SelectedIndexChanged(null, null);

            cmbInstrccionConyuge.DataTextField = "DESCRIPCION";
            cmbInstrccionConyuge.DataValueField = "CODIGO_INSTRUCCION";
            cmbInstrccionConyuge.DataSource = dt.Tables[0];
            cmbInstrccionConyuge.DataBind();
            cmbInstrccionConyuge_SelectedIndexChanged(null, null);

            dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PROFESIONES(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbProfesion.DataTextField = "DESCRIPCION";
            cmbProfesion.DataValueField = "CODIGO_PROFESION";
            cmbProfesion.DataSource = dt.Tables[0];
            cmbProfesion.DataBind();
            cmbProfesion_SelectedIndexChanged(null, null);

            cmbProfesionConyu.DataTextField = "DESCRIPCION";
            cmbProfesionConyu.DataValueField = "CODIGO_PROFESION";
            cmbProfesionConyu.DataSource = dt.Tables[0];
            cmbProfesionConyu.DataBind();
            cmbProfesionConyu_SelectedIndexChanged(null, null);


            dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaSocioP_SECTOR_ACTIVIDAD(out sError);
            //cmbActividad.DataTextField = "DESCRIPCION";
            //cmbActividad.DataValueField = "CODIGO_DESTINO";
            //cmbActividad.DataSource = dt.Tables[0];
            //cmbActividad.DataBind();
            //cmbActividad_SelectedIndexChanged(null, null);

            //cmbActividadConyuge.DataSource = dt.Tables[0];
            //cmbActividadConyuge.DataTextField = "DESCRIPCION";
            //cmbActividadConyuge.DataValueField = "CODIGO_DESTINO";            
            //cmbActividadConyuge.DataBind();
            ////cmbActividadConyuge_SelectedIndexChanged(null, null);
            //cmbActividadConyuge_TextChanged(null, null);

            /*********************************************************************************/
            /*******************CODIGO AGREGADO***********************************************/
            //ddlSecActi.DataSource = dt.Tables[0];
            //ddlSecActi.DataTextField = "DESCRIPCION";
            //ddlSecActi.DataValueField = "CODIGO_DESTINO";
            //ddlSecActi.DataBind();
            //ddlSecActi_TextChanged(null, null);

            //ddlActPriConyugue.DataSource = dt.Tables[0];
            //ddlActPriConyugue.DataTextField = "DESCRIPCION";
            //ddlActPriConyugue.DataValueField = "CODIGO_DESTINO";
            //ddlActPriConyugue.DataBind();
            //ddlActPriConyugue_TextChanged(null, null);



            /*********************************************************************************************************************
            * *******************************************************************************************************************/

            dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarDatosBienPrincipal(out sError);
            cmbBienPrincipal.DataTextField = "DESCRIPCION";
            cmbBienPrincipal.DataValueField = "CODIGO";
            cmbBienPrincipal.DataSource = dt.Tables[0];
            cmbBienPrincipal.DataBind();
            cmbBienPrincipal_SelectedIndexChanged(null, null);

            //txtNumId.Attributes.Remove("readonly");
            optTipoId.Attributes.Remove("readonly");

            if (!lblCodigoGarante.Text.Equals("NEW"))
            {
                DataSet dt1 = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS_DATOS_GAR(lblCodigoSocio.Text, lblCodigoGarante.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

                txtCodigoSocio.Text = dt1.Tables[0].Rows[0]["codigo_socio_garante"].ToString();
                cargarDatos(dt1);
                txtCodigoSocio.Enabled = false;
                cmdBuscarSocio.Visible = false;
            }

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_TIPOS_RESIDENCIA(out sError);
            cmbResidencia.DataValueField = "codigo";
            cmbResidencia.DataTextField = "descripcion";
            cmbResidencia.DataSource = dt.Tables[0];
            cmbResidencia.DataBind();




            /******************************************************************************************************************
             * ****************************************CODIGO AGREGADO*********************************************************/
            //objGeneral objGen = (objGeneral)Session["servidor"];
            //DataSet dtl = (new clsInformacion(objGen)).devuelveSectorActividadIngresoSocio(out sError);

            //ddlSecActi.DataSource = dtl.Tables[0];
            //ddlSecActi.DataTextField = "DESCRIPCION";
            //ddlSecActi.DataValueField = "CODIGO_DESTINO";
            //ddlSecActi.DataBind();
            //ddlSecActi_TextChanged(null, null);
            /*********************************************************************************************************************
             * *******************************************************************************************************************/

        }
    }

    private void MensajesGarantes(string sCodigoSocio, string sCedula, string sMensajesInput, out string sMensajeOUT, out string sContinua,
                                  out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";
        sMensajeOUT = "";
        sContinua = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsGarantias((objGeneral)Session["servidor"])).MensajesGarantes(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSocio, sCedula, sMensajesInput, out sMensajeOUT, out sContinua, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : MENSAJES GARANTE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : MENSAJES GARANTE";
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

            sEtiqueta = "Exception : MENSAJES GARANTE";
            sMensajeError = "Ha ocurrido un error al momento de cargar los mensajes" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void cmdBuscarSocio_Click(object sender, EventArgs e)
    {
        IframeDS.Attributes.Add("src", "ListadoSocioGarantePopup.aspx?producto=" + lblProducto.Text + "&moneda=" + lblMoneda.Text + "&tipopersona=" + lblTipoPersona.Text + "&tipo=1");
        ModalPopupExtenderDS.OnCancelScript = "CancelarDS()";
        ModalPopupExtenderDS.OnOkScript = "NewExpanseOkayDS()";
        ModalPopupExtenderDS.Show();
    }

    protected void cmbInstruccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInstrucion.Text = cmbInstruccion.SelectedValue;
    }
    protected void txtCodigoInstrucion_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbInstruccion.SelectedValue = txtCodigoInstrucion.Text;
        }
        catch
        {
            cmbInstruccion.SelectedIndex = 0;
            cmbInstruccion_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbProfesion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProfecion.Text = cmbProfesion.SelectedValue;
    }
    protected void txtCodigoProfecion_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProfesion.SelectedValue = txtCodigoProfecion.Text;
        }
        catch
        {
            cmbProfesion.SelectedIndex = 0;
            cmbProfesion_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbProfesionConyu_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProfecionConyu.Text = cmbProfesionConyu.SelectedValue;
    }
    protected void txtCodigoProfecionConyu_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProfesionConyu.SelectedValue = txtCodigoProfecion.Text;
        }
        catch
        {
            cmbProfesionConyu.SelectedIndex = 0;
            cmbProfesionConyu_SelectedIndexChanged(null, null);
        }
    }

    protected void cmbActividad_SelectedIndexChanged(object sender, EventArgs e)
    {
        //        txtCodigoActividad.Text = cmbActividad.SelectedValue;
    }
    protected void txtCodigoActividad_TextChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    cmbActividad.SelectedValue = txtCodigoActividad.Text;
        //}
        //catch
        //{
        //    cmbActividad.SelectedIndex = 0;
        //    cmbActividad_SelectedIndexChanged(null, null);
        //}
    }
    protected void cmdCargaSocio_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS_DATOS(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {

                cargarDatos(dt);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERA DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERA DATOS SOCIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERA DATOS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERA DATOS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void cargarDatos(DataSet dt)
    {
        string sMensajesGarantes, sContinua, sMensajesError, sEtiqueta;

        try
        {
            lblCodigoSocioGarante.Text = "";
            optTipoId.Attributes.Add("readonly", "readonly");
            txtNombresGarantes.Text = "";
            txtApellidosGarantes.Text = "";
            optTipoId.SelectedValue = "C";
            txtNumId.Text = "";
            optSexo.SelectedValue = "M";
            txtFechaNacimiento.Text = "";
            txtCodigoLugarNac.Text = "";
            txtNombreLugar.Text = "";
            txtCodigoActividad.Text = "";
            txtActividadGar.Text = "";

            if (dt.Tables[0].Rows[0]["cod_identificacion"].ToString() == "2")
            {
                OKMessageBox1.ShowMessage("Una persona juridica no puede ser garante, por favor seleccione otro socio.");
                return;
            }

            //txtNumId.Attributes.Add("readonly", "readonly");
            lblCodigoSocioGarante.Text = txtCodigoSocio.Text;
            optTipoId.Attributes.Add("readonly", "readonly");
            txtNombresGarantes.Text = dt.Tables[0].Rows[0]["nombres"].ToString();
            txtApellidosGarantes.Text = dt.Tables[0].Rows[0]["apellidos"].ToString();
            optTipoId.SelectedValue = dt.Tables[0].Rows[0]["identificacion_abreviado"].ToString();//dt.Tables[0].Rows[0]["cod_identificacion"].ToString();
            txtNumId.Text = dt.Tables[0].Rows[0]["numero_id"].ToString();
            optSexo.SelectedValue = dt.Tables[0].Rows[0]["sexo"].ToString();
            txtFechaNacimiento.Text = dt.Tables[0].Rows[0]["fecha_nacimiento"].ToString();
            try
            {
                cmbEstadoCivil.SelectedValue = dt.Tables[0].Rows[0]["estado_civil"].ToString();
                cmbEstadoCivil_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Verificar el estado Civil del Garante..." + ex);
            }
            txtCodigoLugarNac.Text = dt.Tables[0].Rows[0]["lugar_nacimiento"].ToString();
            txtNombreLugar.Text = dt.Tables[0].Rows[0]["lugnacimientodesc"].ToString();
            cmbInstruccion.SelectedValue = dt.Tables[0].Rows[0]["codigo_instruccion"].ToString();
            cmbInstruccion_SelectedIndexChanged(null, null);
            cmbProfesion.SelectedValue = dt.Tables[0].Rows[0]["codigo_profesion"].ToString();
            cmbProfesion_SelectedIndexChanged(null, null);

            try
            {
                txtCodigoActividad.Text = dt.Tables[0].Rows[0]["codigo_ocupacion"].ToString();
                //cmbActividad_SelectedIndexChanged(null, null);
                recuperaSector();
            }
            catch { }

            txtIngresos.Text = dt.Tables[0].Rows[0]["ingreso"].ToString();
            DataTable dtDire = new dtCredito.direccionesDataTable();
            dtDire.Merge(dt.Tables[1]);
            ViewState.Add("direcciones", dtDire);
            grdDirecciones.DataSource = dtDire;
            grdDirecciones.DataBind();
            DataTable dtAP = new dtCredito.actividadAPDataTable();
            dtAP.Merge(dt.Tables[2]);
            ViewState.Add("actividadAP", dtAP);
            grdActividadAP.DataSource = dtAP;
            grdActividadAP.DataBind();
            DataTable dtAS = new dtCredito.actividadASDataTable();
            dtAS.Merge(dt.Tables[3]);
            ViewState.Add("actividadAS", dtAS);
            grdActividadAS.DataSource = dtAS;
            grdActividadAS.DataBind();
            DataTable dtBG = new dtCredito.bienesgaranteDataTable();
            dtBG.Merge(dt.Tables[4]);
            ViewState.Add("BienG", dtBG);
            grdBienes.DataSource = dtBG;
            grdBienes.DataBind();

            optTipoIdConyuge.SelectedValue = "C";
            txtNumeroIdConyuge.Text = "";
            txtNombresConyuge.Text = "";
            txtApellidosConyuge.Text = "";
            optSexoConyuge.Text = "M";
            txtFechaNacimientoConyu.Text = "";
            txtCodigoLugarNaciConyu.Text = "";
            txtNombreLugarConyu.Text = "";

            if (cmbEstadoCivil.SelectedValue == "1" || cmbEstadoCivil.SelectedValue == "5")
            {
                if (dt.Tables[5].Rows.Count > 0)
                {
                    if (dt.Tables[5].Rows[0]["abreviado_cod_id_cony"].ToString().Trim().Length == 0 ||
                        dt.Tables[5].Rows[0]["numero_id"].ToString().Trim().Length == 0 ||
                        dt.Tables[5].Rows[0]["nombres"].ToString().Trim().Length == 0 ||
                        dt.Tables[5].Rows[0]["apellidos"].ToString().Trim().Length == 0 ||
                        dt.Tables[5].Rows[0]["sexo"].ToString().Length == 0 ||
                        dt.Tables[5].Rows[0]["Cony_Gara_Fecnaci"].ToString().Trim().Length == 0 ||
                        dt.Tables[5].Rows[0]["lugar_nacimiento"].ToString().Trim().Length == 0 ||
                         dt.Tables[5].Rows[0]["lugnacimientodesc"].ToString().Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Los datos del conyuge no estan completos, por favor actualizar la información en el modulo de personas.");
                        return;
                    }


                    optTipoIdConyuge.SelectedValue = dt.Tables[5].Rows[0]["abreviado_cod_id_cony"].ToString();//dt.Tables[5].Rows[0]["cod_identificacion"].ToString();
                    txtNumeroIdConyuge.Text = dt.Tables[5].Rows[0]["numero_id"].ToString();
                    txtNombresConyuge.Text = dt.Tables[5].Rows[0]["nombres"].ToString();
                    txtApellidosConyuge.Text = dt.Tables[5].Rows[0]["apellidos"].ToString();
                    optSexoConyuge.Text = dt.Tables[5].Rows[0]["sexo"].ToString();
                    txtFechaNacimientoConyu.Text = dt.Tables[5].Rows[0]["Cony_Gara_Fecnaci"].ToString();
                    txtCodigoLugarNaciConyu.Text = dt.Tables[5].Rows[0]["lugar_nacimiento"].ToString();
                    txtNombreLugarConyu.Text = dt.Tables[5].Rows[0]["lugnacimientodesc"].ToString();

                    /***********************************************************************************************
                     * **************************************CODIGO MODIFICADO**************************************/
                    try
                    {
                        // cmbActividadConyuge.SelectedValue = dt.Tables[5].Rows[0]["codigo_ocupacion"].ToString();
                        //cmbActividadConyuge_SelectedIndexChanged(null, null);
                        //cmbActividadConyuge_TextChanged(null, null);

                        txtCodigoActividadConyuge.Text = dt.Tables[5].Rows[0]["codigo_ocupacion_principal"].ToString();
                        recuperaSector2();
                    }
                    catch
                    {
                        //cmbActividadConyuge.SelectedValue = "N/A";
                    }
                    //cmbActividad_SelectedIndexChanged(null, null);

                    /*try
                    {
                        ddlSubActConyugue.SelectedValue = dt.Tables[5].Rows[0]["codigo_destino_det"].ToString();
                        ddlSubActConyugue_TextChanged(null, null);
                    }
                    catch (Exception)
                    { }

                    try
                    {
                        ddlNivelIndConyugue.SelectedValue = dt.Tables[5].Rows[0]["codigo_ocupacion"].ToString();
                        txtNivelIndConyugue.Text = ddlNivelIndConyugue.SelectedValue;
                    }
                    catch (Exception)
                    { }*/

                    try
                    {
                        if (dt.Tables[5].Rows[0]["codigo_instruccion"].ToString() != "")
                        {
                            cmbInstrccionConyuge.SelectedValue = dt.Tables[5].Rows[0]["codigo_instruccion"].ToString();
                            cmbInstrccionConyuge_SelectedIndexChanged(null, null);
                        }
                        else
                        {
                            cmbInstrccionConyuge.SelectedValue = "8";
                            cmbInstrccionConyuge_SelectedIndexChanged(null, null);
                        }

                    }
                    catch (Exception)
                    {

                    }


                    try
                    {
                        if (dt.Tables[5].Rows[0]["CODIGO_PROFESION"].ToString() != "")
                        {
                            cmbProfesionConyu.SelectedValue = dt.Tables[5].Rows[0]["CODIGO_PROFESION"].ToString();
                            cmbProfesionConyu_SelectedIndexChanged(null, null);
                        }
                        else
                        {
                            cmbProfesionConyu.SelectedValue = "99";
                            cmbProfesionConyu_SelectedIndexChanged(null, null);
                        }
                    }
                    catch (Exception)
                    {

                    }
                    /**************************************************************************************************/
                    /*************************************************************************************************/




                    txtIngresosConyuge.Text = dt.Tables[5].Rows[0]["ingreso"].ToString();
                    txtLugarTrabajoConyuge.Text = dt.Tables[5].Rows[0]["lugtracon"].ToString();
                    //txtNumeroIdConyuge.Attributes.Add("readonly", "readonly");
                    optTipoIdConyuge.Attributes.Add("readonly", "readonly");
                }
                else
                {
                    optTipoIdConyuge.SelectedIndex = 0;
                    txtNumeroIdConyuge.Text = "";
                    txtNombresConyuge.Text = "";
                    txtApellidosConyuge.Text = "";
                    optSexoConyuge.Text = "";
                    //cmbActividadConyuge.SelectedIndex = 0;
                    cmbInstrccionConyuge.SelectedIndex = 0;
                    txtIngresosConyuge.Text = "";
                    txtLugarTrabajoConyuge.Text = "";
                    //txtNumeroIdConyuge.Attributes.Remove("readonly");
                    optTipoIdConyuge.Attributes.Remove("readonly");
                }
            }
            else
            {
                optTipoIdConyuge.SelectedIndex = 0;
                txtNumeroIdConyuge.Text = "";
                txtNombresConyuge.Text = "";
                txtApellidosConyuge.Text = "";
                optSexoConyuge.SelectedIndex = 0;
                //cmbActividadConyuge.SelectedIndex = 0;
                cmbInstrccionConyuge.SelectedIndex = 0;
                txtIngresosConyuge.Text = "";
                txtLugarTrabajoConyuge.Text = "";
                //txtNumeroIdConyuge.Attributes.Remove("readonly");
                optTipoIdConyuge.Attributes.Remove("readonly");
            }

            DataTable dtDireConyuge = new dtCredito.direccionesDataTable();
            dtDireConyuge.Merge(dt.Tables[6]);
            ViewState.Add("direccionesConyuge", dtDireConyuge);
            grdDireccionesConyuge.DataSource = dtDireConyuge;
            grdDireccionesConyuge.DataBind();

            MensajesGarantes(txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text, txtNumId.Text, "", out sMensajesGarantes, out sContinua, out sMensajesError, out sEtiqueta);
            if (sMensajesError.Length == 0)
            {
                if (sMensajesGarantes.Length != 0)
                {
                    // Regex para encontrar etiquetas <h1> a <h6> que contienen la palabra "VINCULADO"
                    string patternH = @"<h[1-6][^>]*>.*?VINCULADO.*?<\/h[1-6]>";

                    // Reemplazar todo el contenido que contenga "VINCULADO" en las etiquetas <h1> a <h6> por un string vacío
                    // Este cambio se aplica para mostrar en otro modal todo lo referente a VINCULADOS
                    string result = Regex.Replace(sMensajesGarantes, patternH, "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

                    // Verificar si el result contiene únicamente etiquetas <br>
                    bool onlyBrTags = Regex.IsMatch(result, @"^(\s*<br\s*\/?>\s*)+$", RegexOptions.IgnoreCase);

                    // Si el resultado tiene solo etiquetas <br>, entonces lo tratamos como vacío
                    if (onlyBrTags)
                    {
                        result = "";
                    }

                    if (!String.IsNullOrEmpty(result))
                    {
                        OKMessageBox1.ShowMessage(result, "MENSAJERIA GARANTES");
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajesError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            //--Abrir Modal Vinculados
            this.openModalVinculados();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS GARANTES");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DATOS GARANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDirecciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtDire = (DataTable)ViewState["direcciones"];
            dtDire.Rows.RemoveAt(rowNum);
            ViewState.Add("direcciones", dtDire);
            grdDirecciones.DataSource = dtDire;
            grdDirecciones.DataBind();
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (txtDireccion.Text.Trim().Length > 0)
        {
            DataTable dtDire = (DataTable)ViewState["direcciones"];
            if (dtDire == null)
            {
                dtDire = new dtCredito.direccionesDataTable();
            }
            dtDire.Rows.Add(txtFechaIngreso.Text,
                            txtDireccion.Text,
                            txtDireccionNombre.Text,
                            txtCallePrincipal.Text,
                            txtNumero.Text,
                            txtCalleSegundaria.Text,
                            txtSector.Text,
                            txtTelefonos.Text,
                            cmbResidencia.SelectedValue,
                            cmbResidencia.Items[cmbResidencia.SelectedIndex].Text,
                            txtTiempo.Text,
                            txtTiempo.Text,//cmbTipoTiempo.SelectedValue, 
                            cmbTipoTiempo.SelectedValue//cmbTipoTiempo.Items[cmbTipoTiempo.SelectedIndex].Text
                            );
            ViewState.Add("direcciones", dtDire);
            grdDirecciones.DataSource = dtDire;
            grdDirecciones.DataBind();
            txtFechaIngreso.Text = "";
            txtDireccion.Text = "";
            txtCallePrincipal.Text = "";
            txtNumero.Text = "";
            txtCalleSegundaria.Text = "";
            txtSector.Text = "";
            txtTelefonos.Text = "";
            cmbResidencia.SelectedIndex = 0;
            txtTiempo.Text = "";
            cmbTipoTiempo.SelectedIndex = 0;
        }
    }
    protected void cmdAgregarAP_Click(object sender, EventArgs e)
    {
        if (txtActividadAP.Text.Trim().Length > 0)
        {
            DataTable dtAP = (DataTable)ViewState["actividadAP"];
            if (dtAP == null)
            {
                dtAP = new dtCredito.actividadAPDataTable();
            }
            dtAP.Rows.Add(txtRazonSocialAP.Text, txtDireccionAP.Text, txtTelefonosAP.Text, txtActividadAP.Text, txtCargoAP.Text, txtTTAP.Text,
                            cmbTipoTiempoAP.SelectedValue.ToString(), cmbTipoTiempoAP.Items[cmbTipoTiempoAP.SelectedIndex].Text, txtFechaIngresoAP.Text,
                            txtObservacionAP.Text, txtCodSubActi.Text, txtCodSubActi.Text, txtCodSubActi.Text);
            ViewState.Add("actividadAP", dtAP);
            grdActividadAP.DataSource = dtAP;
            grdActividadAP.DataBind();
            txtRazonSocialAP.Text = "";
            txtDireccionAP.Text = "";
            txtTelefonosAP.Text = "";
            txtActividadAP.Text = "";
            txtCargoAP.Text = "";
            txtTTAP.Text = "";
            cmbTipoTiempoAP.SelectedIndex = 0;
            txtFechaIngresoAP.Text = "";
            txtObservacionAP.Text = "";
        }
    }
    protected void grdActividadAP_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtAP = (DataTable)ViewState["actividadAP"];
            dtAP.Rows.RemoveAt(rowNum);
            ViewState.Add("actividadAP", dtAP);
            grdActividadAP.DataSource = dtAP;
            grdActividadAP.DataBind();
        }
    }
    protected void cmdAgregarAS_Click(object sender, EventArgs e)
    {
        if (txtActividadAS.Text.Trim().Length > 0)
        {
            DataTable dtAS = (DataTable)ViewState["actividadAS"];
            if (dtAS == null)
            {
                dtAS = new dtCredito.actividadASDataTable();
            }
            dtAS.Rows.Add(txtRazonSocialAS.Text, txtDireccionAS.Text, txtTelefonosAS.Text, txtActividadAS.Text, txtCargoAS.Text, txtTTAS.Text,
                            cmbTipoTiempoAS.SelectedValue.ToString(), cmbTipoTiempoAS.Items[cmbTipoTiempoAS.SelectedIndex].Text, txtFechaIngresoAS.Text, txtObservacionAS.Text);
            ViewState.Add("actividadAS", dtAS);
            grdActividadAS.DataSource = dtAS;
            grdActividadAS.DataBind();
            txtRazonSocialAS.Text = "";
            txtDireccionAS.Text = "";
            txtTelefonosAS.Text = "";
            txtActividadAS.Text = "";
            txtCargoAS.Text = "";
            txtTTAS.Text = "";
            cmbTipoTiempoAS.SelectedIndex = 0;
            txtFechaIngresoAS.Text = "";
            txtObservacionAS.Text = "";
        }
    }
    protected void grdActividadAS_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtAS = (DataTable)ViewState["actividadAS"];
            dtAS.Rows.RemoveAt(rowNum);
            ViewState.Add("actividadAS", dtAS);
            grdActividadAS.DataSource = dtAS;
            grdActividadAS.DataBind();
        }
    }
    protected void cmbBienPrincipal_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarDatosBien(cmbBienPrincipal.SelectedValue.ToString(), out sError);
        cmbBien.DataTextField = "DESCRIPCION";
        cmbBien.DataValueField = "CODIGO_BIEN";
        cmbBien.DataSource = dt.Tables[0];
        cmbBien.DataBind();
    }
    protected void cmdAgregarB_Click(object sender, EventArgs e)
    {
        if (txtAvaluoB.Text.Trim().Length > 0)
        {
            DataTable dtBG = (DataTable)ViewState["BienG"];
            if (dtBG == null)
            {
                dtBG = new dtCredito.bienesgaranteDataTable();
            }
            dtBG.Rows.Add(cmbBienPrincipal.SelectedValue.ToString(), cmbBienPrincipal.Items[cmbBienPrincipal.SelectedIndex].Text,
                        cmbBien.SelectedValue.ToString(), cmbBien.Items[cmbBien.SelectedIndex].Text, txtAvaluoB.Text, txtObservacionesB.Text);
            ViewState.Add("BienG", dtBG);
            grdBienes.DataSource = dtBG;
            grdBienes.DataBind();
            cmbBienPrincipal.SelectedIndex = 0;
            cmbBien.SelectedIndex = 0;
            txtAvaluoB.Text = "";
            txtObservacionesB.Text = "";
        }
    }
    protected void grdBienes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtBG = (DataTable)ViewState["BienG"];
            dtBG.Rows.RemoveAt(rowNum);
            ViewState.Add("BienG", dtBG);
            grdBienes.DataSource = dtBG;
            grdBienes.DataBind();
        }
    }
    protected void txtCodigoActividadConyuge_TextChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    cmbActividadConyuge.Focus();
        //    cmbActividadConyuge.SelectedValue = txtCodigoActividadConyuge.Text;
        //}
        //catch
        //{
        //    //cmbActividadConyuge.SelectedIndex = 0;
        //    //cmbActividadConyuge_SelectedIndexChanged(null, null);
        //}
    }

    protected void txtCodigoNivelInstrucionConyuge_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbInstrccionConyuge.SelectedValue = txtCodigoNivelInstrucionConyuge.Text;
        }
        catch
        {
            //cmbActividadConyuge.SelectedIndex = 0;
            //cmbActividadConyuge_SelectedIndexChanged(null, null);
        }
    }
    protected void cmbInstrccionConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoNivelInstrucionConyuge.Text = cmbInstrccionConyuge.SelectedValue;
    }
    protected void cmdAgregarConyuge_Click(object sender, EventArgs e)
    {
        if (txtDireccionConyuge.Text.Trim().Length > 0)
        {
            DataTable dtDireConyuge = (DataTable)ViewState["direccionesConyuge"];
            if (dtDireConyuge == null)
            {
                dtDireConyuge = new dtCredito.direccionesDataTable();
            }
            dtDireConyuge.Rows.Add(txtFechaIngresoConyuge.Text, txtDireccionConyuge.Text, txtDireccionNombreConyuge, txtCallePrincipalConyuge.Text, txtNumeroConyuge.Text,
                            txtCalleSegundariaConyuge.Text, txtSectorConyuge.Text, txtTelefonosConyuge.Text, cmbResidenciaConyuge.SelectedValue,
                            cmbResidenciaConyuge.Items[cmbResidenciaConyuge.SelectedIndex].Text, txtTiempoConyuge.Text, cmbTipoTiempoConyuge.SelectedValue,
                            cmbTipoTiempoConyuge.Items[cmbTipoTiempoConyuge.SelectedIndex].Text);
            ViewState.Add("direccionesConyuge", dtDireConyuge);
            grdDireccionesConyuge.DataSource = dtDireConyuge;
            grdDireccionesConyuge.DataBind();
            txtFechaIngresoConyuge.Text = "";
            txtDireccionConyuge.Text = "";
            txtCallePrincipalConyuge.Text = "";
            txtNumeroConyuge.Text = "";
            txtCalleSegundariaConyuge.Text = "";
            txtSectorConyuge.Text = "";
            txtTelefonosConyuge.Text = "";
            cmbResidenciaConyuge.SelectedIndex = 0;
            txtTiempoConyuge.Text = "";
            cmbTipoTiempoConyuge.SelectedIndex = 0;
        }
    }
    protected void grdDireccionesConyuge_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dtDireConyuge = (DataTable)ViewState["direccionesConyuge"];
            dtDireConyuge.Rows.RemoveAt(rowNum);
            ViewState.Add("direccionesConyuge", dtDireConyuge);
            grdDireccionesConyuge.DataSource = dtDireConyuge;
            grdDireccionesConyuge.DataBind();
        }
    }
    protected void cmdGrabarDatosGarante_Click(object sender, EventArgs e)
    {
        if (txtNombresGarantes.Text.Length == 0 || txtApellidosGarantes.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Nombre y el Apellido del Garante...");
            return;
        }

        if (txtFechaNacimiento.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Fecha de Nacimiento del Garante Incorrecto...");
            return;
        }
        if (txtNumId.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingrresar el Num. de Id del Garante...");
            return;
        }

        if (txtIngresos.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Revisar los Ingresos del Garante...");
            return;
        }

        /*****************************************************************************
         * ********************VALIDACION DATOS DEL CONYUGE DEL GARANTE**************************/
        if (cmbEstadoCivil.SelectedValue == "1" || cmbEstadoCivil.SelectedValue == "5")
        {
            if (txtNumeroIdConyuge.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Cedula del Conyuge de Garante...");
                return;
            }
        }

        if (cmbEstadoCivil.SelectedValue == "1" || cmbEstadoCivil.SelectedValue == "5")
        {
            if (txtNombresConyuge.Text.Length == 0 || txtApellidosConyuge.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar los Nombres y Apellidos del Conyuge de Garante...");
                return;
            }
        }
        if (cmbEstadoCivil.SelectedValue == "1" || cmbEstadoCivil.SelectedValue == "5")
        {
            if (txtCodigoLugarNaciConyu.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Fecha de Nacimiento del Conyuge de Garante Incorrecto...");
                return;
            }
        }

        if (cmbEstadoCivil.SelectedValue == "1" || cmbEstadoCivil.SelectedValue == "5")
        {
            if (txtIngresosConyuge.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Revisar los Ingresos del Conyuge del Garante...");
                return;
            }
        }


        /********************FIN VALIDACION DATOS DEL CONYUGE DEL GARANTE**************************
        /*****************************************************************************/

        try
        {
            DataSet dtG = new DataSet();

            DataTable dt = new DataTable("direcciones");
            dt.Columns.Add("Pv_gara_lugar_dir");
            dt.Columns.Add("Pv_gara_calle_prin");
            dt.Columns.Add("Pv_gara_calle_secu");
            dt.Columns.Add("Pv_gara_numerocasa");
            dt.Columns.Add("Pv_gara_sector");
            dt.Columns.Add("Pv_gara_telefonos");
            dt.Columns.Add("Pv_codigo_residencia");
            dt.Columns.Add("Pv_fecha_ingreso");
            dt.Columns.Add("Pv_tiempo_residencia");
            dt.Columns.Add("Pv_tipo_tiempo");
            DataTable dtAux = (DataTable)ViewState["direcciones"];
            if (dtAux != null)
                for (int i = 0; i < dtAux.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();
                    dw["Pv_gara_lugar_dir"] = dtAux.Rows[i]["direccion"].ToString();
                    dw["Pv_gara_calle_prin"] = dtAux.Rows[i]["calleprincipal"].ToString();
                    dw["Pv_gara_calle_secu"] = dtAux.Rows[i]["callesegundaria"].ToString();
                    dw["Pv_gara_numerocasa"] = dtAux.Rows[i]["numero"].ToString();
                    dw["Pv_gara_sector"] = dtAux.Rows[i]["sector"].ToString();
                    dw["Pv_gara_telefonos"] = dtAux.Rows[i]["telefonos"].ToString();
                    dw["Pv_codigo_residencia"] = dtAux.Rows[i]["residencia"].ToString();
                    dw["Pv_fecha_ingreso"] = dtAux.Rows[i]["fechaingreso"].ToString();
                    dw["Pv_tiempo_residencia"] = dtAux.Rows[i]["tiempo_residencia"].ToString();
                    dw["Pv_tipo_tiempo"] = dtAux.Rows[i]["tipotiempo"].ToString();
                    dt.Rows.Add(dw);
                }
            dtG.Tables.Add(dt);

            dt = new DataTable("trabajo_prin");
            dt.Columns.Add("Pv_TiempoActTrabajo");
            dt.Columns.Add("Pv_Actividad");
            dt.Columns.Add("Pv_Direccion");
            dt.Columns.Add("Pv_Telefono");

            dt.Columns.Add("Pv_Codigo_Sector");
            dt.Columns.Add("Pv_Codigo_SubSector");
            dt.Columns.Add("Pv_Codigo_industria1");

            dt.Columns.Add("Pv_Cargo");
            dt.Columns.Add("Pv_FechaIngresoTrab");
            dt.Columns.Add("Pv_RazonSocial");
            dt.Columns.Add("Pv_TipoTiempo");
            dt.Columns.Add("Pv_Observaciones");
            dtAux = (DataTable)ViewState["actividadAP"];
            if (dtAux != null)
                for (int i = 0; i < dtAux.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();
                    dw["Pv_TiempoActTrabajo"] = dtAux.Rows[i]["tiempo"].ToString();
                    dw["Pv_Actividad"] = dtAux.Rows[i]["actividad"].ToString();
                    dw["Pv_Direccion"] = dtAux.Rows[i]["direccion"].ToString();
                    dw["Pv_Telefono"] = dtAux.Rows[i]["telefono"].ToString();

                    dw["Pv_Codigo_Sector"] = dtAux.Rows[i]["sector"].ToString();
                    dw["Pv_Codigo_SubSector"] = dtAux.Rows[i]["subsector"].ToString();
                    dw["Pv_Codigo_industria1"] = dtAux.Rows[i]["industria"].ToString();

                    dw["Pv_Cargo"] = dtAux.Rows[i]["cargo"].ToString();
                    dw["Pv_FechaIngresoTrab"] = Convert.ToDateTime(dtAux.Rows[i]["fechaingreso"].ToString()).ToString("dd/MM/yyyy");
                    dw["Pv_RazonSocial"] = dtAux.Rows[i]["razonsocial"].ToString();
                    dw["Pv_TipoTiempo"] = dtAux.Rows[i]["tipotiempo"].ToString();
                    dw["Pv_Observaciones"] = dtAux.Rows[i]["observaciones"].ToString();
                    dt.Rows.Add(dw);
                }
            dtG.Tables.Add(dt);

            dt = new DataTable("trabajo_secu");
            dt.Columns.Add("Pv_TiempoActTrabajo");
            dt.Columns.Add("Pv_Actividad");
            dt.Columns.Add("Pv_Direccion");
            dt.Columns.Add("Pv_Telefono");
            dt.Columns.Add("Pv_Cargo");
            dt.Columns.Add("Pv_RazonSocial");
            dt.Columns.Add("Pv_TipoTiempo");
            dt.Columns.Add("Pv_Observaciones");
            dt.Columns.Add("Pv_FechaIngresoTrab");
            dtAux = (DataTable)ViewState["actividadAS"];
            if (dtAux != null)
                for (int i = 0; i < dtAux.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();
                    dw["Pv_TiempoActTrabajo"] = dtAux.Rows[i]["tiempo"].ToString();
                    dw["Pv_Actividad"] = dtAux.Rows[i]["actividad"].ToString();
                    dw["Pv_Direccion"] = dtAux.Rows[i]["direccion"].ToString();
                    dw["Pv_Telefono"] = dtAux.Rows[i]["telefono"].ToString();
                    dw["Pv_Cargo"] = dtAux.Rows[i]["cargo"].ToString();
                    dw["Pv_RazonSocial"] = dtAux.Rows[i]["razonsocial"].ToString();
                    dw["Pv_TipoTiempo"] = dtAux.Rows[i]["tipotiempo"].ToString();
                    dw["Pv_Observaciones"] = dtAux.Rows[i]["observaciones"].ToString();
                    dw["Pv_FechaIngresoTrab"] = dtAux.Rows[i]["fechaingreso"].ToString();
                    dt.Rows.Add(dw);
                }
            dtG.Tables.Add(dt);


            dt = new DataTable("bienes_gar");
            dt.Columns.Add("Pv_Codigo_Principal");
            dt.Columns.Add("Pv_Codigo_Bien");
            dt.Columns.Add("Pv_Descripcion");
            dt.Columns.Add("Pv_Avaluo");
            dt.Columns.Add("Pv_Prohibido");
            dt.Columns.Add("Pv_Prendado");
            dt.Columns.Add("Pv_Hipotecado");
            dt.Columns.Add("Pv_Num_Credito");
            dt.Columns.Add("Pv_Observaciones");
            dtAux = (DataTable)ViewState["BienG"];
            if (dtAux != null)
                for (int i = 0; i < dtAux.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();
                    dw["Pv_Codigo_Principal"] = dtAux.Rows[i]["codigobienprincipal"].ToString();
                    dw["Pv_Codigo_Bien"] = dtAux.Rows[i]["codigobien"].ToString();
                    dw["Pv_Descripcion"] = dtAux.Rows[i]["bien"].ToString();
                    dw["Pv_Avaluo"] = dtAux.Rows[i]["avaluo"].ToString();
                    dw["Pv_Prohibido"] = "N";
                    dw["Pv_Prendado"] = "N";
                    dw["Pv_Hipotecado"] = "N";
                    dw["Pv_Num_Credito"] = lblCodigoCredito.Text;
                    dw["Pv_Observaciones"] = dtAux.Rows[i]["observacion"].ToString();
                    dt.Rows.Add(dw);
                }
            dtG.Tables.Add(dt);


            dt = new DataTable("direcciones_conyu");
            dt.Columns.Add("Pv_Cony_Gara_Lugar_Dir");
            dt.Columns.Add("pv_Cony_Gara_Calle_Prin");
            dt.Columns.Add("Pv_Cony_Gara_Calle_Secu");
            dt.Columns.Add("Pv_Cony_Gara_Numerocasa");
            dt.Columns.Add("Pv_Cony_Gara_Sector");
            dt.Columns.Add("Pv_Cony_Gara_Telefonos");
            dt.Columns.Add("Pv_Codigo_Residencia");
            dt.Columns.Add("Pv_Fecha_Ingreso");
            dt.Columns.Add("Pv_Tiempo_Residencia");
            dt.Columns.Add("Pv_Tipo_Tiempo");

            if (cmbEstadoCivil.SelectedValue == "1" || cmbEstadoCivil.SelectedValue == "5")
            {
                dtAux = (DataTable)ViewState["direccionesConyuge"];
                if (dtAux != null)
                    for (int i = 0; i < dtAux.Rows.Count; i++)
                    {
                        if (dtAux.Rows[i]["direccion"].ToString().Trim().Length > 0 && dtAux.Rows[i]["calleprincipal"].ToString().Trim().Length > 0 &&
                            dtAux.Rows[i]["callesegundaria"].ToString().Trim().Length > 0 && dtAux.Rows[i]["numero"].ToString().Trim().Length > 0 &&
                            dtAux.Rows[i]["sector"].ToString().Trim().Length > 0 &&
                            dtAux.Rows[i]["residencia"].ToString().Trim().Length > 0 && dtAux.Rows[i]["fechaingreso"].ToString().Trim().Length > 0 &&
                            dtAux.Rows[i]["tiempo"].ToString().Trim().Length > 0 && dtAux.Rows[i]["tipotiempo"].ToString().Trim().Length > 0
                            )
                        {
                            DataRow dw = dt.NewRow();
                            dw["Pv_Cony_Gara_Lugar_Dir"] = dtAux.Rows[i]["direccion"].ToString();
                            dw["pv_Cony_Gara_Calle_Prin"] = dtAux.Rows[i]["calleprincipal"].ToString();
                            dw["Pv_Cony_Gara_Calle_Secu"] = dtAux.Rows[i]["callesegundaria"].ToString();
                            dw["Pv_Cony_Gara_Numerocasa"] = dtAux.Rows[i]["numero"].ToString();
                            dw["Pv_Cony_Gara_Sector"] = dtAux.Rows[i]["sector"].ToString();
                            dw["Pv_Cony_Gara_Telefonos"] = dtAux.Rows[i]["telefonos"].ToString();
                            dw["Pv_Codigo_Residencia"] = dtAux.Rows[i]["residencia"].ToString();
                            dw["Pv_Fecha_Ingreso"] = dtAux.Rows[i]["fechaingreso"].ToString();
                            dw["Pv_Tiempo_Residencia"] = dtAux.Rows[i]["tiempo"].ToString();
                            dw["Pv_Tipo_Tiempo"] = dtAux.Rows[i]["tipotiempo"].ToString();
                            dt.Rows.Add(dw);
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("Tiene que actualizar la información del conyuge en el modulo de personas.");
                            return;
                        }
                    }
            }

            dtG.Tables.Add(dt);

            if (grdDirecciones.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe la dirección del garante, por favor actualizar en el modulo de PERSONA");
                return;
            }

            if (txtActividadGar.Text.Length == 0 || txtCodigoActividad.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la actividad economica del garante, por favor actualizar en el modulo de PERSONA");
                return;
            }

            //DateTime sFechaNaci = Convert.ToDateTime(txtFechaNacimiento.CalendarDateString);
            string sPVError;
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_GRABA_DATOS_GARANTES(lblCodigoSocio.Text, txtNumId.Text,
                        ((objUsario)Session["usuarios"]).SCodigoEmp, optSexo.SelectedValue.ToString(), txtCodigoProfecion.Text, txtCodigoActividad.Text,
                        txtCodigoInstrucion.Text, txtCodigoLugarNac.Text, txtFechaNacimiento.Text, optTipoId.SelectedValue.ToString(), txtNumId.Text, txtNombresGarantes.Text,
                        txtApellidosGarantes.Text, cmbEstadoCivil.SelectedValue.ToString(), txtIngresos.Text, "1",
                        optSexoConyuge.SelectedValue.ToString(), txtCodigoProfecionConyu.Text, txtCodigoActividadConyuge.Text, txtCodigoActividadConyuge.Text, txtCodigoActividadConyuge.Text, txtCodigoNivelInstrucionConyuge.Text,
                        txtCodigoLugarNaciConyu.Text, txtFechaNacimientoConyu.Text, optTipoIdConyuge.SelectedValue.ToString(), txtNumeroIdConyuge.Text, txtNombresConyuge.Text,
                        txtApellidosConyuge.Text, txtIngresosConyuge.Text, txtLugarTrabajoConyuge.Text, dtG, txtCodigoSocio.Text, out sPVError, out sError))
            {
                if (sPVError.Trim().Length > 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS GARANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR DATOS GARANTES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                    OKMessageBox1.ShowMessage("Se Grabo Satisfactoriamente");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR DATOS GARANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR DATOS GARANTES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR DATOS GARANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR DATOS GARANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void lnkLug_Click(object sender, EventArgs e)
    {
        IframeDS.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtenderDS.OnCancelScript = "CancelarLG()";
        ModalPopupExtenderDS.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtenderDS.Show();
    }
    protected void lnkDireccion_Click(object sender, EventArgs e)
    {
        IframeDS.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hddDireccion&nombre=hddDireccionNombre");
        ModalPopupExtenderDS.OnCancelScript = "CancelarLG()";
        ModalPopupExtenderDS.OnOkScript = "NewExpanseOkayLG('DIRGAR')";
        ModalPopupExtenderDS.Show();
    }

    protected void lnkLugConyu_Click(object sender, EventArgs e)
    {
        IframeDS.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLConyu&nombre=hidNomLConyu");
        ModalPopupExtenderDS.OnCancelScript = "CancelarLG()";
        ModalPopupExtenderDS.OnOkScript = "NewExpanseOkayLG('CONY')";
        ModalPopupExtenderDS.Show();
    }
    protected void lnkDireccionConyu_Click(object sender, EventArgs e)
    {
        IframeDS.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=Hidden1&nombre=Hidden2");
        ModalPopupExtenderDS.OnCancelScript = "CancelarLG()";
        ModalPopupExtenderDS.OnOkScript = "NewExpanseOkayLG('DIRGARCOYU')";
        ModalPopupExtenderDS.Show();
    }




    /***************************************************************************************************
     * *********************************CODIGO AGREGADO*************************************************/
    protected void ddlSecActi_TextChanged(object sender, EventArgs e)
    {
        //    txtCodSubActi.Text = ddlSecActi.SelectedValue;     
        //}
        //protected void txtCodSubActi_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ddlSecActi.Focus();
        //        ddlSecActi.SelectedValue = txtCodSubActi.Text;
        //    }
        //    catch { }
    }

    /*****************************************************************************************************/
    /*****************************************************************************************************/

    protected void cmbActividadConyuge_TextChanged(object sender, EventArgs e)
    {

    }


    protected void txtSubCodActConyugue_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //ddlActPriConyugue.Focus();
            //ddlActPriConyugue.SelectedValue = txtSubCodActConyugue.Text;
        }
        catch { }
    }


    protected void cmbEstadoCivil_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbEstadoCivil.SelectedValue == "2" || cmbEstadoCivil.SelectedValue == "3" || cmbEstadoCivil.SelectedValue == "4")
        {
            AccordionPane5.Visible = false;
            AccordionPane6.Visible = false;
        }
        else
        {
            AccordionPane5.Visible = true;
            AccordionPane6.Visible = true;
        }
    }
    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        cmdCargaSocio_Click(null, null);
    }
    protected void brnSector_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "1";
        ModalPopupExtender7.Show();
    }
    protected void btnSector_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt = (new clsInformacion(objGen)).CargarDatosP_SECTORES(txtFiltro.Text, out sError);
            grdSectores.DataSource = dt.Tables[0];
            grdSectores.DataBind();
        }

        ModalPopupExtender7.Show();
    }
    protected void grdSectores_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (lblbandera.Text == "1")
            {
                grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

                txtCodigoActividad.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                txtActividadGar.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                //DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoActividad.Text, out sError);
                //cmbTrabPrinSubSector.DataValueField = "codigo";
                //cmbTrabPrinSubSector.DataTextField = "descripcion";
                //cmbTrabPrinSubSector.DataSource = dt.Tables[0];
                //cmbTrabPrinSubSector.DataBind();
                //cmbTrabPrinSubSector_SelectedIndexChanged(null, null);
            }
            else
            {
                if (lblbandera.Text == "2")
                {
                    grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
                    txtCodSubActi.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                    txtDescSectorTrab.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                    //DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtTrabSecCodSector.Text, out sError);
                    //cmbTrabSecSubSector.DataValueField = "codigo";
                    //cmbTrabSecSubSector.DataTextField = "descripcion";
                    //cmbTrabSecSubSector.DataSource = dt.Tables[0];
                    //cmbTrabSecSubSector.DataBind();
                    //cmbTrabSecSubSector_SelectedIndexChanged(null, null);

                }
                else
                {
                    grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
                    txtCodigoActividadConyuge.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
                    txtDescSectorConyu.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

                }

            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SECTOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SECTOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


    }

    protected void btnSectorTrab_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt = (new clsInformacion(objGen)).CargarDatosP_SECTORES(txtFiltro.Text, out sError);
            grdSectores.DataSource = dt.Tables[0];
            grdSectores.DataBind();
        }

        ModalPopupExtender7.Show();
    }
    protected void btnSectorTrabajo_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "2";
        ModalPopupExtender7.Show();
    }

    private void recuperaSector()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
        //                                                              + "from CONF_ACTIV_ECO_SOCIO "
        //                                                              + "where trim(codigo) = '" + txtCodigoActividad.Text + "'", out sError));
        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion " +
                                                                    "from vimacoop.sifv_actividades_economicas " +
                                                                    "where trim(codigo) = '" + txtCodigoActividad.Text + "'", out sError));
        txtActividadGar.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();


    }
    private void recuperaSector2()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
        //                                                              + "from CONF_ACTIV_ECO_SOCIO "
        //                                                              + "where trim(codigo) = '" + txtCodigoActividadConyuge.Text + "'", out sError));
        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion " +
                                                                    "from vimacoop.sifv_actividades_economicas " +
                                                                    "where trim(codigo) = '" + txtCodigoActividadConyuge.Text + "'", out sError));

        if (dsec.Tables[0].Rows.Count > 0)
        {
            txtDescSectorConyu.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
        }


    }
    private void recuperaSector3()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
        //                                                              + "from CONF_ACTIV_ECO_SOCIO "
        //                                                              + "where trim(codigo) = '" + txtCodigoSectorConyu.Text + "'", out sError));
        //if (dsec.Tables[0].Rows.Count > 0)
        //{
        //    txtProfesionConyuge.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
        //}

        //DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoSectorConyu.Text, out sError);
        //cmbSubSectorConyu.DataValueField = "codigo";
        //cmbSubSectorConyu.DataTextField = "descripcion";
        //cmbSubSectorConyu.DataSource = dt.Tables[0];
        //cmbSubSectorConyu.DataBind();
        //cmbSubSectorConyu_SelectedIndexChanged(null, null);


    }

    protected void brnSectorCony_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "3";
        ModalPopupExtender7.Show();
    }

    private void DatosRegistroCivil(string sNumeroCedula, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(sNumeroCedula, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtApellidosGarantes.Text = ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                    txtNombresGarantes.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR DATOS REGISTRO CIVIL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS REGISTRO CIVIL";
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

            sEtiqueta = "Exception :CARGAR DATOS REGISTRO CIVIL";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del Registro Civil..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void txtNumId_TextChanged(object sender, EventArgs e)
    {
        string sMensajesGarantes, sContinua;
        string sMensajeError = "", sEtiqueta, sPV_Error, sCodigoInstitucion, sCodigoAgencia, sCodigoUsuario, sContrasena, sExiste;
        string sCalle, sCodigoError, sCondicionCedula, sConyuge, sDomicilio, sEstadoCivil, sFechaCedulacion,
                sFechaFallecimiento, sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento,
                sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                sNombrePadre, sNUmeroCasa, sProfesion, sSexo, sErrorCapa, sMensajeConsulta;
        byte[] sFirma, sFoto;



        DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtNumId.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
        if (sError.Length == 0)
        {
            if (sPV_Error.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VERIFICA REGISTRO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VERIFICA REGISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (sExiste == "S")
            {
                //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                DatosRegistroCivil(txtNumId.Text, out sMensajeError, out sEtiqueta);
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
                DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        sCodigoInstitucion = ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString();
                        sCodigoAgencia = ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                        sCodigoUsuario = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                        sContrasena = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  DATOS REGISTRO CIVIL");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  DATOS REGISTRO CIVIL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                (new clsRegistroCivil()).BusquedaPorCedula(sCodigoInstitucion, sCodigoAgencia, sCodigoUsuario,
                                                           sContrasena, txtNumId.Text,
                                                            out sCalle, out sCodigoError, out sCondicionCedula, out sConyuge,
                                                            out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                            out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                            out sFirma, out sFoto, out sInstruccion, out sLugarNacimiento,
                                                            out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                            out sNombrePadre, out sNUmeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                if (sErrorCapa.Length == 0)
                {
                    if (sCodigoError == "000")
                    {
                        if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                              txtNumId.Text, "", sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                              sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                              sCalle, sNUmeroCasa, sCondicionCedula, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFoto,
                                                                                                              out sPV_Error, out sError))
                        {
                            if (sPV_Error.Length == 0)
                            {
                                //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                DatosRegistroCivil(txtNumId.Text, out sMensajeError, out sEtiqueta);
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
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL");
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                                }
                            }
                        }
                        else
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS REGISTRO CIVIL");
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
                        // OKMessageBox1.ShowMessage(sErrorCapa, "Exception : CAPA clsRegistroCivil");
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAPA clsRegistroCivil", sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CAPA clsRegistroCivil");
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

            MensajesGarantes(txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text, txtNumId.Text, "", out sMensajesGarantes, out sContinua, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sMensajesGarantes.Length != 0)
                    OKMessageBox1.ShowMessage(sMensajesGarantes);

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICA REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICA REGISTRO CIVIL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    protected void openModalVinculados()
    {
        IframeVinculados.Attributes.Add("src", "PopupVinculado.aspx?codigoSocio=" + lblCodigoSocioGarante.Text + "&identificacion=" + txtNumId.Text + "&nombres=" + txtApellidosGarantes.Text + " " + txtNombresGarantes.Text + "&numcredito=" + lblCodigoCredito.Text);
        //ModalPopupVinculado.OnCancelScript = "CancelarDS()";
        //ModalPopupVinculado.OnOkScript = "NewExpanseOkayVinculados()";
        ModalPopupVinculado.Show();
    }
}
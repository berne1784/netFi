using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosRiesgos;
using System.Data;
using CapaDeValidacion;
using System.Diagnostics;
using CapaWebServicesREGCIVIL;
using CapaDeDatosActivosFijos;
using CapaWebService;
using System.Data.SqlClient;

public partial class Riesgos_ViculacionEmpleadoSocio : System.Web.UI.Page
{
    string Pverror;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje;
    string sCodigoOpcion = "ADM_VINCULACION_EMPL_SOCIO";
    const string CODIGO_OPCION = "ADM_VINCULACION_EMPL_SOCIO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            dtDatos.DetalleVinculadosDataTable dtDetalle = new dtDatos.DetalleVinculadosDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleVinculados.DataSource = dtDetalle;
            grdDetalleVinculados.DataBind();

            Parentesco(out sMensajeError, out sEtiqueta);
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

            if (((objUsario)Session["usuarios"]).SCodigoUser == "65")
                btnActualizarInfo.Visible = false;
            else
                btnActualizarInfo.Visible = false;

            TiposCargos(out sMensajeError, out sEtiqueta);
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

            ddlTipoCargo.Enabled = false;
            txtCodigoTipoCargo.Enabled = false;
            lnkEliminarVinculado.Visible = false;

            #region VINCULADOS RIESGOS
            chkCupoIndividual_CheckedChanged(null, null);
            lnkActualizaCupo.Visible = false;
            #endregion
        }

    }

    r2d2 r = new r2d2();

    public void TiposCargos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("13", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlTipoCargo.DataSource = ds.Tables[0];
                    ddlTipoCargo.DataTextField = "DESCRIPCION_CAMPO";
                    ddlTipoCargo.DataValueField = "CODIGO_CAMPO";
                    ddlTipoCargo.DataBind();

                    ddlTipoCargo_SelectedIndexChanged(null, null);
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR TIPOS CARGOS";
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

            sEtiqueta = "Exception :  CARGAR TIPOS CARGOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar los tipos de cargo." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    public void DatosSocio(string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_ERROR = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRiesgos((objGeneral)Session["servidor"])).BuscaDatosSocio(sCodigoSocio,out sPV_ERROR, out sError);
            if (sError.Length == 0)
            {
                if (sPV_ERROR.Length == 0)
                {
                    txtCodSocio.Text = txtCodigoSocio.Text;
                    txtNombSocio.Text = ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                    txtCedulaSocio.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    chkVinculado.Checked = ds.Tables[0].Rows[0]["ES_VINCULADO"].ToString() == "S" ? true : false;

                    if (ds.Tables[0].Rows[0]["ES_VINCULADO"].ToString() == "S")
                    {
                        if (ds.Tables[0].Rows[0]["existe_vinculado"].ToString() == "1")
                        {
                            chkVinculado.Checked = true;
                            chkVinculado_CheckedChanged(null, null);
                            lblVinculacionNuevo.Text = "N";
                        }
                    }

                    if (chkVinculado.Checked == true)
                    {
                        ddlTipoCargo.SelectedValue = ds.Tables[0].Rows[0]["tipo_cargo_vin"].ToString();
                        ddlTipoCargo_SelectedIndexChanged(null, null);

                        lnkEliminarVinculado.Visible = true;
                        lnkActualizaCupo.Visible = true;
                    }
                    else
                    {
                        lnkEliminarVinculado.Visible = false;
                        lnkActualizaCupo.Visible = false;
                    }

                    #region VINCULADOS RIESGOS
                    chkCupoIndividual.Checked = ds.Tables[0].Rows[0]["tiene_cupo_credito_individual"].ToString() == "S" ? true : false;
                    chkCupoIndividual_CheckedChanged(null, null);
                    if (ds.Tables[0].Rows[0]["valor_cupo_credito_individual"].ToString().Trim().Length != 0)
                        txtValorCupo.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_cupo_credito_individual"].ToString()).ToString("#####0.00");
                    #endregion
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS SOCIO";
                    sMensajeError = sPV_ERROR;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS SOCIO";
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

            sEtiqueta = "Exception :  DATOS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sPvError = "";

        try
        {
            if (txtCedulaSocio.Text.Length == 0 || txtCodSocio.Text.Length==0)
            {
                OKMessageBox1.ShowMessage("No existe la información del socio...");
                return;
            }

            if ((new clsRiesgos((objGeneral)Session["servidor"])).EliminaEmpSocioVinculado("ET", ((objUsario)Session["usuarios"]).SCodigoUser, txtCedulaSocio.Text, "", "0", "","",
                                                              "", txtCodSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, txtObservaciones.Text, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los datos se eliminaron exitosamente...");
                    CargarVinculados();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR VINCULADOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR VINCULADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR VINCULADOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        DataSet dsDatos = null;
        string sMensaje = "", sPvError = "", sMensajeError, sEtiqueta;

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from CRED_FAMILIA_EMPLEADOS order by nombre_empleado", out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO VINCULADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                (new clsDatosRegistroCivil()).DatosRegistroCivil((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString(), "", "N", out dsDatos, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    DataTable dt = new DataTable("VINCULADOS");

                    dt.Columns.Add("cedula_empleado");
                    dt.Columns.Add("nombre_empleado");
                    dt.Columns.Add("codigo_parentesco");
                    dt.Columns.Add("nom_familiar_empl");
                    dt.Columns.Add("ced_familiar_empl");

                    DataRow dw = dt.NewRow();

                    dw["cedula_empleado"] = ds.Tables[0].Rows[i]["CEDULA_EMPLEADO"].ToString();
                    dw["nombre_empleado"] = ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString();
                    dw["codigo_parentesco"] = ds.Tables[0].Rows[i]["CODIGO_PARENTESCO"].ToString();
                    dw["nom_familiar_empl"] = dsDatos.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + dsDatos.Tables[0].Rows[0]["APELLIDO_MAT"].ToString() + " " +
                                              dsDatos.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + dsDatos.Tables[0].Rows[0]["NOMBRE2"].ToString();
                    dw["ced_familiar_empl"] = ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString();


                    dt.Rows.Add(dw);

                    if ((new clsRiesgos((objGeneral)Session["servidor"])).GuardaEmpSocioVinculado("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(),
                                                              ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "",
                                                              dt, txtCedulaSocio.Text, ddlTipoCargo.SelectedValue, chkVinculado.Checked == true ? "S" : "N", lblVinculacionNuevo.Text, chkCupoIndividual.Checked == true ? "S" : "N",
                                                              txtValorCupo.Text.Length == 0 ? "0" : txtValorCupo.Text, out sPvError, out sError))
                    {
                        if (sPvError.Length != 0)
                        {
                            sMensaje = sMensaje + "Empleado: " + ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString() +
                                                  " Familiar: " + ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString() + " " +
                                                       ds.Tables[0].Rows[i]["NOM_FAMILIAR_EMPL"].ToString() + " " + sPvError + " <br> ";

                            (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"],
                                                  sCodigoOpcion, "VinculacionEmpleadoSocio", "MENSAJE BD: GUARDAR VINCULADOS ACTUALIZACION",
                                                  "Empleado: " + ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString() +
                                                  " Familiar: " + ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString() + " " +
                                                       ds.Tables[0].Rows[i]["NOM_FAMILIAR_EMPL"].ToString() + " " + sPvError + " <br> ", out sMensajeError, out sEtiqueta);
                        }
                    }
                    else
                    {
                        sMensaje = sMensaje + "Empleado: " + ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString() +
                                              " Familiar: " + ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString() + " " +
                                                   ds.Tables[0].Rows[i]["NOM_FAMILIAR_EMPL"].ToString() + " " + sError + " <br> ";

                        (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"],
                                                  sCodigoOpcion, "VinculacionEmpleadoSocio", "ERROR BD: GUARDAR VINCULADOS ACTUALIZACION",
                                                  "Empleado: " + ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString() +
                                                  " Familiar: " + ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString() + " " +
                                                   ds.Tables[0].Rows[i]["NOM_FAMILIAR_EMPL"].ToString() + " " + sError + " <br> ", out sMensajeError, out sEtiqueta);
                    }
                }
                else
                {
                    sMensaje = sMensaje + "Empleado: " + ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString() +
                                          " Familiar: " + ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString() + " " +
                                              ds.Tables[0].Rows[i]["NOM_FAMILIAR_EMPL"].ToString() + " " + sMensajeError + "<br>";

                    (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"],
                                                  sCodigoOpcion, "VinculacionEmpleadoSocio", "MENSAJE REGISTRO CIVIL",
                                                  "Empleado: " + ds.Tables[0].Rows[i]["NOMBRE_EMPLEADO"].ToString() +
                                                  " Familiar: " + ds.Tables[0].Rows[i]["CED_FAMILIAR_EMPL"].ToString() + " " +
                                                  ds.Tables[0].Rows[i]["NOM_FAMILIAR_EMPL"].ToString() + " " + sMensajeError + "<br>", out sMensajeError, out sEtiqueta);
                }
            }

            if (sMensaje.Length == 0)
                OKMessageBox1.ShowMessage("El proceso de actualización ha terminado...");
            else
                OKMessageBox1.ShowMessage("El proceso de actualización ha terminado, pero las siguientes registro no se actualizaron." + "<br>" +
                                          sMensaje);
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

   
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ACTUALIZAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ACTUALIZAR INFORMACIÓN");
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
        string sPvError = "";

        try
        {
            DataTable dt = new DataTable("Datos");

            dt.Columns.Add("cedula_empleado");
            dt.Columns.Add("nombre_empleado");
            dt.Columns.Add("codigo_parentesco");
            dt.Columns.Add("nom_familiar_empl");
            dt.Columns.Add("ced_familiar_empl");

            DataRow dw = dt.NewRow();
            dw["cedula_empleado"] = txtCedulaSocio.Text;
            dw["nombre_empleado"] = txtNombSocio.Text;
            dw["codigo_parentesco"] = "0";
            dw["nom_familiar_empl"] = "";
            dw["ced_familiar_empl"] = "";

            dt.Rows.Add(dw);

            if ((new clsRiesgos((objGeneral)Session["servidor"])).GuardaEmpSocioVinculado("RESTABLECER", ((objUsario)Session["usuarios"]).SCodigoUser, txtCodSocio.Text,
                                                             ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "",
                                                             dt, txtCedulaSocio.Text, ddlTipoCargo.SelectedValue,
                                                             "N", lblVinculacionNuevo.Text, chkCupoIndividual.Checked == true ? "S" : "N",
                                                              txtValorCupo.Text.Length == 0 ? "0" : txtValorCupo.Text, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    CargarVinculados();
                    OKMessageBox1.ShowMessage("Los datos se restablecieron exitosamente.");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REESTABLECER VINCULADOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REESTABLECER VINCULADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REESTABLECER VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REESTABLECER VINCULADOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REESTABLECER VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REESTABLECER VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void Parentesco(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_PARENTESCO(out sError);
            if (sError.Length == 0)
            {
                ddlParentesco.DataValueField = "codigo_parentesco";
                ddlParentesco.DataTextField = "descripcion";
                ddlParentesco.DataSource = ds.Tables[0];
                ddlParentesco.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS PARENTESCO";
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

            sEtiqueta = "Exception :  DATOS PARENTESCO";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos de parentesco..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblGrillaEstado.Text.Equals("MODIFICA"))
            {
                int rowNum = Convert.ToInt32(lblGrilla.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalle"];
                //dtdetalle.Rows[rowNum]["CODIGOSOCIO"] = txtCodSocio.Text;
                dtdetalle.Rows[rowNum]["cedula_empleado"] = txtCedulaSocio.Text;
                dtdetalle.Rows[rowNum]["nombre_empleado"] = txtNombSocio.Text;
                dtdetalle.Rows[rowNum]["nom_familiar_empl"] = txtNombFamiliar.Text;
                dtdetalle.Rows[rowNum]["ced_familiar_empl"] = txtCedulaFamiliar.Text;
                dtdetalle.Rows[rowNum]["codigo_parentesco"] = ddlParentesco.SelectedValue;
                dtdetalle.Rows[rowNum]["parentesco"] = ddlParentesco.SelectedItem.ToString();
                ViewState["detalle"] = dtdetalle;

                grdDetalleVinculados.DataSource = dtdetalle;
                grdDetalleVinculados.DataBind();

                //txtCodSocio.Text = "";
                //txtCedulaSocio.Text = "";
                txtNombFamiliar.Text = "";
                txtCedulaFamiliar.Text = "";
                ddlParentesco.SelectedIndex = 0;
                //txtNombSocio.Text = "";
                lblGrillaEstado.Text = "NUEVO";
                //cmdConsultaVinculados.Visible = false;
            }
            else
            {
                for (int i = 0; i < grdDetalleVinculados.Rows.Count; i++)
                {
                    if (((Label)grdDetalleVinculados.Rows[i].FindControl("lblCedulaFamiliar")).Text == txtCedulaFamiliar.Text)
                    {
                        OKMessageBox1.ShowMessage("El familiar que desea ingresar ya se encuentra en el listado de viculados...");
                        return;
                    }
                }


                string sMensajeError;
                string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaFamiliar.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CÉDULA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CÉDULA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                if (txtCodSocio.Text.Trim().Length > 0 && txtCedulaSocio.Text.Trim().Length > 0 && txtNombFamiliar.Text.Trim().Length > 0 && txtCedulaFamiliar.Text.Trim().Length > 0 && ddlParentesco.SelectedItem.ToString().Trim().Length > 0)
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalle"];
                    int iCot = dtDetalle.Rows.Count + 1;
                    dtDetalle.Rows.Add(txtCedulaSocio.Text,
                                       txtNombSocio.Text,
                                       txtCedulaFamiliar.Text,
                                       txtNombFamiliar.Text,
                                       ddlParentesco.SelectedValue,
                                       ddlParentesco.SelectedItem.ToString());
                    ViewState["detalle"] = dtDetalle;
                    grdDetalleVinculados.DataSource = dtDetalle;
                    grdDetalleVinculados.DataBind();
                    txtNombFamiliar.Text = "";
                    txtCedulaFamiliar.Text = "";
                    ddlParentesco.SelectedIndex = 0;
                    txtCodigoSocio.Text = "";
                    txtNombFamiliar.Focus();
                }

                else
                    lblMensaje.Text = "Verificar, Datos Mal Ingresados";
            }

            txtCodigoSocio.Focus();
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR PARENTESCO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR PARENTESCO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdBuscaSocio_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            /*r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dti;

            dti = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

            txtCodSocio.Text = txtCodigoSocio.Text;
            txtNombSocio.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString();
            txtCedulaSocio.Text = dti.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            */

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            DatosSocio(txtCodigoSocio.Text, out sMensajeError, out sEtiqueta);
            if(sMensajeError.Length!=0)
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDetalleVinculados_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalleVinculados.EditIndex = -1;
        grdDetalleVinculados.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleVinculados.DataBind();
    }

    protected void grdDetalleVinculados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            //DataTable dtDetalle = (DataTable)ViewState["detalle"];
            lblGrilla.Text = rowNum.ToString();

            lblGrillaEstado.Text = "MODIFICA";
            //txtCodSocio.Text = dtDetalle.Rows[rowNum]["CODIGOSOCIO"].ToString();
            txtCedulaSocio.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCedulaSocio")).Text;
            txtNombSocio.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblNombEmpleado")).Text;
            txtNombFamiliar.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblNombFamiliar")).Text;
            txtCedulaFamiliar.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCedulaFamiliar")).Text;
            ddlParentesco.SelectedValue = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblParentesco")).Text;
            

            //ViewState["detalle"] = dtDetalle;
           // cmdConsultaVinculados.Visible = true;
        }

    }

    protected void grdDetalleVinculados_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        int rowNum = e.RowIndex;
        string sObservacionesElimina = "";
        lblCedulaSocio.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCedulaSocio")).Text;
        lblCedulaFamiliar.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCedulaFamiliar")).Text;

        sObservacionesElimina = ((TextBox)grdDetalleVinculados.Rows[rowNum].FindControl("txtGRDObservacionEliminar")).Text;

        if (sObservacionesElimina.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
            return;
        }

        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        dtDetalle.Rows.RemoveAt(rowNum);
        ViewState["detalle"] = dtDetalle;
        grdDetalleVinculados.DataSource = dtDetalle;
        grdDetalleVinculados.DataBind();

        string sAccion = "ELIMINAR";
        string sPvError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if ((new clsRiesgos((objGeneral)Session["servidor"])).EliminaEmpSocioVinculado(sAccion,((objUsario)Session["usuarios"]).SCodigoUser, lblCedulaSocio.Text, "", "0","","", 
                                                              lblCedulaFamiliar.Text,txtCodSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, 
                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, sObservacionesElimina, out sPvError, out sError))
        {
            if (sPvError.Length == 0)
            {
                OKMessageBox1.ShowMessage("Registro Eliminado...");
                CargarVinculados();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR REGISTRO", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR REGISTRO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR REGISTRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR REGISTRO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        lblGrillaEstado.Text = "";

    }

    protected void grdDetalleVinculados_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalleVinculados.EditIndex = e.NewEditIndex;
        grdDetalleVinculados.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleVinculados.DataBind();
    }

    protected void grdDetalleVinculados_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = (DataTable)Session["TaskTable"];

        //Update the values.
        GridViewRow row = grdDetalleVinculados.Rows[e.RowIndex];
        dt.Rows[row.DataItemIndex]["cantidad"] = ((TextBox)(row.Cells[2].Controls[0])).Text;
        dt.Rows[row.DataItemIndex]["precio"] = ((TextBox)(row.Cells[4].Controls[0])).Text;
        dt.Rows[row.DataItemIndex]["descuento"] = ((CheckBox)(row.Cells[5].Controls[0])).Checked;

        //Reset the edit index.
        grdDetalleVinculados.EditIndex = -1;

        DataTable dtDetalle = (DataTable)ViewState["detalle"];
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        cmdBuscaSocio_Click(null, null);
        CargarVinculados();
        txtNombFamiliar.Focus();
    }

    private void CargarVinculados()
    {
        try
        {
            if (txtCedulaSocio.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsRiesgos(objGen)).ConsultaVinculadosEmpl("C", txtCedulaSocio.Text, out Pverror, out sError);
                if (sError.Length == 0)
                {
                    if (Pverror.Length == 0)
                    {
                        dtDatos.DetalleVinculadosDataTable dtdetalle = new dtDatos.DetalleVinculadosDataTable();
                        dtdetalle.Merge(dt1.Tables[0], true, MissingSchemaAction.Ignore);
                        ViewState.Add("detalle", dtdetalle);
                        grdDetalleVinculados.DataSource = dtdetalle;
                        grdDetalleVinculados.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS VINCULADOS", Pverror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS VINCULADOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS VINCULADOS");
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
                OKMessageBox1.ShowMessage("No existe datos para busqueda..");
                // cmdConsultaVinculados.Visible = false;
                txtNombFamiliar.Focus();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdRegistraSocioVinculado_Click(object sender, EventArgs e)
    {
        string sAccion = "GRABAR";
        string sPvError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if (chkCupoIndividual.Checked == true)
        {
            if (txtValorCupo.Text.Length != 0)
            {
                if (Convert.ToDecimal(txtValorCupo.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("El cupo tiene que ser mayor a cero.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de cupo.");
                return;
            }
        }

        if ((new clsRiesgos((objGeneral)Session["servidor"])).GuardaEmpSocioVinculado(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodSocio.Text,
                                                              ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "",
                                                              (DataTable)ViewState["detalle"], txtCedulaSocio.Text, ddlTipoCargo.SelectedValue,
                                                              chkVinculado.Checked == true ? "S" : "N", lblVinculacionNuevo.Text, chkCupoIndividual.Checked == true ? "S" : "N",
                                                              txtValorCupo.Text.Length == 0 ? "0" : txtValorCupo.Text, out sPvError, out sError))

        {
            if (sPvError.Length == 0)
            {
                cmdBuscaSocio_Click(null, null);
                CargarVinculados();
                OKMessageBox1.ShowMessage("La información se guardó exitosamente...");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR VINCULADOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR VINCULADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void cmdConsultaVinculados_Click(object sender, EventArgs e)
    {
        if (txtCedulaSocio.Text.Length != 0)
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsRiesgos(objGen)).ConsultaVinculadosEmpl("C", txtCedulaSocio.Text, out Pverror, out sError);
            DataTable dtdetalle = (DataTable)ViewState["detalle"];
            dtdetalle = dt1.Tables[0];
            ViewState["detalle"] = dtdetalle;
            grdDetalleVinculados.DataSource = dtdetalle;
            grdDetalleVinculados.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("No existe datos para busqueda..");
            //cmdConsultaVinculados.Visible = false;
            
            txtNombFamiliar.Focus();
        }
    }

    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Riesgos/ViculacionEmpleadoSocio.aspx");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (txtObservaciones.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la observación.");
            return;
        }

        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar todos los vinculados del socio?");
    }

    protected void btnActualizarInfo_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta seguro de actualizar la información de los familiares?");
    }

    protected void ddlTipoCargo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoCargo.Text = ddlTipoCargo.SelectedValue;
    }

    protected void chkVinculado_CheckedChanged(object sender, EventArgs e)
    {
        ddlTipoCargo.SelectedIndex = 0;
        ddlTipoCargo_SelectedIndexChanged(null, null);

        if (chkVinculado.Checked == true)
            ddlTipoCargo.Enabled = true;
        else
            ddlTipoCargo.Enabled = false;

        if (chkVinculado.Checked == true)
        {
            lblVinculacionNuevo.Text = "S";
        }
    }

    protected void lnkEliminarVinculado_Click(object sender, EventArgs e)
    {
        string sAccion = "ELIMINAR";
        string sPvError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataTable dt = new DataTable("Datos");

        dt.Columns.Add("codigo_socio");
        dt.Columns.Add("mcli_numero_id");
        dt.Columns.Add("tipo_cargo");
        dt.Columns.Add("tiene_cupoCred_Ind");
        dt.Columns.Add("ValorCupoCred_ind");

        DataRow dw = dt.NewRow();
        dw["codigo_socio"] = txtCodigoSocio.Text;
        dw["mcli_numero_id"] = txtCedulaSocio.Text;
        dw["tipo_cargo"] = ddlTipoCargo.SelectedValue;

        dw["tiene_cupoCred_Ind"] = chkCupoIndividual.Checked == true ? "S" : "N";
        dw["ValorCupoCred_ind"] = txtValorCupo.Text.Length == 0 ? "0" : txtValorCupo.Text;

        dt.Rows.Add(dw);

        try
        {
            if ((new clsRiesgos((objGeneral)Session["servidor"])).GuardarUsuariosVinculados(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Información se elimino exitosamente...");
                    cmdBuscaSocio_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnRestablecer_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("¿Esta seguro de restablecer la información del socio?");
    }
    protected void txtcedulaSocio_TextChanged(object sender, EventArgs e)
    {
        string ErrorCed;
        string MsgError, CodeError;
        Decimal sValorComision = 0;

        //lblValorPor.Text = lblAuxValorComision.Text;

        //ddlSocio.SelectedIndex = 0;
        //ddlSocio_SelectedIndexChanged(null, null);

        if (txtCedulaFamiliar.Text == "2222222222" || txtCedulaFamiliar.Text == "5555555555" || txtCedulaFamiliar.Text == "6666666666" || txtCedulaFamiliar.Text == "7777777777"
            || txtCedulaFamiliar.Text == "0000000000")
        {
            txtCedulaFamiliar.Text = null;
            OKMessageBox1.ShowMessage("Ingrese una cedula/RUC válido", "DATOS INCORRECTOS");
            return;
        }

        ValidaCedulaRUC(txtCedulaFamiliar.Text, out ErrorCed);
        if (ErrorCed.Length != 0)
        {
            OKMessageBox1.ShowMessage("Ingrese una cedula/RUC válido", "DATOS INCORRECTOS");
            return;
        }
        
    }
    public void ValidaCedulaRUC(string CedulaRUC, out string Error)
    {
        string spverr, sError;
        Error = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        if (CedulaRUC == "9999999999999")
        {
            return;
        }

        if (CedulaRUC.Length != 0)
        {
            if (CedulaRUC.Trim().Length <= 10)
            {
                try
                {
                    bool b = (new clsProcedimientosValidacion(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);
                    if (spverr.Trim().Length != 0)
                    {
                        Error = "MENSAJE BD : VALIDA CÉDULA <br>" + spverr;
                        return;
                    }

                    if (sError.Length != 0)
                    {
                        Error = "ERROR : VALIDA CÉDULA <br>" + sError;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Error = "Exception : VALIDA IDENTIFICACIÓN CEDULA <br>" + ex;
                    return;
                }
            }
            else
            {
                try
                {
                    //VALIDA RUC
                    bool b = (new clsCoopFunciones(objGen)).ValidaRUC_ID(CedulaRUC, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        Error = "MENSAJE BD : VALIDA RUC <br>" + spverr;
                        return;
                    }

                    if (sError.Length != 0)
                    {
                        Error = "ERROR : VALIDA RUC <br>" + sError;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Error = "Exception : VALIDA IDENTIFICACIÓN RUC<br>" + ex;
                    return;
                }
            }
        }
        else
        {
            Error = "Tiene que ingresar le Número de la Cédula...";
            return;
        }
    }

    #region VINCULADOS RIESGOS
    protected void chkCupoIndividual_CheckedChanged(object sender, EventArgs e)
    {
        txtValorCupo.Text = "0.00";
        txtValorCupo.Enabled = false;

        if (chkCupoIndividual.Checked == true)
            txtValorCupo.Enabled = true;

    }

    protected void lnkActualizaCupo_Click(object sender, EventArgs e)
    {
        string sPvError;

        try
        {
            if ((new clsRiesgos((objGeneral)Session["servidor"])).actualizaCupoVinculados("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                  txtCodigoSocio.Text, chkCupoIndividual.Checked == true ? "S" : "N", 
                                                                  txtValorCupo.Text.Length == 0 ? "0" : txtValorCupo.Text, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El cupo se actualizo exitosamente.");
                    cmdBuscaSocio_Click(null, null);
                    return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR CUPO", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR CUPO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR CUPO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR CUPO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR CUPO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR CUPO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion
}
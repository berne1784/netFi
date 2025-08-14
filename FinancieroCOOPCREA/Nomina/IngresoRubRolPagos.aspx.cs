using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosNomina;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_IngresoRubRolPagos : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensaje, sEtiqueta;

            TabContenedor1.ActiveTabIndex = 0;
            txtFechaTodos.CalendarDate = DateTime.Today;

            ListarTiposRoles(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
                return;
            }

            SecuenciaUnica();

            dsNominas.IngresoRubrosDataTable dtRubros = new dsNominas.IngresoRubrosDataTable();
            ViewState.Add("rubros", dtRubros);

            //ListarTiposEmpleados(out sMensaje, out sEtiqueta);
            //if (sMensaje.Length != 0)
            //{
            //    OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
            //    return;
            //}
        }
    }

    public void ListarTiposRoles(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTiposRoles(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdTipoRol.DataSource = ds.Tables[0];
                grdTipoRol.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO TIPO ROL";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO TIPO ROL";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void ListarTiposEmpleados(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTipoEmpleado(out sError);
            if (sError.Length == 0)
            {
                grdTipoEmpleado.DataSource = ds.Tables[0];
                grdTipoEmpleado.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR TIPO EMPLEADOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR TIPO EMPLEADOS";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    void SecuenciaUnica()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dttse;
            dttse = (new clsNomina(objGen)).CargarDatosSql("select seq_ing_rub_roles.nextval AS secuencia_unica from dual;", out sError);
            if (sError.Length == 0)
            {
                lblSecuencianUni.Text = dttse.Tables[0].Rows[0]["secuencia_unica"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : SECUENCIA UNICA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SECUENCIA UNICA");
        }
    }

    public void ListadoRolEmpl(string rol)
    {

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTiposRolEmp(rol, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                grdTipoEmpleado.DataSource = ds.Tables[0];
                grdTipoEmpleado.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error: ", sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Listar Rol Empleado");
        }
    }

    public void ListadoRubrosXRol(string rol)
    {

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarRubrosXTipoRol(rol, out sError);

            if (sError.Length == 0)
            {
                grdRubros.DataSource = ds.Tables[0];
                grdRubros.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error: ", sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Listar Rubros por Rol");
        }
    }

    void CargarConsultaValores()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).p_cons_datos_rubros_rol(((objUsario)Session["usuarios"]).SCodigoEmp,
                                lblCodTipoEmpl.Text, lblTipoRol.Text, lblCodRub.Text, lblFecUltRol.Text, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[2].Rows[0][0].ToString() == "ok")
                {
                    grdConsultaEmpleados.DataSource = ds.Tables[1];
                    grdConsultaEmpleados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(ds.Tables[2].Rows[0][0].ToString(), "MENSAJE BD : CONSULTA VALORES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CONSULTA VALORES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CONSULTA VALORES");
        }
    }

    protected void grdTipoRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTipoRol.Rows.Count; i++)
                    grdTipoRol.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string tipoRol = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblTipoRolGRDTIPOROL")).Text;

                lblFecUltRol.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblFechaGRDTIPOROL")).Text;

                lblTipoRol.Text = tipoRol;

                ListadoRolEmpl(tipoRol);

                TabContenedor1.ActiveTabIndex = 0;

                grdRubros.DataSource = null;
                grdRubros.DataBind();

                grdEmpleados.DataSource = null;
                grdEmpleados.DataBind();

                grdConsultaEmpleados.DataSource = null;
                grdConsultaEmpleados.DataBind();

                grdConsIngreDatos.DataSource = null;
                grdConsIngreDatos.DataBind();
                //ListadoRubrosXRol(tipoRol);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR TIPO DE ROL");
            }
        }
    }

    protected void grdTipoEmpleado_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdTipoEmpleado.Rows.Count; i++)
                    grdTipoEmpleado.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoEmpleado.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodTipoEmpl.Text = ((Label)grdTipoEmpleado.Rows[rowNum].FindControl("lblTipoEmpleasoGRDTIPOEMP")).Text;

                ListadoRubrosXRol(lblTipoRol.Text);

                grdEmpleados.DataSource = null;
                grdEmpleados.DataBind();

                grdConsultaEmpleados.DataSource = null;
                grdConsultaEmpleados.DataBind();

                grdConsIngreDatos.DataSource = null;
                grdConsIngreDatos.DataBind();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR TIPO DE EMPLEADO");
            }
        }
    }

    protected void grdRubros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString().Equals("seleccionar"))
        {
            try
            {
                for (int i = 0; i < grdRubros.Rows.Count; i++)
                    grdRubros.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRubros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


                string codRubro = ((Label)grdRubros.Rows[rowNum].FindControl("lblCodRubroGRDRubros")).Text;
                lblNombreRubro.Text = ((Label)grdRubros.Rows[rowNum].FindControl("lblDescripcionGRDRubros")).Text;

                lblCodRub.Text = codRubro;

                if (lblTipoRol.Text.Trim().Length > 0 && lblTipoRol.Text != "")
                {
                    if (lblCodTipoEmpl.Text.Trim().Length > 0 && lblCodTipoEmpl.Text != "")
                    {
                        try
                        {
                            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).p_cons_datos_rubros_rol(((objUsario)Session["usuarios"]).SCodigoEmp,
                                lblCodTipoEmpl.Text, lblTipoRol.Text, lblCodRub.Text, lblFecUltRol.Text, out sError);

                            if (sError.Trim().Length == 0)
                            {
                                if (ds.Tables[2].Rows[0][0].ToString() == "ok")
                                {
                                    grdEmpleados.DataSource = ds.Tables[0];
                                    grdEmpleados.DataBind();

                                    grdConsultaEmpleados.DataSource = ds.Tables[1];
                                    grdConsultaEmpleados.DataBind();
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(ds.Tables[2].Rows[0][0].ToString(), "Error: p_cons_datos_rubros_rol - c_errores");
                                }
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sError, " Error: p_cons_datos_rubros_rol");
                            }
                        }
                        catch (Exception ex)
                        {
                            OKMessageBox1.ShowMessage("" + ex, " Error: p_cons_datos_rubros_rol");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Debe seleccionar un tipo de empleado!");
                    }
                }

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR TIPO DE RUBRO");
            }
        }
    }

    public void CargarConsulta()
    {

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).p_cons_datos_rubros_rol(((objUsario)Session["usuarios"]).SCodigoEmp,
                                lblCodTipoEmpl.Text, lblTipoRol.Text, lblCodRub.Text, lblFecUltRol.Text, out sError);

            if (sError.Trim().Length == 0)
            {
                if (ds.Tables[2].Rows[0][0].ToString() == "ok")
                {
                    grdEmpleados.DataSource = ds.Tables[0];
                    grdEmpleados.DataBind();

                    grdConsultaEmpleados.DataSource = ds.Tables[1];
                    grdConsultaEmpleados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(ds.Tables[2].Rows[0][0].ToString(), "Error: p_cons_datos_rubros_rol - c_errores");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Error cargar consulta valores");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR CARGAR CONSULTA VALORES");
        }
    }

    public void grabar(GridView grd, string sCodEmp, string sNombres, string sValor, string sObservaciones, string sFecha, string numlinea, string sCodigoCredito)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string spverror = "";
        string smensaje = "";

        try
        {
            DataTable dtRubros = (DataTable)ViewState["rubros"];
            dtRubros.Clear();
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                dtRubros.Rows.Add(lblTipoRol.Text,
                                  lblCodTipoEmpl.Text,
                                  lblCodRub.Text,
                                  ((Label)grd.Rows[i].FindControl("" + sCodEmp + "")).Text,
                                  ((Label)grd.Rows[i].FindControl("" + sNombres + "")).Text,
                                  ((TextBox)grd.Rows[i].FindControl("" + sValor + "")).Text,
                                  ((TextBox)grd.Rows[i].FindControl("" + sObservaciones + "")).Text,
                                  ((TextBox)grd.Rows[i].FindControl("" + sFecha + "")).Text,
                                  ((Label)grd.Rows[i].FindControl("" + numlinea + "")).Text,
                                  ((Label)grd.Rows[i].FindControl("" + sCodigoCredito + "")).Text
                                  );
            }

            ViewState["rubros"] = dtRubros;

            bool grabar = true;

            for (int j = 0; j < dtRubros.Rows.Count; j++)
            {
                grabar = (new clsNomina(objGen)).p_graba_rubros_rol(lblTipoRol.Text,
                                                                    lblCodRub.Text,
                                                                    dtRubros.Rows[j]["codigo_empleado"].ToString(),
                                                                    dtRubros.Rows[j]["valor"].ToString(),
                                                                    dtRubros.Rows[j]["fecha"].ToString(),
                                                                    objUse.SCodigoUser,
                                                                    objUse.SNombreMaquina,
                                                                    objUse.SCodigoEmp,
                                                                    dtRubros.Rows[j]["observaciones"].ToString(),
                                                                    lblSecuencianUni.Text,
                                                                    dtRubros.Rows[j]["numero_linea"].ToString(),
                                                                    dtRubros.Rows[j]["codigo_credito"].ToString(),
                                                                    out spverror, out smensaje, out sError);

                if (!grabar || sError.Trim().Length != 0)
                {
                    j = dtRubros.Rows.Count;
                    OKMessageBox1.ShowMessage(sError, "ERROR GRABAR GRIDVIEW EMPLEADOS ");
                }

                if (spverror.Trim().Length != 0)
                {
                    j = dtRubros.Rows.Count;
                    OKMessageBox1.ShowMessage(spverror, "ERROR BD: GRABAR RUBROS ROL");
                }
            }

            if (grabar && sError.Trim().Length == 0 && spverror.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Datos guardados exitosamente...");
                SecuenciaUnica();
                CargarConsulta();
                txtValor.Text = "";
            }


        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, " EXCEPTION: ERROR GRABAR GRIDVIEW EMPLEADOS");
        }

    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        grabar(grdEmpleados, "lblCodigoEmpGRDEMPL", "lblNombreEmpGRDEMPL", "txtValorEmpGRDEMPL", "txtObservacionesEmpGRDEMPL", "lblFechaEmpGRDEMPL", "lblNumLinEmpGRDEMPL", "lblCodigoCreditoEmpGRDEMPL");
    }

    protected void grdConsultaEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            if (e.CommandName.ToString().Equals("ver"))
            {
                for (int i = 0; i < grdConsultaEmpleados.Rows.Count; i++)
                    grdConsultaEmpleados.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdConsultaEmpleados.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodEmpl.Text = ((Label)grdConsultaEmpleados.Rows[rowNum].FindControl("lblCodigoEmpGRDCONSEMPL")).Text;
                string fecha = ((Label)grdConsultaEmpleados.Rows[rowNum].FindControl("lblFechaEmpGRDCONSEMPL")).Text;

                Iframe1.Attributes.Add("src", "DetalleRubrosRolPopup.aspx?empresa=" + objUse.SCodigoEmp + "&empleado=" +
                    lblCodEmpl.Text + "&tipoEmpleado=" + lblCodTipoEmpl.Text + "&rol=" + lblTipoRol.Text + "&rubCod=" +
                    lblCodRub.Text + "&fecha=" + lblFecUltRol.Text);
                ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
                ModalPopupExtender1.OnCancelScript = "Cancelari()";
                ModalPopupExtender1.Show();
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR VER DETALLE RUBROS ROL");
        }
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        if (lblTipoRol.Text.Trim().Length > 0 && lblTipoRol.Text != "")
        {
            if (lblCodTipoEmpl.Text.Trim().Length > 0 && lblCodTipoEmpl.Text != "")
            {
                try
                {
                    DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).p_cons_datos_rubros_rol(((objUsario)Session["usuarios"]).SCodigoEmp,
                        lblCodTipoEmpl.Text, lblTipoRol.Text, lblCodRub.Text, lblFecUltRol.Text, out sError);

                    if (sError.Trim().Length == 0)
                    {
                        if (ds.Tables[2].Rows[0][0].ToString() == "ok")
                        {
                            grdEmpleados.DataSource = ds.Tables[0];
                            grdEmpleados.DataBind();

                            grdConsultaEmpleados.DataSource = ds.Tables[1];
                            grdConsultaEmpleados.DataBind();
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(ds.Tables[2].Rows[0][0].ToString(), "Error: p_cons_datos_rubros_rol - c_errores");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, " Error: p_cons_datos_rubros_rol");
                    }
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, " Error: p_cons_datos_rubros_rol");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Debe seleccionar un tipo de empleado!");
            }
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        lblCodIngreso.Text = txtCodIngre.Text;
        consultar_det_rub_ingre();
    }

    protected void consultar_det_rub_ingre()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).p_cons_det_rubros_ingre(lblCodIngreso.Text, out sError);

            if (sError.Trim().Length == 0)
            {
                if (ds.Tables[0].Rows[0][0].ToString().Equals("ok"))
                {
                    grdConsIngreDatos.DataSource = ds.Tables[1];
                    grdConsIngreDatos.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0][0].ToString(), "Error BD: cursor: c_error en p_cons_det_rubros_ingre");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Error al buscar datos");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR AL BUSCAR DATOS");
        }
    }

    protected void btnEliminarCarga_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta seguro de eliminar toda la carga?");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        string spverror = "";
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            bool r = (new clsNomina(objGen)).p_borrar_detalle_ingre(((objUsario)Session["usuarios"]).SCodigoUser, lblCodIngreso.Text, out spverror, out sError);

            if (r && sError.Trim().Length == 0)
            {
                if (spverror.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Datos borrados exitosamente...");
                    consultar_det_rub_ingre();
                }
                else
                {
                    OKMessageBox1.ShowMessage(spverror, "ERROR BD: p_borrar_detalle_ingre");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: ELIMINAR CARGA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR ELIMINAR CARGA");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {

    }


    protected void grdConsIngreDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            //for (int i = 0; i < grdConsIngreDatos.Rows.Count; i++)
            //    grdConsIngreDatos.Rows[i].BackColor = System.Drawing.Color.White;

            int index = int.Parse(e.CommandArgument.ToString());

            string codFila = ((Label)grdConsIngreDatos.Rows[index].FindControl("lblCodFila")).Text;
            string valor = ((Label)grdConsIngreDatos.Rows[index].FindControl("lblValor")).Text;
            string fecha = ((Label)grdConsIngreDatos.Rows[index].FindControl("lblFecha")).Text;
            string observaciones = ((Label)grdConsIngreDatos.Rows[index].FindControl("lblObs")).Text;

            //grdConsIngreDatos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            if (e.CommandName.Equals("eliminar"))
            {
                eliminar_rubros_rol(lblCodIngreso.Text, codFila, valor, fecha, observaciones);
                consultar_det_rub_ingre();
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR AL ELIMINAR REGISTRO");
        }
    }

    public void eliminar_rubros_rol(string codIngreso, string codFila, string valor, string fecha, string observaciones)
    {
        string spverror = "";
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            bool r = (new clsNomina(objGen)).p_modifica_rubros_rol("E", codIngreso, codFila, valor, fecha,
                observaciones, out spverror, out sError);

            if (r && sError.Trim().Length == 0)
            {
                if (spverror.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Datos eliminados exitosamente");
                }
                else
                {
                    OKMessageBox1.ShowMessage(spverror, "ERROR: BD: MODIFICAR RUBROS ROL (eliminar)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: ELIMINAR RUBROS ROL");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "EXCEPTION: ERROR MODIFICAR RUBROS ROL (eliminar)");
        }
    }


    protected void chkVal_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdEmpleados.Rows.Count; i++)
        {
            if (chkVal.Checked)
                ((TextBox)grdEmpleados.Rows[i].FindControl("txtValorEmpGRDEMPL")).Text = txtValor.Text;
            else
                ((TextBox)grdEmpleados.Rows[i].FindControl("txtValorEmpGRDEMPL")).Text = "0";
        }
    }

    protected void chkFecha_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdEmpleados.Rows.Count; i++)
        {
            if (chkFecha.Checked)
                ((TextBox)grdEmpleados.Rows[i].FindControl("lblFechaEmpGRDEMPL")).Text = txtFechaTodos.CalendarDateString;
            else
                ((TextBox)grdEmpleados.Rows[i].FindControl("lblFechaEmpGRDEMPL")).Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }

    }

    protected void chkObservaciones_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdEmpleados.Rows.Count; i++)
        {
            if (chkObservaciones.Checked)
                ((TextBox)grdEmpleados.Rows[i].FindControl("txtObservacionesEmpGRDEMPL")).Text = txtObservacionesValores.Text;
            else
                ((TextBox)grdEmpleados.Rows[i].FindControl("txtObservacionesEmpGRDEMPL")).Text = null;
        }
    }

    protected void btnValores_Click(object sender, EventArgs e)
    {
        CargarConsultaValores();
    }

    r2d2 r = new r2d2();
    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        try
        {
            if (grdConsIngreDatos.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay datos para realizar la Impresión...");
                return;
            }


            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ReporteRubRolPagos_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";


            DataSet ds, ds1;

            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds1 = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN DE LA EMPRESA");
                return;
            }

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();
            decimal sTotal = 0;
            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            try
            {
                //*****************DATOS DE LA EMPRESA**********************

                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                //tcab.LockedWidth = true;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f, .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;


                PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd.Colspan = 3;

                PdfPCell celd1 = new PdfPCell(new Phrase("RUC: " + ds1.Tables[0].Rows[0]["RUC"].ToString(), TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd2 = new PdfPCell(new Phrase("Dirección: " + ds1.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.Colspan = 2;

                PdfPCell celd3 = new PdfPCell(new Phrase("Teléfono: " + ds1.Tables[0].Rows[0]["TELEFONO"].ToString(), letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.Colspan = 2;

                tcab.AddCell(celd);
                tcab.AddCell(celd1);
                tcab.AddCell(celd2);
                tcab.AddCell(celd3);

                Doc.Add(tcab);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS DE LA EMRPESA");
                return;
            }
            //*********************FIN DATOS DEL LA EMPRESA***********************************


            //**************************TITULO****************
            try
            {
                Font Titulo = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                //tcab.LockedWidth = true;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;


                PdfPCell celd = new PdfPCell(new Phrase(lblCodRub.Text + " " + lblNombreRubro.Text, Titulo));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd);

                PdfPCell celd1 = new PdfPCell(new Phrase("Fecha de Carga: " + ((Label)grdConsIngreDatos.Rows[0].FindControl("lblFecha")).Text + "\n\n\n", Titulo));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd1);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CABECERA");
                return;
            }
            //**************************FIN TITULO****************


            //*************************DETALLE ETIQUETAS*********************
            try
            {

                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetComp = new PdfPTable(5);
                tDetComp.WidthPercentage = 100;
                tDetComp.TotalWidth = page.Width - 90;
                //tDetComp.LockedWidth = true;
                tDetComp.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .05f, .3f, .1f, .2f, .2f };
                tDetComp.SetWidths(widthstDetComp);


                PdfPCell celd1Det = new PdfPCell(new Phrase("Cod." + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Nombre" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Valor" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3Det);

                PdfPCell celd3DetB = new PdfPCell(new Phrase("Observaciones" + "\n", SubtitulosCabDet));
                celd3DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3DetB);

                PdfPCell celd4DetB = new PdfPCell(new Phrase("Firma" + "\n", SubtitulosCabDet));
                celd4DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd4DetB);

                Doc.Add(tDetComp);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exceptio : DETALLE DE INVENTARIO ETIQUETAS");
                return;
            }
            //***************************


            //**********************************INFORMACION DETALLE****************************
            PdfPTable tRecuadro = new PdfPTable(3);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);

            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font LetraTotal = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

                PdfPTable tDetInfComp = new PdfPTable(5);
                tDetInfComp.WidthPercentage = 100;
                tDetInfComp.TotalWidth = page.Width - 90;
                tDetInfComp.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .05f, .3f, .1f, .2f, .2f };
                tDetInfComp.SetWidths(widthstDetInfComp);

                for (int i = 0; i < grdConsIngreDatos.Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase("\n\n" + ((Label)grdConsIngreDatos.Rows[i].FindControl("lblCodEmp")).Text, LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfComp.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase("\n\n" + ((Label)grdConsIngreDatos.Rows[i].FindControl("lblNombre")).Text, LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase("\n\n" + ((Label)grdConsIngreDatos.Rows[i].FindControl("lblValor")).Text, LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd3Det);

                    PdfPCell celd3DetB = new PdfPCell(new Phrase("\n\n" + ((Label)grdConsIngreDatos.Rows[i].FindControl("lblObs")).Text, LetraContenido));
                    celd3DetB.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3DetB.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd3DetB);

                    PdfPCell celd4Det = new PdfPCell(new Phrase("\n\n" + "______________________________", LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd4Det);

                    sTotal += Convert.ToDecimal(((Label)grdConsIngreDatos.Rows[i].FindControl("lblValor")).Text);
                }

                PdfPCell celdUltDet = new PdfPCell(new Phrase("\n\n" +"", LetraContenido));
                celdUltDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdUltDet.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetInfComp.AddCell(celdUltDet);

                PdfPCell celdUlt1Det = new PdfPCell(new Phrase("\n\n" + "TOTAL: ", LetraTotal));
                celdUlt1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdUlt1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfComp.AddCell(celdUlt1Det);

                PdfPCell celdUlt2Det = new PdfPCell(new Phrase("\n\n" + Convert.ToDecimal(sTotal).ToString("###,##0.00"), LetraTotal));
                celdUlt2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdUlt2Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInfComp.AddCell(celdUlt2Det);

                PdfPCell celdUlt3Det = new PdfPCell(new Phrase("\n\n" + "", LetraContenido));
                celdUlt3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdUlt3Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfComp.AddCell(celdUlt3Det);

                PdfPCell celdUlt4Det = new PdfPCell(new Phrase("\n\n" + "", LetraContenido));
                celdUlt4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdUlt4Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfComp.AddCell(celdUlt4Det);


                PdfPCell celda = new PdfPCell((tDetInfComp));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 3;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DETALLE FACTURA INVENTARIOS");
                return;
            }
            //**************************************FIN INGRESO DE DETALLE********************************************

            //******************************FIRMAS*************************
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFirmasComp = new PdfPTable(1);
                tFirmasComp.WidthPercentage = 100;
                tFirmasComp.TotalWidth = page.Width - 120;
                //tTotComp.LockedWidth = true;
                tFirmasComp.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, };
                tFirmasComp.SetWidths(widthstFirmasComp);
                tFirmasComp.SpacingBefore = 10f;

                PdfPCell celd1FirComp = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n\n"
                                                                       + "Elaborado por: " + ((objUsario)Session["usuarios"]).SNomApe, LetraFirmas));
                celd1FirComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1FirComp.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmasComp.AddCell(celd1FirComp);

                PdfPCell celd1FirCompFec = new PdfPCell(new Phrase("Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetraFechas));
                celd1FirCompFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1FirCompFec.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmasComp.AddCell(celd1FirCompFec);

                Doc.Add(tFirmasComp);
            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMAS");
                return;
            }
            //******************************FIN FIRMAS*************************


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
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR PDF");
        }
    }
}
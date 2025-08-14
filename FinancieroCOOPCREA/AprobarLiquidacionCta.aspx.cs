using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;

using CapaDeDatos;
using CapaDeValidacion;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Activities.Expressions;
using System.Drawing;
using System.Windows.Forms;

public partial class AprobarLiquidacionCta : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B37_F_APROB_LIQUID_CTA";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            try
            {
                string sPVError;
                DataSet dt = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).ListarSolicitudesPendientes(out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        grdSolicitudes.DataSource = dt.Tables[0];
                        grdSolicitudes.DataBind();
                        cmdEstado_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SOLICITUDES PENDIENTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : SOLICITUDES PENDIENTES");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SOLICITUDES PENDIENTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SOLICITUDES PENDIENTES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOLICITUDES PENDIENTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOLICITUDES PENDIENTES");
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

    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string sPVError;
        DataTable dt = new DataTable("solicitudesLiqCtas");
        dt.Columns.Add("CODIGO_SOL_LIQUIDACION");
        dt.Columns.Add("CODIGO_SOCIO");
        dt.Columns.Add("ESTADO");
        dt.Columns.Add("OBSERVACION");
        try
        {
            for (int i = 0; i < grdSolicitudes.Rows.Count; i++)
            {
                if (((DropDownList)grdSolicitudes.Rows[i].Cells[5].FindControl("cmdEstado")).SelectedValue.ToString() != "P" && ((TextBox)grdSolicitudes.Rows[i].Cells[7].FindControl("txtObservaciones")).Text.Length != 0)
                {

                    DataRow dw = dt.NewRow();
                    dw["CODIGO_SOL_LIQUIDACION"] = ((Label)grdSolicitudes.Rows[i].Cells[0].FindControl("lblCodLiquidacion")).Text;
                    dw["CODIGO_SOCIO"] = ((Label)grdSolicitudes.Rows[i].Cells[3].FindControl("lblCodSocio")).Text;
                    dw["ESTADO"] = ((DropDownList)grdSolicitudes.Rows[i].Cells[5].FindControl("cmdEstado")).SelectedValue.ToString();
                    dw["OBSERVACION"] = ((TextBox)grdSolicitudes.Rows[i].Cells[7].FindControl("txtObservaciones")).Text;
                    dt.Rows.Add(dw);
                }
            }
            if (dt.Rows.Count != 0)
            {
                if ((new clsLiquidacionCuentas((objGeneral)Session["servidor"])).p_ActualizaSolicitudLiqCtas(dt,((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError))
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        //lblMensaje.Text = "Se Grabo Correctamente";
                        OKMessageBox1.ShowMessage("Se Grabo Correctamente...");

                        DataSet dt2 = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).ListarSolicitudesPendientes(out sPVError, out sError);
                        grdSolicitudes.DataSource = dt2.Tables[0];
                        grdSolicitudes.DataBind();
                    }
                    else
                    {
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
                OKMessageBox1.ShowMessage("Solo se Puede Guardar Solicitudes cuando el ESTADO es **Autorizadas** .");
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

    protected void chkLiqCtaAnulada_CheckedChanged(object sender, EventArgs e)
    {
        string sPVError;

        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;

        if (chkLiqCtaAnulada.Checked == true)
        {
            //DataSet dtAnulados = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).ListarSolicitudesAnuladas(out sPVError, out sError);

            DataSet dtAnulados = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql( "SELECT  CODIGO_SOL_LIQUIDACION, CODIGO_SOCIO, IDENTIFICACION, FECHA_SOLICITUD, CODIGO_SUCURSAL, "
                                                                                                                + "(SELECT ag.nombre_agencia FROM VIMACOOP.sifv_agencias ag "
                                                                                                                + "WHERE ag.codigo_agencia = CL.CODIGO_SUCURSAL "
                                                                                                                + "AND CODIGO_AGENCIA = CL.CODIGO_AGENCIA AND ROWNUM = 1) AS SUCURSAL, "
                                                                                                                + "(SELECT CASE WHEN p.codigo_tipo_persona = 1 THEN pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres "
                                                                                                                + "ELSE pnn.razon_social END NOMBRES_SOCIO "
                                                                                                                + "FROM VIMACOOP.pers_personas p "
                                                                                                                + "inner join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona "
                                                                                                                + "left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona "
                                                                                                                + "WHERE pn.codigo_persona = CL.CODIGO_SOCIO) AS NOMBRES_SOCIO,"
                                                                                                                + "MOTIVO_SALIDA, OTRO_MOTIVO_SALIDA, OBSERVACION, ESTADO, "
                                                                                                                +"(SELECT LISTAGG(cuen_numero_cuenta, ', ') WITHIN GROUP(ORDER BY cuen_numero_cuenta) "
                                                                                                                +"FROM CAPTA_CUENTAS_SOCIOS "
                                                                                                                +"WHERE CODIGO_SOCIO = CL.CODIGO_SOCIO "
                                                                                                                +"AND CODIGO_PRODUCTO IN(SELECT CODIGO_PRODUCTO "
                                                                                                                                        +"FROM CONF_PRODUCTOS "
                                                                                                                                        +"WHERE CODIGO_PRODUCTO = 2 "
                                                                                                                                        +"AND CODIGO_GRUPO = 5 "
                                                                                                                                        +"AND ESTADO = 'A')) AS COD_CERTIFICADO, "
                                                                                                                +"(SELECT SUM(NVL(CUEN_SALDO_TOTAL, 0)) FROM CAPTA_CUENTAS_SOCIOS "
                                                                                                                +"WHERE CODIGO_SOCIO = CL.CODIGO_SOCIO "
                                                                                                                +"AND CODIGO_PRODUCTO IN(SELECT CODIGO_PRODUCTO "
                                                                                                                                          +"FROM CONF_PRODUCTOS "
                                                                                                                                          +"WHERE CODIGO_PRODUCTO = 2 "
                                                                                                                                          +"AND CODIGO_GRUPO = 5 "
                                                                                                                                          +"AND ESTADO = 'A')) AS TOT_CERTIFICADOS "
                                                                                                        +"FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS CL "
                                                                                                        +"WHERE ESTADO = 'E'", out sError));
            if (sError.Length == 0)
            {
                grdSolicitudes.DataSource = dtAnulados.Tables[0];
                grdSolicitudes.DataBind();
                cmdEstado_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULA");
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
            DataSet dt = (new clsLiquidacionCuentas((objGeneral)Session["servidor"])).ListarSolicitudesPendientes(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdSolicitudes.DataSource = dt.Tables[0];
                    grdSolicitudes.DataBind();
                    cmdEstado_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : PENDIENTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : PENDIENTES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PENDIENTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PENDIENTES");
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
    

    protected void cmdEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdSolicitudes.Rows.Count; i++)
            {

                if (((Label)grdSolicitudes.Rows[i].FindControl("lblestados")).Text == "E")
                {
                    ((DropDownList)grdSolicitudes.Rows[i].FindControl("cmdEstado")).SelectedValue = "E";
                    ((DropDownList)grdSolicitudes.Rows[i].FindControl("cmdEstado")).Enabled = false;
                    ((TextBox)grdSolicitudes.Rows[i].FindControl("txtMotivoSalida")).Enabled = false;
                    ((TextBox)grdSolicitudes.Rows[i].FindControl("txtObservaciones")).Enabled = false;
                    ((TextBox)grdSolicitudes.Rows[i].FindControl("txtMotivoSalida")).Enabled = false;
                }
                else
                {
                    ((DropDownList)grdSolicitudes.Rows[i].FindControl("cmdEstado")).Enabled = true;
                    ((TextBox)grdSolicitudes.Rows[i].FindControl("txtMotivoSalida")).Enabled = true;
                    ((TextBox)grdSolicitudes.Rows[i].FindControl("txtObservaciones")).Enabled = true;
                    ((TextBox)grdSolicitudes.Rows[i].FindControl("txtMotivoSalida")).Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
        //    StackTrace st = new StackTrace(ex, true);
        //    StackFrame frame = st.GetFrame(st.FrameCount - 1);

        //    string fileName = frame.GetFileName();
        //    string nombreMetodo = frame.GetMethod().DeclaringType.Name;
        //    int linea = frame.GetFileLineNumber();
        //    int columna = frame.GetFileColumnNumber();
        //    int codigo = frame.GetHashCode();

        //    OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar el estado." + "<br>" +
        //                              "Mensaje de Error: " + ex.Message + "<br>" +
        //                              "Numero Linea: " + linea + "<br>" +
        //                              "Nombre del Archivo: " + fileName + "<br>", "Exception :  SELECCIONAR ESTADO");
        }

    }
}
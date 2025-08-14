using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosDAL;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using System.Data;
using ClosedXML.Excel;
using System.IO;
using CapaDeValidacion;

public partial class ReporteSEPS : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteSEPS";
    string Ruta;
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    void Refrescar()
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;

        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

        chkbtodos.Checked = false;

        tbxpass.Text = "";
    }

    void MarcarTodos()
    {
        if (chkbtodos.Checked)
        {
            chkb1.Checked = true;
            chkb2.Checked = true;
            chkb4.Checked = true;
            chkb5.Checked = true;
            chkb6.Checked = true;
            chkb7.Checked = true;
            chkb8.Checked = true;
            chkb9.Checked = true;
            chkb20.Checked = true;
            chkb21.Checked = true;
            chkb22.Checked = true;

        }
        else
        {
            chkb1.Checked = false;
            chkb2.Checked = false;
            chkb4.Checked = false;
            chkb5.Checked = false;
            chkb6.Checked = false;
            chkb7.Checked = false;
            chkb8.Checked = false;
            chkb9.Checked = false;
            chkb20.Checked = false;
            chkb21.Checked = false;
            chkb22.Checked = false;
        }
    }

    void GenerarCierreHistorico()
    {
        try
        {
            string sPvError = "", sError;
            clsReporteSeps obj = new clsReporteSeps("", "", "", "");
            DataSet dt = new DataSet();


            if ((new clsReportes((objGeneral)Session["servidor"])).CierreEstructura(txtFechaFinal.Text, out sPvError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPvError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Se Genero Correctamente...");
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CIERRE ESTRUCTURA", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CIERRE ESTRUCTURA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CIERRE ESTRUCTURA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CIERRE ESTRUCTURA");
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
            }

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CIERRE ESTRUCTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CIERRE ESTRUCTURA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void GenerarZip()
    {
        lblDia.Text = txtFechaFinal.Text.ToString().Substring(0, 2);
        lblMes.Text = txtFechaFinal.Text.ToString().Substring(3, 2);
        lblAnio.Text = txtFechaFinal.Text.ToString().Substring(6);

        string sPvError = "";
        clsReporteSeps obj = new clsReporteSeps("", "", "", "");
        DataSet dt = new DataSet();

        if (chkb1.Checked)
        {

            try
            {
                string sError;
                try
                {
                    objUsario objUse = (objUsario)Session["usuarios"];
                    DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R01(objUse.SCodigoEmp, txtFechaInicial.Text, txtFechaFinal.Text, out sPvError, out sError);
                    if (sError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R01");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    if (sPvError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R01", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R01");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS R01", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS R01");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion_sujeto, identificacion_sujeto, act_econ_sujeto, to_char(patrimonio_sujeto,'099999999999999.99') patrimonio_sujeto, causal_vinculacion, nvl(to_char(fecha_causal_vinculacion,'DD/MM/YYYY'),null) fecha_causal_vinculacion, provincia, canton, parroquia, genero, estado_civil, nivel_estudios, tipo_vivienda, to_char(valor_vivienda,'099999999999999.99') valor_vivienda, tiempo_ultimo_trab_meses, nvl(cargas_familiares,0) cargas_familiares, origen_ingresos, to_char(fecha_ingreso_socio,'DD/MM/YYYY') fecha_ingreso_socio, to_char(fecha_nacimiento,'DD/MM/YYYY') fecha_nacimiento from TEMP_R01", out sError));
                //                                                                                                                                                                                                                               //nvl(to_char(fecha_castigo,'DD/MM/YYYY'),'00/00/0000') fecha_castigo                                                                                               
                obj = new clsReporteSeps("R01", lblDia.Text, lblMes.Text, lblAnio.Text);

                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);
                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");


            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }

        if (chkb2.Checked)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R02(objUse.SCodigoEmp, txtFechaInicial.Text, txtFechaFinal.Text, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R02");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R02", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R02");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, to_char(valor_operacion,'099999999999999.99') valor_operacion, to_char(tea,'0999.99') tea, to_char(fecha_concesion,'dd/MM/YYYY') fecha_concesion, to_char(fecha_vencimiento,'DD/MM/YYYY') fecha_vencimiento, linea_credito, periodicidad_pago, frecuencia_revision, oficina_concesion, garantes_garantias, tipo_credito, clase_credito, estado_operacion, situacion_operacion, tipo_operacion, causal_vinculacion, destino_financiero, actividad_economica, destino_geo_provincia, destino_geo_canton, to_char(total_ingresos,'099999999999999.99') total_ingresos, to_char(total_egresos,'099999999999999.99') total_egresos, nivel_estudios, nvl(numero_participa_cred_sol,0) numero_participa_cred_sol from TEMP_R02 order by numero_operacion", out sError));

                obj = new clsReporteSeps("R02", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");
            }
            catch (Exception ex)
            {
                //OKMessageBox1.ShowMessage(""+ ex,"ERROR AL GENERAR EL FICHERO R02");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR FICHERO R02", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR FICHERO R02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


        if (chkb3.Checked)
        {

            try
            {
                //dt = ((new clsReportes(Clases.(objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, nvl(objeto_fideicomiso,0) objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from dual", out sError));

                obj = new clsReporteSeps("R03", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

                if (sPvError != "")
                {
                    //OKMessageBox1.ShowMessage("Error ejecutando el proceso:" + sPvError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EJECUTAR PROCESO", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch (Exception)
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }


        if (chkb4.Checked)
        {

            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R04(objUse.SCodigoEmp, txtFechaFinal.Text, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R04");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R04", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R04");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from TEMP_R04", out sError));

                obj = new clsReporteSeps("R04", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero(lblRuta.Text, dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }


        if (chkb5.Checked)
        {

            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R05(objUse.SCodigoEmp, txtFechaInicial.Text, txtFechaFinal.Text, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R05");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R05", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R05");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, tipo_transaccion, to_char(fecha_cancelacion,'DD/MM/YYYY') fecha_cancelacion, forma_cancelacion, calificacion from TEMP_R05", out sError));

                obj = new clsReporteSeps("R05", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }

        if (chkb6.Checked)
        {

            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R06(objUse.SCodigoEmp, txtFechaInicial.Text, txtFechaFinal.Text, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R06");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R06", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R06");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, tipo_identificacion_garante, identificacion_garante, tipo_garante, to_char(fecha_eliminacion,'DD/MM/YYYY') fecha_eliminacion,causa_eliminacion from TEMP_R06", out sError));
                //                                                                                                                                                                                                         //nvl(to_char(fecha_eliminacion,'DD/MM/YYYY'),'00/00/0000') fecha_eliminacion         //nvl(causa_eliminacion,0) causa_eliminacion                                                                                                                                  
                obj = new clsReporteSeps("R06", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }

        if (chkb7.Checked)
        {

            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R07(objUse.SCodigoEmp, txtFechaInicial.Text, txtFechaFinal.Text, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R07");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R07", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R01");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, Numero_Operacion, numero_garantia, tipo_garantia, descripcion_garantia, nvl(ubicacion_garantia_provincia,0) ubicacion_garantia_provincia, nvl(ubicacion_garantia_canton,0) ubicacion_garantia_canton, to_char(valor_avaluo,'099999999999999.99') valor_avaluo, to_char(fecha_avaluo,'DD/MM/YYYY') fecha_avaluo, numero_registro_propiedad, to_char(fecha_contabiliza_garantia,'DD/MM/YYYY') fecha_contabiliza_garantia, estado_registro from TEMP_R07", out sError));
                //                                                                                                                                                                                 //nvl(ubicacion_garantia_provincia,0) ubicacion_garantia_provincia, nvl(ubicacion_garantia_canton,0) ubicacion_garantia_canton                                                                                                                                                                                                                                                                                                                                                                                                        
                obj = new clsReporteSeps("R07", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");


                if (sPvError != "")
                {
                    OKMessageBox1.ShowMessage("Error ejecutando el proceso:" + sPvError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EJECUTAR PROCESO " + sPvError, sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                // }
                //else MessageBox.Show("Error ejecutando el proceso:" + sPvError);
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }


        if (chkb8.Checked)
        {

            try
            {
                //dt = ((new clsReportes(Clases.(objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, nvl(objeto_fideicomiso,0) objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from dual", out sError));

                obj = new clsReporteSeps("R08", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");


                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EJECUTAR PROCESO " + sPvError, sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch (Exception)
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }

        if (chkb9.Checked)
        {


            try
            {
                //dt = ((new clsReportes(Clases.(objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, nvl(objeto_fideicomiso,0) objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from dual", out sError));

                obj = new clsReporteSeps("R09", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EJECUTAR PROCESO " + sPvError, sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch (Exception)
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }




        if (chkb20.Checked)
        {

            try
            {
                //dt = ((new clsReportes(Clases.(objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, nvl(objeto_fideicomiso,0) objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from dual", out sError));

                obj = new clsReporteSeps("R20", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EJECUTAR PROCESO " + sPvError, sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch (Exception)
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }



        if (chkb21.Checked)
        {


            try
            {
                //dt = ((new clsReportes(Clases.(objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, nvl(objeto_fideicomiso,0) objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from dual", out sError));

                obj = new clsReporteSeps("R21", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EJECUTAR PROCESO " + sPvError, sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch (Exception)
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }


        if (chkb22.Checked)
        {


            try
            {
                //dt = ((new clsReportes(Clases.(objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, nvl(objeto_fideicomiso,0) objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito,to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from dual", out sError));

                obj = new clsReporteSeps("R22", lblDia.Text, lblMes.Text, lblAnio.Text);
                obj.Generar_Fichero("", dt, ".xml", tbxpass.Text);

                obj.Devolver_Subruta(out Ruta);

                Response.Redirect("~/printxls.aspx?archivo=" + Ruta + ".zip");

                if (sPvError != "")
                {
                    //OKMessageBox1.ShowMessage("Error ejecutando el proceso:" + sPvError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EJECUTAR PROCESO " + sPvError, sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EJECUTAR PROCESO " + sPvError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch (Exception)
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }
    }

    void GenerarExcel()
    {
        string sPvError;
        string a1, a2, a3, a4, a5, a6, a7;

        string rutaPrin = @"C:\Reportes";
        Directory.CreateDirectory(rutaPrin);

        string subruta = @"" + rutaPrin + "\\ArchivosExcel";
        Directory.CreateDirectory(subruta);

        string FechaInicial, FechaFinal;

        FechaInicial = Convert.ToDateTime(txtFechaInicial.Text.ToString()).ToShortDateString();
        FechaFinal = Convert.ToDateTime(txtFechaFinal.Text.ToString()).ToShortDateString();

        clsReporteSeps obj = new clsReporteSeps("", "", "", "");
        if (chkb1.Checked)
        {
            try
            {

                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R01(((objUsario)Session["usuarios"]).SCodigoEmp, FechaInicial, FechaFinal, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R01", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R01");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R01", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R01");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion_sujeto, identificacion_sujeto, act_econ_sujeto, to_char(patrimonio_sujeto,'099999999999999.99') patrimonio_sujeto, causal_vinculacion, to_char(fecha_causal_vinculacion,'DD/MM/YYYY') fecha_causal_vinculacion, provincia, canton, parroquia, genero, estado_civil, nivel_estudios, tipo_vivienda, to_char(valor_vivienda,'099999999999999.99') valor_vivienda, tiempo_ultimo_trab_meses, cargas_familiares, origen_ingresos, to_char(fecha_ingreso_socio,'DD/MM/YYYY') fecha_ingreso_socio, to_char(fecha_nacimiento,'DD/MM/YYYY') fecha_nacimiento from TEMP_R01", out sError));

                var wbCli = new XLWorkbook();
                wbCli.Worksheets.Add(dt.Tables[0]);
                a1 = subruta + "\\archivoR01.xlsx";
                wbCli.SaveAs(subruta + "\\archivoR01.xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\archivoR01.xlsx");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }

        }

        if (chkb2.Checked)
        {
            try
            {
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R02(((objUsario)Session["usuarios"]).SCodigoEmp, FechaInicial, FechaFinal, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R02", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R02");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R02", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R02");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, to_char(valor_operacion,'099999999999999.99') valor_operacion, to_char(tea,'0999.99') tea, to_char(fecha_concesion,'dd/MM/YYYY') fecha_concesion, to_char(fecha_vencimiento,'DD/MM/YYYY') fecha_vencimiento, linea_credito, periodicidad_pago, frecuencia_revision, oficina_concesion, garantes_garantias, tipo_credito, clase_credito, estado_operacion, situacion_operacion, tipo_operacion, causal_vinculacion, destino_financiero, actividad_economica, destino_geo_provincia, destino_geo_canton, to_char(total_ingresos,'099999999999999.99') total_ingresos, to_char(total_egresos,'099999999999999.99') total_egresos, nivel_estudios, numero_participa_cred_sol from TEMP_R02", out sError));

                var wbCli = new XLWorkbook();
                wbCli.Worksheets.Add(dt.Tables[0]);
                a2 = subruta + "\\archivoR02.xlsx";
                wbCli.SaveAs(subruta + "\\archivoR02.xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\archivoR02.xlsx");

                //if (sPvError != "")
                //{
                //    OKMessageBox1.ShowMessage("ERROR...:" + sPvError);
                //}

            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ERROR AL GENERAR EL FICHERO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ERROR AL GENERAR EL FICHERO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        if (chkb3.Checked)
        { }
        if (chkb4.Checked)
        {
            try
            {
                //select t.*, (select DECODE(codigo_super,'C','CM','N','NM','V','VD','M','MD','EV','EV') from cred_grupo_segmentos_credito where codigo_grupo=c.codigo_grupo) TIPO_CREDITO from temp_r04 t,cred_creditos c where t.numero_operacion=c.numero_credito
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R04(((objUsario)Session["usuarios"]).SCodigoEmp, FechaFinal, out sPvError, out sError);
                //DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, dias_morocidad, calificacion_propia, calificacion_homologada, to_char(tasa_interes,'09999.99') tasa_interes, to_char(valor_por_vencer_1_30,'099999999999999.99') valor_por_vencer_1_30, to_char(valor_por_vencer_31_90,'099999999999999.99') valor_por_vencer_31_90, to_char(valor_por_vencer_91_180,'099999999999999.99') valor_por_vencer_91_180, to_char(valor_por_vencer_181_360,'099999999999999.99') valor_por_vencer_181_360, to_Char(valor_por_vencer_mas_360,'099999999999999.99') valor_por_vencer_mas_360, to_char(valor_no_devenga_1_30,'099999999999999.99') valor_no_devenga_1_30, to_char(valor_no_devenga_31_90,'099999999999999.99') valor_no_devenga_31_90, to_char(valor_no_devenga_91_180,'099999999999999.99') valor_no_devenga_91_180, to_char(valor_no_devenga_181_360,'099999999999999.99') valor_no_devenga_181_360, to_char(valor_no_devenga_mas_360,'099999999999999.99') valor_no_devenga_mas_360, to_char(valor_vencido_1_30,'099999999999999.99') valor_vencido_1_30, to_char(valor_vencido_31_90,'099999999999999.99') valor_vencido_31_90, to_char(valor_vencido_91_180,'099999999999999.99') valor_vencido_91_180, to_char(valor_vencido_181_270,'099999999999999.99') valor_vencido_181_270, to_char(valor_vencido_271_360,'099999999999999.99') valor_vencido_271_360, to_char(valor_vencido_361_720,'099999999999999.99') valor_vencido_361_720, to_char(valor_vencido_mas_720,'099999999999999.99') valor_vencido_mas_720, to_char(valor_gtos_recup_cartera,'099999999999999.99') valor_gtos_recup_cartera, to_char(interes_ordinario,'099999999999999.99') interes_ordinario, to_char(interes_sobre_mora,'099999999999999.99') interes_sobre_mora, to_char(valor_demanda_judicial,'099999999999999.99') valor_demanda_judicial, to_char(valor_cartera_castigada,'099999999999999.99') valor_cartera_castigada, to_char(provision_requerida,'099999999999999.99') provision_requerida, to_char(provision_const_autoliq,'099999999999999.99') provision_const_autoliq, to_char(provision_constituida,'099999999999999.99') provision_constituida, tipo_operacion, objeto_fideicomiso, to_char(prima_descuento,'099999999999999.99') prima_descuento, to_char(cuota_credito,'099999999999999.99') cuota_credito, to_char(fecha_castigo,'DD/MM/YYYY') fecha_castigo, to_char(fecha_ult_cuota_pagada,'DD/MM/YYYY') fecha_ult_cuota_pagada from TEMP_R04", out sError));


                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R04", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R04");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R04", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R04");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select t.*, (select codigo_super from cred_grupo_segmentos_credito where codigo_grupo=c.codigo_grupo) TIPO_CREDITO from temp_r04 t,cred_creditos c where t.numero_operacion=c.numero_credito", out sError));

                var wbCli = new XLWorkbook();
                wbCli.Worksheets.Add(dt.Tables[0]);
                a4 = subruta + "\\archivoR04.xlsx";
                wbCli.SaveAs(subruta + "\\archivoR04.xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\archivoR04.xlsx");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");

            }
        }
        if (chkb5.Checked)
        {
            try
            {
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R05(((objUsario)Session["usuarios"]).SCodigoEmp, FechaInicial, FechaFinal, out sPvError, out sError);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R05");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R05", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R05");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, tipo_transaccion, to_char(fecha_cancelacion,'DD/MM/YYYY') fecha_cancelacion, forma_cancelacion, calificacion from TEMP_R05", out sError));

                var wbCli = new XLWorkbook();
                wbCli.Worksheets.Add(dt.Tables[0]);
                a5 = subruta + "\\archivoR05.xlsx";
                wbCli.SaveAs(subruta + "\\archivoR05.xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\archivoR05.xlsx");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }
        if (chkb6.Checked)
        {
            try
            {
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R06(((objUsario)Session["usuarios"]).SCodigoEmp, FechaInicial, FechaFinal, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R06");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R06", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R06");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, numero_operacion, tipo_identificacion_garante, identificacion_garante, tipo_garante, to_char(fecha_eliminacion,'DD/MM/YYYY') fecha_eliminacion, causa_eliminacion from TEMP_R06", out sError));

                var wbCli = new XLWorkbook();
                wbCli.Worksheets.Add(dt.Tables[0]);
                a6 = subruta + "\\archivoR06.xlsx";
                wbCli.SaveAs(subruta + "\\archivoR06.xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\archivoR06.xlsx");

                if (sPvError != "")
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }
        if (chkb7.Checked)
        {
            try
            {
                string sError;
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).CargarDatos_TEMP_R07(((objUsario)Session["usuarios"]).SCodigoEmp, FechaInicial, FechaFinal, out sPvError, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS R07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS R07");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPvError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS R07", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS R07");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dt = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select tipo_identificacion, identificacion, Numero_Operacion, numero_garantia, tipo_garantia, descripcion_garantia, ubicacion_garantia_provincia, ubicacion_garantia_canton, to_char(valor_avaluo,'099999999999999.99') valor_avaluo, to_char(fecha_avaluo,'DD/MM/YYYY') fecha_avaluo, numero_registro_propiedad, to_char(fecha_contabiliza_garantia,'DD/MM/YYYY') fecha_contabiliza_garantia, estado_registro from TEMP_R07", out sError));

                var wbCli = new XLWorkbook();
                wbCli.Worksheets.Add(dt.Tables[0]);
                a7 = subruta + "\\archivoR07.xlsx";
                wbCli.SaveAs(subruta + "\\archivoR07.xlsx");

                Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\archivoR07Gener.xlsx");

                if (sPvError != "")
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            catch
            {
                OKMessageBox1.ShowMessage("ERROR AL GENERAR EL FICHERO");
            }
        }
    }
    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        //**valida que este seleccionada alguna estructura
        int marca = 0;
        if (chkb1.Checked == true)
        {
            marca = 1;
        }
        if (chkb2.Checked == true)
        {
            marca = 1;
        }
        if (chkb3.Checked == true)
        {
            marca = 1;
        }
        if (chkb4.Checked == true)
        {
            marca = 1;
        }
        if (chkb5.Checked == true)
        {
            marca = 1;
        }

        if (chkb6.Checked == true)
        {
            marca = 1;
        }
        if (chkb7.Checked == true)
        {
            marca = 1;
        }
        if (chkb8.Checked == true)
        {
            marca = 1;
        }
        if (chkb9.Checked == true)
        {
            marca = 1;
        }
        if (chkb20.Checked == true)
        {
            marca = 1;
        }
        if (chkb21.Checked == true)
        {
            marca = 1;
        }
        if (chkb22.Checked == true)
        {
            marca = 1;
        }
        //***fin valida

        if (marca == 0)
        {
            OKMessageBox1.ShowMessage("TIENE QUE SELECCIONAR UNA ESTRUCTURA...");
            return;
        }
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {

            GenerarZip();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCION");
        }
    }
    protected void btnExcel_Click(object sender, EventArgs e)
    {
        //**valida que este seleccionada alguna estructura
        int marca = 0;
        if (chkb1.Checked == true)
        {
            marca = 1;
        }
        if (chkb2.Checked == true)
        {
            marca = 1;
        }
        if (chkb3.Checked == true)
        {
            marca = 1;
        }
        if (chkb4.Checked == true)
        {
            marca = 1;
        }
        if (chkb5.Checked == true)
        {
            marca = 1;
        }

        if (chkb6.Checked == true)
        {
            marca = 1;
        }
        if (chkb7.Checked == true)
        {
            marca = 1;
        }
        if (chkb8.Checked == true)
        {
            marca = 1;
        }
        if (chkb9.Checked == true)
        {
            marca = 1;
        }
        if (chkb20.Checked == true)
        {
            marca = 1;
        }
        if (chkb21.Checked == true)
        {
            marca = 1;
        }
        if (chkb22.Checked == true)
        {
            marca = 1;
        }
        //***fin valida

        if (marca == 0)
        {
            OKMessageBox1.ShowMessage("TIENE QUE SELECCIONAR UNA ESTRUCTURA...");
            return;
        }


        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            GenerarExcel();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y Final...", "ATENCION");
        }
    }
    protected void chkbtodos_CheckedChanged(object sender, EventArgs e)
    {
        MarcarTodos();
    }
    protected void chkb1_CheckedChanged(object sender, EventArgs e)
    {
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb2_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;


    }
    protected void chkb3_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb4_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb5_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb6_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb7_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb8_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb9_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb20_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb21.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb21_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb22.Checked = false;

    }
    protected void chkb22_CheckedChanged(object sender, EventArgs e)
    {
        chkb1.Checked = false;
        chkb2.Checked = false;
        chkb3.Checked = false;
        chkb4.Checked = false;
        chkb5.Checked = false;
        chkb6.Checked = false;
        chkb7.Checked = false;
        chkb8.Checked = false;
        chkb9.Checked = false;
        chkb20.Checked = false;
        chkb21.Checked = false;

    }
    protected void btnGenerarHistorico_Click(object sender, EventArgs e)
    {
        if (txtFechaFinal.Text.Length != 0)
        {
            GenerarCierreHistorico();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Final...");
        }
    }
}
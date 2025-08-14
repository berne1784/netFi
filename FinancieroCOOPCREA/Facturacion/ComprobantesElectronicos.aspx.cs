using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using Ionic.Zip;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Net.Mime;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using CapaDatosFacturacion;
using CapaDeValidacion;

public partial class ComprobantesElectronicos : System.Web.UI.Page
{
    string sError, sNumeroDoc, sTipoComprobante, sNumeroAutorizacion, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "V_COMPROBANTES_ELECTRONICOS";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
        txtFechaDesde_CalendarExtender.SelectedDate = System.DateTime.Today;
        txtfechaHasta_CalendarExtender.SelectedDate = txtFechaDesde_CalendarExtender.SelectedDate;

        lblRazonSocial.Visible = false;
        lblEmail.Visible = false;
        txtRazonSocial.Visible = false;
        txtEmail.Visible = false;
        cmbEnvia.Visible = false;

        }
    }
    protected void cmdBuscarComp_Click(object sender, EventArgs e)
    {

        try
        {    
            /// Consulta todos Los Comprobantes
            /// 
            lblRazonSocial.Visible = false;
            lblEmail.Visible = false;
            txtRazonSocial.Visible = false;
            txtEmail.Visible = false;
            cmbEnvia.Visible = false;


            if (ddlTipoComprob.Text == "1" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length==0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];


                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0'  and v.ambiente='2' and documento='01'"  
                                                                                                    + " and v.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(r.fecha_emision,'dd/MM/yyyy') fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente=2"
                                                                                                    + " and trunc(r.fecha_emision) BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    + " union all "
                                                                                                    +"select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    , out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();
            }

            /// Consulta Facturas
            if (ddlTipoComprob.Text == "2" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'"
                                                                                                    + " and v.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Retenciones
            if (ddlTipoComprob.Text == "4" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select r.fecha_emision fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente=2"
                                                                                                    + " and trunc(r.fecha_emision) BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')", out sError);
                                                                                                   

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }



            ///Consulta Notas de Credito
            if (ddlTipoComprob.Text == "3" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Liquidaciones de Compra
            if (ddlTipoComprob.Text == "5" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            /////////////////////////////// Filtros por secuenciales ///////////////////////////////

            ///Consulta todos los Comprobantes
            if (ddlTipoComprob.Text == "1" && txtEstablecimiento.Text.Length != 0 && txtPuntoEmision.Text.Length != 0 && txtSecuencialDesde.Text.Length != 0 && txtSecuencialHasta.Text.Length != 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];


                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran v where "
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'"  
                                                                                                    + " and v.establecimiento='" +txtEstablecimiento.Text+"' and v.puntoemision='"+txtPuntoEmision.Text+"'"
                                                                                                    + " and v.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(r.fecha_emision,'dd/MM/yyyy') fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente=2"
                                                                                                    + " and r.establecimiento='" + txtEstablecimiento.Text + "' and r.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and r.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran nc where "
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.establecimiento='" + txtEstablecimiento.Text + "' and nc.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and nc.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.establecimiento='" + txtEstablecimiento.Text + "' and lq.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and lq.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();
            }


            /// Consulta Facturas
            if (ddlTipoComprob.Text == "2" && txtEstablecimiento.Text.Length != 0 && txtPuntoEmision.Text.Length != 0 && txtSecuencialDesde.Text.Length != 0 && txtSecuencialHasta.Text.Length != 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'"
                                                                                                    + " and v.establecimiento='" + txtEstablecimiento.Text + "' and v.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and v.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Retenciones
            if (ddlTipoComprob.Text == "4" && txtEstablecimiento.Text.Length != 0 && txtPuntoEmision.Text.Length != 0 && txtSecuencialDesde.Text.Length != 0 && txtSecuencialHasta.Text.Length != 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select r.fecha_emision fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente=2"
                                                                                                    + " and r.establecimiento='" + txtEstablecimiento.Text + "' and r.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and r.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Notas de Credito
            if (ddlTipoComprob.Text == "3" && txtEstablecimiento.Text.Length != 0 && txtPuntoEmision.Text.Length != 0 && txtSecuencialDesde.Text.Length != 0 && txtSecuencialHasta.Text.Length != 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.establecimiento='" + txtEstablecimiento.Text + "' and nc.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and nc.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            if (ddlTipoComprob.Text == "5" && txtEstablecimiento.Text.Length != 0 && txtPuntoEmision.Text.Length != 0 && txtSecuencialDesde.Text.Length != 0 && txtSecuencialHasta.Text.Length != 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.establecimiento='" + txtEstablecimiento.Text + "' and lq.puntoemision='" + txtPuntoEmision.Text + "'"
                                                                                                    + " and lq.secuencial BETWEEN lpad(trim('" + txtSecuencialDesde.Text + "'),'9','0') and lpad(trim('" + txtSecuencialHasta.Text + "'),'9','0')", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            /////////////////////////////// Filtros por Autorizaciones ///////////////////////////////
            ///Consulta todos los Comprobantes
            ///
            if (ddlTipoComprob.Text == "1" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length != 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];


                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'" 
                                                                                                    + " and v.numero_autorizacion='" + txtAutorizacion.Text + "'"
                                                                                                    + " union all "
                                                                                                    + "select to_char(r.fecha_emision,'dd/MM/yyyy') fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente='2'"
                                                                                                    + " and r.numero_autorizacion='" + txtAutorizacion.Text + "'" 
                                                                                                    + " union all "
                                                                                                    + "select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.numero_autorizacion='" + txtAutorizacion.Text + "'"
                                                                                                    + " union all "
                                                                                                    +"select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.numero_autorizacion='" + txtAutorizacion.Text + "'", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();
            }


            /// Consulta Facturas
            if (ddlTipoComprob.Text == "2" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length != 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'"
                                                                                                    + " and v.numero_autorizacion='"+txtAutorizacion.Text+"'", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }

            ///Consulta Retenciones
            if (ddlTipoComprob.Text == "4" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length != 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select r.fecha_emision fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente='2'"
                                                                                                    + " and r.numero_autorizacion='" + txtAutorizacion.Text + "'", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Notas de Credito
            if (ddlTipoComprob.Text == "3" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length != 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion " 
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.numero_autorizacion='" + txtAutorizacion.Text + "'", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Liquidacion de compra
            if (ddlTipoComprob.Text == "5" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length != 0 && txtCedulaRuc.Text.Length == 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.numero_autorizacion='" + txtAutorizacion.Text + "'", out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }
            /////////////////////////////// Filtros por CEDULA / RUC  ///////////////////////////////
            ///Consulta todos los Comprobantes
            ///
            if (ddlTipoComprob.Text == "1" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];


                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'"
                                                                                                    + " and v.identificacioncomprador='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and v.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(r.fecha_emision,'dd/MM/yyyy') fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente='2'"
                                                                                                    + " and r.identificacion_retenido='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and r.fecha_emision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    + " union all "
                                                                                                    + "select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.identificacioncomprador='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and nc.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    + " union all "
                                                                                                    +"select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.identificacionproveedor='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and lq.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    , out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();
            }


            /// Consulta Facturas
            if (ddlTipoComprob.Text == "2" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(v.fechaemision,'dd/MM/yyyy') fecha_emision, 'FACTURA' Comprobante, v.establecimiento||'-'||v.puntoemision||'-'||v.secuencial as numero, "
                                                                                                    + "v.razonsocialcomprador razon_social, v.mensaje_error estado, v.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran v where"
                                                                                                    + " length(v.numero_autorizacion)>'0' and v.ambiente='2' and documento='01'"
                                                                                                    + " and v.identificacioncomprador='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and v.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    , out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }

            ///Consulta Retenciones
            if (ddlTipoComprob.Text == "4" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select r.fecha_emision fecha_emision, 'RETENCION' Comprobante, r.establecimiento||'-'||r.puntoemision||'-'||r.secuencial as numero, "
                                                                                                    + "r.razon_social_retenido razon_social, r.mensaje_error estado, r.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_reten r where"
                                                                                                    + " length(r.numero_autorizacion)>'0' and r.ambiente='2'"
                                                                                                    + " and r.identificacion_retenido='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and r.fecha_emision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    , out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Notas de Credito
            if (ddlTipoComprob.Text == "3" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(nc.fechaemision,'dd/MM/yyyy') fecha_emision, 'NOTA_CREDITO' Comprobante, nc.establecimiento||'-'||nc.puntoemision||'-'||nc.secuencial as numero, "
                                                                                                    + "nc.razonsocialcomprador razon_social, nc.mensaje_error estado, nc.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabeceran nc where"
                                                                                                    + " length(nc.numero_autorizacion)>'0' and documento='04' and nc.ambiente='2'"
                                                                                                    + " and nc.identificacioncomprador='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and nc.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    , out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }


            ///Consulta Guias Remision
            //if (ddlTipoComprob.Text == "5" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length != 0)
            //{
            //    objGeneral objGen = (objGeneral)Session["servidor"];
            //    objUsario objUse = (objUsario)Session["usuarios"];

            //    DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(g.fechaemision,'dd/MM/yyyy') fecha_emision, 'GUIA_REMISION' Comprobante, g.establecimiento||'-'||g.puntoemision||'-'||g.secuencial as numero, g.numero_autorizacion autorizacion "
            //                                                                                        + "from sisgem.fact_cabecera_guia_remision g where g.identificacioncomprador='" + objUse.SCodigoUser + "'"
            //                                                                                        + " and length(g.numero_autorizacion)>'0'"
            //                                                                                        + " and g.numero_autorizacion='" + txtAutorizacion.Text + "'", out sError);

            //    grdDetalleFact.DataSource = dtComp.Tables[0];
            //    grdDetalleFact.DataBind();

            //}

            ///Consulta Liquidacion de Compra
            if (ddlTipoComprob.Text == "5" && txtEstablecimiento.Text.Length == 0 && txtPuntoEmision.Text.Length == 0 && txtSecuencialDesde.Text.Length == 0 && txtSecuencialHasta.Text.Length == 0 && txtAutorizacion.Text.Length == 0 && txtCedulaRuc.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtComp = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select to_char(lq.fechaemision,'dd/MM/yyyy') fecha_emision, 'LIQ_COMPRA' Comprobante, lq.establecimiento||'-'||lq.puntoemision||'-'||lq.secuencial as numero, "
                                                                                                    + "lq.razonsocialproveedor razon_social, lq.mensaje_error estado, lq.numero_autorizacion autorizacion "
                                                                                                    + "from cc_elec_cabecera_liq lq where"
                                                                                                    + " length(lq.numero_autorizacion)>'0' and documento='03' and lq.ambiente='2'"
                                                                                                    + " and lq.identificacionproveedor='" + txtCedulaRuc.Text + "'"
                                                                                                    + " and lq.fechaemision BETWEEN to_date('" + Convert.ToDateTime(txtFechaDesde.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy') and to_date('" + Convert.ToDateTime(txtfechaHasta.Text).ToString("dd/MM/yyyy") + "','dd/MM/yyyy')"
                                                                                                    , out sError);

                grdDetalleFact.DataSource = dtComp.Tables[0];
                grdDetalleFact.DataBind();

            }
        }
        catch
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDetalleFact_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            String estado = e.CommandName;
            string ruta, rutaPrin, rutazip;

            DataSet dtRutaComprobantes = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select * from conf_modulo_fact_elec", out sError);


            if (sError.Length == 0)
            {
                rutaPrin = dtRutaComprobantes.Tables[0].Rows[0]["ruta_comprobantes"].ToString();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RUTAS PARA COMPROBANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RUTAS PARA COMPROBANTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            if (estado == "Descargar")
            {
                for (int i = 0; i < grdDetalleFact.Rows.Count; i++)
                {
                    grdDetalleFact.Rows[i].BackColor = System.Drawing.Color.White;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdDetalleFact.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;

                
                ZipFile zip = new ZipFile();


                string[] IDTransaIP = new string[3];
                string sEstablecimiento = "";
                string sPuntoEmision = "";
                string sSecuencial = "";
                
                /// Tomo la Posicion seleccionada para la descarga aplicando delimitadores y dividiendolo en un arreglo 
                char[] delimiterChars = { '-' };
                string[] words = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblNumero")).Text.Split(delimiterChars);
                sEstablecimiento = words[0];
                sPuntoEmision = words[1];
                sSecuencial = words[2];

                /// Tomo directamente el dato de la posicion y lo guardo en una variable
                string sNumeroDoc = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblNumero")).Text;
                string ambiente = "produccion";
                string RutaDocs = @rutaPrin;//@"C:\DocumentosSri";
                string sTipoComprobante = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblComprobante")).Text;
                rutaPrin = @"C:\Comprobante";
                Directory.CreateDirectory(rutaPrin);

                ruta = @"" + rutaPrin + "\\" + sNumeroDoc;
                //Directory.CreateDirectory(ruta);

                if (sTipoComprobante == "FACTURA")
                {
                    string cod_fact = "FACT-" + sNumeroDoc + ".pdf";
                    string cod_fact1 = "FACT-" + sNumeroDoc + ".xml";
                    string path = @"" + RutaDocs + "\\" + ambiente + "\\facturacion" + "\\ride\\" + cod_fact;
                    string path1 = @"" + RutaDocs + "\\" + ambiente + "\\facturacion" + "\\autorizados\\" + cod_fact1;

                    zip.AddFile(path, "");
                    zip.AddFile(path1, "");
                    zip.Save(ruta + ".zip");
                }

/*                 if (sTipoComprobante == "RETENCION")
                {
                    string cod_fact = "RET-" + sNumeroDoc + ".pdf";
                    string cod_fact1 = "RET-" + sNumeroDoc + ".xml";
                    string path = @"" + RutaDocs + "\\" + ambiente + "\\retencion" + "\\ride\\" + cod_fact;
                    string path1 = @"" + RutaDocs + "\\" + ambiente + "\\retencion" + "\\autorizados\\" + cod_fact1;

                    zip.AddFile(path, "");
                    zip.AddFile(path1, "");
                    zip.Save(ruta + ".zip");

                } */

                if (sTipoComprobante == "NOTA_CREDITO")
                {
                    string cod_fact = "NCRED-" + sNumeroDoc + ".pdf";
                    string cod_fact1 = "NCRED-" + sNumeroDoc + ".xml";
                    string path = @"" + RutaDocs + "\\" + ambiente + "\\credito" + "\\ride\\" + cod_fact;
                    string path1 = @"" + RutaDocs + "\\" + ambiente + "\\credito" + "\\autorizados\\" + cod_fact1;

                    zip.AddFile(path, "");
                    zip.AddFile(path1, "");
                    zip.Save(ruta + ".zip");

                }


                //if (sTipoComprobante == "LIQ_COMPRA")
                //{
                //    string cod_fact = "LIQ-" + sNumeroDoc + ".pdf";
                //    string cod_fact1 = "LIQ-" + sNumeroDoc + ".xml";
                //    string path = @"" + RutaDocs + "\\" + ambiente + "\\credito" + "\\ride\\" + cod_fact;
                //    string path1 = @"" + RutaDocs + "\\" + ambiente + "\\credito" + "\\autorizados\\" + cod_fact1;

                //    zip.AddFile(path, "");
                //    zip.AddFile(path1, "");
                //    zip.Save(ruta + ".zip");

                //}


                if (Directory.Exists(ruta))
                {
                    Directory.Delete(ruta, true);
                }
                Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");


            }
            else
            {
                if (e.CommandName == "EnviaEmail")
                {
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    objUsario objUse = (objUsario)Session["usuarios"];


                    for (int i = 0; i < grdDetalleFact.Rows.Count; i++)
                    {
                        grdDetalleFact.Rows[i].BackColor = System.Drawing.Color.White;
                    }

                    int rowNum = int.Parse(e.CommandArgument.ToString());
                    grdDetalleFact.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;

                    lblRazonSocial.Visible = true;
                    lblEmail.Visible = true;
                    txtRazonSocial.Visible = true;
                    txtRazonSocial.BackColor = System.Drawing.Color.Aqua;
                    txtEmail.Visible = true;
                    txtEmail.BackColor = System.Drawing.Color.Aqua;
                    cmbEnvia.Visible = true;

                    txtRazonSocial.Text = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblRazonSocial")).Text;
                    lblNumeroDoc.Text = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblNumero")).Text;
                    lblTipoComprobante.Text = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblComprobante")).Text;
                    lblNumeroAutorizacion.Text = ((Label)grdDetalleFact.Rows[rowNum].FindControl("lblAutorizacion")).Text;

                    if (lblTipoComprobante.Text == "FACTURA")
                    {
                        DataSet dtCorreo = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select email "
                                                                        + "from cc_elec_cabeceran where numero_autorizacion='" + lblNumeroAutorizacion.Text + "'"
                                                                        + " AND DOCUMENTO='01'", out sError);
                        if (dtCorreo.Tables[0].Rows[0].ToString().Length != 0)
                        {
                            txtEmail.Text = dtCorreo.Tables[0].Rows[0]["email"].ToString();
                        }
                        else
                        {
                            txtEmail.Text = "No tiene Correo";
                        }

                    }

                    if (lblTipoComprobante.Text == "RETENCION")
                    {
                        DataSet dtCorreo = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select email "
                                                                        + "from cc_elec_cabecera_reten where numero_autorizacion='" + lblNumeroAutorizacion.Text + "'", out sError);

                        if (dtCorreo.Tables[0].Rows[0].ToString().Length != 0)
                        {
                            txtEmail.Text = dtCorreo.Tables[0].Rows[0]["email"].ToString();
                        }
                        else
                        {
                            txtEmail.Text = "No tiene Correo";
                        }

                    }

                    if (lblTipoComprobante.Text == "NOTA_CREADITO")
                    {
                        DataSet dtCorreo = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("select email "
                                                                        + "from cc_elec_cabecera_reten where numero_autorizacion='" + lblNumeroAutorizacion.Text + "'"
                                                                        + " AND DOCUMENTO='04'", out sError);

                        if (dtCorreo.Tables[0].Rows[0].ToString().Length != 0)
                        {
                            txtEmail.Text = dtCorreo.Tables[0].Rows[0]["email"].ToString();
                        }
                        else
                        {
                            txtEmail.Text = "No tiene Correo";
                        }

                    }

                    txtEmail.Focus();

                }
            }
        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }



    }

    protected void grdDetalleFact_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /*if (e.Row.RowType == DataControlRowType.DataRow)
        {
            grdDetalleFact.HeaderRow.Cells[0].Visible = false;
            grdDetalleFact.HeaderRow.Cells[1].Visible = false;
            grdDetalleFact.HeaderRow.Cells[2].Visible = false;
            grdDetalleFact.HeaderRow.Cells[3].Visible = false;
            grdDetalleFact.HeaderRow.Cells[4].Visible = false;
            grdDetalleFact.HeaderRow.Cells[5].Visible = false;
            grdDetalleFact.HeaderRow.Cells[6].Visible = false;
            grdDetalleFact.HeaderRow.Cells[7].Visible = false;

            if (e.Row.RowIndex == 0)
                e.Row.Style.Add("height", "20px");
        }*/

    }
    protected void cmdLimpiar_Click(object sender, EventArgs e)
    {


                txtEstablecimiento.Text = "";
                txtPuntoEmision.Text = "";
                txtSecuencialDesde.Text = "";
                txtSecuencialHasta.Text = "";
                txtAutorizacion.Text = "";
                txtCedulaRuc.Text = "";

                lblRazonSocial.Visible = false;
                lblEmail.Visible = false;
                txtRazonSocial.Visible = false;
                txtEmail.Visible = false;
                cmbEnvia.Visible = false;

                //Enfoco en el primer TextBox
                this.cmdBuscarComp.Focus();
    }
    protected void cmbEnvia_Click(object sender, EventArgs e)
    {
        string mensaje = "", Telefono = "", Remitente = "", Asunto = "", Email = "", WebMail = "", WebMailPass = "";

        DataSet dt1 = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("SELECT * FROM MENSAJES_CORREO_FACTURACION", out sError);
        if (sError.Length == 0)
        {
            if (dt1.Tables[0].Rows.Count != 0)
            {
                mensaje = dt1.Tables[0].Rows[0]["MENSAJE"].ToString();
                Telefono = dt1.Tables[0].Rows[0]["TELEFONO_EMPRESA"].ToString();
                Remitente = dt1.Tables[0].Rows[0]["REMITENTE"].ToString();
                WebMail = dt1.Tables[0].Rows[0]["EMAIL_ADMIN"].ToString();
                WebMailPass = dt1.Tables[0].Rows[0]["EMAIL_ADMIN_PASS"].ToString();
                Asunto = dt1.Tables[0].Rows[0]["ASUNTO"].ToString();
                Asunto = Asunto.Replace("|asunto|", "Facturacion Electronica");
            }
        }
        else
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CORREO ELECTRONICO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CORREO ELECTRONICO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(WebMail, Remitente, Encoding.UTF8);

        ////////////////////////////////////////////

        string Mensaje, SMS, smsError;

        SMS = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if (lblTipoComprobante.Text == "FACTURA")
            {

                if (sError.Length == 0)
                {
                    if (txtEmail.Text.Length != 0)
                    {
                        char[] delimiterChars = { ',' };
                        string[] words = txtEmail.Text.Split(delimiterChars);

                        for (int i = 0; i < words.Length; i++)
                        {
                            mail.To.Add(words[i]);
                        }

                    }
                    else
                    {
                        SMS = "Tiene que actualizar su correo electrónico para el envio....";
                        return;
                    }
                }
                else
                {
                    sError = "ERROR : CARGAR CORREO ELECTRONICO <br> Se produjo un error al momento de acceder. <br> Por su Seguridad no prosiga e informe a la Tapitex Cia. Ltda.";
                    return;
                }

            }

            if (lblTipoComprobante.Text == "RETENCION")
            {

                if (sError.Length == 0)
                {
                    if (txtEmail.Text.Length != 0)
                    {
                        char[] delimiterChars = { ',' };
                        string[] words = txtEmail.Text.Split(delimiterChars);

                        for (int i = 0; i < words.Length; i++)
                        {
                            mail.To.Add(words[i]);
                        }
                    }
                    else
                    {
                        SMS = "Tiene que actualizar su correo electrónico para el envio....";
                        return;
                    }
                }
                else
                {
                    sError = "ERROR : CARGAR CORREO ELECTRONICO <br> Se produjo un error al momento de acceder. <br> Por su Seguridad no prosiga e informe a la Tapitex Cia. Ltda.";
                    return;
                }

            }


            if (lblTipoComprobante.Text == "NOTA_CREDITO")
            {

                if (sError.Length == 0)
                {
                    if (txtEmail.Text.Length != 0)
                    {
                        char[] delimiterChars = { ',' };
                        string[] words = txtEmail.Text.Split(delimiterChars);

                        for (int i = 0; i < words.Length; i++)
                        {
                            mail.To.Add(words[i]);
                        }
                    }
                    else
                    {
                        SMS = "Tiene que actualizar su correo electrónico para el envio....";
                        return;
                    }
                }
                else
                {
                    sError = "ERROR : CARGAR CORREO ELECTRONICO <br> Se produjo un error al momento de acceder. <br> Por su Seguridad no prosiga e informe a la Tapitex Cia. Ltda.";
                    return;
                }

            }

            string sError1, sServCorreoSaliente, sCorreoEnvia, sUserCorreo, sPassCorreo;
            int Port;
            DataSet dt = (new clsFacturacion((objGeneral)Session["servidor"])).CargaDatosSQL("SELECT * FROM CONF_CORREO_FACTURACION", out sError1);

            if (dt.Tables[0].Rows.Count != 0)
            {
                sServCorreoSaliente = dt.Tables[0].Rows[0]["SERV_CORREO_SALIENTE"].ToString();
                Port = Convert.ToInt16(dt.Tables[0].Rows[0]["PUERTO"].ToString());
                sCorreoEnvia = dt.Tables[0].Rows[0]["CORREO_ENVIA"].ToString();
                sUserCorreo = dt.Tables[0].Rows[0]["USU_CORREO"].ToString();
                sPassCorreo = dt.Tables[0].Rows[0]["CORREO_ADMIN_PASS"].ToString();

            }


            //Configurando el cliente SMTP
            SmtpClient client = new SmtpClient();
            client.Host = dt.Tables[0].Rows[0]["SERV_CORREO_SALIENTE"].ToString(); 
            client.Port = Convert.ToInt16(dt.Tables[0].Rows[0]["PUERTO"].ToString()); 
            client.EnableSsl = Convert.ToBoolean(dt.Tables[0].Rows[0]["SSL"].ToString());
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = true;
            client.Credentials = new NetworkCredential(WebMail, WebMailPass);
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes("Contenido de Comprobante Electronico."));//ESTE CODIGO PERMITE ENVIAR UN ARCHIVO ADJUNTO

            //Enviando correo
            mail.Subject = Asunto;
            mail.IsBodyHtml = true;

            string IMG = "<table style=" + "width:40%" + "> " +
                             "<tr> " +
                               "<td style=" + "text-align:center" + "> " +
                                  "<img src='cid:ImagenEncabezado'  width='300' height='100'/> " +
                               "</td> " +
                             "</tr> " +
                          "</table>" +
                          " <br><br><br>" +
                          "<table>" +
                              "<tr> " +
                                  "<td style=" + "text-align:justify" + "> " +
                                     mensaje + "<br><br>" +
                                  "</td> " +
                              "</tr>" +
                              "<tr>" +
                                  "<td> " +
                                     "Telefono: " + Telefono + "<br><br>" +
                                  "</td> " +
                              "</tr>" +
                              "<tr>" +
                                  "<td> " +
                                     "Fecha de Ingreso: " + System.DateTime.Now +
                                  "</td> " +
                              "</tr> " +
                          "</table>" +
                          "<br><br><br>" +
                          "<table style=" + "width:40%" + "> " +
                          "<tr> " +
                               "<td style=" + "text-align:center" + "> " +
                                  "<img src='cid:ImagenPiePagina' width='300' height='100' /> " +
                               "</td> " +
                             "</tr> " +
                          "</table>";


            AlternateView ImageEn = AlternateView.CreateAlternateViewFromString(IMG, Encoding.UTF8, MediaTypeNames.Text.Html);
            mail.AlternateViews.Add(ImageEn);
            
            
            
            string ruta, rutaPrin;

            string ambiente = "produccion";
            string RutaDocs = @"C:\DocumentosSri";

            if (lblTipoComprobante.Text == "FACTURA")
            {
                string cod_fact = "FACT-" + lblNumeroDoc.Text + ".pdf";
                string cod_fact1 = "FACT-" + lblNumeroDoc.Text + ".xml";
                string path = @"" + RutaDocs + "\\" + ambiente + "\\facturacion" + "\\ride\\" + cod_fact;
                string path1 = @"" + RutaDocs + "\\" + ambiente + "\\facturacion" + "\\autorizados\\" + cod_fact1;

                //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                mail.Attachments.Add(new Attachment(path));
                mail.Attachments.Add(new Attachment(path1));
            }

            if (lblTipoComprobante.Text == "RETENCION")
            {
                string cod_fact = "RET-" + lblNumeroDoc.Text + ".pdf";
                string cod_fact1 = "RET-" + lblNumeroDoc.Text + ".xml";
                string path = @"" + RutaDocs + "\\" + ambiente + "\\retencion" + "\\ride\\" + cod_fact;
                string path1 = @"" + RutaDocs + "\\" + ambiente + "\\retencion" + "\\autorizados\\" + cod_fact1;
                //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                mail.Attachments.Add(new Attachment(path));
                mail.Attachments.Add(new Attachment(path1));

            }

            if (lblTipoComprobante.Text == "NOTA_CREDITO")
            {
                string cod_fact = "NCRED-" + lblNumeroDoc.Text + ".pdf";
                string cod_fact1 = "NCRED-" + lblNumeroDoc.Text + ".xml";
                string path = @"" + RutaDocs + "\\" + ambiente + "\\credito" + "\\ride\\" + cod_fact;
                string path1 = @"" + RutaDocs + "\\" + ambiente + "\\credito" + "\\autorizados\\" + cod_fact1;
                //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                mail.Attachments.Add(new Attachment(path));
                mail.Attachments.Add(new Attachment(path1));

            }


            if (lblTipoComprobante.Text == "GUIA_REMISION")
            {
                string cod_fact = "GREM-" + lblNumeroDoc.Text + ".pdf";
                string cod_fact1 = "GREM-" + lblNumeroDoc.Text + ".xml";
                string path = @"" + RutaDocs + "\\" + ambiente + "\\remision" + "\\ride\\" + cod_fact;
                string path1 = @"" + RutaDocs + "\\" + ambiente + "\\remision" + "\\autorizados\\" + cod_fact1;
                //ES PARA AGREGAR EL ARCHIVO ADJUNTO
                mail.Attachments.Add(new Attachment(path));
                mail.Attachments.Add(new Attachment(path1));

            }

            ServicePointManager.ServerCertificateValidationCallback = delegate(object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
            {
                return true;
            };
            client.Send(mail);
            if (sError.Length == 0)
            {
                OKMessageBox1.ShowMessage("Correo enviado!", "Correo");
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CORREO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CORREO");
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
            sError = "Exception : CORREO ELECTRONICO <br> Se produjo un error al momento de acceder. <br> Por su Seguridad no prosiga e informe a Tapitex Cia. Ltda.";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CORREO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CORREO");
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
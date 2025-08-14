using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosFacilito;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using System.Net;
using CapaDeValidacion;

public partial class FACILITO_FACILITO : System.Web.UI.Page
{
    string sError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C_RECAUDACION_FACILITO";

    const string PRINTER_COMMANDS = "-PrinterCommands";

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        if (!IsPostBack)
        {
            preparaImpresionComandos();

            string sMensajeError, sEtiqueta;
            DataSet ds;

            TabContainer2.ActiveTabIndex = 0;
            TabContainer2.Tabs[2].Visible = false;

            try
            {
                CargarBilletes(out sMensajeError, out sEtiqueta);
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


                //--V VENTANILLA W WEB A APP
                //--1 PRUEBAS 2 PRODUCCION

                DatosEmpresa("V", "2", out sMensajeError, out sEtiqueta);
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

                TipoServcio("CEL", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlTipoServicio.DataTextField = "DESCRIPCION_SERVICIO";
                    ddlTipoServicio.DataValueField = "CODIGO_SERVICIO";

                    ddlTipoServicio.DataSource = ds.Tables[0];
                    ddlTipoServicio.DataBind();

                    ddlTipoServicio_SelectedIndexChanged(null, null);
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

                TipoServcio("T", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlTipoServiciosBusca.DataTextField = "DESCRIPCION_SERVICIO";
                    ddlTipoServiciosBusca.DataValueField = "CODIGO_SERVICIO";

                    ddlTipoServiciosBusca.DataSource = ds.Tables[0];
                    ddlTipoServiciosBusca.DataBind();

                    ddlTipoServiciosBusca_SelectedIndexChanged(null, null);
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

                Productos("3", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlServiciosEtapa.DataTextField = "NOMBRE_PRODUCTO";
                    ddlServiciosEtapa.DataValueField = "ID_PRODUCTO";

                    ddlServiciosEtapa.DataSource = ds.Tables[0];
                    ddlServiciosEtapa.DataBind();

                    ddlServiciosEtapa_SelectedIndexChanged(null, null);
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


                Productos("4", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlServicioCentroSur.DataTextField = "NOMBRE_PRODUCTO";
                    ddlServicioCentroSur.DataValueField = "ID_PRODUCTO";

                    ddlServicioCentroSur.DataSource = ds.Tables[0];
                    ddlServicioCentroSur.DataBind();

                    ddlServicioCentroSur_SelectedIndexChanged(null, null);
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

                Productos("9", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlCNEL.DataTextField = "NOMBRE_PRODUCTO";
                    ddlCNEL.DataValueField = "ID_PRODUCTO";

                    ddlCNEL.DataSource = ds.Tables[0];
                    ddlCNEL.DataBind();

                    ddlCNEL_SelectedIndexChanged(null, null);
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

                Productos("10", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlPensionesAli.DataTextField = "NOMBRE_PRODUCTO";
                    ddlPensionesAli.DataValueField = "ID_PRODUCTO";

                    ddlPensionesAli.DataSource = ds.Tables[0];
                    ddlPensionesAli.DataBind();

                    ddlPensionesAli_SelectedIndexChanged(null, null);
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

                sServiciosCodigo(out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlServicioAzogues.DataTextField = "NOMBRE_PRODUCTO";
                    ddlServicioAzogues.DataValueField = "ID_PRODUCTO";

                    ddlServicioAzogues.DataSource = ds.Tables[0];
                    ddlServicioAzogues.DataBind();

                    ddlServicioAzogues_SelectedIndexChanged(null, null);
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

                sServiciosCodigoEtafashion(out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlEtafashion.DataTextField = "NOMBRE_PRODUCTO";
                    ddlEtafashion.DataValueField = "ID_PRODUCTO";

                    ddlEtafashion.DataSource = ds.Tables[0];
                    ddlEtafashion.DataBind();

                    ddlEtafashion_SelectedIndexChanged(null, null);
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

                sServiciosCodigoVarios(out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlServiciosVarios.DataTextField = "NOMBRE_PRODUCTO";
                    ddlServiciosVarios.DataValueField = "ID_PRODUCTO";

                    ddlServiciosVarios.DataSource = ds.Tables[0];
                    ddlServiciosVarios.DataBind();

                    ddlServiciosVarios_SelectedIndexChanged(null, null);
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

                Totales("1", "", out ds, out sMensajeError, out sEtiqueta);//**RECARGAS
                if (sMensajeError.Length == 0)
                {
                    lblTotalRecargas.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("2", "", out ds, out sMensajeError, out sEtiqueta);//***PLANES
                if (sMensajeError.Length == 0)
                {
                    lblTotalPlanes.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("3", "", out ds, out sMensajeError, out sEtiqueta);//***ETAPA
                if (sMensajeError.Length == 0)
                {
                    lblTotalETAPA.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("4", "", out ds, out sMensajeError, out sEtiqueta);//***CENTRO SUR
                if (sMensajeError.Length == 0)
                {
                    lblTotalCENTROSUR.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("9", "", out ds, out sMensajeError, out sEtiqueta);//***CENTRO SUR
                if (sMensajeError.Length == 0)
                {
                    lblTotalCNEL.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("10", "", out ds, out sMensajeError, out sEtiqueta);//***CENTRO SUR
                if (sMensajeError.Length == 0)
                {
                    lblTotalPensionesAli.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("99", "", out ds, out sMensajeError, out sEtiqueta);//***LUZ AGUA AZOGUES
                if (sMensajeError.Length == 0)
                {
                    lblTotalLuzAguaAzogues.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                Totales("-1", txtCodServicioEtafashion.Text, out ds, out sMensajeError, out sEtiqueta);//**ETAFASHION
                if (sMensajeError.Length == 0)
                {
                    lblTotalEtafashion.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

                try
                {
                    Totales("-1", txtCodProductoVarios.Text.Substring(0, 10), out ds, out sMensajeError, out sEtiqueta);//**VARIOS
                    if (sMensajeError.Length == 0)
                    {
                        lblTotalVarios.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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
                catch (Exception ex)
                { }

                Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//****TOTAL RECAUDACION
                if (sMensajeError.Length == 0)
                {
                    lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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


                rblTipoBusqueda_SelectedIndexChanged(null, null);

                dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
                ViewState.Add("serie", dtSerie);
                grdSeries.DataSource = dtSerie;
                grdSeries.DataBind();

                lblValorDesgloseSeries.Text = "NEW";

                dsTransacciones.dtSeriesBilletesDataTable dtSerie50 = new dsTransacciones.dtSeriesBilletesDataTable();
                ViewState.Add("serie50", dtSerie50);
                grdSeries50.DataSource = dtSerie50;
                grdSeries50.DataBind();

                lblValorDesgloseSeries50.Text = "NEW";
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }
        }
    }

    private void sServiciosCodigo(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;
        try
        {
            ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select id_producto,  tipo_control || ':' ||nombre_producto  nombre_producto " +
                                                                                       "from serv_productos " +
                                                                                       "where codigo_producto in('0012061004', '0011941005') " +
                                                                                       "and estado_producto = 'A'", out sError));
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : SERVICIOS AZOGUES";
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

            sEtiqueta = "Exception :  SERVICIOS AZOGUES";
            sMensajeError = "Ha ocurrido un error al momento de cargar los servicios." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void sServiciosCodigoEtafashion(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;
        try
        {
            ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select id_producto,  tipo_control || ':' ||nombre_producto  nombre_producto " +
                                                                                       "from serv_productos " +
                                                                                       "where codigo_producto in('0011081025')" +
                                                                                       "and estado_producto = 'A'", out sError));
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : SERVICIOS AZOGUES";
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

            sEtiqueta = "Exception :  SERVICIOS AZOGUES";
            sMensajeError = "Ha ocurrido un error al momento de cargar los servicios." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void sServiciosCodigoVarios(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;
        try
        {
            ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select id_producto,  tipo_control || ':' ||nombre_producto  nombre_producto " +
                                                                                       " from serv_productos " +
                                                                                       " where codigo_producto in ('0012881012') " +
                                                                                       " and estado_producto = 'A'", out sError));
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : SERVICIOS VARIOS";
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

            sEtiqueta = "Exception :  SERVICIOS VARIOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar los servicios." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }
    }

    private void Totales(string sCodigoServicio, string sCodigoProducto, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).DatosTotales(sCodigoServicio, sCodigoProducto, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : TOTALES";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TOTALES";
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

            sEtiqueta = "Exception :  TOTALES";
            sMensajeError = "Ha ocurrido un error al momento de recupera los totales de la recaudación." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void CargarBilletes(out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsProcedimientosFACILITO(objGen)).CargarDatosEfectivo(objUse.SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdBilletes.DataSource = dt1.Tables[0];
                grdBilletes.Visible = true;
                grdBilletes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR BILLETES";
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

            sEtiqueta = "Exception : CARGAR BILLETES";
            sMensajeError = "Ha ocurrido un error al momento de cargar el deglose de los billetes." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void DatosEmpresa(string sTipoPlataforma, string sAmbiente, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).DatosEmpresa(sTipoPlataforma, ((objUsario)Session["usuarios"]).SCodSuc, sAmbiente, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblTraceSW.Text = ds.Tables[0].Rows[0]["TRACE_SW"].ToString();
                    lblTokenData.Text = ds.Tables[0].Rows[0]["TOKEN_DATA"].ToString();
                    lblAbaAdquiriente.Text = ds.Tables[0].Rows[0]["ABA_ADQUIRENTE"].ToString();
                    lblCodigoTerminalEmp.Text = ds.Tables[0].Rows[0]["CODIGO_TERMINAL_SUCURSAL"].ToString();
                    lblOperador.Text = ds.Tables[0].Rows[0]["OPERADOR"].ToString();
                    lblSbdPassword.Text = ds.Tables[0].Rows[0]["SBD_PASSWORD"].ToString();
                    lblSbdUsuario.Text = ds.Tables[0].Rows[0]["SBD_USUARIO"].ToString();

                    lblNumeroCuentaDeposito.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    lblTipoRecaudacion.Text = ds.Tables[0].Rows[0]["TIPO_RECAUDACION"].ToString();

                    lblTipoServicioBancario.Text = ds.Tables[0].Rows[0]["SERVICIO_BANCARIO"].ToString();

                    lblTimeOUT.Text = ds.Tables[0].Rows[0]["TIMEOUT"].ToString();

                    if (lblTimeOUT.Text.Length == 0)
                    {
                        sEtiqueta = "MENSAJE : CARGAR DATOS EMPRESA";
                        sMensajeError = "No existe configurado el tiempo de espera para guardar las transaccines. Por favor informar a sistemas...";
                    }

                    if (lblTipoRecaudacion.Text.Length == 0)
                    {
                        sEtiqueta = "MENSAJE : CARGAR DATOS EMPRESA";
                        sMensajeError = "No existe configurado el tipo de la transacción en la tabla --serv_datos_empresa--";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE : CARGAR DATOS EMPRESA";
                    sMensajeError = "No existe configurado los datos de la empresa en la tabla --serv_datos_empresa--";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS EMPRESA";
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

            sEtiqueta = "Exception :  CARGAR DATOS EMPRESA";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos de la Emprsa." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void TipoServcio(string sCodigoParametro, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;
        try
        {
            ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).ListaTipoProductos(sCodigoParametro, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : TIPOS PRODUCTOS RECARGAS";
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

            sEtiqueta = "Exception :  TIPOS PRODCUTOS RECARGAS";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Tipos de Productos." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void Productos(string sCodigoServico, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).ListaProductosV2(sCodigoServico, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : CARGAR PRODUCTOS RECARGAS";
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

            sEtiqueta = "Exception :  CARGAR PRODCUTOS RECARGAS";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Productos." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void SecuenciaNum(out string sNumeroSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        sNumeroSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).Secuencia(out sError);
            if (sError.Length == 0)
            {
                sNumeroSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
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

            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de cargar la secuencia" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void InfoProductosRecarga(string sIdProducto, out string sCodigoProducto, out string sTipoTrxConsulta, out string sTipoTrxPago,
                                      out string sTipoTrxReverso, out string sIdAuxiliar,
                                      out string sCodigoProductoTRX, out string sCodigoTransaccionTRX, out string sCodigoConceptoTRX,
                                      out string sMensajeError, out string sEtiqueta)
    {
        sCodigoProducto = "";
        sTipoTrxConsulta = "";
        sTipoTrxPago = "";
        sTipoTrxReverso = "";
        sIdAuxiliar = "";

        sCodigoProductoTRX = "";
        sCodigoTransaccionTRX = "";
        sCodigoConceptoTRX = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).DatosProductosV2(sIdProducto, out sError);
            if (sError.Length == 0)
            {
                sTipoTrxConsulta = ds.Tables[0].Rows[0]["TIPO_TRX_CONSULTA"].ToString();
                sTipoTrxPago = ds.Tables[0].Rows[0]["TIPO_TRX_PAGO"].ToString();
                sTipoTrxReverso = ds.Tables[0].Rows[0]["TIPO_TRX_REVERSO"].ToString();
                sIdAuxiliar = ds.Tables[0].Rows[0]["ID_AUXILIAR"].ToString();
                sCodigoProducto = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();

                sCodigoProductoTRX = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_TRX"].ToString();
                sCodigoTransaccionTRX = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_TRX"].ToString();
                sCodigoConceptoTRX = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_TRX"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS PRODUCTOS";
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

            sEtiqueta = "Exception :  CARGAR DATOS PRODUCTOS";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Productos." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void InfoProductosReverso(string sCodigoProducto, out string sTipoTrxConsulta, out string sTipoTrxPago,
                                      out string sTipoTrxReverso, out string sIdAuxiliar,
                                      out string sCodigoProductoREVTRX, out string sCodigoTransaccionREVTRX, out string sCodigoConceptoREVTRX,
                                      out string sMensajeError, out string sEtiqueta)
    {
        sTipoTrxConsulta = "";
        sTipoTrxPago = "";
        sTipoTrxReverso = "";
        sIdAuxiliar = "";

        sCodigoProductoREVTRX = "";
        sCodigoTransaccionREVTRX = "";
        sCodigoConceptoREVTRX = "";

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).DatosProductosV2(sCodigoProducto, out sError);
            if (sError.Length == 0)
            {
                sTipoTrxConsulta = ds.Tables[0].Rows[0]["TIPO_TRX_CONSULTA"].ToString();
                sTipoTrxPago = ds.Tables[0].Rows[0]["TIPO_TRX_PAGO"].ToString();
                sTipoTrxReverso = ds.Tables[0].Rows[0]["TIPO_TRX_REVERSO"].ToString();
                sIdAuxiliar = ds.Tables[0].Rows[0]["ID_AUXILIAR"].ToString();

                sCodigoProductoREVTRX = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_REV_TRX"].ToString();
                sCodigoTransaccionREVTRX = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_REV_TRX"].ToString();
                sCodigoConceptoREVTRX = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REV_TRX"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS PRODUCTOS REVERSO";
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

            sEtiqueta = "Exception :  CARGAR DATOS PRODUCTOS REVERSO";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Productos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ValoresRecargas(string sCodigoServico, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).DatosValoresRecargasV2(sCodigoServico, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : CARGAR PRODUCTOS RECARGAS";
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

            sEtiqueta = "Exception :  CARGAR VALORES RRECARGAS";
            sMensajeError = "Ha ocurrido un error al momento de recupera los valores de la recarga." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void Habilitar(bool bTrueFalse)
    {
        btnConsultar.Enabled = bTrueFalse;
        divNombreRecargas.Visible = bTrueFalse;
        lblNombreRecargas.Text = null;
        divCedulaRuc.Visible = bTrueFalse;
        lblCedulaRucRecargas.Text = null;
        divComision.Visible = bTrueFalse;
        txtComisionRecargas.Text = null;
        divValorPagado.Visible = bTrueFalse;
        txtValorPagado.Text = null;
    }

    private void NuevoRecargas()
    {
        txtNumeroCelular.Text = null;
        lblNombreRecargas.Text = null;
        lblCedulaRucRecargas.Text = null;
        txtValorPagado.Text = null;
        txtComisionRecargas.Text = null;
        txtMotoPagarRecargas.Text = null;
    }

    private void NuevoEtapa()
    {
        txtCodigoReferenciaEtapa.Text = null;
        lblNombreBeneEtapa.Text = null;
        lblCedulaRucBeneEtapa.Text = null;
        txtValorPagadoBeneEtapa.Text = null;
        txtComisionBeneEtapa.Text = null;
        txtValorTotoBeneEtapa.Text = null;
    }

    private void NuevoCentrSur()
    {
        txtReferenciaCentroSur.Text = null;
        lblNombreBeneCentroSur.Text = null;
        lblCedRucBeneCentroSur.Text = null;
        txtValorPagadoCentroSur.Text = null;
        txtComisionCentroSur.Text = null;
        txtValorTotalCentroSur.Text = null;
    }

    private void NuevoAzogues()
    {
        txtReferenciaAzogues.Text = null;
        lblNombreBeneAzogues.Text = null;
        lblCedulaRucBeneAzogues.Text = null;
        txtValorPagadoAzogues.Text = null;
        txtComisionAzogues.Text = null;
        txtValorTotalAzogues.Text = null;
        txtNombrePerRealizaTRXAzo.Text = null;
        txtCedulaPerRealizaTRXAzo.Text = null;
        txtObservacionesTRXAzo.Text = null;
        txtMontoPagarAzo.Text = null;

        grdRubrosAzogues.DataSource = null;
        grdRubrosAzogues.DataBind();
    }

    private void NuevoEtafashion()
    {
        txtReferenciaEtafashion.Text = null;
        lblNombreBeneEtafashion.Text = null;
        lblCedulaRUCBeneEtafashion.Text = null;
        txtValorPagadoEtafashion.Text = null;
        txtComisionEtafashion.Text = null;
        txtValorTotalEtafashion.Text = null;
        txtNombrePerRealizaTRXEtafashion.Text = null;
        txtCedulaPerRealizaTRXEtafashion.Text = null;
        txtObservacionesTRXETA.Text = null;
        txtMontoPagarEtafashion.Text = null;

        grdRubrosEtafashion.DataSource = null;
        grdRubrosEtafashion.DataBind();
    }

    private void NuevoCNEL()
    {
        txtReferenciaCNEL.Text = null;
        lblNombreBeneCNEL.Text = null;
        lblCedulaRUCBeneCNEL.Text = null;
        txtValorPagadoCNEL.Text = null;
        txtComisionCNEL.Text = null;
        txtValorTotalCNEL.Text = null;
        txtNombrePerRealizaTRXCNEL.Text = null;
        txtCedulaPerRealizaTRXCNEL.Text = null;
        txtObservacionesTRXCNEL.Text = null;
        txtMontoPagarCNEL.Text = null;
    }

    private void NuevoPensionesAlimenticias()
    {
        txtReferenciaPenAli.Text = null;
        lblNombreBenePenAli.Text = null;
        lblCedulaRUCBenePenAli.Text = null;
        txtValorPagadoPenAli.Text = null;
        txtComisionPenAli.Text = null;
        txtValorTotalPenAli.Text = null;
        txtNombrePerRealizaTRXPenAli.Text = null;
        txtCedulaPerRealizaTRXPenAli.Text = null;
        txtObservacionesTRXPenAli.Text = null;
        txtMontoPagarPenAli.Text = null;
        txtNumeroCuotasPenAli.Text = null;
        txtIDOrdenPenAli.Text = null;

        ddlPensionesAli.SelectedIndex = 0;
    }

    private void NuevoVarios()
    {
        txtCodigoReferenciaVarios.Text = null;
        lblNombreBeneVarios.Text = null;
        lblCedulaRucBeneVarios.Text = null;
        txtValorPagadoBeneVarios.Text = null;
        txtComisionBeneVarios.Text = null;
        txtValorTotoBeneVarios.Text = null;
    }

    private void ListaPagos(string sTipoBusqueda, string sCodigoServicio, string sCodigoProducto, string sFechaIncial, string sFechaFinal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).ListaPagos(sTipoBusqueda, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                         ((objUsario)Session["usuarios"]).SCodAge, sCodigoServicio, sCodigoProducto, sFechaIncial, sFechaFinal, out sError);
            if (sError.Length == 0)
            {
                grdRegistroPagos.DataSource = ds.Tables[0];
                grdRegistroPagos.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR REGISTRO PAGOS";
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

            sEtiqueta = "Exception :  CARGAR REGISTRO PAGOS";
            sMensajeError = "Ha ocurrido un error al momento de recupera los Pagos." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarConsulta(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccion, string sDatoFactura,
                                string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                decimal sImpuestos, byte sIndicadorReverso, short sMoneda, string sNombres, string sNumeroContrato,
                                string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                                string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sIdTramas, string sIDProducto,

                                out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                                out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                                out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                                out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                                out string sMensajeError, out string sEtiqueta)
    {
        string sPV_ERROR_AUDI = "", sERROR_AUDI = "";
        sEtiqueta = "";
        sMensajeError = "";

        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

        try
        {
            //--sSecuenciaAdquirente Codigo unico por cada consulta
            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaSalidaV2(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                                   sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccion, sDatoFactura,
                                                                                                   sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                                   sImpuestos, sIndicadorReverso, sMoneda, sNombres, sNumeroContrato,
                                                                                                   sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                                   sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                                   sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, "S",
                                                                                                   sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                                   "0", sIDProducto, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMA";
                sMensajeError = sError;
                return;
            }





            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GrabarTramaConsulta(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                            sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccion, sDatoFactura,
                                                                            sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                            sImpuestos, sIndicadorReverso, sMoneda, sNombres, sNumeroContrato,
                                                                            sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                            sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                            sValorPagado, sValorSubtotal, sValorTotal,
                                                                            sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                            sTipoTrama, "0", sIdTramas, int.Parse(lblTimeOUT.Text),

                                                                            out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                                            out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                                                            out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                                                            out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,

                                                                             out sPV_Error, out sError))
            {
                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirenteRet, SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", "-1", sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMA";
                    sMensajeError = sERROR_AUDI;
                    return;
                }


                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        if (SecuenciaSwitchRet == null)
                            SecuenciaSwitchRet = "0";

                        if (sSecuenciaAdquirenteRet == null)
                            sSecuenciaAdquirenteRet = "0";

                        if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                                sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                                sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                                sSecuenciaAdquirenteRet.Length == 0 ? "0" : sSecuenciaAdquirenteRet, SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                                sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                                ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                                ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                                "0", "-1", sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                        {
                            if (sPV_ERROR_AUDI.Length != 0)
                            {
                                sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA";
                                sMensajeError = sPV_ERROR_AUDI;
                                return;
                            }
                        }
                        else
                        {
                            sEtiqueta = "ERROR : GUARDAR TRAMA";
                            sMensajeError = sERROR_AUDI;
                            return;
                        }

                        sEtiqueta = "MENSAJE_BD : GUARDAR CONSULTA";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR CONSULTA";
                    sMensajeError = sError;
                }
            }
            else
            {
                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirenteRet.Length == 0 ? "0" : sSecuenciaAdquirenteRet, SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", "-1", sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMA";
                    sMensajeError = sERROR_AUDI;
                    return;
                }

                sEtiqueta = "ERROR : GUARDAR CONSULTA";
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

            sEtiqueta = "Exception :  GUARDAR CONSULTA";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos del socio." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }



    //******GUARDA LAS TRANCCION NOMAL***
    private void GuardarPagos(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                                string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, string sIDProducto,

                                string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante, string sValorEfectivo,
                                string sValorCheque, string sObservaciones, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                string sValorTransaCodDesglose, DataTable dtDinero, DataTable dtSeries,

                                out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,

                                out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                                out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                                out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                                out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                                out string sMensajeError, out string sEtiqueta)
    {
        string sPV_ERROR_AUDI = "", sERROR_AUDI = "";

        sEtiqueta = "";
        sMensajeError = "";

        sDevFecha = "";
        sDevConcep = "";
        sDevNumeTransaccion = "";

        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

        try
        {
            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaSalidaV2(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                                   sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccion, sDatoFactura,
                                                                                                   sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                                   sImpuestos, sIndicadorReversoPago, sMoneda, sNombres, sNumeroContrato,
                                                                                                   sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                                   sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                                   sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, "S",
                                                                                                   sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                                   "0", sIDProducto, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMA";
                sMensajeError = sError;
                return;
            }


            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GrabarTramaPago(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sCodigoTransaccionRev, sDatoFactura,
                                                                                sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                sImpuestos, sIndicadorReversoPago, sIndicadorReversoRev, sMoneda, sNombres, sNombresPago, sNumeroContrato,
                                                                                sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                sValorPagado, sValorSubtotal, sValorTotal,
                                                                                sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                sTipoTrama, sSecuenciaAdquiConsul, sIdTramas, int.Parse(lblTimeOUT.Text),

                                                                                //*****Datos Transacciones***
                                                                                sCodigoMoneda, sCodigoTipoCliente, sCodigoProducto, sCodigoTransaccion, sCodigoConcepto,
                                                                                sCuentaBancos, sNumeroCuenta, sIdentificacion, sNumeroComprobante, sValorEfectivo,
                                                                                sValorCheque, sObservaciones, sCedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa,
                                                                                sValorTransaCodDesglose, dtDinero, dtSeries,

                                                                               out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                                                                                //*************************

                                                                                out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                                                out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                                                                out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                                                                out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,

                                                                                 out sPV_Error, out sError))
            {
                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirente.ToString(), SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", "-1", sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA PAGO";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMA PAGO";
                    sMensajeError = sERROR_AUDI;
                    return;
                }


                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirente.ToString(), SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", "-1", sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                        {
                            if (sPV_ERROR_AUDI.Length != 0)
                            {
                                sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA PAGO OT";
                                sMensajeError = sPV_ERROR_AUDI;
                                return;
                            }
                        }
                        else
                        {
                            sEtiqueta = "ERROR : GUARDAR TRAMA PAGO OT";
                            sMensajeError = sERROR_AUDI;
                            return;
                        }

                        sEtiqueta = "MENSAJE_BD : GUARDAR PAGO";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR PAGO";
                    sMensajeError = sError;
                }
            }
            else
            {
                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirente.ToString(), SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", "-1", sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA PAGO OT";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMA PAGO OT";
                    sMensajeError = sERROR_AUDI;
                    return;
                }

                sEtiqueta = "ERROR : GUARDAR PAGO";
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

            sEtiqueta = "Exception :  GUARDAR PAGO";
            sMensajeError = "Ha ocurrido un error al momento de Guardar el Pago..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }


    //********GUARDA LAS OTRAS TRANSACCIONES****
    private void GuardarPagosOTRX(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                                string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, string sIDProducto,

                                //****Datos Transacciones OT
                                string sCodigoMoneda, string sCodigoProductoOT, string sCodigoOTTransacciones, string sCodigoConcepto, string sCuentaBancos, string sNumeroComprobante,
                                string sValorEfectivo, string sValorCheque, string sObservaciones, string sCodigoSucursalDestino, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                string sValorTransaCodDesglose, DataTable dtDinero, DataTable dtSeries, out string sDevFecha, out string sDevNumeTransaccion,
                                //*****

                                out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                                out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                                out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                                out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                                out string sMensajeError, out string sEtiqueta)
    {
        string sPV_ERROR_AUDI = "", sERROR_AUDI = "", sMensajeErrorWS = "", sOutIDTramas;

        sEtiqueta = "";
        sMensajeError = "";
        sDevFecha = "";
        sDevNumeTransaccion = "";

        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

        try
        {
            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaSalidaV2(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                                   sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sDatoFactura,
                                                                                                   sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                                   sImpuestos, sIndicadorReversoPago, sMoneda, sNombres, sNumeroContrato,
                                                                                                   sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                                   sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                                   sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, "S",
                                                                                                   sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                                   "0", sIDProducto, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA OT";
                    sMensajeError = sPV_Error;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMA OT";
                sMensajeError = sError;
                return;
            }

            if (sCodigoTransaccionRev == "N" || sCodigoTransaccionRev.Trim().Length == 0)
            {
                sCodigoTransaccionRev = "0";
            }

            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GrabarTramaPagoOT(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sCodigoTransaccionRev.Trim().Length == 0 ? "0" : sCodigoTransaccionRev, sDatoFactura,
                                                                                sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                sImpuestos, sIndicadorReversoPago, sIndicadorReversoRev, sMoneda, sNombres, sNombresPago, sNumeroContrato,
                                                                                sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                sValorPagado, sValorSubtotal, sValorTotal,
                                                                                sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                sTipoTrama, sSecuenciaAdquiConsul, sIdTramas, int.Parse(lblTimeOUT.Text),

                                                                                //*****Datos Transacciones***
                                                                                sCodigoMoneda, sCodigoProductoOT, sCodigoOTTransacciones, sCodigoConcepto, sCuentaBancos, sNumeroComprobante,
                                                                                sValorEfectivo, sValorCheque, sObservaciones, sCodigoSucursalDestino, sCedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa,
                                                                                sValorTransaCodDesglose, dtDinero, dtSeries,

                                                                                out sDevFecha, out sDevNumeTransaccion,
                                                                                //*************************

                                                                                out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                                                out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                                                                out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                                                                out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,

                                                                                out sOutIDTramas, out sMensajeErrorWS, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0 || sError.Length != 0)
                    sOutIDTramas = "-1";


                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                //----AUDITORIA--
                if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirente.ToString(), SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", sOutIDTramas, sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA PAGO OT";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMA PAGO OT";
                    sMensajeError = sERROR_AUDI;
                    return;
                }
                //--AUDITORIA--


                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (sMensajeErrorWS.Length == 0)
                        {
                            if (sCodigoResultado != "000")
                            {
                                sEtiqueta = "MENSAJE FACILITO";
                                sMensajeError = sCodigoResultado + " " + sMensaje;
                                log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sMensaje + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                            }
                            else
                            {
                                log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sMensaje + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                            }
                        }
                        else
                        {
                            sEtiqueta = "Exception : WS";
                            sMensajeError = sMensajeErrorWS;
                            log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sMensajeErrorWS + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR PAGO OT";
                        sMensajeError = sPV_Error;
                        log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sPV_Error + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR PAGO OT";
                    sMensajeError = sError;
                    log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sError + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
                }
            }
            else
            {
                if (sPV_Error.Length != 0 || sError.Length != 0)
                    sOutIDTramas = "-1";

                if (SecuenciaSwitchRet == null)
                    SecuenciaSwitchRet = "0";

                if (sSecuenciaAdquirenteRet == null)
                    sSecuenciaAdquirenteRet = "0";

                if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GuardaTramaEntradaV2("E", sCedularuc, sCodigoAutorizacionRet, sCodigoResultado, sCodPago,
                                                                                                        sComision.Equals("") ? 0 : sComision, sDireccion, sFechaCompensacion, sFechaTransaccionRet,
                                                                                                        sFechoraSwitch, sHoraTransaccionRet, sMensaje, sNombresRet, sProductoRet,
                                                                                                        sSecuenciaAdquirente.ToString(), SecuenciaSwitchRet, sTerminal, sTypeTrn, sValorTotalRet.Equals("") ? 0 : sValorTotalRet,
                                                                                                        sXmlAddRet, sXmlDataRet, sXmlFact, sXmlReplyConsulta, sXmlReplyPagos,
                                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                                        "0", sOutIDTramas, sTipoTrama, sServicioBancario.ToString(), sIDProducto, out sPV_ERROR_AUDI, out sERROR_AUDI))
                {
                    if (sPV_ERROR_AUDI.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR TRAMA PAGO OT";
                        sMensajeError = sPV_ERROR_AUDI;
                        return;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR TRAMA PAGO OT";
                    sMensajeError = sERROR_AUDI;
                    return;
                }

                sEtiqueta = "ERROR : GUARDAR PAGO OT";
                sMensajeError = sError;

                log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + sError + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
            }
        }
        catch (Exception ex)
        {
            string sMensajeErrorAudi, sEtiquetaAudi;

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            //--GUARDAMOS EL MENSAJE DE ERROR--
            log.Info("|CODIGO: " + sCodigoResultado + " |MENSAJE: " + ex + " |SECUENCIA:" + sSecuenciaAdquirente + "|");
            (new clsValidacion()).GuardarAuditoriaSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "C_RECAUDACION_FACILITO", "FACILITO.aspx.cs", "TRANSACCIONES", "" + ex, out sMensajeErrorAudi, out sEtiquetaAudi);

            sEtiqueta = "Exception :  GUARDAR PAGO OT";
            sMensajeError = "Ha ocurrido un error al momento de Guardar el Pago..." + "<br>" +
                            "Mensaje de Error: " + ex + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea;
        }
    }


    //******REVERSO DE TRANCCION NOMAL***
    private void GuardarReverso(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                                string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas,

                                string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante, string sValorEfectivo,
                                string sValorCheque, string sObservaciones, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,

                                out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,

                                out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                                out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                                out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                                out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                                out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        sDevFecha = "";
        sDevConcep = "";
        sDevNumeTransaccion = "";

        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

        try
        {
            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GrabarTramaReverso(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sCodigoTransaccionRev, sDatoFactura,
                                                                                sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                sImpuestos, sIndicadorReversoPago, sIndicadorReversoRev, sMoneda, sNombres, sNombresPago, sNumeroContrato,
                                                                                sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                sValorPagado, sValorSubtotal, sValorTotal,
                                                                                sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                sTipoTrama, sSecuenciaAdquiConsul, sIdTramas, int.Parse(lblTimeOUT.Text),

                                                                                //*****Datos Transacciones***
                                                                                sCodigoMoneda, sCodigoTipoCliente, sCodigoProducto, sCodigoTransaccion, sCodigoConcepto,
                                                                                sCuentaBancos, sNumeroCuenta, sIdentificacion, sNumeroComprobante, sValorEfectivo,
                                                                                sValorCheque, sObservaciones, sCedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa,

                                                                               out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                                                                                //*************************

                                                                                out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                                                out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                                                                out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                                                                out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,

                                                                                 out sPV_Error, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : REVERSO CONSULTA";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : REVERSO CONSULTA";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : REVERSO CONSULTA";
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

            sEtiqueta = "Exception :  REVERSO CONSULTA";
            sMensajeError = "Ha ocurrido un error al momento de realizar el Reverso..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }


    //********REVERSO DE OTRAS TRANSACCIONES****
    private void GuardarReversoOTRX(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sCodigoUsuario, string sCodigoEmpresa,
                                string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop, string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas,

                                //****Datos Transacciones OT
                                string sCodigoMoneda, string sCodigoProductoOT, string sCodigoOTTransacciones, string sCodigoConcepto, string sCuentaBancos, string sNumeroComprobante,
                                string sValorEfectivo, string sValorCheque, string sObservaciones, string sCodigoSucursalDestino, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,

                                out string sDevFecha, out string sDevNumeTransaccion,
                                //*****

                                out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                out string sDireccion, out string sFechaCompensacion, out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet,
                                out string sMensaje, out string sNombresRet, out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet,
                                out string sTerminal, out string sTypeTrn, out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet,
                                out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,
                                out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sDevFecha = "";
        sDevNumeTransaccion = "";

        sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
        sDireccion = ""; sFechaCompensacion = ""; sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = "";
        sMensaje = ""; sNombresRet = ""; sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = "";
        sTerminal = ""; sTypeTrn = ""; sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = "";
        sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";

        try
        {
            if ((new clsProcedimientosFACILITO((objGeneral)Session["servidor"])).GrabarTramaReversoOT(sAccion, sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente,
                                                                                sCodigoAutorizacion, sCodigoTerminal, sCodigoTransaccionPago, sCodigoTransaccionRev, sDatoFactura,
                                                                                sDatosTransaccionOrigi, sFechaHoraSwitch, sFechaTransaccion, sHoraTransaccion,
                                                                                sImpuestos, sIndicadorReversoPago, sIndicadorReversoRev, sMoneda, sNombres, sNombresPago, sNumeroContrato,
                                                                                sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                                                sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                                                sValorPagado, sValorSubtotal, sValorTotal,
                                                                                sCodigoUsuario, sCodigoEmpresa, sCodigoSucursal, sCodigoAgencia, sCodigoTerminalCoop,
                                                                                sTipoTrama, sSecuenciaAdquiConsul, sIdTramas, int.Parse(lblTimeOUT.Text),

                                                                                //*****Datos Transacciones***
                                                                                sCodigoMoneda, sCodigoProductoOT, sCodigoOTTransacciones, sCodigoConcepto, sCuentaBancos, sNumeroComprobante,
                                                                                sValorEfectivo, sValorCheque, sObservaciones, sCodigoSucursalDestino, sCedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa,

                                                                                out sDevFecha, out sDevNumeTransaccion,
                                                                                //*************************

                                                                                out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                                                out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet, out sMensaje,
                                                                                out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal, out sTypeTrn, out sValorTotalRet, out sXmlAddRet,
                                                                                out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta, out sXmlReplyPagos,

                                                                                out sPV_Error, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR CONSULTA OT";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR CONSULTA OT";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR CONSULTA OT";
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

            sEtiqueta = "Exception :  GUARDAR CONSULTA OT";
            sMensajeError = "Ha ocurrido un error al momento de Gurdar el Pago..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" + sError + sPV_Error +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }


    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    private void Impresiones(string sCodigoSecuencia, int sNumeroComprobantes)
    {
        try
        {
            DataSet ds = ((new clsProcedimientosFACILITO(((objGeneral)Session["servidor"]))).DatosImpresionComprobante(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSecuencia, out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS IMPRESIÓN");
                return;
            }

            int iposY = 0;
            int iposX = 0;

            string xmlString, sNumeroFactura, xmlStringADD, sXMLDATA,
                   sLinea1XMLADD = "", sLinea2XMLADD = "", sLinea3XMLADD = "", sLinea4XMLADD = "",
                   sLinea5XMLADD = "", sLinea6XMLADD = "", sLinea7XMLADD = "", sLinea8XMLADD = "", sLinea9XMLADD = "";

            string sPRIORIDAD_XMLDATA = "", sPERIODO_XMLDATA = "", sMEDIDOR_XMLDATA = "", sID_DEMANDANDADO_XMLDATA = "", sDEMANDANDADO_XMLDATA = "", sVALOR_PAGADO_XMLDATA = "",
                   sID_PAGO_XMLDATA = "", sID_TRANSACCION_XMLDATA = "", sPAGOPARCIAL_XMLDATA = "", sTIPO_XMLDATA = "", sCEDULA_XMLDATA = "", sACCIONES_XMLDATA = "",
                   sRUBRO_118_XMLDATA = "", sRUBRO_124_XMLDATA = "", sRUBRO_127_XMLDATA = "";

            xmlString = ds.Tables[0].Rows[0]["XML_FACT"].ToString();
            xmlStringADD = ds.Tables[0].Rows[0]["XML_ADD_RET"].ToString();
            sXMLDATA = ds.Tables[0].Rows[0]["XML_DATA"].ToString();

            xmlString = xmlString.Replace("< ", "<");
            xmlString = xmlString.Replace(" >", ">");
            xmlString = xmlString.Replace("</ ", "</");

            iposX = xmlString.IndexOf("<DATOS_FACT>");
            iposY = xmlString.IndexOf("</DATOS_FACT>");

            iposX = xmlString.IndexOf("<LINEA_5>") + 9;
            iposY = xmlString.IndexOf("</LINEA_5>");

            try
            {
                sNumeroFactura = xmlString.Substring(iposX, iposY - iposX);
            }
            catch (Exception ex)
            {
                sNumeroFactura = "";
            }


            if (ds.Tables[0].Rows[0]["CODIGO_SERVICIO"].ToString() == "--")
            {
                xmlStringADD = xmlStringADD.Replace("< ", "<");
                xmlStringADD = xmlStringADD.Replace(" >", ">");
                xmlStringADD = xmlStringADD.Replace("</ ", "</");

                iposX = xmlStringADD.IndexOf("<LINEA_1>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_1>");//--R
                sLinea1XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_2>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_2>");//--Nombre del Banco
                sLinea2XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_3>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_3>");//---Ruc del Banco
                sLinea3XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_4>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_4>");//---Nombre de la Oficina
                sLinea4XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_5>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_5>");//---Direccion
                sLinea5XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_6>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_6>");//---Cod. Activa
                sLinea6XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_7>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_7>");//---Identificador Deuda
                sLinea7XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_8>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_8>");//---Codigo Instalacion
                sLinea8XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_9>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_9>");//--Descripcion detalle
                sLinea9XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);
            }

            if (ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString() == "0011081025")//--DATOS IMPRESION ETAFASHION
            {
                xmlStringADD = xmlStringADD.Replace("< ", "<");
                xmlStringADD = xmlStringADD.Replace(" >", ">");
                xmlStringADD = xmlStringADD.Replace("</ ", "</");

                iposX = xmlStringADD.IndexOf("<LINEA_1>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_1>");//--N
                sLinea1XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_2>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_2>");//--CLTID
                sLinea2XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_4>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_4>");//---CODIGO ACTIVA
                sLinea4XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringADD.IndexOf("<LINEA_5>") + 9;
                iposY = xmlStringADD.IndexOf("</LINEA_5>");//---VALIDACION
                sLinea5XMLADD = xmlStringADD.Substring(iposX, iposY - iposX);
            }

            if (ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString() == "0011191027")//--PENSIONES ALIMENTICIAS
            {
                iposX = 0;
                iposY = 0;

                sXMLDATA = sXMLDATA.Replace("< ", "<");
                sXMLDATA = sXMLDATA.Replace(" >", ">");
                sXMLDATA = sXMLDATA.Replace("</ ", "</");

                iposX = sXMLDATA.IndexOf("<PRIORIDAD>") + 11;
                iposY = sXMLDATA.IndexOf("</PRIORIDAD>");//-
                if (iposY != -1)
                    sPRIORIDAD_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sPRIORIDAD_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<PERIODO>") + 9;
                iposY = sXMLDATA.IndexOf("</PERIODO>");//-
                if (iposY != -1)
                    sPERIODO_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sPERIODO_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<MEDIDOR>") + 9;
                iposY = sXMLDATA.IndexOf("</MEDIDOR>");//-
                if (iposY != -1)
                    sMEDIDOR_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sMEDIDOR_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<ID_DEMANDANDADO>") + 17;
                iposY = sXMLDATA.IndexOf("</ID_DEMANDANDADO>");//-
                if (iposY != -1)
                    sID_DEMANDANDADO_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sID_DEMANDANDADO_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<DEMANDANDADO>") + 14;
                iposY = sXMLDATA.IndexOf("</DEMANDANDADO>");//-
                if (iposY != -1)
                    sDEMANDANDADO_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sDEMANDANDADO_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<VALOR_PAGADO>") + 14;
                iposY = sXMLDATA.IndexOf("</VALOR_PAGADO>");//-
                if (iposY != -1)
                    sVALOR_PAGADO_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sVALOR_PAGADO_XMLDATA = "";

                try
                {
                    iposX = sXMLDATA.IndexOf("<ID_PAGO>") + 9;
                    iposY = sXMLDATA.IndexOf("</ID_PAGO>");//-
                    if (iposY != -1)
                        sID_PAGO_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                    else
                        sID_PAGO_XMLDATA = "";
                }
                catch (Exception ex)
                {
                    sID_PAGO_XMLDATA = "";
                }

                iposX = sXMLDATA.IndexOf("<ID_TRANSACCION>") + 16;
                iposY = sXMLDATA.IndexOf("</ID_TRANSACCION>");//-
                if (iposY != -1)
                    sID_TRANSACCION_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sID_TRANSACCION_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<PAGOPARCIAL>") + 13;
                iposY = sXMLDATA.IndexOf("</PAGOPARCIAL>");//-
                if (iposY != -1)
                    sPAGOPARCIAL_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sPAGOPARCIAL_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<TIPO>") + 6;
                iposY = sXMLDATA.IndexOf("</TIPO>");//-
                if (iposY != -1)
                    sTIPO_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sTIPO_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<CEDULA>") + 8;
                iposY = sXMLDATA.IndexOf("</CEDULA>");//-
                if (iposY != -1)
                    sCEDULA_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sCEDULA_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<ACCIONES>") + 10;
                iposY = sXMLDATA.IndexOf("</ACCIONES>");//-
                if (iposY != -1)
                    sACCIONES_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sACCIONES_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<RUBRO_118>") + 11;
                iposY = sXMLDATA.IndexOf("</RUBRO_118>");//-
                if (iposY != -1)
                    sRUBRO_118_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sRUBRO_118_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<RUBRO_124>") + 11;
                iposY = sXMLDATA.IndexOf("</RUBRO_124>");//-
                if (iposY != -1)
                    sRUBRO_124_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sRUBRO_124_XMLDATA = "";

                iposX = sXMLDATA.IndexOf("<RUBRO_127>") + 11;
                iposY = sXMLDATA.IndexOf("</RUBRO_127>");//-
                if (iposY != -1)
                    sRUBRO_127_XMLDATA = sXMLDATA.Substring(iposX, iposY - iposX);
                else
                    sRUBRO_127_XMLDATA = "";
            }


            string s;
            List<string> L = new List<string>();

            /*string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);*/

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = (" " + "RED DE SERVICIOS FACILITO");
            L.Add(s);

            s = (" COOPERATIVA " + ds.Tables[1].Rows[0]["NOMBRE"].ToString());
            L.Add(s);

            s = (" RUC: " + ds.Tables[1].Rows[0]["RUC"].ToString());
            L.Add(s);

            s = (" COMPROBANTE DE RECAUDACION DE " + ds.Tables[0].Rows[0]["NOMBRE_PRODUCTO"].ToString());
            L.Add(s);
            s = (" Comprobante Nro:" + ds.Tables[0].Rows[0]["SECUENCIA_ADQUIRENTE"].ToString());
            L.Add(s);

            s = (" Referecia: " + ds.Tables[0].Rows[0]["REFERENCIA"].ToString());
            L.Add(s);

            if (ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString() == "0011191027")//---PENSIONES ALIMENTICIAS
            {
                s = (" Id Transaccion: " + sID_TRANSACCION_XMLDATA);
                L.Add(s);
            }

            if (ds.Tables[0].Rows[0]["CODIGO_SERVICIO"].ToString() != "1" && ds.Tables[0].Rows[0]["CODIGO_SERVICIO"].ToString() != "5")//***1 Recargas 2 Planes 3 ETAPA 4 CENTRO SUR
            {
                s = (" Nombre: " + ds.Tables[0].Rows[0]["NOMBRES"].ToString());
                L.Add(s);
                s = (" Cedula: " + ds.Tables[0].Rows[0]["CEDULARUC"].ToString());
                L.Add(s);

                if (ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString() == "0011081025")//--DATOS IMPRESION ETAFASHION
                {
                    s = (" " + sLinea5XMLADD);//--VALIDACION
                    L.Add(s);
                    s = (" " + sLinea2XMLADD);//--CLTID
                    L.Add(s);
                    s = (" " + sLinea4XMLADD);//--CODIGO ACTIVA
                    L.Add(s);
                }

                if (ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString() == "0011191027")//---PENSIONES ALIMENTICIAS
                {
                    s = (" Id Alimentante: " + sID_DEMANDANDADO_XMLDATA);
                    L.Add(s);

                    s = (" Alimentante: " + sDEMANDANDADO_XMLDATA);
                    L.Add(s);
                }

            }

            s = (" --------------------------------");
            L.Add(s);

            s = (" Agencia: " + ds.Tables[0].Rows[0]["NOMBRE_SUCURSAL"].ToString());
            L.Add(s);

            s = (" Usuario: " + ((objUsario)Session["usuarios"]).SNomApe);
            L.Add(s);

            s = (" Sec.Local/SW: " + ds.Tables[0].Rows[0]["SECUENCIA_ADQUIRENTE"].ToString() + "/" + ds.Tables[0].Rows[0]["SECUENCIA_SWITCH_RET"].ToString());
            L.Add(s);

            s = (" Fecha Hora: " + ds.Tables[0].Rows[0]["FECHA_INGRESO"].ToString());
            L.Add(s);

            if (ds.Tables[0].Rows[0]["CODIGO_SERVICIO"].ToString() == "--")//---Datos para el comprobante de ETAPA
            {
                s = (" " + sLinea2XMLADD);//---Nombre del Banco
                L.Add(s);

                s = (" " + sLinea3XMLADD);//--Ruc del Banco
                L.Add(s);

                s = (" " + sLinea4XMLADD);//--Oficiana
                L.Add(s);

                s = (" " + sLinea5XMLADD);//--Direccion
                L.Add(s);

                s = (" " + sLinea6XMLADD);//--Cod. Activa
                L.Add(s);

                s = (" " + sLinea7XMLADD);//--Identificador Deuda
                L.Add(s);

                s = (" " + sLinea8XMLADD);//--Codigo Instalacion
                L.Add(s);

                s = (" " + sLinea9XMLADD);//--Descripcion detalle
                L.Add(s);

                /*s = (" ESTE  COMPROBANTE NO ES VALIDO PARA EFECTOS\n" +
                     " TRIBUTARIOS. EL USUARIO DISPONE QUE ETAPA EP\n" +
                     " MANTENGA EN CUSTODIA SU COMPROBANTE DE VENTA \n" +
                     " HASTA QUE SEA RETIRADO EN CUALQUIER VENTANILLA\n" +
                     " DE LA EMPRESA(CLAUSULA 5TA) DE ACUERDO A \n " +
                     " RESOLUCION NO.NAC - DGERCG12 - 00105 \n" +
                     " DEL SRI PUBLICADA EN REGISTRO OFICIAL NO. 666,\n" +
                     " LAS INSTITUCIONES FINANCIERAS TIENEN \n" +
                     " LA OBLIGATORIEDAD DE EMITIR LOS COMPROBANTES DE VENTAS,\n" +
                     " RETENCION Y DOCUMENTOS COMPLEMENTARIOS UNICAMENTE  A TRAVES\n" +
                     " DE MENSAJE DE DATOS Y FIRMADOS ELECTRONICAMENTE.EL BANCO PONE\n" +
                     " A SU DISPOSICION LA OPCION DE CONSULTA DOCUMENTOS TRIBUTARIOS EN:\n" +
                     " WWW.BANCODELPACIFICO.COM INGRESE SU IDENTIFICACION,\n " +
                     " EL NUMERO DEL DOCUMENTO TRANSACCIONAL, SELECCIONE \n" +
                     " EL TIPO DE DOCUMENTO  TRIBUTARIO QUE SE DESEA IMPRIMIR Y RESPALDAR.\n" +
                     " IDENTIFICACION:9999999999999T");//--Descripcion detalle
                L.Add(s);*/

                s = (" --------------------------------");
                L.Add(s);
            }

            s = ("");
            L.Add(s);

            s = (" VALOR RECUDADO:   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR_PAGADO"].ToString()).ToString("###,##0.00").PadLeft(7));
            L.Add(s);
            s = (" COMISION:         " + Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR_SUBTOTAL"].ToString()).ToString("###,##0.00").PadLeft(7));
            L.Add(s);

            s = ("                   " + "__________");
            L.Add(s);
            s = (" TOTAL:            " + Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR_TOTAL"].ToString()).ToString("###,##0.00").PadLeft(7));
            L.Add(s);

            s = (" MENSAJE: " + ds.Tables[0].Rows[0]["MENSAJE"].ToString());
            L.Add(s);

            if (sNumeroFactura.Length != 0)
            {
                s = (" " + sNumeroFactura);
                L.Add(s);
            }

            //---Datos de la ultima factura de la centro sur
            if (ds.Tables[0].Rows[0]["CODIGO_SERVICIO"].ToString() == "4")//***Tipo de servicio 4 CENTRO SUR
            {
                string xmlStringXML_ADD, sCuentaActiva, sNumeroMedidor = "", sDireccionServicio = "", sDirDistrCant = "", sValConsumoKWh = "", sLecturaActual = "",
                      sClienteHorario = "", sMesesPendientes = "", sMontoEnergia = "", sMontoSubsidios = "", sMontoComerc = "", sMontoAlumbrado = "", sTotalSEyAP = "",
                      sTotalPendientes = "", sMontoBomberos = "", sMontoBasura = "", sTotalTerceros = "", sTotalElectricidad = "", sTotalPagar = "", sMontoCoccionElect = "",
                      sMontoCalentAgua = "", sMontoTarifaElectrica = "", sMontoTarifaDignidad = "";

                xmlStringXML_ADD = ds.Tables[0].Rows[0]["XML_ADD"].ToString();

                xmlStringXML_ADD = xmlString.Replace("< ", "<");
                xmlStringXML_ADD = xmlString.Replace(" >", ">");
                xmlStringXML_ADD = xmlString.Replace("</ ", "</");

                iposX = xmlString.IndexOf("<RUBROS>");
                iposY = xmlString.IndexOf("</RUBROS>");

                iposX = xmlStringXML_ADD.IndexOf("<CuentaActiva>") + 14;
                iposY = xmlStringXML_ADD.IndexOf("</CuentaActiva>");
                sCuentaActiva = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<NumeroMedidor>") + 15;
                iposY = xmlStringXML_ADD.IndexOf("</NumeroMedidor>");
                sNumeroMedidor = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<DireccionServicio>") + 19;
                iposY = xmlStringXML_ADD.IndexOf("</DireccionServicio>");
                sDireccionServicio = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<DirDistrCant>") + 14;
                iposY = xmlStringXML_ADD.IndexOf("</DirDistrCant>");
                sDirDistrCant = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<ValConsumoKWh>") + 15;
                iposY = xmlStringXML_ADD.IndexOf("</ValConsumoKWh>");
                sValConsumoKWh = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<LecturaActual>") + 15;
                iposY = xmlStringXML_ADD.IndexOf("</LecturaActual>");
                sLecturaActual = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<ClienteHorario>") + 16;
                iposY = xmlStringXML_ADD.IndexOf("</ClienteHorario>");
                sClienteHorario = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MesesPendientes>") + 17;
                iposY = xmlStringXML_ADD.IndexOf("</MesesPendientes>");
                sMesesPendientes = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoEnergia>") + 14;
                iposY = xmlStringXML_ADD.IndexOf("</MontoEnergia>");
                sMontoEnergia = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoSubsidios>") + 16;
                iposY = xmlStringXML_ADD.IndexOf("</MontoSubsidios>");
                sMontoSubsidios = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoComerc>") + 13;
                iposY = xmlStringXML_ADD.IndexOf("</MontoComerc>");
                sMontoComerc = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoAlumbrado>") + 15;
                iposY = xmlStringXML_ADD.IndexOf("</MontoAlumbrado>");
                sMontoAlumbrado = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<TotalSEyAP>") + 12;
                iposY = xmlStringXML_ADD.IndexOf("</TotalSEyAP>");
                sTotalSEyAP = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<TotalPendientes>") + 17;
                iposY = xmlStringXML_ADD.IndexOf("</TotalPendientes>");
                sTotalPendientes = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoBomberos>") + 15;
                iposY = xmlStringXML_ADD.IndexOf("</MontoBomberos>");
                sMontoBomberos = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoBasura>") + 13;
                iposY = xmlStringXML_ADD.IndexOf("</MontoBasura>");
                sMontoBasura = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<TotalTerceros>") + 15;
                iposY = xmlStringXML_ADD.IndexOf("</TotalTerceros>");
                sTotalTerceros = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<TotalElectricidad>") + 19;
                iposY = xmlStringXML_ADD.IndexOf("</TotalElectricidad>");
                sTotalElectricidad = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<TotalPagar>") + 12;
                iposY = xmlStringXML_ADD.IndexOf("</TotalPagar>");
                sTotalPagar = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoCoccionElect>") + 19;
                iposY = xmlStringXML_ADD.IndexOf("</MontoCoccionElect>");
                sMontoCoccionElect = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoCalentAgua>") + 17;
                iposY = xmlStringXML_ADD.IndexOf("</MontoCalentAgua>");
                sMontoCalentAgua = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoTarifaElectrica>") + 22;
                iposY = xmlStringXML_ADD.IndexOf("</MontoTarifaElectrica>");
                sMontoTarifaElectrica = xmlStringXML_ADD.Substring(iposX, iposY - iposX);

                iposX = xmlStringXML_ADD.IndexOf("<MontoTarifaDignidad>") + 21;
                iposY = xmlStringXML_ADD.IndexOf("</MontoTarifaDignidad>");
                sMontoTarifaDignidad = xmlStringXML_ADD.Substring(iposX, iposY - iposX);


                s = ("*****DETALLE DE LA ULTIMA FACTURA*****");
                L.Add(s);
                s = ("Numero de Medidor:                   " + sNumeroMedidor);
                L.Add(s);
                s = ("Direccion Servicio:                  " + sDireccionServicio);
                L.Add(s);
                s = ("Direc.Distr.Canton:                  " + sDirDistrCant);
                L.Add(s);
                s = ("Lectura Actual:                      " + sLecturaActual);
                L.Add(s);
                s = ("Meses Pendientes:                    " + sMesesPendientes);
                L.Add(s);

                s = ("(1) SERVICIO ELECTRICO Y ALUMBRADO");
                L.Add(s);
                s = ("Monto Energia:                       " + sMontoEnergia);
                L.Add(s);
                s = ("Subsidios:                           " + sMontoSubsidios);
                L.Add(s);
                s = ("Comercializacion:                    " + sMontoComerc);
                L.Add(s);
                s = ("Alumbrado Publico:                   " + sMontoAlumbrado);
                L.Add(s);
                s = ("TOTAL SERVICIO Y ALUMBRADO PUBLICO : " + sTotalSEyAP);
                L.Add(s);

                s = ("(2) TOTAL VALORES PENDIENTES:        " + sTotalPendientes);
                L.Add(s);

                s = ("(3) RECAUDACION POR TERCEROS");
                L.Add(s);
                s = ("Contribucion Bomberos:               " + sMontoBomberos);
                L.Add(s);
                s = ("Recoleccion Basura:                  " + sMontoBasura);
                L.Add(s);
                s = ("TOTAL RECAUDACION POR TERCEROS:      " + sTotalTerceros);
                L.Add(s);

                s = ("VALOR ELECTRICIDAD:                  " + sTotalElectricidad);
                L.Add(s);
                s = ("VALOR A PAGAR(1)+(2)+(3):            " + sTotalPagar);
                L.Add(s);

                s = ("SUBSIDIOS DE ESTADO");
                L.Add(s);
                s = ("Coccion Electrica:                   " + sMontoCoccionElect);
                L.Add(s);
                s = ("Calentamiento de Agua:               " + sMontoCalentAgua);
                L.Add(s);
                s = ("Tarifa Electricidad:                 " + sMontoTarifaElectrica);
                L.Add(s);
                s = ("Tarifa Dignidad:                     " + sMontoTarifaDignidad);
                L.Add(s);
            }

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("----------------------------");
            L.Add(s);
            s = ("      Recibi Conforme");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" Descargue sus facturas electronicas en \n" +
             " www.facilito.com.ec/DocumentosElectronicos");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);

            agregarTexto(L, sNumeroComprobantes);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  IMPRIMIR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ImpresionReverso(string sCodigoSecuencia)
    {
        try
        {
            DataSet ds = ((new clsProcedimientosFACILITO(((objGeneral)Session["servidor"]))).DatosImpresionComprobante(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSecuencia, out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS IMPRESIÓN");
                return;
            }

            string s;
            List<string> L = new List<string>();

            string ESC = "0x1B"; //ESC byte in hex notation

            s = ESC + "0x40"; //Initializes the printer (ESC @) la arroba es "0x04"
            L.Add(s);

            s = ESC + "!" + "0x04"; //LETRA CONDENSADA
            L.Add(s);

            s = ("    " + ds.Tables[1].Rows[0]["NOMBRE"].ToString());
            L.Add(s);

            s = ("    " + ds.Tables[1].Rows[0]["RUC"].ToString());
            L.Add(s);

            s = (" COMPROBANTE DE REVERSO");
            L.Add(s);
            s = (" Comprobante Nro:" + ds.Tables[0].Rows[0]["SECUENCIA_ADQUIRENTE"].ToString());
            L.Add(s);

            s = (" Oficina: " + ds.Tables[0].Rows[0]["NOMBRE_SUCURSAL"].ToString());
            L.Add(s);
            s = (" Servicio: " + ds.Tables[0].Rows[0]["NOMBRE_PRODUCTO"].ToString());
            L.Add(s);
            s = ("");
            L.Add(s);

            s = (" Numero: " + ds.Tables[0].Rows[0]["REFERENCIA"].ToString());
            L.Add(s);
            s = (" Nombre: " + ds.Tables[0].Rows[0]["NOMBRES"].ToString());
            L.Add(s);
            s = (" Cedula: " + ds.Tables[0].Rows[0]["CEDULARUC"].ToString());
            L.Add(s);

            s = (" Fecha/Hora Impresion:" + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));
            L.Add(s);

            s = ("");
            L.Add(s);

            s = (" TOTAL REVERSO:          " + Convert.ToDecimal(ds.Tables[0].Rows[0]["VALOR_TOTAL"].ToString()).ToString("###,##0.00").PadLeft(7));
            L.Add(s);

            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);
            s = ("");
            L.Add(s);

            s = ("----------------------------");
            L.Add(s);
            s = ("         Cajero(a)");
            L.Add(s);
            s = ("     " + ((objUsario)Session["usuarios"]).SNomApe);
            L.Add(s);

            agregarTexto(L, 1);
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  IMPRIMIR COMPROBANTE REVERSO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  IMPRIMIR COMPROBANTE REVERSO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void agregarTexto(List<string> L, int sNumeroComprobantes)
    {
        string texto = "";
        string NewLine = "0x0A"; //LF byte in hex notation

        if (sNumeroComprobantes == 1)
        {
            for (int i = 0; i < L.Count; i++)
                texto += L[i] + NewLine;
        }
        else
        {
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < L.Count; i++)
                    texto += L[i] + NewLine;
            }
        }

        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = texto;
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }

    private void preparaImpresionComandos()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);


            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        Impresiones(lblSecuenciaPagoOUT.Text, 2);
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {

        //*****VERIFICAR LOS DATOS DE LA TRASANCCION ANTES DE REALIZAR EL REVERSO
        string sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoREVTRX, sCodigoTransaccionREVTRX, sCodigoConceptoREVTRX, sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            InfoProductosReverso(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCodigoProductoGRDREGPAG")).Text,
                                  out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar, out sCodigoProductoREVTRX, out sCodigoTransaccionREVTRX, out sCodigoConceptoREVTRX,
                                 out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxReverso;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoReversoTN.Text = sCodigoProductoREVTRX;
                lblCodigoTransaReversoTN.Text = sCodigoTransaccionREVTRX;
                lblCodigoConceptoReversoTN.Text = sCodigoConceptoREVTRX;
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

            if (lblCodigoTransaReverso.Text == "N")
            {
                OKMessageBox1.ShowMessage("No se puede realizar el reverso de la transacción debido a que el servicio no lo permite.");
                return;
            }

            if (lblCodigoProductoReversoTN.Text.Length == 0 || lblCodigoTransaReversoTN.Text.Length == 0 || lblCodigoConceptoReversoTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede eliminar el pago debido a que no existe configurado las transacciones para el reverso...");
                return;
            }

            if (lblTipoRecaudacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se encuentra configurado el tipo de recaudación...");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                GuardarReverso("ELIMINAR", lblTraceSW.Text, lblTokenData.Text, "", ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblXmlDataGRDREGPAG")).Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                 lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 2, 2, 840, "", "", "0", "0", int.Parse(lblOperador.Text),
                                 ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCodigoProductoGRDREGPAG")).Text, ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblReferenciaGRDREGPAG")).Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text),
                                 0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorPagadoGRDREGPAG")).Text), Convert.ToDecimal(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorComisionGRDREGPAG")).Text),
                                 Convert.ToDecimal(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorTotalGRDREGPAG")).Text),
                                 ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                 ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "R", "0", ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblIdTramasGRDREGPAG")).Text,

                                 "1", "1", lblCodigoProductoReversoTN.Text, lblCodigoTransaReversoTN.Text, lblCodigoConceptoReversoTN.Text,
                                 "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA-REV:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text, ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorTotalGRDREGPAG")).Text,
                                 "0", "Servicio:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCodigoProductoGRDREGPAG")).Text + "-" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblProductoNombreGRDREGPAG")).Text + "-" +
                                      "Nombre:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblNombreGRDREGPAG")).Text + "-" +
                                      "Id:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCedulaRucGRDREGPAG")).Text + "-" +
                                      "Ref:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblReferenciaGRDREGPAG")).Text + "-" +
                                      "Id-Trama:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text, ".", ".",

                                 out sDevFecha, out sDevConcep, out sDevNumeTransaccion,

                                 out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                 out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                 out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                 out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El reverso se realizo exitosamente. ¿Desea Imprimir el comprobante?");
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

            if (lblTipoRecaudacion.Text == "OT")
            {
                GuardarReversoOTRX("ELIMINAR", lblTraceSW.Text, lblTokenData.Text, "", ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblXmlDataGRDREGPAG")).Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                 lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 2, 2, 840, "", "", "0", "0", int.Parse(lblOperador.Text),
                                 ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCodigoProductoGRDREGPAG")).Text, ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblReferenciaGRDREGPAG")).Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text),
                                 0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorPagadoGRDREGPAG")).Text), Convert.ToDecimal(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorComisionGRDREGPAG")).Text),
                                 Convert.ToDecimal(((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorTotalGRDREGPAG")).Text),
                                 ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                 ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "R", "0", "",

                                 "1", lblCodigoProductoReversoTN.Text, lblCodigoTransaReversoTN.Text, lblCodigoConceptoReversoTN.Text, "0", "SERVICIO-TRAMA-REV:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text,
                                 ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblValorTotalGRDREGPAG")).Text, "0", "Servicio:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCodigoProductoGRDREGPAG")).Text + "-" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblProductoNombreGRDREGPAG")).Text + "-" +
                                "Nombre:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblNombreGRDREGPAG")).Text + "-" +
                                "Id:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblCedulaRucGRDREGPAG")).Text + "-" +
                                "Ref:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblReferenciaGRDREGPAG")).Text + "-" +
                                "Id-Trama:" + ((Label)grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text, ((objUsario)Session["usuarios"]).SCodSuc, ".", ".",

                                out sDevFecha, out sDevNumeTransaccion,

                                 out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                 out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                 out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                 out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El reverso se realizo exitosamente. ¿Desea Imprimir el comprobante?");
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REALIZAR REVERSO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REALIZAR REVERSO");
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
        ImpresionReverso(lblSecuenciaPagoOUT.Text);
    }
    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        lblSecuenciaPagoOUT.Text = null;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodigoProducto.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtNumeroCelular.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodigoProducto.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreRecargas.Text = sNOMBRE;
                lblCedulaRucRecargas.Text = sCEDULARUC;
                txtValorPagado.Text = Convert.ToDecimal(sVALOR_TOTAL).ToString();
                txtComisionRecargas.Text = Convert.ToDecimal(sCOMISION).ToString();

                lblXMLDATAOUT.Text = sXML_DATA_OUT;
                txtValorTotalPagoRecarga.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagado.Text) + Convert.ToDecimal(txtComisionRecargas.Text)).ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CONSULTA RECARGAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA RECARGAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnRegistrarRecarga_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar la recarga debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodigoProducto.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (ddlTipoServicio.SelectedValue == "1" || ddlTipoServicio.SelectedValue == "5")
            {
                lblXMLDATAOUT.Text = null;
                txtValorPagado.Text = txtValorTotalPagoRecarga.Text;
                txtComisionRecargas.Text = "0";
                lblCedulaRucRecargas.Text = txtNumeroCelular.Text;
            }

            if (Convert.ToDecimal(txtMotoPagarRecargas.Text) != Convert.ToDecimal(txtValorTotalPagoRecarga.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "RECARGAS");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes, sNumBilletes50;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }
            // billetes 50
            sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();
                //dw["pv_denominacion_billete"] = ((Label)grdSeries50.Rows[i].FindControl("lblDenominacionGRDSERIES50")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes50.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoRecaudacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el tipo de recaudación. Por favor informar a sistemas...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }
            decimal dvalordepositoaltadenominacion = 0;
            decimal dvalordeposito50billete = 0;
            decimal dvalordeposito100billete = 0;
            if (lblValorDesgloseSeries.Text != "NEW")
            {
                dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
            }
            if (lblValorDesgloseSeries50.Text != "NEW")
            {
                dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
            }
            dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);

            //*****FUNCION PARA GUARDAR LAS TRANSCCIONES NORMALES*****
            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }
                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreRecargas.Text, "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtNumeroCelular.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagado.Text), Convert.ToDecimal(txtComisionRecargas.Text), Convert.ToDecimal(txtValorTotalPagoRecarga.Text),
                             ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodigoProducto.Text,

                             //---Datos Transacciones
                             "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                             "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA-" + sNumeroSecuencia, txtMotoPagarRecargas.Text,
                             "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlProductosRecarga.SelectedItem + "Nombre: " + lblNombreRecargas.Text + "Id:" + lblCedulaRucRecargas.Text + "Ref:" + txtNumeroCelular.Text + "-" + "Id-Trama:" + sNumeroSecuencia, lblCedulaRucRecargas.Text, lblNombreRecargas.Text,
                             dvalordepositoaltadenominacion.ToString(), dtB, dtSeries,
                             out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                             //-----

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("La Recarga se ha realizado exitosamente. ¿Dese Imprimir el Comprobante?");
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



            //*****FUNCION PARA GURDAR LAS OTRAS TRANSCCIONES*****
            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreRecargas.Text, "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtNumeroCelular.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagado.Text), Convert.ToDecimal(txtComisionRecargas.Text), Convert.ToDecimal(txtValorTotalPagoRecarga.Text),
                             ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodigoProducto.Text,

                             //---Datos Transacciones OTRX
                             "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "SERVICIO-TRAMA-" + sNumeroSecuencia,
                             txtMotoPagarRecargas.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlProductosRecarga.SelectedItem + "Nombre: " + lblNombreRecargas.Text + "Id:" + lblCedulaRucRecargas.Text + "Ref:" + txtNumeroCelular.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                             ((objUsario)Session["usuarios"]).SCodSuc, lblCedulaRucRecargas.Text.Length == 0 ? "0000000000000" : lblCedulaRucRecargas.Text, lblNombreRecargas.Text.Length == 0 ? "." : lblNombreRecargas.Text,
                             dvalordepositoaltadenominacion.ToString(), dtB, dtSeries,
                             out sDevFecha, out sDevNumeTransaccion,
                             //-----

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("La Recarga se ha realizado exitosamente. ¿Dese Imprimir el Comprobante?");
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

            Totales("1", "", out ds, out sMensajeError, out sEtiqueta);//***RECARGAS
            if (sMensajeError.Length == 0)
            {
                lblTotalRecargas.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("2", "", out ds, out sMensajeError, out sEtiqueta);//**PLANES
            if (sMensajeError.Length == 0)
            {
                lblTotalPlanes.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR PAGO RECARGAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR PAGO RECARGAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoServicio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;

            txtCodTipoServicio.Text = ddlTipoServicio.SelectedValue;

            Productos(txtCodTipoServicio.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (txtCodTipoServicio.Text == "5")
                {
                    DataTable dtProducto = new DataTable();

                    dtProducto.Columns.Add("NOMBRE_PRODUCTO");
                    dtProducto.Columns.Add("ID_PRODUCTO");

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (ds.Tables[0].Rows[i]["ID_producto"].ToString() == "0c3cffb9-319f-4fd7-8002-51b979aa6292")//--TVCABLE - (RECARGAS)
                        {
                            DataRow dw = dtProducto.NewRow();

                            dw["NOMBRE_PRODUCTO"] = ds.Tables[0].Rows[i]["NOMBRE_PRODUCTO"].ToString();
                            dw["ID_PRODUCTO"] = ds.Tables[0].Rows[i]["ID_PRODUCTO"].ToString();

                            dtProducto.Rows.Add(dw);
                        }
                    }

                    ddlProductosRecarga.DataTextField = "NOMBRE_PRODUCTO";
                    ddlProductosRecarga.DataValueField = "ID_PRODUCTO";

                    ddlProductosRecarga.DataSource = dtProducto;
                    ddlProductosRecarga.DataBind();

                    ddlProductosRecarga_SelectedIndexChanged(null, null);
                }
                else
                {

                    ddlProductosRecarga.DataTextField = "NOMBRE_PRODUCTO";
                    ddlProductosRecarga.DataValueField = "ID_PRODUCTO";

                    ddlProductosRecarga.DataSource = ds.Tables[0];
                    ddlProductosRecarga.DataBind();

                    ddlProductosRecarga_SelectedIndexChanged(null, null);
                }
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

            if (txtCodTipoServicio.Text == "1" || txtCodTipoServicio.Text == "5")
            {
                Habilitar(false);
                txtValorTotalPagoRecarga.Enabled = true;
            }
            else
            {
                Habilitar(true);
                txtValorTotalPagoRecarga.Text = null;
                txtMotoPagarRecargas.Text = null;
                txtValorTotalPagoRecarga.Enabled = false;

                CargarBilletes(out sMensajeError, out sEtiqueta);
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
        }
        catch (Exception ex)
        {
 
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlProductosRecarga_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sTipoControl, sNombreProducto;
        DataSet ds;
        ddlValoresRecargas.Visible = false;
        ddlValoresRecargas.SelectedIndex = 0;
        txtValorTotalPagoRecarga.Visible = true;

        txtCodigoProducto.Text = ddlProductosRecarga.SelectedValue;

        string[] IDTransaIP = new string[1];

        char[] delimiterChars = { ':' };
        string[] words = ddlProductosRecarga.SelectedItem.Text.Split(delimiterChars);

        sTipoControl = words[0];
        sNombreProducto = words[1];

        if (sTipoControl == "C")
        {
            ddlValoresRecargas.Visible = true;
            txtValorTotalPagoRecarga.Visible = false;
            ddlValoresRecargas.DataSource = null;
            ddlValoresRecargas.DataBind();

            ValoresRecargas(txtCodigoProducto.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlValoresRecargas.DataValueField = "VALOR";
                ddlValoresRecargas.DataTextField = "VALOR";

                ddlValoresRecargas.DataSource = ds.Tables[0];
                ddlValoresRecargas.DataBind();

                ddlValoresRecargas_SelectedIndexChanged(null, null);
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
            txtValorTotalPagoRecarga.Text = null;
            txtMotoPagarRecargas.Text = null;
            CargarBilletes(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }

        NuevoRecargas();
    }

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "reverso")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].BackColor = System.Drawing.Color.White;

            grdRegistroPagos.Rows[rowNum].BackColor = System.Drawing.Color.OrangeRed;

            lblNumRegREGPAG.Text = rowNum.ToString();

            SINOMessageBox2.ShowMessage("¿Esta seguro de realizar el reverso del pago?");
        }

        if (e.CommandName == "imprimir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            grdRegistroPagos.Rows[int.Parse(lblNumRegREGPAG.Text)].BackColor = System.Drawing.Color.White;

            grdRegistroPagos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            lblNumRegREGPAG.Text = rowNum.ToString();

            Impresiones(((Label)grdRegistroPagos.Rows[rowNum].FindControl("lblSecuenciaAdquirenteGRDREGPAG")).Text, 1);
        }
    }

    protected void ddlServiciosEtapa_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProductoEtapa.Text = ddlServiciosEtapa.SelectedValue;
        NuevoEtapa();
    }

    protected void btnConsultarEtapa_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodProductoEtapa.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtCodigoReferenciaEtapa.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodProductoEtapa.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBeneEtapa.Text = sNOMBRE;
                lblCedulaRucBeneEtapa.Text = sCEDULARUC;
                txtValorPagadoBeneEtapa.Text = Convert.ToDecimal(sVALOR_TOTAL).ToString();
                txtComisionBeneEtapa.Text = Convert.ToDecimal(sCOMISION).ToString();

                lblXMLDATAOUT.Text = sXML_DATA_OUT;
                txtValorTotoBeneEtapa.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoBeneEtapa.Text) + Convert.ToDecimal(txtComisionBeneEtapa.Text)).ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA ETAPA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA ETAPA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarPago_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar la recarga debido a que no existe la secuencia.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            InfoProductosRecarga(txtCodProductoEtapa.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            if (Convert.ToDecimal(txtMontoPagarETAPA.Text) != Convert.ToDecimal(txtValorTotoBeneEtapa.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "ETAPA");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoRecaudacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el tipo de recaudación. Por favor informar a sistemas...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (txtIDPersonaRealiTRXETAPA.Text.Length == 0 || txtNombrePerRealTRXETAPA.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneEtapa.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtCodigoReferenciaEtapa.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoBeneEtapa.Text), Convert.ToDecimal(txtComisionBeneEtapa.Text), Convert.ToDecimal(txtValorTotoBeneEtapa.Text),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodProductoEtapa.Text,

                            //---Datos Transaccion
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarETAPA.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServiciosEtapa.SelectedItem + "-" + "Nombre:" + lblNombreBeneEtapa.Text + "-" + "Id:" + lblCedulaRucBeneEtapa.Text + "-" + "Ref:" + txtCodigoReferenciaEtapa.Text + "-" + "Id-Trama:" + sNumeroSecuencia, txtIDPersonaRealiTRXETAPA.Text, txtNombrePerRealTRXETAPA.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //----

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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


            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                 lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneEtapa.Text, "0", "0", int.Parse(lblOperador.Text),
                                 sCodigoProductoFACILITO, txtCodigoReferenciaEtapa.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                 0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoBeneEtapa.Text), Convert.ToDecimal(txtComisionBeneEtapa.Text), Convert.ToDecimal(txtValorTotoBeneEtapa.Text),
                                 ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                 ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodProductoEtapa.Text,

                                 //---Datos Transacciones OTRX
                                 "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "SERVICIO-TRAMA:" + sNumeroSecuencia,
                                 txtMontoPagarETAPA.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServiciosEtapa.SelectedItem + "-" + "Nombre:" + lblNombreBeneEtapa.Text + "-" + "Id:" + lblCedulaRucBeneEtapa.Text + "-" + "Ref:" + txtCodigoReferenciaEtapa.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                 ((objUsario)Session["usuarios"]).SCodSuc, txtIDPersonaRealiTRXETAPA.Text, txtNombrePerRealTRXETAPA.Text,
                                 lblValorDesgloseSeries.Text, dtB, dtSeries,

                                 out sDevFecha, out sDevNumeTransaccion,
                                 //-----

                                 out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                 out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                 out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                 out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("La Recarga se ha realizado exitosamente. ¿Dese Imprimir el Comprobante?");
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

            Totales("3", "", out ds, out sMensajeError, out sEtiqueta);//***ETAPA
            if (sMensajeError.Length == 0)
            {
                lblTotalETAPA.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PAGO ETAPA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PAGO ETAPA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevoPagoEtapa_Click(object sender, EventArgs e)
    {
        ddlServiciosEtapa.SelectedIndex = 0;
        NuevoEtapa();
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlTipoServiciosBusca.Enabled = false;
        ddlServiciosBusca.Enabled = false;

        ddlTipoServiciosBusca.SelectedIndex = 0;
        ddlTipoServiciosBusca_SelectedIndexChanged(null, null);

        ddlServiciosBusca.SelectedIndex = 0;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "TS")
            ddlTipoServiciosBusca.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "S")
        {
            ddlTipoServiciosBusca.Enabled = true;
            ddlServiciosBusca.Enabled = true;
        }
    }

    protected void ddlTipoServiciosBusca_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        try
        {
            Productos(ddlTipoServiciosBusca.SelectedValue, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlServiciosBusca.DataTextField = "NOMBRE_PRODUCTO";
                ddlServiciosBusca.DataValueField = "ID_PRODUCTO";

                ddlServiciosBusca.DataSource = ds.Tables[0];
                ddlServiciosBusca.DataBind();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarTransacciones_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumRegREGPAG.Text = "0";

        ListaPagos(rblTipoBusqueda.SelectedValue, ddlTipoServiciosBusca.SelectedValue, ddlServiciosBusca.SelectedValue, TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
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

    protected void ddlServicioCentroSur_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodServicioCentroSur.Text = ddlServicioCentroSur.SelectedValue;
    }

    protected void btnConsutarCentroSur_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioCentroSur.Text, out sCodigoProductoFACILITO,out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtReferenciaCentroSur.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodServicioCentroSur.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBeneCentroSur.Text = sNOMBRE;
                lblCedRucBeneCentroSur.Text = sCEDULARUC;
                txtValorPagadoCentroSur.Text = Convert.ToDecimal(sVALOR_TOTAL).ToString();
                txtComisionCentroSur.Text = Convert.ToDecimal(sCOMISION).ToString();

                lblXMLDATAOUT.Text = sXML_DATA_OUT;
                txtValorTotalCentroSur.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoCentroSur.Text) + Convert.ToDecimal(txtComisionCentroSur.Text)).ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA CENTRO SUR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA CENTRO SUR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevoCentroSur_Click(object sender, EventArgs e)
    {
        NuevoCentrSur();
    }

    protected void btnGuardarPagoCenSur_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar la recarga debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioCentroSur.Text,out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (Convert.ToDecimal(txtMontoPagarCS.Text) != Convert.ToDecimal(txtValorTotalCentroSur.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "CENTRO SUR");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneCentroSur.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtReferenciaCentroSur.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoCentroSur.Text), Convert.ToDecimal(txtComisionCentroSur.Text), Convert.ToDecimal(txtValorTotalCentroSur.Text),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioCentroSur.Text,

                            //----Datos Transaccion--
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarCS.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServicioCentroSur.SelectedItem + "-" + "Nombre:" + lblNombreBeneCentroSur.Text + "-" + "Id:" + lblCedRucBeneCentroSur.Text + "Ref:" + txtReferenciaCentroSur.Text + "-" + "Id-Trama:" + sNumeroSecuencia, txtCedulaPerRealizaTRXCS.Text, txtNombrePerRealizaTRXCS.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //------

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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


            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                     lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneCentroSur.Text, "0", "0", int.Parse(lblOperador.Text),
                                     sCodigoProductoFACILITO, txtReferenciaCentroSur.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                     0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoCentroSur.Text), Convert.ToDecimal(txtComisionCentroSur.Text), Convert.ToDecimal(txtValorTotalCentroSur.Text),
                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                     ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioCentroSur.Text,

                                     //---Datos Transacciones OTRX
                                     "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "REF:" + txtReferenciaCentroSur.Text + "-" + "ID-TRAMA:" + sNumeroSecuencia,
                                     txtMontoPagarCS.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServicioCentroSur.SelectedItem + "-" + "Nombre:" + lblNombreBeneCentroSur.Text + "-" + "Id:" + lblCedRucBeneCentroSur.Text + "Ref:" + txtReferenciaCentroSur.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                     ((objUsario)Session["usuarios"]).SCodSuc, txtCedulaPerRealizaTRXCS.Text, txtNombrePerRealizaTRXCS.Text,
                                     lblValorDesgloseSeries.Text, dtB, dtSeries,

                                     out sDevFecha, out sDevNumeTransaccion,
                                     //-----

                                     out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                     out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                     out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                     out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("La Recarga se ha realizado exitosamente. ¿Dese Imprimir el Comprobante?");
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

            Totales("4", "", out ds, out sMensajeError, out sEtiqueta);//**CENTRO SUR
            if (sMensajeError.Length == 0)
            {
                lblTotalCENTROSUR.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  PAGO CENTRO SUR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  PAGO CENTRO SUR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlValoresRecargas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtValorTotalPagoRecarga.Text = ddlValoresRecargas.SelectedValue;
    }

    protected void btnNuevoRecargas_Click(object sender, EventArgs e)
    {
        ddlTipoServicio.SelectedIndex = 0;
        ddlTipoServicio_SelectedIndexChanged(null, null);
        ddlProductosRecarga.SelectedIndex = 0;
        ddlProductosRecarga_SelectedIndexChanged(null, null);
        ddlValoresRecargas.SelectedIndex = 0;
        ddlValoresRecargas_SelectedIndexChanged(null, null);
        NuevoRecargas();
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        try
        {
            lblCantidadBilletes.Text = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
            lblCantidadBilletes50.Text = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok('" + txtaux1.Text + "');", true);
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : SALIR DESGLOSE "+ ex;

                return;
            }
            else
            {

                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnRegistrarBilletes_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

            txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

            dtDetalle.Clear();
            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();

            if (txtNumeroBilletes100.Text.Length != 0)
            {
                for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                {
                    dtDetalle.Rows.Add("1",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "100",//***valor
                                       ""//***serie_billete
                                        );

                    sSuma = sSuma + sValor;
                }
            }

            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();
            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

            #region billetes 50
            {
                txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                dtDetalle50.Clear();
                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();

                if (txtNumeroBilletes50.Text.Length != 0)
                {
                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma50 = sSuma50 + sValor50;
                    }
                }



                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();
                lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
            }
            #endregion

            ModalPopupExtender6.Show();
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: REGISTRO DE BILLETES DE $100", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: REGISTRO DE BILLETES DE $100");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas_Click(null, null);
    }

    protected void btnGenerarFilas_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            int sValor = 100, sSuma = 0;
            lblMensajeDesglose.Text = null;

            #region billetes 100
            if (grdSeries.Rows.Count == 0)//genera solo la primera vez
            {
                if (lblCantidadBilletes.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

                        lblValorDesgloseSeries.Text = null;


                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }

                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }


                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle.Clear();
                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma = sSuma + sValor;
                    }


                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ModalPopupExtender6.Show();
                    //return;
                }
                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                    txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                    sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < grdSeries.Rows.Count)
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont100 = grdSeries.Rows.Count;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text) - cont100; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);

                            ViewState["serie"] = dtDetalle;
                            grdSeries.DataSource = dtDetalle;
                            grdSeries.DataBind();
                            lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        }
                        ModalPopupExtender6.Show();
                    }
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

           /* lblMensajeDesglose.Text = "Exception: GENERAR REGISTROS DE BILLETES DE $100" + "<br>" +
                                      "Ha ocurrido un error al momento de generar el registro de los billetes de $100..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName + "<br>";*/
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GENERAR REGISTROS DE BILLETES DE $100", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception: GENERAR REGISTROS DE BILLETES DE $100 " + ex.Message;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
    protected void btnGenerarFilas50_Click(object sender, EventArgs e)
    {
        try
        {

            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor50 = 50, sSuma50 = 0;
            lblMensajeDesglose.Text = null;
            #region billetes 50

            if (grdSeries50.Rows.Count == 0)
            {

                if (lblCantidadBilletes50.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                        lblValorDesgloseSeries50.Text = null;

                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }

                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        //lblValorDesgloseSeries.Text = Convert.ToString(sSuma50);

                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }


                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle50.Clear();
                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                        sSuma50 = sSuma50 + sValor50;
                    }


                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ModalPopupExtender6.Show();
                    //return;
                }

                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                {
                    lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                    txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes50.Text;
                    sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                    ModalPopupExtender6.Show();
                    return;
                }
                else
                {

                    if (Convert.ToInt16(txtNumeroBilletes50.Text) < grdSeries50.Rows.Count) // la grilla tiene mas registros que el numero de billetes 50 elimina la diferencia
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        int cont50 = grdSeries50.Rows.Count;
                        dtDetalle50.Clear();
                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text) - cont50; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           ""//***serie_billete
                                            );

                            sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);

                            ViewState["serie50"] = dtDetalle50;
                            grdSeries50.DataSource = dtDetalle50;
                            grdSeries50.DataBind();
                            lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                            ModalPopupExtender6.Show();
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SALIR REGISTRO SERIE DE BILLETES DE $50 ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception: SALIR REGISTRO SERIE DE BILLETES DE $50 " + ex.Message;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }

        }
    }



    protected void btnSalir_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeDesglose.Text = null;
            //txtNumeroBilletes100.Text = null;
            //txtNumeroBilletes50.Text = null;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                if (((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes...";
                    ModalPopupExtender6.Show();
                }
            }
            for (int i = 0; i < grdSeries50.Rows.Count; i++)
            {
                if (((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim().Length == 0)
                {
                    lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes de alta denominacion ($50.00)...";
                    ModalPopupExtender6.Show();
                }
            }

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);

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

            /*lblMensajeDesglose.Text = "Exception: SALIR REGISTRO SERIE DE BILLETES DE $100" + "<br>" +
                                      "Ha ocurrido un error al momento de salir del registro de los billetes de $100..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName + "<br>";*/

            ModalPopupExtender6.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SALIR REGISTRO SERIE DE BILLETES DE $100 ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception: SALIR REGISTRO SERIE DE BILLETES DE $100 "+ex.Message;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }

        }
    }

    protected void ddlServicioAzogues_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodServicioAzogues.Text = ddlServicioAzogues.SelectedValue;
        NuevoAzogues();
    }

    public void SelecionaRubAzogues(int sNumRow)
    {
        try
        {
            txtValorPagadoAzogues.Text = Convert.ToDecimal(((Label)grdRubrosAzogues.Rows[sNumRow].FindControl("lblValorPagadoGRDRUBAZO")).Text).ToString("#####0.00");

            lblXMLDATAOUT.Text = ((Label)grdRubrosAzogues.Rows[sNumRow].FindControl("lblXMLGRDRUAZO")).Text;
            txtValorTotalAzogues.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoAzogues.Text) + Convert.ToDecimal(txtComisionAzogues.Text)).ToString("#####0.00");

            grdRubrosAzogues.Rows[sNumRow].BackColor = System.Drawing.Color.Yellow;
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PRIMER RUBRO AZOGUES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PRIMER RUBRO AZOGUES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnConsultarAzogues_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioAzogues.Text, out sCodigoProductoFACILITO,out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }
            //--MODIFICA
            DataTable dtT = new DataTable();

            dtT.Columns.Add("PRIORIDAD");
            dtT.Columns.Add("PERIODO");
            dtT.Columns.Add("MEDIDOR");
            dtT.Columns.Add("TIPO");
            dtT.Columns.Add("VALOR_PAGADO");
            dtT.Columns.Add("ID_PAGO");
            dtT.Columns.Add("PAGOPARCIAL");
            dtT.Columns.Add("ACCIONES");
            dtT.Columns.Add("XML");

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtReferenciaAzogues.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodServicioAzogues.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBeneAzogues.Text = sNOMBRE;
                lblCedulaRucBeneAzogues.Text = sCEDULARUC;
                txtComisionAzogues.Text = Convert.ToDecimal(sCOMISION).ToString("#####0.00");

                sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                int iposYPRIO = 0, iposYPER = 0, iposYMED = 0, iposYTIP = 0, iposYVALPAG = 0, iposYIDPAG = 0, iposYPAGPAR = 0, iposYACCIONES = 0;
                int iposXPRIO = 0, iposXPER = 0, iposXMED = 0, iposXTIP = 0, iposXVALPAG = 0, iposXIDPAG = 0, iposXPAGPAR = 0, iposXACCIONES = 0;
                int aux1 = 0;
                string[] sRubros = sXML_DATA_OUT.Split(new String[] { "<RUBRO>" }, StringSplitOptions.None);

                aux1 = sRubros.Length - 1;
                for (int i = 0; i < sRubros.Length; i++)
                {
                    if (aux1 == i)
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i];
                    else
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i] + "</XML_DATA>";
                }

                for (int i = 0; i < sRubros.Length; i++)
                {
                    iposXPRIO = sRubros[i].IndexOf("<PRIORIDAD>") + 11;
                    iposYPRIO = sRubros[i].IndexOf("</PRIORIDAD>");
                    if (iposYPRIO == -1)
                    {
                        iposXPRIO = 0;
                        iposYPRIO = 0;
                    }

                    iposXPER = sRubros[i].IndexOf("<PERIODO>") + 9;
                    iposYPER = sRubros[i].IndexOf("</PERIODO>");
                    if (iposYPER == -1)
                    {
                        iposYPER = 0;
                        iposXPER = 0;
                    }

                    iposXMED = sRubros[i].IndexOf("<MEDIDOR>") + 9;
                    iposYMED = sRubros[i].IndexOf("</MEDIDOR>");
                    if (iposYMED == -1)
                    {
                        iposYMED = 0;
                        iposXMED = 0;
                    }

                    iposXTIP = sRubros[i].IndexOf("<TIPO>") + 6;
                    iposYTIP = sRubros[i].IndexOf("</TIPO>");
                    if (iposYTIP == -1)
                    {
                        iposYTIP = 0;
                        iposXTIP = 0;
                    }

                    iposXVALPAG = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                    iposYVALPAG = sRubros[i].IndexOf("</VALOR_PAGADO>");
                    if (iposYVALPAG == -1)
                    {
                        iposYVALPAG = 0;
                        iposXVALPAG = 0;
                    }

                    iposXIDPAG = sRubros[i].IndexOf("<ID_PAGO>") + 9;
                    iposYIDPAG = sRubros[i].IndexOf("</ID_PAGO>");
                    if (iposYIDPAG == -1)
                    {
                        iposYIDPAG = 0;
                        iposXIDPAG = 0;
                    }

                    iposXPAGPAR = sRubros[i].IndexOf("<PAGOPARCIAL>") + 13;
                    iposYPAGPAR = sRubros[i].IndexOf("</PAGOPARCIAL>");
                    if (iposYPAGPAR == -1)
                    {
                        iposYPAGPAR = 0;
                        iposXPAGPAR = 0;
                    }

                    iposXACCIONES = sRubros[i].IndexOf("<ACCIONES>") + 10;
                    iposYACCIONES = sRubros[i].IndexOf("</ACCIONES>");
                    if (iposYPAGPAR == -1)
                    {
                        iposYPAGPAR = 0;
                        iposXPAGPAR = 0;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PRIORIDAD"] = sRubros[i].Substring(iposXPRIO, iposYPRIO - iposXPRIO);
                    dw["PERIODO"] = sRubros[i].Substring(iposXPER, iposYPER - iposXPER);
                    dw["MEDIDOR"] = sRubros[i].Substring(iposXMED, iposYMED - iposXMED);
                    dw["TIPO"] = sRubros[i].Substring(iposXTIP, iposYTIP - iposXTIP);
                    dw["VALOR_PAGADO"] = Convert.ToDecimal(sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG).Length == 0 ? "0" : sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG));
                    dw["ID_PAGO"] = sRubros[i].Substring(iposXIDPAG, iposYIDPAG - iposXIDPAG);
                    dw["PAGOPARCIAL"] = sRubros[i].Substring(iposXPAGPAR, iposYPAGPAR - iposXPAGPAR);
                    dw["XML"] = sRubros[i];


                    dtT.Rows.Add(dw);
                }

                dtT.Rows[0].Delete();
                grdRubrosAzogues.DataSource = dtT;
                grdRubrosAzogues.DataBind();

                SelecionaRubAzogues(0);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CONSULTA CENTRO SUR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA CENTRO SUR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdRubrosAzogues_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionarRUBAZO")
        {
            try
            {
                for (int i = 0; i < grdRubrosAzogues.Rows.Count; i++)
                    grdRubrosAzogues.Rows[i].BackColor = System.Drawing.Color.White;


                int sRowNum = int.Parse(e.CommandArgument.ToString());

                txtValorPagadoAzogues.Text = Convert.ToDecimal(((Label)grdRubrosAzogues.Rows[sRowNum].FindControl("lblValorPagadoGRDRUBAZO")).Text).ToString("#####0.00");

                lblXMLDATAOUT.Text = ((Label)grdRubrosAzogues.Rows[sRowNum].FindControl("lblXMLGRDRUAZO")).Text;
                txtValorTotalAzogues.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoAzogues.Text) + Convert.ToDecimal(txtComisionAzogues.Text)).ToString("#####0.00");

                grdRubrosAzogues.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR RUBRO AZOGUES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR RUBRO AZOGUES");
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

    protected void btnNuevoAzogues_Click(object sender, EventArgs e)
    {
        ddlServicioAzogues.SelectedIndex = 0;
        NuevoAzogues();
    }

    protected void btnGuardarAzogues_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar la recarga debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioAzogues.Text,out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (Convert.ToDecimal(txtMontoPagarAzo.Text) != Convert.ToDecimal(txtValorTotalAzogues.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "RECAUDACIÓN AZOGUES");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (txtCedulaPerRealizaTRXAzo.Text.Length == 0 || txtNombrePerRealizaTRXAzo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneAzogues.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtReferenciaAzogues.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoAzogues.Text), Convert.ToDecimal(txtComisionAzogues.Text), Convert.ToDecimal(txtValorTotalAzogues.Text),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioAzogues.Text,

                            //----Datos Transaccion--
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarAzo.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServicioAzogues.SelectedItem + "-" + "Nombre:" + lblNombreBeneAzogues.Text + "-" + "Id:" + lblCedulaRucBeneAzogues.Text + "Ref:" + txtReferenciaAzogues.Text + "-" + "Id-Trama:" + sNumeroSecuencia, txtCedulaPerRealizaTRXAzo.Text, txtNombrePerRealizaTRXAzo.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //------

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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


            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                     lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneAzogues.Text, "0", "0", int.Parse(lblOperador.Text),
                                     sCodigoProductoFACILITO, txtReferenciaAzogues.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                     0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoAzogues.Text), Convert.ToDecimal(txtComisionAzogues.Text), Convert.ToDecimal(txtValorTotalAzogues.Text),
                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                     ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioAzogues.Text,

                                     //---Datos Transacciones OTRX
                                     "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "REF:" + txtReferenciaAzogues.Text + "-" + "ID-TRAMA:" + sNumeroSecuencia,
                                     txtMontoPagarAzo.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServicioAzogues.SelectedItem + "-" + "Nombre:" + lblNombreBeneAzogues.Text + "-" + "Id:" + lblCedulaRucBeneAzogues.Text + "Ref:" + txtReferenciaAzogues.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                     ((objUsario)Session["usuarios"]).SCodSuc, txtCedulaPerRealizaTRXAzo.Text, txtNombrePerRealizaTRXAzo.Text,
                                     lblValorDesgloseSeries.Text, dtB, dtSeries,

                                     out sDevFecha, out sDevNumeTransaccion,
                                     //-----

                                     out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                     out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                     out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                     out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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

            Totales("99", "", out ds, out sMensajeError, out sEtiqueta);//**LUZ AGUA AZOGUES
            if (sMensajeError.Length == 0)
            {
                lblTotalLuzAguaAzogues.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LUZ AGUA AZOGUES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LUZ AGUA AZOGUES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    public void SelecionaRubEtafashion(int sNumRow)
    {
        try
        {
            txtValorPagadoEtafashion.Text = Convert.ToDecimal(((Label)grdRubrosEtafashion.Rows[sNumRow].FindControl("lblValorPagadoGRDRUBETA")).Text).ToString("#####0.00");

            lblXMLDATAOUT.Text = ((Label)grdRubrosEtafashion.Rows[sNumRow].FindControl("lblXMLGRDRUBETA")).Text;
            txtValorTotalEtafashion.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoEtafashion.Text) + Convert.ToDecimal(txtComisionEtafashion.Text)).ToString("#####0.00");

            grdRubrosEtafashion.Rows[sNumRow].BackColor = System.Drawing.Color.Yellow;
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PRIMER RUBRO ETAFASHION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PRIMER RUBRO ETAFASHION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlEtafashion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodServicioEtafashion.Text = ddlEtafashion.SelectedValue;
    }

    protected void btnConsultaEtafashion_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
              sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioEtafashion.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            DataTable dtT = new DataTable();

            dtT.Columns.Add("PRIORIDAD");
            dtT.Columns.Add("PERIODO");
            dtT.Columns.Add("MEDIDOR");
            dtT.Columns.Add("TIPO");
            dtT.Columns.Add("VALOR_PAGADO");
            dtT.Columns.Add("ID_PAGO");
            dtT.Columns.Add("PAGOPARCIAL");
            dtT.Columns.Add("XML");


            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtReferenciaEtafashion.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodServicioEtafashion.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBeneEtafashion.Text = sNOMBRE;
                lblCedulaRUCBeneEtafashion.Text = sCEDULARUC;
                txtComisionEtafashion.Text = Convert.ToDecimal(sCOMISION).ToString("#####0.00");

                sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                int iposYPRIO = 0, iposYPER = 0, iposYMED = 0, iposYTIP = 0, iposYVALPAG = 0, iposYIDPAG = 0, iposYPAGPAR = 0;
                int iposXPRIO = 0, iposXPER = 0, iposXMED = 0, iposXTIP = 0, iposXVALPAG = 0, iposXIDPAG = 0, iposXPAGPAR = 0;
                int aux1 = 0;
                string[] sRubros = sXML_DATA_OUT.Split(new String[] { "<RUBRO>" }, StringSplitOptions.None);

                aux1 = sRubros.Length - 1;
                for (int i = 0; i < sRubros.Length; i++)
                {
                    if (aux1 == i)
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i];
                    else
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i] + "</XML_DATA>";
                }

                for (int i = 0; i < sRubros.Length; i++)
                {
                    iposXPRIO = sRubros[i].IndexOf("<PRIORIDAD>") + 11;
                    iposYPRIO = sRubros[i].IndexOf("</PRIORIDAD>");
                    if (iposYPRIO == -1)
                    {
                        iposXPRIO = 0;
                        iposYPRIO = 0;
                    }

                    iposXPER = sRubros[i].IndexOf("<PERIODO>") + 9;
                    iposYPER = sRubros[i].IndexOf("</PERIODO>");
                    if (iposYPER == -1)
                    {
                        iposYPER = 0;
                        iposXPER = 0;
                    }

                    iposXMED = sRubros[i].IndexOf("<MEDIDOR>") + 9;
                    iposYMED = sRubros[i].IndexOf("</MEDIDOR>");
                    if (iposYMED == -1)
                    {
                        iposYMED = 0;
                        iposXMED = 0;
                    }

                    iposXTIP = sRubros[i].IndexOf("<TIPO>") + 6;
                    iposYTIP = sRubros[i].IndexOf("</TIPO>");
                    if (iposYTIP == -1)
                    {
                        iposYTIP = 0;
                        iposXTIP = 0;
                    }

                    iposXVALPAG = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                    iposYVALPAG = sRubros[i].IndexOf("</VALOR_PAGADO>");
                    if (iposYVALPAG == -1)
                    {
                        iposYVALPAG = 0;
                        iposXVALPAG = 0;
                    }

                    iposXIDPAG = sRubros[i].IndexOf("<ID_PAGO>") + 9;
                    iposYIDPAG = sRubros[i].IndexOf("</ID_PAGO>");
                    if (iposYIDPAG == -1)
                    {
                        iposYIDPAG = 0;
                        iposXIDPAG = 0;
                    }

                    iposXPAGPAR = sRubros[i].IndexOf("<PAGOPARCIAL>") + 13;
                    iposYPAGPAR = sRubros[i].IndexOf("</PAGOPARCIAL>");
                    if (iposYPAGPAR == -1)
                    {
                        iposYPAGPAR = 0;
                        iposXPAGPAR = 0;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PRIORIDAD"] = sRubros[i].Substring(iposXPRIO, iposYPRIO - iposXPRIO);
                    dw["PERIODO"] = sRubros[i].Substring(iposXPER, iposYPER - iposXPER);
                    dw["MEDIDOR"] = sRubros[i].Substring(iposXMED, iposYMED - iposXMED);
                    dw["TIPO"] = sRubros[i].Substring(iposXTIP, iposYTIP - iposXTIP);
                    dw["VALOR_PAGADO"] = Convert.ToDecimal(sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG).Length == 0 ? "0" : sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG));
                    dw["ID_PAGO"] = sRubros[i].Substring(iposXIDPAG, iposYIDPAG - iposXIDPAG);
                    dw["PAGOPARCIAL"] = sRubros[i].Substring(iposXPAGPAR, iposYPAGPAR - iposXPAGPAR);
                    dw["XML"] = sRubros[i];


                    dtT.Rows.Add(dw);
                }

                dtT.Rows[0].Delete();
                grdRubrosEtafashion.DataSource = dtT;
                grdRubrosEtafashion.DataBind();

                SelecionaRubEtafashion(0);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA ETAFASHION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA ETAFASHION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdRubrosEtafashion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionarRUBETA")
        {
            try
            {
                for (int i = 0; i < grdRubrosEtafashion.Rows.Count; i++)
                    grdRubrosEtafashion.Rows[i].BackColor = System.Drawing.Color.White;


                int sRowNum = int.Parse(e.CommandArgument.ToString());

                txtValorPagadoEtafashion.Text = Convert.ToDecimal(((Label)grdRubrosEtafashion.Rows[sRowNum].FindControl("lblValorPagadoGRDRUBETA")).Text).ToString("#####0.00");

                lblXMLDATAOUT.Text = ((Label)grdRubrosEtafashion.Rows[sRowNum].FindControl("lblXMLGRDRUBETA")).Text;
                txtValorTotalEtafashion.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoEtafashion.Text) + Convert.ToDecimal(txtComisionEtafashion.Text)).ToString("#####0.00");

                grdRubrosEtafashion.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR RUBRO ETAFASHION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR RUBRO ETAFASHION");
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

    protected void btnNuevoETA_Click(object sender, EventArgs e)
    {
        NuevoEtafashion();
    }

    protected void btnGuardarETA_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar la recarga debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioEtafashion.Text,out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (Convert.ToDecimal(txtMontoPagarEtafashion.Text) != Convert.ToDecimal(txtValorTotalEtafashion.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "RECAUDACIÓN ETAFASHION");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (txtCedulaPerRealizaTRXEtafashion.Text.Length == 0 || txtNombrePerRealizaTRXEtafashion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneEtafashion.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtReferenciaEtafashion.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoEtafashion.Text), Convert.ToDecimal(txtComisionEtafashion.Text), Convert.ToDecimal(txtValorTotalEtafashion.Text),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioEtafashion.Text,

                            //----Datos Transaccion--
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarEtafashion.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlEtafashion.SelectedItem + "-" + "Nombre:" + lblNombreBeneEtafashion.Text + "-" + "Id:" + lblCedulaRUCBeneEtafashion.Text + "Ref:" + txtReferenciaEtafashion.Text + "-" + "Id-Trama:" + sNumeroSecuencia, txtCedulaPerRealizaTRXAzo.Text, txtNombrePerRealizaTRXAzo.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //------

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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


            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                     lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneEtafashion.Text, "0", "0", int.Parse(lblOperador.Text),
                                     sCodigoProductoFACILITO, txtReferenciaEtafashion.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                     0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoEtafashion.Text), Convert.ToDecimal(txtComisionEtafashion.Text), Convert.ToDecimal(txtValorTotalEtafashion.Text),
                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                     ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioEtafashion.Text,

                                     //---Datos Transacciones OTRX
                                     "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "REF:" + txtReferenciaEtafashion.Text + "-" + "ID-TRAMA:" + sNumeroSecuencia,
                                     txtMontoPagarEtafashion.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlEtafashion.SelectedItem + "-" + "Nombre:" + lblNombreBeneEtafashion.Text + "-" + "Id:" + lblCedulaRUCBeneEtafashion.Text + "Ref:" + txtReferenciaEtafashion.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                     ((objUsario)Session["usuarios"]).SCodSuc, txtCedulaPerRealizaTRXEtafashion.Text, txtNombrePerRealizaTRXEtafashion.Text,
                                     lblValorDesgloseSeries.Text, dtB, dtSeries,

                                     out sDevFecha, out sDevNumeTransaccion,
                                     //-----

                                     out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                     out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                     out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                     out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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

            Totales("-1", sCodigoProductoFACILITO, out ds, out sMensajeError, out sEtiqueta);//**ETAFASHION
            if (sMensajeError.Length == 0)
            {
                lblTotalEtafashion.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PAGO ETAFASHION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PAGO ETAFASHION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlCNEL_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodServicioCNEL.Text = ddlCNEL.SelectedValue;
    }

    protected void btnConsultaCNEL_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioCNEL.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtReferenciaCNEL.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodServicioCNEL.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBeneCNEL.Text = sNOMBRE;
                lblCedulaRUCBeneCNEL.Text = sCEDULARUC;
                txtValorPagadoCNEL.Text = Convert.ToDecimal(sVALOR_TOTAL).ToString();
                txtComisionCNEL.Text = Convert.ToDecimal(sCOMISION).ToString();

                lblXMLDATAOUT.Text = sXML_DATA_OUT;
                txtValorTotalCNEL.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoCNEL.Text) + Convert.ToDecimal(txtComisionCNEL.Text)).ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CONSULTA CNEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA CNEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevoCNEL_Click(object sender, EventArgs e)
    {
        NuevoCNEL();
    }

    protected void btnGuardarCNEL_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion, sValorPagadoCNEL = "", sValorTotalCNEL = "";

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar el pago debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioCNEL.Text,out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (Convert.ToDecimal(txtMontoPagarCNEL.Text) != Convert.ToDecimal(txtValorTotalCNEL.Text))
            {
                if (Convert.ToDecimal(txtMontoPagarCNEL.Text) <= Convert.ToDecimal(txtComisionCNEL.Text))
                {
                    OKMessageBox1.ShowMessage("El monto a pagar no pueder menor o igual a la comisión...");
                    return;
                }

                sValorPagadoCNEL = Convert.ToDecimal(Convert.ToDecimal(txtMontoPagarCNEL.Text) - Convert.ToDecimal(txtComisionCNEL.Text)).ToString();
                sValorTotalCNEL = Convert.ToDecimal(Convert.ToDecimal(sValorPagadoCNEL) + Convert.ToDecimal(txtComisionCNEL.Text)).ToString();
            }
            else
            {
                sValorPagadoCNEL = txtValorPagadoCNEL.Text;
                sValorTotalCNEL = txtValorTotalCNEL.Text;

            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (txtCedulaPerRealizaTRXCNEL.Text.Length == 0 || txtNombrePerRealizaTRXCNEL.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneCNEL.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtReferenciaCNEL.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(sValorPagadoCNEL), Convert.ToDecimal(txtComisionCNEL.Text), Convert.ToDecimal(sValorTotalCNEL),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioCNEL.Text,

                            //----Datos Transaccion--
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarCNEL.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlCNEL.SelectedItem + "-" + "Nombre:" + lblNombreBeneCNEL.Text + "-" + "Id:" + lblCedulaRUCBeneCNEL.Text + "Ref:" + txtReferenciaCNEL.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                            txtCedulaPerRealizaTRXCNEL.Text, txtNombrePerRealizaTRXCNEL.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //------

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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


            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                     lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneCNEL.Text, "0", "0", int.Parse(lblOperador.Text),
                                     sCodigoProductoFACILITO, txtReferenciaCNEL.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                     0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(sValorPagadoCNEL), Convert.ToDecimal(txtComisionCNEL.Text), Convert.ToDecimal(sValorTotalCNEL),
                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                     ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioCNEL.Text,

                                     //---Datos Transacciones OTRX
                                     "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "REF:" + txtReferenciaCNEL.Text + "-" + "ID-TRAMA:" + sNumeroSecuencia,
                                     txtMontoPagarCNEL.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlCNEL.SelectedItem + "-" + "Nombre:" + lblNombreBeneCNEL.Text + "-" + "Id:" + lblCedulaRUCBeneCNEL.Text + "Ref:" + txtReferenciaCNEL.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                     ((objUsario)Session["usuarios"]).SCodSuc, txtCedulaPerRealizaTRXCNEL.Text, txtNombrePerRealizaTRXCNEL.Text,
                                     lblValorDesgloseSeries.Text, dtB, dtSeries,

                                     out sDevFecha, out sDevNumeTransaccion,
                                     //-----

                                     out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                     out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                     out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                     out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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

            Totales("9", "", out ds, out sMensajeError, out sEtiqueta);//***CNEL
            if (sMensajeError.Length == 0)
            {
                lblTotalCNEL.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CNEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CNEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlPensionesAli_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodServicioPenAli.Text = ddlPensionesAli.SelectedValue;

        txtIDOrdenPenAli.Text = null;

        char[] delimiterChars = { ':' };
        string[] words = ddlPensionesAli.SelectedItem.Text.Split(delimiterChars);

        if (words[1].Trim() == "EMPRESA")
            txtIDOrdenPenAli.Enabled = true;
        else
            txtIDOrdenPenAli.Enabled = false;
    }

    protected void btnConsultaPenAli_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sXMLADD, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            if (txtNumeroCuotasPenAli.Text.Length == 0)
            {
                txtNumeroCuotasPenAli.BorderColor = System.Drawing.Color.DarkRed;
                OKMessageBox1.ShowMessage("Tine que ingresar el numero de cuotas a pagar...");
                return;
            }
            else
            {
                txtNumeroCuotasPenAli.BorderColor = System.Drawing.Color.DarkGreen;
            }

            //
            char[] delimiterChars = { '-' };
            string[] words = ddlPensionesAli.SelectedItem.Text.Split(delimiterChars);

            if (words[1].Trim() == "EMPRESA")
            {
                if (txtIDOrdenPenAli.Text.Length == 0)
                {
                    txtIDOrdenPenAli.BorderColor = System.Drawing.Color.DarkRed;
                    OKMessageBox1.ShowMessage("Tiene que ingresar el número ID Orden de la planilla...");
                    return;
                }
                else
                {
                    txtIDOrdenPenAli.BorderColor = System.Drawing.Color.DarkGreen;
                }
            }


            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioPenAli.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            /*sXMLADD = "<![CDATA[<XML_ADD>" +
                                "<NUM_CUOTAS>" + txtNumeroCuotasPenAli.Text + "</NUM_CUOTAS>" +
                                "<ID_ORDEN>" + txtIDOrdenPenAli.Text + "</ID_ORDEN>" +
                                "<TIPO_PAGO>23</TIPO_PAGO>" +
                     "</XML_ADD>]]>";*/

            sXMLADD = "<XML_ADD>" +
                        "<NUM_CUOTAS>" + txtNumeroCuotasPenAli.Text + "</NUM_CUOTAS>" +
                        "<ID_ORDEN>" + txtIDOrdenPenAli.Text + "</ID_ORDEN>" +
                        "<TIPO_PAGO>23</TIPO_PAGO>" +
                     "</XML_ADD>";

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, sXMLADD, "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtReferenciaPenAli.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodServicioPenAli.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBenePenAli.Text = sNOMBRE;
                lblCedulaRUCBenePenAli.Text = sCEDULARUC;
                txtValorPagadoPenAli.Text = Convert.ToDecimal(sVALOR_TOTAL).ToString();
                txtComisionPenAli.Text = Convert.ToDecimal(sCOMISION).ToString();

                lblXMLDATAOUT.Text = sXML_DATA_OUT;
                txtValorTotalPenAli.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoPenAli.Text) + Convert.ToDecimal(txtComisionPenAli.Text)).ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CONSULTA PENSIONES ALIMENTICIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONSULTA PENSIONES ALIMENTICIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevoPenAli_Click(object sender, EventArgs e)
    {
        NuevoPensionesAlimenticias();
    }

    protected void btnGuardarPenAli_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;
        string sXMLADD;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar el pago debido a que no existe la secuencia.");
                    return;
                }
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

            InfoProductosRecarga(txtCodServicioPenAli.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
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

            if (Convert.ToDecimal(txtMontoPagarPenAli.Text) != Convert.ToDecimal(txtValorTotalPenAli.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "PENSION ALIMENTICIA");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (txtCedulaPerRealizaTRXPenAli.Text.Length == 0 || txtNombrePerRealizaTRXPenAli.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                sXMLADD = "<XML_ADD>" +
                                "<NUM_CUOTAS>" + txtNumeroCuotasPenAli.Text + "</NUM_CUOTAS>" +
                                "<ID_ORDEN>" + txtIDOrdenPenAli.Text + "</ID_ORDEN>" +
                                "<TIPO_PAGO>23</TIPO_PAGO>" +
                     "</XML_ADD>";

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, sXMLADD, lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBenePenAli.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtReferenciaPenAli.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoPenAli.Text), Convert.ToDecimal(txtComisionPenAli.Text), Convert.ToDecimal(txtValorTotalPenAli.Text),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioPenAli.Text,

                            //----Datos Transaccion--
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarPenAli.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlPensionesAli.SelectedItem + "-" + "Nombre:" + lblNombreBenePenAli.Text + "-" + "Id:" + lblCedulaRUCBenePenAli.Text + "Ref:" + txtReferenciaPenAli.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                            txtCedulaPerRealizaTRXPenAli.Text, txtNombrePerRealizaTRXPenAli.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //------

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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


            if (lblTipoRecaudacion.Text == "OT")
            {
                sXMLADD = "<XML_ADD>" +
                                "<NUM_CUOTAS>" + txtNumeroCuotasPenAli.Text + "</NUM_CUOTAS>" +
                                "<ID_ORDEN>" + txtIDOrdenPenAli.Text + "</ID_ORDEN>" +
                                "<TIPO_PAGO>23</TIPO_PAGO>" +
                     "</XML_ADD>";

                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, sXMLADD, lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                     lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBenePenAli.Text, "0", "0", int.Parse(lblOperador.Text),
                                     sCodigoProductoFACILITO, txtReferenciaPenAli.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                     0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoPenAli.Text), Convert.ToDecimal(txtComisionPenAli.Text), Convert.ToDecimal(txtValorTotalPenAli.Text),
                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                     ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodServicioPenAli.Text,

                                     //---Datos Transacciones OTRX
                                     "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "REF:" + txtReferenciaPenAli.Text + "-" + "ID-TRAMA:" + sNumeroSecuencia,
                                     txtMontoPagarPenAli.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlPensionesAli.SelectedItem + "-" + "Nombre:" + lblNombreBenePenAli.Text + "-" + "Id:" + lblCedulaRUCBenePenAli.Text + "Ref:" + txtReferenciaPenAli.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                     ((objUsario)Session["usuarios"]).SCodSuc, txtCedulaPerRealizaTRXPenAli.Text, txtNombrePerRealizaTRXPenAli.Text,
                                     lblValorDesgloseSeries.Text, dtB, dtSeries,

                                     out sDevFecha, out sDevNumeTransaccion,
                                     //-----

                                     out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                     out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                     out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                     out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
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

            Totales("10", "", out ds, out sMensajeError, out sEtiqueta);//***PENSIONES ALIMENTICIAS
            if (sMensajeError.Length == 0)
            {
                lblTotalPensionesAli.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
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

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PAGO PENSION ALIMENTICIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PAGO PENSION ALIMENTICIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        btnGenerarFilas50_Click(null, null);
    }

    protected void grdSeries_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma = 0;
        try
        {
            if (lblCantidadBilletes.Text == "")
            {
                lblCantidadBilletes.Text = "0";
            }
            if (e.CommandName == "eliminar100")
            {
                if (grdSeries.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle = (DataTable)ViewState["serie"];
                        ViewState["serie"] = dtDetalle;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle.Rows.RemoveAt(rowNum);
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $100.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void grdSeries50_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma50 = 0;
        try
        {
            if (lblCantidadBilletes50.Text == "")
            {
                lblCantidadBilletes50.Text = "0";
            }
            if (e.CommandName == "eliminar50")
            {
                if (grdSeries50.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries50.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes50.Text;
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                        ViewState["serie50"] = dtDetalle50;
                        dtDetalle50.Clear();

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle50.Rows.RemoveAt(rowNum);
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $50.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void btnConfirmar_Click(object sender, EventArgs e)
    {
        Decimal sCOMISION, sVALOR_TOTAL;
        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO,
                                     sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH,
                                    sHORA_TRANSACCION, sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE,
                                    sSECUENCIA_SWITCH, sTERMINAL, sTYPE_TRN, sXML_ADD,
                                    sXML_DATA, sXML_FACT, sXML_REPLY_CONSULTA, sXML_REPLY_PAGOS, sExeptionWS;
        try
        {
            /*
             * <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:tem="http://tempuri.org/" xmlns:sw="http://schemas.datacontract.org/2004/07/SW.CFM.WCF.Entidades">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ConfirmacionTransaccion>
         <tem:_DatosConfirmacion>
            <sw:Secuencia_Adquirente>114835</sw:Secuencia_Adquirente>
            <sw:Fecha>20200422</sw:Fecha>
            <sw:Referencia>4083</sw:Referencia>
            <sw:Producto>0011941005</sw:Producto>
            <sw:Type_Trn>010005</sw:Type_Trn>
            <sw:Terminal>2553255303000001</sw:Terminal>
         </tem:_DatosConfirmacion>
      </tem:ConfirmacionTransaccion>
   </soapenv:Body>
</soapenv:Envelope>
             */
            (new clsWebServicesFACILITO()).ConfirmacionPagoProduccion("218971", "20210205", "0300820719", "0011391014", "010014", "2553255301000001",
                                           out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION,
                                           out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION, out sFECHORA_SWITCH,
                                           out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                           out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD,
                                           out sXML_DATA, out sXML_FACT, out sXML_REPLY_CONSULTA, out sXML_REPLY_PAGOS, out sExeptionWS);

            OKMessageBox1.ShowMessage(sExeptionWS + " - " + sCODIGO_RESULTADO + " - " + sMENSAJE + "-" + sXML_ADD);
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CONFIRMA PAGO PRODUCCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CONFIRMA PAGO PRODUCCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region TAB VARIOS
    public void SelecionaRubVarios(int sNumRow)
    {
        try
        {
            txtValorPagadoBeneVarios.Text = Convert.ToDecimal(((Label)grdDetalleRubVarios.Rows[sNumRow].FindControl("lblValorPagadoGRDRUBVAR")).Text).ToString("#####0.00");

            lblXMLDATAOUT.Text = ((Label)grdDetalleRubVarios.Rows[sNumRow].FindControl("lblXMLGRDRUBVAR")).Text;

            txtValorTotoBeneVarios.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoBeneVarios.Text) + Convert.ToDecimal(txtComisionBeneVarios.Text)).ToString();

            grdDetalleRubVarios.Rows[sNumRow].BackColor = System.Drawing.Color.Yellow;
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar el primer rubro." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName + "<br>", "Exception : PRIMER RUBRO AZOGUES");
        }
    }

    protected void ddlServiciosVarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProductoVarios.Text = ddlServiciosVarios.SelectedValue;
        NuevoVarios();
    }

    protected void btnConsultarVarios_Click(object sender, EventArgs e)
    {
        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la Consulta debido a que no existe la secuencia.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            InfoProductosRecarga(txtCodProductoVarios.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxConsulta;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            //--MODIFICA
            DataTable dtT = new DataTable();

            dtT.Columns.Add("PRIORIDAD");
            dtT.Columns.Add("PERIODO");
            dtT.Columns.Add("DESCRIPCION");
            dtT.Columns.Add("MEDIDOR");
            dtT.Columns.Add("VALOR_PAGADO");
            dtT.Columns.Add("ID_PAGO");
            dtT.Columns.Add("MES_PAGO");
            dtT.Columns.Add("INFO_TRAMA");
            dtT.Columns.Add("INFO_TRAMA_SALT");
            dtT.Columns.Add("INFO_TRAMA_FIRMA");
            dtT.Columns.Add("XML");

            GuardarConsulta("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", "", int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text,
                             lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 840, "", "0", "0", int.Parse(lblOperador.Text),
                             sCodigoProductoFACILITO, txtCodigoReferenciaVarios.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                             0, "", byte.Parse(lblTipoServicioBancario.Text), 0, 0, 0, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                             ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "C", "", txtCodProductoVarios.Text,

                             out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                             out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                             out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                             out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);

            if (sMensajeError.Length == 0)
            {
                lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                lblNombreBeneVarios.Text = sNOMBRE;
                lblCedulaRucBeneVarios.Text = sCEDULARUC;
                txtValorPagadoBeneVarios.Text = Convert.ToDecimal(sVALOR_TOTAL).ToString();
                txtComisionBeneVarios.Text = Convert.ToDecimal(sCOMISION).ToString();

                sXML_DATA_OUT = sXML_DATA_OUT.Replace("< ", "<");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace(" >", ">");
                sXML_DATA_OUT = sXML_DATA_OUT.Replace("</ ", "</");

                int iposXPRIO = 0, iposXPER = 0, iposXDES = 0, iposXMED = 0, iposXVALPAG = 0, iposXIDPAG = 0, iposXMESPAG = 0, iposXINFTRA = 0, iposXINFTRASAL = 0, iposXINFTRAFIR = 0; ;
                int iposYPRIO = 0, iposYPER = 0, iposYDES = 0, iposYMED = 0, iposYVALPAG = 0, iposYIDPAG = 0, iposYMESPAG = 0, iposYINFTRA = 0, iposYINFTRASAL = 0, iposYINFTRAFIR = 0;

                int aux1 = 0;
                string[] sRubros = sXML_DATA_OUT.Split(new String[] { "<RUBRO>" }, StringSplitOptions.None);

                aux1 = sRubros.Length - 1;
                for (int i = 0; i < sRubros.Length; i++)
                {
                    if (aux1 == i)
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i];
                    else
                        sRubros[i] = "<XML_DATA><RUBRO>" + sRubros[i] + "</XML_DATA>";
                }

                for (int i = 0; i < sRubros.Length; i++)
                {
                    iposXPRIO = sRubros[i].IndexOf("<PRIORIDAD>") + 11;
                    iposYPRIO = sRubros[i].IndexOf("</PRIORIDAD>");
                    if (iposYPRIO == -1)
                    {
                        iposXPRIO = 0;
                        iposYPRIO = 0;
                    }

                    iposXPER = sRubros[i].IndexOf("<PERIODO>") + 9;
                    iposYPER = sRubros[i].IndexOf("</PERIODO>");
                    if (iposYPER == -1)
                    {
                        iposYPER = 0;
                        iposXPER = 0;
                    }

                    iposXDES = sRubros[i].IndexOf("<DESCRIPCION>") + 13;
                    iposYDES = sRubros[i].IndexOf("</DESCRIPCION>");
                    if (iposYDES == -1)
                    {
                        iposYDES = 0;
                        iposXDES = 0;
                    }

                    iposXMED = sRubros[i].IndexOf("<MEDIDOR>") + 9;
                    iposYMED = sRubros[i].IndexOf("</MEDIDOR>");
                    if (iposYMED == -1)
                    {
                        iposYMED = 0;
                        iposXMED = 0;
                    }

                    iposXVALPAG = sRubros[i].IndexOf("<VALOR_PAGADO>") + 14;
                    iposYVALPAG = sRubros[i].IndexOf("</VALOR_PAGADO>");
                    if (iposYVALPAG == -1)
                    {
                        iposYVALPAG = 0;
                        iposXVALPAG = 0;
                    }

                    iposXIDPAG = sRubros[i].IndexOf("<ID_PAGO>") + 9;
                    iposYIDPAG = sRubros[i].IndexOf("</ID_PAGO>");
                    if (iposYIDPAG == -1)
                    {
                        iposYIDPAG = 0;
                        iposXIDPAG = 0;
                    }

                    iposXMESPAG = sRubros[i].IndexOf("<MES_PAGO>") + 10;
                    iposYMESPAG = sRubros[i].IndexOf("</MES_PAGO>");
                    if (iposYMESPAG == -1)
                    {
                        iposYMESPAG = 0;
                        iposXMESPAG = 0;
                    }

                    iposXINFTRA = sRubros[i].IndexOf("<INFO_TRAMA>") + 12;
                    iposYINFTRA = sRubros[i].IndexOf("</INFO_TRAMA>");
                    if (iposYINFTRA == -1)
                    {
                        iposYINFTRA = 0;
                        iposXINFTRA = 0;
                    }

                    iposXINFTRASAL = sRubros[i].IndexOf("<INFO_TRAMA_SALT>") + 17;
                    iposYINFTRASAL = sRubros[i].IndexOf("</INFO_TRAMA_SALT>");
                    if (iposYINFTRASAL == -1)
                    {
                        iposYINFTRASAL = 0;
                        iposXINFTRASAL = 0;
                    }

                    iposXINFTRAFIR = sRubros[i].IndexOf("<INFO_TRAMA_FIRMA>") + 18;
                    iposYINFTRAFIR = sRubros[i].IndexOf("</INFO_TRAMA_FIRMA>");
                    if (iposYINFTRAFIR == -1)
                    {
                        iposYINFTRAFIR = 0;
                        iposXINFTRAFIR = 0;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PRIORIDAD"] = sRubros[i].Substring(iposXPRIO, iposYPRIO - iposXPRIO);
                    dw["PERIODO"] = sRubros[i].Substring(iposXPER, iposYPER - iposXPER);
                    dw["DESCRIPCION"] = sRubros[i].Substring(iposXDES, iposYDES - iposXDES);
                    dw["MEDIDOR"] = sRubros[i].Substring(iposXMED, iposYMED - iposXMED);
                    dw["VALOR_PAGADO"] = Convert.ToDecimal(sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG).Length == 0 ? "0" : sRubros[i].Substring(iposXVALPAG, iposYVALPAG - iposXVALPAG));
                    dw["ID_PAGO"] = sRubros[i].Substring(iposXIDPAG, iposYIDPAG - iposXIDPAG);
                    dw["MES_PAGO"] = sRubros[i].Substring(iposXMESPAG, iposYMESPAG - iposXMESPAG);
                    dw["INFO_TRAMA"] = sRubros[i].Substring(iposXINFTRA, iposYINFTRA - iposXINFTRA);
                    dw["INFO_TRAMA_SALT"] = sRubros[i].Substring(iposXINFTRASAL, iposYINFTRASAL - iposXINFTRASAL);
                    dw["INFO_TRAMA_FIRMA"] = sRubros[i].Substring(iposXINFTRAFIR, iposYINFTRAFIR - iposXINFTRAFIR);
                    dw["XML"] = sRubros[i];


                    dtT.Rows.Add(dw);
                }

                dtT.Rows[0].Delete();
                grdDetalleRubVarios.DataSource = dtT;
                grdDetalleRubVarios.DataBind();

                SelecionaRubVarios(0);
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de realizar la consulta" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception :  CONSULTA VARIOS");
        }
    }

    protected void btnNuevoPagoVarios_Click(object sender, EventArgs e)
    {
        ddlServiciosVarios.SelectedIndex = 0;
        NuevoVarios();
    }

    protected void btnGuardarPagoVarios_Click(object sender, EventArgs e)
    {
        DataSet ds;

        string sNumeroSecuencia, sMensajeError, sEtiqueta, sTipoTrxConsulta, sTipoTrxPago, sTipoTrxReverso, sIdAuxiliar,
               sCodigoProductoTRX, sCodigoTransaccionTRX, sCodigoConceptoTRX, sCodigoProductoFACILITO;

        string sDevFecha, sDevConcep, sDevNumeTransaccion;

        string sCEDULARUC, sCODIGO_AUTORIZACION, sCODIGO_RESULTADO, sCOD_PAGO;
        decimal sCOMISION, sVALOR_TOTAL;
        string sDIRECCION, sFECHA_COMPENSACION, sFECHA_TRANSACCION, sFECHORA_SWITCH, sHORA_TRANSACCION;
        string sMENSAJE, sNOMBRE, sPRODUCTO, sSECUENCIA_ADQUIRENTE, sSECUENCIA_SWITCH, sTERMINAL;
        string sTYPE_TRN, sXML_ADD_OUT, sXML_DATA_OUT, sXML_FACT, sXML_REPLY_CONSULTA;
        string XML_REPLY_PAGOS;

        try
        {
            //*****Obtenemos la secuencia
            SecuenciaNum(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sNumeroSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede registrar la recarga debido a que no existe la secuencia.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            InfoProductosRecarga(txtCodProductoVarios.Text, out sCodigoProductoFACILITO, out sTipoTrxConsulta, out sTipoTrxPago, out sTipoTrxReverso, out sIdAuxiliar,
                                 out sCodigoProductoTRX, out sCodigoTransaccionTRX, out sCodigoConceptoTRX, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoTransaccionProd.Text = sTipoTrxPago;
                lblCodigoTransaReverso.Text = sTipoTrxReverso;
                lblDatoFactura.Text = sIdAuxiliar;

                lblCodigoProductoTN.Text = sCodigoProductoTRX;
                lblCodigoTrasaccionTN.Text = sCodigoTransaccionTRX;
                lblCodigoConceptoTN.Text = sCodigoConceptoTRX;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            if (Convert.ToDecimal(txtMontoPagarVarios.Text) != Convert.ToDecimal(txtValorTotoBeneVarios.Text))
            {
                OKMessageBox1.ShowMessage("El Monto a Pagar es diferente al Valor Total...", "VARIOS");
                return;
            }

            DataTable dtB = new DataTable();

            dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
            dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
            for (int i = 0; i < grdBilletes.Rows.Count; i++)
            {
                string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                if (sCantidad.Trim().Length != 0)
                    dtB.Rows.Add(sCodigo, sCantidad);
            }

            DataTable dtSeries = new DataTable();
            string sNumBilletes;

            dtSeries.Columns.Add("Pn_codigo_Desglose");
            dtSeries.Columns.Add("pv_serie_billete");

            sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dtSeries.NewRow();

                dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;

                dtSeries.Rows.Add(dw);
            }

            if (sNumBilletes.Length != 0)
            {
                if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                    return;
                }
            }

            if (lblCodigoProductoTN.Text.Length == 0 || lblCodigoConceptoTN.Text.Length == 0 || lblCodigoTrasaccionTN.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se pude realizar el deposito debido a que no esta configurado el Producto y Transacción...");
                return;
            }

            if (lblTipoRecaudacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el tipo de recaudación. Por favor informar a sistemas...");
                return;
            }

            if (lblTipoServicioBancario.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe configurado el servcio bancario. Por favor informar a sistemas.");
                return;
            }

            if (txtIDPersonaRealiTRXVarios.Text.Length == 0 || txtNombrePerRealTRXVarios.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                return;
            }

            if (lblTipoRecaudacion.Text == "TN")
            {
                if (lblNumeroCuentaDeposito.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe configurado el numero de cuenta del servicio. Por favor informar a sistemas.");
                    return;
                }

                GuardarPagos("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                            lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneVarios.Text, "0", "0", int.Parse(lblOperador.Text),
                            sCodigoProductoFACILITO, txtCodigoReferenciaVarios.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                            0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoBeneVarios.Text), Convert.ToDecimal(txtComisionBeneVarios.Text), Convert.ToDecimal(txtValorTotoBeneVarios.Text),
                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodProductoVarios.Text,

                            //---Datos Transaccion
                            "1", "1", lblCodigoProductoTN.Text, lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text,
                            "", lblNumeroCuentaDeposito.Text, lblCedulaRUCEMP.Text, "SERVICIO-TRAMA:" + sNumeroSecuencia, txtMontoPagarVarios.Text,
                            "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServiciosVarios.SelectedItem + "-" + "Nombre:" + lblNombreBeneVarios.Text + "-" + "Id:" + lblCedulaRucBeneVarios.Text + "-" + "Ref:" + txtCodigoReferenciaVarios.Text + "-" + "Id-Trama:" + sNumeroSecuencia, txtIDPersonaRealiTRXVarios.Text, txtNombrePerRealTRXVarios.Text,
                            lblValorDesgloseSeries.Text, dtB, dtSeries,
                            out sDevFecha, out sDevConcep, out sDevNumeTransaccion,
                            //----

                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                            out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                            out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                            out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("El pago se ha realizado exitosamente. ¿Desea imprimir el comprobante?");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }
            }


            if (lblTipoRecaudacion.Text == "OT")
            {
                if (lblCodigoTransaReverso.Text == "N" || lblCodigoTransaReverso.Text.Trim().Length == 0)
                {
                    lblCodigoTransaReverso.Text = "0";
                }

                GuardarPagosOTRX("GRABAR", lblTraceSW.Text, lblTokenData.Text, "", lblXMLDATAOUT.Text, int.Parse(lblAbaAdquiriente.Text), "0", lblCodigoTerminalEmp.Text, lblCodigoTransaccionProd.Text, lblCodigoTransaReverso.Text,
                                 lblDatoFactura.Text, "0", "", System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), 0, 0, 2, 840, "", lblNombreBeneVarios.Text, "0", "0", int.Parse(lblOperador.Text),
                                 sCodigoProductoFACILITO, txtCodigoReferenciaVarios.Text, lblSbdPassword.Text, lblSbdUsuario.Text, int.Parse(sNumeroSecuencia),
                                 0, "", byte.Parse(lblTipoServicioBancario.Text), Convert.ToDecimal(txtValorPagadoBeneVarios.Text), Convert.ToDecimal(txtComisionBeneVarios.Text), Convert.ToDecimal(txtValorTotoBeneVarios.Text),
                                 ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                 ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, "P", lblSecuenciaPagoOUT.Text, "", txtCodProductoVarios.Text,

                                 //---Datos Transacciones OTRX
                                 "1", "0", lblCodigoTrasaccionTN.Text, lblCodigoConceptoTN.Text, "0", "SERVICIO-TRAMA:" + sNumeroSecuencia,
                                 txtMontoPagarVarios.Text, "0", "Servicio:" + sCodigoProductoFACILITO + "-" + ddlServiciosVarios.SelectedItem + "-" + "Nombre:" + lblNombreBeneVarios.Text + "-" + "Id:" + lblCedulaRucBeneVarios.Text + "-" + "Ref:" + txtCodigoReferenciaVarios.Text + "-" + "Id-Trama:" + sNumeroSecuencia,
                                 ((objUsario)Session["usuarios"]).SCodSuc, txtIDPersonaRealiTRXVarios.Text, txtNombrePerRealTRXVarios.Text,
                                 lblValorDesgloseSeries.Text, dtB, dtSeries,

                                 out sDevFecha, out sDevNumeTransaccion,
                                 //-----

                                 out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO, out sCOMISION, out sDIRECCION, out sFECHA_COMPENSACION,
                                 out sFECHA_TRANSACCION, out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO, out sSECUENCIA_ADQUIRENTE,
                                 out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out sVALOR_TOTAL, out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA,
                                 out XML_REPLY_PAGOS, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblSecuenciaPagoOUT.Text = sSECUENCIA_ADQUIRENTE;
                    SINOMessageBox1.ShowMessage("La Recarga se ha realizado exitosamente. ¿Dese Imprimir el Comprobante?");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }
            }

            Totales("-1", sCodigoProductoFACILITO, out ds, out sMensajeError, out sEtiqueta);//**VARIOS
            if (sMensajeError.Length == 0)
            {
                lblTotalVarios.Text = ds.Tables[0].Rows[0]["total_tip_prod"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            Totales("0", "", out ds, out sMensajeError, out sEtiqueta);//***TOTAL RECAUDACION
            if (sMensajeError.Length == 0)
            {
                lblTotalRecaudacion.Text = ds.Tables[1].Rows[0]["total_recaudacion"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de registrar el pago." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName + "<br>", "Exception :  PAGO ETAPA");
        }
    }
    #endregion



    protected void grdDetalleRubVarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionarRUBVAR")
        {
            try
            {
                for (int i = 0; i < grdDetalleRubVarios.Rows.Count; i++)
                    grdDetalleRubVarios.Rows[i].BackColor = System.Drawing.Color.White;


                int sRowNum = int.Parse(e.CommandArgument.ToString());

                txtValorPagadoBeneVarios.Text = Convert.ToDecimal(((Label)grdDetalleRubVarios.Rows[sRowNum].FindControl("lblValorPagadoGRDRUBVAR")).Text).ToString("#####0.00");

                lblXMLDATAOUT.Text = ((Label)grdDetalleRubVarios.Rows[sRowNum].FindControl("lblXMLGRDRUBVAR")).Text;
                txtValorTotoBeneVarios.Text = Convert.ToDecimal(Convert.ToDecimal(txtValorPagadoBeneVarios.Text) + Convert.ToDecimal(txtComisionBeneVarios.Text)).ToString("#####0.00");

                grdDetalleRubVarios.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR RUBRO VARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR RUBRO VARIOS");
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
}
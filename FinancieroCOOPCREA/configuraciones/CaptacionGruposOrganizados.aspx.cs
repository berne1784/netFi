using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosDAL;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDeValidacion;

public partial class configuraciones_CaptacionGruposOrganizados : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "GRUPORG";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarSucursales();
            ListaGruposOrg();

            dtConfiguraciones.DtDetalleGrupoOrgDataTable dtDetalle = new dtConfiguraciones.DtDetalleGrupoOrgDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalle.DataSource = dtDetalle;
            grdDetalle.DataBind();

            lblNEW.Text = "NEW";
        }
    }

    void CargarSucursales()
    {
        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursal.DataTextField = "descripcion";
                ddlSucursal.DataValueField = "codigo_sucursal";
                ddlSucursal.DataSource = dt.Tables[0];
                ddlSucursal.DataBind();
                ddlSucursal_SelectedIndexChanged(null, null);
            }
            else
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR SUCURSALES");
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
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUCURSALES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void ListaGruposOrg()
    {
        string sPV_Error;
        try
        {
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).ListaGrupos(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlTipoGrupo.DataTextField = "descripcion";
                    ddlTipoGrupo.DataValueField = "tipo_grupo";
                    ddlTipoGrupo.DataSource = dt.Tables[0];
                    ddlTipoGrupo.DataBind();
                    ddlTipoGrupo_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA GRUPOS ORGANIZADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA GRUPOS ORGANIZADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA GRUPOS ORGANIZADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA GRUPOS ORGANIZADOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA GRUPOS ORGANIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA GRUPOS ORGANIZADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void NuevoDetalle()
    {
        txtNroSocio.Text = null;
        txtNombreSocio.Text = null;
        txtValor.Text = null;
        ddlEstadoDetalle.SelectedIndex = 0;
        txtObservacionesDetalle.Text = null;
        ddlTipoValorDetalle.SelectedIndex = 0;
        lblNEW.Text = "NEW";
    }

    void Guardar(string sAccion)
    {
        string sCodigoGrupoOutput, sMensaje, spverr;
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            //*****************VALIDA IDENTIFICACION
            if (txtCedula.Text.Trim().Length <= 10)
            {
                try
                {
                    bool b = (new clsComprobantes(objGen)).ValidaRUC_ID(txtCedula.Text, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA IDENTIFICACIÓN CEDULA", spverr, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA IDENTIFICACIÓN CEDULA");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    if (sError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA IDENTIFICACIÓN CEDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA IDENTIFICACIÓN CEDULA");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA IDENTIFICACIÓN CEDULA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA IDENTIFICACIÓN CEDULA");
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
                try
                {
                    //VALIDA RUC
                    bool b = (new clsComprobantes(objGen)).ValidaRUC_ID(txtCedula.Text, out spverr, out sError);

                    if (spverr.Trim().Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA IDENTIFICACIÓN RUC", spverr, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA IDENTIFICACIÓN RUC");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    if (sError.Length != 0)
                    {
                    
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA IDENTIFICACIÓN RUC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA IDENTIFICACIÓN RUC");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA IDENTIFICACIÓN RUC", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA IDENTIFICACIÓN RUC");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //*********************FIN VALIDA IDENTIFICACION

            DataSet dtA = new DataSet();

            DataTable dt = new DataTable("DetGrupoOrg");

            dt.Columns.Add("codigo_socio");
            dt.Columns.Add("tipo_grupo");
            dt.Columns.Add("valor");
            dt.Columns.Add("tipo_valor");
            dt.Columns.Add("tipo_descuento");
            dt.Columns.Add("saldo");
            dt.Columns.Add("vencido");
            dt.Columns.Add("estado");
            dt.Columns.Add("observaciones");

            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["codigo_socio"] = ((Label)grdDetalle.Rows[i].FindControl("lblCodigoGRDDETALLE")).Text;
                dw["tipo_grupo"] = ((Label)grdDetalle.Rows[i].FindControl("lblTipoGrupoGRDDETALLE")).Text;
                dw["valor"] = ((Label)grdDetalle.Rows[i].FindControl("lblValorGRDDETALLE")).Text;
                dw["tipo_valor"] = ((Label)grdDetalle.Rows[i].FindControl("lblTipoValorGRDDETALLE")).Text;
                dw["tipo_descuento"] = ((Label)grdDetalle.Rows[i].FindControl("lblTipoDescuentoGRDDETALLE")).Text;
                dw["saldo"] = ((Label)grdDetalle.Rows[i].FindControl("lblSaldoGRDDETALLE")).Text;
                dw["vencido"] = ((Label)grdDetalle.Rows[i].FindControl("lblVencidoGRDDETALLE")).Text;
                dw["estado"] = ((Label)grdDetalle.Rows[i].FindControl("lblEstadoGRDDETALLE")).Text;
                dw["observaciones"] = ((Label)grdDetalle.Rows[i].FindControl("lblObservacionesGRDDETALLE")).Text;

                dt.Rows.Add(dw);
            }

            dtA.Tables.Add(dt);

            string sPVError;
            if ((new clsConfTransacciones(objGen)).GrabarCabDetCaptaGrupOrg(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser,txtCodOrg.Text, txtDescripcion.Text, txtDireccion.Text, txtTelefono.Text,
                                                   txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlSucursal.SelectedValue, "1",
                                                   ddlTipoGrupo.Text, txtCodSocioPresi.Text, txtCodSocioVocal.Text, txtCodSocioSecreatario.Text, txtCodSocioVocal.Text,
                                                   txtFechaInicial.Text, txtFechaFinal.Text, ddlEstado.SelectedValue,
                                                   txtMontoMaximo.Text, txtNombreRepresentante.Text, txtCedula.Text, dtA,
                                                   out sCodigoGrupoOutput, out sMensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sAccion == "GRABAR")
                    {
                        txtCodOrg.Text = sCodigoGrupoOutput;
                        ListadoGruposOrganizados("CD", txtCodOrg.Text);
                    }

                    if (sAccion == "ELIMINAR")
                        Nuevo();

                    OKMessageBox1.ShowMessage(sMensaje);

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

    void ListadoGruposOrganizados(string sTipoBusqueda, string sFiltro)
    {
        string sPV_Error;
        try
        {
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).ListaGruposOrg(sTipoBusqueda, sFiltro, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sTipoBusqueda != "CD")
                    {
                        grdBusqueda.DataSource = dt.Tables[0];
                        grdBusqueda.DataBind();
                    }
                    else
                    {
                        txtCodOrg.Text = dt.Tables[0].Rows[0]["CODIGO_EMPRESA_GRUPORG"].ToString();
                        txtDescripcion.Text = dt.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                        txtNombreRepresentante.Text = dt.Tables[0].Rows[0]["NOMBRE_REPRESENTANTE"].ToString();
                        txtCedula.Text = dt.Tables[0].Rows[0]["CEDULA_RUC_REPRESENTANTE"].ToString();
                        txtDireccion.Text = dt.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                        txtTelefono.Text = dt.Tables[0].Rows[0]["TELEFONOS"].ToString();
                        ddlSucursal.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                        ddlSucursal_SelectedIndexChanged(null, null);
                        ddlTipoGrupo.SelectedValue = dt.Tables[0].Rows[0]["TIPO_GRUPO"].ToString();
                        ddlTipoGrupo_SelectedIndexChanged(null, null);

                        txtCodSocioPresi.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO_PRESI"].ToString();
                        txtNombreSocioPresi.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO_PRESI"].ToString();
                        txtCodSocioSecreatario.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO_SECRE"].ToString();
                        txtNombreSocioSecretario.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO_SECRE"].ToString();
                        txtCodSocioTesorero.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO_TESO"].ToString();
                        txtNombreSocioTesorero.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO_TESO"].ToString();
                        txtCodSocioVocal.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO_VOCAL"].ToString();
                        txtNombreSocioVocal.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO_VOCAL"].ToString();

                        txtFechaInicial.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_INICIAL"].ToString()).ToString("dd/MM/yyyy");
                        txtFechaFinal.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_FINAL"].ToString()).ToString("dd/MM/yyyy");
                        ddlEstado.SelectedValue = dt.Tables[0].Rows[0]["ESTADO"].ToString();
                        txtMontoMaximo.Text = dt.Tables[0].Rows[0]["MONTO_MAXIMO"].ToString();
                        txtObservaciones.Text = dt.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

                        dtConfiguraciones.DtDetalleGrupoOrgDataTable dtDetalle = new dtConfiguraciones.DtDetalleGrupoOrgDataTable();
                        dtDetalle.Merge(dt.Tables[1], true, MissingSchemaAction.Ignore);
                        ViewState.Add("detalle", dtDetalle);
                        grdDetalle.DataSource = dtDetalle;
                        grdDetalle.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA GRUPOS ORGANIZADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA GRUPOS ORGANIZADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA GRUPOS ORGANIZADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA GRUPOS ORGANIZADOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA GRUPOS ORGANIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA GRUPOS ORGANIZADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Nuevo()
    {
        txtCodOrg.Text = null;
        txtDescripcion.Text = null;
        txtNombreRepresentante.Text = null;
        txtCedula.Text = null;
        txtDireccion.Text = null;
        txtTelefono.Text = null;
        ddlSucursal.SelectedIndex = 0;
        ddlSucursal_SelectedIndexChanged(null, null);
        ddlTipoGrupo.SelectedIndex = 0;
        ddlTipoGrupo_SelectedIndexChanged(null, null);
        txtFechaInicial.Text = null;
        txtFechaFinal.Text = null;
        ddlEstado.SelectedIndex = 0;
        txtMontoMaximo.Text = null;
        txtObservaciones.Text = null;

        dtConfiguraciones.DtDetalleGrupoOrgDataTable dtDetalle = new dtConfiguraciones.DtDetalleGrupoOrgDataTable();
        ViewState.Add("detalle", dtDetalle);
        grdDetalle.DataSource = dtDetalle;
        grdDetalle.DataBind();

    }
    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursal.Text = ddlSucursal.SelectedValue;
    }

    protected void ddlTipoGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoGrupo.Text = ddlTipoGrupo.SelectedValue;
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        DateTime date;

        if (txtDescripcion.Text.Length == 0 || txtNombreRepresentante.Text.Length == 0 || txtCedula.Text.Length == 0 || txtDireccion.Text.Length == 0 ||
            txtTelefono.Text.Length == 0 || txtFechaInicial.Text.Length == 0 || txtFechaFinal.Text.Length == 0 || txtMontoMaximo.Text.Length == 0 ||
            ddlEstado.SelectedValue.Length == 0 || ddlSucursal.SelectedValue.Length == 0 || ddlTipoGrupo.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar la Información...");
            return;
        }

        if (!DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
        {
            OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
            return;
        }


        /*if (grdDetalle.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Detalle...");
            return;
        }*/

        Guardar("GRABAR");
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            string[] IDClase = new string[2];
            string sClase = "";

            char[] delimiterChars = { ':' };
            string[] words = ddlTipoGrupo.SelectedItem.ToString().Split(delimiterChars);

            sClase = words[0];

            if (sClase == "C")
            {
                if (txtValor.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Valor cuando el tipo de Grupo es CREDITO.");
                    return;
                }
            }

            if (txtNroSocio.Text.Length == 0 || txtNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar los Datos del Socio...");
                return;
            }


            if (lblNEW.Text == "NEW")
            {
                for (int i = 0; i < grdDetalle.Rows.Count; i++)
                {
                    if (txtNroSocio.Text == ((Label)grdDetalle.Rows[i].FindControl("lblCodigoGRDDETALLE")).Text)
                    {
                        OKMessageBox1.ShowMessage("No se puede agregar al Socios porque ya se ingreso anteriormente...");
                        return;
                    }
                }

                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                dtDetalle.Rows.Add(txtNroSocio.Text,//***CODIGO_SOCIO
                                    txtNombreSocio.Text,//***NOMBRE_SOCIO
                                    ddlTipoGrupo.SelectedValue,//***TIPO_GRUPO
                                    txtValor.Text,//***VALOR
                                    ddlTipoValorDetalle.SelectedValue,//***TIPO_VALOR
                                    "N",//***TIPO_DESCUENTO
                                    "0.00",//***SALDO
                                    "0.00",//***VENCIDO
                                    ddlEstadoDetalle.SelectedValue,
                                    txtObservacionesDetalle.Text
                                    );
                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                NuevoDetalle();
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNEW.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalle"];

                dtdetalle.Rows[rowNum]["CODIGO_SOCIO"] = txtNroSocio.Text;
                dtdetalle.Rows[rowNum]["NOMBRE_SOCIO"] = txtNombreSocio.Text;
                dtdetalle.Rows[rowNum]["TIPO_GRUPO"] = ddlTipoGrupo.SelectedValue;
                dtdetalle.Rows[rowNum]["VALOR"] = txtValor.Text;
                dtdetalle.Rows[rowNum]["TIPO_VALOR"] = ddlTipoValorDetalle.SelectedValue;
                dtdetalle.Rows[rowNum]["TIPO_DESCUENTO"] = "N";
                dtdetalle.Rows[rowNum]["SALDO"] = "0.00";
                dtdetalle.Rows[rowNum]["VENCIDO"] = "0.00";
                dtdetalle.Rows[rowNum]["ESTADO"] = ddlEstadoDetalle.SelectedValue;
                dtdetalle.Rows[rowNum]["OBSERVACIONES"] = txtObservacionesDetalle.Text;

                ViewState["detalle"] = dtdetalle;
                grdDetalle.DataSource = dtdetalle;
                grdDetalle.DataBind();

                lblNEW.Text = "NEW";

                NuevoDetalle();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDetalle.Rows.Count; i++)
                    grdDetalle.Rows[i].BackColor = System.Drawing.Color.White;

                grdDetalle.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNEW.Text = rowNum.ToString();
                txtNroSocio.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblCodigoGRDDETALLE")).Text;
                txtNombreSocio.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblNombreGRDDETALLE")).Text;
                txtValor.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblValorGRDDETALLE")).Text;
                ddlTipoValorDetalle.SelectedValue = ((Label)grdDetalle.Rows[rowNum].FindControl("lblTipoValorGRDDETALLE")).Text;
                ddlEstadoDetalle.SelectedValue = ((Label)grdDetalle.Rows[rowNum].FindControl("lblEstadoGRDDETALLE")).Text;
                txtObservacionesDetalle.Text = ((Label)grdDetalle.Rows[rowNum].FindControl("lblObservacionesGRDDETALLE")).Text;

                grdDetalle.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DATOS");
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
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdDetalle.DataSource = dtDetalle;
                grdDetalle.DataBind();

                NuevoDetalle();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR DATOS DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS DETALLE");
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

    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + txtNroSocio.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    txtNombreSocio.Text = dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
            //}
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select vds.nombres_socio from v_datos_socios vds where codigo_socio =" + txtNroSocio.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreSocio.Text = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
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
        Response.Redirect("CaptacionGruposOrganizados.aspx");
    }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sCodigo;
        try
        {
            if (e.CommandName == "seleccionar")
            {
                for (int i = 0; i < grdBusqueda.Rows.Count; i++)
                    grdBusqueda.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBusqueda.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                sCodigo = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblCodigoGRDBUS")).Text;

                ListadoGruposOrganizados("CD", sCodigo);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SECUENCIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SECUENCIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaGrupOrg_Click(object sender, EventArgs e)
    {
        ListadoGruposOrganizados(rblTipoBusqueda.SelectedValue, txtBusqueda.Text);
        ModalPopupExtender5.Show();
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        txtBusqueda.Text = null;
        grdBusqueda.DataSource = null;
        grdBusqueda.DataBind();
        rblTipoBusqueda.SelectedValue = "D";

        ModalPopupExtender5.Show();
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ModalPopupExtender5.Show();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (txtCodOrg.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha recuerado ningun Grupo Organizado para la Eliminación...");
            return;
        }
        Guardar("ELIMINAR");
    }

    protected void btnBuscaSocioPresi_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListaSociosPopupGrupos.aspx?codigo=hidCodPRESI&nombre=hidNomPRESI");
        ModalPopupExtender2.OnCancelScript = "CancelarLG()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayLG('PRESI')";
        ModalPopupExtender2.Show();
    }

    protected void btnBuscaSocioTesorre_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListaSociosPopupGrupos.aspx?codigo=hidCodTESO&nombre=hidNomTESO");
        ModalPopupExtender2.OnCancelScript = "CancelarLG()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayLG('TESO')";
        ModalPopupExtender2.Show();
    }

    protected void btnBuscaSocioSecre_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListaSociosPopupGrupos.aspx?codigo=hidCodSECRE&nombre=hidNomSECRE");
        ModalPopupExtender2.OnCancelScript = "CancelarLG()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayLG('SECRE')";
        ModalPopupExtender2.Show();
    }

    protected void btnBuscarSocioVocal_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListaSociosPopupGrupos.aspx?codigo=hidCodVOCAL&nombre=hidNomVOCAL");
        ModalPopupExtender2.OnCancelScript = "CancelarLG()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayLG('VOCAL')";
        ModalPopupExtender2.Show();
    }

    protected void txtCodSocioPresi_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + txtCodSocioPresi.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    txtNombreSocioPresi.Text = dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
            //}
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select vds.nombres_socio from v_datos_socios vds where codigo_socio =" + txtCodSocioPresi.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreSocioPresi.Text = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SOCIOS PRESIDENTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIOS PRESIDENTE");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIOS PRESIDENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIOS PRESIDENTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCodSocioTesorero_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + txtCodSocioTesorero.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    txtNombreSocioTesorero.Text = dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
            //}
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select vds.nombres_socio from v_datos_socios vds where codigo_socio =" + txtCodSocioTesorero.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreSocioTesorero.Text = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SOCIOS TESORERO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIOS TESORERO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIOS TESORERO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIOS TESORERO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCodSocioSecreatario_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + txtCodSocioSecreatario.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    txtNombreSocioSecretario.Text = dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
            //}
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select vds.nombres_socio from v_datos_socios vds where codigo_socio =" + txtCodSocioSecreatario.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreSocioSecretario.Text = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SOCIOS SECRETARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIOS SECRETARIO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIOS SECRETARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIOS SECRETARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCodSocioVocal_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios where codigo_socio=" + txtCodSocioVocal.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    txtNombreSocioVocal.Text = dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
            //                          dtDatos.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
            //}
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select vds.nombres_socio from v_datos_socios vds where codigo_socio =" + txtCodSocioVocal.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreSocioVocal.Text = dtDatos.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SOCIOS VOCAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIOS VOCAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIOS VOCAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIOS VOCAL");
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
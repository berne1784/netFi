using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosTarjetaDebito;
using System.Data;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Net;
using System.IO;
using CapaDeDatosCredito;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, PVError, sExtension, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_DEBITO_NOTIFICACIONES";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            DataTable dtNot = new DataTable();
            DataRow dr;
            dtNot.Columns.Add(new DataColumn("codigo_notificacion", typeof(Int32)));
            dtNot.Columns.Add(new DataColumn("descripcion", typeof(string)));

            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaTiposNotificaValor(out sError);
            for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
            {
                if (dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("3"))
                {
                    dr = dtNot.NewRow();
                    dr[0] = dt.Tables[0].Rows[j]["codigo_notificacion"];
                    dr[1] = dt.Tables[0].Rows[j]["descripcion"];
                    dtNot.Rows.Add(dr);

                }
            }

            cmbTiposNotificaciones.DataTextField = "descripcion";
            cmbTiposNotificaciones.DataValueField = "codigo_notificacion";
            cmbTiposNotificaciones.DataSource = dtNot;
            cmbTiposNotificaciones.DataBind();
            cmbTiposNotificaciones_SelectedIndexChanged(null, null);

            lblIP.Text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
            txtFechaF_CalendarExtender.SelectedDate = DateTime.Today;
        }
    }

    void CargarNumerosTelefonicos()
    {
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarNumTelefonicos(txtCodigoSocio.Text, lblIP.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoEmp, out sExtension, out PVError, out sError);
        if (sError.Length == 0)
        {
            if (PVError.Length == 0)
            {
                grdNumTelSocioGaran.DataSource = dt.Tables[0];
                grdNumTelSocioGaran.DataBind();

                lblExtension.Text = sExtension;

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CAARGAR NUMERO TELEFONICO", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR NUMERO TELEFONICO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CAARGAR NUMERO TELEFONICO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR NUMERO TELEFONICO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdBuscaCredito_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNumeroCredito.Text.Length == 0)
                return;

            string sNotificacion, sEstadoNot;
            DataSet dt = (new clsTarjetasDebito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);
            if (sError.Length == 0)
            {
                txtFecha.Text = dt.Tables[0].Rows[0]["fecha"].ToString();
                txtCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                txtNombreSocio.Text = dt.Tables[0].Rows[0]["socio"].ToString();
                txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                txtCelular.Text = dt.Tables[0].Rows[0]["telefono"].ToString();
                txtCedula.Text = dt.Tables[0].Rows[0]["cedula"].ToString();
                txtNombreUsuario.Text = dt.Tables[0].Rows[0]["usuario_nombres"].ToString();

                txtNumNot.Text = sNotificacion;
                //cmbEstado.SelectedValue = sEstadoNot;

                grdNotificaciones.DataSource = dt.Tables[1];
                grdNotificaciones.DataBind();

                CargarNumerosTelefonicos();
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
    protected void cmdBusEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sNotificacion, sEstadoNot;
        DataSet dt = (new clsTarjetasDebito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);
        grdNotificaciones.DataSource = dt.Tables[0];
        grdNotificaciones.DataBind();
    }
    protected void grdNotificaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblNot")).Text;

                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ELIMINA_NOTIFICACION(txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser,sCodigo, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out PVError, out sError))
                {

                    if (PVError.Length == 0)
                    {
                        cmdBusEstado_SelectedIndexChanged(null, null);
                        OKMessageBox1.ShowMessage("Se Elimino Satisfactoriamente...");
                    }
                    else
                    {
                       

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINA NOTIFICACION", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINA NOTIFICACION");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINA NOTIFICACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINA NOTIFICACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINA NOTIFICACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINA NOTIFICACION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string sValor;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                txtNotificacion.Text = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblNot")).Text;
                cmbTiposNotificaciones.SelectedValue = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblCodNotifGRD")).Text;
                cmbTiposNotificaciones_SelectedIndexChanged(null, null);
                sValor = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblValor")).Text;
                txtValor.Text = Convert.ToDecimal(sValor.ToString()).ToString("###,##0.00");
                txtFechComproPago.Text = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblFechaCompPago")).Text;
                txtObservaciones.Text = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblObserR")).Text;

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
        string numNoti = "";
		string StipoNotificacion = "";

		//if (txtCodTipoNotifica.Text != "3" && txtCodTipoNotifica.Text != "4" && txtCodTipoNotifica.Text != "5" && txtCodTipoNotifica.Text != "7")
		//{
		//    StipoNotificacion = "T";
		//}
		//else
		//{
		//    StipoNotificacion = "E";
		//}
		StipoNotificacion = "T";
        try
        {
            cmdGrabar.Enabled = true;
            string FechaNoti;
            if (txtFechComproPago.Text.Length == 0)
            {
                FechaNoti = "01/01/1900";
            }
            else
            {
                FechaNoti = txtFechComproPago.Text;
            }

            lblfechaCompromiso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

			if (Convert.ToDateTime(txtFechComproPago.Text) < Convert.ToDateTime(lblfechaCompromiso.Text))
			{
				OKMessageBox1.ShowMessage("Fecha de Compromiso de Pago Ingresada no puede ser menor a la fecha actual..");
				return;
			}

			if (txtNotificacion.Text.Trim().Length == 0 && txtValor.Text.Trim().Length > 0)
            {
				if ((new clsTarjetasDebito((objGeneral)Session["servidor"])).GrabarP_GRABAR_NOTIFICACION(txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtValor.Text,
								txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoUser, cmbEstado.SelectedValue.ToString(),
								cmbTiposNotificaciones.SelectedValue.ToString(), FechaNoti, out numNoti, out PVError, out sError))
				{
					if (PVError.Length == 0)
					{
						cmdBuscaCredito_Click(null, null);
						OKMessageBox1.ShowMessage("Grabo Satisfactoriamente...");
						txtNotificacion.Text = numNoti;
						cmdGrabar.Enabled = false;
					}
					else
					{
						OKMessageBox1.ShowMessage(PVError);

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR NOTIFICACION", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR NOTOFICACION");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR NOTIFICACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR NOTIFICACION");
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
                OKMessageBox1.ShowMessage("Tiene Que Realizar Nueva Notificacion...");
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR NOTIFICACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR NOTOFICACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void cmdNueva_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/TarjetasDebito/notificaciones.aspx");
    }

    r2d2 r = new r2d2();

    protected void txtCodTipoNotifica_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTiposNotificaciones.SelectedValue = txtCodTipoNotifica.Text;
            cmbTiposNotificaciones_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtCodTipoNotifica.Text = "";
        }
    }


    protected void cmbTiposNotificaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sValor;
        txtCodTipoNotifica.Text = cmbTiposNotificaciones.SelectedValue;

        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaTiposNotificaValor(out sError);
        //T o P SON ENTREGADOS
        //E SON PENDIENTES
        for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
        {
            if (txtCodTipoNotifica.Text.Trim().Equals(dt.Tables[0].Rows[j]["codigo_notificacion"]))
            {
                sValor = dt.Tables[0].Rows[j]["valor"].ToString();
                txtValor.Text = Convert.ToDecimal(sValor.ToString()).ToString("###,##0.00");

                lblTipoNotifi.Text = dt.Tables[0].Rows[j]["TIPO"].ToString();

                cmbEstado_SelectedIndexChanged(null, null);
            }
        }


    }
    protected void txtValor_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTiposNotificaciones.SelectedValue = txtValor.Text;
            cmbTiposNotificaciones_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtValor.Text = "";
        }
    }
    protected void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lblTipoNotifi.Text == "T" || lblTipoNotifi.Text == "P")
        {
            cmbEstado.SelectedValue = "R";
        }

        if (lblTipoNotifi.Text == "E")
        {
            cmbEstado.SelectedValue = "P";
        }
    }
    protected void grdNumTelSocioGaran_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdNumTelSocioGaran.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblNumTel.Text = ((Label)grdNumTelSocioGaran.SelectedRow.FindControl("lblNumeroGRD")).Text;
            lblDireccion.Text = "http://192.168.0.251/clicktocall/index.php?targetNum=" + lblNumTel.Text + "&sourceNum=" + lblExtension.Text;
            lnkDireccion.Text = lblDireccion.Text;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TELEFONO SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TELEFONO SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void lnkDireccion_Click(object sender, EventArgs e)
    {
        Response.Redirect(lblDireccion.Text);
    }

    protected void cmdImprimirCuadre_Click(object sender, EventArgs e)
    {
        string FechaCuadre = System.DateTime.Now.ToString("dd/MM/yyyy");
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet ds = new DataSet();
        DataSet ds1 = new DataSet();
        DataSet dtJefeAge = new DataSet();
        try
        {
            ds = (new clsTarjetasDebito((objGeneral)Session["servidor"])).CargaP_DATOS_CUADRE(((objUsario)Session["usuarios"]).SCodigoUser, txtFechaI.Text, txtFechaF.Text, out sError);

            ds1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT USU_NOMBRES|| ' ' || USU_APELLIDOS  AS COORDINADOR "
                                                                      + "FROM SIFV_USUARIOS_SISTEMA "
                                                                      + "WHERE CODIGO_CARGO  = 44 AND ESTADO = 'A' AND ROWNUM=1", out sError)); //+FechaCuadre
            if (ds1.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Error : No existe cargo de Supervisor de Cobranzas");
                return;
            }

            //if (txtCodigoSocio.Text.Length == 0)
            //{
            //    OKMessageBox1.ShowMessage("No existe el código del socio.");
            //    return;
            //}

            //DataSet ds2 = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios where codigo_socio = " + txtCodigoSocio.Text, out sError)); //+FechaCuadre
            //if (ds2.Tables[0].Rows.Count == 0)
            //{
            //    OKMessageBox1.ShowMessage("Error : Datos Socio Vista (v_datos_socios)");
            //    return;
            //}

           dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                        "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                        "where v.codigo_ventanilla = " + objUse.SCodSuc + " union " +
                                                        "select " + objUse.SCodSuc + " codigo_ventanilla from dual )) and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                        "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + objUse.SCodSuc + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                        "end and estado = 'A'", out sError));

            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia o Supervisor Ventanilla.<br>" +
                                              "Sucursal: " + objUse.SCodSuc);
                    return;
                }
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS JEFE DE AGENCIA");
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

            OKMessageBox1.ShowMessage(ex.Message + " " + linea);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS JEFE DE AGENCIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS JEFE DE AGENCIA");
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
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\GestionConbranzaNotif_" + sIP + ".pdf";

            string sOutMeses, sOutDias;

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 07, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 07, Font.NORMAL);
            Font letratitulos = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(7);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .1f, .3f, .4f, .1f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tDetCert = new PdfPTable(7);
            tDetCert.WidthPercentage = 100;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { .1f, .1f, .3f, .4f, .1f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            //tDetComp.SpacingAfter = 01f;

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };
            tRecuadro.SpacingAfter = 30f;
            // tRecuadro.SpacingBefore = 30f;


            PdfPCell celd = new PdfPCell(new Phrase("CUADRE DIARIO GESTIÓN DE ENTREGA\n\nTarjetas de Débito", letratitulos));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Usuario :    " + objUse.SNomApe , letraFirmas));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("Fecha Cuadre Desde : " + Convert.ToDateTime(txtFechaI.Text).ToString("dd") + " de " + Convert.ToDateTime(txtFechaI.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaI.Text).ToString("yyyy")
                + "                                   Hasta : " + Convert.ToDateTime(txtFechaF.Text).ToString("dd") + " de " + Convert.ToDateTime(txtFechaF.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaF.Text).ToString("yyyy") +"\n\n\n" , letraFirmas));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            Doc.Add(tcab);

            PdfPCell celd4 = new PdfPCell(new Phrase("# Tarjeta", letraTabla));
            celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Cod. Socio", letraTabla));
            celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("Nomb. Socio", letraTabla));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd6);

            PdfPCell celd8 = new PdfPCell(new Phrase("Observacion", letraTabla));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd8);
            
            PdfPCell celd9 = new PdfPCell(new Phrase("Tipo Proceso", letraTabla));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("F.Notif.", letraTabla));
            celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("F.Compromiso", letraTabla));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd11);

            Doc.Add(tpag1);


            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    PdfPCell celDetCert = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["NUMERO_TARJETA"].ToString(), letravalor));
                    celDetCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert);

                    PdfPCell celDetCertCta = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(), letravalor));
                    celDetCertCta.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCertCta.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCertCta);

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["NOMBRES"].ToString(), letravalor));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetCert.AddCell(celDetCert1);

                    PdfPCell celDetCert3 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["observaciones_e"].ToString(), letravalor));
                    celDetCert3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetCert.AddCell(celDetCert3);

                    PdfPCell celDetCert4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["TIPO_NOTIFI"].ToString(), letravalor));
                    celDetCert4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert4);

                    PdfPCell celDetCert5 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["fecha_notificacion"].ToString(), letravalor));
                    celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert5);


                    PdfPCell celDetCert6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["fecha_comp_pago"].ToString(), letravalor));
                    celDetCert6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert6.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetCert.AddCell(celDetCert6);
                }

                PdfPCell celda = new PdfPCell((tDetCert));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 5;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);


                PdfPCell celda1 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                + objUse.SNomApe, letraFirmas));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celda2 = new PdfPCell(new Phrase(" ", letraFirmas));
                celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell celda3 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                + "Nombre   :  " + dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString() + "\n"
                + "Cargo      :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n", letraFirmas));
                celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda3.HorizontalAlignment = Element.ALIGN_CENTER;

                tpag3.AddCell(celda1);
                tpag3.AddCell(celda2);
                tpag3.AddCell(celda3);
                Doc.Add(tpag3);


                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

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
            else
            {
                OKMessageBox1.ShowMessage("No existe registros para esta fecha");
                return;
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION DOCUMENTO ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION DOCUMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void txtFechComproPago_TextChanged(object sender, EventArgs e)
	{
        lblfechaCompromiso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

		if (Convert.ToDateTime(txtFechComproPago.Text) < Convert.ToDateTime(lblfechaCompromiso.Text))
		{
			txtFechComproPago.Text = "";
			txtFechComproPago.Focus();
			OKMessageBox1.ShowMessage("Fecha Ingresada no puede ser menor a la fecha actual..");
			return;
		}

	}
}
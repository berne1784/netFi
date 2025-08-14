using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_BandejaJuridicoCredito : System.Web.UI.Page
{
    string opcionBandeja = "BDJ_JURIDICO_CREDITO";
    string sMensajeError, sEtiqueta;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dtEstadoJuridico = getEstadoJuridicoCredito(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else 
            {
                
            }

            getObservacionInternaJuridico(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {

            }
        }
    }

    

    private DataSet getCredGarantHipotecariaPrendaria() {
        string sError = "";
        DataSet dslstCredito = null;

        try
        {
            string fechaInicial = txtFechaIniLiq.Text;
            string fechaFin = txtFechaFinalLiq.Text;
            dslstCredito = (new clsInformacion((objGeneral)Session["servidor"]))
                .CargarDatosSql("SELECT * " +
                    "FROM( " +
                          "select  c.numero_credito, c.fecha_credito, c.cant_soli, p.codigo_persona as codigo_socio, " +
                          "        pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres as nombre_socio, " +
                          "        gara_descrip as descripcion_bien, gara_avaluo as avaluo, gara_fecha_cons as fecha_hipoteca, num_documento_gara as num_reg_propiedad, apellidos_duenio as apellidos_propietario, " +
                          "        nombres_duenio as nombres_propietario, num_id as num_id_propietario, num_formaliza, to_char(num_arch) as numero_archivo, " +
                          "        nvl((select max(codigo_estado) " +
                          "              from cred_estado_ubica_hipotecas " +
                          "              where numero_credito = c.numero_credito " +
                          "              and fecha_estado = (select max(fecha_estado) from cred_estado_ubica_hipotecas where numero_credito = c.numero_credito) " +
                          "          ), 1) as codigo_estado, c.estado_cred, (select cb.descripcion_estado from coopcrea.cred_creditos_bandeja_estados cb where cb.codigo_estado = c.estado_cred and cb.codigo_opcion = 'BDJ_JURIDICO_CREDITO') as descripcion_estado,  " +
                          "     c.codigo_sucursal, (SELECT DESCRIPCION FROM SIFV_SUCURSALES s WHERE s.CODIGO_SUCURSAL = C.CODIGO_SUCURSAL) NOMBRE_SUCURSAL, " +
                          "     (SELECT sus.usu_cargo FROM COOPCREA.sifv_usuarios_sistema sus "+
                          "      inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario "+
                          "      where sur.codigo_sucursal = C.CODIGO_SUCURSAL AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as usuario_cargo, " +
                          "     (SELECT sus.email FROM COOPCREA.sifv_usuarios_sistema sus "+
                          "     inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario "+
                          "     where sur.codigo_sucursal = C.CODIGO_SUCURSAL AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as email, " +
                          "     (SELECT sus.usu_nombres||' '|| sus.usu_apellidos as nombre_usuario "+
                          "     FROM COOPCREA.sifv_usuarios_sistema sus " +
                          "     inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                          "     where sur.codigo_sucursal = C.CODIGO_SUCURSAL AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as nombre_usuario, " +
                          "     (SELECT sus.codigo_usuario " +
                          "     FROM COOPCREA.sifv_usuarios_sistema sus " +
                          "     inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                          "     where sur.codigo_sucursal = C.CODIGO_SUCURSAL  AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as codigo_usuario_agencia " +
                          "     from cred_creditos c " +
                          "     inner join cred_garantias_reales gr on gr.numero_credito = c.numero_credito " +
                          "     inner join cred_garantias_creditos gc on gc.numero_credito = c.numero_credito " +
                          "      inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio " +
                          "      left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio " +
                          "            where trunc(c.fecha_credito) between '"+ fechaInicial + "' and '"+ fechaFin + "' and c.estado_cred in ('C', 'L','J','K') and gc.tiga_codigo in ('01') " +
                          "union all " +
                          "            select distinct c.numero_credito, c.fecha_credito, c.cant_soli, p.codigo_persona as codigo_socio, " +
                          "                    pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres as nombre_socio, " +
                          "                    gr.descripcion_prenda as descripcion_bien, gr.valor_avaluo as avaluo, gr.fecha_registro_propiedad as fecha_hipoteca, gr.num_reg_propiedad as num_reg_propiedad, gr.apellidos_propietario as apellidos_propietario, " +
                          "                    gr.nombres_propietario as nombres_propietario, gr.cedula_ruc_propietario as num_id_propietario,  num_formaliza, gr.num_reg_propiedad as numero_archivo, " +
                          "                  nvl((select max(codigo_estado) from cred_estado_ubica_hipotecas " +
                          "                                                 where numero_credito = c.numero_credito " +
                          "                          and fecha_estado = (select max(fecha_estado) from cred_estado_ubica_hipotecas where numero_credito = c.numero_credito) " +
                          "                      ),1) as codigo_estado, c.estado_cred, (select cb.descripcion_estado from coopcrea.cred_creditos_bandeja_estados cb where cb.codigo_estado = c.estado_cred and cb.codigo_opcion = 'BDJ_JURIDICO_CREDITO') as descripcion_estado,  " +
                          "     c.codigo_sucursal, (SELECT DESCRIPCION FROM SIFV_SUCURSALES s WHERE s.CODIGO_SUCURSAL = C.CODIGO_SUCURSAL) NOMBRE_SUCURSAL, " +
                          "     (SELECT sus.usu_cargo FROM COOPCREA.sifv_usuarios_sistema sus " +
                          "      inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                          "      where sur.codigo_sucursal = 1 AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as usuario_cargo, " +
                          "     (SELECT sus.email FROM COOPCREA.sifv_usuarios_sistema sus " +
                          "     inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                          "     where sur.codigo_sucursal = C.CODIGO_SUCURSAL AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as email, " +
                          "     (SELECT sus.usu_nombres||' '|| sus.usu_apellidos as nombre_usuario "+
                          "     FROM COOPCREA.sifv_usuarios_sistema sus " +
                          "     inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                          "     where sur.codigo_sucursal = C.CODIGO_SUCURSAL AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as nombre_usuario, " +
                          "     (SELECT sus.codigo_usuario " +
                          "     FROM COOPCREA.sifv_usuarios_sistema sus " +
                          "     inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                          "     where sur.codigo_sucursal = C.CODIGO_SUCURSAL  AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A') as codigo_usuario_agencia " +
                          "            from cred_creditos c " +
                          "                 inner join cred_garantias_prendarias gr on gr.numero_credito = c.numero_credito " +
                          "                inner join cred_garantias_creditos gc on gc.numero_credito = c.numero_credito " +
                          "                 inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio  " +
                          "                 left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio  " +
                          "            where trunc(c.fecha_credito) between '" + fechaInicial + "' and '" + fechaFin + "' and c.estado_cred in ('C', 'L','J','K') " +
                          "           ) tab " +
                          "      WHERE codigo_estado = 1 " +
                          "      ORDER BY numero_credito ", out sError);

            grdCreditosJuridicos.DataSource = dslstCredito.Tables[0];
            grdCreditosJuridicos.DataBind();


        }
        catch (Exception ex) 
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BANDEJA CREDITO JURIDICO.");

            sEtiqueta = "Exception : BASE DE DATOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
        return dslstCredito;
    }

    private DataTable getEstadoJuridicoCredito(out string sMensajeError, out string sEtiqueta) 
    {        
        string sError = "";
        sMensajeError = "";
        sEtiqueta = "";
        DataTable dtEstadoJuridico = new DataTable();
        dtEstadoJuridico.Columns.Add("codigo_estado");
        dtEstadoJuridico.Columns.Add("Descripcion_estado");
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select s.codigo_estado, s.descripcion_estado from coopcrea.cred_creditos_bandeja_estados s where s.codigo_opcion = '"+opcionBandeja+"' and s.estado_bandeja = 'ACT' ", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtEstadoJuridico.NewRow();
                        row["codigo_estado"] = ds.Tables[0].Rows[i]["codigo_estado"].ToString();
                        string[] partes = ds.Tables[0].Rows[i]["descripcion_estado"].ToString().Split(':');
                        row["descripcion_estado"] = partes[0];
                        //row["descripcion_estado"] = ds.Tables[0].Rows[i]["descripcion_estado"].ToString();
                        dtEstadoJuridico.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe estado de bandeja juridico parametrizada";
                }
                return dtEstadoJuridico;
            }
            else 
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }            
            
        }
        catch (Exception ex) 
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BANDEJA CREDITO JURIDICO.");

            sEtiqueta = "Exception : BASE DE DATOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
        
    }

    private DataTable getObservacionInternaJuridico(out string sMensajeError, out string sEtiqueta)
    {
        string sError = "";
        sMensajeError = "";
        sEtiqueta = "";
        DataTable dtEstadoJuridico = new DataTable();
        dtEstadoJuridico.Columns.Add("id_secuencia");
        dtEstadoJuridico.Columns.Add("descripcion_observacion");
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select coi.id_secuencia, coi.descripcion_observacion from coopcrea.cred_creditos_observacion_interna coi where coi.estado_observ_interna = 'ACT' ", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtEstadoJuridico.NewRow();
                        row["id_secuencia"] = ds.Tables[0].Rows[i]["id_secuencia"].ToString();                        
                        row["descripcion_observacion"] = ds.Tables[0].Rows[i]["descripcion_observacion"].ToString();                        
                        dtEstadoJuridico.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe observaciones internos para la bandeja juridico";
                }
                return dtEstadoJuridico;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BANDEJA CREDITO JURIDICO.");

            sEtiqueta = "Exception : BASE DE DATOS-cred_creditos_observacion_interna ";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }

    }

    public class Estado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }


    protected void btnBuscarCredLiq_Click(object sender, EventArgs e)
    {
        DataSet ds = getCredGarantHipotecariaPrendaria();

    }

    protected void btnExportarExcel_Click(object sender, EventArgs e)
    {

    }

    protected void grdCreditosJuridicos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sError = "";
        string respCorreo = "";
        
        try 
        {
            if (e.CommandName == "grabarJuridico") 
            {
                int index = int.Parse(e.CommandArgument.ToString());
                int numeroCreditoForm = Convert.ToInt32(((Label)grdCreditosJuridicos.Rows[index].FindControl("lblNumeroCreditoGRDHIPO")).Text);
                string codSucursalForm = ((Label)grdCreditosJuridicos.Rows[index].FindControl("lblCodigoSucursal")).Text;
                string cargAgenciaForm = ((Label)grdCreditosJuridicos.Rows[index].FindControl("lblCargoAgencia")).Text;
                string correoUsrForm = ((Label)grdCreditosJuridicos.Rows[index].FindControl("lblCorreoUsuario")).Text;
                string nombreUsrForm = ((Label)grdCreditosJuridicos.Rows[index].FindControl("lblNombreUsuario")).Text;
                string codUsrAgenForm = ((Label)grdCreditosJuridicos.Rows[index].FindControl("lblCodUsuarioAgencia")).Text;

                DropDownList ddlEstadoItem = grdCreditosJuridicos.Rows[index].FindControl("ddltEstadoJuridico") as DropDownList;
                string codigoEstadoCredito = ddlEstadoItem.SelectedValue;
                OKMessageBox1.ShowMessage("cmb: " + codigoEstadoCredito);
                DropDownList ddlObserInternaItem = grdCreditosJuridicos.Rows[index].FindControl("ddlObsInterna") as DropDownList;
                string codObserInteran = ddlObserInternaItem.SelectedValue;

                if (ddlEstadoItem.SelectedValue.Equals("K"))
                {
                    sendNotificacionCorreo(nombreUsrForm, numeroCreditoForm, ddlObserInternaItem.SelectedItem.Text, "bcuzco@crea.fin.ec"/*correoUsrForm*/, out respCorreo);
                    grabarObservacionInterna(codSucursalForm, codUsrAgenForm, numeroCreditoForm, Convert.ToInt32(ddlObserInternaItem.SelectedValue), "bcuzco@crea.fin.ec"/*correoUsrForm*/, respCorreo);
                }
                else 
                {
                    DataSet dtRepLegal = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update coopcrea.cred_creditos set estado_cred = '"+ codigoEstadoCredito + "' where numero_credito = " + numeroCreditoForm + "", out sError));
                    OKMessageBox1.ShowMessage("UPDATE: "+sError);
                }
                //getCredGarantHipotecariaPrendaria();
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: REGISTRO DE BANDEJA CREDITO JURIDICO.");

            sEtiqueta = "Exception : BASE DE DATOS-GRABA-REGISTRO-JURIDICO ";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";            
        }
    }

    protected void cmbEstadoGRDCREDALIQ_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void grdCreditosJuridicos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string mensajeError, etiqueta;
        string valor = "";
        string estadoActual = "";

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlEstadoItem = e.Row.FindControl("ddltEstadoJuridico") as DropDownList;
            DropDownList dllObservacionItem = e.Row.FindControl("ddlObsInterna") as DropDownList;
            if (ddlEstadoItem != null)
            {
                // 1. Cargar todos los estados
                ddlEstadoItem.DataSource = getEstadoJuridicoCredito(out mensajeError, out etiqueta); // tu lista de estados: codigo_estado / descripcion_estado
                ddlEstadoItem.DataTextField = "descripcion_estado";
                ddlEstadoItem.DataValueField = "codigo_estado";
                ddlEstadoItem.DataBind();

                // 2. Obtener el estado actual desde el DataRow (viene del SELECT: c.estado_cred)
                estadoActual = DataBinder.Eval(e.Row.DataItem, "estado_cred") as string;

            }

            //OKMessageBox1.ShowMessage("valorEstado: "+ddlEstadoItem.SelectedValue);

            if (!string.IsNullOrEmpty(estadoActual))
            {
                // 3. Establecerlo como seleccionado
                ddlEstadoItem.SelectedValue = estadoActual;

                // 4. Pintar de azul el ítem seleccionado
                ListItem selectedItem = ddlEstadoItem.Items.FindByValue(estadoActual);
                if (selectedItem != null)
                {
                    selectedItem.Attributes.CssStyle.Add("color", "blue");
                    selectedItem.Attributes.CssStyle.Add("font-weight", "bold");
                }
            }            
            
            dllObservacionItem.DataSource = getObservacionInternaJuridico(out mensajeError, out etiqueta);
            dllObservacionItem.DataTextField = "descripcion_observacion";
            dllObservacionItem.DataValueField = "id_secuencia";
            dllObservacionItem.DataBind();            

            if (!estadoActual.Equals("K"))//K, valor de Elaboración documentos legales
            {
                dllObservacionItem.Visible = false;
            }
            else
            {
                dllObservacionItem.Visible = true;
            }
        }
    }


    private DataSet getCorreosJefeAgencia(string codigoSucursal)
    {
        string sError = "";
        sMensajeError = "";
        sEtiqueta = "";
        
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT sus.codigo_usuario, sus.user_directorio_activo, sur.codigo_rol, sus.usu_cargo, sus.email "+
                                                                                            " FROM COOPCREA.sifv_usuarios_sistema sus "+
                                                                                            " inner join coopcrea.sifv_usuarios_roles  sur on sus.codigo_usuario = sur.codigo_usuario " +
                                                                                            " where sur.codigo_sucursal = "+codigoSucursal+" AND sur.CODIGO_ROL in ('JEF_AGEN', 'SUP_VENT') and sus.estado = 'A' ", out sError);
            if (sError.Length == 0)
            {

            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sError;
                return null;
            }
            return ds;

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BANDEJA CREDITO JURIDICO CORREOS JEFES DE AGENCIA");

            sEtiqueta = "Exception : BASE DE DATOS-cred_creditos_correos_agencia. ";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }

    }

    public void sendNotificacionCorreo(string nombreJefeAgencia, int numeroCredito, string observacion, string correo, out string envioBody)
    {
        envioBody = "";
        //OKMessageBox1.ShowMessage("enta a metodo sendNotificacionCorreo:"+nombreJefeAgencia+":"+numeroCredito+":"+observacion+":"+correo);
        string fechaActual = DateTime.Now.ToString("dd/MM/yyyy");

        string templateMail = CapaCorreos.Correos.getTemplateGenericoMailCrea();
        if (templateMail != null)
        {
            string htmlBodyPV = @"<div style='padding:0 5% 0 5%'> 
                                <p align = 'justify' >Estimado compañero [responsableAgencia] se notifica que el Nro de crédito: [nroCredito] se encuentra en estado de: [obserInterna], realizado en fecha de: [fechaActual] </p>
                                </div>";
            
            //---Reemplazo los datos en el cuerpo del mensaje 
            //***Datos Cuerpo
            htmlBodyPV = htmlBodyPV.Replace("[responsableAgencia]", nombreJefeAgencia);
            htmlBodyPV = htmlBodyPV.Replace("[nroCredito]", numeroCredito.ToString());
            htmlBodyPV = htmlBodyPV.Replace("[obserInterna]", observacion);
            htmlBodyPV = htmlBodyPV.Replace("[fechaActual]", fechaActual);

            //---Remplazo [title] y [body] de la plantilla generica
            templateMail = templateMail.Replace("[title]", "<b>Notificación desde Bandeja de Jurídico</b>");
            templateMail = templateMail.Replace("[body]", htmlBodyPV);


            string toEmail = correo;
            string Subject = "Bandeja de Jurídico";
            string Title = observacion;
            string Body = templateMail;
            string nombre = "Bandeja de Jurídico";
            CapaCorreos.Correos.sendEmailBackgroundOnlyMail(toEmail, Subject, Title, Body, nombre);
            //envioBody = Body;
            envioBody = htmlBodyPV;

        }
    }

    private void grabarObservacionInterna(string codUsrAgencia, string codigoJefeAgencia, int numeroCredito, int idObservacion, string correo, string envioBody)
    {
        try 
        {
            string sError = "";
            string sMensajeError ;
            string sEtiqueta;

            if (idObservacion == 1) 
            {
                OKMessageBox1.ShowMessage("Debe seleccionar un OBSERVACION diferente.");
                return;
            }
            else 
            {
                Boolean booResp = (new clsSolicitudCredito((objGeneral)Session["servidor"]))
                                .GuardarObservacionInternaJuridico(numeroCredito, idObservacion, ((objUsario)Session["usuarios"]).SCodigoUser, codigoJefeAgencia,
                                                                codUsrAgencia, correo, envioBody, out sMensajeError, out sError);

                if (sError.Length == 0)
                {

                }
                else
                {
                    sEtiqueta = "MENSAJE BD : CREDENCIALES";
                    sMensajeError = sError;

                }
            }
            
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de grabar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BANDEJA CREDITO JURIDICO - OBSERVACION INTERNA");

            sEtiqueta = "Exception : BASE DE DATOS-OBSERVACION INTERNA. ";
            sMensajeError = "Ha ocurrido un error al momento de GRABAR la información." + "<br>" +
                            "INFORME AL SISTEMA";            
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {

    }



}
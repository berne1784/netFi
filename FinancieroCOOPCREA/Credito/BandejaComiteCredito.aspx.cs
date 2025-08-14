using CapaDatosObjetos;
using CapaDeDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_BandejaComiteCredito : System.Web.UI.Page
{
    string opcionBandeja= "BDJ_COMITE_CREDITO";
    string sMensajeError, sEtiqueta;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void grdCreditosComite_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sError = "";
        try
        {
            if (e.CommandName == "grabarLegal")
            {
                
                int index = int.Parse(e.CommandArgument.ToString());
                
                DropDownList ddlEstadoItem = grdCreditosComite.Rows[index].FindControl("ddlEstadoComite") as DropDownList;
                //Label numeroCreditoForm = grdCreditosJuridicos.Rows[index].FindControl("lblNumeroCreditoGRDHIPO") as Label;
                int numeroCreditoForm = Convert.ToInt32(((Label)grdCreditosComite.Rows[index].FindControl("lblNumeroCredito")).Text);
                string codigoEstadoCredito = ddlEstadoItem.SelectedValue;
                OKMessageBox1.ShowMessage("comite credito " + e.CommandName + ", index: " + index+ ",codigoEstadoCredito: "+ codigoEstadoCredito);
                OKMessageBox1.ShowMessage("comite credito "+codigoEstadoCredito);
                //OKMessageBox1.ShowMessage("indice: " + index+ ",numeroCredito: "+numeroCreditoForm+",estado: "+codigoEstadoCredito+",****");



                DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update coopcrea.cred_creditos cc set cc.estado_cred = '" + codigoEstadoCredito + "'where cc.numero_credito = " + numeroCreditoForm, out sError);
                getCreditosComite();
            }
        }
        catch (Exception ex)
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

    protected void grdCreditosComite_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string mensajeError, etiqueta;
        string valor = "";
        string estadoActual = "";

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlEstadoItem = e.Row.FindControl("ddlEstadoComite") as DropDownList;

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

        }

    }



    protected void btnBuscarCred_Click(object sender, EventArgs e)
    {
        DataSet ds = getCreditosComite();
    }

    private DataSet getCreditosComite() 
    {
        DataSet ds = null;
        try
        {
            string fechaInicial = txtFechaIniLiq.Text;
            string fechaFin = txtFechaFinalLiq.Text;
            string sError = "";

            ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select case when fecha_pendiente is null then fecha_credito else fecha_pendiente end as fecha_pendiente, "
            + "codigo_sucursal, codigo_socio, nombre_sucursal, numero_credito, fecha_credito, cant_soli, num_cuotas, tasa_interes, "
            + "estado_cred, obs, oficre, codigo_moneda, descripcion_moneda, codigo_producto, descrip_producto, nombre_socio, cedula_socio, "
            + "periodicidad, oficial_credito, "
            + "f_dias_tramite_cred(tab.numero_credito) dias_tramite, "
            + "estado_credito, descripcion_estado "
            + "from( "
            + "    select(select max(fecha) from cred_auditoria_estados_credito "
            + "             where numero_credito = c.numero_credito "
            + "             and estado_cred = 'P') fecha_pendiente, "
            + "             C.CODIGO_SUCURSAL, c.codigo_socio, "
            + "             (SELECT DESCRIPCION FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL = C.CODIGO_SUCURSAL) NOMBRE_SUCURSAL, "
            + "             NUMERO_CREDITO, FECHA_CREDITO, CANT_SOLI, "
            + "             NUM_CUOTAS, TASA_INTERES, ESTADO_CRED, obs, OFICRE, "
            + "             CODIGO_MONEDA, "
            + "             (SELECT descripcion_moneda FROM CONF_monedas "
            + "              WHERE  codigo_moneda = c.codigo_moneda "
            + "              AND codigo_empresa = c.codigo_empresa) descripcion_moneda, "
            + "             c.codigo_producto, "
            + "             (SELECT descripcion FROM CONF_productos "
            + "              WHERE  codigo_producto = c.codigo_producto "
            + "              AND codigo_act_financiera = 2 "
            + "              AND codigo_moneda = c.codigo_moneda "
            + "              AND codigo_empresa = c.codigo_empresa) as descrip_producto, "
            + "             (SELECT "
            + "              CASE WHEN SING_TIPOPERSONA = 1 "
            + "              THEN MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES "
            + "              ELSE MCLI_RAZON_SOCIAL END "
            + "              FROM SOCIOS1 "
            + "              WHERE CODIGO_SOCIO = c.codigo_socio "
            + "              AND CODIGO_EMPRESA = c.codigo_empresa)as nombre_socio, "
            + "             (SELECT  MCLI_NUMERO_ID FROM SOCIOS1 "
            + "              WHERE CODIGO_SOCIO = c.codigo_socio "
            + "              AND CODIGO_EMPRESA = c.codigo_empresa)as cedula_socio, "
            + "             (select descripcion from CRED_PERIODICIDAD "
            + "              where codigo = C.CODIGO_PERIOC) PERIODICIDAD, "
            + "             (SELECT USU_APELLIDOS || ' ' || USU_NOMBRES  FROM CA_USUARIOS_SISTEMA "
            + "              WHERE CODIGO_USUARIO = C.OFICRE "
            + "              AND codigo_empresa = C.CODIGO_EMPRESA) OFICIAL_CREDITO, "
            + "              c.estado_cred estado_credito, (select cb.descripcion_estado from coopcrea.cred_creditos_bandeja_estados cb where cb.codigo_estado = c.estado_cred and cb.codigo_opcion = 'BDJ_COMITE_CREDITO') as descripcion_estado "
            + "    from  CRED_CREDITOS c "
            + "    where ESTADO_CRED in ('P','J') "
            + "    and CODIGO_EMPRESA = 1 and "
            + "    trunc(c.fecha_credito) between '" + fechaInicial + "' and '" + fechaFin + "' "
            + "    and numero_credito not in "
            + "    (select numero_credito "
            + "    from cred_observac_usuario_bandeja "
            + "    where estado_cred in ('P')) "
            + "    AND cant_soli > 40000 "
            + " ) tab "
            + " ORDER BY fecha_pendiente ", out sError);

            grdCreditosComite.DataSource = ds.Tables[0];
            grdCreditosComite.DataBind();
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: BANDEJA CREDITO COMITE.");

            sEtiqueta = "Exception : BASE DE DATOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
        return ds;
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
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select s.codigo_estado, s.descripcion_estado from coopcrea.cred_creditos_bandeja_estados s where s.codigo_opcion = '" + opcionBandeja + "' and s.estado_bandeja = 'ACT' ", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtEstadoJuridico.NewRow();
                        row["codigo_estado"] = ds.Tables[0].Rows[i]["codigo_estado"].ToString();
                        //string[] partes = ds.Tables[0].Rows[i]["descripcion_estado"].ToString().Split(':');
                        row["descripcion_estado"] = ds.Tables[0].Rows[i]["descripcion_estado"].ToString();// partes[0];                        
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

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {

    }
}
using CapaDatosObjetos;
using CapaDeDatosHipotecas;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Hipotecas_ReporteHipotecas : System.Web.UI.Page
{
    string sError, sPVError, sEtiqueta, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteHipotecas";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if(!IsPostBack)
        {
            CargarMinutas();

            TxtFechaInicial.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = DateTime.Today.ToString("dd/MM/yyyy");


            ListarReporte(out sEtiqueta, out sMensaje);
            if(sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void ListarReporte(out string sEtiqueta, out string sMensaje)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];
        sEtiqueta = "";
        sMensaje = "";

        try
        {
            DataSet ds = (new clsSolicitudHipotecas(objGen)).ListarBandejaSolicitudes("AJ", objUser.SCodigoUser, "A", ddlTipoMinuta.SelectedValue, TxtFechaInicial.Text, txtFechaFinal.Text, out sPVError, out sError);
            if(sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    grdSolicitudes.DataSource = ds.Tables[0];
                    grdSolicitudes.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: Listar Reporte";
                    sMensaje = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: Listar Reporte";
                sMensaje = sError;
            }
        }
        catch(Exception ex)
        {
            sEtiqueta = "Excepcion: Listar Reporte";
            sMensaje = ex + "";
        }
    }

    private void CargarMinutas()
    {

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUser = (objUsario)Session["usuarios"];

            DataSet ds = (new clsSolicitudHipotecas(objGen)).ListaMinutas(out sPVError, out sError);

            DataTable dt = new DataTable();
            DataColumn column;
            DataRow row;

            column = new DataColumn();
            column.ColumnName = "codigo_minuta";
            dt.Columns.Add(column);

            column = new DataColumn();
            column.ColumnName = "descripcion";
            dt.Columns.Add(column);
            
            row = dt.NewRow();
            row["codigo_minuta"] = "0";
            row["descripcion"] = "TODOS";
            dt.Rows.Add(row);

            ddlTipoMinuta.DataTextField = "descripcion";
            ddlTipoMinuta.DataValueField = "codigo_minuta";

            if (ds.Tables.Count > 0)
            {
                for(int i=0; i < ds.Tables[0].Rows.Count; i++)
                {
                    row = dt.NewRow();
                    row["codigo_minuta"] = ds.Tables[0].Rows[i]["codigo_minuta"].ToString();
                    row["descripcion"] = ds.Tables[0].Rows[i]["descripcion"].ToString();
                    dt.Rows.Add(row);
                }

                ddlTipoMinuta.DataSource = dt;
                ddlTipoMinuta.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("No hay minutas disponibles.");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MINUTAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MINUTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        ListarReporte(out sEtiqueta, out sMensaje);
        if (sMensaje.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void grdSolicitudes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                string sqlAgencia = @"select codigo_estado codigo_campo, descripcion descripcion_campo 
                                      from cred_estados_hipo
                                      where codigo_tipo=1";
                string sqlJuridico = @"select codigo_estado codigo_campo, descripcion descripcion_campo 
                                      from cred_estados_hipo
                                      where codigo_tipo=2";
                DataSet ds = (new clsSolicitudHipotecas(objGen)).CargarSql(sqlAgencia, out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("cmbEstadoGRDSOLICITUDES");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "descripcion_campo";
                        DropDownList1.DataValueField = "codigo_campo";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoGRDSOLICITUDES")).Text;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS GRID");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                ds = (new clsSolicitudHipotecas(objGen)).CargarSql(sqlJuridico, out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("cmbEstadoJuridicoGRDSOLICITUDES");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "descripcion_campo";
                        DropDownList1.DataValueField = "codigo_campo";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoJuridicoGRDSOLICITUDES")).Text;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS GRID");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTADOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTADOS GRID");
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

    protected void grdSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Digitalizacion")
        {
            const string sCodigoOpcion = "GEST_HIPOTECAS";
            const string sSubCodigo = "SOLI_HIPOTECAS";
            //string sSubCodigo = "BANDEJA_HIPOTECAS";
            string sActiva = "N", sElimina = "N";

            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((Label)row.FindControl("lblNumeroCreditoGRDSOLICITUDES")).Text;
                string sCodigoSocio = ((Label)row.FindControl("lblCodSocioGRDSOLICITUDES")).Text;
                string sCodigoMinuta = ((Label)row.FindControl("lblCodigoHipotecaGRDSOLICITUDES")).Text;

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroCredito + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina + "&CODIGO_GRUPO=" + sCodigoMinuta;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZACION BANDEJA DE SOLICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZACION BANDEJA DE SOLICITUDES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "DigitEstadoJefeAge")
        {
            const string sCodigoOpcion = "GEST_HIPOTECAS";
            string sSubCodigo = "BANDEJA_HIPOTECAS";
            string sActiva = "N", sElimina = "N";

            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((Label)row.FindControl("lblNumeroCreditoGRDSOLICITUDES")).Text;
                string sCodigoSocio = ((Label)row.FindControl("lblCodSocioGRDSOLICITUDES")).Text;

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroCredito + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZACION BANDEJA DE SOLICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZACION BANDEJA DE SOLICITUDES");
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